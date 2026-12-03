using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Generates lightweight procedural fallback AudioClips at startup for winter combat, impacts,
    /// Evil Santa roars, pickups, and victory chimes whenever custom audio files are not yet assigned.
    /// </summary>
    public static class ProceduralAudioBank
    {
        private static AudioClip _swing;
        private static AudioClip _throw;
        private static AudioClip _hit;
        private static AudioClip _pickup;
        private static AudioClip _bossRoar;
        private static AudioClip _victory;
        private static AudioClip _wind;

        public static AudioClip Swing => _swing ??= CreateToneClip("SFX_Swing", 280f, 120f, 0.14f, 0.25f, true);
        public static AudioClip Throw => _throw ??= CreateToneClip("SFX_Throw", 440f, 210f, 0.12f, 0.22f, true);
        public static AudioClip Hit => _hit ??= CreateToneClip("SFX_Hit", 160f, 65f, 0.15f, 0.35f, true);
        public static AudioClip Pickup => _pickup ??= CreateChimeClip("SFX_Pickup", new[] { 523.25f, 659.25f, 783.99f }, 0.28f);
        public static AudioClip BossRoar => _bossRoar ??= CreateToneClip("SFX_BossRoar", 110f, 52f, 0.55f, 0.4f, true);
        public static AudioClip Victory => _victory ??= CreateChimeClip("SFX_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.65f);
        public static AudioClip WindAmbience => _wind ??= CreateWindClip("BGM_WinterWind", 2.0f);

        private static AudioClip CreateToneClip(string name, float startFreq, float endFreq, float duration, float volume, bool addNoise)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];

            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float env = (1f - t) * (1f - t);
                float wave = Mathf.Sin(phase);
                float noise = addNoise ? (Random.value * 2f - 1f) * 0.25f : 0f;
                data[i] = Mathf.Clamp((wave * 0.75f + noise) * env * volume, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChimeClip(string name, float[] notes, float duration)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            int noteLen = Mathf.Max(1, samples / notes.Length);

            for (int i = 0; i < samples; i++)
            {
                int noteIdx = Mathf.Min(notes.Length - 1, i / noteLen);
                float localT = (float)(i % noteLen) / noteLen;
                float freq = notes[noteIdx];
                float env = Mathf.Sin(Mathf.PI * Mathf.Min(1f, localT * 1.2f)) * (1f - localT * 0.5f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * env * 0.28f;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateWindClip(string name, float duration)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float smooth = 0f;

            for (int i = 0; i < samples; i++)
            {
                float white = Random.value * 2f - 1f;
                smooth = Mathf.Lerp(smooth, white, 0.03f);
                float gust = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * i / samples);
                data[i] = Mathf.Clamp(smooth * gust * 0.22f, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
