using System;
using UnityEngine;

namespace Pickle.View
{
    /// Âm thanh tổng hợp lúc chạy, không cần file.
    public class Sfx : MonoBehaviour
    {
        AudioSource src, waves; AudioClip pop, soft, smash, bounce, net, clap, tick, whistle;
        const int SR = 44100; static System.Random r = new System.Random(3);
        static float N => (float)r.NextDouble() * 2 - 1;

        static AudioClip Make(string n, float len, Func<float, float> f)
        { var d = new float[(int)(len * SR)]; for (int i = 0; i < d.Length; i++) d[i] = Mathf.Clamp(f(i / (float)SR), -1, 1); var c = AudioClip.Create(n, d.Length, 1, SR, false); c.SetData(d, 0); return c; }

        public static Sfx Create()
        {
            var s = new GameObject("Sfx").AddComponent<Sfx>(); s.src = s.gameObject.AddComponent<AudioSource>(); s.src.spatialBlend = 0;
            float S(float t, float hz) => Mathf.Sin(t * hz * 6.28318f);
            s.pop = Make("pop", 0.14f, t => (S(t, 1130) * 0.6f + S(t, 1790) * 0.25f + S(t, 640) * 0.3f + N * 0.25f * Mathf.Exp(-t * 420)) * Mathf.Exp(-t * 52));
            s.soft = Make("soft", 0.12f, t => (S(t, 860) * 0.5f + S(t, 1320) * 0.15f) * Mathf.Exp(-t * 60) * 0.7f);
            s.smash = Make("smash", 0.38f, t => (S(t, 1050) * 0.55f + S(t, 2300) * 0.25f + N * 0.9f * Mathf.Exp(-t * 150)) * Mathf.Exp(-t * 38) + S(t, 150 - t * 180) * 0.75f * Mathf.Exp(-t * 13));
            s.bounce = Make("bounce", 0.10f, t => (S(t, 520 - t * 1500) * 0.7f + N * 0.12f * Mathf.Exp(-t * 300)) * Mathf.Exp(-t * 62) * 0.6f);
            s.net = Make("net", 0.25f, t => N * Mathf.Exp(-t * 20) * 0.22f + S(t, 130) * Mathf.Exp(-t * 26) * 0.4f);
            s.tick = Make("tick", 0.05f, t => S(t, 1500) * Mathf.Exp(-t * 110) * 0.4f);
            s.whistle = Make("whistle", 0.42f, t => S(t, 2650 + S(t, 32) * 60) * 0.22f * Mathf.Clamp01(t * 40) * Mathf.Clamp01((0.42f - t) * 14));
            var hits = new float[230]; for (int i = 0; i < hits.Length; i++) hits[i] = Mathf.Pow((float)r.NextDouble(), 1.3f) * 1.9f; Array.Sort(hits);
            var buf = new float[(int)(2.3f * SR)]; foreach (var h in hits) { float a = 0.05f + 0.09f * (float)r.NextDouble(), k = 130 + 190 * (float)r.NextDouble(), lp = 0; int o = (int)(h * SR); for (int i = 0; i < 2400 && o + i < buf.Length; i++) { lp = Mathf.Lerp(lp, N, 0.45f); buf[o + i] += lp * a * Mathf.Exp(-i / (float)SR * k) * 3.2f; } }
            s.clap = AudioClip.Create("clap", buf.Length, 1, SR, false); s.clap.SetData(buf, 0);
            float l1 = 0, l2 = 0; const float L = 9f; var w = new float[(int)(L * SR)]; for (int i = 0; i < w.Length; i++) { float t = i / (float)SR; l1 = Mathf.Lerp(l1, N, 0.10f); l2 = Mathf.Lerp(l2, l1, 0.25f); w[i] = l2 * (0.45f + 0.55f * Mathf.Pow(0.5f - 0.5f * Mathf.Cos(t / L * 6.28318f * 2), 1.6f)) * 0.9f; }
            int x = SR / 2; for (int i = 0; i < x; i++) w[i] = Mathf.Lerp(w[w.Length - x + i], w[i], i / (float)x);
            var wc = AudioClip.Create("waves", w.Length - x, 1, SR, false); var ww = new float[w.Length - x]; Array.Copy(w, ww, ww.Length); wc.SetData(ww, 0);
            s.waves = s.gameObject.AddComponent<AudioSource>(); s.waves.clip = wc; s.waves.loop = true; s.waves.volume = 0.30f; s.waves.Play();
            return s;
        }
        AudioClip sea, birds;
        /// Tiếng nền theo sân: sóng biển, rì rầm khán phòng, tiếng phố xa, chim và dế.
        public void Ambient(int venue)
        {
            if (!sea) sea = waves.clip;
            if (venue == 3 && !birds)
            {
                var d = new float[8 * SR]; var q = new System.Random(9); for (int n = 0; n < 26; n++) { int o = (int)(q.NextDouble() * 7.4 * SR), c = 2 + q.Next(4); double f = 2300 + q.NextDouble() * 1900, a = 0.05 + q.NextDouble() * 0.10; for (int j = 0; j < c; j++) for (int i = 0; i < 3300; i++) { int at = o + j * 5200 + i; if (at >= d.Length) break; double t = i / (double)SR; d[at] += (float)(Math.Sin(6.28318 * (f * t + 3200 * t * t * (j % 2 == 0 ? 1 : -1))) * Math.Sin(Math.PI * i / 3300) * a); } }
                for (int i = 0; i < d.Length; i++) { double t = i / (double)SR; d[i] += (float)(Math.Sin(6.28318 * 4300 * t) * Math.Max(0, Math.Sin(6.28318 * 14 * t)) * 0.010); }
                birds = AudioClip.Create("birds", d.Length, 1, SR, false); birds.SetData(d, 0);
            }
            var clip = venue == 3 ? birds : sea; if (waves.clip != clip) waves.clip = clip; waves.volume = venue == 0 ? 0.30f : venue == 1 ? 0.13f : venue == 2 ? 0.16f : 0.5f; waves.pitch = venue == 1 ? 1.7f : venue == 2 ? 0.45f : 1; if (!waves.isPlaying) waves.Play();
        }
        void P(AudioClip c, float v, float pitch = 1) { src.pitch = pitch; src.PlayOneShot(c, v); }
        public void Hit(Shot s, float k) { if (s == Shot.Smash) P(smash, 1f); else if (s == Shot.Soft || s == Shot.Lob) P(soft, 0.75f); else P(pop, 0.45f + k * 0.45f, 1 + (float)r.NextDouble() * 0.05f); }
        public void Bounce(float k) => P(bounce, 0.25f + k * 0.5f);
        public void Net() => P(net, 0.8f);
        public void Clap(float v) => P(clap, v);
        public void Tick() => P(tick, 0.7f);
        public void Whistle() => P(whistle, 0.8f);
    }
}
