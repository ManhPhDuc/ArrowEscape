using System;
using UnityEngine;

namespace ArrowEscape.Game
{
    public enum Sound
    {
        Tap,
        Release,
        Blocked,
        Hint,
        Freeze,
        Win,
        Lose
    }

    /// <summary>Every sound in the game, computed once at start from sine waves and noise.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class Sfx : MonoBehaviour
    {
        private const int SampleRate = 44100;
        private const string MutedKey = "Muted";

        [SerializeField] private AudioSource source;

        private AudioClip[] _clips;

        public bool Muted
        {
            get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
                PlayerPrefs.Save();
                source.mute = value;
            }
        }

        private void Awake()
        {
            source.mute = Muted;
            _clips = new AudioClip[Enum.GetValues(typeof(Sound)).Length];
            Add(Sound.Tap, 0.07f, t => Tone(t, 620f, 620f, 0.07f) * 0.5f);
            Add(Sound.Release, 0.18f, t => Tone(t, 700f, 1800f, 0.18f, 0f) * 0.40f + Hiss(t, 0.18f) * 0.04f);
            Add(Sound.Blocked, 0.24f, t => Tone(t, 190f, 85f, 0.24f) * 0.75f + Hiss(t, 0.05f) * 0.3f);
            Add(Sound.Hint, 0.5f, t => Notes(t, 0.09f, 0.32f, 784f, 1047f, 1319f) * 0.4f);
            Add(Sound.Freeze, 0.7f, t => Notes(t, 0.06f, 0.4f, 2637f, 2093f, 1760f, 1397f) * 0.25f + Hiss(t, 0.6f) * 0.08f);
            Add(Sound.Win, 1.1f, t => Notes(t, 0.11f, 0.55f, 523f, 659f, 784f, 1047f, 1319f) * 0.4f);
            Add(Sound.Lose, 0.95f, t => Notes(t, 0.17f, 0.42f, 440f, 370f, 294f) * 0.45f);
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in _clips)
            {
                Destroy(clip);
            }
        }

        public void Play(Sound sound) => source.PlayOneShot(_clips[(int)sound]);

        private void Add(Sound sound, float seconds, Func<float, float> wave)
        {
            var samples = new float[(int)(seconds * SampleRate)];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = Mathf.Clamp(wave(i / (float)SampleRate), -1f, 1f);
            }
            AudioClip clip = AudioClip.Create(sound.ToString(), samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            _clips[(int)sound] = clip;
        }

        /// <summary>
        /// A soft tone that glides between two pitches and dies away. The phase is the integral of the pitch.
        /// The octave above is mixed in at <paramref name="overtone"/>.
        /// </summary>
        private static float Tone(float t, float from, float to, float seconds, float overtone = 0.25f)
        {
            if (t < 0f || t >= seconds)
            {
                return 0f;
            }
            float phase = 2f * Mathf.PI * (from * t + (to - from) * t * t / (2f * seconds));
            return (Mathf.Sin(phase) + overtone * Mathf.Sin(2f * phase)) * Envelope(t, seconds);
        }

        /// <summary>Notes that start one after another and ring over each other.</summary>
        private static float Notes(float t, float gap, float seconds, params float[] pitches)
        {
            float sum = 0f;
            for (int i = 0; i < pitches.Length; i++)
            {
                sum += Tone(t - i * gap, pitches[i], pitches[i], seconds);
            }
            return sum;
        }

        private static float Hiss(float t, float seconds) =>
            t < seconds ? (2f * Mathf.PerlinNoise(t * 9000f, 0.5f) - 1f) * Envelope(t, seconds) : 0f;

        /// <summary>A 4 ms attack, so nothing clicks, then a smooth decay to zero.</summary>
        private static float Envelope(float t, float seconds)
        {
            float left = 1f - t / seconds;
            return Mathf.Min(1f, t / 0.004f) * left * left;
        }
    }
}
