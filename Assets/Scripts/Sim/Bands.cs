using System.Collections.Generic;
using UnityEngine;

namespace Pickle.View
{
    /// Hai bản nhạc tự soạn cho hoạt động của câu lạc bộ: 0 ban nhạc chơi trên sân khấu, 1 điệu đàn nhỏ và huýt sáo vui vẻ.
    public static class Bands
    {
        public const int SR = 22050, Bars = 16; static readonly float[] Bpm = { 112, 104 }; public static float Tempo(int s) => Bpm[s];
        public static int Length(int s) => (int)(Bars * 4 * 60 / Bpm[s] * SR);
        // mỗi ô: nốt trầm rồi các dây đàn (số nốt MIDI)
        static readonly int[] C = { 36, 48, 52, 55, 60, 64 }, G = { 43, 43, 50, 55, 59, 67 }, Am = { 45, 45, 52, 57, 60, 64 }, F = { 41, 48, 53, 57, 60, 65 }, C2 = { 48, 60, 64, 67, 72 }, F2 = { 41, 60, 65, 69, 72 }, Bb2 = { 46, 62, 65, 70, 74 }, Dm2 = { 50, 62, 65, 69, 74 };
        static readonly int[][][] Chords = { new[] { C, G, Am, F, C, G, F, G, Am, F, C, G, Am, F, G, C }, new[] { F2, F2, Bb2, F2, C2, Bb2, F2, C2, Dm2, Bb2, F2, C2, Bb2, C2, F2, F2 } };
        // giai điệu: phách, nốt, độ dài (phách)
        static readonly float[][] Tune =
        {
            new float[] {
                0,76,.75f, 1,79,.5f, 1.5f,76,.5f, 2,74,1, 3,72,.5f,  4.5f,74,.5f, 5,74,.5f, 5.5f,71,.5f, 6,67,1.5f,  8,72,.75f, 9,76,.5f, 9.5f,72,.5f, 10,69,1, 11,72,.5f,  12.5f,69,.5f, 13,72,.5f, 13.5f,74,.5f, 14,72,1.5f,
                16,76,.75f, 17,79,.5f, 17.5f,76,.5f, 18,81,1, 19,79,.5f,  20.5f,79,.5f, 21,79,.5f, 21.5f,74,.5f, 22,71,1.5f,  24,72,.75f, 25,74,.5f, 25.5f,76,.5f, 26,77,1, 27,76,.5f,  28,74,1.5f, 30,71,.5f, 30.5f,74,.5f, 31,79,.75f,
                32,81,1, 33,81,.5f, 33.5f,79,.5f, 34,76,1.5f,  36,77,1, 37,77,.5f, 37.5f,76,.5f, 38,72,1.5f,  40,76,1, 41,76,.5f, 41.5f,79,.5f, 42,84,1.5f,  44,83,1, 45,79,.5f, 45.5f,81,.5f, 46,79,1.5f,
                48,81,1, 49,84,.5f, 49.5f,81,.5f, 50,76,1.5f,  52,77,.5f, 52.5f,79,.5f, 53,81,1, 54,79,.5f, 54.5f,77,.5f, 55,76,.5f,  56,74,1, 57,76,.5f, 57.5f,77,.5f, 58,79,1.5f,  60,84,1.5f, 62,79,.5f, 62.5f,76,.5f, 63,72,.5f },
            new float[] {
                0,81,.5f, .5f,84,.5f, 1,81,.5f, 1.5f,77,.5f, 2,81,1, 3,79,.5f,  4,77,1, 5,81,.5f, 5.5f,84,.5f, 6,84,1.5f,  8,86,.5f, 8.5f,82,.5f, 9,86,.5f, 9.5f,82,.5f, 10,84,1, 11,82,.5f,  12,81,1, 13,77,.5f, 13.5f,79,.5f, 14,81,1.5f,
                16,79,.5f, 16.5f,84,.5f, 17,79,.5f, 17.5f,76,.5f, 18,79,1, 19,81,.5f,  20,82,1, 21,81,.5f, 21.5f,79,.5f, 22,77,1.5f,  24,81,.5f, 24.5f,84,.5f, 25,81,1, 26,77,.5f, 26.5f,79,.5f, 27,81,.5f,  28,79,2,
                32,81,1, 33,77,.5f, 33.5f,74,.5f, 34,77,1.5f,  36,82,1, 37,77,.5f, 37.5f,74,.5f, 38,77,1.5f,  40,81,.5f, 40.5f,82,.5f, 41,84,1, 42,81,.5f, 42.5f,77,.5f, 43,81,.5f,  44,79,1, 45,76,.5f, 45.5f,79,.5f, 46,84,1.5f,
                48,86,1, 49,84,.5f, 49.5f,82,.5f, 50,86,1, 51,84,.5f,  52,82,.5f, 52.5f,81,.5f, 53,79,1, 54,76,.5f, 54.5f,79,.5f, 55,81,.5f,  56,77,1, 57,81,.5f, 57.5f,84,.5f, 58,89,1.5f,  60,84,.5f, 60.5f,81,.5f, 61,77,1.5f },
        };
        static float Hz(float n) => 440f * Mathf.Pow(2, (n - 69) / 12f);

        /// Tính dần từng nốt; đuôi nốt cuối tràn về đầu nên vòng lặp liền mạch. d: trái phải xen kẽ.
        public static IEnumerable<int> Render(int s, float[] d)
        {
            float B = 60 / Bpm[s]; int len = Length(s); var r = new System.Random(5 + s); float U() => (float)r.NextDouble();
            float At(float beat) { float f = beat - Mathf.Floor(beat); return (Mathf.Floor(beat) + (s == 1 && f > 0.4f && f < 0.6f ? 0.64f : f)) * B; }   // bài thứ hai chơi nhịp lắc
            void Put(int o, int i, float y, float pan) { int q = (o + i) % len * 2; d[q] += y * (1 - pan * 0.7f); d[q + 1] += y * (1 + pan * 0.7f); }
            void Kick(float at, float g) { int o = (int)(at * SR), n = (int)(0.24f * SR); float ph = 0; for (int i = 0; i < n; i++) { float t = i / (float)SR; ph += 6.28318f * (46 + 95 * Mathf.Exp(-t * 38)) / SR; Put(o, i, Mathf.Sin(ph) * Mathf.Exp(-t * 15) * g * Mathf.Min(1, i / 20f) * Mathf.Min(1, (n - i) / 400f), 0); } }
            void Snare(float at, float g) { int o = (int)(at * SR), n = (int)(0.20f * SR); float a = 0, b = 0; for (int i = 0; i < n; i++) { float t = i / (float)SR, w = U() * 2 - 1; a += (w - a) * 0.75f; b += (a - b) * 0.18f; Put(o, i, ((a - b) * Mathf.Exp(-t * 24) * 0.55f + Mathf.Sin(6.28318f * 190 * t) * Mathf.Exp(-t * 30) * 0.55f) * g * Mathf.Min(1, i / 10f), 0.08f); } }
            void Hat(float at, float g, float dec) { int o = (int)(at * SR), n = (int)(0.09f * SR); float b = 0; for (int i = 0; i < n; i++) { float w = U() * 2 - 1; b += (w - b) * 0.6f; Put(o, i, (w - b) * Mathf.Exp(-i * dec / SR) * g, 0.4f); } }
            void Clap(float at, float g) { for (int k = 0; k < 3; k++) { int o = (int)((at + k * 0.011f) * SR), n = (int)(0.09f * SR); float a = 0, b = 0; for (int i = 0; i < n; i++) { a += (U() * 2 - 1 - a) * 0.42f; b += (a - b) * 0.12f; Put(o, i, (a - b) * Mathf.Exp(-i * (k == 2 ? 34f : 95f) / SR) * g, -0.15f + k * 0.15f); } } }
            void Bass(float at, float note, float beats, float g) { int o = (int)(at * SR), n = (int)(beats * B * SR); float w = 6.28318f * Hz(note) / SR; for (int i = 0; i < n; i++) { float e = Mathf.Exp(-i * 2.6f / SR) * Mathf.Min(1, i / 60f) * Mathf.Min(1, (n - i) / 500f), a = w * i; Put(o, i, (Mathf.Sin(a) + 0.38f * Mathf.Sin(2 * a) + 0.14f * Mathf.Sin(3 * a)) * e * g, 0); } }
            // dây gảy: một mẩu ồn chạy vòng rồi mềm dần, nghe như dây đàn thật
            void String(float at, float note, float secs, float g, float pan, float dull) { int o = (int)(at * SR), n = (int)(secs * SR); float period = SR / Hz(note) - 0.5f; int m = Mathf.Max(2, (int)period); float frac = period - m; var z = new float[m + 1]; float lp = 0; for (int i = 0; i <= m; i++) { lp += (U() * 2 - 1 - lp) * dull; z[i] = lp; } int p = 0; float last = 0; for (int i = 0; i < n; i++) { int p1 = (p + 1) % (m + 1); float y = z[p] * frac + z[p1] * (1 - frac), v = (y + last) * 0.4985f; last = y; z[p] = v; p = p1; Put(o, i, y * g * Mathf.Min(1, (n - i) / 700f), pan); } }
            void Strum(float at, int[] c, bool up, float secs, float g) { for (int i = 1; i < c.Length; i++) String(at + (up ? c.Length - 1 - i : i - 1) * 0.011f, c[i], secs, g * (0.85f + 0.3f * U()), s == 0 ? -0.55f : -0.35f, s == 0 ? 0.62f : 0.75f); }
            void Lead(float at, float note, float beats, float g)
            {
                int o = (int)(at * SR), n = (int)((beats * B + 0.10f) * SR); float ph = 0, lp = 0, br = 0, gate = beats * B * SR; for (int i = 0; i < n; i++)
                {
                    float t = i / (float)SR, vib = Mathf.Sin(6.28318f * 5.4f * t) * Mathf.Clamp01((t - 0.18f) * 5) * (s == 0 ? 0.006f : 0.010f), slide = s == 1 ? -0.03f * Mathf.Exp(-t * 45) : 0; ph += Hz(note) * (1 + vib + slide) / SR; ph -= (int)ph; float e = Mathf.Min(1, i / (s == 0 ? 150f : 450f)) * (i < gate ? 1 : Mathf.Max(0, 1 - (i - gate) / (0.10f * SR))), y;
                    if (s == 0) { y = 0; for (int h = 1; h < 7; h++) y += Mathf.Sin(6.28318f * ph * h) / h * Mathf.Exp(-t * h * 1.1f); lp += (y - lp) * 0.55f; y = lp * 0.75f; } else { br += (U() * 2 - 1 - br) * 0.35f; y = Mathf.Sin(6.28318f * ph) + 0.05f * Mathf.Sin(12.56636f * ph) + br * 0.05f; }
                    Put(o, i, y * e * g, 0.22f); Put(o + (int)(0.75f * B * SR), i, y * e * g * 0.20f, -0.6f);
                }
            }
            for (int b = 0; b < Bars; b++)
            {
                var c = Chords[s][b]; float o = b * 4; bool lift = b >= 8;
                if (s == 0)
                {
                    foreach (var k in lift ? new[] { 0, 1.5f, 2, 2.5f } : new[] { 0, 2, 2.5f }) Kick(At(o + k), 0.33f); Snare(At(o + 1), 0.30f); Snare(At(o + 3), 0.32f); if (b % 4 == 3) { Snare(At(o + 3.5f), 0.20f); Snare(At(o + 3.75f), 0.24f); } yield return 0;
                    for (int i = 0; i < 8; i++) { Hat(At(o + i * 0.5f), i % 2 == 0 ? 0.26f : 0.16f, i == 7 ? 30 : 75); Bass(At(o + i * 0.5f), c[0] + (i == 5 ? 7 : i == 7 ? 12 : 0), 0.46f, 0.15f); } yield return 0;
                    foreach (var k in new[] { 0, 1, 1.5f, 2.5f, 3, 3.5f }) { Strum(At(o + k), c, k % 1 > 0, 0.9f, k == 0 ? 0.13f : 0.095f); yield return 0; }
                }
                else
                {
                    Kick(At(o), 0.30f); Kick(At(o + 2), 0.26f); Clap(At(o + 1), 0.24f); Clap(At(o + 3), 0.26f); for (int i = 0; i < 8; i++) Hat(At(o + i * 0.5f), i % 2 == 0 ? 0.09f : 0.16f, 90); yield return 0;
                    Bass(At(o), c[0], 0.9f, 0.20f); Bass(At(o + 2), c[0] + (b % 2 == 0 ? 7 : -5), 0.9f, 0.18f); yield return 0; foreach (var k in new[] { 0, 1, 1.5f, 2.5f, 3, 3.5f }) { Strum(At(o + k), c, k % 1 > 0, 0.45f, 0.13f); yield return 0; }
                }
            }
            var q2 = Tune[s]; for (int i = 0; i < q2.Length; i += 3) { Lead(At(q2[i]), q2[i + 1], q2[i + 2] * 0.92f, s == 0 ? 0.15f : 0.12f); yield return 0; }
            float top = 0; for (int i = 0; i < d.Length; i++) top = Mathf.Max(top, Mathf.Abs(d[i])); yield return 0; float gain = 0.82f / Mathf.Max(0.01f, top); for (int i = 0; i < d.Length; i++) d[i] *= gain;
        }
    }
}
