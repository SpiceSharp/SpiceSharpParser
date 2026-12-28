"""Companion diagrams and plots for the Speaker & Headphone Frequency Response junior guide."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, stage_box, wire,
)


def _draw_ear_target_diagram():
    f = Figure(
        "Why Speakers Measure Flat While Neutral Headphones Peak +10 dB at 3 kHz!",
        "Architecture diagram comparing free-field speaker propagation through the outer ear pinna and ear canal against over-ear headphones and in-ear monitors, explaining target curves and the 1/8th impedance rule.",
        412,
    )
    f.text(
        26, 56,
        "Your outer ear (pinna) & ear canal naturally boost 3 kHz by +10–14 dB — headphones bypass it, so they must bake that peak in!",
        MUTED, 12.1, "start",
    )

    # Row 1: Free-Field Loudspeaker
    f.rect(26, 72, 748, 86, TINT_TEAL, "#9ecfd4", 9)
    f.text(40, 91, "1. Loudspeaker in Free Air → Target Curve = FLAT 0 dB On-Axis (Gentle Downward Tilt in Real Room!)", TEAL, 10.4, "start", bold=True)
    stage_box(f, 40, 102, 132, 44, "Flat Speaker", "0 dB (20Hz–20kHz)", TINT_TEAL, TEAL, TEAL)
    f.arrow(172, 124, 202, 124, TEAL, 2.0)
    stage_box(f, 204, 102, 148, 44, "Room & Air Path", "Baffle step + Modes", TINT_SLATE, SLATE, INK)
    f.arrow(352, 124, 382, 124, TEAL, 2.0)
    stage_box(f, 384, 102, 166, 44, "Outer Ear (Pinna)", "Adds +10 dB @ 3 kHz!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(550, 124, 580, 124, TEAL, 2.0)
    stage_box(f, 582, 102, 178, 44, "Eardrum Sees:", "Natural +10 dB @ 3 kHz!", TINT_TEAL, TEAL, TEAL)

    # Row 2: Over-Ear Headphone
    f.rect(26, 168, 748, 86, TINT_WARN, "#e7bfa9", 9)
    f.text(40, 187, "2. Over-Ear Headphone → Bypasses Room & Outer Pinna → Needs Harman Target (+10 dB @ 3 kHz!)", ORANGE, 10.4, "start", bold=True)
    stage_box(f, 40, 198, 178, 44, "Headphone Driver", "Baked-in +10 dB @ 3 kHz!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(218, 220, 252, 220, ORANGE, 2.0)
    stage_box(f, 254, 198, 168, 44, "Ear Cup Seal", "Controls sub-bass!", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(422, 220, 456, 220, ORANGE, 2.0)
    stage_box(f, 458, 198, 118, 44, "Ear Canal", "Partial gain", TINT_SLATE, SLATE, INK)
    f.arrow(576, 220, 606, 220, ORANGE, 2.0)
    stage_box(f, 608, 198, 152, 44, "Eardrum Sees:", "Same Natural Balance!", TINT_TEAL, TEAL, TEAL)

    # Row 3: In-Ear Monitor (IEM) + 1/8th Rule
    f.rect(26, 264, 748, 84, TINT_SLATE, INDIGO, 9)
    f.text(40, 283, "3. In-Ear Monitor (IEM) → Bypasses Entire Outer Ear → Needs Largest Pinna Peak (+12–14 dB) & Z_out < 1 Ω!", INDIGO, 10.4, "start", bold=True)
    stage_box(f, 40, 294, 196, 42, "Multi-BA / Dynamic IEM", "Wild 10–50 Ω Z(f) swings!", TINT_DANGER, DANGER, DANGER)
    f.arrow(236, 315, 268, 315, INDIGO, 2.0)
    stage_box(f, 270, 294, 212, 42, "Direct Into Ear Canal", "Zero room reflections · Big seal!", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(482, 315, 514, 315, INDIGO, 2.0)
    stage_box(f, 516, 294, 244, 42, "Golden 1/8th Amp Rule!", "Keep Amp Z_out ≤ Z_hp / 8 (≤ 1 Ω IEM!)", TINT_TEAL, TEAL, TEAL)

    banner(f, 360, "Why 'Flat' on a Headphone Rig Sounds Terrible:  A Flat Coupler Measurement Means Missing the Ear's Natural +10 dB 3 kHz Presence!",
           "Always compare raw headphone graphs against a Target Curve (Harman 2018/2019 or Diffuse-Field Tilt) — NOT a horizontal 0 dB line!")
    f.diagram("speaker-headphone-ear-target")


def _draw_headphone_target_and_zout_plot():
    f = Figure(
        "Headphone Target Curve (Harman) & The 1/8th Output-Impedance Rule",
        "Harman over-ear target curve versus raw flat response and open-back bass roll-off on the left, and frequency-response skew caused by a 30-ohm amp output impedance across planar, 300-ohm dynamic, and 16-ohm multi-BA IEM loads on the right.",
        392,
    )
    f.text(
        26, 56,
        "Left: What a 'neutral' headphone actually measures on a coupler · Right: How a 30 Ω amp jack warps multi-BA IEMs by +5 dB!",
        MUTED, 12.1, "start",
    )

    lfs = [1.3 + 3.0 * i / 150.0 for i in range(151)]

    # Left panel: Harman Over-Ear Target Curve vs Open-Back Roll-off vs Raw Flat
    def harman_oe(f_hz):
        lf = math.log10(f_hz)
        # Smooth analytical approximation of Harman AE/OE 2018 target (normalized 0 dB @ 400-800 Hz):
        # +5.5 dB smooth sub-bass shelf below 120 Hz + +10.5 dB pinna gain peak around 3 kHz + gentle >10 kHz roll
        bass = 5.2 / (1.0 + (f_hz / 95.0) ** 2.2)
        pinna = 10.5 * math.exp(-((lf - math.log10(3100.0)) / 0.28) ** 2)
        upper = 3.2 * math.exp(-((lf - math.log10(6200.0)) / 0.24) ** 2)
        air = -6.0 / (1.0 + (15500.0 / f_hz) ** 2.6)
        return bass + pinna + upper + air

    def open_back(f_hz):
        # Classic neutral open-back (HD600-style): follows Harman mids/pinna closely, rolls off sub-bass below 60 Hz!
        base = harman_oe(f_hz)
        bass_diff = -5.2 / (1.0 + (f_hz / 95.0) ** 2.2) - 4.5 / (1.0 + (f_hz / 42.0) ** 2.5)
        return base + bass_diff

    p1 = _Panel(
        f, (58, 108, 392, 316), (1.3, 4.3), (-10.0, 15.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-10, -5, 0, 5, 10, 15],
        "1. Headphone Coupler Curve vs. Harman Target",
        "1.3=20 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 4.3=20 kHz",
        "log10(Frequency in Hz)  ·  Coupler SPL (dB rel. 500 Hz)",
    )
    p1.shade_x(3.25, 3.72, TINT_WARN, "Pinna Gain", 0.91, ORANGE, 8.5)
    p1.draw_grid()

    p1.curve([(1.3, 0.0), (4.3, 0.0)], SLATE, 1.8, "4 4")
    p1.curve([(lf, open_back(10 ** lf)) for lf in lfs], INDIGO, 2.4, "6 3")
    p1.curve([(lf, harman_oe(10 ** lf)) for lf in lfs], TEAL, 3.0)

    _halo_text(f, p1.fx(3.48), p1.fy(12.2), "+10.5 dB @ 3 kHz!", TEAL, 8.4, "middle", True)
    _halo_text(f, p1.fx(1.36), p1.fy(6.8), "Harman Bass Shelf", TEAL, 8.2, "start", True)
    _halo_text(f, p1.fx(1.36), p1.fy(-6.5), "Open-Back Roll-off", INDIGO, 8.2, "start", True)
    _halo_text(f, p1.fx(2.5), p1.fy(-2.2), "Raw Flat = Muffled!", SLATE, 8.0, "middle", True)

    # Right panel: Tonal Error (dB) when driven by Z_out = 30 Ohm amp across Planar, 300-Ohm Dynamic, and 16-Ohm Multi-BA IEM!
    def z_planar(freq):
        return complex(32.0, 0.0)

    def z_dyn300(freq):
        w = 2.0 * math.pi * freq
        y = (1.0 / 220.0) + (1.0 / complex(0.0, w * 0.65)) + complex(0.0, w * 3.9e-6)  # ~100 Hz peak -> 520 Ohm!
        return complex(300.0, w * 2e-3) + (1.0 / y)

    def z_ba_iem(freq):
        # Multi-BA IEM: 12 Ohm bass driver || 48 Ohm tweeter branch rising around 3 kHz -> 12 Ohm -> 48 Ohm swing!
        w = 2.0 * math.pi * freq
        z_lo = complex(12.0, w * 1.4e-3)
        z_hi = complex(48.0, -1.0 / (w * 2.2e-6))
        return 1.0 / ((1.0 / z_lo) + (1.0 / z_hi))

    def skew_db(z_fn, z_out=30.0):
        ref_z = z_fn(400.0)
        ref = abs(ref_z / (ref_z + z_out))
        pts = []
        for lf in lfs:
            z = z_fn(10 ** lf)
            val = abs(z / (z + z_out))
            pts.append((lf, 20.0 * math.log10(val / ref)))
        return pts

    p2 = _Panel(
        f, (452, 108, 774, 266), (1.3, 4.3), (-3.0, 6.5),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-2, 0, 2, 4, 6],
        "2. Tonal Skew From a 30 Ω Amp Jack (1/8th Rule!)",
        "Deviation from an ideal 0 Ω amp (rel. 400 Hz)",
        "log10(Frequency in Hz)  ·  Frequency Response Error (dB)",
    )
    p2.draw_grid()
    f.line(p2.x0, p2.fy(0.0), p2.x1, p2.fy(0.0), SLATE, 1.1)

    p2.curve(skew_db(z_planar, 30.0), TEAL, 2.6)
    p2.curve(skew_db(z_dyn300, 30.0), INDIGO, 2.4, "6 3")
    p2.curve(skew_db(z_ba_iem, 30.0), ORANGE, 3.0)

    _halo_text(f, p2.fx(3.65), p2.fy(5.2), "16 Ω Multi-BA IEM (+5 dB!)", ORANGE, 8.3, "middle", True)
    _halo_text(f, p2.fx(2.05), p2.fy(1.6), "300 Ω Dyn (+0.4 dB)", INDIGO, 8.1, "start", True)
    _halo_text(f, p2.fx(3.1), p2.fy(-1.3), "32 Ω Planar (0.00 dB flat!)", TEAL, 8.3, "middle", True)

    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "Headphone Sensitivity Conversion Formula:", TEAL, 9.3, "middle", bold=True)
    f.text(613, 350, "dB/Vrms = dB/mW + 10·log10(1000 / Z_hp)  (32 Ω: +15 dB · 300 Ω: +5.2 dB)", INK, 8.4, "middle", bold=True)

    f.save("headphone-target-and-zout", "")


def _draw_room_spinorama_csd_plot():
    f = Figure(
        "Speaker Room Modes, Off-Axis Directivity & Cone Ringing (Step Response)",
        "Anechoic on-axis, 60-degree off-axis, and real living-room response with low-frequency standing-wave room modes on the left, and damped versus ringing cone step response on the right.",
        392,
    )
    f.text(
        26, 56,
        "A perfect anechoic speaker still suffers ±10 dB bass room modes below 250 Hz — and time-domain step plots expose hidden ringing!",
        MUTED, 12.0, "start",
    )

    lfs = [1.3 + 3.0 * i / 160.0 for i in range(161)]

    # Left panel: Anechoic On-Axis vs 60-deg Off-Axis vs Real Room Modes (< 250 Hz!)
    def on_axis(freq):
        hp = 20.0 * math.log10((freq / 48.0) ** 2 / math.hypot(1.0 - (freq / 48.0) ** 2, (freq / 48.0) / 0.707))
        return max(-18.0, hp)

    def off_axis60(freq):
        # Smooth beaming roll-off above ~1.5 kHz (-0.8 to -8 dB at 20 kHz)
        return max(-18.0, on_axis(freq) - 7.5 / (1.0 + (4500.0 / freq) ** 1.4))

    def in_room(freq):
        # Real living room: gentle downward tilt (-0.7 dB/oct) + standing-wave modes at 45, 78, 115, 165 Hz!
        tilt = -0.65 * (math.log2(freq / 1000.0))
        m1 = 8.5 * math.exp(-((freq - 46.0) / 5.5) ** 2)
        m2 = -9.5 * math.exp(-((freq - 76.0) / 7.0) ** 2)
        m3 = 6.2 * math.exp(-((freq - 118.0) / 10.0) ** 2)
        m4 = -5.0 * math.exp(-((freq - 168.0) / 14.0) ** 2)
        return max(-18.0, min(14.0, on_axis(freq) + tilt + m1 + m2 + m3 + m4))

    p1 = _Panel(
        f, (58, 108, 392, 316), (1.3, 4.3), (-16.0, 14.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-15, -10, -5, 0, 5, 10],
        "1. Anechoic vs. Off-Axis vs. Real Living Room",
        "Standing-wave room modes dominate below ~250 Hz (Schroeder f)",
        "log10(Frequency in Hz)  ·  SPL Level (dB)",
    )
    p1.shade_x(1.3, 2.40, TINT_WARN, "Room Modes!", 0.91, ORANGE, 8.5)
    p1.draw_grid()

    p1.curve([(lf, off_axis60(10 ** lf)) for lf in lfs], INDIGO, 2.3, "6 3")
    p1.curve([(lf, on_axis(10 ** lf)) for lf in lfs], TEAL, 2.7)
    p1.curve([(lf, in_room(10 ** lf)) for lf in lfs], ORANGE, 2.3)

    _halo_text(f, p1.fx(1.66), p1.fy(10.8), "+8.5 dB peak!", ORANGE, 8.1, "start", True)
    _halo_text(f, p1.fx(1.88), p1.fy(-11.8), "−9.5 dB null!", ORANGE, 8.1, "start", True)
    _halo_text(f, p1.fx(4.24), p1.fy(2.0), "0° On-Axis", TEAL, 8.2, "end", True)
    _halo_text(f, p1.fx(4.24), p1.fy(-10.2), "60° Off-Axis", INDIGO, 8.2, "end", True)

    # Right panel: Time-Domain Step Response (Well-Damped Q=0.7 vs Ringing 4 kHz Cone Breakup Q=6!)
    p2 = _Panel(
        f, (452, 108, 774, 266), (0.0, 2.0), (0.0, 1.85),
        [0, 0.5, 1.0, 1.5, 2.0], [0, 0.5, 1.0, 1.5],
        "2. Step Response: Damped vs. Cone Breakup Ringing",
        "4 kHz breakup resonance (Q=6) rings long after impulse ends!",
        "Time (ms)  ·  Normalized Step Amplitude",
    )
    p2.draw_grid()
    f.line(p2.x0, p2.fy(1.0), p2.x1, p2.fy(1.0), SLATE, 1.1, True)

    def step_rlc(t_ms, f0_hz=4000.0, q=0.707):
        t = t_ms * 1e-3
        w0 = 2.0 * math.pi * f0_hz
        zeta = 1.0 / (2.0 * q)
        wd = w0 * math.sqrt(max(1e-6, 1.0 - zeta * zeta))
        phi = math.acos(min(0.999, zeta))
        return 1.0 - (math.exp(-zeta * w0 * t) / math.sqrt(max(1e-6, 1.0 - zeta * zeta))) * math.sin(wd * t + phi)

    ts = [2.0 * i / 180.0 for i in range(181)]
    p2.curve([(t, step_rlc(t, 4000.0, 6.0)) for t in ts], ORANGE, 2.4)
    p2.curve([(t, step_rlc(t, 4000.0, 0.707)) for t in ts], TEAL, 2.9)

    _halo_text(f, p2.fx(0.18), p2.fy(1.74), "Q=6 Ringing (+77% overshoot!)", ORANGE, 8.3, "start", True)
    _halo_text(f, p2.fx(0.85), p2.fy(0.60), "Well-Damped Q=0.7 (clean!)", TEAL, 8.4, "start", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "EQ Golden Rule for Rooms & Speakers:", ORANGE, 9.4, "middle", bold=True)
    f.text(613, 350, "Cut room bass PEAKS with PEQ; NEVER boost deep nulls (wastes 10× watts!)", INK, 8.4, "middle", bold=True)

    f.save("speaker-room-spinorama-csd", "")


def draw():
    _draw_ear_target_diagram()
    _draw_headphone_target_and_zout_plot()
    _draw_room_spinorama_csd_plot()


if __name__ == "__main__":
    draw()
