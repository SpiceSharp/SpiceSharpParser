# Solver Lab 13 Guide: From SPICE Text to `Circuit` — Inside `SpiceSharpParser` & `SpiceCompiler`

[Open Interactive Lab 13](../interactive/solver-lab-13-parser-compiler-pipeline.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapters: Source Map](solver/source-map.md) · [Circuit Inspection](circuit-inspection.md) · [← Lab 12: Behavioral Auto-Diff](solver-lab-12-behavioral-autodiff-junior-guide.md) · [Lab 14: BDF2 & L-Stability →](solver-lab-14-bdf2-l-stability-junior-guide.md)

**How does a 50-line text string packed with `.INCLUDE`, out-of-order `.PARAM` formulas, `.IF` switches, and nested `X1`/`X2` `.SUBCKT` blocks turn into a flat, runnable `SpiceSharp.Circuit` — and how can you catch floating nodes in C# *before* the matrix solver ever crashes?**

Remember from Labs 1–12: `SpiceSharp` itself has **no idea what a `.cir` file, a `.PARAM`, a `.MODEL` include, or a `.SUBCKT` is!** `SpiceSharp` only understands a flat list of C# `Entity` objects wired to global node name strings. Everything above that — lexing, preprocessing, statement hoisting, subcircuit hierarchy flattening, scoped expression evaluation, and circuit linting — is the job of **`SpiceSharpParser` (`SpiceCompiler.CompileText`)**!

> **Scrub through all 5 compiler stages live!** Open the offline
> [Solver Lab 13 Interactive Playground](../interactive/solver-lab-13-parser-compiler-pipeline.html)
> to inspect how `X1` and `X2` flatten with isolated child `.PARAM` scopes, see what
> happens when you forget Line 1's Title card, and watch the Ground-BFS linter catch
> a floating capacitor divider!

---

## If You're Still Confused, Start With These Six Sentences

1. **`SpiceSharp` only runs flat C# `Entity` lists — `SpiceSharpParser` is the 5-stage compiler that translates `.cir` text into that flat `Circuit`.**
2. **Stage 1 (Lexer & AST) ALWAYS consumes Line 1 as the Netlist Title, and parses `1m` / `1M` as `0.001` (`milli`)!** Never put `V1 in 0 5` on Line 1, and ALWAYS write **`1MEG`** for megaohms!
3. **Stage 2 (Preprocessors) expands `.INCLUDE`, `.LIB`, `.IF/.ELSE`, `.STEP`, and `.MC` into a clean unified deck** before any components are generated.
4. **Stage 3 (`SpiceStatementsOrderer` + `SubcircuitGenerator`) hoists `.PARAM`, `.FUNC`, `.MODEL`, and `.SUBCKT` to the top and flattens `X1` / `X2` into prefixed flat names (`X1.R1`, `X2.R1`).** That is why putting `.PARAM Rbase=2k` at the very *bottom* of your `.cir` file works effortlessly!
5. **Stage 4 (`ExpressionFeaturesReader`) isolates child `.PARAM` scopes per subcircuit instance and binds `"TIME"` once to a zero-allocation `() => method.Time` delegate!** So `X1`'s `R = 2k` never overwrites `X2`'s `R = 6k`!
6. **Stage 5 (`CircuitInspector` + `SmokeTester`) runs a Ground Breadth-First Search (BFS) from `"0"`** to catch floating capacitive islands and broken bias points in C# before you launch a long `.TRAN` run!

### What This Lab Is NOT

- **Not executing SPICE statements top-to-bottom like Python or C#.** A SPICE netlist is a declarative schematic description — Stage 3 reorders statements by dependency so `.PARAM` and `.SUBCKT` definitions can appear anywhere below Line 1!
- **Not sharing mutable parameter variables across `X1` and `X2`.** Every `X` instance evaluates its parameters in its own isolated lexical child scope!
- **Not silently fixing a missing Title Line.** Because standard SPICE grammar defines Line 1 strictly as the title comment, putting `V1 in 0 5` on Line 1 silently turns your power supply into the circuit's *name* — leaving `0` voltage sources in the circuit!
- **Not requiring you to flatten subcircuits manually.** You can nest `.SUBCKT` inside `.SUBCKT` arbitrarily deep; `SubcircuitGenerator` automatically generates unique dotted names (`XAMP.XSTAGE1.R1`) and maps every pin wire!
- **Not re-parsing `{Rbase * 3}` expressions during simulation.** Constant `.PARAM` expressions evaluate at compile time; only live `TIME`/`V(...)` behavioral expressions evaluate during solving!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine handing an architect's **multi-page IKEA house blueprint** (with reusable *"Kitchen Module"* pages, sticky notes at the back saying *"Ceiling Height = 9 ft"*, and `"IF winter, add fireplace"` notes) to a **fast robot builder (`SpiceSharp`)** who ONLY understands ONE giant flat checklist: *"Put nail #1 from Spot A to Spot B."*

`SpiceCompiler.CompileText()` is the **5-Station Assembly-Line Foreman** converting your human blueprint into the robot's flat checklist:

1. **Station 1 — The Scanner (`SpiceLexer` + `SingleSpiceNetlistParser`):**
   Reads the cover title on **Line 1** (careful — if you forgot the cover title and wrote `"V1 = 5V"` on Line 1, the scanner writes `"Title: V1 = 5V"` on the folder cover and throws the battery away!!), then slices every remaining line into tokens (`R1`, `in`, `out`, `10k`). Remember its 1973 punch-card rule: **`m` and `M` both mean `milli` (`0.001`), while `MEG` means `million`!**
2. **Station 2 — The Photocopy Clerk (Preprocessors):**
   Fetches every `.INCLUDE "standard-analog.lib"` page and staples it right into the packet, tears out false `.IF` pages, and duplicates the packet for `.STEP` / `.MC` sweeps!
3. **Station 3 — The Organizer & Flattener (`SpiceStatementsOrderer` + `SubcircuitGenerator`):**
   Flips to the back of the packet first, collects ALL `.PARAM` sticky notes and `.SUBCKT` templates **before** building a single part, then stamps out `X1` (`X1.R1`, `X1.C1`) and `X2` (`X2.R1`, `X2.C1`) into one clean flat parts list!
4. **Station 4 — The Private Calculator (`ExpressionFeaturesReader`):**
   Gives `X1` and `X2` their own private desk calculators so `X1`'s `R = 2k` can NEVER accidentally smudge `X2`'s `R = 6k`!
5. **Station 5 — The Building Inspector (`CircuitInspector` + `SmokeTester`):**
   Starts at Ground (`0`) and walks through every DC-conducting wire (resistors, inductors, voltage sources — skipping DC-blocking capacitors!) with a green paintbrush (**Breadth-First Search**). Any wire left unpainted (**RED!**) is a **Floating Island** — caught cleanly BEFORE the matrix solver ever crashes!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every compiler and inspector term in Lab 13 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`SpiceCompiler.CompileText()`** | Top-level C# entry point running all 5 parser/reader/validation stages and returning `SpiceCompilationResult`. | The one-click "Build" button turning `.cir` text into a runnable circuit! |
| **`SpiceLexer` & AST** | Stage 1 tokenizer + syntax tree builder turning raw text into structured `Component` and `Control` objects. | Turning raw English sentences into structured nouns and verbs. |
| **Line-1 Title Rule** | Universal 1973 SPICE standard: Line 1 is ALWAYS stored as `Netlist.Title` and never parsed as a circuit part! | The cover page of a book — never write Chapter 1 on the front cover! |
| **SPICE Suffix `1M` vs `1MEG`** | Case-insensitive SPICE scaling: `m`/`M` = `10⁻³` (`milli`), `MEG` = `10⁶` (`mega`), `u` = `10⁻⁶`, `n` = `10⁻⁹`, `p` = `10⁻¹²`. | A classic SPICE gotcha where `1M` turns a `1 MΩ` grid leak into a `1 mΩ` short! |
| **Preprocessors (Stage 2)** | `IncludesPreprocessor`, `IfPreprocessor`, `SweepsPreprocessor` — expand files, conditionals, and sweeps before reading. | Photocopying and stapling all referenced appendices into one binder. |
| **`SpiceStatementsOrderer`** | Stage 3 two-pass sorter hoisting `.PARAM`, `.FUNC`, `.MODEL`, and `.SUBCKT` ahead of components (`R`, `Q`, `X`). | Reading all recipe definitions at the bottom of the page before chopping! |
| **Subcircuit Flattening (`X1.*`)** | Expanding `X1 in mid LP_STAGE` into flat global entities (`X1.R1`, `X1.C1`) with internal nodes prefixed (`X1.mid`). | Expanding a "Wheel Assembly" callout into individual flat bolts & spokes. |
| **Lexical Child Scope** | Private parameter table created per `X` instance so `X1`'s `R=2k` and `X2`'s `R=6k` never collide! | Local function variables in C# — calling `Foo(2)` doesn't overwrite `Foo(6)`! |
| **Zero-Alloc `"TIME"` Binding** | Stage 4 binds `"TIME"` once to a C# lambda `() => method.Time`, avoiding string lookup on every `.TRAN` step! | Wiring a live wall-clock wire directly into your calculator! |
| **Ground-BFS (Breadth-First Search)** | Graph walk starting at node `"0"` across DC-conducting parts to verify every node has a DC path to Ground! | Pouring green dye into Ground `"0"` to see which pipes stay dry (floating!). |
| **`CircuitInspector`** | C# API inspecting compiled component names, node connections, and subcircuit expansions without running `.TRAN`. | An X-ray scanner letting C# inspect your flattened circuit before simulating! |
| **`SmokeTester.QuickCheck()`** | One-line C# sanity checker verifying `.OP` convergence, finite node voltages, and zero smoke/floating errors! | A pre-flight checklist before hitting the main power switch! |

</details>

---

## Visual Summary: How to Read Both Lab 13 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 13 5-Stage `SpiceCompiler` Pipeline Plot](../figures/solver-lab-13-parser-compiler-pipeline-plot.svg) | End-to-end horizontal/staged flow from raw `.cir` text through Stage 1 (Lexer/AST), Stage 2 (Preprocessors), Stage 3 (Two-Phase Hoisting & `X`-Flattening), Stage 4 (Scoped Expressions & `TIME`), and Stage 5 (Ground-BFS Linter & `SpiceSharpModel`). | Follow the data transformation at each arrow: notice how human conveniences (`.INCLUDE`, `.PARAM`, `.SUBCKT`) completely disappear by Stage 4 so Stage 5 hands `SpiceSharp` a pure flat `Circuit`! |
| [Lab 13 Lexical Scope Flattening & Ground-BFS Diagram](../figures/solver-lab-13-parser-compiler-pipeline-diagram.svg) | **Left:** Exact flattening X-ray of our runnable `X1` (`R = 2 kΩ`) and `X2` (`R = 6 kΩ`) instances using out-of-order `.PARAM Rbase=2k`, plus the red **Line-1 Title & `1M vs 1MEG`** warning box! **Right:** Two **Ground-BFS Reachability Graphs** comparing a Healthy Grounded Circuit (all green!) vs. a Floating Capacitive Divider (`mid!` painted Red because `C1` & `C2` block DC!). | Right: trace the BFS wave outward from `"0"` — solid green lines conduct DC (`V1`, `R1`, `R2`), while dashed red lines (`C1`, `C2`) stop the DC wave cold, exposing `mid!` instantly! |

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

![Solver Lab 13 diagram illustrating out-of-order PARAM hoisting and isolated X1/X2 lexical flattening on the left, paired with the Stage 5 Ground-BFS floating-node linter on the right.](../figures/solver-lab-13-parser-compiler-pipeline-diagram.svg)

| Stage | Key `SpiceSharpParser` Classes | Subtle Under-the-Hood Rule Every User Should Know |
| :---: | --- | --- |
| **1. Lexer & AST** | `SpiceLexer`, `SingleSpiceNetlistParser` | **Line 1 is ALWAYS the Netlist Title!** And SPICE suffixes are case-insensitive: `1m` and `1M` both mean **`1e-3` (`milli`)** — write **`1MEG`** for `1e6`! |
| **2. Preprocessor** | `IncludesPreprocessor`, `IfPreprocessor`, `SweepsPreprocessor` | Inlines `.INCLUDE` / `.LIB` files, prunes false `.IF/.ELSE` blocks, and expands `.STEP` / `.MC` runs. |
| **3. Orderer & `X`-Flatten** | `SpiceStatementsOrderer`, `SubcircuitGenerator` | **Order doesn't matter in SPICE!** `.PARAM`, `.FUNC`, `.MODEL`, and `.SUBCKT` cards are hoisted and executed *before* `R1`, `Q1`, `X1`! Each `X1` prefixes internal nodes (`X1.mid`) and components (`X1.R1`). |
| **4. Scoped Expressions** | `ExpressionFeaturesReader`, `TransientControl` | `X1 in mid LP R={Rbase*3}` creates an isolated child scope so `X1`'s `R` never overwrites `X2`'s `R`. And in `.TRAN`, `"TIME"` binds **once** to `() => method.Time` (zero per-iteration allocations!). |
| **5. Inspection & Linting** | `CircuitInspector`, `SmokeTester` | Walks DC-conducting branches from Ground `"0"` via Breadth-First Search (BFS) to spot floating capacitor midpoints and bad bias points ([Circuit Inspection](circuit-inspection.md)). |

---

## Slow-Motion Freeze-Frame: Watch `Two-Stage Subcircuit Pipeline Demo` Flatten Line by Line!

Trace our exact C# Quickstart netlist through all 5 stages:

```text
Input Text (10 lines):
  Line 1: Two-Stage Subcircuit Pipeline Demo   --> Stage 1 stores AST.Title = "Two-Stage..."
  Line 2: V1 in 0 6
  Line 3: X1 in mid DIV Rtop={Rbase}
  Line 4: X2 mid out DIV Rtop={Rbase * 2}
  Lines 5-8: .SUBCKT DIV a b Rtop=1k ... .ENDS
  Line 9: .PARAM Rbase=1k                      --> Written LAST, hoisted FIRST in Stage 3!

Stage 3 & 4 Flattening Output (5 flat SpiceSharp Entities!):
  1. VoltageSource("V1",    "in",  "0",   6.0)
  2. Resistor     ("X1.R1", "in",  "mid", 1000.0)   <-- Child Scope X1: Rtop = Rbase = 1,000 Ω!
  3. Resistor     ("X1.R2", "mid", "0",   2000.0)   <-- Port 'b' mapped -> global "mid"!
  4. Resistor     ("X2.R1", "mid", "out", 2000.0)   <-- Child Scope X2: Rtop = Rbase*2 = 2,000 Ω!
  5. Resistor     ("X2.R2", "out", "0",   2000.0)   <-- Port 'b' mapped -> global "out"!

Stage 5 Ground-BFS & SmokeTester:
  • BFS from "0": visits "in" (via V1), "mid" (via X1.R2), "out" (via X2.R2) -> ALL 3 REACHABLE!
  • Solved .OP:   V(in) = 6.000 V,  V(mid) = 3.429 V,  V(out) = 1.714 V  -->  SmokeTester PASS!
```

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Title on Line 1 + `1MEG` + Grounded Nodes
- **What's happening:** Every stage succeeds cleanly; `result.Success == true`, zero diagnostics, and `SmokeTester.QuickCheck` passes!
- **What you measure:** Exact flattened entities (`V1`, `X1.R1`, `X1.R2`, `X2.R1`, `X2.R2`) and exact voltages!

### Scenario 2 — Beginner Mistake #1: Putting `V1 in 0 5` on Line 1 (Forgetting the Title Line!)
- **What goes wrong:** You copy a snippet into `CompileText("V1 in 0 5\nR1 in 0 1k\n.OP\n.END")` with NO title line!
- **What you actually see:** Stage 1 happily stores `"V1 in 0 5"` as `AST.Title`! Your compiled `Circuit` contains **ONLY `R1`** — ZERO power supplies — so every single voltage comes back **`0.000 V`** with zero compiler errors!
- **The 1-step fix:** ALWAYS put a descriptive title (or `* comment` / blank title line) on **Line 1** of every SPICE netlist!

### Scenario 3 — Beginner Mistake #2: Writing `RG g 0 1M` Instead of `1MEG`!
- **What goes wrong:** You want a `1,000,000 Ω` guitar/tube grid-leak resistor, so you write `1M`!
- **What you actually see:** Stage 1 parses `1M` as **`0.001 Ω` (1 milliohm — a dead short to Ground!!)**! Your input signal drops to `0.00001 V` and you waste an hour debugging your amplifier!
- **The 1-step fix:** ALWAYS write **`1MEG`** (or `1e6`) for megaohms and megahertz (`10MEG` for `10 MHz`)!

### Scenario 4 — Beginner Mistake #3: Series Capacitors `C1 in mid 1u` + `C2 mid 0 1u` With No DC Bleed!
- **What goes wrong:** You build an AC capacitive voltage divider leaving node `mid` touching ONLY capacitors.
- **What you actually see:** Stage 5 Ground-BFS cannot cross capacitors (`0 S` at DC), painting `mid` **Red (Unreachable!)**, and `.OP` hits a singular matrix unless `Gmin` rescues it!
- **The 1-step fix:** Add a high-value DC bleed resistor (`Rbleed mid 0 100MEG`) so Stage 5 BFS reaches `mid` cleanly without loading AC signals!

---

## 2. Guided Exercises in Interactive Lab 13

Open [solver-lab-13-parser-compiler-pipeline.html](../interactive/solver-lab-13-parser-compiler-pipeline.html) and try:

1. **Trace Subcircuit Flattening & Out-of-Order `.PARAM`:** Click **Story 1** and **Story 2**. Notice `.PARAM Rbase=2k` sits at the very bottom of the `.cir` file, yet Stage 3 hoists it to Pass A and flattens `X1.R1 = 2000 Ω` and `X2.R1 = 6000 Ω` cleanly!
2. **Trigger Classic SPICE Bug #1 (Missing Title Line):** Click **Story 3** (`Missing Title Bug!` preset, Stage 1). Putting `V1 in 0 5` on Line 1 makes the parser store `"V1 in 0 5"` as `AST.Title` — leaving a dead circuit with zero voltage sources!
3. **Trigger Classic SPICE Bug #2 (Floating Capacitive Divider):** Click **Story 4** (`Floating Cap Island!` preset, Stage 5). Watch the Ground-BFS reachability graph color `mid` **Red (`Unreachable!`)** because capacitors `C1` and `C2` block DC — reminding you to add a `100MEG` DC bleed resistor!

---

## 3. Run It Yourself in SPICE & C#

### A. Out-of-Order `.PARAM` + Two Parameterized `X` Subcircuit Instances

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 13 - Out...` | **Title line.** Always Line 1 so `V1` is parsed as a real component! |
| **2** | `V1 in 0 PULSE(...)` | `5 V` step pulse feeding our 2-stage low-pass cascade. |
| **3–4** | `X1` & `X2` (`LP_STAGE`) | Two instances of the same `.SUBCKT`, each getting its own private child parameter scope (`R = 2k` vs `R = 6k`)! |
| **6–9** | `.SUBCKT LP_STAGE ... .ENDS` | Reusable template with default `R=1k, C=100n` (overridden by `X1` and `X2`!). |
| **12** | `.PARAM Rbase=2k` | Placed at the bottom on purpose — Stage 3 hoists it BEFORE evaluating `X1` and `X2`! |
| **13–14** | `.TRAN 50u 3.5m` & `.MEAS` | Simulates the flattened 2-stage RC ladder and verifies `V(out)` at `3.5 ms`! |
| **15** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Compile, Inspect Flattened Entities & Run `SmokeTester`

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

## 4. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why did `1M` give `0.001 Ω` (a near short-circuit!) when I meant `1 MΩ`?**
  Historical 1973 SPICE ran on uppercase-only punch cards, so `m` and `M` both meant `milli` (`1e-3`), while `MEG` meant `mega` (`1e6`)! Always write **`1MEG`** for megaohms or megahertz.
- **2. What happens to internal node names (like `n_int`) inside a `.SUBCKT` when I instantiate `X1` and `X2`?**
  If `n_int` is NOT listed in the `.SUBCKT` port header, Stage 3 prefixes it automatically into **`X1.n_int`** and **`X2.n_int`** so the two instances never short-circuit together! (Except Ground `"0"` and `.GLOBAL` rails, which stay shared across every subcircuit!)
- **3. How do I check compiler warnings and errors cleanly in C#?**
  Always inspect `result.Success` and loop over `result.Diagnostics` (`Severity`, `Code`, `Message`, `LineNumber`) — `SpiceCompiler` reports structured diagnostic codes with exact source line numbers!
- **4. Where do I go next after finishing the Compiler Pipeline in Lab 13?**
  - Continue straight into **Track 6**: [Lab 14: `FixedTrap` vs. `Gear / BDF2` L-Stability](solver-lab-14-bdf2-l-stability-junior-guide.md) and [Lab 15: Running Adaptive LTE `.TRAN` Live on a `48 kHz` Audio Clock](solver-lab-15-live-adaptive-tran-junior-guide.md)!
  - Browse the [All 17 Under-the-Hood Solver Labs Hub](spicesharp-under-the-hood-junior-labs.md) and our [19 Vacuum-Tube & Real-Time `.TRAN` SPICE Junior Labs](tube-circuits-junior-labs.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** You pass `"V1 in 0 12\nR1 in 0 1k\n.OP\n.END"` to `SpiceCompiler.CompileText()`. Why is `V(in)` equal to `0.000 V` instead of `12.0 V`?
   - *Peek:* Because **Line 1 is ALWAYS parsed as the Netlist Title**! `"V1 in 0 12"` became the title string instead of a voltage source!
2. **Puzzle 2:** What resistance in Ohms does `R1 a b 4.7M` compile to in SPICE?
   - *Peek:* **`0.0047 Ω`** (`4.7 milliohms`), NOT `4.7 megaohms`! You must write **`4.7MEG`** for `4,700,000 Ω`!
3. **Puzzle 3:** In `X1 in mid LP R={Rbase}` and `X2 mid out LP R={Rbase*3}` with `.PARAM Rbase=2k` at the very bottom, why doesn't Stage 3 fail with `"Unknown parameter Rbase"`?
   - *Peek:* Because **`SpiceStatementsOrderer`** hoists all `.PARAM`, `.FUNC`, `.MODEL`, and `.SUBCKT` cards into Pass A *before* instantiating `X1` and `X2`!
4. **Puzzle 4:** Why does Stage 5's Ground-BFS Linter mark node `mid` as unreachable in `V1 in 0 5` → `C1 in mid 1u` → `C2 mid 0 1u`?
   - *Peek:* Capacitors are open circuits at DC, so BFS cannot cross `C1` or `C2` from Ground `"0"` — proving `mid` is a floating DC island needing a bleed resistor!
