"""Generate a self-contained, offline animated HTML vacuum-tube explorer in src/docs/interactive/."""
import json
from pathlib import Path

from plotting import ROOT, load

INTERACTIVE_DIR = ROOT / "src/docs/interactive"


def _round_nested(obj, digits=4):
    if isinstance(obj, float):
        return round(obj, digits)
    if isinstance(obj, list):
        return [_round_nested(x, digits) for x in obj]
    if isinstance(obj, dict):
        return {k: _round_nested(v, digits) for k, v in obj.items()}
    return obj


def _build_payload():
    explorer = load("tube-explorer")
    ecc83_detail = load("tube-ecc83-detail")
    transfers = load("tube-transfers")
    triode_cmp = load("tube-triode-compare")
    pentode_det = load("tube-pentode-detail")
    amp1 = load("tube-ecc83-12bh7a")
    amp2 = load("tube-ecc83-el84")
    harmonics = load("tube-harmonics")

    # Trim amplifier transient arrays to the steady-state 2-cycle display window (~200 pts)
    def trim_tran(rows, t0_s, t1_s):
        sub = [r for r in rows if t0_s - 1e-6 <= r[0] <= t1_s + 1e-6]
        if len(sub) > 220:
            step = max(1, len(sub) // 220)
            sub = sub[::step] + ([sub[-1]] if sub[-1] != sub[::step][-1] else [])
        return [[round(r[0] * 1e3, 4), round(r[1] * 1e3, 3), round(r[2], 4)] for r in sub]

    payload = {
        "tubes": _round_nested(explorer["tubes"], 3),
        "ecc83Detail": _round_nested(ecc83_detail, 3),
        "transfers": _round_nested(transfers, 3),
        "triodeCompare": _round_nested(triode_cmp, 3),
        "pentodeDetail": _round_nested(pentode_det, 3),
        "harmonics": _round_nested(harmonics, 4),
        "amps": {
            "ecc83_12bh7a": {
                "title": "ECC83 + 12BH7A Two-Stage Amplifier",
                "file": "circuits/vacuum-tubes/ecc83-12bh7a.cir",
                "subtitle": "Direct-coupled ECC83 common-cathode stage driving a 12BH7A cathode follower (B+ = 250 V, 40 mVpp @ 1 kHz)",
                "outLabel": "V(output)",
                "ac": [[round(r[0], 2), round(r[1], 3)] for r in amp1["ac"]],
                "tran": trim_tran(amp1["tran"], 1e-3, 3e-3),
                "meas": _round_nested(amp1["measurements"], 4),
            },
            "ecc83_el84": {
                "title": "ECC83 + EL84 Single-Ended Amplifier (8 Ω)",
                "file": "circuits/vacuum-tubes/ecc83-el84-single-ended.cir",
                "subtitle": "ECC83 preamp RC-coupled to parafeed Class A1 EL84 driving an 8 Ω speaker via 5.2 kΩ : 8 Ω transformer (100 mVpp @ 1 kHz)",
                "outLabel": "V(speaker)",
                "ac": [[round(r[0], 2), round(r[1], 3)] for r in amp2["ac"]],
                "tran": trim_tran(amp2["tran"], 2e-3, 4e-3),
                "meas": _round_nested(amp2["measurements"], 4),
            },
        },
    }
    return payload


HTML_TEMPLATE = r"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1" />
<title>SpiceSharpParser — Interactive Vacuum Tube Explorer</title>
<style>
  :root {
    --bg: #f6f8fa;
    --surface: #ffffff;
    --surface-2: #eef3f6;
    --border: #d4dfe6;
    --grid: #e3ecf1;
    --fg: #17324d;
    --muted: #4b657a;
    --teal: #087e83;
    --teal-soft: rgba(8, 126, 131, 0.14);
    --orange: #b65324;
    --orange-soft: rgba(182, 83, 36, 0.16);
    --indigo: #4a5a96;
    --forest: #2b7a56;
    --secondary: #60899f;
    --danger: #c0392b;
    --ok: #1f7a4c;
    --shadow: 0 1px 3px rgba(23, 50, 77, 0.06);
  }
  [data-theme="dark"] {
    --bg: #0e1720;
    --surface: #15212d;
    --surface-2: #1c2c3b;
    --border: #2a3e50;
    --grid: #223444;
    --fg: #e7f0f7;
    --muted: #93adc2;
    --teal: #2ec4c9;
    --teal-soft: rgba(46, 196, 201, 0.18);
    --orange: #f08a4b;
    --orange-soft: rgba(240, 138, 75, 0.2);
    --indigo: #8ba0f2;
    --forest: #55c48e;
    --secondary: #6894ad;
    --danger: #ef6c5d;
    --ok: #52c98d;
    --shadow: 0 2px 8px rgba(0, 0, 0, 0.3);
  }
  * { box-sizing: border-box; }
  body {
    margin: 0;
    font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "DejaVu Sans", Arial, sans-serif;
    background: var(--bg);
    color: var(--fg);
    line-height: 1.45;
    font-size: 14px;
  }
  header {
    background: var(--surface);
    border-bottom: 1px solid var(--border);
    padding: 14px 20px;
    position: sticky;
    top: 0;
    z-index: 20;
  }
  .header-inner {
    max-width: 1260px;
    margin: 0 auto;
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
  }
  h1 {
    margin: 0;
    font-size: 18px;
    font-weight: 700;
    letter-spacing: -0.01em;
  }
  .subtitle {
    margin: 2px 0 0;
    font-size: 12.5px;
    color: var(--muted);
  }
  .tabs {
    display: flex;
    flex-wrap: wrap;
    gap: 6px;
    align-items: center;
  }
  .btn {
    appearance: none;
    border: 1px solid var(--border);
    background: var(--surface-2);
    color: var(--fg);
    border-radius: 6px;
    padding: 6px 11px;
    font-size: 12.5px;
    font-weight: 600;
    cursor: pointer;
    transition: background 0.12s, border-color 0.12s, color 0.12s;
  }
  .btn:hover { border-color: var(--teal); }
  .btn.active {
    background: var(--teal);
    border-color: var(--teal);
    color: #fff;
  }
  [data-theme="dark"] .btn.active { color: #07191b; }
  .btn.accent {
    background: var(--orange);
    border-color: var(--orange);
    color: #fff;
  }
  [data-theme="dark"] .btn.accent { color: #1a0d05; }
  .btn-sm { padding: 4px 9px; font-size: 12px; }
  main {
    max-width: 1260px;
    margin: 0 auto;
    padding: 16px 20px 36px;
  }
  .tab-panel { display: none; }
  .tab-panel.active { display: block; }
  .card {
    background: var(--surface);
    border: 1px solid var(--border);
    border-radius: 10px;
    padding: 14px 16px;
    box-shadow: var(--shadow);
  }
  .grid-2 {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 14px;
  }
  .grid-main {
    display: grid;
    grid-template-columns: minmax(0, 1.32fr) minmax(0, 1fr);
    gap: 14px;
  }
  @media (max-width: 960px) {
    .grid-2, .grid-main { grid-template-columns: 1fr; }
  }
  .chip-bar {
    display: flex;
    flex-wrap: wrap;
    gap: 6px;
    align-items: center;
    margin-bottom: 12px;
  }
  .chip-group-label {
    font-size: 11.5px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    color: var(--muted);
    margin-right: 2px;
  }
  .chip {
    border: 1px solid var(--border);
    background: var(--surface);
    color: var(--fg);
    border-radius: 999px;
    padding: 4px 10px;
    font-size: 12px;
    font-weight: 600;
    cursor: pointer;
  }
  .chip:hover { border-color: var(--teal); }
  .chip.active {
    background: var(--teal);
    border-color: var(--teal);
    color: #fff;
  }
  [data-theme="dark"] .chip.active { color: #07191b; }
  .kpi-row {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(138px, 1fr));
    gap: 10px;
    margin-bottom: 14px;
  }
  .kpi {
    background: var(--surface);
    border: 1px solid var(--border);
    border-radius: 8px;
    padding: 9px 12px;
  }
  .kpi-label { font-size: 11.5px; color: var(--muted); }
  .kpi-val {
    font-size: 17px;
    font-weight: 700;
    font-variant-numeric: tabular-nums;
    margin-top: 2px;
  }
  .kpi-sub { font-size: 11.5px; color: var(--muted); font-variant-numeric: tabular-nums; }
  .panel-head {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
    margin-bottom: 10px;
  }
  .panel-title { font-size: 14.5px; font-weight: 700; margin: 0; }
  .panel-sub { font-size: 12px; color: var(--muted); margin: 2px 0 0; }
  .controls {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
    gap: 10px 14px;
    background: var(--surface-2);
    border-radius: 8px;
    padding: 10px 12px;
    margin-top: 10px;
  }
  .ctrl label {
    display: flex;
    justify-content: space-between;
    font-size: 12px;
    color: var(--muted);
    margin-bottom: 3px;
    font-variant-numeric: tabular-nums;
  }
  .ctrl label strong { color: var(--fg); }
  .ctrl input[type="range"] {
    width: 100%;
    accent-color: var(--teal);
    cursor: pointer;
  }
  canvas {
    display: block;
    width: 100%;
    border-radius: 6px;
  }
  .badge {
    display: inline-block;
    padding: 2px 8px;
    border-radius: 999px;
    font-size: 11.5px;
    font-weight: 700;
    font-variant-numeric: tabular-nums;
  }
  .badge-ok { background: var(--teal-soft); color: var(--teal); }
  .badge-warn { background: var(--orange-soft); color: var(--orange); }
  .readout {
    display: flex;
    flex-wrap: wrap;
    gap: 12px;
    font-size: 12px;
    color: var(--muted);
    font-variant-numeric: tabular-nums;
    margin-top: 8px;
    padding-top: 8px;
    border-top: 1px solid var(--border);
  }
  .readout strong { color: var(--fg); }
  table {
    width: 100%;
    border-collapse: collapse;
    font-size: 13px;
    font-variant-numeric: tabular-nums;
  }
  th, td {
    text-align: left;
    padding: 8px 10px;
    border-bottom: 1px solid var(--border);
  }
  th { font-size: 12px; color: var(--muted); font-weight: 700; }
  td.num, th.num { text-align: right; }
  tbody tr { cursor: pointer; }
  tbody tr:hover { background: var(--surface-2); }
  .ok-text { color: var(--ok); font-weight: 700; }
  footer {
    max-width: 1260px;
    margin: 0 auto;
    padding: 0 20px 28px;
    font-size: 12px;
    color: var(--muted);
  }
</style>
</head>
<body>
<header>
  <div class="header-inner">
    <div>
      <h1>SpiceSharpParser — Vacuum Tube Interactive Explorer</h1>
      <p class="subtitle">Real SpiceSharp .DC / .OP / .AC / .TRAN data for all 12 built-in tubes &amp; both amplifier circuits (offline, zero external dependencies)</p>
    </div>
    <div class="tabs">
      <button class="btn active" data-tab="plate">Plate &amp; Animated Load Line</button>
      <button class="btn" data-tab="vgvp">Grid vs. Plate &amp; ECC83</button>
      <button class="btn" data-tab="transfer">Transfer, Screen &amp; gm</button>
      <button class="btn" data-tab="harmonics">Harmonics (.FOUR)</button>
      <button class="btn" data-tab="amps">Amplifier Circuits</button>
      <button class="btn" data-tab="score">12-Tube Scorecard</button>
      <button class="btn btn-sm" id="themeBtn" title="Toggle light/dark theme">Theme</button>
    </div>
  </div>
</header>

<main>
  <!-- TAB 1: PLATE CURVES + ANIMATED CLASS A LOAD LINE -->
  <section id="tab-plate" class="tab-panel active">
    <div class="chip-bar" id="tubeChips"></div>
    <div class="kpi-row" id="tubeKpis"></div>

    <div class="grid-main">
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title" id="plateTitle">Plate Curves &amp; Animated Class A Load Line</h2>
            <p class="panel-sub" id="plateSub"></p>
          </div>
          <div style="display:flex;gap:6px;flex-wrap:wrap;align-items:center;">
            <div id="pentModeWrap" style="display:none;gap:4px;">
              <button class="btn btn-sm active" id="modePent">Pentode (Vg2=250V)</button>
              <button class="btn btn-sm" id="modeTri">Triode (G2=P)</button>
            </div>
            <button class="btn btn-sm accent" id="animToggle">Pause</button>
            <button class="btn btn-sm" id="animSpeed">1x</button>
          </div>
        </div>
        <canvas id="plateCanvas" style="height:365px;"></canvas>
        <div class="controls">
          <div class="ctrl">
            <label><span>Supply B+</span><strong id="lblBplus">300 V</strong></label>
            <input type="range" id="slBplus" min="100" max="450" step="5" value="300" />
          </div>
          <div class="ctrl">
            <label><span>Load R<sub>L</sub></span><strong id="lblRL">100 k&Omega;</strong></label>
            <input type="range" id="slRL" min="500" max="250000" step="500" value="100000" />
          </div>
          <div class="ctrl">
            <label><span>Grid Bias V<sub>g0</sub></span><strong id="lblVg0">-1.5 V</strong></label>
            <input type="range" id="slVg0" min="-10" max="0" step="0.1" value="-1.5" />
          </div>
          <div class="ctrl">
            <label><span>Input Drive V<sub>in,pk</sub></span><strong id="lblVin">1.0 V</strong></label>
            <input type="range" id="slVin" min="0" max="4" step="0.05" value="1.0" />
          </div>
        </div>
        <div class="readout" id="plateReadout"></div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Live Animated Class A Waveforms</h2>
            <p class="panel-sub">Instantaneous v<sub>g</sub>(t), inverted v<sub>a</sub>(t) &amp; i<sub>a</sub>(t) solved on the SpiceSharp plate curves</p>
          </div>
          <span class="badge badge-ok" id="clipBadge">Class A Linear</span>
        </div>
        <canvas id="scopeCanvas" style="height:365px;"></canvas>
        <div class="readout" id="scopeReadout"></div>
        <div style="margin-top:10px;font-size:12px;color:var(--muted);">
          Drag <strong>Input Drive</strong> or <strong>Grid Bias</strong> to watch live Class A inversion, cutoff compression (bottom of load line), and positive-grid overload (V<sub>g</sub> &gt; 0 V).
        </div>
      </div>
    </div>
  </section>

  <!-- TAB 2: GRID VS PLATE VOLTAGE, CONSTANT-I & ECC83 DETAIL -->
  <section id="tab-vgvp" class="tab-panel">
    <div class="grid-2">
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">ECC83 Plate Voltage vs. Grid Voltage (V<sub>a</sub> vs. V<sub>g</sub>)</h2>
            <p class="panel-sub">Common-cathode stage at B+ = 250 V for R<sub>p</sub> = 47 k&Omega;, 100 k&Omega;, 220 k&Omega;</p>
          </div>
        </div>
        <canvas id="eccStageCanvas" style="height:285px;"></canvas>
        <div class="readout" id="eccStageReadout">Hover curve to inspect V<sub>a</sub> and local stage gain |dV<sub>a</sub>/dV<sub>g</sub>|.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title" id="constITitle">ECC83 Constant-Current Contours (V<sub>g</sub> vs. V<sub>a</sub>)</h2>
            <p class="panel-sub">Constant I<sub>a</sub> lines; slope &Delta;V<sub>a</sub> / |&Delta;V<sub>g</sub>| directly equals &mu;</p>
          </div>
          <div style="display:flex;gap:4px;">
            <button class="btn btn-sm active" id="ciEcc83">ECC83 Family</button>
            <button class="btn btn-sm" id="ciCompare">Compare 6 Triodes</button>
          </div>
        </div>
        <canvas id="constICanvas" style="height:285px;"></canvas>
        <div class="readout" id="constIReadout">Hover to inspect plate and grid voltage along constant-current lines.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">ECC83 Small-Signal Parameters vs. I<sub>a</sub> (V<sub>a</sub> = 250 V)</h2>
            <p class="panel-sub">Exact 1 Hz .AC extraction: g<sub>m</sub> (left, mS), r<sub>p</sub> (right, k&Omega;) &amp; &mu; (right)</p>
          </div>
        </div>
        <canvas id="eccSsCanvas" style="height:285px;"></canvas>
        <div class="readout" id="eccSsReadout">Hover to read exact g<sub>m</sub>, r<sub>p</sub>, and &mu; = g<sub>m</sub>&middot;r<sub>p</sub> at any plate current.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Triode Stage Transfer Comparison (V<sub>a</sub> vs. V<sub>g</sub>)</h2>
            <p class="panel-sub">High-&mu; ECC83 (100 k&Omega;) vs. medium-&mu; ECC81, 6SN7GT, ECC82, 12BH7A (22 k&Omega;) at B+ = 250 V</p>
          </div>
        </div>
        <canvas id="triStageCanvas" style="height:285px;"></canvas>
        <div class="readout" id="triStageReadout">Hover to compare grid-swing headroom and inverting gain across triodes.</div>
      </div>
    </div>
  </section>

  <!-- TAB 3: TRANSFER, SCREEN & SMALL-SIGNAL GM -->
  <section id="tab-transfer" class="tab-panel">
    <div class="grid-2">
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Multi-Voltage Transfer Curves (I<sub>a</sub> vs. V<sub>g</sub>)</h2>
            <p class="panel-sub" id="multiTrSub">Swept across plate voltage V<sub>a</sub> (or screen voltage V<sub>g2</sub> for EL34)</p>
          </div>
          <div style="display:flex;gap:4px;flex-wrap:wrap;" id="multiTrBtns"></div>
        </div>
        <canvas id="multiTrCanvas" style="height:290px;"></canvas>
        <div class="readout" id="multiTrReadout">Hover to inspect plate current at each supply voltage.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Transconductance g<sub>m</sub> vs. Plate Current I<sub>a</sub></h2>
            <p class="panel-sub">Orange dots mark each tube's typical manufacturer datasheet g<sub>m</sub></p>
          </div>
          <div style="display:flex;gap:4px;">
            <button class="btn btn-sm active" id="gmTriBtn">6 Triodes</button>
            <button class="btn btn-sm" id="gmPentBtn">5 Power Tubes</button>
          </div>
        </div>
        <canvas id="gmCanvas" style="height:290px;"></canvas>
        <div class="readout" id="gmReadout">Hover to compare g<sub>m</sub> scaling with I<sub>a</sub> across tube families.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Positive Grid Conduction (I<sub>g</sub> for V<sub>g</sub> &gt; 0)</h2>
            <p class="panel-sub">Smooth I<sub>g1</sub>&middot;max(V<sub>gk</sub>, 0)<sup>1.5</sup> grid loading across triodes and power tubes</p>
          </div>
        </div>
        <canvas id="gridICanvas" style="height:270px;"></canvas>
        <div class="readout" id="gridIReadout">Zero grid current for V<sub>g</sub> &le; 0 V; rises smoothly above 0 V.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Pentode Screen Current &amp; V<sub>g2</sub> Control</h2>
            <p class="panel-sub" id="pentDetSub">Switch between EL84/EL34 I<sub>a</sub> &amp; I<sub>g2</sub>, EL34 across V<sub>g2</sub>, and all-5 triode-strapped</p>
          </div>
          <div style="display:flex;gap:4px;flex-wrap:wrap;">
            <button class="btn btn-sm active" id="pdScreen">I<sub>a</sub> &amp; I<sub>g2</sub></button>
            <button class="btn btn-sm" id="pdVg2">EL34 vs V<sub>g2</sub></button>
            <button class="btn btn-sm" id="pdTriode">All-5 Triode</button>
          </div>
        </div>
        <canvas id="pentDetCanvas" style="height:270px;"></canvas>
        <div class="readout" id="pentDetReadout">Simulated directly from KOREN_PENTODE presets.</div>
      </div>
    </div>
  </section>

  <!-- TAB 4: HARMONICS (.FOUR) -->
  <section id="tab-harmonics" class="tab-panel">
    <div class="grid-2">
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">All 12 Tubes: Class A H2 vs. H3 (.FOUR 1 kHz)</h2>
            <p class="panel-sub">Triodes show pure H2 dominance; power pentodes add H3 until triode-strapped</p>
          </div>
          <div style="display:flex;gap:4px;">
            <button class="btn btn-sm active" id="hModePent">Pentode Mode</button>
            <button class="btn btn-sm" id="hModeTri">Power Triode (G2=P)</button>
          </div>
        </div>
        <canvas id="harm12Canvas" style="height:285px;"></canvas>
        <div class="readout" id="harm12Readout">Teal = H2 (2nd harmonic), Orange = H3 (3rd harmonic), ~40% Class A bias drive.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">ECC83 Harmonics vs. Input Drive (0.05 &ndash; 2.2 V<sub>pk</sub>)</h2>
            <p class="panel-sub">B+ = 250 V, R<sub>p</sub> = 100 k&Omega;, R<sub>g</sub> = 100 k&Omega;, V<sub>g0</sub> = &minus;1.5 V</p>
          </div>
        </div>
        <canvas id="harmEccCanvas" style="height:285px;"></canvas>
        <div class="readout" id="harmEccReadout">Hover to inspect exact H2, H3, H4, H5 and THD vs. grid drive.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">EL34 Pentode vs. Triode Harmonics vs. Load R<sub>L</sub></h2>
            <p class="panel-sub">Classic Mullard H2 null (0.13% with 180&deg; phase flip) near R<sub>L</sub> &approx; 1.45 k&Omega;</p>
          </div>
        </div>
        <canvas id="harmEl34Canvas" style="height:285px;"></canvas>
        <div class="readout" id="harmEl34Readout">Hover to inspect pentode H2, H3, phase &amp; output power vs. triode-strapped THD.</div>
      </div>

      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Push-Pull H2 Cancellation &amp; EL84 Amp Distortion</h2>
            <p class="panel-sub">Compare single-ended vs. balanced push-pull EL34 or ECC83+EL84 amp vs. 8 &Omega; power</p>
          </div>
          <div style="display:flex;gap:4px;">
            <button class="btn btn-sm active" id="hSubPP">SE vs. Push-Pull</button>
            <button class="btn btn-sm" id="hSubAmp">EL84 Amp vs. Watts</button>
          </div>
        </div>
        <canvas id="harmPpCanvas" style="height:285px;"></canvas>
        <div class="readout" id="harmPpReadout">Balanced push-pull cancels H2 (6.07% &rarr; 0.0003%) and H4 while keeping H3 unchanged.</div>
      </div>
    </div>
  </section>

  <!-- TAB 5: AMPLIFIER CIRCUITS (.AC + ANIMATED .TRAN) -->
  <section id="tab-amps" class="tab-panel">
    <div class="chip-bar">
      <button class="btn active" id="ampSel1">ECC83 + 12BH7A Two-Stage</button>
      <button class="btn" id="ampSel2">ECC83 + EL84 Single-Ended (8 &Omega;)</button>
      <label style="margin-left:auto;display:flex;align-items:center;gap:6px;font-size:12.5px;color:var(--muted);cursor:pointer;">
        <input type="checkbox" id="ampDbChk" /> Show AC gain in dB
      </label>
      <button class="btn btn-sm accent" id="ampAnimBtn">Pause .TRAN</button>
    </div>
    <div class="kpi-row" id="ampKpis"></div>
    <div class="grid-2">
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">.AC Frequency Response</h2>
            <p class="panel-sub" id="ampAcSub"></p>
          </div>
        </div>
        <canvas id="ampAcCanvas" style="height:310px;"></canvas>
        <div class="readout" id="ampAcReadout">Hover to inspect gain magnitude at any frequency.</div>
      </div>
      <div class="card">
        <div class="panel-head">
          <div>
            <h2 class="panel-title">Animated .TRAN 1 kHz Waveforms</h2>
            <p class="panel-sub">Real SpiceSharp transient samples from the unmodified .cir example</p>
          </div>
        </div>
        <canvas id="ampTranCanvas" style="height:310px;"></canvas>
        <div class="readout" id="ampTranReadout"></div>
      </div>
    </div>
  </section>

  <!-- TAB 5: SCORECARD -->
  <section id="tab-score" class="tab-panel">
    <div class="card">
      <div class="panel-head">
        <div>
          <h2 class="panel-title">12-Tube Datasheet vs. SpiceSharp Verification Scorecard</h2>
          <p class="panel-sub">Click any tube row to jump directly to its animated plate curves &amp; load line.</p>
        </div>
      </div>
      <div style="overflow-x:auto;">
        <table>
          <thead>
            <tr>
              <th>Tube</th>
              <th>Type</th>
              <th>Bias Point</th>
              <th class="num">I<sub>a</sub> (Sim / DS)</th>
              <th class="num">I<sub>g2</sub> (Sim / DS)</th>
              <th class="num">g<sub>m</sub> (Sim / DS)</th>
              <th class="num">r<sub>p</sub> (Sim / DS)</th>
              <th class="num">Max Error</th>
            </tr>
          </thead>
          <tbody id="scoreBody"></tbody>
        </table>
      </div>
    </div>
  </section>
</main>

<footer>
  Generated from live <code>SpiceSharpParser</code> simulations via <code>tools/docs-figures/TubeCapture.cs</code> and <code>tools/docs-figures/html_explorer.py</code>.
</footer>

<script>
const DATA = __PAYLOAD__;

const state = {
  tab: 'plate',
  tubeName: 'ECC83',
  pentMode: 'pentode',
  animPlaying: true,
  animSpeed: 1,
  phase: 0,
  ampKey: 'ecc83_12bh7a',
  ampPlaying: true,
  ampPhase: 0,
  constIMode: 'ecc83',
  multiTrKey: 'ECC83',
  gmMode: 'triode',
  pentDetMode: 'screen',
  harmBarMode: 'pentode',
  harmRightMode: 'pp',
  hover: {}
};

const tubeByName = Object.fromEntries(DATA.tubes.map(t => [t.name, t]));

// Theme setup
function initTheme() {
  const dark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
  document.documentElement.dataset.theme = dark ? 'dark' : 'light';
}
function cssVar(name) {
  return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
}
function colors() {
  return {
    fg: cssVar('--fg'), muted: cssVar('--muted'), grid: cssVar('--grid'),
    border: cssVar('--border'), surface: cssVar('--surface'), surface2: cssVar('--surface-2'),
    teal: cssVar('--teal'), tealSoft: cssVar('--teal-soft'),
    orange: cssVar('--orange'), orangeSoft: cssVar('--orange-soft'),
    indigo: cssVar('--indigo'), forest: cssVar('--forest'),
    secondary: cssVar('--secondary'), danger: cssVar('--danger')
  };
}
function fmtRp(ohm) { return ohm >= 1000 ? (ohm / 1000).toFixed(ohm >= 10000 ? 1 : 2) + ' k\u03a9' : Math.round(ohm) + ' \u03a9'; }
function fmtNum(v) { return (Math.abs(v) < 1e-9 ? 0 : v).toString().replace('-', '\u2212'); }

function setupCanvas(canvas) {
  const dpr = Math.min(window.devicePixelRatio || 1, 2);
  const rect = canvas.getBoundingClientRect();
  const w = Math.max(100, Math.round(rect.width));
  const h = Math.max(100, Math.round(rect.height));
  if (canvas.width !== Math.round(w * dpr) || canvas.height !== Math.round(h * dpr)) {
    canvas.width = Math.round(w * dpr);
    canvas.height = Math.round(h * dpr);
  }
  const ctx = canvas.getContext('2d');
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  ctx.clearRect(0, 0, w, h);
  return { ctx, w, h };
}

function interp1(pts, x) {
  if (!pts || !pts.length) return 0;
  if (x <= pts[0][0]) return pts[0][1];
  const last = pts[pts.length - 1];
  if (x >= last[0]) return last[1];
  let lo = 0, hi = pts.length - 1;
  while (hi - lo > 1) {
    const mid = (lo + hi) >> 1;
    if (pts[mid][0] <= x) lo = mid; else hi = mid;
  }
  const [x0, y0] = pts[lo], [x1, y1] = pts[hi];
  return x1 === x0 ? y0 : y0 + (y1 - y0) * (x - x0) / (x1 - x0);
}

// 2D interpolation of Ia(Va, Vg) from SpiceSharp plate curve family
function evalTubeIa(curves, va, vg) {
  if (!curves || !curves.length) return 0;
  // curves are ordered descending by vg (0, -0.5, -1, ...)
  if (vg >= curves[0].vg) {
    // extrapolate gently above Vg=0 using top two curves
    if (curves.length >= 2) {
      const i0 = interp1(curves[0].pts, va), i1 = interp1(curves[1].pts, va);
      const dv = curves[0].vg - curves[1].vg;
      return Math.max(0, i0 + (i0 - i1) * (vg - curves[0].vg) / dv);
    }
    return interp1(curves[0].pts, va);
  }
  const last = curves[curves.length - 1];
  if (vg <= last.vg) {
    if (curves.length >= 2) {
      const prev = curves[curves.length - 2];
      const i0 = interp1(last.pts, va), i1 = interp1(prev.pts, va);
      const dv = prev.vg - last.vg;
      return Math.max(0, i0 - (i1 - i0) * (last.vg - vg) / dv);
    }
    return 0;
  }
  for (let i = 0; i < curves.length - 1; i++) {
    const cHi = curves[i], cLo = curves[i + 1];
    if (vg <= cHi.vg && vg >= cLo.vg) {
      const f = (vg - cLo.vg) / (cHi.vg - cLo.vg);
      return interp1(cLo.pts, va) * (1 - f) + interp1(cHi.pts, va) * f;
    }
  }
  return 0;
}

// Solve Ia(Va, Vg) = (B+ - Va) / RL * 1000 (mA) via bisection
function solveLoadLine(curves, bplus, rlOhm, vg) {
  const f = va => evalTubeIa(curves, va, vg) - ((bplus - va) / rlOhm) * 1000;
  let lo = 0, hi = bplus;
  const fLo = f(lo), fHi = f(hi);
  if (fLo >= 0) return { va: 0, ia: (bplus / rlOhm) * 1000 };
  if (fHi <= 0) return { va: bplus, ia: 0 };
  for (let i = 0; i < 24; i++) {
    const mid = 0.5 * (lo + hi);
    if (f(mid) > 0) hi = mid; else lo = mid;
  }
  const va = 0.5 * (lo + hi);
  return { va, ia: Math.max(0, ((bplus - va) / rlOhm) * 1000) };
}

function drawAxes(ctx, pad, w, h, xdom, xticks, ydom, yticks, xlabel, ylabel, rightAxis) {
  const c = colors();
  const pw = w - pad.l - pad.r, ph = h - pad.t - pad.b;
  const fx = x => pad.l + pw * (x - xdom[0]) / (xdom[1] - xdom[0]);
  const fy = y => pad.t + ph * (1 - (y - ydom[0]) / (ydom[1] - ydom[0]));

  ctx.font = '12px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif';
  ctx.lineWidth = 1;

  for (const yv of yticks) {
    const y = fy(yv);
    ctx.strokeStyle = yv === 0 ? c.muted : c.grid;
    ctx.beginPath(); ctx.moveTo(pad.l, y); ctx.lineTo(w - pad.r, y); ctx.stroke();
    ctx.fillStyle = c.muted;
    ctx.textAlign = 'right'; ctx.textBaseline = 'middle';
    ctx.fillText(fmtNum(yv), pad.l - 7, y);
  }

  for (const xt of xticks) {
    const val = typeof xt === 'object' ? xt.v : xt;
    const lbl = typeof xt === 'object' ? xt.l : fmtNum(xt);
    const x = fx(val);
    ctx.strokeStyle = (val === 0 && xdom[0] < 0 && xdom[1] > 0) ? c.muted : c.grid;
    ctx.beginPath(); ctx.moveTo(x, pad.t); ctx.lineTo(x, h - pad.b); ctx.stroke();
    ctx.fillStyle = c.muted;
    ctx.textAlign = 'center'; ctx.textBaseline = 'top';
    ctx.fillText(lbl, x, h - pad.b + 6);
  }

  if (rightAxis) {
    const [rmin, rmax] = rightAxis.dom;
    for (const rv of rightAxis.ticks) {
      const y = pad.t + ph * (1 - (rv - rmin) / (rmax - rmin));
      ctx.fillStyle = rightAxis.color || c.muted;
      ctx.textAlign = 'left'; ctx.textBaseline = 'middle';
      ctx.fillText(fmtNum(rv), w - pad.r + 7, y);
    }
  }

  ctx.strokeStyle = c.border;
  ctx.strokeRect(pad.l, pad.t, pw, ph);

  ctx.fillStyle = c.fg;
  ctx.font = '600 12px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif';
  ctx.textAlign = 'center'; ctx.textBaseline = 'bottom';
  if (xlabel) ctx.fillText(xlabel, pad.l + pw / 2, h - 3);
  if (ylabel) {
    ctx.textAlign = 'left'; ctx.textBaseline = 'top';
    ctx.fillText(ylabel, pad.l, 4);
  }
  return { fx, fy, pw, ph };
}

function drawPolyline(ctx, pts, fx, fy, pad, w, h, color, width, dash) {
  ctx.save();
  ctx.beginPath();
  ctx.rect(pad.l, pad.t, w - pad.l - pad.r, h - pad.t - pad.b);
  ctx.clip();
  ctx.strokeStyle = color;
  ctx.lineWidth = width;
  ctx.setLineDash(dash || []);
  ctx.lineJoin = 'round';
  ctx.beginPath();
  let started = false;
  for (const [x, y] of pts) {
    const px = fx(x), py = fy(y);
    if (!started) { ctx.moveTo(px, py); started = true; } else ctx.lineTo(px, py);
  }
  ctx.stroke();
  ctx.restore();
}

function makeTicks(min, max, count) {
  const step = (max - min) / count;
  const out = [];
  for (let i = 0; i <= count; i++) out.push(+(min + i * step).toFixed(4));
  return out;
}

function drawHaloLabel(ctx, x, y, text, color, align, bold) {
  const c = colors();
  ctx.save();
  ctx.font = `${bold ? '700 ' : '600 '}11px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif`;
  ctx.textAlign = align || 'left';
  ctx.textBaseline = 'middle';
  ctx.lineJoin = 'round';
  ctx.lineWidth = 3.5;
  ctx.strokeStyle = c.surface;
  ctx.strokeText(text, x, y);
  ctx.fillStyle = color;
  ctx.fillText(text, x, y);
  ctx.restore();
}

function drawPill(ctx, x, y, text, fg, bg, border, bounds) {
  ctx.save();
  ctx.font = '700 11.5px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif';
  const tw = ctx.measureText(text).width;
  const pw = tw + 12, ph = 20;
  let rx = x - pw / 2, ry = y - ph / 2;
  if (bounds) {
    rx = Math.max(bounds.x0 + 3, Math.min(bounds.x1 - pw - 3, rx));
    ry = Math.max(bounds.y0 + 3, Math.min(bounds.y1 - ph - 3, ry));
  }
  ctx.fillStyle = bg;
  ctx.strokeStyle = border;
  ctx.lineWidth = 1.2;
  ctx.beginPath();
  if (ctx.roundRect) ctx.roundRect(rx, ry, pw, ph, 5);
  else ctx.rect(rx, ry, pw, ph);
  ctx.fill();
  ctx.stroke();
  ctx.fillStyle = fg;
  ctx.textAlign = 'left';
  ctx.textBaseline = 'middle';
  ctx.fillText(text, rx + 6, ry + ph / 2 + 0.5);
  ctx.restore();
}

// Find last visible point of a curve inside [x0,x1] x [y0,y1] with interpolated ceiling exit
function curveExitPoint(pts, xdom, ydom) {
  const [xmin, xmax] = xdom, [ymin, ymax] = ydom;
  let lastIn = null;
  for (let i = 0; i < pts.length; i++) {
    const [x, y] = pts[i];
    const inBox = x >= xmin && x <= xmax && y >= ymin && y <= ymax;
    if (inBox) {
      lastIn = [x, y, 'in'];
    } else if (lastIn !== null && i > 0) {
      const [px, py] = pts[i - 1];
      if (y > ymax && py <= ymax) {
        const t = (ymax - py) / (y - py);
        return [px + t * (x - px), ymax, 'top'];
      }
      if (x > xmax && px <= xmax) {
        const t = (xmax - px) / (x - px);
        return [xmax, py + t * (y - py), 'right'];
      }
      break;
    }
  }
  if (lastIn && Math.abs(lastIn[0] - xmax) <= (xmax - xmin) * 0.03) return [lastIn[0], lastIn[1], 'right'];
  if (lastIn && Math.abs(lastIn[1] - ymax) <= (ymax - ymin) * 0.03) return [lastIn[0], lastIn[1], 'top'];
  return lastIn;
}

function placeCurveLabelsCanvas(ctx, entries, fx, fy, pad, w, h, xdom, ydom, rightMarginOk) {
  const placed = [];
  const boxesHit = (a, b) => a[0] < b[2] + 3 && b[0] < a[2] + 3 && a[1] < b[3] + 2 && b[1] < a[3] + 2;
  const makeBox = (x, y, text, align, bold) => {
    ctx.font = `${bold ? '700 ' : '600 '}11px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif`;
    const tw = ctx.measureText(text).width;
    const x0 = align === 'center' ? x - tw / 2 : (align === 'right' ? x - tw : x);
    return [x0, y - 7, x0 + tw, y + 7];
  };
  const ordered = [...entries].sort((a, b) => (b.priority ? 1 : 0) - (a.priority ? 1 : 0));
  const xMinPx = pad.l + 3, xMaxPx = rightMarginOk ? (w - 3) : (w - pad.r - 3);
  const yMinPx = pad.t + 7, yMaxPx = h - pad.b - 7;

  for (const e of ordered) {
    let cands = [];
    if (e.atX != null) {
      const xs = Array.isArray(e.atX) ? e.atX : [e.atX];
      for (const tx of xs) {
        const ty = interp1(e.pts, tx);
        if (ty >= ydom[0] && ty <= ydom[1]) {
          const px = fx(tx), py = fy(ty);
          cands.push([px, py - 9, 'center'], [px, py + 11, 'center'], [px + 6, py - 6, 'left'], [px - 6, py - 6, 'right']);
        }
      }
    } else {
      const ex = curveExitPoint(e.pts, xdom, ydom);
      if (!ex) continue;
      const [dx, dy, edge] = ex;
      const px = fx(dx), py = fy(dy);
      if (edge === 'right') {
        if (rightMarginOk) {
          cands.push([w - pad.r + 5, py, 'left'], [w - pad.r + 5, py - 10, 'left'], [w - pad.r + 5, py + 10, 'left']);
        }
        cands.push([w - pad.r - 4, py - 8, 'right'], [w - pad.r - 4, py + 10, 'right']);
        // fallback further left along curve
        const midX = xdom[0] + 0.78 * (xdom[1] - xdom[0]);
        const midY = interp1(e.pts, midX);
        if (midY >= ydom[0] && midY <= ydom[1]) {
          cands.push([fx(midX), fy(midY) - 8, 'center'], [fx(midX), fy(midY) + 11, 'center']);
        }
      } else if (edge === 'top') {
        cands.push([px, pad.t + 10, 'center'], [px, pad.t + 22, 'center'], [px + 4, pad.t + 10, 'left'], [px - 4, pad.t + 10, 'right']);
      } else {
        cands.push([px - 4, py - 8, 'right'], [px, py - 8, 'center'], [px, py + 10, 'center']);
      }
    }
    for (const [cx, cy, align] of cands) {
      const box = makeBox(cx, cy, e.label, align, e.bold);
      if (box[0] < xMinPx || box[2] > xMaxPx || box[1] < yMinPx || box[3] > yMaxPx) continue;
      if (placed.some(p => boxesHit(box, p))) continue;
      drawHaloLabel(ctx, cx, cy, e.label, e.color, align, e.bold);
      placed.push(box);
      break;
    }
  }
}

// ---------- TAB 1: PLATE + ANIMATED LOAD LINE ----------
function selectTube(name) {
  state.tubeName = name;
  const t = tubeByName[name];
  document.querySelectorAll('#tubeChips .chip').forEach(b => b.classList.toggle('active', b.dataset.tube === name));

  const isPent = t.kind === 'pentode';
  document.getElementById('pentModeWrap').style.display = isPent ? 'flex' : 'none';
  if (!isPent) state.pentMode = 'pentode';

  const slB = document.getElementById('slBplus');
  slB.min = Math.round(t.vmax * 0.35); slB.max = t.vmax; slB.step = 5; slB.value = t.bDef;

  const slR = document.getElementById('slRL');
  slR.min = Math.max(250, Math.round(t.rlDef * 0.25 / 250) * 250);
  slR.max = Math.round(t.rlDef * 2.5 / 250) * 250;
  slR.step = t.rlDef >= 10000 ? 1000 : 250;
  slR.value = t.rlDef;

  const minVg = t.pc[t.pc.length - 1].vg;
  const slV = document.getElementById('slVg0');
  slV.min = minVg; slV.max = 0;
  slV.step = Math.abs(minVg) > 20 ? 1 : (Math.abs(minVg) > 6 ? 0.5 : 0.1);
  // pick a nice centered bias on the default load line
  const defBias = Math.max(minVg * 0.85, Math.min(-0.2, +(t.ds.vg * 0.75).toFixed(1)));
  slV.value = defBias;

  const slIn = document.getElementById('slVin');
  slIn.min = 0; slIn.max = Math.abs(minVg * 0.65);
  slIn.step = Math.abs(minVg) > 20 ? 1 : (Math.abs(minVg) > 6 ? 0.25 : 0.05);
  slIn.value = +(Math.abs(defBias) * 0.7).toFixed(2);

  renderTubeKpis(t);
  drawPlateAndScope();
}

function renderTubeKpis(t) {
  const q = t.simQ, ds = t.ds;
  const alias = t.alias !== t.name ? ` (${t.alias})` : '';
  document.getElementById('plateTitle').textContent = `${t.name}${alias} — Plate Curves & Animated Class A Load Line`;
  document.getElementById('plateSub').textContent = t.kind === 'pentode'
    ? (state.pentMode === 'triode' ? 'Triode-strapped mode (G2 tied to Plate)' : 'Pentode / beam-tetrode mode at Vg2 = 250 V')
    : 'Koren triode model with contact potential & positive-grid conduction';

  const items = [
    ['Datasheet Bias', `${ds.va} V / ${fmtNum(ds.vg)} V`, t.kind === 'pentode' ? 'Vg2 = 250 V' : 'Class A operating point'],
    ['Plate Current Ia', `${q.ip} mA`, `Datasheet: ${ds.ip} mA`],
    ...(t.kind === 'pentode' ? [['Screen Current Ig2', `${q.ig2} mA`, `Datasheet: ${ds.ig2} mA`]] : []),
    ['Transconductance gm', `${q.gm} mS`, `Datasheet: ${ds.gm} mS`],
    ['Plate Resistance rp', fmtRp(q.rp), `Datasheet: ${fmtRp(ds.rp)}`],
    t.kind === 'pentode'
      ? ['Triode-Strapped (G2=P)', `\u03bc = ${q.triMu}`, `rp = ${fmtRp(q.triRp)}`]
      : ['Amplification Factor \u03bc', `${q.mu}`, `Datasheet: ${ds.mu}`]
  ];
  document.getElementById('tubeKpis').innerHTML = items.map(([l, v, s]) =>
    `<div class="kpi"><div class="kpi-label">${l}</div><div class="kpi-val">${v}</div><div class="kpi-sub">${s}</div></div>`
  ).join('');
}

function drawPlateAndScope() {
  const t = tubeByName[state.tubeName];
  const curves = (t.kind === 'pentode' && state.pentMode === 'triode') ? t.triPc : t.pc;
  const bplus = +document.getElementById('slBplus').value;
  const rl = +document.getElementById('slRL').value;
  const vg0 = +document.getElementById('slVg0').value;
  const vin = +document.getElementById('slVin').value;

  document.getElementById('lblBplus').textContent = `${bplus} V`;
  document.getElementById('lblRL').textContent = fmtRp(rl);
  document.getElementById('lblVg0').textContent = `${fmtNum(vg0)} V`;
  document.getElementById('lblVin').textContent = `${vin.toFixed(vin >= 10 ? 1 : 2)} V`;

  const c = colors();
  const canvas = document.getElementById('plateCanvas');
  const { ctx, w, h } = setupCanvas(canvas);
  const pad = { l: 50, r: 58, t: 26, b: 36 };
  const xticks = makeTicks(0, t.vmax, t.vmax === 450 ? 3 : 4);
  const yticks = makeTicks(0, t.imax, 4);
  const yLabel = t.kind === 'pentode'
    ? (state.pentMode === 'triode' ? 'Plate current Ia (mA)  —  Triode-strapped (Vg2 = Va)' : 'Plate current Ia (mA)  —  Screen grid Vg2 = 250 V')
    : 'Plate current Ia (mA)  —  Control grid Vg curves';
  const { fx, fy } = drawAxes(ctx, pad, w, h, [0, t.vmax], xticks, [0, t.imax], yticks, 'Plate voltage Va (V)', yLabel);

  // Plate curves + direct grid-voltage labels (Vg / Vg1)
  const vgPrefix = t.kind === 'pentode' ? 'Vg1=' : '';
  const curveLabelItems = [];
  for (const cv of curves) {
    const isBias = Math.abs(cv.vg - t.ds.vg) < 1e-4;
    drawPolyline(ctx, cv.pts, fx, fy, pad, w, h, isBias ? c.teal : c.secondary, isBias ? 2.6 : 1.4);
    curveLabelItems.push({
      pts: cv.pts,
      label: (cv.vg === 0 ? vgPrefix + '0V' : `${fmtNum(cv.vg)}V`),
      color: isBias ? c.teal : c.muted,
      bold: isBias || cv.vg === 0,
      priority: isBias || cv.vg === 0
    });
  }
  placeCurveLabelsCanvas(ctx, curveLabelItems, fx, fy, pad, w, h, [0, t.vmax], [0, t.imax], true);

  // Max dissipation hyperbola (approximate typical max Pa)
  const paMaxMap = { ECC83: 1.2, '12BH7A': 3.5, ECC82: 2.75, ECC81: 2.5, '6SN7GT': 5.0, ECC88: 1.8, '300B': 40, EL84: 12, EL34: 25, '6L6GC': 30, '6V6GT': 14, KT88: 42 };
  const paMax = paMaxMap[t.name] || 10;
  const paPts = [];
  for (let va = Math.max(10, t.vmax * 0.05); va <= t.vmax; va += t.vmax / 80) {
    const ia = (paMax / va) * 1000;
    if (ia <= t.imax * 1.25) paPts.push([va, ia]);
  }
  if (paPts.length >= 2) drawPolyline(ctx, paPts, fx, fy, pad, w, h, c.orange, 1.5, [5, 4]);

  // DC load line
  const iShort = (bplus / rl) * 1000;
  drawPolyline(ctx, [[0, iShort], [bplus, 0]], fx, fy, pad, w, h, c.fg, 2.0);

  // Datasheet Q-point diamond (pentode mode or triode)
  if (!(t.kind === 'pentode' && state.pentMode === 'triode')) {
    const dx = fx(t.ds.va), dy = fy(t.ds.ip);
    ctx.save();
    ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 1.8;
    ctx.beginPath();
    ctx.moveTo(dx, dy - 6); ctx.lineTo(dx + 6, dy); ctx.lineTo(dx, dy + 6); ctx.lineTo(dx - 6, dy);
    ctx.closePath(); ctx.fill(); ctx.stroke();
    ctx.restore();
  }

  // Static Q-point + Animated instantaneous point along load line
  const qPt = solveLoadLine(curves, bplus, rl, vg0);
  const hiPt = solveLoadLine(curves, bplus, rl, vg0 + vin);
  const loPt = solveLoadLine(curves, bplus, rl, vg0 - vin);
  const instVg = vg0 + vin * Math.sin(state.phase);
  const instPt = solveLoadLine(curves, bplus, rl, instVg);

  // Highlighted swing band on load line
  drawPolyline(ctx, [[hiPt.va, hiPt.ia], [loPt.va, loPt.ia]], fx, fy, pad, w, h, c.teal, 5.5);

  // Static Q marker + bias label
  const qx = fx(qPt.va), qy = fy(qPt.ia);
  ctx.fillStyle = c.fg;
  ctx.beginPath(); ctx.arc(qx, qy, 4, 0, Math.PI * 2); ctx.fill();
  if (qy >= pad.t + 16 && qy <= h - pad.b - 10) {
    drawHaloLabel(ctx, qx + 8, qy + 11, `Q (${t.kind === 'pentode' ? 'Vg1' : 'Vg'}=${fmtNum(vg0)}V)`, c.fg, 'left', true);
  }

  // Animated glowing dot + live floating grid-voltage pill
  const ix = fx(instPt.va), iy = fy(instPt.ia);
  const pBounds = { x0: pad.l, y0: pad.t, x1: w - pad.r, y1: h - pad.b };
  if (iy >= pad.t && iy <= h - pad.b) {
    ctx.save();
    ctx.strokeStyle = c.teal; ctx.lineWidth = 1; ctx.setLineDash([3, 3]);
    ctx.beginPath(); ctx.moveTo(ix, pad.t); ctx.lineTo(ix, h - pad.b); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(pad.l, iy); ctx.lineTo(w - pad.r, iy); ctx.stroke();
    ctx.setLineDash([]);
    ctx.fillStyle = c.tealSoft;
    ctx.beginPath(); ctx.arc(ix, iy, 12, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = c.teal; ctx.strokeStyle = '#fff'; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(ix, iy, 5.5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.restore();

    const gName = t.kind === 'pentode' ? 'Vg1' : 'Vg';
    const g2Tag = t.kind === 'pentode'
      ? (state.pentMode === 'triode' ? ` \u00b7 Vg2=Va=${instPt.va.toFixed(0)}V` : ' \u00b7 Vg2=250V')
      : '';
    const pillText = `${gName}=${fmtNum(+instVg.toFixed(2))}V${g2Tag}`;
    drawPill(ctx, ix + (ix > (pad.l + (w - pad.r)) / 2 ? -64 : 64), iy - 22, pillText, c.teal, c.surface, c.teal, pBounds);
  }

  // Top-right badge for Pa limit & grid-voltage column header
  drawHaloLabel(ctx, w - pad.r - 4, pad.t + 12, `Pa max ${paMax} W`, c.orange, 'right', true);
  drawHaloLabel(ctx, w - pad.r + 5, pad.t - 10, t.kind === 'pentode' ? 'Vg1' : 'Vg', c.muted, 'left', true);

  const vaPP = Math.abs(loPt.va - hiPt.va);
  const gain = vin > 1e-4 ? vaPP / (2 * vin) : 0;
  const pDiss = (qPt.va * qPt.ia) / 1000;
  document.getElementById('plateReadout').innerHTML =
    `<span>Q-point: <strong>${qPt.va.toFixed(1)} V, ${qPt.ia.toFixed(2)} mA</strong> (${pDiss.toFixed(2)} W)</span>` +
    `<span>Instantaneous: <strong>Vg=${fmtNum(+instVg.toFixed(2))} V &rarr; Va=${instPt.va.toFixed(1)} V, Ia=${instPt.ia.toFixed(2)} mA</strong></span>` +
    `<span>Swing: <strong>${vaPP.toFixed(1)} Vpp</strong> (Av &approx; ${gain.toFixed(1)} V/V)</span>`;

  // ---------- RIGHT CANVAS: SYNCHRONIZED ANIMATED OSCILLOSCOPE ----------
  const sCanvas = document.getElementById('scopeCanvas');
  const sc = setupCanvas(sCanvas);
  const sctx = sc.ctx, sw = sc.w, sh = sc.h;
  const N = 160;
  const vgWave = [], vaWave = [], iaWave = [];
  let clipGrid = false, clipCut = false;
  for (let i = 0; i <= N; i++) {
    const th = (i / N) * Math.PI * 4; // 2 full cycles
    const vgi = vg0 + vin * Math.sin(th);
    if (vgi > 0.02) clipGrid = true;
    const sol = solveLoadLine(curves, bplus, rl, vgi);
    if (sol.ia < Math.max(0.05, qPt.ia * 0.03) && vin > 0) clipCut = true;
    vgWave.push([i / N * 2, vgi]);
    vaWave.push([i / N * 2, sol.va]);
    iaWave.push([i / N * 2, sol.ia]);
  }

  const badge = document.getElementById('clipBadge');
  if (clipGrid && clipCut) { badge.textContent = 'Grid + Cutoff Clipping'; badge.className = 'badge badge-warn'; }
  else if (clipGrid) { badge.textContent = 'Grid Conduction (Vg > 0)'; badge.className = 'badge badge-warn'; }
  else if (clipCut) { badge.textContent = 'Cutoff Compression'; badge.className = 'badge badge-warn'; }
  else { badge.textContent = 'Class A Linear'; badge.className = 'badge badge-ok'; }

  // Split scope vertically into 2 clean traces: Top = Vg(t), Bottom = Va(t)
  const gLbl = t.kind === 'pentode' ? 'vg1(t)' : 'vg(t)';
  const sp1 = { l: 50, r: 16, t: 24, b: sh * 0.54 };
  const vgLo = Math.floor(Math.min(vg0 - vin * 1.25, vg0 - 0.5));
  const vgHi = Math.ceil(Math.max(vg0 + vin * 1.25, 0.5));
  const ax1 = drawAxes(sctx, sp1, sw, sh, [0, 2], [0, 0.5, 1, 1.5, 2], [vgLo, vgHi], makeTicks(vgLo, vgHi, 2), '', `Control grid ${gLbl} (V)`);
  // Dashed DC bias Vg0 reference + 0 V grid-conduction line
  drawPolyline(sctx, [[0, vg0], [2, vg0]], ax1.fx, ax1.fy, sp1, sw, sh, c.muted, 1, [4, 4]);
  drawHaloLabel(sctx, sw - sp1.r - 4, ax1.fy(vg0) - 8, `bias ${fmtNum(vg0)}V`, c.muted, 'right', false);
  if (0 > vgLo && 0 < vgHi) {
    drawPolyline(sctx, [[0, 0], [2, 0]], ax1.fx, ax1.fy, sp1, sw, sh, c.danger, 1, [3, 3]);
    drawHaloLabel(sctx, sp1.l + 5, ax1.fy(0) - 7, '0 V (Ig onset)', c.danger, 'left', false);
  }
  drawPolyline(sctx, vgWave, ax1.fx, ax1.fy, sp1, sw, sh, c.orange, 2.2);

  const sp2 = { l: 50, r: 16, t: sh * 0.54, b: 36 };
  const ax2 = drawAxes(sctx, sp2, sw, sh, [0, 2], [0, 0.5, 1, 1.5, 2], [0, bplus], makeTicks(0, bplus, 4), 'Cycles (1 kHz sine)',
    t.kind === 'pentode' && state.pentMode === 'triode' ? 'Plate & screen va(t) = vg2(t) (V)' : 'Inverted plate output va(t) (V)');
  drawPolyline(sctx, [[0, qPt.va], [2, qPt.va]], ax2.fx, ax2.fy, sp2, sw, sh, c.muted, 1, [4, 4]);
  drawHaloLabel(sctx, sw - sp2.r - 4, ax2.fy(qPt.va) - 8, `Q: ${qPt.va.toFixed(0)}V`, c.muted, 'right', false);
  drawPolyline(sctx, vaWave, ax2.fx, ax2.fy, sp2, sw, sh, c.teal, 2.4);

  // Live animated playhead cursor + floating live Vg(t) & Va(t) pills
  const cycPos = ((state.phase % (Math.PI * 4)) + Math.PI * 4) % (Math.PI * 4) / (Math.PI * 2);
  const px = ax1.fx(cycPos);
  const py1 = ax1.fy(instVg), py2 = ax2.fy(instPt.va);
  sctx.save();
  sctx.strokeStyle = c.muted; sctx.lineWidth = 1; sctx.setLineDash([4, 3]);
  sctx.beginPath(); sctx.moveTo(px, sp1.t); sctx.lineTo(px, sh - sp2.b); sctx.stroke();
  sctx.setLineDash([]);
  sctx.fillStyle = c.orange; sctx.strokeStyle = '#fff'; sctx.lineWidth = 1.8;
  sctx.beginPath(); sctx.arc(px, py1, 5, 0, Math.PI * 2); sctx.fill(); sctx.stroke();
  sctx.fillStyle = c.teal;
  sctx.beginPath(); sctx.arc(px, py2, 5, 0, Math.PI * 2); sctx.fill(); sctx.stroke();
  sctx.restore();

  const shiftX = px > sw * 0.62 ? -48 : 48;
  drawPill(sctx, px + shiftX, py1 - 15, `${t.kind === 'pentode' ? 'Vg1' : 'Vg'}=${fmtNum(+instVg.toFixed(2))}V`, c.orange, c.surface, c.orange,
    { x0: sp1.l, y0: sp1.t, x1: sw - sp1.r, y1: sh - sp1.b });
  drawPill(sctx, px + shiftX, py2 - 15, `Va=${instPt.va.toFixed(1)}V`, c.teal, c.surface, c.teal,
    { x0: sp2.l, y0: sp2.t, x1: sw - sp2.r, y1: sh - sp2.b });

  document.getElementById('scopeReadout').innerHTML =
    `<span>Input: <strong>${(2 * vin).toFixed(2)} Vpp</strong> around ${fmtNum(vg0)} V</span>` +
    `<span>Output: <strong>${vaPP.toFixed(1)} Vpp</strong> (180&deg; inverted)</span>` +
    `<span>Ia swing: <strong>${loPt.ia.toFixed(2)} &ndash; ${hiPt.ia.toFixed(2)} mA</strong></span>`;
}

// ---------- TAB 2: GRID VS PLATE & ECC83 ----------
function drawTabVgVp() {
  const c = colors();
  const det = DATA.ecc83Detail;
  const cmp = DATA.triodeCompare;

  // 1. ECC83 Stage Va vs Vg
  {
    const canvas = document.getElementById('eccStageCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 16, t: 24, b: 36 };
    const { fx, fy } = drawAxes(ctx, pad, w, h, [-4, 1], [-4, -3, -2, -1, 0, 1], [0, 250], [0, 50, 100, 150, 200, 250], 'Grid voltage Vg (V)', 'Plate voltage Va (V)');
    const styles = { 47: [c.secondary, 2, [], 0.25], 100: [c.teal, 2.8, [], -0.65], 220: [c.fg, 2, [6, 4], -1.6] };
    const lbls = [];
    for (const st of det.stageTransfer) {
      const [col, lw, dash, lx] = styles[st.rpKohm];
      drawPolyline(ctx, st.points, fx, fy, pad, w, h, col, lw, dash);
      lbls.push({ pts: st.points, label: `${st.rpKohm} k\u03a9`, color: col, bold: st.rpKohm === 100, priority: true, atX: lx });
    }
    placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [-4, 1], [0, 250], false);
    const q = det.loadLineQ;
    ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(fx(q.vg), fy(q.va), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    drawHaloLabel(ctx, fx(q.vg) + 8, fy(q.va) - 8, `Q (Vg=${fmtNum(q.vg)}V)`, c.orange, 'left', true);

    const hv = state.hover.eccStage;
    if (hv != null) {
      ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
      ctx.beginPath(); ctx.moveTo(fx(hv), pad.t); ctx.lineTo(fx(hv), h - pad.b); ctx.stroke();
      ctx.setLineDash([]);
      const vals = det.stageTransfer.map(st => `${st.rpKohm}k: <strong>${interp1(st.points, hv).toFixed(1)} V</strong>`);
      const p100 = det.stageTransfer[1].points;
      const slope = Math.abs((interp1(p100, hv + 0.05) - interp1(p100, hv - 0.05)) / 0.1);
      document.getElementById('eccStageReadout').innerHTML =
        `<span>Vg = <strong>${fmtNum(+hv.toFixed(2))} V</strong></span>` + vals.map(v => `<span>${v}</span>`).join('') + `<span>|dVa/dVg|@100k: <strong>${slope.toFixed(1)} V/V</strong></span>`;
    }
  }

  // 2. Constant-Current Contours (Vg vs Va)
  {
    const canvas = document.getElementById('constICanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 16, t: 24, b: 36 };
    if (state.constIMode === 'ecc83') {
      document.getElementById('constITitle').textContent = 'ECC83 Constant-Current Contours (Vg vs. Va)';
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 400], [0, 100, 200, 300, 400], [-4, 0], [-4, -3, -2, -1, 0], 'Plate voltage Va (V)', 'Grid voltage Vg (V)');
      const lbls = [];
      for (const cc of det.constantCurrent) {
        const is1 = Math.abs(cc.iaMa - 1.0) < 1e-4;
        const col = is1 ? c.teal : c.secondary;
        drawPolyline(ctx, cc.points, fx, fy, pad, w, h, col, is1 ? 2.6 : 1.6);
        const midPt = cc.points[Math.floor(cc.points.length * 0.25)];
        lbls.push({ pts: cc.points, label: `${cc.iaMa}mA`, color: col, bold: is1, priority: is1 || cc.iaMa === 0.2 || cc.iaMa === 3.0, atX: midPt ? midPt[0] : 200 });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 400], [-4, 0], false);
      ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
      ctx.beginPath(); ctx.arc(fx(250), fy(-2), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      document.getElementById('constIReadout').innerHTML =
        `<span>Ia = 0.2, 0.5, <strong style="color:${c.teal}">1.0</strong>, 1.5, 2.0, 3.0 mA (left to right)</span><span>Orange dot: <strong>250 V, \u22122 V (1.2 mA)</strong></span>`;
    } else {
      document.getElementById('constITitle').textContent = 'Triode Constant-Current Comparison (Vg vs. Va)';
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 400], [0, 100, 200, 300, 400], [-18, 0], [-18, -12, -6, 0], 'Plate voltage Va (V)', 'Grid voltage Vg (V)');
      const pal = { ECC83: [c.teal, 280], ECC81: [c.orange, 320], ECC88: [c.fg, 165], '6SN7GT': [c.indigo, 340], ECC82: [c.secondary, 280], '12BH7A': [c.forest, 220] };
      const lbls = [];
      for (const [k, obj] of Object.entries(cmp.constI)) {
        const [col, lx] = pal[k];
        drawPolyline(ctx, obj.points, fx, fy, pad, w, h, col, k === 'ECC83' ? 2.6 : 2.0, k === 'ECC82' ? [6, 4] : []);
        lbls.push({ pts: obj.points, label: k, color: col, bold: k === 'ECC83' || k === 'ECC88', priority: k === 'ECC83' || k === 'ECC81', atX: lx });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 400], [-18, 0], false);
      document.getElementById('constIReadout').innerHTML = Object.entries(pal).map(([k, [col]]) =>
        `<span style="color:${col};font-weight:700;">${k}</span>`
      ).join('') + '<span>Steeper line = lower &mu;</span>';
    }
  }

  // 3. ECC83 Small-Signal gm, rp, mu vs Ia
  {
    const canvas = document.getElementById('eccSsCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 48, r: 44, t: 24, b: 36 };
    const { fx, fy, ph } = drawAxes(ctx, pad, w, h, [0, 3], [0, 0.6, 1.2, 1.8, 2.4, 3], [0, 3], [0, 0.6, 1.2, 1.8, 2.4, 3], 'Plate current Ia (mA)', 'gm (mS)  |  Right: rp (k\u03a9) & \u03bc', { dom: [0, 150], ticks: [0, 30, 60, 90, 120, 150], color: c.muted });
    const fry = y => pad.t + ph * (1 - y / 150);
    const ss = det.smallSignal;
    drawPolyline(ctx, ss.map(r => [r[1], r[2]]), fx, fy, pad, w, h, c.teal, 2.6);
    drawPolyline(ctx, ss.map(r => [r[1], r[4]]), fx, fry, pad, w, h, c.fg, 2.0);
    drawPolyline(ctx, ss.map(r => [r[1], r[3]]), fx, fry, pad, w, h, c.orange, 2.1, [6, 4]);
    drawHaloLabel(ctx, fx(2.35), fy(interp1(ss.map(r => [r[1], r[2]]), 2.35)) - 10, 'gm (mS)', c.teal, 'center', true);
    drawHaloLabel(ctx, fx(2.25), fry(interp1(ss.map(r => [r[1], r[4]]), 2.25)) - 10, '\u03bc \u2248 100', c.fg, 'center', true);
    drawHaloLabel(ctx, fx(0.75), fry(interp1(ss.map(r => [r[1], r[3]]), 0.75)) - 10, 'rp (k\u03a9)', c.orange, 'center', true);

    const xq = state.hover.eccSs != null ? state.hover.eccSs : 1.2;
    ctx.strokeStyle = c.orange; ctx.setLineDash([4, 3]);
    ctx.beginPath(); ctx.moveTo(fx(xq), pad.t); ctx.lineTo(fx(xq), h - pad.b); ctx.stroke();
    ctx.setLineDash([]);
    const gmV = interp1(ss.map(r => [r[1], r[2]]), xq);
    const rpV = interp1(ss.map(r => [r[1], r[3]]), xq);
    const muV = interp1(ss.map(r => [r[1], r[4]]), xq);
    document.getElementById('eccSsReadout').innerHTML =
      `<span>Ia = <strong>${xq.toFixed(2)} mA</strong></span>` +
      `<span style="color:${c.teal}">gm = <strong>${gmV.toFixed(2)} mS</strong></span>` +
      `<span style="color:${c.orange}">rp = <strong>${rpV.toFixed(1)} k&Omega;</strong></span>` +
      `<span>&mu; = <strong>${muV.toFixed(1)}</strong></span>`;
  }

  // 4. Triode Stage Comparison Va vs Vg
  {
    const canvas = document.getElementById('triStageCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 16, t: 24, b: 36 };
    const { fx, fy } = drawAxes(ctx, pad, w, h, [-18, 0], [-18, -12, -6, 0], [0, 250], [0, 50, 100, 150, 200, 250], 'Grid voltage Vg (V)', 'Plate voltage Va (V)');
    const pal = { ECC83: [c.teal, 2.6, [], -1.8], ECC81: [c.orange, 2.2, [], -4.5], '6SN7GT': [c.indigo, 2, [], -8.5], ECC82: [c.secondary, 2, [6, 4], -10.5], '12BH7A': [c.forest, 2, [], -13.5] };
    const lbls = [];
    for (const [k, [col, lw, dash, lx]] of Object.entries(pal)) {
      drawPolyline(ctx, cmp.stages[k], fx, fy, pad, w, h, col, lw, dash);
      lbls.push({ pts: cmp.stages[k], label: k, color: col, bold: k === 'ECC83' || k === 'ECC81', priority: true, atX: lx });
    }
    placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [-18, 0], [0, 250], false);
    const hv = state.hover.triStage;
    if (hv != null) {
      ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
      ctx.beginPath(); ctx.moveTo(fx(hv), pad.t); ctx.lineTo(fx(hv), h - pad.b); ctx.stroke();
      ctx.setLineDash([]);
      document.getElementById('triStageReadout').innerHTML =
        `<span>Vg = <strong>${fmtNum(+hv.toFixed(1))} V</strong></span>` +
        Object.keys(pal).map(k => `<span style="color:${pal[k][0]}">${k}: <strong>${interp1(cmp.stages[k], hv).toFixed(0)} V</strong></span>`).join('');
    } else {
      document.getElementById('triStageReadout').innerHTML = Object.entries(pal).map(([k, [col]]) =>
        `<span style="color:${col};font-weight:700;">${k}</span>`).join('');
    }
  }
}

// ---------- TAB 3: TRANSFER, SCREEN & GM ----------
function drawTabTransfer() {
  const c = colors();
  const trMeta = {
    ECC83: { x: [-4.5, 0], xt: [-4, -3, -2, -1, 0], y: [0, 8], yt: [0, 2, 4, 6, 8], nom: 250, qp: [-2, 1.2], unit: 'Va' },
    ECC82: { x: [-24, 0], xt: [-24, -18, -12, -6, 0], y: [0, 40], yt: [0, 10, 20, 30, 40], nom: 250, qp: [-8.5, 10.5], unit: 'Va' },
    ECC81: { x: [-7, 0], xt: [-7, -5, -3, -1, 0], y: [0, 30], yt: [0, 10, 20, 30], nom: 250, qp: [-2, 10], unit: 'Va' },
    ECC88: { x: [-6, 0], xt: [-6, -4, -2, 0], y: [0, 40], yt: [0, 10, 20, 30, 40], nom: 90, qp: [-1.3, 15], unit: 'Va' },
    T300B: { x: [-100, 0], xt: [-100, -75, -50, -25, 0], y: [0, 180], yt: [0, 60, 120, 180], nom: 300, qp: [-61, 60], unit: 'Va' },
    EL34: { x: [-35, 0], xt: [-35, -25, -15, -5, 0], y: [0, 300], yt: [0, 100, 200, 300], nom: 250, qp: [-13.5, 100], unit: 'Vg2' }
  };

  // 1. Multi-voltage Transfer
  {
    const k = state.multiTrKey, m = trMeta[k];
    const curves = DATA.transfers[k].curves;
    const canvas = document.getElementById('multiTrCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 58, t: 24, b: 36 };
    const { fx, fy } = drawAxes(ctx, pad, w, h, m.x, m.xt, m.y, m.yt, 'Control-grid voltage Vg (V)', 'Plate current Ia (mA)');
    const lbls = [];
    for (const cv of curves) {
      const v = cv.va != null ? cv.va : cv.vg2;
      const isNom = Math.abs(v - m.nom) < 1e-4;
      drawPolyline(ctx, cv.points, fx, fy, pad, w, h, isNom ? c.teal : c.secondary, isNom ? 2.8 : 1.6);
      lbls.push({ pts: cv.points, label: `${m.unit}=${v}V`, color: isNom ? c.teal : c.muted, bold: isNom, priority: isNom });
    }
    placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, m.x, m.y, true);
    ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(fx(m.qp[0]), fy(m.qp[1]), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    const vs = curves.map(cv => (cv.va != null ? cv.va : cv.vg2) + 'V').join(', ');
    document.getElementById('multiTrReadout').innerHTML =
      `<span>${m.unit} curves: <strong>${vs}</strong> (teal = ${m.nom} V)</span><span>Orange dot: datasheet Q-point (${fmtNum(m.qp[0])} V, ${m.qp[1]} mA)</span>`;
  }

  // 2. gm vs Ia
  {
    const canvas = document.getElementById('gmCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 16, t: 24, b: 36 };
    if (state.gmMode === 'triode') {
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 25], [0, 5, 10, 15, 20, 25], [0, 16], [0, 4, 8, 12, 16], 'Plate current Ia (mA)', 'Transconductance gm (mS)');
      const pal = { ECC88: [c.fg, 2.4, [], 18], ECC81: [c.orange, 2.2, [], 16], '12BH7A': [c.forest, 2, [], 20], '6SN7GT': [c.indigo, 2, [], 21], ECC82: [c.secondary, 2, [6, 4], 21], ECC83: [c.teal, 2.5, [], 3.6] };
      const lbls = [];
      for (const [k, [col, lw, dash, lx]] of Object.entries(pal)) {
        const pts = DATA.triodeCompare.gmCurves[k].map(r => [r[1], r[2]]);
        drawPolyline(ctx, pts, fx, fy, pad, w, h, col, lw, dash);
        lbls.push({ pts, label: k, color: col, bold: k === 'ECC88' || k === 'ECC83', priority: true, atX: lx });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 25], [0, 16], false);
      for (const [x, y] of [[1.2, 1.6], [10.5, 2.2], [9, 2.6], [11.5, 3.1], [10, 5.5], [15, 12.5]]) {
        ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 1.8;
        ctx.beginPath(); ctx.arc(fx(x), fy(y), 4.5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      }
      document.getElementById('gmReadout').innerHTML = Object.entries(pal).map(([k, [col]]) => `<span style="color:${col};font-weight:700;">${k}</span>`).join('');
    } else {
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 200], [0, 50, 100, 150, 200], [0, 16], [0, 4, 8, 12, 16], 'Plate current Ia (mA)', 'Transconductance gm (mS)');
      const pal = { KT88: [c.fg, 2.4, [], 175], EL34: [c.teal, 2.5, [], 155], '6L6GC': [c.orange, 2.2, [], 115], EL84: [c.forest, 2.2, [], 78], '6V6GT': [c.indigo, 2, [6, 4], 70] };
      const lbls = [];
      for (const [k, [col, lw, dash, lx]] of Object.entries(pal)) {
        const pts = DATA.pentodeDetail.gmCurves[k].map(r => [r[0], r[1]]);
        drawPolyline(ctx, pts, fx, fy, pad, w, h, col, lw, dash);
        lbls.push({ pts, label: k, color: col, bold: k === 'EL34' || k === 'KT88', priority: true, atX: lx });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 200], [0, 16], false);
      for (const [x, y] of [[48, 11.3], [100, 11], [72, 6], [45, 4.1], [140, 11.5]]) {
        ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 1.8;
        ctx.beginPath(); ctx.arc(fx(x), fy(y), 4.5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      }
      document.getElementById('gmReadout').innerHTML = Object.entries(pal).map(([k, [col]]) => `<span style="color:${col};font-weight:700;">${k}</span>`).join('');
    }
  }

  // 3. Positive Grid Conduction
  {
    const canvas = document.getElementById('gridICanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 52, t: 24, b: 36 };
    const { fx, fy } = drawAxes(ctx, pad, w, h, [-0.5, 2.5], [-0.5, 0, 0.5, 1, 1.5, 2, 2.5], [0, 8], [0, 2, 4, 6, 8], 'Grid voltage Vg (V)', 'Grid current Ig (mA)');
    const pal = { KT88: [c.fg, 2.4, []], EL34: [c.orange, 2.2, []], '300B': [c.indigo, 2.1, []], ECC88: [c.forest, 2, []], ECC83: [c.teal, 2.5, []] };
    const lbls = [];
    for (const [k, [col, lw, dash]] of Object.entries(pal)) {
      drawPolyline(ctx, DATA.triodeCompare.gridCurrent[k], fx, fy, pad, w, h, col, lw, dash);
      lbls.push({ pts: DATA.triodeCompare.gridCurrent[k], label: k, color: col, bold: k === 'KT88' || k === 'ECC83', priority: true });
    }
    placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [-0.5, 2.5], [0, 8], true);
    document.getElementById('gridIReadout').innerHTML = Object.entries(pal).map(([k, [col]]) => `<span style="color:${col};font-weight:700;">${k}</span>`).join('');
  }

  // 4. Pentode detail switcher
  {
    const canvas = document.getElementById('pentDetCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 50, r: 62, t: 24, b: 36 };
    const pd = DATA.pentodeDetail;
    if (state.pentDetMode === 'screen') {
      const { fx, fy } = drawAxes(ctx, pad, w, h, [-30, 0], [-30, -20, -10, 0], [0, 240], [0, 60, 120, 180, 240], 'Control-grid voltage Vg1 (V)', 'Current (mA)  —  Ia solid, Ig2 dashed (Vg2 = 250 V)');
      const el34Ia = pd.screenCurves.EL34.map(r => [r[0], r[1]]);
      const el34Ig2 = pd.screenCurves.EL34.map(r => [r[0], r[2]]);
      const el84Ia = pd.screenCurves.EL84.map(r => [r[0], r[1]]);
      const el84Ig2 = pd.screenCurves.EL84.map(r => [r[0], r[2]]);
      drawPolyline(ctx, el34Ia, fx, fy, pad, w, h, c.teal, 2.5);
      drawPolyline(ctx, el34Ig2, fx, fy, pad, w, h, c.orange, 2.2, [6, 4]);
      drawPolyline(ctx, el84Ia, fx, fy, pad, w, h, c.forest, 2.2);
      drawPolyline(ctx, el84Ig2, fx, fy, pad, w, h, c.indigo, 1.9, [6, 4]);
      placeCurveLabelsCanvas(ctx, [
        { pts: el34Ia, label: 'EL34 Ia', color: c.teal, bold: true, priority: true, atX: -12 },
        { pts: el34Ig2, label: 'EL34 Ig2', color: c.orange, bold: true, priority: true, atX: -6 },
        { pts: el84Ia, label: 'EL84 Ia', color: c.forest, bold: true, priority: true, atX: -4 },
        { pts: el84Ig2, label: 'EL84 Ig2', color: c.indigo, bold: false, priority: false, atX: -3 }
      ], fx, fy, pad, w, h, [-30, 0], [0, 240], true);
      document.getElementById('pentDetReadout').innerHTML = `<span style="color:${c.teal};font-weight:700;">EL34 Ia</span><span style="color:${c.orange};font-weight:700;">EL34 Ig2</span><span style="color:${c.forest};font-weight:700;">EL84 Ia</span><span style="color:${c.indigo};font-weight:700;">EL84 Ig2</span>`;
    } else if (state.pentDetMode === 'vg2') {
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 450], [0, 150, 300, 450], [0, 200], [0, 50, 100, 150, 200], 'Plate voltage Va (V)', 'EL34 Ia (mA) at Vg1 = \u221213.5 V');
      const lbls = [];
      for (const e of pd.el34ByVg2) {
        const is250 = Math.abs(e.vg2 - 250) < 1e-4;
        drawPolyline(ctx, e.points, fx, fy, pad, w, h, is250 ? c.teal : c.secondary, is250 ? 2.7 : 1.8);
        lbls.push({ pts: e.points, label: `Vg2=${e.vg2}V`, color: is250 ? c.teal : c.muted, bold: is250, priority: true });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 450], [0, 200], true);
      ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
      ctx.beginPath(); ctx.arc(fx(250), fy(100), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      document.getElementById('pentDetReadout').innerHTML = `<span>Screen voltages: <strong>150, 200, 250 (teal), 300 V</strong></span><span>Orange dot: 250 V, 100 mA</span>`;
    } else {
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 400], [0, 100, 200, 300, 400], [0, 320], [0, 80, 160, 240, 320], 'Plate voltage Va = Vg2 (V)', 'Triode-strapped Ia (mA) at Vg1 = \u221210 V');
      const pal = { KT88: [c.fg, 2.4, []], EL34: [c.teal, 2.5, []], '6L6GC': [c.orange, 2.1, []], EL84: [c.forest, 2.1, []], '6V6GT': [c.indigo, 2, [6, 4]] };
      const lbls = [];
      for (const [k, [col, lw, dash]] of Object.entries(pal)) {
        drawPolyline(ctx, pd.triodeStrapped[k], fx, fy, pad, w, h, col, lw, dash);
        lbls.push({ pts: pd.triodeStrapped[k], label: k, color: col, bold: k === 'KT88' || k === 'EL34', priority: true });
      }
      placeCurveLabelsCanvas(ctx, lbls, fx, fy, pad, w, h, [0, 400], [0, 320], true);
      document.getElementById('pentDetReadout').innerHTML = Object.entries(pal).map(([k, [col]]) => `<span style="color:${col};font-weight:700;">${k}</span>`).join('');
    }
  }
}

// ---------- TAB: HARMONICS (.FOUR) ----------
function drawTabHarmonics() {
  const c = colors();
  const hData = DATA.harmonics;

  // 1. All 12 tubes H2 vs H3 grouped bar chart
  {
    const canvas = document.getElementById('harm12Canvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 46, r: 16, t: 24, b: 44 };
    const rows = hData.byTube.filter(r =>
      state.harmBarMode === 'pentode' ? r.mode !== 'Triode(G2=P)' : r.mode !== 'Pentode'
    );
    const yMax = state.harmBarMode === 'pentode' ? 6 : 5;
    const { fy, pw, ph } = drawAxes(ctx, pad, w, h, [0, rows.length], [], [0, yMax], makeTicks(0, yMax, yMax === 6 ? 3 : 5), '', 'Harmonic distortion (% of fundamental)');
    const step = pw / rows.length;
    const sepX = pad.l + 7 * step;
    ctx.save();
    ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
    ctx.beginPath(); ctx.moveTo(sepX, pad.t); ctx.lineTo(sepX, h - pad.b); ctx.stroke();
    ctx.restore();
    drawHaloLabel(ctx, pad.l + 3.5 * step, pad.t + 12, 'Triodes', c.teal, 'center', true);
    drawHaloLabel(ctx, pad.l + 9.5 * step, pad.t + 12, state.harmBarMode === 'pentode' ? 'Power Pentodes' : 'Triode-Strapped (G2=P)', c.orange, 'center', true);

    const bw = Math.max(5, Math.min(13, step * 0.34));
    rows.forEach((r, i) => {
      const cx = pad.l + (i + 0.5) * step;
      const yBase = h - pad.b;
      const y2 = fy(Math.min(yMax, r.h2));
      const y3 = fy(Math.min(yMax, r.h3));
      ctx.fillStyle = c.teal;
      ctx.fillRect(cx - bw - 1, y2, bw, Math.max(0, yBase - y2));
      ctx.fillStyle = c.orange;
      ctx.fillRect(cx + 1, y3, bw, Math.max(0, yBase - y3));
      ctx.fillStyle = c.muted;
      ctx.font = '600 10.5px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'top';
      ctx.fillText(r.tube, cx, yBase + 6);
    });
    document.getElementById('harm12Readout').innerHTML =
      `<span style="color:${c.teal};font-weight:700;">H2 (2nd harmonic)</span>` +
      `<span style="color:${c.orange};font-weight:700;">H3 (3rd harmonic)</span>` +
      `<span>300B: <strong>2.35% H2 / 0.15% H3</strong> · ECC83: <strong>2.86% H2 / 0.31% H3</strong></span>`;
  }

  // 2. ECC83 harmonics vs drive
  {
    const canvas = document.getElementById('harmEccCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 48, r: 16, t: 24, b: 36 };
    const ed = hData.ecc83Drive;
    const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 2.2], [0, 0.5, 1, 1.5, 2], [0, 16], [0, 4, 8, 12, 16], 'Input grid drive Vin (Vpk) around Vg0 = \u22121.5 V', 'Harmonic distortion (%)');
    const pThd = ed.map(r => [r.vinPk, r.thd]), pH2 = ed.map(r => [r.vinPk, r.h2]), pH3 = ed.map(r => [r.vinPk, r.h3]), pH4 = ed.map(r => [r.vinPk, r.h4]);
    drawPolyline(ctx, pThd, fx, fy, pad, w, h, c.fg, 2, [6, 4]);
    drawPolyline(ctx, pH2, fx, fy, pad, w, h, c.teal, 2.6);
    drawPolyline(ctx, pH3, fx, fy, pad, w, h, c.orange, 2.5);
    drawPolyline(ctx, pH4, fx, fy, pad, w, h, c.indigo, 1.8, [4, 3]);
    ctx.save(); ctx.strokeStyle = c.orange; ctx.setLineDash([4, 3]);
    ctx.beginPath(); ctx.moveTo(fx(1.5), pad.t); ctx.lineTo(fx(1.5), h - pad.b); ctx.stroke();
    ctx.restore();
    drawHaloLabel(ctx, fx(1.46), pad.t + 13, 'Vg=0V (Ig onset)', c.orange, 'right', true);
    placeCurveLabelsCanvas(ctx, [
      { pts: pThd, label: 'THD', color: c.fg, bold: true, priority: true, atX: 1.85 },
      { pts: pH2, label: 'H2', color: c.teal, bold: true, priority: true, atX: 1.05 },
      { pts: pH3, label: 'H3', color: c.orange, bold: true, priority: true, atX: 1.95 },
      { pts: pH4, label: 'H4', color: c.indigo, bold: false, priority: false, atX: 2.0 }
    ], fx, fy, pad, w, h, [0, 2.2], [0, 16], false);

    const hv = state.hover.harmEcc;
    if (hv != null) {
      ctx.save(); ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
      ctx.beginPath(); ctx.moveTo(fx(hv), pad.t); ctx.lineTo(fx(hv), h - pad.b); ctx.stroke();
      ctx.restore();
      document.getElementById('harmEccReadout').innerHTML =
        `<span>Vin = <strong>${hv.toFixed(2)} Vpk</strong></span>` +
        `<span style="color:${c.teal}">H2 = <strong>${interp1(pH2, hv).toFixed(2)}%</strong></span>` +
        `<span style="color:${c.orange}">H3 = <strong>${interp1(pH3, hv).toFixed(2)}%</strong></span>` +
        `<span>THD = <strong>${interp1(pThd, hv).toFixed(2)}%</strong></span>`;
    }
  }

  // 3. EL34 harmonics vs load RL
  {
    const canvas = document.getElementById('harmEl34Canvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 48, r: 16, t: 24, b: 36 };
    const el = hData.el34Load;
    const { fx, fy } = drawAxes(ctx, pad, w, h, [1, 5], [1, 2, 3, 4, 5], [0, 20], [0, 5, 10, 15, 20], 'Plate load resistance RL (k\u03a9)', 'Harmonic distortion (%)');
    const pH2 = el.map(r => [r.rlK, r.pentH2]), pH3 = el.map(r => [r.rlK, r.pentH3]), tThd = el.map(r => [r.rlK, r.triThd]);
    drawPolyline(ctx, pH2, fx, fy, pad, w, h, c.teal, 2.6);
    drawPolyline(ctx, pH3, fx, fy, pad, w, h, c.orange, 2.4);
    drawPolyline(ctx, tThd, fx, fy, pad, w, h, c.indigo, 2.0, [6, 4]);
    ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(fx(1.45), fy(0.13), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    drawHaloLabel(ctx, fx(1.52), fy(2.0), 'H2 null (0.13% @ 1.45k)', c.teal, 'left', true);
    placeCurveLabelsCanvas(ctx, [
      { pts: pH2, label: 'Pentode H2', color: c.teal, bold: true, priority: true, atX: 3.6 },
      { pts: pH3, label: 'Pentode H3', color: c.orange, bold: true, priority: true, atX: 4.1 },
      { pts: tThd, label: 'Triode (G2=P) THD', color: c.indigo, bold: true, priority: true, atX: 3.6 }
    ], fx, fy, pad, w, h, [1, 5], [0, 20], false);

    const hv = state.hover.harmEl34;
    if (hv != null) {
      ctx.save(); ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
      ctx.beginPath(); ctx.moveTo(fx(hv), pad.t); ctx.lineTo(fx(hv), h - pad.b); ctx.stroke();
      ctx.restore();
      const pw = interp1(el.map(r => [r.rlK, r.pentW]), hv);
      document.getElementById('harmEl34Readout').innerHTML =
        `<span>RL = <strong>${hv.toFixed(2)} k&Omega;</strong> (${pw.toFixed(1)} W)</span>` +
        `<span style="color:${c.teal}">Pent H2 = <strong>${interp1(pH2, hv).toFixed(2)}%</strong></span>` +
        `<span style="color:${c.orange}">Pent H3 = <strong>${interp1(pH3, hv).toFixed(2)}%</strong></span>` +
        `<span style="color:${c.indigo}">Triode THD = <strong>${interp1(tThd, hv).toFixed(2)}%</strong></span>`;
    }
  }

  // 4. Push-Pull cancellation OR EL84 Amp vs Output Power
  {
    const canvas = document.getElementById('harmPpCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 48, r: 16, t: 24, b: 36 };
    if (state.harmRightMode === 'pp') {
      const pp = hData.pushPull;
      const cats = [['H2', 'h2'], ['H3', 'h3'], ['H4', 'h4'], ['H5', 'h5'], ['THD', 'thd']];
      const { fy, pw } = drawAxes(ctx, pad, w, h, [0, cats.length], [], [0, 8], [0, 2, 4, 6, 8], 'Harmonic component (EL34 @ RL = 2.5 k\u03a9, Vin = 8 Vpk)', 'Harmonic level (%)');
      const step = pw / cats.length, bw = Math.min(24, step * 0.34), yBase = h - pad.b;
      cats.forEach(([lbl, k], i) => {
        const cx = pad.l + (i + 0.5) * step;
        const se = pp.se[k], bal = pp.bal[k];
        ctx.fillStyle = c.teal; ctx.fillRect(cx - bw - 2, fy(se), bw, yBase - fy(se));
        drawHaloLabel(ctx, cx - bw / 2 - 2, fy(se) - 8, se.toFixed(2), c.teal, 'center', true);
        ctx.fillStyle = c.orange; ctx.fillRect(cx + 2, fy(bal), bw, Math.max(0, yBase - fy(bal)));
        drawHaloLabel(ctx, cx + bw / 2 + 2, fy(bal) - 8, bal < 0.01 ? '0.00' : bal.toFixed(2), c.orange, 'center', true);
        ctx.fillStyle = c.muted; ctx.font = '700 12px -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif';
        ctx.textAlign = 'center'; ctx.textBaseline = 'top'; ctx.fillText(lbl, cx, yBase + 7);
      });
      drawHaloLabel(ctx, w - pad.r - 8, pad.t + 14, 'Teal: Single-ended   |   Orange: Balanced Push-Pull', c.fg, 'right', true);
      document.getElementById('harmPpReadout').innerHTML =
        `<span>Single-ended: <strong>H2=${pp.se.h2.toFixed(2)}%, H3=${pp.se.h3.toFixed(2)}%, THD=${pp.se.thd.toFixed(2)}%</strong></span>` +
        `<span>Push-pull: <strong>H2=${pp.bal.h2.toFixed(4)}%, H3=${pp.bal.h3.toFixed(2)}%, THD=${pp.bal.thd.toFixed(2)}%</strong></span>`;
    } else {
      const amp = hData.el84Amp;
      const { fx, fy } = drawAxes(ctx, pad, w, h, [0, 6], [0, 1, 2, 3, 4, 5, 6], [0, 20], [0, 5, 10, 15, 20], 'Speaker output power into 8 \u03a9 (W)', 'ECC83 + EL84 amp distortion (%)');
      const pThd = amp.map(r => [r.pwrW, r.thd]), pH2 = amp.map(r => [r.pwrW, r.h2]), pH3 = amp.map(r => [r.pwrW, r.h3]), pH4 = amp.map(r => [r.pwrW, r.h4]);
      drawPolyline(ctx, pThd, fx, fy, pad, w, h, c.fg, 2, [6, 4]);
      drawPolyline(ctx, pH2, fx, fy, pad, w, h, c.teal, 2.6);
      drawPolyline(ctx, pH3, fx, fy, pad, w, h, c.orange, 2.5);
      drawPolyline(ctx, pH4, fx, fy, pad, w, h, c.indigo, 1.8, [4, 3]);
      placeCurveLabelsCanvas(ctx, [
        { pts: pThd, label: 'THD', color: c.fg, bold: true, priority: true, atX: 4.6 },
        { pts: pH2, label: 'H2', color: c.teal, bold: true, priority: true, atX: 2.8 },
        { pts: pH3, label: 'H3', color: c.orange, bold: true, priority: true, atX: 5.0 },
        { pts: pH4, label: 'H4', color: c.indigo, bold: false, priority: false, atX: 5.2 }
      ], fx, fy, pad, w, h, [0, 6], [0, 20], false);
      document.getElementById('harmPpReadout').innerHTML =
        `<span>0.42 W (50 mVpk): <strong>1.71% H2, 0.47% H3</strong></span>` +
        `<span>4.25 W (200 mVpk): <strong>8.37% H2, 7.24% H3, 11.1% THD</strong></span>`;
    }
  }
}

// ---------- TAB: AMPLIFIERS ----------
function renderAmpKpis() {
  const amp = DATA.amps[state.ampKey];
  const m = amp.meas;
  document.getElementById('ampAcSub').textContent = amp.subtitle;
  const kpis = state.ampKey === 'ecc83_12bh7a'
    ? [
        ['ECC83 Plate Bias', `${m.plate_bias.toFixed(1)} V`, '.MEAS OP plate_bias'],
        ['Output DC Bias', `${m.output_bias.toFixed(1)} V`, '.MEAS OP output_bias'],
        ['1 kHz Voltage Gain', `${m.gain_1khz.toFixed(2)} V/V`, `${(20 * Math.log10(m.gain_1khz)).toFixed(2)} dB`],
        ['Steady-State Output', `${m.output_pp.toFixed(3)} Vpp`, 'From 40 mVpp input']
      ]
    : [
        ['ECC83 Plate Bias', `${m.pre_plate_bias.toFixed(1)} V`, '.MEAS OP pre_plate_bias'],
        ['EL84 Plate-Cathode', `${m.pwr_plate_bias.toFixed(1)} V`, `Vk = ${m.pwr_cathode_bias.toFixed(2)} V`],
        ['EL84 Idle Current', `${(m.pwr_plate_current * 1000).toFixed(2)} mA`, 'Class A1 bias'],
        ['1 kHz Speaker Gain', `${m.speaker_gain_1khz.toFixed(2)} V/V`, `${(20 * Math.log10(m.speaker_gain_1khz)).toFixed(2)} dB`],
        ['8 \u03a9 Speaker Swing', `${m.speaker_pp.toFixed(2)} Vpp`, 'From 100 mVpp input']
      ];
  document.getElementById('ampKpis').innerHTML = kpis.map(([l, v, s]) =>
    `<div class="kpi"><div class="kpi-label">${l}</div><div class="kpi-val">${v}</div><div class="kpi-sub">${s}</div></div>`
  ).join('');
}

function drawAmps() {
  const c = colors();
  const amp = DATA.amps[state.ampKey];
  const dbMode = document.getElementById('ampDbChk').checked;

  // AC Bode
  {
    const canvas = document.getElementById('ampAcCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const pad = { l: 52, r: 16, t: 24, b: 36 };
    const fMin = Math.log10(amp.ac[0][0]), fMax = Math.log10(amp.ac[amp.ac.length - 1][0]);
    const pts = amp.ac.map(([f, g]) => [Math.log10(f), dbMode ? 20 * Math.log10(Math.max(g, 1e-6)) : g]);
    const ydom = dbMode ? [20, 40] : (state.ampKey === 'ecc83_12bh7a' ? [0, 40] : [0, 80]);
    const yticks = dbMode ? [20, 25, 30, 35, 40] : makeTicks(ydom[0], ydom[1], 4);
    const xticks = state.ampKey === 'ecc83_12bh7a'
      ? [{ v: 2, l: '100' }, { v: 3, l: '1k' }, { v: 4, l: '10k' }, { v: 5, l: '100k' }]
      : [{ v: Math.log10(50), l: '50' }, { v: 2, l: '100' }, { v: Math.log10(500), l: '500' }, { v: 3, l: '1k' }, { v: Math.log10(5000), l: '5k' }, { v: 4, l: '10k' }, { v: Math.log10(50000), l: '50k' }];
    const { fx, fy } = drawAxes(ctx, pad, w, h, [fMin, fMax], xticks, ydom, yticks, 'Frequency (Hz, log scale)', dbMode ? 'Gain (dB)' : 'Gain magnitude (V/V)');
    drawPolyline(ctx, pts, fx, fy, pad, w, h, c.teal, 2.6);

    const g1k = interp1(pts, 3.0);
    ctx.fillStyle = c.orange; ctx.strokeStyle = c.surface; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(fx(3.0), fy(g1k), 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();

    const hv = state.hover.ampAc;
    const hf = hv != null ? hv : 3.0;
    const hg = interp1(pts, hf);
    ctx.strokeStyle = c.orange; ctx.setLineDash([4, 3]);
    ctx.beginPath(); ctx.moveTo(fx(hf), pad.t); ctx.lineTo(fx(hf), h - pad.b); ctx.stroke();
    ctx.setLineDash([]);
    const hz = Math.pow(10, hf);
    const hzStr = hz >= 1000 ? (hz / 1000).toFixed(2) + ' kHz' : hz.toFixed(0) + ' Hz';
    document.getElementById('ampAcReadout').innerHTML =
      `<span>Frequency: <strong>${hzStr}</strong></span><span>Gain: <strong>${hg.toFixed(2)} ${dbMode ? 'dB' : 'V/V'}</strong></span>`;
  }

  // Animated TRAN
  {
    const canvas = document.getElementById('ampTranCanvas');
    const { ctx, w, h } = setupCanvas(canvas);
    const tr = amp.tran;
    const t0 = tr[0][0], t1 = tr[tr.length - 1][0];
    const outs = tr.map(r => r[2]);
    const oMin = Math.min(...outs), oMax = Math.max(...outs);
    const oPad = (oMax - oMin) * 0.22;
    const yLo = +(oMin - oPad).toFixed(2), yHi = +(oMax + oPad).toFixed(2);
    const pad = { l: 56, r: 16, t: 24, b: 36 };
    const { fx, fy } = drawAxes(ctx, pad, w, h, [t0, t1], makeTicks(t0, t1, 4), [yLo, yHi], makeTicks(yLo, yHi, 4), 'Time (ms)', `${amp.outLabel} (V)`);

    // Overlay scaled input reference in subtle dashed orange
    const inMax = Math.max(...tr.map(r => Math.abs(r[1]))) || 1;
    const midY = 0.5 * (yLo + yHi), spanY = 0.35 * (yHi - yLo);
    drawPolyline(ctx, tr.map(r => [r[0], midY + (r[1] / inMax) * spanY]), fx, fy, pad, w, h, c.orange, 1.4, [5, 4]);
    drawPolyline(ctx, tr.map(r => [r[0], r[2]]), fx, fy, pad, w, h, c.teal, 2.6);

    const tCur = t0 + (state.ampPhase % 1) * (t1 - t0);
    const vinCur = interp1(tr.map(r => [r[0], r[1]]), tCur);
    const voutCur = interp1(tr.map(r => [r[0], r[2]]), tCur);
    const cx = fx(tCur), cy = fy(voutCur);
    const cyIn = fy(midY + (vinCur / inMax) * spanY);
    const aBounds = { x0: pad.l, y0: pad.t, x1: w - pad.r, y1: h - pad.b };
    ctx.save();
    ctx.strokeStyle = c.muted; ctx.setLineDash([4, 3]);
    ctx.beginPath(); ctx.moveTo(cx, pad.t); ctx.lineTo(cx, h - pad.b); ctx.stroke();
    ctx.setLineDash([]);
    ctx.fillStyle = c.orange; ctx.strokeStyle = '#fff'; ctx.lineWidth = 1.6;
    ctx.beginPath(); ctx.arc(cx, cyIn, 4, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = c.tealSoft;
    ctx.beginPath(); ctx.arc(cx, cy, 11, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = c.teal; ctx.strokeStyle = '#fff'; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(cx, cy, 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.restore();
    const dxShift = cx > (pad.l + (w - pad.r)) / 2 ? -64 : 64;
    drawPill(ctx, cx + dxShift, cy - 16, `${amp.outLabel}=${voutCur.toFixed(2)}V`, c.teal, c.surface, c.teal, aBounds);
    drawPill(ctx, cx + dxShift, cyIn + 16, `Vg_in=${fmtNum(+vinCur.toFixed(1))}mV`, c.orange, c.surface, c.orange, aBounds);

    document.getElementById('ampTranReadout').innerHTML =
      `<span>t = <strong>${tCur.toFixed(3)} ms</strong></span>` +
      `<span style="color:${c.orange}">V(input) = <strong>${vinCur.toFixed(1)} mV</strong> (dashed, scaled)</span>` +
      `<span style="color:${c.teal}">${amp.outLabel} = <strong>${voutCur.toFixed(3)} V</strong></span>`;
  }
}

// ---------- TAB 5: SCORECARD ----------
function renderScorecard() {
  const body = document.getElementById('scoreBody');
  body.innerHTML = DATA.tubes.map(t => {
    const q = t.simQ, ds = t.ds;
    const errs = [
      Math.abs(q.ip - ds.ip) / ds.ip * 100,
      Math.abs(q.gm - ds.gm) / ds.gm * 100,
      Math.abs(q.rp - ds.rp) / ds.rp * 100,
      ...(t.kind === 'pentode' ? [Math.abs(q.ig2 - ds.ig2) / ds.ig2 * 100] : [])
    ];
    const maxE = Math.max(...errs);
    const alias = t.alias !== t.name ? ` <span style="color:var(--muted);font-weight:400">(${t.alias})</span>` : '';
    return `<tr data-tube="${t.name}">
      <td><strong>${t.name}</strong>${alias}</td>
      <td>${t.kind === 'pentode' ? 'Pentode / Tetrode' : 'Triode'}</td>
      <td>${ds.va} V / ${fmtNum(ds.vg)} V</td>
      <td class="num">${q.ip} / ${ds.ip} mA</td>
      <td class="num">${t.kind === 'pentode' ? `${q.ig2} / ${ds.ig2} mA` : '\u2014'}</td>
      <td class="num">${q.gm} / ${ds.gm} mS</td>
      <td class="num">${fmtRp(q.rp)} / ${fmtRp(ds.rp)}</td>
      <td class="num ok-text">&le; ${maxE.toFixed(1)}%</td>
    </tr>`;
  }).join('');
  body.querySelectorAll('tr').forEach(tr => {
    tr.onclick = () => { setTab('plate'); selectTube(tr.dataset.tube); };
  });
}

function setTab(tab) {
  state.tab = tab;
  document.querySelectorAll('.tabs [data-tab]').forEach(b => b.classList.toggle('active', b.dataset.tab === tab));
  document.querySelectorAll('.tab-panel').forEach(p => p.classList.toggle('active', p.id === 'tab-' + tab));
  requestAnimationFrame(renderCurrentTab);
}

function renderCurrentTab() {
  if (state.tab === 'plate') drawPlateAndScope();
  else if (state.tab === 'vgvp') drawTabVgVp();
  else if (state.tab === 'transfer') drawTabTransfer();
  else if (state.tab === 'harmonics') drawTabHarmonics();
  else if (state.tab === 'amps') { renderAmpKpis(); drawAmps(); }
}

// Build tube chip bar & multi-transfer buttons
function buildControls() {
  const bar = document.getElementById('tubeChips');
  const triodes = DATA.tubes.filter(t => t.kind === 'triode');
  const pentodes = DATA.tubes.filter(t => t.kind === 'pentode');
  bar.innerHTML =
    '<span class="chip-group-label">Triodes</span>' +
    triodes.map(t => `<button class="chip" data-tube="${t.name}">${t.name}</button>`).join('') +
    '<span class="chip-group-label" style="margin-left:8px;">Pentodes &amp; Tetrodes</span>' +
    pentodes.map(t => `<button class="chip" data-tube="${t.name}">${t.name}</button>`).join('');
  bar.querySelectorAll('.chip').forEach(b => b.onclick = () => selectTube(b.dataset.tube));

  const trBtns = document.getElementById('multiTrBtns');
  const labels = [['ECC83', 'ECC83'], ['ECC82', 'ECC82'], ['ECC81', 'ECC81'], ['ECC88', 'ECC88'], ['T300B', '300B'], ['EL34', 'EL34']];
  trBtns.innerHTML = labels.map(([k, l]) => `<button class="btn btn-sm ${k === 'ECC83' ? 'active' : ''}" data-mt="${k}">${l}</button>`).join('');
  trBtns.querySelectorAll('button').forEach(b => b.onclick = () => {
    state.multiTrKey = b.dataset.mt;
    trBtns.querySelectorAll('button').forEach(x => x.classList.toggle('active', x === b));
    drawTabTransfer();
  });
}

function wireEvents() {
  document.querySelectorAll('.tabs [data-tab]').forEach(b => b.onclick = () => setTab(b.dataset.tab));
  document.getElementById('themeBtn').onclick = () => {
    document.documentElement.dataset.theme = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
    renderCurrentTab();
  };
  ['slBplus', 'slRL', 'slVg0', 'slVin'].forEach(id => document.getElementById(id).oninput = drawPlateAndScope);
  document.getElementById('modePent').onclick = () => {
    state.pentMode = 'pentode';
    document.getElementById('modePent').classList.add('active');
    document.getElementById('modeTri').classList.remove('active');
    renderTubeKpis(tubeByName[state.tubeName]); drawPlateAndScope();
  };
  document.getElementById('modeTri').onclick = () => {
    state.pentMode = 'triode';
    document.getElementById('modeTri').classList.add('active');
    document.getElementById('modePent').classList.remove('active');
    renderTubeKpis(tubeByName[state.tubeName]); drawPlateAndScope();
  };
  document.getElementById('animToggle').onclick = () => {
    state.animPlaying = !state.animPlaying;
    document.getElementById('animToggle').textContent = state.animPlaying ? 'Pause' : 'Play';
  };
  document.getElementById('animSpeed').onclick = () => {
    const speeds = [0.5, 1, 2];
    state.animSpeed = speeds[(speeds.indexOf(state.animSpeed) + 1) % speeds.length];
    document.getElementById('animSpeed').textContent = state.animSpeed + 'x';
  };

  document.getElementById('ciEcc83').onclick = () => {
    state.constIMode = 'ecc83';
    document.getElementById('ciEcc83').classList.add('active'); document.getElementById('ciCompare').classList.remove('active');
    drawTabVgVp();
  };
  document.getElementById('ciCompare').onclick = () => {
    state.constIMode = 'compare';
    document.getElementById('ciCompare').classList.add('active'); document.getElementById('ciEcc83').classList.remove('active');
    drawTabVgVp();
  };

  document.getElementById('gmTriBtn').onclick = () => {
    state.gmMode = 'triode';
    document.getElementById('gmTriBtn').classList.add('active'); document.getElementById('gmPentBtn').classList.remove('active');
    drawTabTransfer();
  };
  document.getElementById('gmPentBtn').onclick = () => {
    state.gmMode = 'pentode';
    document.getElementById('gmPentBtn').classList.add('active'); document.getElementById('gmTriBtn').classList.remove('active');
    drawTabTransfer();
  };

  [['pdScreen', 'screen'], ['pdVg2', 'vg2'], ['pdTriode', 'triode']].forEach(([id, mode]) => {
    document.getElementById(id).onclick = () => {
      state.pentDetMode = mode;
      ['pdScreen', 'pdVg2', 'pdTriode'].forEach(x => document.getElementById(x).classList.toggle('active', x === id));
      drawTabTransfer();
    };
  });

  document.getElementById('hModePent').onclick = () => {
    state.harmBarMode = 'pentode';
    document.getElementById('hModePent').classList.add('active'); document.getElementById('hModeTri').classList.remove('active');
    drawTabHarmonics();
  };
  document.getElementById('hModeTri').onclick = () => {
    state.harmBarMode = 'triode';
    document.getElementById('hModeTri').classList.add('active'); document.getElementById('hModePent').classList.remove('active');
    drawTabHarmonics();
  };
  document.getElementById('hSubPP').onclick = () => {
    state.harmRightMode = 'pp';
    document.getElementById('hSubPP').classList.add('active'); document.getElementById('hSubAmp').classList.remove('active');
    drawTabHarmonics();
  };
  document.getElementById('hSubAmp').onclick = () => {
    state.harmRightMode = 'amp';
    document.getElementById('hSubAmp').classList.add('active'); document.getElementById('hSubPP').classList.remove('active');
    drawTabHarmonics();
  };

  document.getElementById('ampSel1').onclick = () => {
    state.ampKey = 'ecc83_12bh7a';
    document.getElementById('ampSel1').classList.add('active'); document.getElementById('ampSel2').classList.remove('active');
    renderAmpKpis(); drawAmps();
  };
  document.getElementById('ampSel2').onclick = () => {
    state.ampKey = 'ecc83_el84';
    document.getElementById('ampSel2').classList.add('active'); document.getElementById('ampSel1').classList.remove('active');
    renderAmpKpis(); drawAmps();
  };
  document.getElementById('ampDbChk').onchange = drawAmps;
  document.getElementById('ampAnimBtn').onclick = () => {
    state.ampPlaying = !state.ampPlaying;
    document.getElementById('ampAnimBtn').textContent = state.ampPlaying ? 'Pause .TRAN' : 'Play .TRAN';
  };

  function bindHover(canvasId, key, xmin, xmax, padL, padR, cb) {
    const el = document.getElementById(canvasId);
    el.addEventListener('mousemove', e => {
      const r = el.getBoundingClientRect();
      const f = (e.clientX - r.left - padL) / (r.width - padL - padR);
      state.hover[key] = (f >= 0 && f <= 1) ? xmin + f * (xmax - xmin) : null;
      cb();
    });
    el.addEventListener('mouseleave', () => { state.hover[key] = null; cb(); });
  }
  bindHover('eccStageCanvas', 'eccStage', -4, 1, 50, 16, drawTabVgVp);
  bindHover('eccSsCanvas', 'eccSs', 0, 3, 48, 44, drawTabVgVp);
  bindHover('triStageCanvas', 'triStage', -18, 0, 50, 16, drawTabVgVp);
  bindHover('harmEccCanvas', 'harmEcc', 0, 2.2, 48, 16, drawTabHarmonics);
  bindHover('harmEl34Canvas', 'harmEl34', 1, 5, 48, 16, drawTabHarmonics);
  const acEl = document.getElementById('ampAcCanvas');
  acEl.addEventListener('mousemove', e => {
    const r = acEl.getBoundingClientRect(), amp = DATA.amps[state.ampKey];
    const lo = Math.log10(amp.ac[0][0]), hi = Math.log10(amp.ac[amp.ac.length - 1][0]);
    const f = (e.clientX - r.left - 52) / (r.width - 68);
    state.hover.ampAc = (f >= 0 && f <= 1) ? lo + f * (hi - lo) : null;
    drawAmps();
  });
  acEl.addEventListener('mouseleave', () => { state.hover.ampAc = null; drawAmps(); });

  window.addEventListener('resize', renderCurrentTab);
}

// Smooth animation loop (only repaints active animated tab)
let lastTs = 0;
function tick(ts) {
  const dt = lastTs ? Math.min(0.05, (ts - lastTs) / 1000) : 0;
  lastTs = ts;
  if (state.tab === 'plate' && state.animPlaying) {
    state.phase = (state.phase + dt * 2.4 * state.animSpeed) % (Math.PI * 4);
    drawPlateAndScope();
  } else if (state.tab === 'amps' && state.ampPlaying) {
    state.ampPhase = (state.ampPhase + dt * 0.28) % 1;
    drawAmps();
  }
  requestAnimationFrame(tick);
}

initTheme();
buildControls();
wireEvents();
renderScorecard();
selectTube('ECC83');
requestAnimationFrame(tick);
</script>
</body>
</html>
"""


def generate():
    INTERACTIVE_DIR.mkdir(parents=True, exist_ok=True)
    payload = _build_payload()
    encoded = json.dumps(payload, separators=(",", ":"))
    html = HTML_TEMPLATE.replace("__PAYLOAD__", encoded)
    out = INTERACTIVE_DIR / "vacuum-tubes-explorer.html"
    out.write_text(html, encoding="utf-8", newline="\n")
