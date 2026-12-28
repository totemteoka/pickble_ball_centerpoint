using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pickle.View
{
    /// Nhạc nền tự soạn: hợp âm nền êm + đàn gõ thưa. Đuôi nốt cuối tràn về đầu nên vòng lặp liền mạch.
    public static class Music
    {
        public const int SR = 22050; const float Beat = 60f / 76f; const int Bars = 16;
        public static readonly int Length = (int)(Bars * 4 * Beat * SR);
        // mỗi ô: nốt trầm rồi bốn nốt hợp âm (số nốt MIDI)
        static readonly int[][] Chords =
        {
            new[] { 41, 57, 60, 64, 67 }, new[] { 45, 55, 60, 64, 67 }, new[] { 38, 57, 60, 64, 65 }, new[] { 46, 58, 62, 65, 69 },
            new[] { 41, 57, 60, 64, 67 }, new[] { 40, 55, 60, 62, 67 }, new[] { 38, 57, 60, 64, 65 }, new[] { 36, 55, 58, 62, 65 },
            new[] { 46, 58, 62, 65, 69 }, new[] { 45, 57, 60, 64, 67 }, new[] { 43, 58, 62, 65, 69 }, new[] { 36, 58, 62, 64, 69 },
            new[] { 41, 57, 60, 64, 67 }, new[] { 38, 57, 60, 65, 69 }, new[] { 43, 58, 62, 65, 69 }, new[] { 36, 55, 58, 64, 67 },
        };
        // giai điệu: (phách tính từ đầu bài, nốt); thưa, chỉ nốt ngũ cung Fa trưởng
        static readonly float[] Tune =
        {
            0,72, 1.5f,76.0f, 2.5f,79,  5,76, 6.5f,74,  8,77, 9.5f,76, 10.5f,72,  13,74, 14.5f,77,
            16,81, 17.5f,79, 19,76,  21,74, 22.5f,72,  24,77, 25,76, 26.5f,72,  29,70, 30.5f,74,
            32,77, 34,81, 35.5f,82,  36.5f,79, 38.5f,76,  40,77, 41.5f,74, 43,77,  45,76, 46.5f,72,
            48,72, 49.5f,76, 50.5f,79, 52,81, 54.5f,77,  56,74, 57.5f,77, 59,74,  61,72, 62.5f,70,
        };
        static float Hz(float n) => 440f * Mathf.Pow(2, (n - 69) / 12f);

        /// Tính dần từng nốt, trả về sau mỗi nốt để người gọi chia nhỏ ra nhiều khung hình. d: trái phải xen kẽ.
        public static IEnumerable<float> Render(float[] d)
        {
            for (int b = 0; b < Bars; b++)
            {
                var c = Chords[b]; float at = b * 4 * Beat;
                Pad(d, at, c[0], 0.10f, 0); yield return 0;
                for (int i = 1; i < 5; i++) { Pad(d, at, c[i], 0.034f, (i - 2.5f) * 0.4f); yield return 0; }
                // rải hợp âm rất khẽ
                for (int i = 0; i < 6; i++) if ((b * 5 + i * 3) % 7 != 0) { Pluck(d, at + (0.5f + i * 0.5f) * Beat, c[1 + (i * 3 + b) % 4] + 12, 0.028f + 0.010f * ((i + b) % 3), i % 2 == 0 ? -0.5f : 0.5f); yield return 0; }
            }
            for (int i = 0; i < Tune.Length; i += 2)
            {
                float t = Tune[i] * Beat, v = 0.095f + 0.02f * Mathf.Sin(i * 1.7f), p = 0.25f * Mathf.Sin(i * 0.9f);
                Pluck(d, t, Tune[i + 1], v, p); Pluck(d, t + Beat * 0.75f, Tune[i + 1], v * 0.28f, -0.6f); Pluck(d, t + Beat * 1.5f, Tune[i + 1], v * 0.12f, 0.6f); yield return 0;
            }
        }
        /// Tiếng nền: hai dao động lệch nhau một chút, vào và ra chậm, gối lên ô kế tiếp.
        static void Pad(float[] d, float at, int note, float g, float pan)
        {
            float len = 4 * Beat + 1.6f; int n = (int)(len * SR), o = (int)(at * SR);
            for (int v = 0; v < 2; v++)
            {
                float w = 6.28318f * Hz(note) * (v == 0 ? 0.9988f : 1.0012f) / SR, c = 2 * Mathf.Cos(w), a = 0, a1 = -Mathf.Sin(w), c2 = 2 * Mathf.Cos(2 * w), e = 0, e1 = -Mathf.Sin(2 * w), L = g * (v == 0 ? 0.65f : 0.35f) * (1 - pan * 0.5f), R = g * (v == 0 ? 0.35f : 0.65f) * (1 + pan * 0.5f);
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)SR, k = Mathf.Min(1, Mathf.Min(t / 1.4f, (len - t) / 1.6f)); k = k * k * (3 - 2 * k);
                    float y = (a + 0.16f * e) * k, x = c * a - a1; a1 = a; a = x; x = c2 * e - e1; e1 = e; e = x;
                    int q = (o + i) % Length * 2; d[q] += y * L; d[q + 1] += y * R;
                }
            }
        }
        /// Tiếng đàn gõ gỗ mềm: âm chính ngân dài, hoạ âm tắt nhanh.
        static void Pluck(float[] d, float at, float note, float g, float pan)
        {
            int n = (int)(1.9f * SR), o = (int)(at * SR); float w = 6.28318f * Hz(note) / SR, L = g * (1 - pan * 0.6f), R = g * (1 + pan * 0.6f), c = 2 * Mathf.Cos(w), a = 0, a1 = -Mathf.Sin(w), c2 = 2 * Mathf.Cos(3 * w), e = 0, e1 = -Mathf.Sin(3 * w), k1 = 1, k2 = 1, m1 = Mathf.Exp(-2.9f / SR), m2 = Mathf.Exp(-13f / SR);
            for (int i = 0; i < n; i++)
            {
                float y = (a * k1 + 0.10f * e * k2) * Mathf.Min(1, i / 130f) * Mathf.Min(1, (n - i) / 3000f), x = c * a - a1; a1 = a; a = x; x = c2 * e - e1; e1 = e; e = x; k1 *= m1; k2 *= m2;
                int q = (o + i) % Length * 2; d[q] += y * L; d[q + 1] += y * R;
            }
        }
    }
}
