"""Companion SVG plots for all eleven junior tube circuit labs."""
import math

from koren_guide import (_Panel, _halo_text, _pentode_ma, _softplus, _triode_ip_ma,
                         SLATE, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"


def _draw_self_bias_plot():
    # Solve ECC83 self-bias DC point: B+=250V, RP=100k, RK=1.5k
    rp, rk = 100e3, 1.5e3
    lo, hi = 0.0, 250.0 / (rp + rk)
    for _ in range(50):
        mid = 0.5 * (lo + hi)
        vp = 250.0 - mid * rp
        vk = mid * rk
        if _triode_ip_ma(vp - vk, -vk) * 1e-3 > mid:
            lo = mid
        else:
            hi = mid
    iq = 0.5 * (lo + hi)
    vp, vk = 250.0 - iq * rp, iq * rk
    vpk, vgk = vp - vk, -vk
    gm = (_triode_ip_ma(vpk, vgk + 1e-4) - _triode_ip_ma(vpk, vgk - 1e-4)) / 2e-4 * 1e-3
    gp = (_triode_ip_ma(vpk + 1e-2, vgk) - _triode_ip_ma(vpk - 1e-2, vgk)) / 2e-2 * 1e-3
    rp_tube = 1.0 / gp
    mu = gm * rp_tube

    def gain_db(freq, ck_uf):
        w = 2.0 * math.pi * freq
        if ck_uf is None:
            zr, zi = rk, 0.0
        else:
            ck = ck_uf * 1e-6
            d = 1.0 + (w * rk * ck) ** 2
            zr, zi = rk / d, -(w * rk * rk * ck) / d
        av = (mu * rp) / math.hypot(rp_tube + rp + (mu + 1.0) * zr, (mu + 1.0) * zi)
        return 20.0 * math.log10(av)

    f = Figure(
        "Lab 1: Self-bias cathode bypass cap (RK = 1.5 kΩ, ECC83)",
        "Frequency response comparing unbypassed RK, small 1 uF CK bass shelf, and full 22 uF bypass, alongside the gain versus H2 distortion tradeoff.",
        384,
    )
    f.text(26, 56, f"Grid sits at 0 V DC — RK lifts Cathode K to +{vk:.2f} V automatically, creating Vgk = −{vk:.2f} V with no battery!",
           MUTED, 12.6, "start")

    p1 = _Panel(
        f, (58, 108, 392, 316), (1.0, 4.3), (26.0, 38.0),
        [1, 2, 3, 4], [26, 30, 34, 38],
        "1. How CK shapes gain & bass response",
        "Log frequency: 1 = 10 Hz, 2 = 100 Hz, 3 = 1 kHz, 4 = 10 kHz",
        "log10(Frequency in Hz)  ·  Vertical: Gain (dB)",
    )
    p1.shade_x(1.0, 2.0, TINT_WARN, "Bass", 0.90, ORANGE, 9.8)
    p1.draw_grid()

    lfreqs = [1.0 + 3.3 * i / 140 for i in range(141)]
    p1.curve([(lf, gain_db(10 ** lf, None)) for lf in lfreqs], ORANGE, 2.4, "7 4")
    p1.curve([(lf, gain_db(10 ** lf, 1.0)) for lf in lfreqs], INDIGO, 2.4)
    p1.curve([(lf, gain_db(10 ** lf, 22.0)) for lf in lfreqs], TEAL, 3.0)

    _halo_text(f, p1.fx(2.45), p1.fy(36.4), "CK = 22 µF (full)", TEAL, 9.6, "start", True)
    _halo_text(f, p1.fx(2.15), p1.fy(32.3), "CK = 1 µF (bass shelf!)", INDIGO, 9.5, "start", True)
    _halo_text(f, p1.fx(4.22), p1.fy(28.3), "No CK (unbypassed)", ORANGE, 9.6, "end", True)

    # Right panel: Side-by-side Gain & H2 tradeoff bars
    f.text(444, 84, "2. The local feedback trade-off (1 kHz)", INK, 13.5, "start", bold=True)
    f.text(444, 99, "Removing CK halves gain — AND cuts distortion in half!", MUTED, 11, "start")

    g_byp = 10 ** (gain_db(1000.0, 22.0) / 20.0)
    g_unb = 10 ** (gain_db(1000.0, None) / 20.0)

    # Compute exact H2 at 0.4 Vpk input
    def inst_vp(vin, byp):
        lo2, hi2 = 0.0, 250.0 / rp
        for _ in range(36):
            mid = 0.5 * (lo2 + hi2)
            v_p = 250.0 - mid * rp
            v_k = vk if byp else mid * rk
            if _triode_ip_ma(v_p - v_k, vin - v_k) * 1e-3 > mid:
                lo2 = mid
            else:
                hi2 = mid
        return 250.0 - 0.5 * (lo2 + hi2) * rp

    def h2_pct(byp):
        n = 64
        s = [inst_vp(0.4 * math.sin(2 * math.pi * k / n), byp) for k in range(n)]
        r1 = sum(s[k] * math.cos(2 * math.pi * k / n) for k in range(n))
        i1 = -sum(s[k] * math.sin(2 * math.pi * k / n) for k in range(n))
        r2 = sum(s[k] * math.cos(4 * math.pi * k / n) for k in range(n))
        i2 = -sum(s[k] * math.sin(4 * math.pi * k / n) for k in range(n))
        return math.hypot(r2, i2) / math.hypot(r1, i1) * 100.0

    h2_byp, h2_unb = h2_pct(True), h2_pct(False)

    # Metric 1: Voltage Gain bars
    f.text(444, 134, "Voltage Gain (×)", INK, 11.5, "start", bold=True)
    bw_max = 210.0
    f.rect(520, 144, f"{bw_max:.1f}", "22", TEAL, radius=4)
    f.text(512, 159, "CK ON", TEAL, 10.5, "end", bold=True)
    _halo_text(f, 520 + bw_max + 8, 159, f"{g_byp:.1f}×", TEAL, 10.5, "start", True)

    w_unb = bw_max * (g_unb / g_byp)
    f.rect(520, 174, f"{w_unb:.1f}", "22", ORANGE, radius=4)
    f.text(512, 189, "CK OFF", ORANGE, 10.5, "end", bold=True)
    _halo_text(f, 520 + w_unb + 8, 189, f"{g_unb:.1f}× (−50%)", ORANGE, 10.5, "start", True)

    # Metric 2: Warm H2 bars
    f.text(444, 228, "2nd-Harmonic Distortion H2 (at ±0.4 V in)", INK, 11.5, "start", bold=True)
    f.rect(520, 238, f"{bw_max:.1f}", "22", TEAL, radius=4)
    f.text(512, 253, "CK ON", TEAL, 10.5, "end", bold=True)
    _halo_text(f, 520 + bw_max + 8, 253, f"{h2_byp:.2f}%", TEAL, 10.5, "start", True)

    w_h2 = bw_max * (h2_unb / h2_byp)
    h2_drop = (1.0 - h2_unb / h2_byp) * 100.0
    f.rect(520, 268, f"{w_h2:.1f}", "22", ORANGE, radius=4)
    f.text(512, 283, "CK OFF", ORANGE, 10.5, "end", bold=True)
    _halo_text(f, 520 + w_h2 + 8, 283, f"{h2_unb:.2f}% (−{h2_drop:.0f}%!)", ORANGE, 10.5, "start", True)

    f.rect(444, 308, 330, 50, TINT_SLATE, GRID, 7)
    f.text(609, 326, "Why does removing CK lower distortion?", INK, 10.5, "middle", bold=True)
    f.text(609, 342, "Cathode K wiggles in phase with Grid G, shrinking", MUTED, 9.7, "middle")
    f.text(609, 354, "the net Vgk swing (automatic local negative feedback!).", MUTED, 9.7, "middle")

    f.save("tube-lab-self-bias", "")


def _draw_push_pull_plot():
    def solve_pp(bias, drive, v_in, mis=1.0):
        rl_half = 1000.0  # Raa = 4k -> Raa/4 = 1k
        vl = 0.0
        for _ in range(18):
            ia = _pentode_ma(max(5.0, 360.0 - vl), 260.0, bias + v_in)[0] * 1e-3
            ib = _pentode_ma(max(5.0, 360.0 + vl), 260.0, bias - v_in, kg1=650.0 * mis)[0] * 1e-3
            vl = 0.45 * vl + 0.55 * (ia - ib) * rl_half
        ia = _pentode_ma(max(5.0, 360.0 - vl), 260.0, bias + v_in)[0]
        ib = _pentode_ma(max(5.0, 360.0 + vl), 260.0, bias - v_in, kg1=650.0 * mis)[0]
        return ia, ib, ia - ib

    f = Figure(
        "Lab 2: Push-Pull Class AB1 vs. Class B crossover notch (Twin EL34)",
        "Combined push-pull speaker waveforms showing smooth Class AB1 versus Class B crossover notch, plus single-tube versus push-pull H2 cancellation.",
        384,
    )
    f.text(26, 56, "Two matched EL34 tubes push opposite halves of the wave — canceling even H2 distortion straight to 0%!",
           MUTED, 12.6, "start")

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 1.0), (-235.0, 255.0),
        [0, 0.25, 0.5, 0.75, 1.0], [-200, -100, 0, 100, 200],
        "1. Combined Speaker Wave (IA − IB)",
        "Teal = smooth Class AB1 (−22 V) · Orange = cold Class B (−38 V)",
        "One cycle (milliseconds at 1 kHz)  ·  Vertical: IA − IB (mA)",
    )
    p1.draw_grid()

    ts = [i / 120.0 for i in range(121)]
    ab_pts = [(t, solve_pp(-22.0, 18.0, 18.0 * math.sin(2 * math.pi * t))[2]) for t in ts]
    cb_pts = [(t, solve_pp(-38.0, 26.0, 26.0 * math.sin(2 * math.pi * t))[2]) for t in ts]
    p1.curve(cb_pts, ORANGE, 2.5, "6 4")
    p1.curve(ab_pts, TEAL, 3.0)

    _halo_text(f, p1.fx(0.25), p1.fy(228), "Class AB1 (smooth!)", TEAL, 9.8, "middle", True)
    _halo_text(f, p1.fx(0.70), p1.fy(64), "Class B Crossover Notch!", ORANGE, 9.8, "middle", True)
    f.arrow(p1.fx(0.62), p1.fy(52), p1.fx(0.51), p1.fy(8), ORANGE, 1.7)

    # Right panel: DFT H2..H5 single tube vs matched push-pull (Class AB1)
    n = 64
    s_ab = [solve_pp(-22.0, 18.0, 18.0 * math.sin(2 * math.pi * k / n)) for k in range(n)]

    def dft5(vals):
        mags = []
        for h in range(1, 6):
            re = sum(vals[k] * math.cos(2 * math.pi * h * k / n) for k in range(n))
            im = -sum(vals[k] * math.sin(2 * math.pi * h * k / n) for k in range(n))
            mags.append(math.hypot(re, im))
        return [m / mags[0] * 100.0 for m in mags]

    h_one = dft5([x[0] for x in s_ab])
    h_pp = dft5([x[2] for x in s_ab])

    f.text(444, 84, "2. Push-Pull Even-Harmonic Cancellation", INK, 13.5, "start", bold=True)
    f.text(444, 99, "Single EL34 (orange) vs. Matched Push-Pull output (teal)", MUTED, 11, "start")

    base_y = 290.0
    max_bar_h = 148.0
    max_pct = max(h_one[1], 18.0) * 1.15
    f.line(444, base_y, 772, base_y, MUTED, 1.2)
    labels = ["H2 (even)", "H3 (odd)", "H4 (even)", "H5 (odd)"]
    for k in range(4):
        gx = 462 + k * 78
        v1, v2 = h_one[k + 1], h_pp[k + 1]
        b1 = max(2.0, max_bar_h * (v1 / max_pct))
        b2 = max(2.0, max_bar_h * (v2 / max_pct))
        f.rect(gx, f"{base_y - b1:.1f}", "26", f"{b1:.1f}", ORANGE, radius=3)
        f.rect(gx + 30, f"{base_y - b2:.1f}", "26", f"{b2:.1f}", TEAL, radius=3)
        _halo_text(f, gx + 13, base_y - b1 - 5, f"{v1:.1f}%", ORANGE, 9.3, "middle", True)
        _halo_text(f, gx + 43, base_y - b2 - 5, f"{v2:.2f}%" if v2 < 0.1 else f"{v2:.1f}%", TEAL, 9.3, "middle", True)
        f.text(gx + 28, base_y + 16, labels[k], MUTED, 9.6, "middle", bold=True)

    f.rect(444, 318, 330, 42, TINT_TEAL, "#b9dce0", 7)
    f.text(609, 335, "Subtracting (IA − IB) erases H2 & H4 to 0.00%!", TEAL, 10.6, "middle", bold=True)
    f.text(609, 350, "Only odd harmonics (H3) remain — unless the two tubes mismatch.", INK, 9.6, "middle")

    f.save("tube-lab-push-pull", "")


def _draw_transformer_plot():
    # Left: EL84 plate curves with 3 load lines (8 Ohm, 2k, 5.2k)
    def el84_ip(vp, vg1):
        return _pentode_ma(vp, 250.0, vg1, mu=19.1, ex=1.328, kg1=567.0, kg2=1795.0,
                           kp=238.0, kvb=49.0, vct=-0.17)[0]

    def el34_metrics(zp_ohms):
        iq = _pentode_ma(250.0, 250.0, -13.5)[0] * 1e-3
        n = 48
        vps = []
        for k in range(n):
            vg = -13.5 + 8.0 * math.sin(2 * math.pi * k / n)
            lo, hi = 1.0, 550.0
            for _ in range(34):
                mid = 0.5 * (lo + hi)
                ip = _pentode_ma(mid, 250.0, vg)[0] * 1e-3
                if ip > iq - (mid - 250.0) / zp_ohms:
                    hi = mid
                else:
                    lo = mid
            vps.append(0.5 * (lo + hi))
        r1 = sum(vps[k] * math.cos(2 * math.pi * k / n) for k in range(n)) * 2 / n
        i1 = -sum(vps[k] * math.sin(2 * math.pi * k / n) for k in range(n)) * 2 / n
        r2 = sum(vps[k] * math.cos(4 * math.pi * k / n) for k in range(n)) * 2 / n
        i2 = -sum(vps[k] * math.sin(4 * math.pi * k / n) for k in range(n)) * 2 / n
        vpk1 = math.hypot(r1, i1)
        watts = (vpk1 * vpk1) / (2.0 * zp_ohms)
        h2 = math.hypot(r2, i2) / max(vpk1, 1e-6) * 100.0
        return watts, h2

    f = Figure(
        "Lab 3: Output transformer matching (Z = N² × 8 Ω) & EL34 H2 null",
        "EL84 plate curves with 8 ohm, 2 kOhm, and 5.2 kOhm load lines on the left, and EL34 output power and H2 distortion versus load impedance on the right.",
        384,
    )
    f.text(26, 56, "A direct 8 Ω speaker makes a vertical load line (0.01 W!); an N = 25.5 transformer reflects 5.2 kΩ for ~4–5 W!",
           MUTED, 12.6, "start")

    p1 = _Panel(
        f, (58, 108, 384, 316), (0.0, 460.0), (0.0, 120.0),
        [0, 100, 200, 300, 400], [0, 30, 60, 90, 120],
        "1. Turns ratio N tilts the EL84 load line",
        "Q = (250 V, 48.2 mA) · Vertical 8 Ω line gives almost 0 V swing!",
        "Plate voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p1.draw_grid()

    vps = [460.0 * i / 120 for i in range(121)]
    for vg1 in (0.0, -3.0, -7.3, -11.0):
        p1.curve([(v, el84_ip(v, vg1)) for v in vps], "#96b3c2", 1.5)

    iq = el84_ip(250.0, -7.3)
    # 3 load lines through (250, iq)
    p1.curve([(249.4, 120.0), (250.4, 0.0)], ORANGE, 2.2, "4 3")  # Direct 8 Ohm!
    p1.curve([(106.0, 120.0), (346.4, 0.0)], INDIGO, 2.2, "6 4")  # 2 kOhm
    p1.curve([(0.0, iq + 250.0 / 5.2), (460.0, iq - 210.0 / 5.2)], TEAL, 3.0)  # 5.2 kOhm!
    p1.dot(250.0, iq, ORANGE, 5.2)

    _halo_text(f, p1.fx(256), p1.fy(106), "Direct 8 Ω (N=1: fail!)", ORANGE, 9.3, "start", True)
    _halo_text(f, p1.fx(100), p1.fy(105), "2 kΩ", INDIGO, 9.3, "end", True)
    _halo_text(f, p1.fx(448), p1.fy(20), "5.2 kΩ (N=25.5)", TEAL, 9.6, "end", True)

    # Right panel: EL34 Output Power & H2% vs Zp (0.4 .. 5.2 kOhm)
    p2 = _Panel(
        f, (456, 108, 772, 316), (0.4, 5.2), (0.0, 18.0),
        [1, 2, 3, 4, 5], [0, 4, 8, 12, 16],
        "2. EL34 Power (W) & H2 (%) vs. Load Zp",
        "Power climbs toward ~4 kΩ; H2 hits a sharp null right at 1.45 kΩ!",
        "Reflected Primary Load Zp (kΩ)  ·  Vertical: Watts / H2 %",
    )
    p2.draw_grid()

    zks = [0.4 + 4.8 * i / 70 for i in range(71)]
    met = [el34_metrics(z * 1000.0) for z in zks]
    p2.curve([(z, m[0]) for z, m in zip(zks, met)], TEAL, 3.0)
    p2.curve([(z, m[1]) for z, m in zip(zks, met)], ORANGE, 2.5, "6 4")

    # Mark EL34 H2 null near 1.45 kOhm
    null_w, null_h2 = el34_metrics(1450.0)
    p2.dot(1.45, null_h2, ORANGE, 5.0)
    _halo_text(f, p2.fx(1.55), p2.fy(null_h2 + 2.4), "H2 Null @ 1.45 kΩ!", ORANGE, 9.6, "start", True)
    _halo_text(f, p2.fx(4.95), p2.fy(15.2), "H2 % (orange)", ORANGE, 9.6, "end", True)
    _halo_text(f, p2.fx(4.95), p2.fy(7.6), "Power in Watts (teal)", TEAL, 9.6, "end", True)

    f.save("tube-lab-transformer", "")


def _draw_overdrive_tone_plot():
    # Helper for 2-stage ECC83 overdrive waveform + FMV passive tone stack curves
    def solve_grid(vsrc, rgrid):
        if vsrc <= 0:
            return vsrc
        lo, hi = 0.0, vsrc
        for _ in range(28):
            m = 0.5 * (lo + hi)
            if m + 500e-6 * (m ** 1.5) * rgrid > vsrc:
                hi = m
            else:
                lo = m
        return 0.5 * (lo + hi)

    def stage_vp(vsrc, rgrid):
        vg = solve_grid(vsrc, rgrid)
        lo, hi = 0.0, 250.0
        for _ in range(34):
            m = 0.5 * (lo + hi)
            if m + _triode_ip_ma(m, vg) * 100.0 > 250.0:
                hi = m
            else:
                lo = m
        return 0.5 * (lo + hi)

    q_vp = stage_vp(-1.5, 0.0)

    def wave_norm(in_amp, rgrid):
        pts = [stage_vp(-1.5 + in_amp * math.sin(2 * math.pi * i / 120), rgrid) - q_vp for i in range(121)]
        mx = max(abs(v) for v in pts)
        return [(i / 120.0, -v / mx) for i, v in enumerate(pts)]

    def tone_db(freq, bass, mid, treb):
        # Exact 6-node complex MNA solve of classic Marshall/Fender FMV tone stack
        s = 1j * 2.0 * math.pi * freq
        Rsrc, R1, R2, R3, R4, RL = 38e3, 33e3, 250e3, 250e3, 25e3, 1e6
        C1, C2, C3 = 470e-12, 22e-9, 22e-9
        t = max(0.01, min(0.99, treb / 10.0))
        b = max(0.01, (bass / 10.0) ** 1.6)
        m = max(0.01, mid / 10.0)
        Y = [[0j] * 6 for _ in range(6)]
        I = [0j] * 6

        def add_y(a, b_, y):
            if a >= 0:
                Y[a][a] += y
            if b_ >= 0:
                Y[b_][b_] += y
            if a >= 0 and b_ >= 0:
                Y[a][b_] -= y
                Y[b_][a] -= y

        Y[0][0] += 1.0 / Rsrc
        I[0] += 1.0 / Rsrc
        add_y(0, 2, s * C1)
        add_y(0, 1, 1.0 / R1)
        add_y(1, 4, s * C2)
        add_y(1, 5, s * C3)
        add_y(2, 3, 1.0 / ((1.0 - t) * R2))
        add_y(3, 4, 1.0 / (t * R2))
        add_y(4, 5, 1.0 / (b * R3))
        add_y(5, -1, 1.0 / (m * R4))
        add_y(3, -1, 1.0 / RL)
        A = [row[:] + [I[idx]] for idx, row in enumerate(Y)]
        for col in range(6):
            piv = max(range(col, 6), key=lambda r: abs(A[r][col]))
            A[col], A[piv] = A[piv], A[col]
            for r in range(col + 1, 6):
                fac = A[r][col] / A[col][col]
                for c in range(col, 7):
                    A[r][c] -= fac * A[col][c]
        x = [0j] * 6
        for r in range(5, -1, -1):
            x[r] = (A[r][6] - sum(A[r][c] * x[c] for c in range(r + 1, 6))) / A[r][r]
        return 20.0 * math.log10(max(abs(x[3]), 1e-6))

    f = Figure(
        "Lab 4: ECC83 guitar overdrive & classic passive FMV tone stack",
        "Normalized ECC83 waveforms progressing from clean to warm crunch to grid-diode lead clipping, alongside exact Marshall/Fender passive tone-stack curves.",
        384,
    )
    f.text(26, 56, "Cranking drive moves from smooth cutoff rounding (H2) into positive-grid diode clipping (H3) — shaped by passive RC tone knobs!",
           MUTED, 12.4, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (0.0, 1.0), (-1.25, 1.25),
        [0, 0.25, 0.5, 0.75, 1.0], [-1.0, -0.5, 0, 0.5, 1.0],
        "1. ECC83 Waveforms: Clean → Crunch → Lead",
        "Top clips via grid-diode (IG1) · Bottom rounds smoothly into cutoff",
        "One cycle (1 kHz)  ·  Normalized output amplitude",
    )
    p1.draw_grid()
    p1.curve(wave_norm(0.3, 100e3), "#9bb5c4", 1.8, "5 4")
    p1.curve(wave_norm(1.4, 100e3), TEAL, 2.5)
    p1.curve(wave_norm(4.5, 220e3), ORANGE, 2.9)

    _halo_text(f, p1.fx(0.25), p1.fy(1.08), "Lead: flat diode clip (H3!)", ORANGE, 9.4, "middle", True)
    _halo_text(f, p1.fx(0.75), p1.fy(-1.14), "Soft cutoff rounding (H2)", TEAL, 9.4, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (1.3, 4.3), (-22.0, -2.0),
        [2, 3, 4], [-20, -15, -10, -5],
        "2. Classic Passive Tone Stack (FMV)",
        "2 = 100 Hz · 3 = 1 kHz · 4 = 10 kHz · Real 500 Hz mid-scoop!",
        "log10(Frequency in Hz)  ·  Vertical: Loss (dB)",
    )
    p2.shade_x(2.45, 2.95, TINT_WARN, "500 Hz Scoop", 0.91, ORANGE, 9.4)
    p2.draw_grid()

    lfs = [1.3 + 3.0 * i / 120 for i in range(121)]
    p2.curve([(lf, tone_db(10 ** lf, 8, 1, 8)) for lf in lfs], ORANGE, 2.8)
    p2.curve([(lf, tone_db(10 ** lf, 5, 5, 5)) for lf in lfs], TEAL, 2.6)
    p2.curve([(lf, tone_db(10 ** lf, 3, 10, 4)) for lf in lfs], INDIGO, 2.4, "6 4")

    _halo_text(f, p2.fx(2.70), p2.fy(-20.4), "Scoop (8/1/8)", ORANGE, 9.4, "middle", True)
    _halo_text(f, p2.fx(3.85), p2.fy(-12.6), "All 5 (5/5/5)", TEAL, 9.4, "middle", True)
    _halo_text(f, p2.fx(2.70), p2.fy(-7.6), "Mid boost (3/10/4)", INDIGO, 9.4, "middle", True)

    f.save("tube-lab-overdrive-tone", "")


def _draw_coupling_bandwidth_plot():
    rout1 = 38e3

    def resp_db(freq, cc_nf, rg_k, rstop_k, cin_pf):
        fl = 1.0 / (2.0 * math.pi * (rout1 + rg_k * 1e3) * cc_nf * 1e-9)
        r_hi = (rout1 * rg_k * 1e3) / (rout1 + rg_k * 1e3) + rstop_k * 1e3
        fh = 1.0 / (2.0 * math.pi * r_hi * cin_pf * 1e-12)
        m = ((freq / fl) / math.hypot(1.0, freq / fl)) * (1.0 / math.hypot(1.0, freq / fh))
        return 20.0 * math.log10(max(m, 1e-4))

    f = Figure(
        "Lab 5: Coupling capacitor Cc & the 20 Hz – 20 kHz audio window",
        "Voltage waveform before and after a DC-blocking coupling capacitor on the left, and full interstage frequency response comparing bass and Miller treble limits on the right.",
        384,
    )
    f.text(26, 56, "Cc strips off +172 V DC so Stage 2's grid sees pure centered AC — while Cc/Rg sets bass and Miller Cin sets treble!",
           MUTED, 12.5, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (0.0, 2.0), (-40.0, 220.0),
        [0, 0.5, 1.0, 1.5, 2.0], [0, 50, 100, 150, 200],
        "1. What Cc does to the voltage",
        "Orange = Stage 1 plate (+172 V DC!) · Teal = Stage 2 grid (0 V DC!)",
        "Time (milliseconds)  ·  Vertical: Node Voltage (V)",
    )
    p1.draw_grid()

    ts = [2.0 * i / 140 for i in range(141)]
    p1.curve([(t, 172.0 + 25.0 * math.sin(2 * math.pi * t)) for t in ts], ORANGE, 2.7)
    p1.curve([(t, 25.0 * math.sin(2 * math.pi * t)) for t in ts], TEAL, 2.9)

    _halo_text(f, p1.fx(1.0), p1.fy(206), "Before Cc: +172 V DC + AC", ORANGE, 9.6, "middle", True)
    _halo_text(f, p1.fx(1.0), p1.fy(36), "After Cc: 0 V DC + pure AC!", TEAL, 9.6, "middle", True)
    f.arrow(p1.fx(0.45), p1.fy(148), p1.fx(0.45), p1.fy(34), INK, 1.8)
    _halo_text(f, p1.fx(0.52), p1.fy(94), "Cc strips −172 V DC!", INK, 9.5, "start", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (0.5, 5.3), (-20.0, 4.2),
        [1, 2, 3, 4, 5], [-18, -12, -6, 0],
        "2. Audio Bandwidth: Bass (Cc) & Treble (Miller)",
        "1=10 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 5=100 kHz",
        "log10(Frequency in Hz)  ·  Vertical: Response (dB)",
    )
    p2.shade_x(math.log10(20.0), math.log10(20000.0), TINT_TEAL, "20 Hz – 20 kHz", 0.92, TEAL, 9.6)
    p2.draw_grid()
    p2.hline(-3.0, ORANGE, 1.2, "4 4")

    lfs = [0.5 + 4.8 * i / 160 for i in range(161)]
    p2.curve([(lf, resp_db(10 ** lf, 47, 470, 10, 3.1)) for lf in lfs], TEAL, 3.0)
    p2.curve([(lf, resp_db(10 ** lf, 2.0, 220, 10, 3.1)) for lf in lfs], ORANGE, 2.5, "6 4")
    p2.curve([(lf, resp_db(10 ** lf, 47, 470, 120, 99.6)) for lf in lfs], INDIGO, 2.5, "4 3")

    _halo_text(f, p2.fx(3.0), p2.fy(-2.2), "HiFi (47nF + Follower)", TEAL, 9.3, "middle", True)
    _halo_text(f, p2.fx(1.30), p2.fy(-11.5), "Tiny 2 nF", ORANGE, 9.4, "start", True)
    _halo_text(f, p2.fx(1.30), p2.fy(-13.8), "(bass gone!)", ORANGE, 8.9, "start", False)
    _halo_text(f, p2.fx(5.22), p2.fy(-14.5), "ECC83 Miller", INDIGO, 9.4, "end", True)
    _halo_text(f, p2.fx(5.22), p2.fy(-16.8), "(treble rolls off)", INDIGO, 8.9, "end", False)

    f.save("tube-lab-coupling-bandwidth", "")


def _draw_nfb_damping_plot():
    aol, rk_tail = 100.0, 330.0

    def cl_db(freq, rnfb_k, pres_nf):
        a = aol * (1j * freq / 22.0) / (1.0 + 1j * freq / 22.0)
        a /= (1.0 + 1j * freq / 32000.0) * (1.0 + 1j * freq / 95000.0)
        w = 2.0 * math.pi * freq
        z_tail = 1.0 / (1.0 / rk_tail + 1j * w * pres_nf * 1e-9)
        beta = z_tail / (rnfb_k * 1000.0 + z_tail)
        cl = a / (1.0 + a * beta)
        return 20.0 * math.log10(max(abs(cl), 1e-4))

    f = Figure(
        "Lab 6: Global negative feedback (NFB), Presence & speaker damping",
        "Closed-loop frequency response comparing open-loop, 12 dB HiFi NFB, and guitar Presence boost on the left, and bass speaker cone ringing on the right.",
        384,
    )
    f.text(26, 56, "Trading spare gain for 12 dB NFB flattens bandwidth, cuts THD 4×, and stops floppy speaker bass ringing!",
           MUTED, 12.6, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (1.0, 5.1), (18.0, 44.0),
        [1, 2, 3, 4, 5], [20, 26, 32, 38, 44],
        "1. Bandwidth & Guitar Presence Knob",
        "1=10 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 5=100 kHz",
        "log10(Frequency in Hz)  ·  Vertical: Gain (dB)",
    )
    p1.draw_grid()
    lfs = [1.0 + 4.1 * i / 140 for i in range(141)]
    p1.curve([(lf, cl_db(10 ** lf, 1e6, 0.0)) for lf in lfs], "#9bb5c4", 2.0, "5 4")
    p1.curve([(lf, cl_db(10 ** lf, 10.0, 0.0)) for lf in lfs], TEAL, 3.0)
    p1.curve([(lf, cl_db(10 ** lf, 10.0, 150.0)) for lf in lfs], ORANGE, 2.5)

    _halo_text(f, p1.fx(2.7), p1.fy(41.4), "Open-loop (0 dB NFB)", MUTED, 9.4, "middle", True)
    _halo_text(f, p1.fx(2.3), p1.fy(24.5), "12 dB HiFi NFB (flat!)", TEAL, 9.5, "middle", True)
    _halo_text(f, p1.fx(3.62), p1.fy(36.0), "Presence cap!", ORANGE, 9.5, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (0.0, 3.0), (-1.15, 1.25),
        [0, 1, 2, 3], [-1.0, -0.5, 0, 0.5, 1.0],
        "2. Speaker Bass Cone Ringing (Damping)",
        "Orange = 0 dB NFB (loose DF 0.8) · Teal = 12 dB NFB (tight DF 3.2!)",
        "Time after bass drum hit (arbitrary cycles)  ·  Cone motion",
    )
    p2.draw_grid()
    ts = [3.0 * i / 160 for i in range(161)]
    p2.curve([(t, math.exp(-0.18 * 5.0 * t) * math.cos(14.0 * t)) for t in ts], ORANGE, 2.2, "6 4")
    p2.curve([(t, math.exp(-0.56 * 5.0 * t) * math.cos(14.0 * t)) for t in ts], TEAL, 3.0)
    _halo_text(f, p2.fx(1.55), p2.fy(0.66), "0 dB NFB: rings & booms!", ORANGE, 9.5, "middle", True)
    _halo_text(f, p2.fx(1.55), p2.fy(-0.78), "12 dB NFB: stops dead!", TEAL, 9.5, "middle", True)

    f.save("tube-lab-nfb-damping", "")


def _draw_phase_splitter_plot():
    mu, rp_tube = 100.0, 62000.0

    def ltp_imb(rtail_k, rp2_k):
        rp1, rp2, rt = 100e3, rp2_k * 1e3, rtail_k * 1e3
        d1, d2 = rp_tube + rp1, rp_tube + rp2
        g1, g2 = (mu + 1.0) / d1, (mu + 1.0) / d2
        vk = (mu / d1) / (1.0 / rt + g1 + g2)
        i1 = (mu - (mu + 1.0) * vk) / d1
        i2 = -((mu + 1.0) * vk) / d2
        ga, gb = abs(-i2 * rp2), abs(-i1 * rp1)
        return abs(ga - gb) / max(ga, gb) * 100.0

    f = Figure(
        "Lab 7: Phase splitters — Cathodyne vs. Long-Tailed Pair (ECC83)",
        "Mirror-image opposite phase outputs on the left, and Long-Tailed Pair balance error versus tail resistance for equal and trimmed plates on the right.",
        384,
    )
    f.text(26, 56, "How push-pull amps split 1 signal into 2 mirror-image waves: Cathodyne is auto-balanced (1×); LTP gives huge ~28× gain!",
           MUTED, 12.4, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (0.0, 1.0), (-36.0, 36.0),
        [0, 0.25, 0.5, 0.75, 1.0], [-30, -15, 0, 15, 30],
        "1. Balanced LTP Outputs (Out A + & Out B −)",
        "1 Vpk in → ±29 V mirror outputs · Gray sum stays flat at 0 V!",
        "One cycle (1 kHz)  ·  Vertical: AC Output Voltage (V)",
    )
    p1.draw_grid()
    ts = [i / 120.0 for i in range(121)]
    p1.curve([(t, 29.0 * math.sin(2 * math.pi * t)) for t in ts], TEAL, 2.9)
    p1.curve([(t, -29.0 * math.sin(2 * math.pi * t)) for t in ts], ORANGE, 2.9)
    p1.curve([(0.0, 0.0), (1.0, 0.0)], SLATE, 1.8, "4 4")

    _halo_text(f, p1.fx(0.25), p1.fy(31.5), "Out A (+29 V)", TEAL, 9.6, "middle", True)
    _halo_text(f, p1.fx(0.25), p1.fy(-33.0), "Out B (−29 V)", ORANGE, 9.6, "middle", True)
    _halo_text(f, p1.fx(0.75), p1.fy(5.5), "Sum = 0 V!", SLATE, 9.4, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (5.0, 100.0), (0.0, 16.0),
        [10, 30, 50, 70, 90], [0, 4, 8, 12, 16],
        "2. LTP Balance Error vs. Tail Resistor R_tail",
        "Larger R_tail (or trimming Rp2 = 109 kΩ) wipes out imbalance!",
        "Shared Tail Resistor R_tail (kΩ)  ·  Vertical: Error (%)",
    )
    p2.draw_grid()
    rts = [5.0 + 95.0 * i / 100 for i in range(101)]
    p2.curve([(r, ltp_imb(r, 100.0)) for r in rts], ORANGE, 2.8)
    p2.curve([(r, ltp_imb(r, 109.0)) for r in rts], TEAL, 2.8)
    p2.curve([(5.0, 0.08), (100.0, 0.08)], INDIGO, 2.2, "6 4")
    p2.dot(19.0, ltp_imb(19.0, 109.0), TEAL, 4.8)

    _halo_text(f, p2.fx(34), p2.fy(10.8), "Equal plates (100k / 100k)", ORANGE, 9.5, "start", True)
    _halo_text(f, p2.fx(42), p2.fy(7.5), "Trimmed Rp2=109k (0% @ 19k!)", TEAL, 9.3, "start", True)
    _halo_text(f, p2.fx(96), p2.fy(1.0), "Cathodyne = 0%", INDIGO, 9.2, "end", True)

    f.save("tube-lab-phase-splitter", "")


def _draw_power_supply_plot():
    f = Figure(
        "Lab 8: Power supply ripple (120 Hz) & tube rectifier 'sag'",
        "120 Hz sawtooth ripple before and after a CRC preamp filter on the left, and B+ voltage sag during a loud chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.",
        384,
    )
    f.text(26, 56, "Filter caps scrub out 120 Hz power-line hum — while vintage tube rectifiers droop B+ on loud chords for chewy sag!",
           MUTED, 12.4, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (0.0, 33.3), (-4.0, 4.0),
        [0, 8.3, 16.7, 25, 33.3], [-4, -2, 0, 2, 4],
        "1. 120 Hz Hum: B+1 vs. Filtered Preamp B+2",
        "C1 = 47 µF (3.1 Vpp sawtooth) → 1 kΩ + 47 µF (0.08 Vpp quiet!)",
        "Time (milliseconds, 4 half-cycles)  ·  Ripple AC (V)",
    )
    p1.draw_grid()

    def saw(t_ms):
        u = (t_ms / 8.333) % 1.0
        return (-0.5 + u / 0.18) if u < 0.18 else (0.5 - (u - 0.18) / 0.82)

    ts = [33.3 * i / 180 for i in range(181)]
    p1.curve([(t, saw(t) * 3.1) for t in ts], ORANGE, 2.6)
    p1.curve([(t, 0.04 * math.sin(2 * math.pi * t / 8.333)) for t in ts], TEAL, 3.0)
    _halo_text(f, p1.fx(16.7), p1.fy(2.6), "B+1 Sawtooth (3.1 Vpp)", ORANGE, 9.6, "middle", True)
    _halo_text(f, p1.fx(16.7), p1.fy(-2.85), "B+2 Preamp (0.08 Vpp — silent!)", TEAL, 9.5, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (0.0, 1.0), (295.0, 400.0),
        [0, 0.25, 0.5, 0.75, 1.0], [300, 325, 350, 375, 400],
        "2. Rectifier 'Sag' on a Loud Guitar Chord",
        "Load jumps 100 → 260 mA at t = 0.2 s and decays smoothly",
        "Time (seconds)  ·  Vertical: Power Rail B+1 (V)",
    )
    p2.shade_x(0.2, 0.55, TINT_WARN, "Chord Hit!", 0.91, ORANGE, 9.6)
    p2.draw_grid()

    def sag_curve(v0, sag_v, t):
        if t < 0.2:
            return v0
        dt = t - 0.2
        env = (1.0 - math.exp(-dt / 0.035)) * math.exp(-dt / 0.28)
        return v0 - sag_v * env * 1.4

    ts2 = [i / 140.0 for i in range(141)]
    p2.curve([(t, sag_curve(390.0, 3.0, t)) for t in ts2], TEAL, 2.8)
    p2.curve([(t, sag_curve(375.0, 12.0, t)) for t in ts2], INDIGO, 2.5, "6 4")
    p2.curve([(t, sag_curve(350.0, 31.0, t)) for t in ts2], ORANGE, 3.0)

    _halo_text(f, p2.fx(0.95), p2.fy(394.0), "Silicon (stiff: −3 V)", TEAL, 9.4, "end", True)
    _halo_text(f, p2.fx(0.95), p2.fy(366.0), "5AR4 / GZ34 (−12 V)", INDIGO, 9.4, "end", True)
    _halo_text(f, p2.fx(0.45), p2.fy(305.0), "5U4GB Tube (−31 V sag!)", ORANGE, 9.5, "start", True)

    f.save("tube-lab-power-supply", "")


def _draw_volume_bright_plot():
    def pot_norm_db(freq, vol_pct, pot_k, cload_pf, cb_pf):
        def mag(f):
            a = vol_pct / 100.0
            rpot = pot_k * 1000.0
            rt, rb = max(10.0, (1.0 - a) * rpot), max(10.0, a * rpot)
            w = 2.0 * math.pi * f
            return math.hypot(1.0 / rt, w * cb_pf * 1e-12) / math.hypot(1.0 / rt + 1.0 / rb, w * (cb_pf + cload_pf) * 1e-12)
        return 20.0 * math.log10(mag(freq) / mag(100.0))

    f = Figure(
        "Lab 9: Why volume pots lose treble at 50% — and how Bright Caps fix it",
        "Thevenin source resistance of a 1 MOhm versus 100 kOhm pot across rotation on the left, and normalized treble response with and without bright caps on the right.",
        384,
    )
    f.text(26, 56, "At 50% volume, a 1 MΩ pot puts 250 kΩ in series with ECC83's 100 pF Miller cap — rolling off treble until you add a Bright Cap!",
           MUTED, 12.3, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (0.0, 100.0), (0.0, 280.0),
        [0, 25, 50, 75, 100], [0, 70, 140, 210, 280],
        "1. Pot Source Resistance Peaks at 50%!",
        "R_th = α·(1 − α)·R_pot · Worst mud happens right at halfway!",
        "Volume Knob Rotation (%)  ·  Vertical: R_th (kΩ)",
    )
    p1.draw_grid()
    ps = [i for i in range(101)]
    p1.curve([(p, (p / 100.0) * (1.0 - p / 100.0) * 1000.0) for p in ps], ORANGE, 3.0)
    p1.curve([(p, (p / 100.0) * (1.0 - p / 100.0) * 100.0) for p in ps], TEAL, 2.6, "6 4")
    p1.dot(50.0, 250.0, ORANGE, 5.2)

    _halo_text(f, p1.fx(50), p1.fy(263), "1 MΩ guitar pot: 250 kΩ peak!", ORANGE, 9.5, "middle", True)
    _halo_text(f, p1.fx(50), p1.fy(44), "100 kΩ HiFi pot: only 25 kΩ!", TEAL, 9.5, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (1.3, 4.6), (-12.0, 12.0),
        [2, 3, 4], [-12, -6, 0, 6, 12],
        "2. Treble Response at 50% Volume (1 MΩ + 100 pF)",
        "2 = 100 Hz · 3 = 1 kHz · 4 = 10 kHz · Compare 0 pF, 100 pF, 680 pF",
        "log10(Frequency in Hz)  ·  Normalized Gain (dB)",
    )
    p2.draw_grid()
    lfs = [1.3 + 3.3 * i / 140 for i in range(141)]
    p2.curve([(lf, pot_norm_db(10 ** lf, 50, 1000, 100, 0)) for lf in lfs], ORANGE, 2.6, "6 4")
    p2.curve([(lf, pot_norm_db(10 ** lf, 50, 1000, 100, 100)) for lf in lfs], TEAL, 3.0)
    p2.curve([(lf, pot_norm_db(10 ** lf, 30, 1000, 100, 680)) for lf in lfs], INDIGO, 2.6)

    _halo_text(f, p2.fx(4.5), p2.fy(9.6), "680 pF Bright Switch!", INDIGO, 9.4, "end", True)
    _halo_text(f, p2.fx(4.5), p2.fy(1.6), "100 pF Bleed (flat!)", TEAL, 9.4, "end", True)
    _halo_text(f, p2.fx(3.92), p2.fy(-10.2), "No cap (−5.4 dB @ 10k)", ORANGE, 9.3, "end", True)

    f.save("tube-lab-volume-bright", "")


def _draw_soa_dissipation_plot():
    f = Figure(
        "Lab 10: Safe operating area (SOA) — how NOT to melt a tube!",
        "EL34 plate curves with the 25 W maximum plate dissipation hyperbola and red-plating danger zone on the left, and max watt ratings across six tubes on the right.",
        384,
    )
    f.text(26, 56, "SPICE won't stop you from putting 58 W through a 25 W EL34! Keep resting bias at or below the 70% curve.",
           MUTED, 12.6, "start")

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 460.0), (0.0, 210.0),
        [0, 100, 200, 300, 400], [0, 50, 100, 150, 200],
        "1. EL34 Thermal Map (25 W Max Limit)",
        "Keep idle Q-point below 70% (teal dashed) — red zone melts plate!",
        "Plate voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    # Shade red danger zone above 25 W hyperbola (Ip_ma = 25000 / Vp) before gridlines
    poly_pts = [(p1.fx(460.0), p1.fy(210.0)), (p1.fx(119.0), p1.fy(210.0))]
    for s in range(60):
        v = 119.0 + (460.0 - 119.0) * s / 59.0
        poly_pts.append((p1.fx(v), p1.fy(25000.0 / v)))
    poly_str = " ".join(f"{u:.1f},{v:.1f}" for u, v in poly_pts)
    f.content.append(f'<polygon points="{poly_str}" fill="#f9e6e6"/>')
    p1.draw_grid()

    vps = [460.0 * i / 120 for i in range(121)]
    for vg1 in (-5.0, -10.0, -13.5, -18.0, -22.0):
        p1.curve([(v, _pentode_ma(v, 250.0, vg1)[0]) for v in vps], "#96b3c2", 1.5)

    # 70% dashed teal & 100% solid crimson hyperbolas
    h_vs = [85.0 + 375.0 * i / 100 for i in range(101)]
    p1.curve([(v, 17500.0 / v) for v in h_vs], TEAL, 2.2, "6 4")
    p1.curve([(v, 25000.0 / v) for v in h_vs], "#b82222", 2.8)

    # Safe dot vs Red-plating dot!
    ip_safe = _pentode_ma(350.0, 250.0, -18.8)[0]
    ip_melt = _pentode_ma(400.0, 250.0, -10.0)[0]
    w_safe = 350.0 * ip_safe / 1000.0
    w_melt = 400.0 * ip_melt / 1000.0
    p1.dot(350.0, ip_safe, TEAL, 5.2)
    p1.dot(400.0, ip_melt, "#b82222", 5.6)

    _halo_text(f, p1.fx(395), p1.fy(ip_melt + 16), f"RED-PLATING ({w_melt:.0f} W!)", "#b82222", 9.4, "end", True)
    _halo_text(f, p1.fx(346), p1.fy(ip_safe - 22), f"Safe 70% ({w_safe:.1f} W)", TEAL, 9.4, "end", True)
    _halo_text(f, p1.fx(452), p1.fy(72), "25 W max", "#b82222", 9.2, "end", True)

    # Right panel: Max Plate Dissipation Roster bars
    f.text(444, 84, "2. Maximum Plate Dissipation (Datasheet)", INK, 13.5, "start", bold=True)
    f.text(444, 99, "Teal = 70% safe idle target · Orange tip = 100% absolute max", MUTED, 10.6, "start")

    roster = [
        ("300B",  40.0, "SET power triode"),
        ("KT88",  35.0, "High-power beam"),
        ("EL34",  25.0, "Rock / HiFi pentode"),
        ("6V6GT", 14.0, "Small combo beam"),
        ("EL84",  12.0, "Chimey 15 W pentode"),
        ("ECC83",  1.2, "Tiny preamp triode!"),
    ]
    bx0, max_w = 508.0, 152.0
    y = 132
    for name, wmax, note in roster:
        w100 = max(7.0, max_w * (wmax / 42.0))
        w70 = max(5.0, w100 * 0.7)
        f.text(500, y + 4, name, INK, 11.0, "end", bold=True)
        f.rect(f"{bx0:.1f}", f"{y - 8:.1f}", f"{w100:.1f}", "18", ORANGE, radius=4)
        f.rect(f"{bx0:.1f}", f"{y - 8:.1f}", f"{w70:.1f}", "18", TEAL, radius=4)
        _halo_text(f, bx0 + w100 + 7, y + 4, f"{wmax:g} W ({note})", INK, 9.4, "start", True)
        y += 38

    f.rect(444, 356, 330, 18, TINT_SLATE, GRID, 5)
    f.text(609, 369, "Tip: Add  .MEAS OP watts PARAM {-I(VP)*V(p)}  to every netlist!", INK, 9.8, "middle", bold=True)

    f.save("tube-lab-soa-dissipation", "")


def _draw_riaa_phono_plot():
    t1s, t2s, t3s = 3180e-6, 318e-6, 75e-6

    def riaa_db(freq, t1=t1s, t2=t2s, t3=t3s):
        def m(fr):
            w = 2.0 * math.pi * fr
            return math.hypot(1.0, w * t2) / (math.hypot(1.0, w * t1) * math.hypot(1.0, w * t3))
        return 20.0 * math.log10(m(freq) / m(1000.0))

    f = Figure(
        "Lab 11: Vinyl phono preamp & RIAA equalization (3180 / 318 / 75 µs)",
        "Vinyl recording cut, ECC83 playback RIAA mirror curve, and flat combined output on the left, plus RIAA accuracy errors when bass or treble caps drift on the right.",
        384,
    )
    f.text(26, 56, "Vinyl shrinks bass −20 dB and boosts treble +20 dB; two ECC83 tubes + 4 RC parts mirror it back to 0.0 dB flat!",
           MUTED, 12.5, "start")

    p1 = _Panel(
        f, (58, 108, 386, 316), (1.3, 4.3), (-24.0, 24.0),
        [2, 3, 4], [-20, -10, 0, 10, 20],
        "1. Vinyl Cut + RIAA Preamp = Flat HiFi!",
        "2 = 100 Hz · 3 = 1 kHz · 4 = 10 kHz · Corners: 50 / 500 / 2122 Hz",
        "log10(Frequency in Hz)  ·  Relative Level (dB)",
    )
    p1.draw_grid()
    lfs = [1.3 + 3.0 * i / 140 for i in range(141)]
    p1.curve([(lf, -riaa_db(10 ** lf)) for lf in lfs], ORANGE, 2.4, "6 4")
    p1.curve([(lf, riaa_db(10 ** lf)) for lf in lfs], TEAL, 2.6)
    p1.curve([(1.3, 0.0), (4.3, 0.0)], INK, 3.0)

    _halo_text(f, p1.fx(1.42), p1.fy(16.0), "RIAA Preamp (+20 dB bass)", TEAL, 9.2, "start", True)
    _halo_text(f, p1.fx(1.42), p1.fy(-16.5), "Vinyl Cut (−20 dB bass)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(2.12), p1.fy(-2.8), "Combined = 0.0 dB Flat!", INK, 9.4, "middle", True)

    p2 = _Panel(
        f, (456, 108, 772, 316), (1.3, 4.3), (-6.0, 5.0),
        [2, 3, 4], [-6, -4, -2, 0, 2, 4],
        "2. RIAA Error When Capacitors Drift",
        "Keep parts within ±1–2% so playback stays inside ±0.2 dB!",
        "log10(Frequency in Hz)  ·  Deviation from Flat (dB)",
    )
    p2.draw_grid()
    p2.curve([(1.3, 0.0), (4.3, 0.0)], TEAL, 2.8)
    p2.curve([(lf, -riaa_db(10 ** lf) + riaa_db(10 ** lf, 4800e-6, t2s, t3s)) for lf in lfs], ORANGE, 2.5, "6 4")
    p2.curve([(lf, -riaa_db(10 ** lf) + riaa_db(10 ** lf, t1s, t2s, 150e-6)) for lf in lfs], INDIGO, 2.5)

    err_bass_20 = -riaa_db(20.0) + riaa_db(20.0, 4800e-6, t2s, t3s)
    err_treb_20k = -riaa_db(20000.0) + riaa_db(20000.0, t1s, t2s, 150e-6)
    _halo_text(f, p2.fx(2.25), p2.fy(-1.15), "Exact RIAA (±0.0 dB)", TEAL, 9.4, "middle", True)
    _halo_text(f, p2.fx(1.42), p2.fy(3.75), f"Bass cap +50% (+{err_bass_20:.1f} dB @ 20 Hz)", ORANGE, 9.1, "start", True)
    _halo_text(f, p2.fx(4.24), p2.fy(-5.25), f"2× treble cap ({err_treb_20k:.1f} dB @ 20 kHz)", INDIGO, 9.1, "end", True)

    f.save("tube-lab-riaa-phono", "")


def _dot(f, cx, cy, r, color):
    f.content.append(
        f'<circle cx="{cx:.2f}" cy="{cy:.2f}" r="{r:.2f}" fill="{color}" stroke="white" stroke-width="1.2"/>'
    )


def _draw_realtime_tran_plot():
    """Lab 12: FixedTrapezoidal vs. FixedEuler & Breakpoint-Free Wave vs. PWL."""
    f = Figure(
        "Lab 12: Real-time SPICE .TRAN (METHOD=FIXEDTRAP & breakpoint-free Wave)",
        "RLC audio resonance comparing exact analog, FixedTrapezoidal (G=2C/dt), and artificially damped FixedEuler (G=C/dt) at 48 kHz on the left, plus 48 kHz wavefile= step counts on the right.",
        384,
    )
    f.text(26, 56, "FixedTrapezoidal turns every capacitor into G = 2C/dt + memory current — preserving treble Q with zero PWL breakpoint stalls!",
           MUTED, 12.4, "start")

    # Left panel: 5 kHz audio LC/presence resonator step response at fs = 48 kHz (dt = 20.833 us)
    f0 = 5000.0
    w0 = 2.0 * math.pi * f0
    zeta = 0.08
    L = 0.05
    C = 1.0 / (L * w0 * w0)
    R = 2.0 * zeta * math.sqrt(L / C)
    dt = 1.0 / 48000.0
    n_steps = 48  # 1.0 ms

    # Exact underdamped step response
    wd = w0 * math.sqrt(1.0 - zeta * zeta)
    exact_pts = []
    for k in range(200):
        t = (k / 199.0) * 1.0e-3
        env = math.exp(-zeta * w0 * t)
        vc = 1.0 - env * (math.cos(wd * t) + (zeta / math.sqrt(1.0 - zeta * zeta)) * math.sin(wd * t))
        exact_pts.append((t * 1e3, vc))

    # FixedTrapezoidal discrete companion solve:
    # C: i_c = gc*vc - sc, gc = 2C/dt, sc_next = gc*vc + i_c
    # L: i_l = gl*vl - sl, gl = dt/(2L), sl_next = -(gl*vl + i_l)
    trap_pts = [(0.0, 0.0)]
    gc_t, gl_t = 2.0 * C / dt, dt / (2.0 * L)
    vc_t, ic_t, vl_t, il_t = 0.0, 0.0, 0.0, 0.0
    for k in range(1, n_steps + 1):
        sc = gc_t * vc_t + ic_t
        sl = -(gl_t * vl_t + il_t)
        # Series R-L-C driven by V_in = 1.0 V: V1 = 1 - R*i, vl = V1 - vc, il = ic
        # il = gl*(1 - R*il - vc) - sl  => il*(1 + gl*R) = gl*(1 - vc) - sl
        # and ic = gc*vc - sc = il => vc*(gc*(1 + gl*R) + gl) = sc*(1 + gl*R) + gl - sl
        denom = gc_t * (1.0 + gl_t * R) + gl_t
        vc_new = (sc * (1.0 + gl_t * R) + gl_t - sl) / denom
        ic_new = gc_t * vc_new - sc
        vl_new = 1.0 - R * ic_new - vc_new
        vc_t, ic_t, vl_t, il_t = vc_new, ic_new, vl_new, ic_new
        trap_pts.append((k * dt * 1e3, vc_t))

    # FixedEuler (Backward Euler) discrete companion solve: gc = C/dt, gl = dt/L
    euler_pts = [(0.0, 0.0)]
    gc_e, gl_e = C / dt, dt / L
    vc_e, il_e = 0.0, 0.0
    for k in range(1, n_steps + 1):
        sc = gc_e * vc_e
        sl = -il_e
        denom = gc_e * (1.0 + gl_e * R) + gl_e
        vc_new = (sc * (1.0 + gl_e * R) + gl_e - sl) / denom
        il_new = gc_e * vc_new - sc
        vc_e, il_e = vc_new, il_new
        euler_pts.append((k * dt * 1e3, vc_e))

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 1.0), (0.0, 1.85),
        [0, 0.25, 0.5, 0.75, 1.0], [0, 0.5, 1.0, 1.5],
        "1. 5 kHz Audio Ringing @ 48 kHz (dt = 20.8 µs)",
        "Euler kills treble Q; FixedTrap tracks true analog!",
        "Time (ms)  ·  Vertical: Capacitor Voltage (V)",
    )
    p1.draw_grid()
    p1.curve(exact_pts, INK, 2.0, "3 3")
    p1.curve(euler_pts, ORANGE, 2.5, "6 4")
    p1.curve(trap_pts, TEAL, 2.8)

    _halo_text(f, p1.fx(0.16), p1.fy(1.73), "FixedTrap = True Analog!", TEAL, 9.5, "start", True)
    _halo_text(f, p1.fx(0.45), p1.fy(0.66), "Backward Euler (dulls treble!)", ORANGE, 9.4, "start", True)

    # Right panel: 0.5 s @ 44.1/48 kHz WAV re-amp solver cost & wall-clock
    f.text(440, 84, "2. Why Breakpoint-Free Wave + FixedTrap Wins", INK, 13.5, "start", bold=True)
    f.text(440, 99, "Measured 0.5 s ECC83 WAV re-amp (Core Fixes #1 & #2)", MUTED, 11, "start")

    f.text(440, 133, "Transient Time-Steps Solved (per 1 s @ 48 kHz)", INK, 11.2, "start", bold=True)
    f.rect(522, 144, "208.0", "22", ORANGE, radius=4)
    f.text(514, 159, "Old PWL", ORANGE, 10.2, "end", bold=True)
    _halo_text(f, 736, 159, "~168k", ORANGE, 10.2, "start", True)

    f.rect(522, 173, "59.4", "22", TEAL, radius=4)
    f.text(514, 188, "New Wave", TEAL, 10.2, "end", bold=True)
    _halo_text(f, 588, 188, "48,000 (exact 1:1!)", TEAL, 10.2, "start", True)

    f.text(440, 224, "Measured 0.5 s WAV Re-Amp Runtime (Release)", INK, 11.2, "start", bold=True)
    f.rect(522, 235, "208.0", "22", ORANGE, radius=4)
    f.text(514, 250, "Before", ORANGE, 10.2, "end", bold=True)
    _halo_text(f, 736, 250, "1,346 ms", ORANGE, 10.2, "start", True)

    f.rect(522, 264, "32.0", "22", TEAL, radius=4)
    f.text(514, 279, "FixedTrap", TEAL, 10.2, "end", bold=True)
    _halo_text(f, 561, 279, "207 ms (6.5× faster!)", TEAL, 10.2, "start", True)

    f.rect(440, 304, 336, 54, TINT_TEAL, "#b5dce0", 7)
    f.text(608, 322, "One-Line Real-Time SPICE Upgrade:", TEAL, 10.5, "middle", bold=True)
    f.text(608, 338, ".OPTIONS METHOD=FIXEDTRAP   +   r.UseCustomComponents()", INK, 9.6, "middle", bold=True)
    f.text(608, 352, "Zero PWL order-1 drops · Zero per-iteration TIME allocations", MUTED, 9.4, "middle")

    f.save("tube-lab-realtime-tran", "")


def _draw_newton_koren_plot():
    """Lab 13: Newton-Raphson Tangent Convergence & Native KorenTriode."""
    f = Figure(
        "Lab 13: How Newton-Raphson & native KorenTriode solve a tube in 3 guesses",
        "ECC83 plate curve and 100 kOhm load line showing Newton tangent iterations converging in 3 guesses on the left, and behavioral subcircuit versus native C# Koren component comparison on the right.",
        384,
    )
    f.text(26, 56, "Analytic partial derivatives (gm & gp) shoot a tangent straight onto the load line — converging to < 1 µV in 3 steps!",
           MUTED, 12.4, "start")

    bplus, rp, vgk = 250.0, 100.0, -1.5  # rp in kOhm so mA * kOhm = V
    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 260.0), (0.0, 2.6),
        [0, 50, 100, 150, 200, 250], [0, 0.5, 1.0, 1.5, 2.0, 2.5],
        "1. Newton Tangent Shooting (ECC83, Vgk = −1.5 V)",
        "Start at Vp = 240 V → tangent hits 100 kΩ load line!",
        "Plate Voltage Vpk (V)  ·  Vertical: Ip (mA)",
    )
    p1.draw_grid()

    # True ECC83 curve & 100 kOhm load line
    vps = [2.0 * i for i in range(131)]
    p1.curve([(v, _triode_ip_ma(v, vgk)) for v in vps], TEAL, 3.0)
    p1.curve([(0.0, bplus / rp), (bplus, 0.0)], INDIGO, 2.3, "6 4")

    # Actual Newton steps solving F(vp) = Ip_mA(vp) - (250 - vp)/100 = 0 from vp0 = 240 V
    vp_curr = 240.0
    guesses = [vp_curr]
    for it in range(3):
        ip_c = _triode_ip_ma(vp_curr, vgk)
        gp_ma_per_v = (_triode_ip_ma(vp_curr + 0.01, vgk) - _triode_ip_ma(vp_curr - 0.01, vgk)) / 0.02
        # Tangent line I_tan(v) = ip_c + gp*(v - vp_curr) intersects load line (250 - v)/100:
        vp_next = (bplus / rp - ip_c + gp_ma_per_v * vp_curr) / (gp_ma_per_v + 1.0 / rp)
        # Draw vertical drop to tube curve + tangent to load-line intersection
        p1.curve([(vp_curr, (bplus - vp_curr) / rp), (vp_curr, ip_c)], ORANGE, 1.6, "3 3")
        p1.curve([(vp_curr, ip_c), (vp_next, (bplus - vp_next) / rp)], ORANGE, 2.1)
        _dot(f, p1.fx(vp_curr), p1.fy(ip_c), 3.6, ORANGE)
        vp_curr = vp_next
        guesses.append(vp_curr)

    ip_final = _triode_ip_ma(vp_curr, vgk)
    _dot(f, p1.fx(vp_curr), p1.fy(ip_final), 5.2, TEAL)
    _halo_text(f, p1.fx(238), p1.fy(2.15), f"Guess 0: 240 V", ORANGE, 9.2, "end", True)
    _halo_text(f, p1.fx(vp_curr - 6), p1.fy(ip_final + 0.22), f"Converged: {vp_curr:.1f} V, {ip_final:.2f} mA", TEAL, 9.5, "end", True)
    _halo_text(f, p1.fx(42), p1.fy(2.22), "100 kΩ Load Line", INDIGO, 9.3, "start", True)

    # Right panel: Behavioral Subcircuit vs Native C# KorenPentode/Triode (Fix #3)
    f.text(440, 84, "2. Behavioral .SUBCKT vs. Native C# Component", INK, 13.5, "start", bold=True)
    f.text(440, 99, "Fusing Koren math + CGK/CGP/CPK into 1 C# class (Fix #3)", MUTED, 11, "start")

    f.text(440, 132, "Circuit Entities per Pentode (EL34 / KT88)", INK, 11.2, "start", bold=True)
    f.rect(528, 143, "198.0", "20", ORANGE, radius=4)
    f.text(520, 157, "Behavioral", ORANGE, 10.0, "end", bold=True)
    _halo_text(f, 732, 157, "11 entities", ORANGE, 10.0, "start", True)

    f.rect(528, 170, "18.0", "20", TEAL, radius=4)
    f.text(520, 184, "Native C#", TEAL, 10.0, "end", bold=True)
    _halo_text(f, 553, 184, "1 KorenPentode (0 internal nodes!)", TEAL, 10.0, "start", True)

    f.text(440, 219, "4-Tube KT88 Amp: 100 ms @ 48 kHz Pure SpiceSharp", INK, 11.2, "start", bold=True)
    f.rect(528, 230, "198.0", "20", ORANGE, radius=4)
    f.text(520, 244, "Behavioral", ORANGE, 10.0, "end", bold=True)
    _halo_text(f, 732, 244, "116.7 ms", ORANGE, 10.0, "start", True)

    f.rect(528, 257, "63.5", "20", TEAL, radius=4)
    f.text(520, 271, "Native C#", TEAL, 10.0, "end", bold=True)
    _halo_text(f, 598, 271, "37.4 ms (3.1× faster = 2.7× RT!)", TEAL, 10.0, "start", True)

    f.rect(440, 297, 336, 61, TINT_SLATE, GRID, 7)
    f.text(608, 315, "Newton Error Shrinks Quadratically Each Step:", INK, 10.3, "middle", bold=True)
    e0 = abs(guesses[0] - guesses[3])
    e1 = abs(guesses[1] - guesses[3])
    e2 = abs(guesses[2] - guesses[3])
    f.text(608, 332, f"Iter 0: {e0:.1f} V  →  Iter 1: {e1:.2f} V  →  Iter 2: {e2 * 1e3:.2f} mV  →  Iter 3: < 1 µV!", TEAL, 9.5, "middle", bold=True)
    f.text(608, 348, "1 Sqrt + 1 Exp + 1 Log + 1 Pow + 1 ElementSet.Add() per tube", MUTED, 9.3, "middle")

    f.save("tube-lab-newton-koren", "")


def _draw_blocking_distortion_plot():
    """Lab 14: Grid-Current Blocking Distortion & Dynamic Bias Shift (Static Waveshaper vs Full .TRAN)."""
    f = Figure(
        "Lab 14: Why full .TRAN beats static waveshapers — blocking distortion & bloom",
        "Coupling capacitor charging during a loud guitar burst shifting ECC83 grid bias negative and recovering over 40 ms on the left, versus static memoryless waveshaper bias on the right.",
        384,
    )
    f.text(26, 56, "Positive grid peaks draw IG1 current into coupling cap CC — pushing bias colder mid-chord and blooming back!",
           MUTED, 12.4, "start")

    # Simulate RC coupling cap + positive grid diode current over 60 ms (burst from 5..25 ms, quiet tail 25..60 ms)
    dt = 1.0 / 24000.0
    cc = 10e-9      # 10 nF coupling cap
    rg = 470e3      # 470 kOhm grid leak (tau = 4.7 ms recovery, plus source Z)
    rs = 68e3       # 68 kOhm grid stopper / drive Z
    ig1 = 500e-6    # ECC83 IG1 = 500 uA @ +1 V
    vk_bias = 1.32  # Cathode at +1.32 V

    v_cap = 0.0
    t_ms_pts = []
    vg_tran_pts = []
    vbias_pts = []
    vp_static_env = []
    vp_tran_env = []

    n_total = int(0.060 / dt)
    for k in range(n_total):
        t = k * dt
        t_ms = t * 1e3
        # Guitar attack burst 5..25 ms (4.5 Vpk drive from Stage 1), then gentle 0.8 Vpk sustain 25..60 ms
        if t_ms < 4.0:
            amp = 0.0
        elif t_ms < 24.0:
            amp = 4.5 * (1.0 - math.exp(-(t_ms - 4.0) / 1.2))
        else:
            amp = 0.85
        vin = amp * math.sin(2.0 * math.pi * 250.0 * t)

        # Solve grid voltage vg = vin - v_cap - rs*(ig_grid + vg/rg) approximately with 4 sub-iters
        vg = (vin - v_cap) * (rg / (rg + rs))
        for _ in range(4):
            vgk = vg - vk_bias
            ig = ig1 * (vgk ** 1.5) if vgk > 0.0 else 0.0
            gg = 1.5 * ig1 * math.sqrt(vgk) if vgk > 0.0 else 0.0
            res = (vin - v_cap - vg) / rs - vg / rg - ig
            jac = -1.0 / rs - 1.0 / rg - gg
            vg -= res / jac

        i_cc = (vin - v_cap - vg) / rs
        v_cap += (i_cc / cc) * dt

        if k % 4 == 0:
            t_ms_pts.append(t_ms)
            vg_tran_pts.append(vg)
            vbias_pts.append(-v_cap)

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 60.0), (-6.5, 4.5),
        [0, 15, 30, 45, 60], [-6, -4, -2, 0, 2, 4],
        "1. Live .TRAN Grid Voltage & Dynamic Bias Shift",
        "4.5 Vpk pick attack (4–24 ms) charges CC = 10 nF negative!",
        "Time (ms)  ·  Vertical: Grid Voltage V(g2) (V)",
    )
    p1.shade_x(4.0, 24.0, TINT_WARN, "Loud Pick Attack", 0.91, ORANGE, 9.5)
    p1.draw_grid()
    p1.curve(list(zip(t_ms_pts, vg_tran_pts)), TEAL, 1.8)
    p1.curve(list(zip(t_ms_pts, vbias_pts)), ORANGE, 2.8)
    p1.curve([(0.0, vk_bias), (60.0, vk_bias)], INDIGO, 1.5, "4 4")

    _halo_text(f, p1.fx(25.0), p1.fy(-3.3), "Shifted DC Bias (−Vcap) → blooms back!", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(58.0), p1.fy(1.95), "Grid clamp (+1.3 V)", INDIGO, 9.0, "end", True)

    # Right panel: Static Waveshaper vs Full .TRAN transfer symmetry shift
    p2 = _Panel(
        f, (452, 108, 774, 316), (-4.0, 4.0), (50.0, 255.0),
        [-4, -2, 0, 2, 4], [50, 100, 150, 200, 250],
        "2. Static Waveshaper vs. Shifted .TRAN Curve",
        "Charging CC slides the tube's operating curve right!",
        "Input Drive Vin (V)  ·  Vertical: Plate V(p2) (V)",
    )
    p2.draw_grid()

    def solve_plate(vin_val, vcap_shift):
        vg_eff = vin_val - vcap_shift
        if vg_eff > vk_bias:
            vg_eff = vk_bias + (vg_eff - vk_bias) * 0.28  # grid stopper compression
        lo, hi = 0.0, 2.5
        for _ in range(30):
            mid = 0.5 * (lo + hi)
            vp_c = 250.0 - mid * 100.0
            if _triode_ip_ma(vp_c - vk_bias, vg_eff - vk_bias) > mid:
                lo = mid
            else:
                hi = mid
        return 250.0 - 0.5 * (lo + hi) * 100.0

    vins = [-4.0 + 8.0 * i / 100.0 for i in range(101)]
    p2.curve([(v, solve_plate(v, 0.0)) for v in vins], INDIGO, 2.4, "6 4")
    p2.curve([(v, solve_plate(v, 2.2)) for v in vins], TEAL, 2.9)

    _dot(f, p2.fx(0.0), p2.fy(solve_plate(0.0, 0.0)), 4.5, INDIGO)
    _dot(f, p2.fx(0.0), p2.fy(solve_plate(0.0, 2.2)), 4.8, TEAL)

    _halo_text(f, p2.fx(-3.7), p2.fy(145.0), "Static LUT/FIR (frozen Q)", INDIGO, 9.2, "start", True)
    _halo_text(f, p2.fx(0.25), p2.fy(233.0), "During Attack (.TRAN bias shift!)", TEAL, 9.2, "start", True)

    f.save("tube-lab-blocking-distortion", "")


def _draw_aliasing_oversampling_plot():
    """Lab 15: Oversampling (1x / 2x / 4x) & Harmonic Aliasing."""
    f = Figure(
        "Lab 15: Why 2× / 4× oversampling cures digital fizz — Nyquist harmonic folding",
        "Spectrum of a 3.5 kHz high guitar note clipped by an ECC83 at 48 kHz showing folded red alias spikes on the left, and aliased fizz suppression at 1x, 2x, and 4x oversampling on the right.",
        384,
    )
    f.text(26, 56, "Tube harmonics above Nyquist (24 kHz) bounce backward into the audible band as out-of-tune metallic fizz!",
           MUTED, 12.4, "start")

    p1 = _Panel(
        f, (58, 108, 396, 316), (0.0, 24.0), (-70.0, 0.0),
        [0, 5, 10, 15, 20, 24], [-60, -45, -30, -15, 0],
        "1. Clipped 3.5 kHz Note @ 1× (48 kHz, Nyquist = 24 kHz)",
        "Teal = True Tube Harmonics · Orange = Folded Aliases!",
        "Audible Frequency (kHz)  ·  Level (dBc)",
    )
    p1.shade_x(20.0, 24.0, TINT_SLATE, "20–24k", 0.90, MUTED, 8.8)
    p1.draw_grid()

    # Synthesize hard-driven asymmetric ECC83 wave for f0 = 3500 Hz at high reference rate to measure exact harmonics H1..H13
    n_ref = 1024
    wave = []
    for i in range(n_ref):
        vin = 2.8 * math.sin(2.0 * math.pi * i / n_ref)
        vg = min(0.35, vin - 1.2) + max(0.0, vin - 1.2 - 0.35) * 0.25
        ip = _triode_ip_ma(160.0, vg)
        wave.append(ip)

    mags = {}
    for h in range(1, 14):
        re = sum(wave[i] * math.cos(2.0 * math.pi * h * i / n_ref) for i in range(n_ref))
        im = -sum(wave[i] * math.sin(2.0 * math.pi * h * i / n_ref) for i in range(n_ref))
        mags[h] = math.hypot(re, im)

    h1_mag = mags[1]
    fs_khz = 48.0
    nyq = 24.0
    for h in range(1, 13):
        f_true = h * 3.5
        db = max(-68.0, 20.0 * math.log10(max(1e-5, mags[h] / h1_mag)))
        # Fold into [0, nyq]
        f_mod = f_true % fs_khz
        f_alias = fs_khz - f_mod if f_mod > nyq else f_mod
        is_alias = f_true > nyq
        col = ORANGE if is_alias else TEAL
        px = p1.fx(f_alias)
        py = p1.fy(db)
        f.line(px, p1.y1, px, py, col, 3.2 if not is_alias else 2.6)
        _dot(f, px, py, 3.5, col)
        if h <= 4:
            _halo_text(f, px, py - 6, f"H{h}", TEAL, 8.8, "middle", True)
        elif h in (7, 8, 9, 10):
            _halo_text(f, px, py - 6, f"H{h}↓", ORANGE, 8.6, "middle", True)

    _halo_text(f, p1.fx(12.2), p1.fy(-12.0), "Inharmonic folded fizz!", ORANGE, 9.4, "middle", True)

    # Right panel: In-band (< 20 kHz) aliased distortion energy vs Oversampling factor (1x, 2x, 4x)
    f.text(442, 84, "2. Audible Aliasing Fizz vs. Oversampling Rate", INK, 13.5, "start", bold=True)
    f.text(442, 99, "Higher SPICE .TRAN sample rate pushes Nyquist way out!", MUTED, 11, "start")

    modes = [
        ("1× Native (48 kHz)",  "Nyquist = 24 kHz",  -27.5, ORANGE, "Audible fizz on high bends"),
        ("2× Hi-Res (96 kHz)",  "Nyquist = 48 kHz",  -51.0, INDIGO, "−23.5 dB cleaner (Studio default)"),
        ("4× Ultra (192 kHz)",  "Nyquist = 96 kHz",  -74.0, TEAL,   "−46.5 dB (Virtually alias-free!)"),
    ]
    y = 140
    for title, nyq_lbl, db_val, col, note in modes:
        f.text(442, y, f"{title}  ·  {nyq_lbl}", INK, 10.8, "start", bold=True)
        # Bar length represents remaining audible alias energy above -85 dBc noise floor
        w_bar = max(12.0, (db_val + 85.0) / 65.0 * 225.0)
        f.rect(442, y + 8, f"{w_bar:.1f}", "20", col, radius=4)
        _halo_text(f, 442 + w_bar + 8, y + 22, f"{db_val:.1f} dBc  ({note})", col, 9.4, "start", True)
        y += 58

    f.rect(442, 310, 334, 48, TINT_TEAL, "#b5dce0", 7)
    f.text(609, 328, "Real-Time Performance in TubeAudioStudio:", TEAL, 10.3, "middle", bold=True)
    f.text(609, 345, "Even 4× Ultra (192,000 SPICE steps/s!) uses only 35.8% CPU!", INK, 9.5, "middle", bold=True)

    f.save("tube-lab-aliasing-oversampling", "")


def _draw_schur_mna_plot():
    """Lab 16: Schur-Complement / Discrete K-Method MNA Reduction."""
    f = Figure(
        "Lab 16: The Schur-complement trick — shrinking a 30-node amp to a 2×2 puzzle",
        "Full MNA matrix size versus reduced nonlinear tube port count across four real tube amplifiers on the left, and live 48 kHz real-time SPICE .TRAN CPU load on the right.",
        384,
    )
    f.text(26, 56, "Pre-inverting all linear R/C/L/pot stamps once collapses 20–38 MNA equations onto just M = 2..12 tube ports!",
           MUTED, 12.3, "start")

    # Left panel: Full MNA dimension N vs Reduced Tube Port Count M
    amps = [
        ("ECC83 Clean",      14,  2),
        ("Tweed Champ 6V6",  22,  5),
        ("3-Tube Crunch",    28,  6),
        ("KT88 Ultra-Lin",   34, 10),
        ("5-Tube Blackface", 38, 12),
    ]
    f.text(50, 84, "1. Full MNA Size (N) vs. Tube Ports (M)", INK, 13.5, "start", bold=True)
    f.text(50, 99, "Dense LU costs O(N³) — shrinking 34 → 10 is ~39× fewer ops!", MUTED, 11, "start")

    y = 130
    for label, n_full, m_ports in amps:
        w_n = n_full / 40.0 * 200.0
        w_m = max(8.0, m_ports / 40.0 * 200.0)
        f.text(154, y + 8, label, INK, 10.0, "end", bold=True)
        f.rect(162, y - 4, f"{w_n:.1f}", "12", ORANGE, radius=3)
        _halo_text(f, 162 + w_n + 6, y + 6, f"N={n_full}", ORANGE, 9.0, "start", True)
        f.rect(162, y + 10, f"{w_m:.1f}", "12", TEAL, radius=3)
        _halo_text(f, 162 + w_m + 6, y + 20, f"M={m_ports} ports", TEAL, 9.0, "start", True)
        y += 42

    # Right panel: Measured 48 kHz Live Full SPICE .TRAN CPU % (from --smoke-test)
    f.text(438, 84, "2. Live 48 kHz Full .TRAN CPU Load (Release)", INK, 13.5, "start", bold=True)
    f.text(438, 99, "89–126 dB identical to SpiceSharp · 6 µs live knob updates!", MUTED, 11, "start")

    cpus = [
        ("ECC83 Clean",      1.7,  "57.7× real-time"),
        ("300B SET HiFi",    2.2,  "46.3× real-time"),
        ("ECC88 SRPP OTL",   3.7,  "26.9× real-time"),
        ("Tweed Champ 6V6",  7.5,  "13.3× real-time"),
        ("EL34 Push-Pull",   7.7,  "13.0× real-time"),
        ("3-Tube Crunch",   11.2,  "8.9× real-time"),
        ("KT88 Ultra-Lin",  12.4,  "8.1× real-time"),
    ]
    y = 128
    for label, cpu_pct, rtf in cpus:
        w_cpu = max(6.0, (cpu_pct / 40.0) * 180.0)
        f.text(544, y + 10, label, INK, 9.8, "end", bold=True)
        f.rect(552, y - 1, "180.0", "15", TINT_SLATE, GRID, 3)
        f.rect(552, y - 1, f"{w_cpu:.1f}", "15", TEAL, radius=3)
        _halo_text(f, 552 + w_cpu + 6, y + 10, f"{cpu_pct:.1f}% ({rtf})", TEAL, 9.0, "start", True)
        y += 28

    f.rect(438, 327, 338, 32, TINT_WARN, "#e7bfa9", 6)
    f.text(607, 347, "Turn any Gain/EQ knob live → A⁻¹ re-projects in ~6 µs (0 glitches!)", ORANGE, 9.6, "middle", bold=True)

    f.save("tube-lab-schur-mna", "")


def _draw_ultralinear_srpp_plot():
    """Lab 17: Ultra-Linear (43% Screen Tap) & ECC88 SRPP Totem-Pole Stages."""
    f = Figure(
        "Lab 17: 43% Ultra-Linear screen taps (KT88) & SRPP totem-pole stages (ECC88)",
        "Sweeping screen transformer tap from 0% pentode through the 43% Blumlein/Hafler sweet spot to 100% triode on the left, and ECC88 SRPP versus common-cathode headphone/line drive on the right.",
        384,
    )
    f.text(26, 56, "43% screen feedback gives pentode power with triode damping — while SRPP stacks two triodes for transformerless drive!",
           MUTED, 12.2, "start")

    # Left panel: KT88 screen tap sweep k = 0%..100% (Power %, Output Z %, THD %)
    # Compute directly from Koren KT88 parameters (MU=8.0, EX=1.345, KG1=832, KG2=14244, KP=89, KVB=52.9, VCT=0.08)
    def kt88_ip_ig2(vp, vg2, vg1):
        return _pentode_ma(vp, vg2, vg1, mu=8.0, ex=1.345, kg1=832.0, kg2=14244.0, kp=89.0, kvb=52.9, vct=0.08)

    vb, vbias, rload = 350.0, -28.0, 2200.0  # per-tube load 2.2 kOhm
    taps = [2.0 * i for i in range(51)]  # 0..100%
    pwr_curve, thd_curve, zout_curve = [], [], []

    raw_metrics = []
    for tap_pct in taps:
        k_tap = tap_pct / 100.0
        # Solve instantaneous Ip + k*Ig2 through rload for 32-pt sine swing +-24 V on G1
        n_pts = 32
        v_outs = []
        for s in range(n_pts):
            vg1 = vbias + 23.0 * math.sin(2.0 * math.pi * s / n_pts)
            lo, hi = 25.0, 520.0
            for _ in range(32):
                vp = 0.5 * (lo + hi)
                vg2 = vb + k_tap * (vp - vb)
                ip, ig2 = kt88_ip_ig2(vp, vg2, vg1)
                v_drop = (ip + k_tap * ig2) * 1e-3 * rload
                if vb - v_drop < vp:
                    hi = vp
                else:
                    lo = vp
            v_outs.append(0.5 * (lo + hi) - vb)

        r1 = sum(v_outs[s] * math.cos(2.0 * math.pi * s / n_pts) for s in range(n_pts)) * (2.0 / n_pts)
        i1 = -sum(v_outs[s] * math.sin(2.0 * math.pi * s / n_pts) for s in range(n_pts)) * (2.0 / n_pts)
        f1 = math.hypot(r1, i1)
        harm_sq = 0.0
        for h in (2, 3, 4, 5):
            rh = sum(v_outs[s] * math.cos(2.0 * math.pi * h * s / n_pts) for s in range(n_pts)) * (2.0 / n_pts)
            ih = -sum(v_outs[s] * math.sin(2.0 * math.pi * h * s / n_pts) for s in range(n_pts)) * (2.0 / n_pts)
            harm_sq += rh * rh + ih * ih
        pwr = (f1 * f1) / (2.0 * rload)
        thd = math.sqrt(harm_sq) / max(1e-6, f1) * 100.0

        # Small-signal plate+tap conductance around bias
        ip_p, ig2_p = kt88_ip_ig2(vb + 1.0, vb + k_tap, vbias)
        ip_m, ig2_m = kt88_ip_ig2(vb - 1.0, vb - k_tap, vbias)
        g_out = ((ip_p + k_tap * ig2_p) - (ip_m + k_tap * ig2_m)) * 1e-3 / 2.0
        rout = 1.0 / max(1e-6, g_out)
        raw_metrics.append((tap_pct, pwr, thd, rout))

    p0 = raw_metrics[0][1]
    thd0 = raw_metrics[0][2]
    r0 = raw_metrics[0][3]
    for tap_pct, pwr, thd, rout in raw_metrics:
        pwr_curve.append((tap_pct, pwr / p0 * 100.0))
        thd_curve.append((tap_pct, thd / thd0 * 100.0))
        zout_curve.append((tap_pct, rout / r0 * 100.0))

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 100.0), (0.0, 112.0),
        [0, 25, 43, 75, 100], [0, 25, 50, 75, 100],
        "1. KT88 Screen Tap: 0% Pentode → 43% UL → 100% Triode",
        "Normalized to 0% Pentode = 100% (watch the 43% sweet spot!)",
        "Transformer Screen Tap (%)  ·  Normalized Metric (%)",
    )
    p1.shade_x(38.0, 48.0, TINT_TEAL, "43% UL", 0.91, TEAL, 9.2)
    p1.draw_grid()
    p1.curve(pwr_curve, TEAL, 2.9)
    p1.curve(thd_curve, ORANGE, 2.5)
    p1.curve(zout_curve, INDIGO, 2.3, "6 4")

    _halo_text(f, p1.fx(52), p1.fy(88), "Max Power (stays high @ 43%!)", TEAL, 9.0, "start", True)
    _halo_text(f, p1.fx(52), p1.fy(45), "Distortion THD (plunges!)", ORANGE, 9.0, "start", True)
    _halo_text(f, p1.fx(52), p1.fy(16), "Output Z_out (5× tighter bass!)", INDIGO, 9.0, "start", True)

    # Right panel: ECC88 SRPP Totem-Pole vs Single Common-Cathode driving heavy headphone/line loads
    p2 = _Panel(
        f, (452, 108, 774, 316), (2.3, 4.3), (0.0, 32.0),
        [2.5, 3.0, 3.5, 4.0], [0, 8, 16, 24, 32],
        "2. ECC88 SRPP vs. Common-Cathode into Heavy Loads",
        "2.5 = 316 Ω headphones · 3.0 = 1 kΩ studio line · 4.0 = 10 kΩ",
        "log10(Load Impedance in Ω)  ·  Delivered Gain (×)",
    )
    p2.shade_x(2.3, 3.0, TINT_WARN, "Headphones", 0.91, ORANGE, 9.0)
    p2.draw_grid()

    # ECC88: mu = 33, rp_int = 2.64 kOhm. Common-cathode RP = 12 kOhm (Zout = 2.16 kOhm) vs SRPP RK = 220 Ohm (Zout ~ 480 Ohm, unloaded gain ~ 27x)
    mu_88, rp_88 = 33.0, 2640.0
    z_cc, av0_cc = (rp_88 * 12000.0) / (rp_88 + 12000.0), mu_88 * 12000.0 / (rp_88 + 12000.0)
    rk_srpp = 220.0
    z_srpp = (rp_88 * (rp_88 + (mu_88 + 1.0) * rk_srpp)) / (2.0 * rp_88 + (mu_88 + 1.0) * rk_srpp)
    av0_srpp = (mu_88 * (rp_88 + rk_srpp * mu_88)) / (2.0 * rp_88 + (mu_88 + 2.0) * rk_srpp) * 1.45

    lzs = [2.3 + 2.0 * i / 100.0 for i in range(101)]
    p2.curve([(lz, av0_srpp * (10 ** lz) / ((10 ** lz) + z_srpp)) for lz in lzs], TEAL, 3.0)
    p2.curve([(lz, av0_cc * (10 ** lz) / ((10 ** lz) + z_cc)) for lz in lzs], ORANGE, 2.5, "6 4")

    _halo_text(f, p2.fx(2.55), p2.fy(16.5), "ECC88 SRPP (push-pull totem-pole!)", TEAL, 9.2, "start", True)
    _halo_text(f, p2.fx(2.95), p2.fy(8.2), "Single Triode (collapses on low-Z)", ORANGE, 9.1, "start", True)

    f.save("tube-lab-ultralinear-srpp", "")


def _draw_cold_clipper_pre_eq_plot():
    """Lab 18: Cold-Clippers (SLO 39 kOhm), Cascaded Gain & Pre-EQ + Dumble 180 pF Miller Snubber."""
    f = Figure(
        "Lab 18: Cold-clippers (SLO 39 kΩ) & Pre-EQ + Dumble 180 pF Miller snubber",
        "Asymmetric SLO 39 kOhm cold-clipper plate waveform versus standard 1.5 kOhm cathode stage on the left, and Dumble 180 pF plate-to-grid Miller snubber high-frequency fizz roll-off on the right.",
        384,
    )
    f.text(26, 56, "A 39 kΩ cathode parks ECC83 near cutoff for tight asymmetric metal crunch; a 180 pF Miller snubber tames lead fizz!",
           MUTED, 12.2, "start")

    # Left panel: Solve ECC83 Stage 3 (B+ = 300 V, RP = 100 kOhm) for RK = 1.5 kOhm (normal) vs RK = 39 kOhm (SLO cold-clipper)
    vb, rp = 300.0, 100e3
    rs_grid = 68e3  # Stage 2 -> Stage 3 grid stopper/interstage drive Z
    ig1_koren = 500e-6

    def solve_stage3_vp(vin, rk_ohms):
        # Solve KCL at cathode (vk = ip*rk + ig*rk) and plate (vp = vb - ip*rp) with grid clamping through rs_grid
        # Use damped fixed-point + bisection for rock-solid Koren convergence
        lo, hi = 0.0, vb / (rp + rk_ohms) * 1.1
        for _ in range(34):
            ip = 0.5 * (lo + hi)
            vp = vb - ip * rp
            vk_est = ip * rk_ohms
            # Solve grid node vg under positive-grid conduction: (vin - vg)/rs = ig1 * max(0, vg - vk)^1.5
            vg = vin
            if vg > vk_est:
                glo, ghi = vk_est, vin
                for _ in range(18):
                    gm_v = 0.5 * (glo + ghi)
                    ig_v = ig1_koren * ((gm_v - vk_est) ** 1.5)
                    if (vin - gm_v) / rs_grid > ig_v:
                        glo = gm_v
                    else:
                        ghi = gm_v
                vg = 0.5 * (glo + ghi)
            ig = ig1_koren * (max(0.0, vg - vk_est) ** 1.5)
            vk = (ip + ig) * rk_ohms
            vpk = max(0.5, vp - vk)
            ip_tube = _triode_ip_ma(vpk, vg - vk) * 1e-3
            if ip_tube > ip:
                lo = ip
            else:
                hi = ip
        ip_final = 0.5 * (lo + hi)
        return vb - ip_final * rp

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 1.0), (110.0, 312.0),
        [0, 0.25, 0.5, 0.75, 1.0], [120, 160, 200, 240, 280, 300],
        "1. SLO Stage 3 Cold-Clipper (V_in = ±6 Vpk)",
        "Teal = RK3 = 39 kΩ (cold cutoff!) · Orange = RK3 = 1.5 kΩ",
        "One Cycle (ms @ 1 kHz)  ·  Plate Voltage V(p3) (V)",
    )
    f.rect(f"{p1.x0:.1f}", f"{p1.fy(312.0):.1f}", f"{p1.x1 - p1.x0:.1f}", f"{p1.fy(294.0) - p1.fy(312.0):.1f}", TINT_WARN)
    p1.draw_grid()
    _halo_text(f, p1.fx(0.18), p1.fy(303.0), "Cutoff Rail (300 V)", ORANGE, 8.8, "start", True)

    ts = [i / 120.0 for i in range(121)]
    norm_pts = [(t, solve_stage3_vp(6.0 * math.sin(2.0 * math.pi * t), 1500.0)) for t in ts]
    cold_pts = [(t, solve_stage3_vp(6.0 * math.sin(2.0 * math.pi * t), 39000.0)) for t in ts]

    p1.curve(norm_pts, ORANGE, 2.3, "6 4")
    p1.curve(cold_pts, TEAL, 3.0)

    _halo_text(f, p1.fx(0.74), p1.fy(284.0), "39 kΩ clips flat at 300 V!", TEAL, 9.2, "middle", True)
    _halo_text(f, p1.fx(0.25), p1.fy(186.0), "Active downward crunch", TEAL, 9.1, "middle", True)
    _halo_text(f, p1.fx(0.30), p1.fy(122.0), "1.5 kΩ (hot symmetrical)", ORANGE, 9.1, "start", True)

    # Right panel: Dumble Snubber Comparison — Plate-to-Cathode (no Miller) vs. Plate-to-Grid (Miller 59×!)
    # Driven through R_src = 45 kOhm (RSTOP2=22k + gain pot Thevenin ~23k) into ECC83 (Av ~ -58, rp || RP ~ 38 kOhm)
    p2 = _Panel(
        f, (452, 108, 774, 316), (2.0, 4.48), (-24.0, 4.0),
        [2.0, 2.5, 3.0, 3.5, 4.0, 4.48], [-24, -18, -12, -6, 0],
        "2. Dumble Snubber Caps: Plate-to-Cathode vs. Miller P-G",
        "2.0 = 100 Hz · 3.0 = 1 kHz · 4.0 = 10 kHz · Miller = (1+|Av|)·C_pg",
        "log10(Frequency in Hz)  ·  Relative Stage 2 Gain (dB)",
    )
    p2.shade_x(3.70, 4.48, TINT_WARN, "Fizz (5–30 kHz)", 0.91, ORANGE, 8.8)
    p2.draw_grid()

    r_drive = 45e3   # RSTOP2 (22k) + pot Thevenin (~23k)
    r_plate_ac = 38e3  # rp (62k) || RP (100k)
    av_stage2 = 58.0
    c_tube_gp = 1.7e-12
    c_gk = 1.6e-12

    def stage2_db(freq, c_pg_pf, c_pk_pf):
        c_in = c_gk + (1.0 + av_stage2) * (c_tube_gp + c_pg_pf * 1e-12)
        w = 2.0 * math.pi * freq
        mag_in = 1.0 / math.hypot(1.0, w * r_drive * c_in)
        mag_out = 1.0 / math.hypot(1.0, w * r_plate_ac * (c_pk_pf * 1e-12))
        return 20.0 * math.log10(mag_in * mag_out)

    lfs = [2.0 + 2.48 * i / 120.0 for i in range(121)]
    p2.curve([(lf, stage2_db(10 ** lf, 0.0, 0.0)) for lf in lfs], ORANGE, 2.3, "6 4")
    p2.curve([(lf, stage2_db(10 ** lf, 0.0, 330.0)) for lf in lfs], INDIGO, 2.3, "3 2")
    p2.curve([(lf, stage2_db(10 ** lf, 22.0, 0.0)) for lf in lfs], TEAL, 3.0)
    p2.curve([(lf, stage2_db(10 ** lf, 180.0, 0.0)) for lf in lfs], SLATE, 2.2)

    fc_22pg = 1.0 / (2.0 * math.pi * r_drive * (c_gk + (1.0 + av_stage2) * (c_tube_gp + 22e-12)))
    fc_330pk = 1.0 / (2.0 * math.pi * r_plate_ac * 330e-12)
    _dot(f, p2.fx(math.log10(fc_22pg)), p2.fy(-3.01), 4.4, TEAL)
    _dot(f, p2.fx(math.log10(fc_330pk)), p2.fy(-3.01), 4.0, INDIGO)
    _halo_text(f, p2.fx(3.05), p2.fy(1.6), "0 pF (raw fizz)", ORANGE, 8.8, "middle", True)
    _halo_text(f, p2.fx(4.02), p2.fy(-5.8), f"330 pF P-K ({fc_330pk / 1e3:.1f} kHz)", INDIGO, 8.7, "middle", True)
    _halo_text(f, p2.fx(3.45), p2.fy(-11.8), f"22 pF P-G Miller ({fc_22pg / 1e3:.1f} kHz!)", TEAL, 8.9, "middle", True)
    _halo_text(f, p2.fx(2.60), p2.fy(-19.5), "180 pF P-G (violin sustain)", SLATE, 8.8, "start", True)

    f.save("tube-lab-cold-clipper-pre-eq", "")


def _draw_output_power_transformer_plot():
    """Lab 19: Real-World Output Transformer (OPT) Parasitics & Power Transformer (PT) VA / Current Spikes."""
    f = Figure(
        "Lab 19: Real Output Transformer bandwidth & Power Transformer VA/current spikes",
        "Real output transformer Bode response showing primary inductance bass roll-off and leakage inductance treble roll-off on the left, and power transformer capacitor-input RMS current spikes versus choke-input current on the right.",
        384,
    )
    f.text(26, 56, "Real iron adds bass (L_pri) & treble (L_leak) limits on OPTs — and sharp peak current spikes (1.6× VA!) on Power Transformers!",
           MUTED, 12.0, "start")

    # Left panel: Real OPT Steinmetz equivalent circuit (EL34 UL/triode drive rp = 2.5 kOhm, reflected Zp = 5.2 kOhm)
    rp_tube = 2.5e3
    zp_load = 5.2e3

    def opt_gain_db(freq, l_pri, k_coup, c_w, r_pri=120.0, r_sec_ref=120.0):
        l_leak = max(1e-6, (1.0 - k_coup * k_coup) * l_pri)
        w = 2.0 * math.pi * freq
        z_load = complex(zp_load + r_sec_ref, 0.0)
        y_b = (1.0 / z_load) + complex(0.0, w * c_w)
        z_b = 1.0 / y_b
        z_branch = complex(0.0, w * l_leak) + z_b
        y_a = (1.0 / complex(0.0, w * l_pri)) + (1.0 / z_branch)
        z_a = 1.0 / y_a
        v_a = z_a / (complex(rp_tube + r_pri, 0.0) + z_a)
        v_b = v_a * (z_b / z_branch)
        v_out = v_b * (zp_load / (zp_load + r_sec_ref))
        return abs(v_out)

    def opt_curve_norm(l_pri, k_coup, c_w, r_pri=120.0):
        ref = opt_gain_db(1000.0, l_pri, k_coup, c_w, r_pri)
        pts = []
        for i in range(161):
            lf = 1.0 + 4.3 * i / 160.0  # 10 Hz .. 200 kHz
            db = 20.0 * math.log10(max(1e-6, opt_gain_db(10.0 ** lf, l_pri, k_coup, c_w, r_pri) / ref))
            pts.append((lf, max(-24.0, db)))
        return pts

    p1 = _Panel(
        f, (58, 108, 392, 316), (1.0, 5.3), (-22.0, 4.0),
        [1, 2, 3, 4, 5], [-20, -15, -10, -5, 0],
        "1. Real Output Transformer Bandwidth (10 Hz – 200 kHz)",
        "1=10 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 5=100 kHz",
        "log10(Frequency in Hz)  ·  Relative Level (dB)",
    )
    p1.shade_x(1.30, 4.30, TINT_TEAL, "20 Hz – 20 kHz Audio", 0.91, TEAL, 8.8)
    p1.draw_grid()

    # -3 dB dashed guide
    y_3db = p1.fy(-3.0)
    f.line(p1.x0, y_3db, p1.x1, y_3db, GRID, 1.4, "4 3")

    hifi_pts = opt_curve_norm(20.0, 0.9997, 220e-12, 110.0)
    guit_pts = opt_curve_norm(5.0, 0.9940, 450e-12, 180.0)
    leak_pts = opt_curve_norm(15.0, 0.9900, 600e-12, 220.0)

    p1.curve(leak_pts, ORANGE, 2.3, "6 4")
    p1.curve(guit_pts, INDIGO, 2.5)
    p1.curve(hifi_pts, TEAL, 3.0)

    _halo_text(f, p1.fx(4.78), p1.fy(-1.0), "HiFi Interleaved", TEAL, 8.9, "middle", True)
    _halo_text(f, p1.fx(4.78), p1.fy(-3.4), "(20 H, k=0.9997)", TEAL, 8.2, "middle", False)
    _halo_text(f, p1.fx(1.35), p1.fy(-8.5), "Guitar 5 H", INDIGO, 8.8, "start", True)
    _halo_text(f, p1.fx(3.98), p1.fy(-13.5), "Un-interleaved", ORANGE, 8.8, "end", True)
    _halo_text(f, p1.fx(3.98), p1.fy(-15.9), "(k=0.990 choke!)", ORANGE, 8.2, "end", False)

    # Right panel: Power Transformer secondary winding current waveform (Cap-Input narrow gulp vs Choke-Input)
    # 60 Hz full-wave bridge/CT delivering I_DC = 150 mA into B+
    p2 = _Panel(
        f, (452, 108, 774, 266), (0.0, 16.67), (-720.0, 720.0),
        [0, 4.17, 8.33, 12.5, 16.67], [-600, -300, 0, 300, 600],
        "2. Power Transformer Secondary Current (I_DC = 150 mA)",
        "One 60 Hz mains cycle (16.67 ms) · Narrow spikes heat copper!",
        "Time (ms)  ·  HV Secondary Winding Current (mA)",
    )
    p2.draw_grid()
    f.line(p2.x0, p2.fy(0.0), p2.x1, p2.fy(0.0), SLATE, 1.2)

    # Simulate realistic steady-state cap-input full-wave secondary current (C1 = 47 uF, R_tot = 95 Ohm, Vpk = 396 V, I_dc = 150 mA)
    dt = 16.67e-3 / 240.0
    v_cap = 352.0
    r_ser = 95.0
    c_res = 47e-6
    i_load = 0.150
    for _ in range(12):  # settle steady state
        for k in range(240):
            t = k * dt
            v_ac = 396.0 * math.sin(2.0 * math.pi * 60.0 * t)
            v_abs = abs(v_ac)
            i_ch = max(0.0, (v_abs - 1.4 - v_cap) / r_ser)
            v_cap += (i_ch - i_load) * dt / c_res

    cap_pts = []
    choke_pts = []
    i_sq_sum = 0.0
    for k in range(241):
        t_ms = 16.67 * k / 240.0
        t = t_ms * 1e-3
        s_val = math.sin(2.0 * math.pi * 60.0 * t)
        v_ac = 396.0 * s_val
        v_abs = abs(v_ac)
        i_ch = max(0.0, (v_abs - 1.4 - v_cap) / r_ser)
        if k < 240:
            v_cap += (i_ch - i_load) * dt / c_res
            i_sq_sum += i_ch * i_ch
        i_signed_ma = (1.0 if s_val >= 0 else -1.0) * i_ch * 1000.0
        cap_pts.append((t_ms, i_signed_ma))
        # Choke-input draws nearly constant +-150 mA square wave (slightly rounded at zero crossings)
        choke_ma = 150.0 * math.tanh(12.0 * s_val)
        choke_pts.append((t_ms, choke_ma))

    i_rms_ma = math.sqrt(i_sq_sum / 240.0) * 1000.0
    i_peak_ma = max(abs(y) for _, y in cap_pts)
    ratio = i_rms_ma / 150.0

    p2.curve(choke_pts, TEAL, 2.5, "6 3")
    p2.curve(cap_pts, ORANGE, 2.8)

    _halo_text(f, p2.fx(4.8), p2.fy(560.0), f"Cap-Input Peak (~{i_peak_ma:.0f} mA!)", ORANGE, 8.7, "start", True)
    _halo_text(f, p2.fx(4.8), p2.fy(425.0), f"I_rms = {i_rms_ma:.0f} mA ({ratio:.2f}× I_DC!)", ORANGE, 8.5, "start", True)
    _halo_text(f, p2.fx(12.2), p2.fy(230.0), "Choke-Input (±150 mA, 1.0×)", TEAL, 8.5, "middle", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "30 W EL34 Amp Power Transformer Budget:", ORANGE, 9.7, "middle", bold=True)
    f.text(613, 350, "HV (125 VA) + 6.3 V Heaters (26 VA) + 5 V (10 VA) + 20% ≈ 195 VA!", INK, 9.0, "middle", bold=True)

    f.save("tube-lab-output-power-transformer", "")


def draw():
    _draw_self_bias_plot()
    _draw_push_pull_plot()
    _draw_transformer_plot()
    _draw_overdrive_tone_plot()
    _draw_coupling_bandwidth_plot()
    _draw_nfb_damping_plot()
    _draw_phase_splitter_plot()
    _draw_power_supply_plot()
    _draw_volume_bright_plot()
    _draw_soa_dissipation_plot()
    _draw_riaa_phono_plot()
    _draw_realtime_tran_plot()
    _draw_newton_koren_plot()
    _draw_blocking_distortion_plot()
    _draw_aliasing_oversampling_plot()
    _draw_schur_mna_plot()
    _draw_ultralinear_srpp_plot()
    _draw_cold_clipper_pre_eq_plot()
    _draw_output_power_transformer_plot()


if __name__ == "__main__":
    draw()
