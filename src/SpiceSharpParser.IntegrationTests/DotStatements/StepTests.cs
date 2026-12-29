using System;
using System.Collections.Generic;
using System.Linq;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.Common;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class StepTests : BaseTests
    {
        [Theory]
        [InlineData("LIST 1 2", 2)]
        [InlineData("1 2 1", 2)]
        [InlineData("LIN 1 2 1", 2)]
        [InlineData("DEC 1 10 1", 10)]
        [InlineData("OCT 1 2 1", 2)]
        public void StepParamLeavesSameNamedVoltageSourceUnchanged(string sweep, double lastValue)
        {
            var model = GetSpiceSharpModel(
                "Parameter and voltage source named V1",
                "V1 in 0 5",
                "R1 in 0 {V1*1k}",
                ".STEP PARAM V1 " + sweep,
                ".OP",
                ".PRINT OP V(in) I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            var first = Assert.Single(model.Prints[0].Rows);
            var last = Assert.Single(model.Prints[1].Rows);
            Assert.Equal(5, first.Columns[0], 12);
            Assert.Equal(5, last.Columns[0], 12);
            Assert.Equal(-0.005, first.Columns[1], 12);
            Assert.Equal(-0.005 / lastValue, last.Columns[1], 12);
        }

        [Fact]
        public void StepParamLeavesSameNamedCurrentSourceUnchanged()
        {
            var model = GetSpiceSharpModel(
                "Parameter and current source named I1",
                "I1 0 in 5m",
                "R1 in 0 {I1*1k}",
                ".step param I1 list 1 2",
                ".OP",
                ".SAVE V(in)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var voltages = RunSimulationsAndReturnExports(model);

            Assert.Equal(2, voltages.Count);
            Assert.Equal(5, (double)voltages[0], 12);
            Assert.Equal(10, (double)voltages[1], 12);
        }

        [Fact]
        public void StepParamSetsTransientStopTimeForEachRun()
        {
            var model = GetSpiceSharpModel(
                "Step - transient stop time",
                "V1 in 0 1",
                "R1 in 0 1k",
                ".PARAM tfin=3m",
                ".STEP PARAM tfin LIST 1m 2m",
                ".TRAN 1u {tfin}",
                ".PRINT TRAN V(in)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            Assert.Equal(1e-3, model.Prints[0].Rows.Last().Columns[0], 12);
            Assert.Equal(2e-3, model.Prints[1].Rows.Last().Columns[0], 12);
        }

        [Fact]
        public void SteppedGearTimeSettingsAreAvailableBeforeExecution()
        {
            var model = GetSpiceSharpModel(
                "Step - transient parameters at construction",
                "V1 in 0 1",
                "R1 in 0 1k",
                ".OPTIONS METHOD=GEAR",
                ".STEP PARAM scale LIST 1 2",
                ".TRAN {scale*1u} {scale*1m} {scale*100u} {scale*10u} UIC",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            Assert.Equal(2, model.Simulations.Count);
            for (int i = 0; i < model.Simulations.Count; i++)
            {
                var tran = Assert.IsType<TransientWithEvents>(model.Simulations[i]);
                var time = Assert.IsType<Gear>(tran.TimeParameters);
                int scale = i + 1;
                Assert.Equal(scale * 1e-6, time.InitialStep, 12);
                Assert.Equal(scale * 1e-3, time.StopTime, 12);
                Assert.Equal(scale * 1e-4, time.StartTime, 12);
                Assert.Equal(scale * 1e-5, time.MaxStep, 12);
                Assert.True(time.UseIc);
            }
        }

        [Fact]
        public void InvalidSteppedAnalysisReturnsReaderDiagnostic()
        {
            var result = SpiceCompiler.CompileText(
                "Invalid stepped transient\nV1 in 0 1\nR1 in 0 1k\n.STEP PARAM n LIST 1 2\n.TRAN 1u\n.END");

            Assert.False(result.Success);
            Assert.Contains(result.Diagnostics, d => d.Message.Contains("Maximum time expected"));
        }

        [Fact]
        public void StepParamSetsAcStopFrequencyWithoutParameterDeclaration()
        {
            var model = GetSpiceSharpModel(
                "Step - AC stop frequency",
                "V1 in 0 AC 1",
                "R1 in 0 1k",
                ".STEP PARAM fend LIST 1k 2k",
                ".AC LIN 3 10 {fend}",
                ".PRINT AC VM(in)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            Assert.Equal(1000, model.Prints[0].Rows.Last().Columns[0], 12);
            Assert.Equal(2000, model.Prints[1].Rows.Last().Columns[0], 12);
        }

        [Fact]
        public void NoiseSweepUsesEachParameterAndTemperatureCombination()
        {
            var model = GetSpiceSharpModel(
                "Step - noise frequencies and point counts",
                "V1 in 0 AC 1",
                "R1 in out 1k",
                "C1 out 0 1u",
                ".STEP PARAM n LIST 2 3",
                ".STEP TEMP LIST 10 20",
                ".PARAM fend={100*n+TEMP}",
                ".NOISE V(out) V1 LIN {n} {TEMP} {fend}",
                ".PRINT NOISE",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(new[] { 2, 2, 3, 3 }, model.Prints.Select(p => p.Rows.Count));
            Assert.Equal(new[] { 10.0, 20.0, 10.0, 20.0 }, model.Prints.Select(p => p.Rows.First().Columns[0]));
            Assert.Equal(new[] { 210.0, 220.0, 310.0, 320.0 }, model.Prints.Select(p => p.Rows.Last().Columns[0]));
        }

        [Fact]
        public void DcLimitsUseSteppedTemperatureWithoutOtherParameters()
        {
            var model = GetSpiceSharpModel(
                "Step - DC limits from temperature",
                "V1 in 0 0",
                "R1 in 0 1k",
                ".STEP TEMP LIST 10 20",
                ".DC V1 0 {TEMP} 10",
                ".PRINT DC V(in)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(new[] { 10.0, 20.0 }, model.Prints.Select(p => p.Rows.Last().Columns[0]));
        }

        [Fact]
        public void StepWithoutDeclaration()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1 100",
                "R1 1 0 {R}",
                ".OP",
                ".SAVE i(R1)",
                ".PARAM S=3",
                ".PARAM R={table(N, 1, 10, 2, 20, 3, 30)}",
                ".STEP PARAM N LIST 1 2 {S}",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(3, model.Exports.Count);
            Assert.Equal(3, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.Equal(-100 / (10.00 * (i + 1)), exports[i]);
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ParamList()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1 100",
                "R1 1 0 {R}",
                ".OP",
                ".SAVE i(R1)",
                ".PARAM N=0",
                ".PARAM R={table(N, 1, 10, 2, 20, 3, 30)}",
                ".STEP PARAM N LIST 1 2 3",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(3, model.Exports.Count);
            Assert.Equal(3, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.Equal(-100 / (10.00 * (i + 1)), exports[i]);
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ParamDependencyList()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1 100",
                "R1 1 0 {R}",
                ".OP",
                ".SAVE i(R1)",
                ".PARAM N=0",
                ".PARAM M={N+0*10}",
                ".PARAM S={M+0*100}",
                ".PARAM R={table(S, 1, 10, 2, 20, 3, 30)}",
                ".STEP PARAM N LIST 1 2 3",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(3, model.Exports.Count);
            Assert.Equal(3, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.Equal(-100 / (10.00 * (i + 1)), exports[i]);
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ParamListWithTableInterpolation()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1 100",
                "R1 1 0 {R}",
                ".OP",
                ".SAVE i(R1)",
                ".PARAM N=0",
                ".PARAM R={table(N, 1, 10, 3, 30)}",
                ".STEP PARAM N LIST 1 2 3",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(3, model.Exports.Count);
            Assert.Equal(3, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.Equal(-100 / (10.00 * (i + 1)), exports[i]);
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ParamLin()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1 100",
                "R1 1 0 {R}",
                ".OP",
                ".SAVE i(R1)",
                ".PARAM N=0",
                ".PARAM R={table(N, 1, 10, 2, 20, 3, 30, 4, 40)}",
                ".STEP PARAM N 1 4 1",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(4, model.Exports.Count);
            Assert.Equal(4, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.Equal(-100 / (10.00 * (i + 1)), exports[i]);
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void StepParamSubcktGlobal()
        {
            var model = GetSpiceSharpModel(
                "Step - Subcircuit + STEP",
                "V1 IN 0 4.0",
                "X1 IN OUT twoResistors R1=1 R2=2",
                "RX OUT 0 1",
                ".SUBCKT twoResistors input output params: R1=10 R2=10",
                "R1 input 1 {X*R1}",
                "R2 1 output {R2}",
                ".ENDS twoResistors",
                ".OP",
                ".SAVE V(OUT)",
                ".STEP PARAM X LIST 1 5",
                ".MEAS OP meas_v MAX V(OUT)",
                ".END");

            Assert.Equal(2, model.Exports.Count);
            Assert.Equal(2, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            // Get references
            double[] references = { 1.0, 0.5 };

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol((double)exports[i], references[i]));
            }
            AssertMeasurement(model, "meas_v", (double)exports[0]);
        }

        [Fact]
        public void StepParamPreservesSubcircuitDefaultsAndInstanceOverrides()
        {
            var model = GetSpiceSharpModel(
                "Step - global and local divider resistances",
                ".PARAM bottom=4k",
                ".SUBCKT divider P TAP N PARAMS: top=1k bottom=1k",
                "R1 P TAP {top}",
                "R2 TAP N {bottom}",
                ".ENDS divider",
                "V1 IN 0 6",
                "X1 IN A 0 divider",
                "X2 IN B 0 divider bottom=2k",
                "X3 IN C 0 divider bottom={bottom}",
                ".STEP PARAM BOTTOM LIST 3k 5k",
                ".OP",
                ".PRINT OP V(A) V(B) V(C)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            var first = Assert.Single(model.Prints[0].Rows);
            var last = Assert.Single(model.Prints[1].Rows);
            Assert.Equal(3, first.Columns[0], 12);
            Assert.Equal(3, last.Columns[0], 12);
            Assert.Equal(4, first.Columns[1], 12);
            Assert.Equal(4, last.Columns[1], 12);
            Assert.Equal(4.5, first.Columns[2], 12);
            Assert.Equal(5, last.Columns[2], 12);
        }

        [Fact]
        public void StepParamRespectsLocalParameterInheritedByNestedBehavioralSource()
        {
            var model = GetSpiceSharpModel(
                "Step - behavioral source inherits the nearest gain",
                ".PARAM gain=5",
                ".SUBCKT amplifier in out",
                "B1 out 0 V={gain*V(in)}",
                ".ENDS amplifier",
                ".SUBCKT fixedGain in out",
                ".PARAM gain=3",
                "X1 in out amplifier",
                ".ENDS fixedGain",
                "V1 in 0 1",
                "X1 in a fixedGain",
                "X2 in b amplifier",
                "R1 a 0 1k",
                "R2 b 0 1k",
                ".STEP PARAM gain LIST 1 2",
                ".OP",
                ".PRINT OP V(a) V(b)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            var first = Assert.Single(model.Prints[0].Rows);
            var last = Assert.Single(model.Prints[1].Rows);
            Assert.Equal(3, first.Columns[0], 12);
            Assert.Equal(3, last.Columns[0], 12);
            Assert.Equal(1, first.Columns[1], 12);
            Assert.Equal(2, last.Columns[1], 12);
        }

        [Fact]
        public void StepParamPropagatesThroughNestedSameNameSubcircuitWrappers()
        {
            var model = GetSpiceSharpModel(
                "Step - nested wrapper forwards swept parameter by same name",
                ".PARAM scale=1",
                ".SUBCKT inner in out PARAMS: gain=10 res=1k",
                "B1 out 0 V={gain*V(in)}",
                "R1 out 0 {res}",
                ".ENDS inner",
                ".SUBCKT wrapper in out PARAMS: gain=5 res=2k",
                "X1 in out inner gain={gain} res={res}",
                ".ENDS wrapper",
                "V1 in 0 1",
                "X1 in a wrapper gain={scale} res={scale*1k}",
                "X2 in b wrapper gain={2*scale} res={2*scale*1k}",
                ".STEP PARAM scale LIST 2 4",
                ".OP",
                ".PRINT OP V(a) V(b) I(X1.X1.R1) I(X2.X1.R1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            var first = Assert.Single(model.Prints[0].Rows);
            var last = Assert.Single(model.Prints[1].Rows);
            Assert.Equal(2, first.Columns[0], 12);
            Assert.Equal(4, last.Columns[0], 12);
            Assert.Equal(4, first.Columns[1], 12);
            Assert.Equal(8, last.Columns[1], 12);
            Assert.Equal(0.001, first.Columns[2], 12);
            Assert.Equal(0.001, last.Columns[2], 12);
            Assert.Equal(0.001, first.Columns[3], 12);
            Assert.Equal(0.001, last.Columns[3], 12);
        }

        [Fact]
        public void SameNameOverrideExpressionsEvaluateInCallerScopeAcrossSteps()
        {
            var model = GetSpiceSharpModel(
                "Step - same-name expressions and caller-scope isolation",
                ".PARAM gain=3 k=2 a=10 b=30",
                ".SUBCKT inner in out PARAMS: gain=10",
                "B1 out 0 V={gain*V(in)}",
                ".ENDS inner",
                ".SUBCKT wrapper in out PARAMS: gain=5",
                "X1 in out inner gain={gain}",
                ".ENDS wrapper",
                ".SUBCKT shadowed p n PARAMS: R=1k",
                ".PARAM k=100",
                "R1 p n {R}",
                ".ENDS shadowed",
                ".SUBCKT swap p mid n PARAMS: a=1 b=2",
                "R1 p mid {a}",
                "R2 mid n {b}",
                ".ENDS swap",
                "V1 in 0 1",
                "X1 in out1 wrapper gain={gain*2}",
                "X2 in out2 wrapper",
                "R1 out1 0 1k",
                "R2 out2 0 1k",
                "V2 ps 0 10",
                "X3 ps 0 shadowed R={1k*k}",
                "V3 pw 0 40",
                "X4 pw mid 0 swap a={b} b={a}",
                ".STEP PARAM gain LIST 3 5",
                ".OP",
                ".PRINT OP V(out1) V(out2) I(V2) V(mid)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            var first = Assert.Single(model.Prints[0].Rows);
            var last = Assert.Single(model.Prints[1].Rows);
            Assert.Equal(6, first.Columns[0], 12);
            Assert.Equal(10, last.Columns[0], 12);
            Assert.Equal(5, first.Columns[1], 12);
            Assert.Equal(5, last.Columns[1], 12);
            Assert.Equal(-0.005, first.Columns[2], 12);
            Assert.Equal(-0.005, last.Columns[2], 12);
            Assert.Equal(10, first.Columns[3], 12);
            Assert.Equal(10, last.Columns[3], 12);
        }

        [Fact]
        public void InheritedScopedOverrideDoesNotDoubleEvaluateInGrandchildSubcircuit()
        {
            var model = GetSpiceSharpModel(
                "Inherited scoped parameter stays bound to original caller",
                ".PARAM R=100",
                ".SUBCKT leaf p n",
                "R1 p n {R}",
                ".ENDS leaf",
                ".SUBCKT outer p n PARAMS: R=1k",
                "X1 p n leaf",
                ".ENDS outer",
                "V1 p 0 10",
                "X1 p 0 outer R={R*2}",
                ".STEP PARAM R LIST 100 250",
                ".OP",
                ".PRINT OP I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            Assert.Equal(-0.05, Assert.Single(model.Prints[0].Rows).Columns[0], 12);
            Assert.Equal(-0.02, Assert.Single(model.Prints[1].Rows).Columns[0], 12);
        }

        [Fact]
        public void CircularParametersReportValidationErrorInsteadOfStackOverflow()
        {
            var result = SpiceCompiler.CompileText(
                string.Join(
                    Environment.NewLine,
                    "Circular parameters",
                    ".PARAM a={b}",
                    ".PARAM b={a}",
                    "V1 p 0 10",
                    "R1 p 0 {a}",
                    ".OP",
                    ".END"));

            Assert.False(result.Success);
            Assert.Contains(result.Diagnostics, d => d.Message.Contains("Circular parameter reference"));
        }

        [Fact]
        public void StepParamSubcktParam()
        {
            var model = GetSpiceSharpModel(
                "Step - Subcircuit + STEP",
                "V1 IN 0 4.0",
                "X1 IN OUT twoResistors R1={X} R2=2",
                "RX OUT 0 1",
                ".SUBCKT twoResistors input output params: R1=10 R2=10",
                "R1 input 1 {R1}",
                "R2 1 output {R2}",
                ".ENDS twoResistors",
                ".OP",
                ".SAVE V(OUT)",
                ".STEP PARAM X LIST 1 5",
                ".MEAS OP meas_v MAX V(OUT)",
                ".END");

            Assert.Equal(2, model.Exports.Count);
            Assert.Equal(2, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            // Get references
            double[] references = { 1.0, 0.5 };

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol((double)exports[i], references[i]));
            }
            AssertMeasurement(model, "meas_v", (double)exports[0]);
        }

        [Fact]
        public void StepParamSubcktParamComplex()
        {
            var model = GetSpiceSharpModel(
                "Step - Subcircuit + STEP",
                "V1 IN 0 4.0",
                "X1 IN OUT twoResistors R1={X} R2=2",
                "RX OUT 0 1",
                ".SUBCKT twoResistors input output params: R1=10 R2=10",
                "X1 input 1 resistor R={R1+0}",
                "X2 1 output resistor R={R2}",
                ".ENDS twoResistors",
                ".SUBCKT resistor input output params: R=1000",
                "R1 input output {R+0}",
                ".ENDS resistor",
                ".OP",
                ".SAVE V(OUT)",
                ".STEP PARAM X LIST 1 5",
                ".MEAS OP meas_v MAX V(OUT)",
                ".END");

            Assert.Equal(2, model.Exports.Count);
            Assert.Equal(2, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            // Get references
            double[] references = { 1.0, 0.5 };

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol((double)exports[i], references[i]));
            }
            AssertMeasurement(model, "meas_v", (double)exports[0]);
        }

        [Fact]
        public void SourceDefaultLin()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1",
                "R1 1 0 100",
                ".OP",
                ".SAVE i(R1)",
                ".STEP V1 1 100 1",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(100, model.Exports.Count);
            Assert.Equal(100, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol(-1.0 * (i + 1) / 100.0, (double)exports[i]));
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void SourceLin()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1",
                "R1 1 0 100",
                ".OP",
                ".SAVE i(R1)",
                ".STEP LIN V1 1 100 1",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(100, model.Exports.Count);
            Assert.Equal(100, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol(-1.0 * (i + 1) / 100.0, (double)exports[i]));
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void SourceList()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1",
                "R1 1 0 100",
                ".OP",
                ".SAVE i(R1)",
                ".STEP V1 LIST 1 2 3 4",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(4, model.Exports.Count);
            Assert.Equal(4, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            for (var i = 0; i < exports.Count; i++)
            {
                Assert.True(EqualsWithTol(-1.0 * (i + 1) / 100.0, (double)exports[i]));
            }
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void SourceDec()
        {
            var model = GetSpiceSharpModel(
                "Step - Test circuit",
                "V1 0 1",
                "R1 1 0 100",
                ".OP",
                ".SAVE i(R1)",
                ".STEP DEC V1 1 100 1",
                ".MEAS OP meas_i MAX i(R1)",
                ".END");

            Assert.Equal(3, model.Exports.Count);
            Assert.Equal(3, model.Simulations.Count);

            var exports = RunSimulationsAndReturnExports(model);

            Assert.True(EqualsWithTol(-1 / 100.0, (double)exports[0]));
            Assert.True(EqualsWithTol(-10.000000000000002 / 100.0, (double)exports[1]));
            Assert.True(EqualsWithTol(-100.00000000000004 / 100.0, (double)exports[2]));
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ModelList()
        {
            var model = GetSpiceSharpModel(
                "Step - Diode circuit",
                "D1 OUT 0 1N914",
                "R1 OUT 1 100",
                "V1 1 0 -1",
                ".model 1N914 D(Is=2.52e-9 N=1.752 Cjo=4e-12 M=0.4 tt=20e-9)",
                ".OP",
                ".SAVE i(V1)",
                ".STEP D 1N914(N) LIST 1.752 1.234 1.2 1.0 0.1",
                ".MEAS OP meas_i MAX i(V1)",
                ".END");

            Assert.Equal(5, model.Exports.Count);
            Assert.Equal(5, model.Simulations.Count);
            var exports = RunSimulationsAndReturnExports(model);

            // values not verified with other simulators
            Assert.True(EqualsWithTol(2.52068480498246E-09, (double)exports[0]));
            Assert.True(EqualsWithTol(2.52088986490984E-09, (double)exports[1]));
            Assert.True(EqualsWithTol(2.52089871893846E-09, (double)exports[2]));
            Assert.True(EqualsWithTol(2.5209413879318E-09, (double)exports[3]));
            Assert.True(EqualsWithTol(2.520999941788E-09, (double)exports[4]));
            AssertMeasurement(model, "meas_i", (double)exports[0]);
        }

        [Fact]
        public void ModelLinCount()
        {
            var model = GetSpiceSharpModel(
                "Step - Diode circuit",
                "D1 OUT 0 1N914",
                "R1 OUT 1 100",
                "V1 1 0 -1",
                ".model 1N914 D(Is=2.52e-9 N=1.752 Cjo=4e-12 M=0.4 tt=20e-9)",
                ".OP",
                ".SAVE i(V1)",
                ".STEP D 1N914(N) 5 10 0.5",
                ".END");

            Assert.Equal(11, model.Exports.Count);
            Assert.Equal(11, model.Simulations.Count);
        }

        [Fact]
        public void TempLinCount()
        {
            var model = GetSpiceSharpModel(
                "Step - Diode circuit",
                "D1 OUT 0 1N914",
                "R1 OUT 1 100",
                "V1 1 0 -1",
                ".model 1N914 D(Is=2.52e-9 N=1.752 Cjo=4e-12 M=0.4 tt=20e-9)",
                ".OP",
                ".SAVE i(V1)",
                ".STEP TEMP 50 100 0.5",
                ".END");

            Assert.Equal(101, model.Exports.Count);
            Assert.Equal(101, model.Simulations.Count);
        }

        [Fact]
        public void StepParamWorksInBehavioralVoltageSource()
        {
            var model = GetSpiceSharpModel(
                "Step - behavioral voltage source",
                "V1 in 0 1",
                "B1 out 0 V={R*V(in)}",
                "R1 out 0 1k",
                ".PARAM R=5",
                ".STEP PARAM R LIST 1 2",
                ".OP",
                ".SAVE V(out)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var exports = RunSimulationsAndReturnExports(model);

            Assert.Equal(1, (double)exports[0], 12);
            Assert.Equal(2, (double)exports[1], 12);
        }

        [Fact]
        public void StepParamWorksInBehavioralUserFunction()
        {
            var model = GetSpiceSharpModel(
                "Step - behavioral user function",
                "V1 in 0 1",
                "B1 out 0 V={gain(V(in))}",
                "R1 out 0 1k",
                ".PARAM R=5",
                ".FUNC gain(x) {x*R}",
                ".STEP PARAM R LIST 1 2",
                ".OP",
                ".SAVE V(out)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var exports = RunSimulationsAndReturnExports(model);

            Assert.Equal(1, (double)exports[0], 12);
            Assert.Equal(2, (double)exports[1], 12);
        }

        [Fact]
        public void StepParamWorksInSubcircuitBehavioralSource()
        {
            var model = GetSpiceSharpModel(
                "Step - subcircuit behavioral source",
                "V1 in 0 1",
                "X1 in out SUB",
                "R1 out 0 1k",
                ".SUBCKT SUB in out",
                "B1 out 0 V={R*V(in)}",
                ".ENDS",
                ".PARAM R=5",
                ".STEP PARAM R LIST 1 2",
                ".OP",
                ".SAVE V(out)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var exports = RunSimulationsAndReturnExports(model);

            Assert.Equal(1, (double)exports[0], 12);
            Assert.Equal(2, (double)exports[1], 12);
        }

        [Fact]
        public void StepParamWorksInBehavioralResistor()
        {
            var model = GetSpiceSharpModel(
                "Step - behavioral resistor",
                "V1 in 0 1",
                "R1 in 0 {R*max(V(in), 1e-3)}",
                ".PARAM R=5",
                ".STEP PARAM R LIST 1 2",
                ".OP",
                ".SAVE I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var exports = RunSimulationsAndReturnExports(model);

            Assert.Equal(-1.0, (double)exports[0], 12);
            Assert.Equal(-0.5, (double)exports[1], 12);
        }

        [Fact]
        public void StepParamWorksInBehavioralCapacitor()
        {
            var model = GetSpiceSharpModel(
                "Step - behavioral capacitor",
                "V1 in 0 1",
                "R1 in out 1k",
                "C1 out 0 {C*V(in)}",
                ".PARAM C=1u",
                ".STEP PARAM C LIST 1u 2u",
                ".IC V(out)=0",
                ".TRAN 1u 1m",
                ".SAVE V(out)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var results = RunSimulationsAndReturnExports(model);

            Assert.Equal(2, results.Count);
            var first = Assert.IsType<List<Tuple<double, double>>>(results[0]);
            var second = Assert.IsType<List<Tuple<double, double>>>(results[1]);
            Assert.Equal(1.0 - Math.Exp(-1.0), first.Last().Item2, 3);
            Assert.Equal(1.0 - Math.Exp(-0.5), second.Last().Item2, 3);
        }

        [Fact]
        public void StepParamWorksInSwitchMultiplicity()
        {
            var model = GetSpiceSharpModel(
                "Step - switch multiplicity",
                ".PARAM M=1",
                "V1 a 0 1",
                "Vctrl ctrl 0 2",
                "Rctrl ctrl sense 1k",
                "Vsense sense 0 0",
                "S1 a 0 ctrl 0 vsw M={M}",
                ".MODEL vsw VSWITCH(RON=10 ROFF=1k VON=1 VOFF=0)",
                ".STEP PARAM M LIST 2 4",
                ".OP",
                ".SAVE I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var exports = RunSimulationsAndReturnExports(model);

            Assert.Equal(-0.2, (double)exports[0], 12);
            Assert.Equal(-0.4, (double)exports[1], 12);
        }
    }
}
