using System;
using System.Runtime.CompilerServices;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Fused single-pass Norman Koren triode and pentode nonlinear equations and exact partial derivatives.
    /// Matches <c>KOREN_TRIODE</c> and <c>KOREN_PENTODE</c> in <c>standard-analog.lib</c> including
    /// C^1 overflow-safe softplus at <c>X = 30</c>, low-screen-voltage <c>VCT</c> rolloff, and <c>1T</c> leakage paths.
    /// </summary>
    internal static class KorenTubeMath
    {
        public const double LeakageConductance = 1e-12; // 1 TOhm inter-electrode DC connectivity
        private const double Log1pExpNeg30 = 9.357622968840175e-14; // ln(1 + exp(-30))

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Softplus30(double x, out double s, out double ds)
        {
            if (x >= 30.0)
            {
                s = x + Log1pExpNeg30;
                ds = 1.0;
            }
            else if (x <= -500.0)
            {
                s = 0.0;
                ds = 0.0;
            }
            else if (x <= -40.0)
            {
                double expX = Math.Exp(x);
                s = expX;
                ds = expX;
            }
            else
            {
                double expX = Math.Exp(x);
                s = expX < 1e-8 ? expX * (1.0 - (0.5 * expX)) : Math.Log(1.0 + expX);
                ds = expX / (1.0 + expX);
            }
        }

        public static void EvaluateTriode(
            double vgk,
            double vpk,
            KorenTriodeParameters p,
            out double ipTotal,
            out double igTotal,
            out double gm,
            out double gpTotal,
            out double ggTotal,
            out double ipEq,
            out double igEq)
        {
            double m = p.ParallelMultiplier;
            double gLeak = LeakageConductance * m;

            double igNl = 0.0;
            double ggNl = 0.0;
            if (vgk > 0.0)
            {
                double sg = Math.Sqrt(vgk);
                double ig1Scaled = m * p.Ig1;
                igNl = ig1Scaled * vgk * sg;
                ggNl = 1.5 * ig1Scaled * sg;
            }

            double ipNl = 0.0;
            gm = 0.0;
            double gpNl = 0.0;

            if (vpk > 0.0)
            {
                double kp = p.Kp;
                double ex = p.Ex;
                double vgShift = vgk + p.Vct;
                double denom = p.Kvb + (vpk * vpk);
                double r = 1.0 / Math.Sqrt(denom);
                double x = kp * ((1.0 / p.Mu) + (vgShift * r));

                Softplus30(x, out double s, out double ds);

                if (s > 0.0)
                {
                    double invKp = 1.0 / kp;
                    double vpkOverKp = vpk * invKp;
                    double e1 = vpkOverKp * s;
                    if (e1 > 0.0)
                    {
                        double pE1 = Math.Pow(e1, ex - 1.0);
                        double twoMOverKg1 = (2.0 * m) / p.Kg1;
                        ipNl = twoMOverKg1 * e1 * pE1;

                        double scale = twoMOverKg1 * ex * pE1;
                        double dxDvg = kp * r;
                        double dxDvp = -kp * vgShift * vpk * (r / denom);

                        double de1Dvg = vpkOverKp * ds * dxDvg;
                        double de1Dvp = (invKp * s) + (vpkOverKp * ds * dxDvp);

                        gm = scale * de1Dvg;
                        gpNl = scale * de1Dvp;
                    }
                }
            }

            ipTotal = ipNl + (gLeak * vpk);
            igTotal = igNl + (gLeak * vgk);
            gpTotal = gpNl + gLeak;
            ggTotal = ggNl + gLeak;
            ipEq = ipNl - (gm * vgk) - (gpNl * vpk);
            igEq = igNl - (ggNl * vgk);
        }

        public static void EvaluatePentode(
            double vg1k,
            double vg2k,
            double vpk,
            KorenPentodeParameters p,
            out double ipTotal,
            out double ig2Total,
            out double ig1Total,
            out double gm,
            out double gpg2,
            out double gpTotal,
            out double g2m,
            out double gg2Total,
            out double gg1Total,
            out double ipEq,
            out double ig2Eq,
            out double ig1Eq)
        {
            double m = p.ParallelMultiplier;
            double gLeak = LeakageConductance * m;

            double ig1Nl = 0.0;
            double gg1Nl = 0.0;
            if (vg1k > 0.0)
            {
                double s1 = Math.Sqrt(vg1k);
                double ig1Scaled = m * p.Ig1;
                ig1Nl = ig1Scaled * vg1k * s1;
                gg1Nl = 1.5 * ig1Scaled * s1;
            }

            double ipNl = 0.0;
            double ig2Nl = 0.0;
            gm = 0.0;
            gpg2 = 0.0;
            double gpNl = 0.0;
            g2m = 0.0;
            double gg2Nl = 0.0;

            if (vg2k > 0.0)
            {
                double kp = p.Kp;
                double invKp = 1.0 / kp;
                double ex = p.Ex;
                double kvb = p.Kvb;
                double vg2Sq = vg2k * vg2k;

                double u = 1.0 + vg2Sq;
                double ru = 1.0 / Math.Sqrt(u);

                double c = 1.0 + (kvb * kvb);
                double w = c + vg2Sq;
                double invW = 1.0 / w;

                double x = kp * ((1.0 / p.Mu) + (vg1k * ru) + (p.Vct * vg2k * invW));
                Softplus30(x, out double s, out double ds);

                if (s > 0.0)
                {
                    double vg2OverKp = vg2k * invKp;
                    double e1 = vg2OverKp * s;
                    if (e1 > 0.0)
                    {
                        double dxDvg1 = kp * ru;
                        double dxDvg2 = kp * ((-vg1k * vg2k * (ru / u)) + (p.Vct * (c - vg2Sq) * invW * invW));

                        double de1Dvg1 = vg2OverKp * ds * dxDvg1;
                        double de1Dvg2 = (invKp * s) + (vg2OverKp * ds * dxDvg2);

                        double pE1 = Math.Pow(e1, ex - 1.0);
                        double e1Pow = e1 * pE1;
                        double dE1Pow = ex * pE1;

                        double mOverKg2 = m / p.Kg2;
                        ig2Nl = mOverKg2 * e1Pow;
                        double sScale = mOverKg2 * dE1Pow;
                        g2m = sScale * de1Dvg1;
                        gg2Nl = sScale * de1Dvg2;

                        if (vpk > 0.0)
                        {
                            double invKvb = 1.0 / kvb;
                            double up = vpk * invKvb;
                            double atanP = Math.Atan(up);
                            double dAtanDvp = invKvb / (1.0 + (up * up));

                            double twoMOverKg1 = (2.0 * m) / p.Kg1;
                            ipNl = twoMOverKg1 * e1Pow * atanP;
                            double pScale = twoMOverKg1 * dE1Pow * atanP;
                            gm = pScale * de1Dvg1;
                            gpg2 = pScale * de1Dvg2;
                            gpNl = twoMOverKg1 * e1Pow * dAtanDvp;
                        }
                    }
                }
            }

            ipTotal = ipNl + (gLeak * vpk);
            ig2Total = ig2Nl + (gLeak * vg2k);
            ig1Total = ig1Nl + (gLeak * vg1k);

            gpTotal = gpNl + gLeak;
            gg2Total = gg2Nl + gLeak;
            gg1Total = gg1Nl + gLeak;

            ipEq = ipNl - (gm * vg1k) - (gpg2 * vg2k) - (gpNl * vpk);
            ig2Eq = ig2Nl - (g2m * vg1k) - (gg2Nl * vg2k);
            ig1Eq = ig1Nl - (gg1Nl * vg1k);
        }
    }
}
