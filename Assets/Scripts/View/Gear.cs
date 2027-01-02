using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Phụ kiện đeo thêm, theo đúng thứ tự id trong cửa hàng.
    public enum Extra { None = -1, Shades, Glasses, Goggles, Sleeve, Knee, Chain, Phones, Wings }

    /// Giày, mũ kiểu mới, phụ kiện và hoạ tiết in trên áo, vợt. Tất cả tự vẽ bằng code.
    public static partial class HumanBuilder
    {
        static Color32 X(int h) => MeshKit.Hex(h);
        static Color32 Dark(Color32 c, float k) => Color32.Lerp(c, Color.black, k);

        // ---------- Giày ----------
        /// 0 giày sân, 1 đế dày, 2 cổ cao, 3 dệt ôm chân, 4 đế phát sáng, 5 đế cao su nâu, 6 đen trắng, 7 mạ vàng.
        static void Shoe(MeshKit k, Look L, int side, float x, int shn, int ft, bool fem)
        {
            int m = L.shoeModel; BoneWeight O(int b) => MeshKit.One(b); float fs = fem ? 0.88f : 1, fy = fem ? 0.94f : 1, cx = x + side * 0.006f; var fwd = Quaternion.Euler(-90, 0, 0);
            Color32 up = X(L.shoe), trim = X(L.shoe2), sole = X(0xFAFAF7), sock = X(L.sock), toe = trim, heel = trim, lace = X(0xFFFFFF), tread = X(0xD8D8D2);
            float thick = 1; bool high = false, laces = true;
            switch (m)
            {
                case 1: thick = 1.75f; toe = Color32.Lerp(up, trim, 0.35f); tread = trim; break;
                case 2: high = true; toe = X(0xFAFAF7); break;
                case 3: laces = false; toe = up; heel = Dark(up, 0.12f); sock = up; break;
                case 4: sole = trim; tread = Dark(trim, 0.25f); toe = Dark(up, 0.1f); thick = 1.25f; break;
                case 5: sole = X(0xB98550); tread = X(0x8E6238); break;
                case 6: toe = heel = trim; break;
                case 7: sole = X(0x2A2118); tread = X(0xE0B040); toe = Color32.Lerp(up, Color.white, 0.25f); lace = X(0x2A2118); break;
            }
            float lift = (thick - 1) * 0.014f, top = fem ? 0.155f : 0.185f; if (m == 3) top = 0.150f;
            k.Loft(new[] { new Ring(new Vector3(x, top, -0.002f), 0.037f, 0.040f, sock, O(shn)), new Ring(new Vector3(x, top - 0.012f, -0.002f), 0.0385f, 0.0415f, m == 3 ? Dark(up, 0.2f) : X(L.sock), O(shn)), new Ring(new Vector3(x, 0.13f, 0), 0.037f, 0.040f, sock, O(shn)), new Ring(new Vector3(x, 0.07f, 0), 0.040f, 0.045f, sock, O(ft)) }, 12);
            k.bone = O(ft);
            Ring S(float z, float y, float rx, float ry, Color32 c) => new Ring(new Vector3(cx, y + lift, z * fs), rx * fs, ry * fy, c, O(ft), 0.25f) { q = fwd };
            k.Loft(new[] { S(-0.085f, 0.055f, 0.018f, 0.026f, heel), S(-0.078f, 0.058f, 0.034f, 0.046f, heel), S(-0.050f, 0.061f, 0.040f, 0.052f, heel), S(-0.048f, 0.061f, 0.040f, 0.052f, up), S(0.02f, 0.060f, 0.044f, 0.052f, up), S(0.075f, 0.048f, 0.047f, 0.038f, up), S(0.118f, 0.042f, 0.046f, 0.031f, up), S(0.120f, 0.042f, 0.046f, 0.031f, toe), S(0.165f, 0.034f, 0.032f, 0.020f, toe), S(0.178f, 0.030f, 0.012f, 0.008f, toe) }, 14);
            Ring B(float z, float y, float rx, float ry, Color32 c, float dy) => new Ring(new Vector3(cx, y * thick + dy, z * fs), rx * fs, ry * thick, c, O(ft), 0.25f) { q = fwd };
            k.Loft(new[] { B(-0.094f, 0.013f, 0.022f, 0.012f, sole, 0), B(-0.076f, 0.014f, 0.041f, 0.014f, sole, 0), B(0.03f, 0.013f, 0.047f, 0.013f, sole, 0), B(0.12f, 0.014f, 0.050f, 0.013f, sole, 0), B(0.175f, 0.018f, 0.033f, 0.011f, sole, 0), B(0.189f, 0.022f, 0.012f, 0.006f, sole, 0) }, 12);
            k.Loft(new[] { B(-0.088f, 0.004f, 0.024f, 0.005f, tread, 0), B(-0.07f, 0.004f, 0.042f, 0.005f, tread, 0), B(0.12f, 0.004f, 0.051f, 0.005f, tread, 0), B(0.172f, 0.006f, 0.032f, 0.005f, tread, 0) }, 10);
            // cổ giày, lưỡi gà, dây, vệt bên hông
            BoneWeight mix = MeshKit.Mix(shn, ft, 0.45f); float col = high ? 0.168f : 0.112f; Color32 cuff = m == 6 || m == 5 ? trim : Dark(up, 0.12f);
            if (high) k.Loft(new[] { new Ring(new Vector3(x, col + lift, -0.004f), 0.040f, 0.044f, Dark(up, 0.35f), O(shn)), new Ring(new Vector3(x, col + lift, -0.004f), 0.0475f, 0.052f, trim, O(shn)), new Ring(new Vector3(x, col - 0.016f + lift, -0.004f), 0.048f, 0.053f, up, O(shn)), new Ring(new Vector3(x, 0.115f + lift, 0), 0.0465f * fs, 0.054f * fs, up, mix), new Ring(new Vector3(x, 0.075f + lift, 0.004f), 0.044f * fs, 0.060f * fs, up, O(ft)) }, 14, false, false);
            else k.Loft(new[] { new Ring(new Vector3(x, col + lift, -0.006f), 0.037f * fs, 0.043f * fs, Dark(cuff, 0.4f), mix), new Ring(new Vector3(x, col + 0.004f + lift, -0.006f), 0.043f * fs, 0.050f * fs, cuff, mix), new Ring(new Vector3(x, 0.085f + lift, -0.003f), 0.0445f * fs, 0.056f * fs, cuff, O(ft)) }, 14, false, false);
            k.bone = O(ft); if (laces)
            {
                k.color = m == 7 ? up : Color32.Lerp(up, Color.white, 0.35f); k.Ellipsoid(new Vector3(cx, 0.112f + lift, 0.040f * fs), new Vector3(0.022f, 0.014f, 0.030f) * fs, 8, 5, Quaternion.Euler(28, 0, 0));
                k.color = lace; for (int i = 0; i < 4; i++) { float z = 0.030f + i * 0.019f, y = Mathf.Lerp(0.1185f, 0.0835f, i / 3f) * (fem ? 0.96f : 1) + lift; k.Tube(new[] { new Vector3(cx - 0.021f * fs, y - 0.006f, z * fs), new Vector3(cx, y + 0.003f, (z + 0.003f) * fs), new Vector3(cx + 0.021f * fs, y - 0.006f, z * fs) }, _ => 0.0032f, 5); }
            }
            k.color = trim; if (m != 3) for (int e = -1; e <= 1; e += 2) k.Ellipsoid(new Vector3(cx + e * 0.0430f * fs, 0.055f + lift, 0.012f * fs), new Vector3(0.0045f, 0.0085f, 0.040f) * fs, 8, 5, Quaternion.Euler(-14, 0, 0));
            else for (int i = 0; i < 3; i++) k.Loft(new[] { S(-0.02f + i * 0.045f, 0.0615f - i * 0.006f, 0.0445f + i * 0.001f, 0.0530f - i * 0.0065f, trim), S(-0.012f + i * 0.045f, 0.061f - i * 0.006f, 0.0448f + i * 0.001f, 0.0522f - i * 0.0065f, trim) }, 14, false, false);
        }

        // ---------- Mũ kiểu mới ----------
        static void Brim(MeshKit k, Color32 hc, bool back)
        {
            var hd = Dark(hc, 0.16f); int n0 = k.v.Count;
            for (int under = 0; under < 2; under++)
            {
                int s1 = k.v.Count; k.color = under == 0 ? hc : hd; float dy = under * -0.004f;
                for (int i = 0; i <= 16; i++) { float a = Mathf.Lerp(-1.15f, 1.15f, i / 16f), x = Mathf.Sin(a), z = Mathf.Cos(a); k.V(new Vector3(x * 0.086f, 1.704f - x * x * 0.004f + dy, 0.002f + z * 0.108f)); k.V(new Vector3(x * 0.082f, 1.701f - x * x * 0.018f + dy, 0.032f + z * (back ? 0.128f : 0.150f))); }
                for (int i = 0; i < 16; i++) { int a = s1 + i * 2; if (under == 0) k.Quad(a, a + 1, a + 3, a + 2); else k.Quad(a + 2, a + 3, a + 1, a); }
            }
            for (int i = n0; i < k.v.Count; i++) { var p = k.v[i]; p.y += 0.012f + Mathf.Max(0, p.z) * 0.06f; k.v[i] = back ? new Vector3(-p.x, p.y - 0.018f, -p.z + 0.004f) : p; }
        }

        static void MoreHats(MeshKit k, Look L)
        {
            var hc = X(L.hatCol); var hd = Dark(hc, 0.16f); var q = Quaternion.Euler(-9, 0, 0);
            Ring W(float y, float z, float a, float b, Color32 c, bool tilt = false) => new Ring(new Vector3(0, y, z), a, b, c, k.bone) { q = tilt ? q : Quaternion.identity };
            switch (L.hat)
            {
                case Hat.Visor:
                    k.Loft(new[] { W(1.752f, 0, 0.078f, 0.100f, hc, true), W(1.748f, 0.002f, 0.086f, 0.109f, hc, true), W(1.716f, 0.004f, 0.0885f, 0.1115f, hc, true), W(1.708f, 0.004f, 0.081f, 0.104f, hd, true) }, 24, false, false); Brim(k, hc, false); break;
                case Hat.Back:
                    k.Loft(new[] { W(1.800f, -0.002f, 0.014f, 0.016f, hd), W(1.795f, -0.002f, 0.040f, 0.050f, hc), W(1.774f, 0, 0.068f, 0.086f, hc), W(1.742f, 0.002f, 0.085f, 0.107f, hc), W(1.712f, 0.002f, 0.089f, 0.113f, hd), W(1.714f, 0.002f, 0.080f, 0.102f, hd) }, 22, true, false); Brim(k, hc, true); break;
                case Hat.Bucket:
                    k.Loft(new[] { W(1.808f, -0.002f, 0.010f, 0.012f, hc), W(1.807f, -0.002f, 0.062f, 0.078f, hc), W(1.798f, -0.002f, 0.074f, 0.092f, hc), W(1.745f, 0, 0.089f, 0.112f, hc), W(1.742f, 0, 0.0905f, 0.1135f, hd), W(1.730f, 0, 0.0925f, 0.1155f, hd), W(1.727f, 0, 0.0935f, 0.1165f, hc), W(1.694f, 0.002f, 0.130f, 0.158f, hc), W(1.690f, 0.002f, 0.131f, 0.159f, hd), W(1.692f, 0.002f, 0.126f, 0.154f, hd), W(1.722f, 0, 0.088f, 0.110f, hd) }, 24, true, false); break;
                case Hat.Pickle:
                {
                    var hi = Color32.Lerp(hc, X(0xE8F28A), 0.45f); k.Loft(new[] { W(1.985f, -0.030f, 0.008f, 0.008f, hd), W(1.978f, -0.028f, 0.032f, 0.034f, hc), W(1.945f, -0.020f, 0.058f, 0.063f, hc), W(1.890f, -0.010f, 0.076f, 0.086f, hc), W(1.825f, -0.003f, 0.086f, 0.102f, hc), W(1.760f, 0, 0.092f, 0.114f, hc), W(1.722f, 0.003f, 0.094f, 0.118f, hd), W(1.706f, 0.004f, 0.093f, 0.117f, hd), W(1.708f, 0.004f, 0.080f, 0.102f, hd) }, 22, true, false);
                    k.color = hi; for (int i = 0; i < 22; i++) { float a = i * 2.4f, y = Mathf.Lerp(1.75f, 1.93f, i / 21f), r = Mathf.Lerp(0.090f, 0.062f, (y - 1.75f) / 0.18f); k.Ellipsoid(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r * 1.18f - (y - 1.75f) * 0.1f), Vector3.one * 0.0085f, 6, 4); }
                    k.color = X(0xF6DC2E); k.Ellipsoid(new Vector3(0, 1.800f, 0.100f), new Vector3(0.026f, 0.026f, 0.012f), 12, 7); k.color = X(0x9A7A10); foreach (var h in new[] { new Vector2(0, 0), new Vector2(0.011f, 0.007f), new Vector2(-0.011f, 0.007f), new Vector2(0.007f, -0.011f), new Vector2(-0.007f, -0.011f) }) k.Ellipsoid(new Vector3(h.x, 1.800f + h.y, 0.1105f), new Vector3(0.0032f, 0.0032f, 0.0016f), 6, 4); break;
                }
                case Hat.Crown:
                {
                    int n = 20, s0 = k.v.Count; for (int inside = 0; inside < 2; inside++) for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n, c = Mathf.Cos(a), s = Mathf.Sin(a), up = i % 4 == 0 ? 0.075f : i % 2 == 0 ? 0.046f : 0.030f, w = inside == 0 ? 1 : 0.95f; k.color = inside == 0 ? hc : hd; k.V(new Vector3(c * 0.079f * w, 1.752f, s * 0.099f * w)); k.color = Color32.Lerp(hc, Color.white, inside == 0 ? 0.25f : 0); k.V(new Vector3(c * 0.088f * w, 1.752f + up, s * 0.108f * w)); }
                    for (int i = 0; i < n; i++) { int a = s0 + i * 2, b = s0 + (n + 1 + i) * 2; k.Quad(a, a + 1, a + 3, a + 2); k.Quad(b + 2, b + 3, b + 1, b); }
                    k.Loft(new[] { W(1.772f, 0, 0.083f, 0.103f, hc), W(1.768f, 0, 0.087f, 0.107f, hc), W(1.752f, 0, 0.086f, 0.106f, hd), W(1.748f, 0, 0.080f, 0.100f, hd) }, 24, false, false); int[] gem = { 0xE0243C, 0x2F8FE0, 0x2EB86A, 0xE0243C, 0x2F8FE0 };
                    for (int i = 0; i < 5; i++) { float a = Mathf.PI / 2 + i * Mathf.PI * 2 / 5; k.color = X(gem[i]); k.Ellipsoid(new Vector3(Mathf.Cos(a) * 0.088f, 1.770f, Mathf.Sin(a) * 0.108f), Vector3.one * 0.0085f, 8, 6); }
                    for (int i = 0; i < n; i += 4) { float a = i * Mathf.PI * 2 / n; k.color = X(0xFFF6D8); k.Ellipsoid(new Vector3(Mathf.Cos(a) * 0.088f, 1.830f, Mathf.Sin(a) * 0.108f), Vector3.one * 0.0065f, 8, 5); } break;
                }
                case Hat.Cat: case Hat.Bunny:
                {
                    var pink = X(0xF6A6BC); k.color = Dark(hc, 0.3f); var arc = new Vector3[9]; for (int i = 0; i < 9; i++) { float a = Mathf.Lerp(-0.15f, Mathf.PI + 0.15f, i / 8f); arc[i] = new Vector3(Mathf.Cos(a) * 0.092f, 1.670f + Mathf.Sin(a) * 0.120f, 0.004f); } k.Tube(arc, _ => 0.0060f, 6);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        if (L.hat == Hat.Cat) { var r = Quaternion.Euler(0, 0, -s * 24); Ring E(float h, float a, float b, Color32 c, float dz) => new Ring(new Vector3(s * 0.052f, 1.762f, dz) + r * new Vector3(0, h, 0), a, b, c, k.bone) { q = r }; k.Loft(new[] { E(0.078f, 0.003f, 0.003f, hc, 0), E(0.060f, 0.013f, 0.008f, hc, 0), E(0.030f, 0.025f, 0.013f, hc, 0), E(0, 0.034f, 0.018f, hc, 0) }, 12); k.Loft(new[] { E(0.060f, 0.002f, 0.002f, pink, 0.007f), E(0.034f, 0.013f, 0.008f, pink, 0.008f), E(0.010f, 0.021f, 0.011f, pink, 0.010f) }, 10); }
                        else { var r = Quaternion.Euler(s < 0 ? -6 : 4, 0, -s * 11); k.color = hc; k.Ellipsoid(new Vector3(s * 0.052f, 1.868f, -0.004f), new Vector3(0.024f, 0.095f, 0.013f), 12, 10, r); k.color = pink; k.Ellipsoid(new Vector3(s * 0.052f, 1.866f, 0.004f), new Vector3(0.014f, 0.074f, 0.010f), 10, 8, r); }
                    }
                    break;
                }
                case Hat.Flower:
                {
                    int[] pet = { 0xF78FB0, 0xFFFFFF, 0xF8C84A, 0xE85C7A, 0xB79CF0 }; k.color = X(0x4E8A3A); var ring = new Vector3[17]; for (int i = 0; i < 17; i++) { float a = i * Mathf.PI / 8; ring[i] = new Vector3(Mathf.Cos(a) * 0.087f, 1.742f + Mathf.Sin(a) * -0.006f, Mathf.Sin(a) * 0.108f); } k.Tube(ring, _ => 0.0065f, 6);
                    for (int i = 0; i < 11; i++)
                    {
                        float a = i * Mathf.PI * 2 / 11 + 0.3f; var o = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var at = new Vector3(o.x * 0.092f, 1.745f - o.z * 0.006f, o.z * 0.113f); var r = Quaternion.LookRotation(o + Vector3.up * 0.35f); float z = i % 2 == 0 ? 1 : 0.75f; k.color = X(pet[i % 5]);
                        for (int p = 0; p < 5; p++) { float b = p * Mathf.PI * 2 / 5; k.Ellipsoid(at + r * new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0) * 0.013f * z, new Vector3(0.0105f, 0.0105f, 0.0045f) * z, 6, 4, r); }
                        k.color = X(i % 5 == 2 ? 0xC8641E : 0xF6CF3A); k.Ellipsoid(at + r * new Vector3(0, 0, 0.004f), Vector3.one * 0.0062f * z, 6, 4); k.color = X(0x5E9E48); k.Ellipsoid(at + Vector3.down * 0.013f, new Vector3(0.012f, 0.005f, 0.004f), 6, 4, r);
                    }
                    break;
                }
            }
        }

        // ---------- Phụ kiện ----------
        static void HeadGear(MeshKit k, Look L)
        {
            void Arms(Color32 c, float y) { k.color = c; for (int s = -1; s <= 1; s += 2) k.Tube(new[] { new Vector3(s * 0.054f, y, 0.092f), new Vector3(s * 0.076f, y, 0.060f), new Vector3(s * 0.086f, y - 0.001f, 0.012f), new Vector3(s * 0.084f, y - 0.010f, -0.012f) }, _ => 0.0032f, 6); }
            switch ((Extra)L.extra)
            {
                case Extra.Shades: { var b = X(0x15161A); k.color = b; for (int s = -1; s <= 1; s += 2) { k.Ellipsoid(new Vector3(s * 0.0325f, 1.665f, 0.1000f), new Vector3(0.0270f, 0.0185f, 0.0068f), 14, 8, Quaternion.Euler(0, s * 17, s * -4)); k.color = X(0x3C5878); k.Ellipsoid(new Vector3(s * 0.0325f - 0.006f, 1.671f, 0.1052f), new Vector3(0.0100f, 0.0045f, 0.0025f), 8, 5, Quaternion.Euler(0, s * 17, 18)); k.color = b; } k.Tube(new[] { new Vector3(-0.012f, 1.671f, 0.106f), new Vector3(0, 1.674f, 0.1085f), new Vector3(0.012f, 1.671f, 0.106f) }, _ => 0.0032f, 6); Arms(b, 1.672f); break; }
                case Extra.Glasses: { var b = X(0x2A2420); k.color = b; for (int s = -1; s <= 1; s += 2) { var r = Quaternion.Euler(0, s * 15, 0); var p = new Vector3[17]; for (int i = 0; i < 17; i++) { float a = i * Mathf.PI / 8; p[i] = new Vector3(s * 0.0325f, 1.665f, 0.1035f) + r * new Vector3(Mathf.Cos(a) * 0.0235f, Mathf.Sin(a) * 0.0225f, 0); } k.Tube(p, _ => 0.0026f, 6); } k.Tube(new[] { new Vector3(-0.010f, 1.669f, 0.1075f), new Vector3(0, 1.672f, 0.110f), new Vector3(0.010f, 1.669f, 0.1075f) }, _ => 0.0026f, 6); Arms(b, 1.670f); break; }
                case Extra.Goggles:
                {
                    Color32 f = X(L.shirt2), g = X(0xF08A24), g2 = X(0xF8C050); int s0 = k.v.Count; const int n = 18; float[] y = { 0.024f, 0.019f, 0, -0.017f, -0.022f }, o = { 0.000f, 0.0045f, 0.007f, 0.0045f, 0.000f }; for (int j = 0; j < 5; j++) for (int i = 0; i <= n; i++) { float a = Mathf.Lerp(-1.08f, 1.08f, i / (float)n), nose = j >= 3 ? 0.010f * Mathf.Exp(-a * a * 40) : 0; k.color = j == 0 || j == 4 || i < 1 || i > n - 1 ? f : j == 1 ? g2 : g; k.V(new Vector3(Mathf.Sin(a) * (0.0845f + o[j]), 1.666f + y[j] + nose, 0.004f + Mathf.Cos(a) * (0.0985f + o[j]))); }
                    for (int j = 0; j < 4; j++) for (int i = 0; i < n; i++) { int a = s0 + j * (n + 1) + i; k.Quad(a, a + n + 1, a + n + 2, a + 1); }
                    k.color = f; for (int s = -1; s <= 1; s += 2) k.Tube(new[] { new Vector3(s * 0.076f, 1.667f, 0.050f), new Vector3(s * 0.089f, 1.670f, 0.005f), new Vector3(s * 0.084f, 1.676f, -0.055f), new Vector3(s * 0.045f, 1.682f, -0.104f), new Vector3(0, 1.684f, -0.115f) }, _ => 0.0065f, 6); break;
                }
                case Extra.Phones:
                {
                    var c = X(L.shirt2); k.color = X(0x26282E); var p = new Vector3[11]; for (int i = 0; i < 11; i++) { float a = Mathf.PI * i / 10; p[i] = new Vector3(Mathf.Cos(a) * 0.098f, 1.668f + Mathf.Sin(a) * 0.140f, -0.004f); } k.Tube(p, _ => 0.0085f, 8);
                    for (int s = -1; s <= 1; s += 2) { k.color = X(0x26282E); k.Ellipsoid(new Vector3(s * 0.089f, 1.655f, -0.002f), new Vector3(0.014f, 0.035f, 0.030f), 12, 8); k.color = c; k.Ellipsoid(new Vector3(s * 0.099f, 1.655f, -0.002f), new Vector3(0.012f, 0.028f, 0.024f), 12, 8); } break;
                }
            }
        }

        /// Kiểu tóc của nhân vật tự tạo.
        static void MoreHair(MeshKit k, Look L, bool fem, Color32 hair)
        {
            k.color = hair; k.bone = MeshKit.One(Head); var hi = Color32.Lerp(hair, X(0x7A5A40), 0.18f);
            if (L.hairStyle == Hair.Bob) for (int i = 0; i < 31; i++)
                {   // tóc ngang cằm: các lọn mảnh phủ chồng lên nhau, đuôi cong vào trong
                    float a = Mathf.Lerp(56, 304, i / 30f) * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a), side = Mathf.Abs(s), end = 1.556f + 0.006f * side + 0.004f * Mathf.Sin(i * 2.3f); k.color = Color32.Lerp(hair, hi, 0.5f + 0.5f * Mathf.Sin(i * 1.9f)); bool open = L.Open;
                    k.Tube(new[] { new Vector3(s * (open ? 0.045f : 0.066f), open ? 1.765f : 1.706f, c * (open ? 0.055f : 0.080f)), new Vector3(s * 0.078f, open ? 1.715f : 1.690f, c * 0.094f + 0.004f), new Vector3(s * 0.085f, 1.655f, c * 0.103f + 0.004f), new Vector3(s * 0.085f, 1.608f, c * 0.101f + 0.003f), new Vector3(s * 0.078f, 1.574f, c * 0.092f + 0.003f), new Vector3(s * 0.066f, end, c * 0.078f + 0.004f) }, q => 0.0185f * (1 - 0.30f * q * q), 8);
                }
            else if (L.hairStyle == Hair.Twin) for (int s = -1; s <= 1; s += 2)
                {
                    k.color = X(L.hatCol); k.Ellipsoid(new Vector3(s * 0.088f, 1.735f, -0.045f), Vector3.one * 0.021f, 10, 7); k.color = hair;
                    k.Tube(new[] { new Vector3(s * 0.070f, 1.738f, -0.038f), new Vector3(s * 0.112f, 1.742f, -0.052f), new Vector3(s * 0.136f, 1.705f, -0.060f), new Vector3(s * 0.140f, 1.640f, -0.062f), new Vector3(s * 0.134f, 1.565f, -0.058f), new Vector3(s * 0.122f, 1.500f, -0.050f) }, q => q < 0.12f ? 0.016f : 0.034f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.26f, 0.96f, q)), 10, null, q => q < 0.4f ? MeshKit.One(Head) : MeshKit.Mix(Head, Po1, 0.35f * (q - 0.4f)));
                }
            else if (L.hairStyle == Hair.Mohawk && L.Open) for (int i = 0; i < 12; i++)
                {   // mào dựng từ trán ra gáy
                    float a = Mathf.Lerp(58, -62, i / 11f) * Mathf.Deg2Rad, h = 0.058f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.22f, 0.86f, i / 11f)); var d = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)); var o = HeadShape(d, fem); k.color = i % 2 == 0 ? hair : hi;
                    k.Tube(new[] { o - d * 0.006f, o + d * h * 0.55f + Vector3.back * 0.004f, o + d * h + Vector3.back * 0.014f }, q => 0.0185f * (1 - 0.80f * q * q), 7);
                }
            k.color = hair;
        }

        static void BodyGear(MeshKit k, Look L, bool fem)
        {
            BoneWeight O(int b) => MeshKit.One(b); BoneWeight M(int a, int b, float x) => MeshKit.Mix(a, b, x); float r = (fem ? 0.78f : 1.06f) * L.bulk; var c = X(L.shirt2);
            switch ((Extra)L.extra)
            {
                case Extra.Sleeve: if (!L.longSleeve)
                    {   // ống tay nén bên tay cầm vợt
                        float x = fem ? FemShoulder : ManShoulder, z = -0.005f, t = 0.0022f; var d = Color32.Lerp(c, Color.white, 0.55f); Ring A(float y, float a, float b, Color32 co, BoneWeight w) => new Ring(new Vector3(x, y, z), a * r + t, b * r + t, co, w);
                        k.Loft(new[] { A(1.235f, 0.046f, 0.049f, d, O(UaR)), A(1.215f, 0.0455f, 0.0485f, d, O(UaR)), A(1.213f, 0.0455f, 0.0485f, c, O(UaR)), A(1.18f, 0.041f, 0.043f, c, M(UaR, FaR, 0.10f)), A(1.145f, 0.038f, 0.040f, c, M(UaR, FaR, 0.32f)), A(1.125f, 0.038f, 0.040f, c, M(UaR, FaR, 0.5f)), A(1.105f, 0.039f, 0.040f, c, M(UaR, FaR, 0.68f)), A(1.05f, 0.041f, 0.040f, c, O(FaR)), A(0.97f, 0.034f, 0.033f, c, O(FaR)), A(0.918f, 0.028f, 0.0255f, c, O(FaR)), A(0.916f, 0.028f, 0.0255f, d, O(FaR)), A(0.902f, 0.0265f, 0.024f, d, O(FaR)) }, 14, false, false);
                    }
                    break;
                case Extra.Knee:
                    for (int side = -1; side <= 1; side += 2)
                    {
                        int th = side < 0 ? ThL : ThR, sh = th + 1; float x = 0.092f * side, g = L.longPants && !fem ? 1.42f : (fem ? 0.88f : 1.07f) * L.bulk; var d = X(0x24262C); Ring K(float y, float a, float b, Color32 co, float w) => new Ring(new Vector3(x, y, 0.007f), a * g + 0.003f, b * g + 0.003f, co, w >= 1 ? O(sh) : M(th, sh, w));
                        k.Loft(new[] { K(0.562f, 0.0535f, 0.0585f, d, 0.12f), K(0.555f, 0.0545f, 0.0595f, d, 0.15f), K(0.52f, 0.052f, 0.058f, d, 0.35f), K(0.49f, 0.051f, 0.056f, d, 0.6f), K(0.455f, 0.050f, 0.053f, d, 0.88f), K(0.435f, 0.0515f, 0.055f, d, 1), K(0.428f, 0.0505f, 0.054f, d, 1) }, 14, false, false);
                        k.bone = M(th, sh, 0.5f); k.color = c; k.Ellipsoid(new Vector3(x, 0.497f, 0.052f * g + 0.008f), new Vector3(0.034f, 0.044f, 0.013f), 12, 8);
                    }
                    break;
                case Extra.Chain:
                {
                    k.bone = O(Chest); k.color = X(0xF0BE3C); float lo = fem ? 1.352f : 1.345f, zf = fem ? 0.1125f : 0.123f * L.bulk; var p = new[] { new Vector3(0, 1.484f, -0.074f), new Vector3(0.062f, 1.478f, -0.040f), new Vector3(0.078f, 1.455f, 0.020f), new Vector3(0.062f, 1.418f, fem ? 0.076f : 0.084f), new Vector3(0.032f, 1.378f, zf - 0.006f), new Vector3(0, lo, zf + 0.004f), new Vector3(-0.032f, 1.378f, zf - 0.006f), new Vector3(-0.062f, 1.418f, fem ? 0.076f : 0.084f), new Vector3(-0.078f, 1.455f, 0.020f), new Vector3(-0.062f, 1.478f, -0.040f), new Vector3(0, 1.484f, -0.074f) };
                    k.Tube(p, _ => 0.0062f, 8); k.Ellipsoid(new Vector3(0, lo - 0.018f, zf + 0.008f), new Vector3(0.021f, 0.021f, 0.006f), 14, 8); k.color = X(0xFFF0B0); k.Ellipsoid(new Vector3(0, lo - 0.018f, zf + 0.012f), new Vector3(0.012f, 0.012f, 0.004f), 10, 6); break;
                }
                case Extra.Wings:
                    k.bone = O(Chest); for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 6; i++)
                        {   // sáu lông vũ xoè dần
                            float a = Mathf.Lerp(62, -34, i / 5f), len = Mathf.Lerp(0.150f, 0.075f, i / 5f); var q = Quaternion.Euler(0, s * 24, s * a); k.color = Color32.Lerp(X(0xFFFFFF), Color32.Lerp(c, Color.white, 0.55f), i / 5f); k.Ellipsoid(new Vector3(s * 0.045f, 1.335f, -0.135f * L.bulk - i * 0.003f) + q * new Vector3(s * len, 0, 0), new Vector3(len, 0.030f, 0.008f), 12, 6, q);
                        }
                    break;
            }
        }

        // ---------- Hoạ tiết ----------
        const int Strip = 24; static readonly Dictionary<string, Texture2D> arts = new Dictionary<string, Texture2D>();
        /// Ảnh vẽ bằng công thức; dải dưới cùng để trắng cho những chỗ không in.
        static Texture2D Paint(string key, int w, int h, System.Func<float, float, Color> f)
        {
            if (arts.TryGetValue(key, out var t) && t) return t; t = new Texture2D(w, h + Strip, TextureFormat.RGBA32, true) { name = key, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; var px = new Color32[w * (h + Strip)];
            for (int y = 0; y < h + Strip; y++) for (int x = 0; x < w; x++) px[y * w + x] = y < Strip ? Color.white : f((x + 0.5f) / w, (y - Strip + 0.5f) / h); t.SetPixels32(px); t.Apply(true, true); return arts[key] = t;
        }
        static float VOf(float v, int h) => (Strip + v * h) / (h + Strip);
        static float N(float x, float y) => Mathf.PerlinNoise(x + 31.7f, y + 17.3f);
        static float Smooth(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static float Soft(float d, float e) => Mathf.Clamp01(0.5f - d / e);
        static float Rnd(int a, int b) { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ h >> 13) * 1274126177; return (h ^ h >> 16) % 10000 / 10000f; }
        /// Ô ngẫu nhiên: vị trí so với tâm gần nhất và số hiệu ô.
        static Vector2 Spot(float x, float y, out int id)
        {
            var best = new Vector2(9, 9); id = 0; int cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y);
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int a = cx + i, b = cy + j; var d = new Vector2(x - a - 0.2f - 0.6f * Rnd(a, b), y - b - 0.2f - 0.6f * Rnd(b + 57, a)); if (d.sqrMagnitude < best.sqrMagnitude) { best = d; id = a * 31 + b * 17 + 1000; } } return best;
        }
        static float Petals(Vector2 d, float r, float turn) => d.magnitude - r * (0.72f + 0.28f * Mathf.Cos(5 * (Mathf.Atan2(d.y, d.x) + turn)));

        const float ShX = 0.34f, ShLo = 0.86f, ShHi = 1.52f; const int ShW = 256, ShH = 256;
        static Vector2 ShirtUv(Vector3 p) => new Vector2(p.x / (2 * ShX) + 0.5f, VOf(Mathf.Clamp01((p.y - ShLo) / (ShHi - ShLo)), ShH));
        static Texture2D ShirtArt(int id, Color a, Color b) => Paint("shirt" + id, ShW, ShH, (u, v) =>
        {
            float x = (u - 0.5f) * 2 * ShX, y = ShLo + v * (ShHi - ShLo); Color L(Color p, Color q, float t) => Color.Lerp(p, q, t); Color C(int h) => X(h);
            switch (id)
            {
                case 0:   // nhiệt đới: lá và hoa
                {
                    var d = Spot(x * 11, y * 11, out int n); float tn = Rnd(n, 3) * 6.28f; var e = new Vector2(d.x * Mathf.Cos(tn) + d.y * Mathf.Sin(tn), -d.x * Mathf.Sin(tn) + d.y * Mathf.Cos(tn)); if (n % 3 == 0) { float p = Petals(d, 0.42f, tn); var c = L(a, C(n % 2 == 0 ? 0xFF6F91 : 0xFFD25A), Soft(p, 0.06f)); return L(c, C(0xFFF3C4), Soft(d.magnitude - 0.10f, 0.06f)); }
                    float leaf = Mathf.Abs(e.y) - 0.20f * Mathf.Sqrt(Mathf.Max(0, 1 - e.x * e.x / 0.23f)) * (0.75f + 0.25f * Mathf.Abs(Mathf.Sin(e.x * 26))); if (e.x * e.x > 0.23f) leaf = 1; var g = L(a, L(b, C(0x8FD06A), Rnd(n, 9) * 0.6f), Soft(leaf, 0.05f)); return leaf < 0 && Mathf.Abs(e.y) < 0.018f ? L(g, Color.white, 0.35f) : g;
                }
                case 1: { float n = N(x * 13, y * 13) + 0.35f * N(x * 30, y * 30), n2 = N(x * 12 + 40, y * 15) + 0.3f * N(x * 28, y * 28 + 9); return n > 0.80f ? b : n2 > 0.78f ? L(a, Color.black, 0.45f) : n < 0.45f ? L(a, C(0xD8CFA0), 0.45f) : a; }   // rằn ri
                case 2: { float w = y * 26 + 1.3f * Mathf.Sin(x * 24) + 0.4f * Mathf.Sin(x * 51); int k = Mathf.FloorToInt(Mathf.Repeat(w, 5)); return k == 0 ? a : k == 1 ? C(0xF29A3A) : k == 2 ? C(0xF6D27A) : k == 3 ? b : C(0xFBF1DC); }   // sóng retro
                case 3: { int i = Mathf.FloorToInt(x * 22 + 100) + Mathf.FloorToInt(y * 22); return i % 2 == 0 ? a : b; }   // bàn cờ
                case 4: { float s = Mathf.Repeat(x * 7.5f + 0.28f * Mathf.Abs(Mathf.Repeat(y * 9, 2) - 1) * 2, 1); float g = Mathf.Abs(s - 0.5f); return L(L(a, b, 0.25f * Mathf.InverseLerp(0.95f, 1.45f, y)), g < 0.07f ? C(0xFFFBE0) : b, Soft(g - 0.12f, 0.04f)); }   // tia chớp
                case 5: { float n = N(x * 7, y * 7) * 0.7f + N(x * 16, y * 16) * 0.3f; var c = L(L(a, C(0x6A2FB8), Smooth(0.35f, 0.75f, n)), b, Smooth(0.62f, 0.85f, N(x * 9 + 7, y * 9))); var d = Spot(x * 34, y * 34, out int k); float r = 0.05f + 0.13f * Rnd(k, 5); return L(c, Color.white, Soft(d.magnitude - r, 0.08f)); }   // dải ngân hà
                case 6: { var d = Spot(x * 14, y * 14, out int k); var c = L(a, C(0xFFFFFF), 0.5f * Mathf.InverseLerp(0.95f, 1.5f, y)); if (k % 4 == 0) return c; float r = 0.24f + 0.16f * Rnd(k, 2); c = L(c, L(b, Color.white, 0.45f * Rnd(k, 8)), Soft(Petals(d, r, Rnd(k, 4) * 6), 0.05f)); return L(c, C(0xC23A66), Soft(d.magnitude - r * 0.22f, 0.05f)); }   // hoa anh đào
                default: { float t = Mathf.InverseLerp(0.95f, 1.46f, y); var c = t < 0.5f ? L(a, C(0xF2643C), t * 2) : L(C(0xF2643C), b, t * 2 - 1); float r = new Vector2(x, y - 1.22f).magnitude; if (r < 0.085f && (y > 1.21f || Mathf.Repeat((1.21f - y) * 60, 1) > 0.42f)) c = L(c, C(0xFFE9A0), Soft(r - 0.080f, 0.008f)); float palm = y - 1.105f - 0.012f * Mathf.Sin(x * 40); return palm < 0 && y < 1.105f ? L(c, C(0x2A1240), 0.55f * Soft(palm, 0.01f)) : c; }   // hoàng hôn
            }
        });

        public const int PdW = 160, PdH = 224;
        /// Mặt vợt: u, v từ -1 đến 1, v = 1 là phía cán.
        static Texture2D PaddleArt(int id, Color a, Color b) => Paint("paddle" + id + ColorUtility.ToHtmlStringRGB(a) + ColorUtility.ToHtmlStringRGB(b), PdW, PdH, (u0, v0) =>
        {
            float u = u0 * 2 - 1, v = v0 * 2 - 1, y = v * 1.3f, r = Mathf.Sqrt(u * u + y * y), an = Mathf.Atan2(y, u); Color L(Color p, Color q, float t) => Color.Lerp(p, q, t); Color C(int h) => X(h); Color W = Color.white, K = C(0x14151A);
            switch (id)
            {
                case 0: { float ray = Mathf.Repeat(an / Mathf.PI * 7, 1); var c = L(a, C(0xFF9A1E), Soft(Mathf.Abs(ray - 0.5f) - 0.25f, 0.06f)); c = L(c, W, Soft(r - 0.46f, 0.03f)); return L(c, C(0xFFB52A), Soft(r - 0.40f, 0.03f)); }
                case 1: { var d = Spot(u * 1.9f + 5, y * 1.9f + 5, out int k); var c = L(a, C(0xF6A8BC), 0.55f * (0.5f + 0.5f * v)); if (k % 2 == 0) { float q = Mathf.Min((d - new Vector2(-0.14f, -0.05f)).magnitude, (d - new Vector2(0.15f, -0.10f)).magnitude) - 0.13f; float st = Mathf.Min(Mathf.Abs(d.x + 0.14f - (d.y + 0.05f) * 0.38f), Mathf.Abs(d.x - 0.15f + (d.y + 0.10f) * 0.36f)) - 0.018f; if (d.y > 0 && d.y < 0.33f) c = L(c, C(0x4E9A3A), Soft(st, 0.03f)); c = L(c, C(0xFFF2F4), Soft(q, 0.04f)); } return c; }
                case 2: { float w = Mathf.Repeat(v * 4 + 0.45f * Mathf.Sin(u * 4.2f), 1); return L(a, w < 0.5f ? L(a, W, 0.45f) : L(a, C(0x1E8A72), 0.5f), Soft(Mathf.Abs(Mathf.Repeat(w * 2, 1) - 0.5f) - 0.40f, 0.1f)); }
                case 3: { var c = L(C(0xBFE8FF), a, 0.5f + 0.5f * v); float q = 9; foreach (var o in new[] { new Vector3(-0.35f, 0.45f, 0.24f), new Vector3(-0.10f, 0.55f, 0.28f), new Vector3(0.18f, 0.45f, 0.22f), new Vector3(0.05f, -0.45f, 0.22f), new Vector3(0.30f, -0.36f, 0.28f), new Vector3(0.58f, -0.46f, 0.20f) }) q = Mathf.Min(q, new Vector2(u - o.x, (y - o.y) * 1.3f).magnitude - o.z); return L(c, W, 0.94f * Soft(q, 0.04f)); }
                case 4: { float f = -0.15f + 0.42f * Mathf.Sin(u * 7.5f) * (0.6f + 0.4f * Mathf.Sin(u * 17)) + 0.25f * N(u * 4, 3); var c = L(K, C(0x4A1408), 0.5f - 0.5f * v); c = L(c, C(0xC8280E), Soft(v - f - 0.30f, 0.05f)); c = L(c, a, Soft(v - f * 0.9f, 0.05f)); return L(c, C(0xFFD23A), Soft(v - f * 0.8f + 0.42f, 0.05f)); }
                case 5: { float s = Mathf.Repeat(u * 1.6f + v * 2.0f, 1); return L(L(a, C(0x3E1A78), 0.5f - 0.5f * v), L(a, C(0xE06AF0), 0.65f), Soft(Mathf.Abs(s - 0.5f) - 0.16f, 0.04f)); }
                case 6: { int i = Mathf.FloorToInt((u + 2) * 14), j = Mathf.FloorToInt((v + 2) * 20); var c = L(a, W, (i + j) % 2 == 0 ? 0.13f : 0.02f); return L(c, C(0xE03030), Soft(Mathf.Abs(u + v * 0.35f - 0.45f) - 0.035f, 0.02f)); }
                case 7: { float s = N(u * 2 + v * 3, v * 2); var c = L(a, C(0xFFF2B0), Smooth(0.45f, 0.85f, s)); float lau = Mathf.Abs(r - 0.60f) - 0.05f * (0.5f + 0.5f * Mathf.Abs(Mathf.Sin(an * 12))); if (y < 0.42f) c = L(c, C(0x6A4708), Soft(lau, 0.03f)); float star = r - 0.27f * (0.66f + 0.34f * Mathf.Cos(5 * (an - Mathf.PI / 2))); return L(c, C(0x6A4708), Soft(star, 0.03f)); }
                case 8: { float e = Mathf.Max(Mathf.Abs(u) * 1.0f, Mathf.Abs(v)); var c = e > 0.90f ? C(0x1F6A34) : e > 0.80f ? C(0xDDF0C0) : L(a, C(0xD82840), 0.4f); if (e < 0.72f) { var d = Spot(u * 3.1f, y * 3.1f, out _); c = L(c, C(0x24120E), Soft(new Vector2(d.x * 1.7f, d.y).magnitude - 0.14f, 0.05f)); } return c; }                                     // dưa hấu
                case 9: { var d = Spot(u * 3.4f, y * 3.4f, out int k); var c = L(a, C(0x2E6A22), 0.35f * N(u * 3, v * 5)); c = L(c, C(0xC8E07A), 0.9f * Soft(d.magnitude - 0.13f - 0.06f * Rnd(k, 1), 0.06f)); return L(c, C(0x2E6A22), 0.6f * Soft(Mathf.Abs(d.magnitude - 0.24f) - 0.02f, 0.04f)); }                    // dưa chuột muối
                case 10: { float hx = u * 3.2f, hy = y * 3.2f; var s = new Vector2(1, 1.7320508f); var p = new Vector2(Mathf.Repeat(hx, s.x) - 0.5f, Mathf.Repeat(hy, s.y) - s.y / 2); var q = new Vector2(Mathf.Repeat(hx - 0.5f, s.x) - 0.5f, Mathf.Repeat(hy - s.y / 2, s.y) - s.y / 2); var g = p.sqrMagnitude < q.sqrMagnitude ? p : q; float d = Mathf.Max(Mathf.Abs(g.x), Mathf.Abs(g.x) * 0.5f + Mathf.Abs(g.y) * 0.8660254f); int id2 = Mathf.RoundToInt((hx - g.x) * 2) * 7 + Mathf.RoundToInt((hy - g.y) * 2) * 13; return L(L(a, C(0xFFE08A), Rnd(id2, 4) * 0.8f), C(0x6A3C08), Soft(0.44f - d, 0.05f)); }   // tổ ong
                case 11: { var c = L(C(0x3A4AA8), a, 0.5f + 0.5f * v); float n = N(u * 2.2f + v, v * 2.6f); c = L(c, C(0x8A5AD0), 0.6f * Smooth(0.5f, 0.8f, n)); var d = Spot(u * 6, y * 6, out int k); c = L(c, W, Soft(d.magnitude - 0.04f - 0.09f * Rnd(k, 6), 0.05f)); float m1 = new Vector2(u - 0.25f, y - 0.35f).magnitude - 0.36f, m2 = new Vector2(u - 0.42f, y - 0.46f).magnitude - 0.33f; return L(c, C(0xFFE9A8), Soft(Mathf.Max(m1, -m2), 0.03f)); }   // đêm sao
                case 12: { float q = new Vector2(u, y + 1.25f).magnitude; int[] h = { 0x8E5BE8, 0x3C8CF0, 0x3CC878, 0xF8D83C, 0xF89A2C, 0xEE4444 }; int i = Mathf.FloorToInt((q - 0.55f) / 0.24f); return i < 0 ? C(0xBFE8FF) : i > 5 ? L(C(0xBFE8FF), a, 0.4f) : C(h[i]); }                                                                              // cầu vồng
                case 13: { var c = L(C(0xF6E6C4), C(0xF2B07A), 0.5f + 0.5f * v); c = L(c, C(0xE0482E), Soft(new Vector2(u - 0.35f, y - 0.55f).magnitude - 0.26f, 0.02f)); for (int i = 0; i < 3; i++) { float w = 0.18f - i * 0.42f + 0.20f * Mathf.Abs(Mathf.Sin(u * 3.2f + i * 1.3f)) - 0.05f * Mathf.Sin(u * 14 + i); c = L(c, W, Soft(v - w, 0.02f)); c = L(c, i % 2 == 0 ? a : b, Soft(v - w + 0.09f, 0.02f)); } return c; }                    // sóng lớn
                case 14: { float n = Mathf.Sin(v * 13 + 2.2f * Mathf.Sin(u * 2.4f) * Mathf.Sign(u) + 3 * N(u * 3, v * 3)), t = Mathf.Lerp(0.35f, 0.75f, 1 - Mathf.Abs(u)); return L(L(a, C(0xFFE0A0), 0.7f * Mathf.Exp(-u * u * 7)), K, Soft(t - n, 0.12f)); }                                                                               // da hổ
                case 15: { float e = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)); if (e > 0.66f + 0.05f * Mathf.Sin(an * 8)) return L(a, C(0x7CCB52), 0.85f * Soft(0.80f + 0.12f * Mathf.Sin(an * 13) - e, 0.05f)); var d = Spot(u * 7, y * 7, out _); return L(L(b, C(0xFFFFFF), 0.4f), K, Soft(d.magnitude - 0.13f, 0.05f)); }                                                                              // thanh long
                case 100: return L(a, b, Soft(Mathf.Abs(u) - 0.10f, 0.02f) + Soft(Mathf.Abs(Mathf.Abs(u) - 0.24f) - 0.025f, 0.02f));
                case 101: return L(a, b, Soft(Mathf.Abs(u * 0.8f + v - 0.15f) - 0.16f, 0.02f) + Soft(Mathf.Abs(u * 0.8f + v - 0.52f) - 0.04f, 0.02f));
                case 102: { var c = v < -0.05f + 0.25f * Mathf.Abs(u) ? a : L(a, b, 0.85f); return L(c, W, 0.8f * Soft(Mathf.Abs(v + 0.05f - 0.25f * Mathf.Abs(u)) - 0.03f, 0.02f)); }
                default: { var c = L(a, b, 0.55f * Soft(Mathf.Abs(Mathf.Repeat(r * 4.2f, 1) - 0.5f) - 0.22f, 0.05f)); return L(c, b, Soft(r - 0.16f, 0.03f)); }
            }
        });

        /// Dáng vợt: 0 chuẩn, 1 thuôn dài, 2 mặt rộng.
        static readonly int[] PaddleShape = { 0, 2, 0, 2, 1, 1, 1, 0, 2, 0, 2, 0, 2, 0, 1, 2 };
        static readonly (float w, float top, float bot)[] Shapes = { (0.098f, -0.090f, -0.345f), (0.091f, -0.088f, -0.368f), (0.107f, -0.092f, -0.338f) };

        /// Đang cầm vợt padel: dày, tròn, mặt có lỗ.
        public static bool padel;
        static Texture2D PadelArt(Color a, Color b) => Paint("padel" + ColorUtility.ToHtmlStringRGB(a) + ColorUtility.ToHtmlStringRGB(b), PdW, PdH, (u0, v0) =>
        {
            float x = (u0 * 2 - 1) * 0.128f, y = (v0 - 0.5f) * 0.29f, r = Mathf.Sqrt(x * x + y * y); var c = Color.Lerp(a, Color.Lerp(a, b, 0.75f), Soft(Mathf.Abs(y - x * 0.7f) - 0.016f, 0.004f)); const float step = 0.021f; int row = Mathf.RoundToInt(y / step);
            float hx = x / step - (row % 2 == 0 ? 0 : 0.5f); hx = (hx - Mathf.Round(hx)) * step; float hy = y - row * step; return r < 0.088f ? Color.Lerp(c, X(0x0C0E12), Soft(Mathf.Sqrt(hx * hx + hy * hy) - 0.0056f, 0.002f)) : c;
        });
        public static GameObject Paddle(Transform hand, int face, int edge, int art = 103)
        {
            var k = new MeshKit(); Color32 f = X(face), e = X(edge), g = X(0x2A2A2E), g2 = X(0x3C3C42); var b = MeshKit.One(0); var (hw, top, bot) = padel ? (0.128f, -0.088f, -0.378f) : Shapes[art < PaddleShape.Length ? PaddleShape[art] : art % 3]; float ex = padel ? 0.9f : 0.5f, ey = padel ? 0.9f : 0.55f, th = padel ? 2.3f : 1;
            // cán dọc -Y, mặt vợt quay +Z; cán quấn dây, chuôi loe
            var grip = new List<Ring> { new Ring(new Vector3(0, 0.060f, 0), 0.0185f, 0.0155f, e, b), new Ring(new Vector3(0, 0.050f, 0), 0.0185f, 0.0155f, e, b), new Ring(new Vector3(0, 0.049f, 0), 0.0172f, 0.0142f, g, b) }; for (int i = 0; i < 7; i++) { float y = 0.046f - i * 0.0165f; grip.Add(new Ring(new Vector3(0, y, 0), 0.0172f, 0.0142f, i % 2 == 0 ? g : g2, b)); grip.Add(new Ring(new Vector3(0, y - 0.0150f, 0), 0.0160f, 0.0132f, i % 2 == 0 ? g : g2, b)); }
            grip.Add(new Ring(new Vector3(0, -0.070f, 0), 0.0168f, 0.0138f, e, b)); grip.Add(new Ring(new Vector3(0, -0.080f, 0), 0.0190f, 0.0110f, e, b)); grip.Add(new Ring(new Vector3(0, -0.100f, 0), 0.0300f, 0.0070f, e, b)); k.Loft(grip, 10);
            const int n = 48; var o = new List<Vector2>(); float mid = (top + bot) * 0.5f;
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2 / n, ca = Mathf.Cos(a), sa = Mathf.Sin(a), px = Mathf.Sign(ca) * Mathf.Pow(Mathf.Abs(ca), ex) * hw, py = Mathf.Sign(sa) * Mathf.Pow(Mathf.Abs(sa), ey);
                if (py > 0) px *= 1 - (padel ? 0.18f : 0.42f) * py * py; o.Add(new Vector2(px, Mathf.Lerp(bot, top, py * 0.5f + 0.5f)));
            }
            Vector2 Uv(Vector2 p, int s) => new Vector2(0.5f + s * p.x / (hw * 2), VOf(Mathf.InverseLerp(bot, top, p.y), PdH));
            foreach (int s in new[] { 1, -1 })
            {
                k.color = Color.white; int m = k.V(new Vector3(0, mid, 0.0068f * s * th), Uv(new Vector2(0, mid), s)); int s0 = k.v.Count;
                foreach (var p in o) { var z = new Vector2(p.x * 0.955f, mid + (p.y - mid) * 0.965f); k.V(new Vector3(z.x, z.y, 0.0068f * s * th), Uv(z, s)); }
                for (int i = 0; i < n; i++) { int a = s0 + i, d = s0 + (i + 1) % n; if (s > 0) k.Tri(m, a, d); else k.Tri(m, d, a); }
                k.color = e; int r1 = k.v.Count; foreach (var p in o) { k.V(new Vector3(p.x, p.y, 0.0078f * s * th)); k.V(new Vector3(p.x * 0.945f, mid + (p.y - mid) * 0.957f, 0.0078f * s * th)); }
                for (int i = 0; i < n; i++) { int a = r1 + i * 2, d = r1 + (i + 1) % n * 2; if (s > 0) k.Quad(a, d, d + 1, a + 1); else k.Quad(a + 1, d + 1, d, a); }
            }
            k.color = Dark(e, 0.12f); int r0 = k.v.Count; foreach (var p in o) { k.V(new Vector3(p.x, p.y, 0.0078f * th)); k.V(new Vector3(p.x, p.y, -0.0078f * th)); }
            for (int i = 0; i < n; i++) { int a = r0 + i * 2, d = r0 + (i + 1) % n * 2; k.Quad(a, a + 1, d + 1, d); }
            var tex = padel ? PadelArt(f, e) : PaddleArt(art, f, e); var mat = Mats.Surf(tex.name, 0.38f, 0.08f, 0.02f, twoSided: true).Bare(); mat.SetTexture("_BaseMap", tex);
            var go = k.Spawn("paddle", mat, hand); go.transform.localPosition = new Vector3(0, -0.075f, 0.012f); return go;
        }
    }
}
