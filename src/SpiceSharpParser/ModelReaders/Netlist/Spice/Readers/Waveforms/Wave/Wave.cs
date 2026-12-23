using System;
using System.Collections.Generic;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Waveforms.Wave
{
    /// <summary>
    /// Uniformly sampled audio waveform backed by O(1) sample-index linear interpolation
    /// without registering per-sample PWL breakpoints on the transient integration method.
    /// </summary>
    public class Wave : ParameterSet<IWaveformDescription>, IWaveformDescription
    {
        private readonly double[] _samples;

        public Wave(byte[] fileContent, int channel, double amplitude = 1.0)
        {
            FileContent = fileContent ?? throw new ArgumentNullException(nameof(fileContent));
            Channel = channel;
            Amplitude = amplitude;

            var reader = new WaveFileReader(fileContent);
            var result = reader.Read();
            if (result.ChannelData == null || channel < 0 || channel >= result.NumberOfChannels)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(channel),
                    $"Channel {channel} is out of range for WAV stream with {result.NumberOfChannels} channel(s).");
            }

            if (result.SampleRate <= 0)
            {
                throw new ArgumentException("WAV sample rate must be positive.", nameof(fileContent));
            }

            SampleRate = result.SampleRate;
            List<short> rawChannel = result.ChannelData[channel].Data;
            _samples = new double[rawChannel.Count];
            double scale = amplitude / short.MaxValue;
            for (int i = 0; i < _samples.Length; i++)
            {
                _samples[i] = rawChannel[i] * scale;
            }
        }

        public Wave(IReadOnlyList<double> samples, int sampleRate, double amplitude = 1.0)
        {
            if (samples == null)
            {
                throw new ArgumentNullException(nameof(samples));
            }

            if (sampleRate <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sampleRate), "Sample rate must be positive.");
            }

            Channel = 0;
            Amplitude = amplitude;
            SampleRate = sampleRate;
            _samples = new double[samples.Count];
            for (int i = 0; i < _samples.Length; i++)
            {
                _samples[i] = samples[i] * amplitude;
            }
        }

        public byte[] FileContent { get; }

        public int Channel { get; }

        public double Amplitude { get; }

        public int SampleRate { get; }

        public IReadOnlyList<double> Samples => _samples;

        public IWaveform Create(IBindingContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            context.TryGetState<IIntegrationMethod>(out var method);
            return new Instance(method, _samples, SampleRate);
        }

        private sealed class Instance : IWaveform
        {
            private readonly IIntegrationMethod _method;
            private readonly double[] _samples;
            private readonly double _sampleRate;

            public Instance(IIntegrationMethod method, double[] samples, int sampleRate)
            {
                _method = method;
                _samples = samples;
                _sampleRate = sampleRate;
                Value = samples.Length > 0 ? samples[0] : 0.0;
            }

            public double Value { get; private set; }

            public void Probe()
            {
                if (_method == null || _samples.Length == 0)
                {
                    return;
                }

                double position = _method.Time * _sampleRate;
                if (position <= 0.0)
                {
                    Value = _samples[0];
                    return;
                }

                int lastIndex = _samples.Length - 1;
                if (position >= lastIndex)
                {
                    Value = _samples[lastIndex];
                    return;
                }

                int index = (int)position;
                double fraction = position - index;
                double s0 = _samples[index];
                Value = s0 + ((_samples[index + 1] - s0) * fraction);
            }

            public void Accept()
            {
                // Intentionally does not register per-sample breakpoints so adaptive and
                // fixed-step transient solvers can advance without 48,000+ order-1 resets/sec.
            }
        }
    }
}
