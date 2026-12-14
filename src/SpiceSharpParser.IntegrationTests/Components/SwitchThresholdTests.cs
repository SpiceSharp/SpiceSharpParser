using System;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.Components
{
    public class SwitchThresholdTests : BaseTests
    {
        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 0)]
        [InlineData(-1, 1)]
        [InlineData(0, 0)]
        public void VoltageAndCurrentSwitchesFollowOnAndOffThresholds(int on, int off)
        {
            var model = GetSpiceSharpModel(
                "Switch resistance across both thresholds",
                "V1 a 0 1",
                "V2 b 0 1",
                "Vctrl ctrl 0 0",
                // A 1 ohm load gives Vsense the same control current as the control voltage.
                "Rctrl ctrl sense 1",
                "Vsense sense 0 0",
                "S1 a 0 ctrl 0 vsw",
                "W1 b 0 Vsense isw",
                $".MODEL vsw VSWITCH(RON=10 ROFF=1MEG VON={on} VOFF={off})",
                $".MODEL isw ISWITCH(RON=10 ROFF=1MEG ION={on} IOFF={off})",
                ".DC Vctrl -1.5 1.5 0.125",
                ".PRINT DC I(V1) I(V2)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            var rows = Assert.Single(model.Prints).Rows;
            Assert.Equal(25, rows.Count);
            foreach (var row in rows)
            {
                double control = row.Columns[0];
                // The log10 conductance moves smoothly from -6 (1 MOhm) to -1 (10 Ohm).
                double t = on == off
                    ? (control >= on ? 1 : 0)
                    : Math.Clamp((control - off) / (on - off), 0, 1);
                double expected = -Math.Pow(10, -6 + 5 * t * t * (3 - 2 * t));
                Assert.Equal(expected, row.Columns[1], 12);
                Assert.Equal(expected, row.Columns[2], 12);
            }
        }
    }
}
