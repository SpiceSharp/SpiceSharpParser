"""Vector diagrams and plots for the Complete Junior Audio Circuits with SPICE Handbook.

Generates 3 high-clarity educational SVG figures:
  1. audio-handbook-signal-chain-diagram.svg  — End-to-end audio chain (Air -> Pickup -> Buffer -> Preamp -> EQ -> Power Amp -> Speaker)
  2. audio-handbook-rc-pot-bias-diagram.svg   — 4 Beginner Superpowers: DC Elevator Bias, RC Filters, Log vs Lin Pot, 10x Impedance Bridging
  3. audio-handbook-four-analyses-plot.svg    — Your 4 SPICE X-Ray Scopes (.OP, .AC, .TRAN, .FOUR) side-by-side on one audio circuit
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from plotting import Figure, TEAL, ORANGE, INK, MUTED, GRID
from schematic_primitives import (
    INDIGO, DANGER, TINT_TEAL, TINT_ORANGE,
    resistor_h, cap_h, cap_v, gnd, stage_box,
)

TINT_INDIGO = "#eef1f8"
TINT_RED = "#fdecec"


def draw_signal_chain_diagram():
    """Big-picture end-to-end audio signal chain map with voltages, impedances & SPICE scopes."""
    f = Figure(
        "The Complete Audio Signal Chain (From Sound Wave to Speaker)",
        "Every audio system — guitar amp, hi-fi stereo, or studio mixer — is just these 6 simple building blocks in a row.",
        455,
    )

    # Top flow row (6 stages)
    y_box = 86
    h_box = 104
    stages = [
        (26,  112, "1. Source", "Mic / Guitar\n1 mV – 100 mV\nHigh-Z (10kΩ)", TINT_INDIGO, INDIGO),
        (152, 112, "2. Buffer", "Unity (1×)\nZin ≥ 1 MΩ\nZout ≈ 100 Ω", TINT_TEAL, TEAL),
        (278, 112, "3. Preamp", "Voltage Gain\n+20 to +40 dB\n(10× to 100×)", TINT_TEAL, TEAL),
        (404, 112, "4. Tone / FX", "RC Filters, EQ\nVolume Pot or\nDiode Overdrive", TINT_ORANGE, ORANGE),
        (530, 112, "5. Power Amp", "Current Gain\nClass-AB Driver\nZout < 0.1 Ω", TINT_ORANGE, ORANGE),
        (656, 118, "6. Speaker", "8 Ω Voice Coil\nTurns Volts &\nAmps → Air!", TINT_RED, DANGER),
    ]

    for i, (x, w, title, sub, fill, stroke) in enumerate(stages):
        stage_box(f, x, y_box, w, h_box, title, sub, fill, stroke)
        if i < len(stages) - 1:
            nx = stages[i + 1][0]
            ym = y_box + h_box / 2
            f.line(x + w, ym, nx - 4, ym, INK, 2.2)
            # Arrowhead
            f.content.append(
                f'<polygon points="{nx},{ym} {nx-7},{ym-4.5} {nx-7},{ym+4.5}" fill="{INK}"/>'
            )

    # Signal voltage growth bar underneath
    f.rect(26, 212, 748, 86, "#f7fafc", GRID, 10)
    f.text(40, 232, "How the Signal Grows Along the Chain (Voltage, Current & Power):", INK, 11.5, "start", bold=True)

    # Visual amplitude sine-wave cartoons under each stage
    wave_specs = [
        (82,  4,  INDIGO, "0.02 Vpk (Tiny!)"),
        (208, 4,  TEAL,   "0.02 Vpk (Stronger)"),
        (334, 13, TEAL,   "0.50 Vpk (Line!)"),
        (460, 13, ORANGE, "0.50 Vpk (Shaped)"),
        (586, 18, ORANGE, "12 Vpk · 1.5 A!"),
        (715, 18, DANGER, "9 Watts Acoustic!"),
    ]
    for cx, amp, col, lbl in wave_specs:
        pts = []
        for k in range(37):
            t = k / 36.0
            px = cx - 40 + 80 * t
            py = 260 - amp * math.sin(2 * math.pi * 2.0 * t)
            pts.append(f"{px:.1f},{py:.1f}")
        f.content.append(
            f'<polyline points="{" ".join(pts)}" fill="none" stroke="{col}" stroke-width="2.1"/>'
        )
        f.text(cx, 291, lbl, col, 9.0, "middle", bold=True)

    # Bottom row: Which SPICE analysis checks what
    f.rect(26, 314, 748, 118, "#ffffff", GRID, 10)
    f.text(40, 336, "How SPICE Lets You Inspect Every Stage Safely on Your Computer (Zero Fried Parts!):", INK, 11.5, "start", bold=True)

    cards = [
        (40,  172, ".OP (DC Bias)", "Checks idle DC volts\nIs every stage centered\nwith headroom?", TINT_INDIGO, INDIGO),
        (222, 172, ".AC (Tone / EQ)", "Sweeps 20 Hz → 20 kHz\nShows bass loss, treble\nroll-off & impedance Z", TINT_TEAL, TEAL),
        (404, 172, ".TRAN (Scope)", "Plots V(t) over time\nReveals clipping, sag,\nstartup & ringing", TINT_ORANGE, ORANGE),
        (586, 174, ".FOUR (Harmonics)", "Measures THD % & H2–H9\nProves hi-fi clean vs.\nwarm musical grit", TINT_RED, DANGER),
    ]
    for x, w, title, sub, fill, stroke in cards:
        stage_box(f, x, 348, w, 72, title, sub, fill, stroke)

    f.diagram("audio-handbook-signal-chain")


def draw_rc_pot_bias_diagram():
    """Four beginner audio superpowers in a crisp 2x2 visual cheat-sheet."""
    f = Figure(
        "The 4 Beginner Audio Superpowers (Memorize These and Read Any Schematic!)",
        "DC elevator biasing, RC frequency doorways, Audio-taper volume pots, and the 10× Impedance Bridging rule.",
        490,
    )

    # --- QUADRANT 1: DC Elevator Biasing & Coupling Cap ---
    f.rect(24, 62, 368, 198, "#ffffff", GRID, 10)
    f.text(38, 84, "1. The DC 'Elevator' & Coupling Capacitor", TEAL, 12.0, "start", bold=True)
    f.text(38, 100, "A +9 V battery can't swing below 0 V — lift AC to +4.5 V!", MUTED, 9.8, "start")

    # Left wave around 0V -> Cap -> Middle wave around +4.5V -> Cap -> Right wave around 0V
    for x0, cy, col, lbl in [(52, 185, INDIGO, "In: ±1 V\n(0 V DC)"), (196, 148, ORANGE, "Inside: +4.5 V ± 1 V\n(Safe mid-rail!)"), (336, 185, TEAL, "Out: ±1 V\n(0 V DC)")]:
        # Reference line
        f.line(x0 - 22, cy, x0 + 22, cy, GRID, 1.2, True)
        pts = []
        for k in range(29):
            t = k / 28.0
            px = x0 - 20 + 40 * t
            py = cy - 16 * math.sin(2 * math.pi * 1.5 * t)
            pts.append(f"{px:.1f},{py:.1f}")
        f.content.append(f'<polyline points="{" ".join(pts)}" fill="none" stroke="{col}" stroke-width="2.2"/>')
        lines = lbl.split("\n")
        for li, ln in enumerate(lines):
            f.text(x0, 224 + li * 13, ln, col, 8.8, "middle", bold=(li == 0))

    # Coupling capacitors between them
    cap_h(f, 94, 152, 166, "C_in", "blocks DC")
    cap_h(f, 240, 298, 166, "C_out", "blocks DC")
    f.text(196, 118, "+4.5 V Vref Bias", ORANGE, 8.8, "middle", bold=True)
    f.line(38, 206, 378, 206, "#cfdbe6", 1.0, True)
    f.text(122, 217, "0 V GND", MUTED, 8.0, "middle")

    # --- QUADRANT 2: RC High-Pass vs Low-Pass Doorways ---
    f.rect(408, 62, 368, 198, "#ffffff", GRID, 10)
    f.text(422, 84, "2. RC Filters: Cap = Frequency Doorway", ORANGE, 12.0, "start", bold=True)
    f.text(422, 100, "Cutoff f_c = 1 / (2π · R · C)  →  −3 dB (70.7% voltage)", MUTED, 9.8, "start")

    # Mini HPF on left half
    f.rect(422, 114, 164, 134, TINT_TEAL, "#9fd3d6", 7)
    f.text(504, 130, "HIGH-PASS (Blocks DC/Bass)", TEAL, 9.2, "middle", bold=True)
    cap_h(f, 444, 504, 158, "C", "")
    f.line(434, 158, 444, 158, INK, 1.8)
    f.line(504, 158, 548, 158, INK, 1.8)
    # Vertical R to ground
    f.line(520, 158, 520, 170, INK, 1.8)
    f.rect(514, 170, 12, 26, "#fff", INK, 2)
    f.line(520, 196, 520, 206, INK, 1.8)
    gnd(f, 520, 206)
    f.text(538, 186, "R", INK, 9.0, "start", bold=True)
    f.text(504, 234, "Treble passes · Bass cut", INK, 8.5, "middle")

    # Mini LPF on right half
    f.rect(598, 114, 164, 134, TINT_ORANGE, "#e5b89e", 7)
    f.text(680, 130, "LOW-PASS (Tone Knob)", ORANGE, 9.2, "middle", bold=True)
    f.line(610, 158, 628, 158, INK, 1.8)
    resistor_h(f, 628, 682, 158, "R", "")
    f.line(682, 158, 742, 158, INK, 1.8)
    cap_v(f, 710, 158, 206, "C", "")
    gnd(f, 710, 206)
    f.text(680, 234, "Bass passes · Treble shunted", INK, 8.5, "middle")

    # --- QUADRANT 3: Linear vs Audio-Log Volume Pot ---
    f.rect(24, 274, 368, 196, "#ffffff", GRID, 10)
    f.text(38, 296, "3. Why Volume Knobs Use 'Log' (Audio A-Taper)", INDIGO, 12.0, "start", bold=True)
    f.text(38, 312, "Human ears hear logarithmically — Linear pots jump too fast!", MUTED, 9.8, "start")

    px0, px1, py0, py1 = 68, 358, 330, 434
    f.line(px0, py1, px1, py1, INK, 1.4)
    f.line(px0, py0, px0, py1, INK, 1.4)
    # Linear taper (straight diagonal)
    f.line(px0, py1, px1, py0, ORANGE, 2.4, True)
    # Audio Log taper (approx x^2.2 curve)
    pts_log = []
    for k in range(41):
        t = k / 40.0
        x = px0 + (px1 - px0) * t
        y = py1 - (py1 - py0) * (t ** 2.3)
        pts_log.append(f"{x:.1f},{y:.1f}")
    f.content.append(f'<polyline points="{" ".join(pts_log)}" fill="none" stroke="{TEAL}" stroke-width="2.8"/>')

    # Midpoint annotation at 50% knob rotation
    mx = (px0 + px1) / 2
    f.line(mx, py0, mx, py1, GRID, 1.2, True)
    f.dot(mx, py1 - (py1 - py0) * 0.5, ORANGE)
    f.dot(mx, py1 - (py1 - py0) * (0.5 ** 2.3), TEAL)
    f.text(mx - 6, py1 - (py1 - py0) * 0.5 - 8, "Linear B: 50% V (−6 dB!)", ORANGE, 8.8, "end", bold=True)
    f.text(mx + 6, py1 - (py1 - py0) * (0.5 ** 2.3) + 12, "Audio A: ~15–20% V (smooth!)", TEAL, 8.8, "start", bold=True)
    f.text(px0, py1 + 15, "0%", MUTED, 8.5, "middle")
    f.text(mx, py1 + 15, "50% Knob Turn", INK, 8.8, "middle", bold=True)
    f.text(px1, py1 + 15, "100%", MUTED, 8.5, "middle")
    f.text(44, (py0 + py1) / 2, "V_out", MUTED, 8.8, "middle")

    # --- QUADRANT 4: 10x Impedance Bridging Rule ---
    f.rect(408, 274, 368, 196, "#ffffff", GRID, 10)
    f.text(422, 296, "4. The 10× Impedance Bridging Rule", TEAL, 12.0, "start", bold=True)
    f.text(422, 312, "Every connection is a hidden divider: V_in = V_src · Z_in / (Z_out + Z_in)", MUTED, 9.4, "start")

    # Bad case bar
    f.rect(424, 326, 336, 56, TINT_RED, "#e2a3a3", 7)
    f.text(436, 344, "BAD: High-Z Pickup (50 kΩ) → Low-Z Input (10 kΩ)", DANGER, 9.4, "start", bold=True)
    f.text(436, 362, "V_in = 10k / (50k + 10k) = 16.7% left! (−15.6 dB signal lost!)", INK, 9.0, "start")

    # Good case bar
    f.rect(424, 394, 336, 62, TINT_TEAL, "#9fd3d6", 7)
    f.text(436, 412, "GOOD: Pickup (50 kΩ) → Buffered Input (1 MΩ, Z_in ≥ 10× Z_out)", TEAL, 8.4, "start", bold=True)
    f.text(436, 430, "V_in = 1000k / (50k + 1000k) = 95.2% preserved! (−0.4 dB)", INK, 9.0, "start")
    f.text(436, 446, "Rule: Keep Output Z LOW and next stage's Input Z HIGH!", TEAL, 8.8, "start", bold=True)

    f.diagram("audio-handbook-rc-pot-bias")


def draw_four_analyses_plot():
    """2x2 visual tour of .OP, .AC, .TRAN, and .FOUR on a single audio preamp."""
    f = Figure(
        "Your 4 SPICE X-Ray Scopes on One Audio Preamp (.OP, .AC, .TRAN, .FOUR)",
        "Each SPICE command reveals a different physical truth — together they guarantee a circuit works before you touch a soldering iron.",
        490,
    )

    # --- PANEL 1 (TL): .OP DC Operating Point ---
    f.rect(24, 62, 368, 196, "#ffffff", GRID, 10)
    f.text(38, 84, "1. .OP  —  DC Operating Point (Idle Health Check)", INDIGO, 11.8, "start", bold=True)
    f.text(38, 100, "Freezes time with AC = 0 V to verify bias voltages & headroom.", MUTED, 9.4, "start")

    # Vertical voltage ladder showing +12 V rail, Vc = 6.2 V centered, Ve = 1.0 V, 0 V GND
    bx = 76
    f.rect(bx - 16, 116, 32, 124, "#eef3f8", GRID, 4)
    # Headroom arrows
    f.line(bx - 22, 116, bx + 22, 116, DANGER, 2.0)
    f.text(bx + 28, 120, "+12.0 V Supply Rail (Top Ceiling)", DANGER, 9.0, "start", bold=True)
    f.line(bx - 22, 176, bx + 22, 176, TEAL, 2.6)
    f.dot(bx, 176, TEAL)
    f.text(bx + 28, 174, "V(collector) = +6.2 V  ← RIGHT IN THE MIDDLE!", TEAL, 9.2, "start", bold=True)
    f.text(bx + 28, 188, "Room to swing ±5 V up & down cleanly!", INK, 8.6, "start")
    f.line(bx - 22, 224, bx + 22, 224, ORANGE, 1.8)
    f.text(bx + 28, 227, "V(emitter) = +1.0 V (Sets stable 1 mA bias)", ORANGE, 8.8, "start", bold=True)
    f.line(bx - 22, 240, bx + 22, 240, INK, 1.8)
    f.text(bx + 28, 244, "0.0 V Ground (Bottom Floor)", MUTED, 8.6, "start")

    # --- PANEL 2 (TR): .AC Frequency Response ---
    f.rect(408, 62, 368, 196, "#ffffff", GRID, 10)
    f.text(422, 84, "2. .AC  —  Frequency Response (20 Hz – 20 kHz)", TEAL, 11.8, "start", bold=True)
    f.text(422, 100, "Shows flat midrange gain & where bass/treble roll off (−3 dB).", MUTED, 9.4, "start")

    ax0, ax1, ay0, ay1 = 446, 760, 114, 232
    f.line(ax0, ay1, ax1, ay1, INK, 1.3)
    f.line(ax0, ay0, ax0, ay1, INK, 1.3)
    # 20 dB flat plateau with 15 Hz HPF & 60 kHz LPF vs bad small cap (200 Hz HPF)
    pts_good, pts_bad = [], []
    for k in range(120):
        lf = 1.0 + 4.0 * (k / 119.0)  # 10 Hz to 100 kHz
        freq = 10.0 ** lf
        hp_g = freq / math.hypot(freq, 16.0)
        lp_g = 1.0 / math.hypot(1.0, freq / 50000.0)
        db_g = 20.0 + 20.0 * math.log10(hp_g * lp_g)
        hp_b = freq / math.hypot(freq, 220.0)
        db_b = 20.0 + 20.0 * math.log10(hp_b * lp_g)
        x = ax0 + (ax1 - ax0) * ((lf - 1.0) / 4.0)
        yg = ay1 - (ay1 - ay0) * (max(0.0, min(25.0, db_g)) / 25.0)
        yb = ay1 - (ay1 - ay0) * (max(0.0, min(25.0, db_b)) / 25.0)
        pts_good.append(f"{x:.1f},{yg:.1f}")
        pts_bad.append(f"{x:.1f},{yb:.1f}")
    f.content.append(f'<polyline points="{" ".join(pts_bad)}" fill="none" stroke="{ORANGE}" stroke-width="2.0" stroke-dasharray="5,3"/>')
    f.content.append(f'<polyline points="{" ".join(pts_good)}" fill="none" stroke="{TEAL}" stroke-width="2.6"/>')
    f.text(600, 128, "Good Cap (1 µF): Flat +20 dB!", TEAL, 8.8, "middle", bold=True)
    f.text(535, 194, "Tiny Cap (10 nF): Bass gone!", ORANGE, 8.5, "start", bold=True)
    for f_lbl, lf in [("20", 1.301), ("100", 2.0), ("1k", 3.0), ("20k", 4.301)]:
        tx = ax0 + (ax1 - ax0) * ((lf - 1.0) / 4.0)
        f.text(tx, ay1 + 13, f_lbl, MUTED, 8.2, "middle")

    # --- PANEL 3 (BL): .TRAN Time-Domain Waveform ---
    f.rect(24, 274, 368, 196, "#ffffff", GRID, 10)
    f.text(38, 296, "3. .TRAN  —  Virtual Oscilloscope (Volts vs. Time)", ORANGE, 11.8, "start", bold=True)
    f.text(38, 312, "Watch your actual 1 kHz sine wave stay clean — or clip flat!", MUTED, 9.4, "start")

    tx0, tx1, ty_mid = 48, 374, 386
    f.line(tx0, ty_mid, tx1, ty_mid, GRID, 1.2)
    f.line(tx0, ty_mid - 42, tx1, ty_mid - 42, DANGER, 1.2, True)
    f.line(tx0, ty_mid + 42, tx1, ty_mid + 42, DANGER, 1.2, True)
    pts_clean, pts_clip = [], []
    for k in range(121):
        t = k / 120.0
        x = tx0 + (tx1 - tx0) * t
        vc = 30.0 * math.sin(2 * math.pi * 2.0 * t)
        vr = 68.0 * math.sin(2 * math.pi * 2.0 * t)
        vcl = max(-42.0, min(42.0, vr))
        pts_clean.append(f"{x:.1f},{ty_mid - vc:.1f}")
        pts_clip.append(f"{x:.1f},{ty_mid - vcl:.1f}")
    f.content.append(f'<polyline points="{" ".join(pts_clip)}" fill="none" stroke="{ORANGE}" stroke-width="2.2" stroke-dasharray="5,3"/>')
    f.content.append(f'<polyline points="{" ".join(pts_clean)}" fill="none" stroke="{TEAL}" stroke-width="2.5"/>')
    f.text(tx0 + 6, ty_mid - 47, "Clipping Rail Ceiling", DANGER, 8.4, "start", bold=True)
    f.text(210, 456, "Solid = Clean Sine (0.2% THD) · Dashed = Overdriven/Clipped!", INK, 8.6, "middle", bold=True)

    # --- PANEL 4 (BR): .FOUR Harmonic Distortion Spectrum ---
    f.rect(408, 274, 368, 196, "#ffffff", GRID, 10)
    f.text(422, 296, "4. .FOUR  —  Harmonic Spectrum (THD & Tone Color)", DANGER, 11.8, "start", bold=True)
    f.text(422, 312, "Counts extra overtones (2 kHz, 3 kHz, 5 kHz...) added by the circuit.", MUTED, 9.4, "start")

    fx0, fy_bot, fy_top = 448, 434, 330
    f.line(432, fy_bot, 760, fy_bot, INK, 1.3)
    bars = [
        ("H1\n1 kHz", 100.0, TEAL, "Fundamental"),
        ("H2\n2 kHz", 14.0, INDIGO, "Warm"),
        ("H3\n3 kHz", 26.0, ORANGE, "Crunch"),
        ("H4\n4 kHz", 4.0, INDIGO, ""),
        ("H5\n5 kHz", 12.0, DANGER, "Bite"),
        ("H7\n7 kHz", 6.0, DANGER, "Fizz"),
    ]
    bw = 46
    for i, (lbl, pct, col, tag) in enumerate(bars):
        bx_bar = fx0 + i * 52
        bh = (fy_bot - fy_top) * (pct / 100.0)
        f.rect(bx_bar, fy_bot - bh, 30, bh, col, "none", 3)
        f.text(bx_bar + 15, fy_bot + 13, lbl.split("\n")[0], INK, 9.0, "middle", bold=True)
        f.text(bx_bar + 15, fy_bot + 24, lbl.split("\n")[1], MUTED, 7.6, "middle")
        if tag:
            f.text(bx_bar + 15, fy_bot - bh - 5, tag, col, 7.8, "middle", bold=True)

    f._write("audio-handbook-four-analyses-plot.svg")


def draw():
    draw_signal_chain_diagram()
    draw_rc_pot_bias_diagram()
    draw_four_analyses_plot()


if __name__ == "__main__":
    draw()
    print("Generated 3 audio handbook SVG figures.")
