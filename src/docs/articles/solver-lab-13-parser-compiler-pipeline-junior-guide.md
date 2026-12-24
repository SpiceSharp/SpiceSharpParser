# Solver Lab 13 Guide: From SPICE Text to `Circuit` — Inside `SpiceSharpParser` & `SpiceCompiler`

[Open Interactive Lab 13](../interactive/solver-lab-13-parser-compiler-pipeline.html) · [All 15 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 12: Behavioral Auto-Diff](solver-lab-12-behavioral-autodiff-junior-guide.md) · [Lab 14: BDF2 & L-Stability →](solver-lab-14-bdf2-l-stability-junior-guide.md)

**How does a 50-line text string with `.INCLUDE`, out-of-order `.PARAM` formulas, `.IF` flags, and nested `X1`/`X2` `.SUBCKT` blocks turn into a flat, runnable `SpiceSharp.Circuit` — and how can you catch floating nodes in C# *before* the matrix solver ever crashes?**

Remember from Labs 1–12: `SpiceSharp` itself has **no idea what a `.cir` file, a `.PARAM`, or a `.SUBCKT` is!** `SpiceSharp` only understands a flat collection of C# `Entity` objects wired to global node name strings. Everything above that — lexing, preprocessing, dependency ordering, subcircuit hierarchy flattening, scoped expression evaluation, and circuit linting — is the job of **`SpiceSharpParser` (`SpiceCompiler.CompileText`)**!

> **Scrub through all 5 compiler stages live!** Open the offline [Solver Lab 13 Interactive Playground](../interactive/solver-lab-13-parser-compiler-pipeline.html) to inspect how `X1` and `X2` flatten with isolated child `.PARAM` scopes, see what happens when you forget Line 1's Title card, and watch the Ground-BFS linter catch a floating capacitor divider!

---

## 1. The 5-Stage `SpiceCompiler.CompileText()` Pipeline

```text
Raw .cir Text
  ──▶ [Stage 1: SpiceLexer + SingleSpiceNetlistParser]  ──▶ SpiceNetlist AST (Line 1 = Title!)
  ──▶ [Stage 2: Preprocessors (.INCLUDE, .LIB, .IF)]   ──▶ Expanded Single-Deck AST
  ──▶ [Stage 3: SpiceStatementsOrderer + Subcircuits]  ──▶ Hoists .PARAM/.MODEL, Flattens X1.*
  ──▶ [Stage 4: ExpressionFeaturesReader + "TIME"]     ──▶ Lexical Scopes + 0-Alloc TIME Clock
  ──▶ [Stage 5: NetlistLinter + CircuitInspector]      ──▶ Ground-BFS Check + SpiceSharpModel!
```

![Solver Lab 13 figure illustrating the 5-stage SpiceCompiler pipeline from Lexer/AST and Preprocessor through Two-Phase Statement Ordering, Hierarchical Subcircuit Flattening, and Ground-BFS Linting.](../figures/solver-lab-13-parser-compiler-pipeline-plot.svg)

| Stage | Key `SpiceSharpParser` Classes | Subtle Under-the-Hood Rule Every User Should Know |
| :---: | --- | --- |
| **1. Lexer & AST** | `SpiceLexer`, `SingleSpiceNetlistParser` | **Line 1 is ALWAYS the Netlist Title!** And SPICE suffixes are case-insensitive: `1m` and `1M` both mean **`1e-3` (`milli`)** — write **`1MEG`** for `1e6`! |
| **2. Preprocessor** | `IncludesPreprocessor`, `IfPreprocessor`, `SweepsPreprocessor` | Inlines `.INCLUDE` / `.LIB` files, prunes false `.IF/.ELSE` blocks, and expands `.STEP` / `.MC` runs. |
| **3. Orderer & `X`-Flatten** | `SpiceStatementsOrderer`, `SubcircuitGenerator` | **Order doesn't matter in SPICE!** `.PARAM`, `.FUNC`, `.MODEL`, and `.SUBCKT` cards are hoisted and executed *before* `R1`, `Q1`, `X1`! Each `X1` prefixes internal nodes (`X1.mid`) and components (`X1.R1`). |
| **4. Scoped Expressions** | `ExpressionFeaturesReader`, `TransientControl` | `X1 in mid LP R={Rbase*3}` creates an isolated child scope so `X1`'s `R` never overwrites `X2`'s `R`. And in `.TRAN`, `"TIME"` binds **once** to `() => method.Time` (zero per-iteration allocations!). |
| **5. Inspection & Linting** | `CircuitInspector`, `SmokeTester` | Walks DC-conducting branches from Ground `"0"` via Breadth-First Search (BFS) to spot floating capacitor midpoints and bad bias points ([Circuit Inspection](circuit-inspection.md)). |

---

## 2. Guided Exercises in Interactive Lab 13

Open [solver-lab-13-parser-compiler-pipeline.html](../interactive/solver-lab-13-parser-compiler-pipeline.html) and try:

1. **Trace Subcircuit Flattening & Out-of-Order `.PARAM`:** Click **Story 1** and **Story 2**. Notice `.PARAM Rbase=2k` sits at the very bottom of the `.cir` file, yet Stage 3 hoists it to Pass A and flattens `X1.R1 = 2000 Ω` and `X2.R1 = 6000 Ω` cleanly!
2. **Trigger Classic SPICE Bug #1 (Missing Title Line):** Click **Story 3** (`Missing Title Bug!` preset, Stage 1). Putting `V1 in 0 5` on Line 1 makes the parser store `"V1 in 0 5"` as `AST.Title` — leaving a dead circuit with zero voltage sources!
3. **Trigger Classic SPICE Bug #2 (Floating Capacitive Divider):** Click **Story 4** (`Floating Cap Island!` preset, Stage 5). Watch the Ground-BFS reachability graph color `mid` **Red (`Unreachable!`)** because capacitors `C1` and `C2` block DC — reminding you to add a `100MEG` DC bleed resistor!

---

## 3. Run It Yourself in SPICE & C#

### Out-of-Order `.PARAM` + Two Parameterized `X` Subcircuit Instances

```spice
Solver Lab 13 - Out-of-Order .PARAM and Lexical Subcircuit Flattening
V1 in  0   PULSE(0 5 0 10u 10u 4m 8m)
X1 in  mid LP_STAGE R={Rbase}
X2 mid out LP_STAGE R={Rbase * 3}

.SUBCKT LP_STAGE a b R=1k C=100n
R1 a b {R}
C1 b 0 {C}
.ENDS LP_STAGE

* Defined AFTER X1 and X2 — hoisted automatically by SpiceStatementsOrderer!
.PARAM Rbase=2k
.TRAN 50u 3.5m
.MEAS TRAN v_out_3m FIND V(out) AT=3.5m
.END
```

### C# Quickstart: Compile, Inspect Flattened Entities & Run `SmokeTester`

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Analysis;

var result = SpiceCompiler.CompileText(@"Two-Stage Subcircuit Pipeline Demo
V1 in 0 6
X1 in mid DIV Rtop={Rbase}
X2 mid out DIV Rtop={Rbase * 2}
.SUBCKT DIV a b Rtop=1k
R1 a b {Rtop}
R2 b 0 2k
.ENDS
.PARAM Rbase=1k
.OP
.END");

var inspector = new CircuitInspector(result.Model);
Console.WriteLine("Flattened components: " + string.Join(", ", inspector.GetComponentNames().OrderBy(n => n)));

var smoke = SmokeTester.QuickCheck(result.Model);
Console.WriteLine($"SmokeCheck Pass={smoke.IsPass}, V(mid)={smoke.NodeVoltages["mid"]:F3} V, V(out)={smoke.NodeVoltages["out"]:F3} V");
```

---

## 4. Beginner FAQ

- **Why did `1M` give `0.001 Ω` (a near short-circuit!) when I meant `1 MΩ`?**
  Historical 1973 SPICE ran on uppercase-only punch cards, so `m` and `M` both meant `milli` (`1e-3`), while `MEG` meant `mega` (`1e6`)! Always write **`1MEG`** for megaohms or megahertz.
- **Where do I go next after finishing the Compiler Pipeline in Lab 13?**
  - Continue straight into **Track 6**: [Lab 14: `FixedTrap` vs. `Gear / BDF2` L-Stability](solver-lab-14-bdf2-l-stability-junior-guide.md) and [Lab 15: Running Adaptive LTE `.TRAN` Live on a `48 kHz` Audio Clock](solver-lab-15-live-adaptive-tran-junior-guide.md)!
  - Browse the [All 15 Under-the-Hood Solver Labs Hub](spicesharp-under-the-hood-junior-labs.md) and our [18 Vacuum-Tube & Real-Time `.TRAN` SPICE Junior Labs](tube-circuits-junior-labs.md)!
