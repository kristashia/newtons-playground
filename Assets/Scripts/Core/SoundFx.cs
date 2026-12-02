using UnityEngine;

namespace NewtonsPlayground.Core
{
    /// <summary>Procedurally synthesised sounds so the game needs no audio files.</summary>
    public static class SoundFx
    {
        const int Rate = 44100;
        static AudioClip splash, plink, tick, fanfare, cast, snap;
        static AudioSource oneShot;

        public static AudioClip Splash => splash ??= Make("Splash", 0.6f, (t, n) => n * Mathf.Exp(-t * 7f) * (0.6f + 0.4f * Mathf.Sin(t * 90f)));
        public static AudioClip Plink => plink ??= Make("Plink", 0.5f, (t, n) => (Mathf.Sin(t * 2 * Mathf.PI * 1320f) * 0.6f + Mathf.Sin(t * 2 * Mathf.PI * 1980f) * 0.25f) * Mathf.Exp(-t * 9f));
        public static AudioClip Tick => tick ??= Make("Tick", 0.03f, (t, n) => (n * 0.5f + Mathf.Sin(t * 2 * Mathf.PI * 2400f) * 0.5f) * Mathf.Exp(-t * 200f));
        public static AudioClip Cast => cast ??= Make("Cast", 0.45f, (t, n) => n * 0.5f * Mathf.Sin(Mathf.PI * t / 0.45f) * (0.5f + 0.5f * Mathf.Sin(t * 2 * Mathf.PI * (300f + t * 900f))));
        public static AudioClip Snap => snap ??= Make("Snap", 0.25f, (t, n) => n * Mathf.Exp(-t * 25f));
        public static AudioClip Fanfare => fanfare ??= Make("Fanfare", 1.3f, (t, n) =>
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            int i = Mathf.Min(3, (int)(t / 0.13f));
            float lt = t - i * 0.13f, f = notes[i];
            float env = Mathf.Exp(-lt * (i == 3 ? 2.5f : 9f));
            return (Mathf.Sin(t * 2 * Mathf.PI * f) * 0.5f + Mathf.Sin(t * 2 * Mathf.PI * f * 2) * 0.15f + Mathf.Sin(t * 2 * Mathf.PI * f * 3) * 0.05f) * env;
        });

        static AudioClip pop, click, boing, whoosh, buzz, ding, chirp, rocket, squeak, music;
        public static AudioClip Pop => pop ??= Make("Pop", 0.15f, (t, n) => (n * 0.8f + Mathf.Sin(2 * Mathf.PI * 180f * t) * 0.6f) * Mathf.Exp(-t * 30f));
        public static AudioClip Click => click ??= Make("Click", 0.07f, (t, n) => (Mathf.Sin(t * 2 * Mathf.PI * 1600f) * 0.7f + n * 0.3f) * Mathf.Exp(-t * 70f));
        public static AudioClip Boing => boing ??= Make("Boing", 0.6f, (t, n) => Mathf.Sin(2 * Mathf.PI * (160f * t + 260f * t * t + 90f * (1 - Mathf.Cos(t * 28f)) / 28f)) * Mathf.Exp(-t * 5f) * 0.8f);
        public static AudioClip Whoosh => whoosh ??= Make("Whoosh", 0.7f, (t, n) => n * 1.6f * Mathf.Pow(Mathf.Sin(Mathf.PI * t / 0.7f), 2));
        public static AudioClip Buzz => buzz ??= Make("Buzz", 0.4f, (t, n) => Mathf.Sign(Mathf.Sin(2 * Mathf.PI * 150f * t)) * 0.3f * Mathf.Exp(-t * 4f));
        public static AudioClip Ding => ding ??= Make("Ding", 0.8f, (t, n) => t < 0.12f
            ? Mathf.Sin(2 * Mathf.PI * 1046.5f * t) * Mathf.Exp(-t * 10f) * 0.6f
            : Mathf.Sin(2 * Mathf.PI * 1568f * t) * Mathf.Exp(-(t - 0.12f) * 5f) * 0.6f);
        public static AudioClip Chirp => chirp ??= Make("Chirp", 0.18f, (t, n) => Mathf.Sin(2 * Mathf.PI * (900f * t + 1500f * t * t)) * Mathf.Sin(Mathf.PI * t / 0.18f) * 0.5f);
        public static AudioClip Rocket => rocket ??= Make("Rocket", 1.8f, (t, n) => n * 1.4f * (0.8f + 0.2f * Mathf.Sin(t * 40f)) * Mathf.Min(1f, t * 4f) * Mathf.Exp(-Mathf.Max(0, t - 1.2f) * 4f));
        public static AudioClip Squeak => squeak ??= Make("Squeak", 0.25f, (t, n) => Mathf.Sin(2 * Mathf.PI * (500f * t + 1200f * t * t)) * Mathf.Sin(Mathf.PI * t / 0.25f) * 0.5f);
        public static AudioClip Music => music ??= Make("Music", 8f, (t, n) =>
        {
            float[] melody = { 523.25f, 659.25f, 783.99f, 659.25f, 880f, 783.99f, 659.25f, 587.33f, 523.25f, 587.33f, 659.25f, 783.99f, 659.25f, 587.33f, 523.25f, 392f };
            float[] bass = { 130.81f, 110f, 87.31f, 98f };
            float lt = t % 0.5f, f = melody[(int)(t / 0.5f) % 16], fb = bass[(int)(t / 2f) % 4];
            float m = Mathf.Sin(2 * Mathf.PI * f * lt) * Mathf.Exp(-lt * 6f) * 0.3f + Mathf.Sin(2 * Mathf.PI * f * 2 * lt) * Mathf.Exp(-lt * 9f) * 0.06f;
            float b = Mathf.Sin(2 * Mathf.PI * fb * t) * Mathf.Exp(-lt * 4f) * 0.22f;
            return m + b;
        });

        public static void StartMusic(GameObject host)
        {
            var src = host.AddComponent<AudioSource>();
            src.clip = Music; src.loop = true; src.volume = 0.16f; src.spatialBlend = 0; src.Play();
        }

        delegate float Synth(float t, float noise);

        static AudioClip Make(string name, float seconds, Synth f)
        {
            int n = (int)(seconds * Rate);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            float lp = 0;
            for (int i = 0; i < n; i++)
            {
                lp = Mathf.Lerp(lp, (float)rng.NextDouble() * 2 - 1, 0.35f);
                data[i] = Mathf.Clamp(f(i / (float)Rate, lp), -1, 1) * 0.8f;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (oneShot == null)
            {
                var go = new GameObject("SoundFx");
                Object.DontDestroyOnLoad(go);
                oneShot = go.AddComponent<AudioSource>();
                oneShot.spatialBlend = 0;
            }
            oneShot.pitch = pitch;
            oneShot.PlayOneShot(clip, volume);
        }

        public static void Play(AudioClip clip, Vector3 pos, float volume = 1f) => Play(clip, volume, Random.Range(0.9f, 1.1f));

        /// <summary>Looping ocean ambience: low-passed noise with slow swells.</summary>
        public static void StartAmbience(GameObject host)
        {
            const float seconds = 8f;
            int n = (int)(seconds * Rate);
            var data = new float[n];
            var rng = new System.Random(3);
            float lp1 = 0, lp2 = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                lp1 = Mathf.Lerp(lp1, (float)rng.NextDouble() * 2 - 1, 0.04f);
                lp2 = Mathf.Lerp(lp2, lp1, 0.2f);
                float swell = 0.55f + 0.45f * Mathf.Sin(t / seconds * Mathf.PI * 2 * 2) * Mathf.Sin(t / seconds * Mathf.PI * 2 * 3 + 1);
                data[i] = lp2 * 3.5f * swell;
            }
            // Crossfade the loop seam.
            int fade = Rate / 2;
            for (int i = 0; i < fade; i++) { float k = i / (float)fade; data[i] = data[i] * k + data[n - fade + i] * (1 - k); }
            var clip = AudioClip.Create("Ocean", n - fade, 1, Rate, false);
            var trimmed = new float[n - fade]; System.Array.Copy(data, trimmed, n - fade);
            clip.SetData(trimmed, 0);
            var src = host.AddComponent<AudioSource>();
            src.clip = clip; src.loop = true; src.volume = 0.35f; src.spatialBlend = 0; src.Play();
        }
    }
}
