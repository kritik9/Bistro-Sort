using System;
using System.Collections.Generic;
using UnityEngine;

namespace BistroSort.Audio
{
    public sealed class BistroAudio : MonoBehaviour
    {
        private const int SampleRate = 44100;

        public enum WaveType
        {
            Sine,
            Triangle,
            Sawtooth
        }

        private struct ToneSpec
        {
            public float StartFreq;
            public float EndFreq;
            public float Duration;
            public WaveType Wave;
            public float Volume;
            public float Delay;
        }

        private readonly List<AudioSource> _pool = new List<AudioSource>();
        private readonly Dictionary<string, AudioClip> _cache = new Dictionary<string, AudioClip>();
        private AudioSource _bgmSource;
        private bool _muted;

        public bool Muted => _muted;

        private void Awake()
        {
            for (int i = 0; i < 8; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                _pool.Add(src);
            }

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.playOnAwake = false;
            _bgmSource.loop = true;
            _bgmSource.spatialBlend = 0f;
            _bgmSource.volume = 0.24f;
            _bgmSource.clip = SynthesizeBistroBgm();
            _bgmSource.Play();
        }

        public bool ToggleMute()
        {
            _muted = !_muted;
            if (_bgmSource != null) _bgmSource.mute = _muted;
            return _muted;
        }

        public void SetMuted(bool muted)
        {
            _muted = muted;
            if (_bgmSource != null) _bgmSource.mute = _muted;
        }

        public void PlayPickup(int count = 1)
        {
            float baseFreq = 520f + count * 45f;
            PlayClip($"pickup_{count}", new[]
            {
                new ToneSpec { StartFreq = baseFreq, EndFreq = baseFreq * 1.28f, Duration = 0.085f, Wave = WaveType.Sine, Volume = 0.25f, Delay = 0f }
            });
        }

        public void PlaySelect()
        {
            PlayClip("select", new[]
            {
                new ToneSpec { StartFreq = 660f, EndFreq = 820f, Duration = 0.06f, Wave = WaveType.Sine, Volume = 0.16f, Delay = 0f }
            });
        }

        public void PlayDrop(int count = 1)
        {
            int n = Mathf.Min(Mathf.Max(1, count), 4);
            var tones = new ToneSpec[n];
            for (int i = 0; i < n; i++)
            {
                float f = 410f + i * 80f;
                tones[i] = new ToneSpec
                {
                    StartFreq = f,
                    EndFreq = f * 1.38f,
                    Duration = 0.08f,
                    Wave = WaveType.Triangle,
                    Volume = 0.28f,
                    Delay = i * 0.038f
                };
            }
            PlayClip($"drop_{n}", tones);
        }

        public void PlayInvalid()
        {
            PlayClip("invalid", new[]
            {
                new ToneSpec { StartFreq = 180f, EndFreq = 120f, Duration = 0.14f, Wave = WaveType.Sawtooth, Volume = 0.20f, Delay = 0f }
            });
        }

        public void PlayUndo()
        {
            PlayClip("undo", new[]
            {
                new ToneSpec { StartFreq = 520f, EndFreq = 350f, Duration = 0.09f, Wave = WaveType.Triangle, Volume = 0.18f, Delay = 0f }
            });
        }

        public void PlayHint()
        {
            PlayClip("hint", new[]
            {
                new ToneSpec { StartFreq = 783.99f, EndFreq = 783.99f, Duration = 0.11f, Wave = WaveType.Sine, Volume = 0.18f, Delay = 0f },
                new ToneSpec { StartFreq = 1046.50f, EndFreq = 1046.50f, Duration = 0.13f, Wave = WaveType.Sine, Volume = 0.20f, Delay = 0.055f },
                new ToneSpec { StartFreq = 1318.51f, EndFreq = 1318.51f, Duration = 0.18f, Wave = WaveType.Sine, Volume = 0.22f, Delay = 0.11f }
            });
        }

        public void PlayPrepSpawn()
        {
            PlayClip("prepSpawn", new[]
            {
                new ToneSpec { StartFreq = 659.25f, EndFreq = 987.77f, Duration = 0.13f, Wave = WaveType.Triangle, Volume = 0.22f, Delay = 0f },
                new ToneSpec { StartFreq = 1318.51f, EndFreq = 1318.51f, Duration = 0.22f, Wave = WaveType.Sine, Volume = 0.18f, Delay = 0.06f }
            });
        }

        public void PlayOrderUp()
        {
            PlayClip("orderUp", new[]
            {
                new ToneSpec { StartFreq = 1567.98f, EndFreq = 1567.98f, Duration = 0.55f, Wave = WaveType.Sine, Volume = 0.36f, Delay = 0f },
                new ToneSpec { StartFreq = 3135.96f, EndFreq = 3135.96f, Duration = 0.42f, Wave = WaveType.Sine, Volume = 0.14f, Delay = 0f },
                new ToneSpec { StartFreq = 523.25f, EndFreq = 523.25f, Duration = 0.24f, Wave = WaveType.Triangle, Volume = 0.25f, Delay = 0.09f },
                new ToneSpec { StartFreq = 659.25f, EndFreq = 659.25f, Duration = 0.24f, Wave = WaveType.Triangle, Volume = 0.25f, Delay = 0.15f },
                new ToneSpec { StartFreq = 783.99f, EndFreq = 783.99f, Duration = 0.30f, Wave = WaveType.Triangle, Volume = 0.28f, Delay = 0.21f }
            });
        }

        public void PlayReveal()
        {
            PlayClip("reveal", new[]
            {
                new ToneSpec { StartFreq = 880f, EndFreq = 1174.66f, Duration = 0.14f, Wave = WaveType.Sine, Volume = 0.22f, Delay = 0f },
                new ToneSpec { StartFreq = 1174.66f, EndFreq = 1567.98f, Duration = 0.18f, Wave = WaveType.Sine, Volume = 0.22f, Delay = 0.06f }
            });
        }

        public void PlayUnlock()
        {
            PlayClip("unlock", new[]
            {
                new ToneSpec { StartFreq = 659.25f, EndFreq = 987.77f, Duration = 0.12f, Wave = WaveType.Triangle, Volume = 0.24f, Delay = 0f },
                new ToneSpec { StartFreq = 1318.51f, EndFreq = 1567.98f, Duration = 0.24f, Wave = WaveType.Sine, Volume = 0.24f, Delay = 0.07f }
            });
        }

        public void PlayDeadlock()
        {
            PlayClip("deadlock", new[]
            {
                new ToneSpec { StartFreq = 330f, EndFreq = 294f, Duration = 0.16f, Wave = WaveType.Triangle, Volume = 0.22f, Delay = 0f },
                new ToneSpec { StartFreq = 262f, EndFreq = 196f, Duration = 0.26f, Wave = WaveType.Triangle, Volume = 0.22f, Delay = 0.14f }
            });
        }

        public void PlayTimerTick()
        {
            PlayClip("timerTick", new[]
            {
                new ToneSpec { StartFreq = 880f, EndFreq = 720f, Duration = 0.04f, Wave = WaveType.Sine, Volume = 0.12f, Delay = 0f }
            });
        }

        public void PlayLevelFailed()
        {
            PlayClip("levelFailed", new[]
            {
                new ToneSpec { StartFreq = 392.00f, EndFreq = 369.99f, Duration = 0.18f, Wave = WaveType.Triangle, Volume = 0.26f, Delay = 0f },
                new ToneSpec { StartFreq = 329.63f, EndFreq = 311.13f, Duration = 0.18f, Wave = WaveType.Triangle, Volume = 0.26f, Delay = 0.15f },
                new ToneSpec { StartFreq = 261.63f, EndFreq = 196.00f, Duration = 0.36f, Wave = WaveType.Triangle, Volume = 0.28f, Delay = 0.30f }
            });
        }

        public void PlayVictory()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f, 1567.98f };
            var tones = new ToneSpec[notes.Length];
            for (int i = 0; i < notes.Length; i++)
            {
                tones[i] = new ToneSpec
                {
                    StartFreq = notes[i],
                    EndFreq = notes[i],
                    Duration = 0.45f,
                    Wave = WaveType.Triangle,
                    Volume = 0.28f,
                    Delay = i * 0.075f
                };
            }
            PlayClip("victory", tones);
        }

        public void PlayClick()
        {
            PlayClip("click", new[]
            {
                new ToneSpec { StartFreq = 540f, EndFreq = 690f, Duration = 0.05f, Wave = WaveType.Sine, Volume = 0.18f, Delay = 0f }
            });
        }

        private void PlayClip(string key, ToneSpec[] tones)
        {
            if (_muted) return;
            if (!_cache.TryGetValue(key, out AudioClip clip))
            {
                clip = SynthesizeClip(key, tones);
                _cache[key] = clip;
            }

            AudioSource source = null;
            for (int i = 0; i < _pool.Count; i++)
            {
                if (!_pool[i].isPlaying)
                {
                    source = _pool[i];
                    break;
                }
            }
            if (source == null) source = _pool[0];
            source.PlayOneShot(clip);
        }

        private static AudioClip SynthesizeClip(string name, ToneSpec[] tones)
        {
            float totalDuration = 0.05f;
            for (int i = 0; i < tones.Length; i++)
            {
                totalDuration = Mathf.Max(totalDuration, tones[i].Delay + tones[i].Duration + 0.02f);
            }

            int sampleCount = Mathf.CeilToInt(totalDuration * SampleRate);
            var samples = new float[sampleCount];

            for (int t = 0; t < tones.Length; t++)
            {
                ToneSpec spec = tones[t];
                int startSample = Mathf.Max(0, Mathf.FloorToInt(spec.Delay * SampleRate));
                int lenSamples = Mathf.Max(1, Mathf.FloorToInt(spec.Duration * SampleRate));
                float attackTime = Mathf.Min(0.015f, spec.Duration * 0.25f);
                float endFreq = Mathf.Max(20f, spec.EndFreq);
                double phase = 0.0;

                for (int i = 0; i < lenSamples; i++)
                {
                    int idx = startSample + i;
                    if (idx >= sampleCount) break;

                    float localT = i / (float)SampleRate;
                    float norm = i / (float)lenSamples;
                    float freq = Mathf.Approximately(spec.StartFreq, endFreq)
                        ? spec.StartFreq
                        : spec.StartFreq * Mathf.Pow(endFreq / spec.StartFreq, norm);

                    phase += 2.0 * Math.PI * freq / SampleRate;
                    float raw = EvaluateWave(spec.Wave, phase);

                    float env;
                    if (localT < attackTime)
                    {
                        env = Mathf.Lerp(0.0008f, spec.Volume, localT / Mathf.Max(0.0001f, attackTime));
                    }
                    else
                    {
                        float decayNorm = (localT - attackTime) / Mathf.Max(0.0001f, spec.Duration - attackTime);
                        env = spec.Volume * Mathf.Pow(0.0008f / Mathf.Max(0.001f, spec.Volume), Mathf.Clamp01(decayNorm));
                    }

                    samples[idx] = Mathf.Clamp(samples[idx] + raw * env, -0.95f, 0.95f);
                }
            }

            var clip = AudioClip.Create(name, sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>
        /// Synthesizes a cozy, seamless 4-bar (8s at 120 BPM) Bistro Cafe BGM loop
        /// with warm electric-piano chords, walking upright bass, light marimba melody, and soft shaker pulse.
        /// </summary>
        private static AudioClip SynthesizeBistroBgm()
        {
            const float beatDur = 0.5f; // 120 BPM
            const int totalBeats = 16;  // 4 bars of 4/4
            float totalDur = totalBeats * beatDur;
            int totalSamples = Mathf.FloorToInt(totalDur * SampleRate);
            var samples = new float[totalSamples];

            // 4-bar cozy bistro turnaround: Cmaj7 -> Am7 -> Dm7 -> G7
            float[][] chords =
            {
                new[] { 261.63f, 329.63f, 392.00f, 493.88f }, // Cmaj7
                new[] { 220.00f, 261.63f, 329.63f, 392.00f }, // Am7
                new[] { 293.66f, 349.23f, 440.00f, 523.25f }, // Dm7
                new[] { 246.94f, 293.66f, 349.23f, 392.00f }  // G7
            };

            float[] bassRoots = { 130.81f, 110.00f, 146.83f, 98.00f }; // C3, A2, D3, G2
            float[] bassFifths = { 196.00f, 164.81f, 220.00f, 146.83f };

            // Light playful bistro melody (beat index in 8th-notes, frequency, duration)
            var melody = new (float beat, float freq, float dur)[]
            {
                (0.0f, 523.25f, 0.35f), (1.0f, 659.25f, 0.35f), (2.0f, 783.99f, 0.42f), (3.0f, 659.25f, 0.30f),
                (4.0f, 587.33f, 0.35f), (5.0f, 523.25f, 0.35f), (6.0f, 440.00f, 0.55f),
                (8.0f, 587.33f, 0.35f), (9.0f, 698.46f, 0.35f), (10.0f, 880.00f, 0.42f), (11.0f, 783.99f, 0.32f),
                (12.0f, 659.25f, 0.35f), (13.0f, 587.33f, 0.35f), (14.0f, 493.88f, 0.55f)
            };

            void AddNote(float startTime, float dur, float freq, WaveType wave, float vol, float attack = 0.015f)
            {
                int startIdx = Mathf.FloorToInt(startTime * SampleRate);
                int len = Mathf.FloorToInt(dur * SampleRate);
                double phase = 0.0;
                for (int i = 0; i < len; i++)
                {
                    int idx = (startIdx + i) % totalSamples; // wraps seamlessly across loop boundary
                    float t = i / (float)SampleRate;
                    phase += 2.0 * Math.PI * freq / SampleRate;
                    float raw = EvaluateWave(wave, phase);
                    float env = t < attack
                        ? Mathf.Lerp(0f, vol, t / attack)
                        : vol * Mathf.Exp(-3.5f * (t - attack) / Mathf.Max(0.05f, dur - attack));
                    samples[idx] += raw * env;
                }
            }

            for (int bar = 0; bar < 4; bar++)
            {
                float barStart = bar * 4f * beatDur;

                // Bossa-inspired warm electric piano chord stabs (beats 0, 1.5, 3)
                float[] chordHits = { 0f, 1.5f, 3.0f };
                for (int h = 0; h < chordHits.Length; h++)
                {
                    float hitTime = barStart + chordHits[h] * beatDur;
                    float dur = h == 1 ? 0.55f : 0.45f;
                    foreach (float f in chords[bar])
                    {
                        AddNote(hitTime, dur, f, WaveType.Sine, 0.042f, 0.02f);
                    }
                }

                // Warm walking bass (root on beat 0, fifth on beat 2)
                AddNote(barStart, 0.85f, bassRoots[bar], WaveType.Triangle, 0.11f, 0.018f);
                AddNote(barStart + 2f * beatDur, 0.85f, bassFifths[bar], WaveType.Triangle, 0.095f, 0.018f);
            }

            // Plucked marimba melody
            for (int m = 0; m < melody.Length; m++)
            {
                AddNote(melody[m].beat * beatDur, melody[m].dur, melody[m].freq, WaveType.Sine, 0.085f, 0.01f);
                AddNote(melody[m].beat * beatDur, melody[m].dur * 0.5f, melody[m].freq * 2f, WaveType.Sine, 0.02f, 0.008f);
            }

            // Subtle soft shaker on 8th notes (deterministic pseudo-noise)
            uint noiseSeed = 12345u;
            for (int eighth = 0; eighth < totalBeats * 2; eighth++)
            {
                float start = eighth * (beatDur * 0.5f);
                int startIdx = Mathf.FloorToInt(start * SampleRate);
                int len = Mathf.FloorToInt(0.045f * SampleRate);
                float amp = (eighth % 2 == 0) ? 0.018f : 0.010f;
                for (int i = 0; i < len; i++)
                {
                    noiseSeed = unchecked(noiseSeed * 1664525u + 1013904223u);
                    float n = ((noiseSeed / 4294967296f) * 2f - 1f);
                    float env = amp * (1f - i / (float)len);
                    int idx = (startIdx + i) % totalSamples;
                    samples[idx] += n * env;
                }
            }

            for (int i = 0; i < totalSamples; i++)
            {
                samples[i] = Mathf.Clamp(samples[i], -0.9f, 0.9f);
            }

            var clip = AudioClip.Create("BistroBGM", totalSamples, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static float EvaluateWave(WaveType wave, double phase)
        {
            switch (wave)
            {
                case WaveType.Triangle:
                {
                    double p = (phase / (2.0 * Math.PI)) % 1.0;
                    if (p < 0) p += 1.0;
                    return (float)(4.0 * Math.Abs(p - 0.5) - 1.0);
                }
                case WaveType.Sawtooth:
                {
                    double p = (phase / (2.0 * Math.PI)) % 1.0;
                    if (p < 0) p += 1.0;
                    return (float)(2.0 * p - 1.0);
                }
                default:
                    return (float)Math.Sin(phase);
            }
        }
    }
}
