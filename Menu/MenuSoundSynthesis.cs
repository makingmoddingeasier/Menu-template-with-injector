using System;

namespace FMenuTemplate.Menu
{
    // Original, generated UI sounds: no external recordings or audio assets.
    public static class MenuSoundSynthesis
    {
        public const int SampleRate = 44100;

        public static float[] Generate(MenuSoundStyle style, MenuSoundKind kind)
        {
            if ((int)style < 0 || (int)style > 2) throw new ArgumentOutOfRangeException(nameof(style));
            if ((int)kind < 0 || (int)kind > 4) throw new ArgumentOutOfRangeException(nameof(kind));
            double duration = kind == MenuSoundKind.Error ? 0.105 : kind == MenuSoundKind.Click ? 0.045 : 0.075;
            if (style != MenuSoundStyle.Click) duration += 0.02;
            var samples = new float[(int)(SampleRate * duration)];
            double frequency = kind == MenuSoundKind.Navigate ? 720 : kind == MenuSoundKind.ToggleOn ? 1120
                : kind == MenuSoundKind.ToggleOff ? 640 : kind == MenuSoundKind.Error ? 280 : 920;
            var noise = new Random(410 + (int)style * 7 + (int)kind);
            for (int i = 0; i < samples.Length; i++)
            {
                double t = i / (double)SampleRate;
                double attack = Math.Min(1, t / 0.0015);
                double tail = Math.Min(1, (samples.Length - 1 - i) / (SampleRate * 0.006));
                double value;
                if (style == MenuSoundStyle.Soft)
                {
                    double phase = 2 * Math.PI * frequency * 0.55 * t;
                    value = 0.55 * (Math.Sin(phase) + 0.12 * Math.Sin(phase * 2)) * Math.Exp(-t / 0.022);
                }
                else if (style == MenuSoundStyle.Digital)
                {
                    double second = kind == MenuSoundKind.ToggleOn ? 1.25 : kind == MenuSoundKind.ToggleOff ? 0.8 : 1;
                    double phase = 2 * Math.PI * frequency * 1.35 * (t < 0.035 ? t : 0.035 + (t - 0.035) * second);
                    value = (0.48 * Math.Sin(phase) + 0.08 * Math.Sin(phase * 2)) * Math.Exp(-t / 0.028);
                }
                else
                {
                    value = 0.55 * Math.Sin(2 * Math.PI * frequency * t) * Math.Exp(-t / 0.012)
                        + (noise.NextDouble() - 0.5) * 0.13 * Math.Exp(-t / 0.003);
                }
                value *= attack * tail;
                samples[i] = (float)Math.Max(-0.75, Math.Min(0.75, value));
            }
            return samples;
        }
    }
}
