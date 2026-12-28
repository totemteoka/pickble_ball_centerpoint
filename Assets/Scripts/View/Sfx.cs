using System;
using UnityEngine;

namespace Pickle.View
{
    /// Âm thanh tổng hợp lúc chạy, không cần file.
    public class Sfx : MonoBehaviour
    {
        AudioSource src, waves, crowd; AudioClip chime, pop, soft, smash, bounce, net, clap, tick, whistle;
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
            s.clap = Applause();
            s.chime = Make("chime", 1.1f, t =>
            {   // ba nốt chuông gỗ đi lên
                float v = 0; for (int n = 0; n < 3; n++) { float u = t - n * 0.09f, hz = n == 0 ? 783.99f : n == 1 ? 1046.5f : 1318.5f; if (u > 0) v += Mathf.Clamp01(u * 250) * (S(u, hz) * Mathf.Exp(-u * 6) + 0.22f * S(u, hz * 2) * Mathf.Exp(-u * 11) + 0.08f * S(u, hz * 3.93f) * Mathf.Exp(-u * 26)); }
                return v * 0.26f * Mathf.Clamp01((1.1f - t) / 0.15f);
            });
            s.crowd = s.gameObject.AddComponent<AudioSource>(); s.crowd.spatialBlend = 0;
            float l1 = 0, l2 = 0; const float L = 9f; var w = new float[(int)(L * SR)]; for (int i = 0; i < w.Length; i++) { float t = i / (float)SR; l1 = Mathf.Lerp(l1, N, 0.10f); l2 = Mathf.Lerp(l2, l1, 0.25f); w[i] = l2 * (0.45f + 0.55f * Mathf.Pow(0.5f - 0.5f * Mathf.Cos(t / L * 6.28318f * 2), 1.6f)) * 0.9f; }
            int x = SR / 2; for (int i = 0; i < x; i++) w[i] = Mathf.Lerp(w[w.Length - x + i], w[i], i / (float)x);
            var wc = AudioClip.Create("waves", w.Length - x, 1, SR, false); var ww = new float[w.Length - x]; Array.Copy(w, ww, ww.Length); wc.SetData(ww, 0);
            s.waves = s.gameObject.AddComponent<AudioSource>(); s.waves.clip = wc; s.waves.loop = true; s.waves.volume = 0.30f; s.waves.Play();
            return s;
        }
        /// Tràng vỗ tay: 30 người vỗ theo nhịp riêng, mỗi cái là nhiễu qua bộ lọc dải trung nên ấm, không xì.
        static AudioClip Applause()
        {
            var b = new float[(int)(2.6f * SR)]; float U() => (float)r.NextDouble();
            for (int p = 0; p < 30; p++)
            {
                float T = 0.19f + 0.09f * U(), t = 0.02f + 0.22f * U(), w = 6.28318f * (750 + 850 * U()) / SR, g = 0.5f + 0.5f * U(), end = 1.5f + 0.8f * U(), al = Mathf.Sin(w) / 3.2f, cs = -2 * Mathf.Cos(w);
                for (; t < end; t += T * (0.93f + 0.14f * U()))
                {
                    int o = (int)(t * SR); float x1 = 0, x2 = 0, y1 = 0, y2 = 0;
                    for (int i = 0; i < 2600 && o + i < b.Length; i++) { float x = N * Mathf.Min(1, i / 50f) * Mathf.Exp(-i / (float)SR * 95), y = (al * (x - x2) - cs * y1 - (1 - al) * y2) / (1 + al); x2 = x1; x1 = x; y2 = y1; y1 = y; b[o + i] += y * g; }
                }
            }
            for (int i = 0; i < b.Length; i++) { float t = i / (float)SR; b[i] *= Mathf.Clamp01(t / 0.12f) * Mathf.Pow(Mathf.Clamp01((2.6f - t) / 0.9f), 1.5f); }
            foreach (int d in new[] { 1553, 2411 }) for (int i = b.Length - 1; i >= d; i--) b[i] += b[i - d] * 0.28f;   // vang nhẹ
            float top = 0.001f; foreach (var v in b) top = Mathf.Max(top, Mathf.Abs(v)); for (int i = 0; i < b.Length; i++) b[i] *= 0.5f / top;
            var c = AudioClip.Create("clap", b.Length, 1, SR, false); c.SetData(b, 0); return c;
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
        public void Clap(float v) => crowd.PlayOneShot(clap, v);   // nguồn riêng để tiếng đánh bóng không làm méo
        public void Chime() => crowd.PlayOneShot(chime, 0.8f);
        public void Tick() => P(tick, 0.7f);
        public void Whistle() => P(whistle, 0.8f);
    }
}
