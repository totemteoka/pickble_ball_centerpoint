using UnityEngine;

namespace Pickle.View
{
    /// Tóc là một khối nặn: chân tóc, độ phồng và lọn chải đi theo từng kiểu.
    public static partial class HumanBuilder
    {
        static void HairShell(MeshKit k, Look L, bool fem, Color32 hair)
        {
            const int seg = 64, rows = 40; int h0 = k.v.Count; var st = L.hairStyle; bool open = L.Open, afro = st == Hair.Afro, curls = st == Hair.Curls, hawk = st == Hair.Mohawk, shorty = st == Hair.Short && !fem, tied = st == Hair.Pony || st == Hair.Bun || st == Hair.Twin;
            bool band = L.hat == Hat.Band || L.hat == Hat.Visor; int cut = L.cut; var hi = Color32.Lerp(hair, MeshKit.Hex(0xB98A5A), 0.24f); var dark = Color32.Lerp(hair, Color.black, 0.30f); var skin = MeshKit.Hex(L.skin); var tie = new Vector3(0, 0.42f, -0.907f);
            Vector3 D(int i, int j) { float th = Mathf.PI * j / rows, ph = Mathf.PI * 2 * (i % seg) / seg; return new Vector3(Mathf.Sin(th) * Mathf.Sin(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Cos(ph)); }
            float Front(float x)
            {   // chân tóc trước trán
                if (!open) return fem ? 0.66f : 0.64f; if (afro || curls) return 0.50f; if (band && cut != 2) return fem ? 0.72f - 0.34f * Ease(0.60f, 0.95f, Mathf.Abs(x)) : 0.72f; if (fem) return band ? 0.60f : tied ? 0.66f - 0.20f * Ease(0.10f, 0.75f, Mathf.Abs(x - 0.22f)) - 0.14f * Ease(0.5f, 0.9f, Mathf.Abs(x)) : 0.64f - 0.34f * Ease(0.12f, 0.80f, Mathf.Abs(x - 0.20f));
                if (shorty && cut == 2) return (band ? 0.70f : 0.44f) + 0.030f * Mathf.Sin(x * 24); return 0.56f - 0.05f * x * x;
            }
            float Line(Vector3 d) { float f = Front(d.x); return d.y - (d.z > 0.35f ? f : d.z > -0.05f ? Mathf.Lerp(-0.02f, f, Ease(-0.05f, 0.35f, d.z)) : Mathf.Lerp(-0.66f, -0.02f, Mathf.InverseLerp(-0.75f, -0.05f, d.z))); }
            for (int j = 0; j <= rows; j++) for (int i = 0; i <= seg; i++)
            {
                var d = D(i, j); float line = Line(d), top = Ease(0.34f, 0.80f, d.y), puff, g, side = 1 - Ease(0.05f, 0.52f, d.y); var up = Vector3.zero; Color32 co = hair;
                if (afro) { puff = 0.044f + 0.016f * Mathf.PerlinNoise(d.x * 7 + 20, d.y * 7 + d.z * 5 + 20); g = Mathf.PerlinNoise(d.x * 16 + 40, d.y * 16 + d.z * 9 + 40) * 2 - 1; puff += g * 0.004f; }
                else if (curls) { puff = 0.006f + 0.008f * top; g = 0; }
                else if (hawk) { puff = 0.002f; g = 0; co = Color32.Lerp(hair, skin, 0.30f); }
                else if (shorty && cut == 0)
                {   // hai bên cạo mờ, mái vuốt cao ra sau
                    float q = Mathf.Exp(-Mathf.Pow((d.z - 0.46f) / 0.42f, 2)) * (band ? 0.35f : 1); g = Mathf.Sin(d.x * 30 + d.z * 3); puff = 0.003f + top * (0.014f + 0.026f * q) + top * g * 0.0022f; up = new Vector3(0, 0.014f * q * top, -0.010f * q * top); co = Color32.Lerp(hair, skin, 0.34f * side);
                }
                else if (shorty && cut == 1)
                {   // rẽ ngôi lệch
                    float part = Mathf.Abs(d.x + 0.38f); g = Mathf.Sin(d.z * 24 + d.x * 7); puff = 0.007f + top * (0.012f + 0.014f * Ease(-0.38f, 0.35f, d.x) * Ease(1.0f, 0.55f, d.x)) * Ease(0, 0.16f, part) + top * g * 0.0020f; co = Color32.Lerp(hair, skin, 0.14f * side); if (d.z > 0) up = new Vector3(0, 0.006f * top, 0.004f * top);
                }
                else if (shorty) { g = Mathf.Sin(d.x * 22 + Mathf.Sin(d.z * 9) * 1.6f) * Mathf.Cos(d.z * 13 + d.x * 4); puff = 0.007f + 0.010f * top + 0.0046f * g * Mathf.Max(top, 0.25f); co = Color32.Lerp(hair, skin, 0.20f * side); }
                else if (tied)
                {   // chải về chỗ buộc
                    var v = d - tie * Vector3.Dot(d, tie); float a = Mathf.Atan2(v.x, v.y); g = Mathf.Sin(a * 22); puff = 0.0095f + 0.006f * top + 0.0017f * g * Ease(0.05f, 0.4f, v.magnitude);
                }
                else { float part = Mathf.Abs(d.x - 0.20f); g = Mathf.Sin(Mathf.Atan2(d.x - 0.2f, d.z + 0.3f) * 16); puff = 0.0115f + 0.008f * top * Ease(0, 0.14f, part) + 0.0018f * g; }
                if (!open) puff *= afro || curls ? 0.25f : d.y > 0.35f ? 0.25f : 0.8f; else if (band && d.y > 0.25f && d.y < 0.72f) puff *= afro ? 0.35f : 0.5f;
                float m = Ease(0, fem && open ? 0.13f : 0.17f, line); k.color = Color32.Lerp(Color32.Lerp(co, g > 0 ? hi : dark, Mathf.Abs(g) * 0.45f), dark, 0.25f * (1 - m)); k.V(HeadShape(d, fem) + d * Mathf.Lerp(-0.005f, puff, m) + (open ? up * m : Vector3.zero));
            }
            for (int j = 0; j < rows; j++) for (int i = 0; i < seg; i++)
            { if (Line(D(i, j)) < -0.07f && Line(D(i, j + 1)) < -0.07f && Line(D(i + 1, j)) < -0.07f && Line(D(i + 1, j + 1)) < -0.07f) continue; int a = h0 + j * (seg + 1) + i; k.Quad(a, a + seg + 1, a + seg + 2, a + 1); }
            if (curls) for (int n = 0; n < 110; n++)
            {   // từng lọn xoăn rải đều trên sọ
                float y = 1 - (n + 0.5f) * 2f / 110, a = n * 2.39996f, r = Mathf.Sqrt(1 - y * y); var d = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); if (Line(d) < 0.05f || !open && y > 0.3f || band && y > 0.30f && y < 0.66f) continue;
                float t = Ease(0.1f, 0.7f, y), s = Mathf.Lerp(0.011f, 0.0185f, t) * (0.88f + 0.24f * Mathf.PerlinNoise(n * 0.7f, 3)); k.color = Color32.Lerp(hair, n % 3 == 0 ? hi : n % 3 == 1 ? dark : hair, 0.4f); k.Ellipsoid(HeadShape(d, fem) + d * Mathf.Lerp(0.004f, 0.016f, t), Vector3.one * s, 8, 6);
            }
        }
    }
}
