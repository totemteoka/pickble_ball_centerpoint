using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Ba sân ngoài bãi biển: nhà thi đấu, sân thượng thành phố, sân làng quê. Dựng lần đầu khi chọn tới.
    public partial class BeachWorld
    {
        public static readonly string[] Venues = { "Beach", "Arena", "Center Point", "Village" };
        readonly Transform[] venues = new Transform[4]; readonly bool[] built = new bool[4]; Transform root, outdoor, shade, hills; Material cm; readonly Transform[] wave = new Transform[3];
        static readonly Vector4[,] CourtCol =
        {
            { new Vector4(0.026f, 0.078f, 0.190f, 1), new Vector4(0.034f, 0.128f, 0.098f), new Vector4(0.285f, 0.112f, 0.060f) },
            { new Vector4(0.070f, 0.030f, 0.135f, 0), new Vector4(0.018f, 0.090f, 0.240f), new Vector4(0.030f, 0.230f, 0.270f) },
            { new Vector4(0.060f, 0.066f, 0.080f, 0), new Vector4(0.016f, 0.130f, 0.170f), new Vector4(0.390f, 0.120f, 0.050f) },
            { new Vector4(0.230f, 0.085f, 0.045f, 0.3f), new Vector4(0.060f, 0.140f, 0.045f), new Vector4(0.340f, 0.200f, 0.070f) },
        };

        void ShowVenue()
        {
            if (!built[venue]) { built[venue] = true; root = venues[venue]; if (venue == 1) Arena(); else if (venue == 2) Rooftop(); else if (venue == 3) Village(); root = transform; }
            for (int i = 0; i < 4; i++) venues[i].gameObject.SetActive(i == venue);
            outdoor.gameObject.SetActive(venue != 1); shade.gameObject.SetActive(venue == 0 || venue == 3); hills.gameObject.SetActive(venue == 0 || venue == 3);
            Shader.SetGlobalVector("_PkCourtA", CourtCol[venue, 0]); Shader.SetGlobalVector("_PkCourtB", CourtCol[venue, 1]); Shader.SetGlobalVector("_PkCourtC", CourtCol[venue, 2]);
            PaintName();
        }
        bool viet;
        /// Biển hiệu tiếng Việt khi chơi tiếng Việt, còn lại là tiếng Anh.
        public void Speak(bool vi) { viet = vi; Mats.Surf("signs", 0.15f, 0.04f, 0.05f, tex: "signs").SetTexture("_BaseMap", Mats.Tex(vi ? "signs" : "signs_en")); Signs2.SetTexture("_BaseMap", Mats.Tex(vi ? "signs2" : "signs2_en")); PaintName(); }
        void PaintName() => cm.SetTexture("_TextMap", Mats.Tex("court_text" + (venue == 0 ? "" : venue.ToString()) + (!viet && (venue == 0 || venue == 3) ? "_en" : "")));

        /// Tấm biển hai mặt, mặt sau trơn.
        static void Board(MeshKit k, Vector3 c, float w, float h, float yaw, Rect uv)
        {
            var q = Quaternion.Euler(0, yaw, 0); Vector3 r = q * Vector3.right * w / 2, u = Vector3.up * h / 2, bk = q * Vector3.forward * 0.02f;
            k.Face(c - r - u, c - r + u, c + r + u, c + r - u, uv); k.Face(c + r - u + bk, c + r + u + bk, c - r + u + bk, c - r - u + bk, new Rect(uv.x + 0.01f, uv.y + 0.01f, 0.004f, 0.004f));
        }
        static Material Signs2 => Mats.Surf("signs2", 0.15f, 0.04f, 0.05f, tex: "signs2");
        /// Biển hai bên sân và quầy ban tổ chức, dùng chung cho ba sân mới.
        void SideSigns(int row)
        {
            var k = new MeshKit(); Board(k, new Vector3(10.0f, 0.40f, 1.6f), 4.2f, 0.62f, 84, Uv(row)); Board(k, new Vector3(-10.0f, 0.40f, -0.5f), 4.2f, 0.62f, -84, Uv(row)); Board(k, new Vector3(-7.75f, 0.52f, 6.92f), 1.30f, 0.60f, 14, Uv(3, 0, 0.5f));
            k.Spawn("SideSigns", Signs2, root);
        }
        static readonly Vector3[] Rail = { new Vector3(-10.6f, 0, -4f), new Vector3(-9.6f, 0, 6.5f), new Vector3(-8.9f, 0, 10.5f), new Vector3(8.0f, 0, 10.5f), new Vector3(9.6f, 0, 6.6f), new Vector3(10.6f, 0, -4f) };
        void AlongRail(System.Action<Vector3, Vector3, Quaternion, float> f) { for (int i = 0; i + 1 < Rail.Length; i++) { var d = Rail[i + 1] - Rail[i]; f(Rail[i], Rail[i + 1], Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)), d.magnitude); } }

        void Floor(MeshKit k, float x0, float x1, float z0, float z1, float y, float step, int c0, int c1)
        {   // ván sàn / gạch chạy dọc, mỗi dải một sắc
            for (float x = x0; x < x1 - 0.01f; x += step) for (float z = z0; z < z1 - 0.01f; z += step * 7) { k.color = Color32.Lerp(H(c0), H(c1), Rnd(0, 1)); float e = Mathf.Min(x + step, x1), g = Mathf.Min(z + step * 7, z1); k.Face(new Vector3(x, y, z), new Vector3(x, y, g), new Vector3(e, y, g), new Vector3(e, y, z)); }
        }
        void Leaves(MeshKit k, Vector3 c, Vector3 r, int n, float s, int c0, int c1)
        {
            for (int i = 0; i < n; i++)
            {
                var d = new Vector3(Rnd(-1, 1), Rnd(-1, 1), Rnd(-1, 1)); if (d.sqrMagnitude > 1) { i--; continue; } d = d.normalized * Mathf.Pow(d.magnitude, 0.45f); var p = c + Vector3.Scale(d, r);
                var q = Quaternion.LookRotation(d + new Vector3(Rnd(-0.6f, 0.6f), Rnd(-0.5f, 0.3f), Rnd(-0.6f, 0.6f)), Vector3.up) * Quaternion.Euler(Rnd(-20, 60), 0, Rnd(-50, 50)); float z = s * Rnd(0.7f, 1.3f);
                k.color = Color32.Lerp(H(c0), H(c1), Mathf.Clamp01(0.35f + d.y * 0.4f + Rnd(-0.3f, 0.3f))); int o = k.V(p); k.V(p + q * new Vector3(-z * 0.5f, 0, z)); k.V(p + q * new Vector3(0, 0, z * 2)); k.V(p + q * new Vector3(z * 0.5f, 0, z)); k.Quad(o, o + 1, o + 2, o + 3);
            }
        }
        /// Khán giả ngồi xa: vài khối đơn giản, gộp chung một mesh.
        void Sitter(MeshKit k, Vector3 p, float yaw)
        {
            int[] sh = { 0xE9E4D6, 0x2F78B8, 0xD2553A, 0xE8B440, 0x3E8F6A, 0xB04A6A, 0x6A5AAC, 0xF1EFEA, 0x7FB2D0, 0xC8342E }, sk = { 0xC98E66, 0xD9A07A, 0xB87B54, 0xE0AE88 };
            var q = Quaternion.Euler(0, yaw, 0); var top = H(sh[rng.Next(sh.Length)]); var skin = H(sk[rng.Next(4)]); float h = Rnd(0.94f, 1.08f);
            k.color = top; k.Ellipsoid(p + q * new Vector3(0, 0.40f * h, 0), new Vector3(0.22f, 0.32f, 0.15f), 6, 4, q); k.color = H(0x2A2E3A); k.Box(p + q * new Vector3(0, 0.08f, 0.20f), new Vector3(0.34f, 0.15f, 0.42f), q);
            k.color = skin; k.Ellipsoid(p + q * new Vector3(0, 0.82f * h, 0.02f), new Vector3(0.105f, 0.135f, 0.115f), 6, 5); k.color = H(rng.Next(6) == 0 ? sh[rng.Next(sh.Length)] : 0x17110E); k.Ellipsoid(p + q * new Vector3(0, 0.87f * h, -0.02f), new Vector3(0.115f, 0.12f, 0.12f), 6, 4);
            if (rng.Next(4) == 0) { k.color = skin; for (int s = -1; s <= 1; s += 2) k.Rod(p + q * new Vector3(s * 0.20f, 0.62f * h, 0), p + q * new Vector3(s * 0.26f, 1.06f * h, 0.10f), 0.035f, 4); }
        }

        // ---------- Nhà thi đấu ----------
        void Arena()
        {
            var k = new MeshKit(); Floor(k, -27, 27, -30, 26, -0.02f, 0.45f, 0x8E6238, 0xAE8150); k.Spawn("Wood", Mats.Surf("wood", 0.55f, 0.10f, 0.10f), root, false);
            k = new MeshKit(); var glow = new MeshKit(); glow.color = Color.white;
            AlongRail((a, b, q, L) => { var m = (a + b) / 2; k.color = H(0x161C30); k.Box(m + Vector3.up * 0.40f + q * Vector3.forward * 0.08f, new Vector3(L, 0.80f, 0.10f), q); glow.Box(m + Vector3.up * 0.815f + q * Vector3.forward * 0.08f, new Vector3(L, 0.035f, 0.11f), q); });
            // khán đài ba phía
            var ppl = new[] { new MeshKit(), new MeshKit(), new MeshKit() }; int[] seat = { 0x1F5FA8, 0x1B8A8F, 0xD9772B };
            void Stand(Vector3 o, float yaw, float w, int rows)
            {
                var q = Quaternion.Euler(0, yaw, 0); k.color = H(0x20283C); k.Box(o + q * new Vector3(0, 0.55f, -0.10f), new Vector3(w, 1.1f, 0.12f), q);
                for (int r = 0; r < rows; r++)
                {
                    float y = 0.55f + r * 0.44f, z = 0.45f + r * 0.92f; k.color = H(r % 2 == 0 ? 0x4A5266 : 0x434A5C); k.Box(o + q * new Vector3(0, y / 2, z), new Vector3(w, y, 0.92f), q); int n = Mathf.FloorToInt(w / 0.62f);
                    for (int i = 0; i < n; i++)
                    {
                        if (i % 12 == 0) { k.color = H(0x8A90A0); k.Box(o + q * new Vector3((i + 0.5f) * 0.62f - w / 2, y + 0.11f, z - 0.25f), new Vector3(0.6f, 0.22f, 0.42f), q); continue; }
                        var p = o + q * new Vector3((i + 0.5f) * 0.62f - w / 2, y, z + 0.08f); k.color = H(seat[(i / 12 + r / 4) % 3]); k.Box(p + Vector3.up * 0.22f, new Vector3(0.46f, 0.08f, 0.40f), q); k.Box(p + Vector3.up * 0.46f + q * Vector3.forward * 0.20f, new Vector3(0.46f, 0.42f, 0.05f), q);
                        if (rng.NextDouble() < 0.80) Sitter(ppl[rng.Next(3)], p + Vector3.up * 0.24f, yaw + 180 + Rnd(-10, 10));
                    }
                }
            }
            Stand(new Vector3(0, 0, 14.2f), 0, 27f, 8); Stand(new Vector3(14.2f, 0, -2.0f), 90, 32f, 8); Stand(new Vector3(-14.2f, 0, -2.0f), -90, 32f, 8);
            // cột, dàn thép, đèn trần
            k.color = H(0x59627A); for (float z = -14; z <= 22; z += 9)
            {
                k.Rod(new Vector3(-26, 11.2f, z), new Vector3(26, 11.2f, z), 0.09f); k.Rod(new Vector3(-26, 12.2f, z), new Vector3(26, 12.2f, z), 0.09f); for (int i = 0; i < 26; i++) k.Rod(new Vector3(-26 + i * 2, i % 2 == 0 ? 11.2f : 12.2f, z), new Vector3(-24 + i * 2, i % 2 == 0 ? 12.2f : 11.2f, z), 0.05f, 4);
                for (int i = -3; i <= 3; i++) { k.Box(new Vector3(i * 5.2f, 10.95f, z), new Vector3(1.9f, 0.22f, 0.8f)); glow.Box(new Vector3(i * 5.2f, 10.82f, z), new Vector3(1.7f, 0.05f, 0.62f)); }
                for (int s = -1; s <= 1; s += 2) k.Box(new Vector3(s * 25.6f, 6, z), new Vector3(0.6f, 12.4f, 0.6f));
            }
            // cờ treo
            int[] fl = { 0xC8342E, 0xE8B440, 0x1F6FB8, 0x1B8A8F }; for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 7; i++) { var p = new Vector3(s * 22.5f, 9.6f, -12 + i * 5.2f); k.color = H(fl[(i + (s > 0 ? 2 : 0)) % 4]); k.Box(p, new Vector3(0.05f, 2.6f, 1.3f)); k.color = H(0xF4EFE2); k.Box(p, new Vector3(0.07f, 0.16f, 1.3f)); }
            // khung màn hình lớn
            k.color = H(0x0E1220); k.Box(new Vector3(0, 6.9f, 24.6f), new Vector3(15.2f, 2.5f, 0.4f)); for (int s = -1; s <= 1; s += 2) k.Box(new Vector3(s * 12.2f, 6.9f, 24.6f), new Vector3(7.6f, 2.0f, 0.4f));
            k.Spawn("Hall", Mats.Surf("hall", 0.2f, 0.05f, 0.06f), root);
            for (int i = 0; i < 3; i++) wave[i] = ppl[i].Spawn("Fans" + i, Mats.Surf("props"), root, false).transform;
            glow.Spawn("Light", Mats.Fx(3, new Color(2.6f, 2.8f, 3.2f, 1)), root, false);
            var w2 = new MeshKit(); w2.color = H(0x1C2438); w2.Face(new Vector3(-26, 0, 25), new Vector3(-26, 13, 25), new Vector3(26, 13, 25), new Vector3(26, 0, 25)); w2.Face(new Vector3(26, 0, 25), new Vector3(26, 13, 25), new Vector3(26, 13, -32), new Vector3(26, 0, -32)); w2.Face(new Vector3(-26, 0, -32), new Vector3(-26, 13, -32), new Vector3(-26, 13, 25), new Vector3(-26, 0, 25)); w2.color = H(0x141A2A); w2.Face(new Vector3(-26, 12.6f, 25), new Vector3(-26, 12.6f, -32), new Vector3(26, 12.6f, -32), new Vector3(26, 12.6f, 25)); w2.color = H(0x1C2438); w2.Face(new Vector3(26, 0, -32), new Vector3(26, 13, -32), new Vector3(-26, 13, -32), new Vector3(-26, 0, -32));
            w2.Spawn("Walls", Mats.Surf("hallwall", 0.1f, 0.02f, 0.10f), root, false);
            var sc = new MeshKit(); Board(sc, new Vector3(0, 6.9f, 24.36f), 14.6f, 1.9f, 0, Uv(4)); Board(sc, new Vector3(-12.2f, 6.9f, 24.36f), 7.1f, 0.90f, 0, Uv(0)); Board(sc, new Vector3(12.2f, 6.9f, 24.36f), 7.1f, 0.90f, 0, Uv(0));
            var sm = new Material(Signs2) { name = "screen" }; sm.SetColor("_BaseColor", new Color(3.0f, 3.0f, 3.2f, 1)); sc.Spawn("Screen", sm, root, false); SideSigns(0);
        }

        // ---------- Sân thượng thành phố ----------
        void Rooftop()
        {
            const float X = 16, Z0 = -26, Z1 = 17; var k = new MeshKit(); Floor(k, -X, X, Z0, Z1, -0.02f, 0.62f, 0x6F6A66, 0x86807A); k.Spawn("Deck", Mats.Surf("deck", 0.18f, 0.04f, 0.22f), root, false);
            k = new MeshKit(); var glow = new MeshKit(); glow.color = Color.white; var glass = new MeshKit(); glass.color = Color.white; var red = new MeshKit(); red.color = Color.white;
            void Wall(Vector3 a, Vector3 b)
            {
                var d = b - a; float L = d.magnitude; var q = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)); var m = (a + b) / 2; k.color = H(0xB9B2A6); k.Box(m + Vector3.up * 0.22f, new Vector3(L, 0.5f, 0.28f), q); k.Box(m + Vector3.down * 1.6f, new Vector3(L, 3.2f, 0.24f), q);
                k.color = H(0x3A4048); k.Rod(a + Vector3.up * 1.22f, b + Vector3.up * 1.22f, 0.035f); int n = Mathf.RoundToInt(L / 2); for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); k.Rod(p + Vector3.up * 0.4f, p + Vector3.up * 1.22f, 0.028f); }
                glass.Box(m + Vector3.up * 0.83f, new Vector3(L, 0.66f, 0.012f), q);
            }
            Wall(new Vector3(-X, 0, Z1), new Vector3(X, 0, Z1)); Wall(new Vector3(X, 0, Z1), new Vector3(X, 0, Z0)); Wall(new Vector3(-X, 0, Z0), new Vector3(-X, 0, Z1));
            // hàng rào sân: khung thép lùn
            AlongRail((a, b, q, L) => { k.color = H(0x2C3138); int n = Mathf.RoundToInt(L / 1.4f); for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); k.Rod(p, p + Vector3.up * 0.78f, 0.03f); } for (int h = 0; h < 4; h++) k.Rod(a + Vector3.up * (0.12f + h * 0.22f), b + Vector3.up * (0.12f + h * 0.22f), 0.014f, 4); });
            // cục nóng điều hoà
            foreach (var p in new[] { new Vector3(11.4f, 0, 15.6f), new Vector3(13.2f, 0, 15.6f), new Vector3(15.0f, 0, 13.6f) }) { k.color = H(0xD6D8D6); k.Box(p + Vector3.up * 0.62f, new Vector3(1.4f, 1.1f, 0.9f)); k.color = H(0x30353C); k.Loft(new[] { new Ring(p + new Vector3(0, 0.64f, -0.47f), 0.40f, 0.40f, H(0x30353C)) { q = Quaternion.Euler(90, 0, 0) }, new Ring(p + new Vector3(0, 0.64f, -0.44f), 0.42f, 0.42f, H(0x30353C)) { q = Quaternion.Euler(90, 0, 0) } }, 14); }
            // bồn nước inox
            foreach (float x in new[] { -14.2f, -12.2f }) { var p = new Vector3(x, 0, 15.2f); k.color = H(0x4A5058); foreach (var c in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) }) k.Rod(p + new Vector3(c.x * 0.55f, 0, c.y * 0.55f), p + new Vector3(c.x * 0.5f, 1.1f, c.y * 0.5f), 0.04f); var g0 = H(0xC9D0D6); var g1 = H(0x9AA3AB); k.Loft(new[] { new Ring(p + Vector3.up * 2.95f, 0.25f, 0.25f, g0), new Ring(p + Vector3.up * 2.75f, 0.78f, 0.78f, g0), new Ring(p + Vector3.up * 2.3f, 0.82f, 0.82f, g1), new Ring(p + Vector3.up * 1.7f, 0.82f, 0.82f, g0), new Ring(p + Vector3.up * 1.1f, 0.78f, 0.78f, g1) }, 18); }
            // buồng thang + quầy bar
            k.color = H(0xC8BEAE); k.Box(new Vector3(-13.9f, 1.5f, 6.5f), new Vector3(3.2f, 3.0f, 4.2f)); k.color = H(0x8E8678); k.Box(new Vector3(-13.9f, 3.06f, 6.5f), new Vector3(3.5f, 0.14f, 4.5f)); k.color = H(0x2E4A5C); k.Box(new Vector3(-12.28f, 1.05f, 5.4f), new Vector3(0.06f, 2.1f, 1.0f));
            k.color = H(0x6A4A34); k.Box(new Vector3(13.6f, 0.55f, 6.2f), new Vector3(0.8f, 1.1f, 4.4f)); k.color = H(0xE8E2D4); k.Box(new Vector3(13.5f, 1.12f, 6.2f), new Vector3(1.0f, 0.06f, 4.6f)); int[] bot = { 0x2F8A58, 0xC8782E, 0x9A2E3A, 0x3E78B8, 0xE8D9A0 }; for (int i = 0; i < 12; i++) { k.color = H(bot[i % 5]); var p = new Vector3(13.8f, 1.15f, 4.3f + i * 0.33f); k.Rod(p, p + Vector3.up * 0.24f, 0.045f); k.Rod(p + Vector3.up * 0.24f, p + Vector3.up * 0.36f, 0.018f); }
            for (int i = 0; i < 4; i++) { var p = new Vector3(12.5f, 0, 4.6f + i * 1.05f); k.color = H(0x2C3138); k.Rod(p, p + Vector3.up * 0.72f, 0.03f); k.color = H(0xD2553A); k.Loft(new[] { new Ring(p + Vector3.up * 0.80f, 0.19f, 0.19f, k.color), new Ring(p + Vector3.up * 0.72f, 0.19f, 0.19f, k.color) }, 12); }
            Umbrella(k, new Vector3(13.2f, 0, -0.5f), 1.7f, false, 0xE8734A); Umbrella(k, new Vector3(13.4f, 0, 11.0f), 1.6f, false, 0x2E8FA6); Lounger(k, new Vector3(13.4f, 0, -1.4f), 265, 0xE8734A); Lounger(k, new Vector3(13.4f, 0, 0.6f), 265, 0xE8734A);
            // chậu cây dọc lan can
            var lf = new MeshKit(); void Planter(float x, float z, float yaw) { var q = Quaternion.Euler(0, yaw, 0); var p = new Vector3(x, 0, z); k.color = H(0xE6E0D4); k.Box(p + Vector3.up * 0.28f, new Vector3(1.7f, 0.56f, 0.55f), q); for (int i = -1; i <= 1; i++) Leaves(lf, p + q * new Vector3(i * 0.5f, 0.85f, 0), new Vector3(0.42f, 0.42f, 0.36f), 70, 0.13f, 0x2F6A30, 0x8DB84E); if (rng.Next(2) == 0) Leaves(lf, p + Vector3.up * 1.0f, new Vector3(0.8f, 0.36f, 0.34f), 26, 0.07f, 0xD04A7A, 0xF29AB8); }
            for (int i = 0; i < 8; i++) Planter(-9.2f + i * 2.45f, 16.3f, 0); for (int i = 0; i < 5; i++) { Planter(15.3f, -14 + i * 3.6f, 90); Planter(-15.3f, -14 + i * 3.6f, 90); }
            // biển neon trên khung
            for (int i = 0; i < 4; i++) { float x = -4.6f + i * 3.07f; k.color = H(0x3A4048); k.Rod(new Vector3(x, 0, 16.6f), new Vector3(x, 4.5f, 16.6f), 0.06f); } k.color = H(0x14121E); k.Box(new Vector3(0, 3.75f, 16.62f), new Vector3(10.2f, 1.42f, 0.14f));
            for (int s = -1; s <= 1; s += 2) { glow.Box(new Vector3(0, 3.75f + s * 0.71f, 16.52f), new Vector3(10.2f, 0.05f, 0.05f)); glow.Box(new Vector3(s * 5.1f, 3.75f, 16.52f), new Vector3(0.05f, 1.42f, 0.05f)); }
            k.color = H(0x59606A); k.Rod(new Vector3(-13.9f, 3.1f, 7.5f), new Vector3(-13.9f, 8.6f, 7.5f), 0.05f); for (int i = 0; i < 5; i++) k.Rod(new Vector3(-14.5f + i * 0.05f, 5.4f + i * 0.6f, 7.5f), new Vector3(-13.3f - i * 0.05f, 5.4f + i * 0.6f, 7.5f), 0.02f, 4); red.Ellipsoid(new Vector3(-13.9f, 8.7f, 7.5f), Vector3.one * 0.11f, 8, 6);
            k.Spawn("Roof", Mats.Surf("roof", 0.25f, 0.06f, 0.10f, twoSided: true), root); lf.Spawn("Plants", Mats.Surf("leafy"), root);
            var sg = new MeshKit(); Board(sg, new Vector3(0, 3.75f, 16.52f), 9.9f, 1.24f, 0, Uv(1)); var sm = new Material(Signs2) { name = "neon" }; sm.SetColor("_BaseColor", new Color(2.4f, 2.4f, 2.4f, 1)); sg.Spawn("Neon", sm, root, false);
            sg = new MeshKit(); Board(sg, new Vector3(-12.24f, 2.5f, 7.2f), 2.3f, 0.58f, -90, Uv(3, 0.5f, 1)); Board(sg, new Vector3(13.16f, 0.60f, 6.2f), 3.0f, 0.75f, 90, Uv(3, 0.5f, 1)); sg.Spawn("BarSigns", sm, root, false); SideSigns(1);
            City(glow, red); glass.Spawn("Glass", Mats.Fx(3, new Color(0.62f, 0.80f, 0.90f, 0.16f)), root, false); glow.Spawn("NeonGlow", Mats.Fx(3, new Color(0.5f, 2.4f, 2.8f, 1)), root, false); red.Spawn("Beacon", Mats.Fx(3, new Color(3.2f, 0.4f, 0.3f, 1)), root, false);
        }

        void City(MeshKit glow, MeshKit red)
        {
            const float Base = -72; var b = new MeshKit(); var r = new MeshKit(); int[] wall = { 0xC9C2B4, 0xA8B0B8, 0xD8CDB8, 0x8E9AA8, 0xB89C86, 0xE2DDD2, 0x748696, 0xC4A890 }; byte seed = 1;
            void Tube(Vector3 c, float w, float d, float y0, float y1, float yaw, int col)
            {
                var q = Quaternion.Euler(0, yaw, 0); b.color = H(col); b.color.a = seed; Vector3 P(float x, float z, float y) => new Vector3(c.x, y, c.z) + q * new Vector3(x * w / 2, 0, z * d / 2); float u = 0;
                void S(float x0, float z0, float x1, float z1, float len) { b.Face(P(x0, z0, y0), P(x0, z0, y1), P(x1, z1, y1), P(x1, z1, y0), new Rect(u, 0, len, y1 - y0)); u += len; }
                S(-1, -1, 1, -1, w); S(1, -1, 1, 1, d); S(1, 1, -1, 1, w); S(-1, 1, -1, -1, d); r.color = Color32.Lerp(H(col), H(0x6A6A6A), 0.5f); r.Face(P(-1, -1, y1), P(-1, 1, y1), P(1, 1, y1), P(1, -1, y1));
                if (w > 12) { r.color = H(0xB8B4AA); r.Box(P(Rnd(-0.4f, 0.4f), Rnd(-0.4f, 0.4f), y1 + 1.3f), new Vector3(w * 0.32f, 2.6f, d * 0.28f), q); }
            }
            for (float z = -40; z < 620; z += z < 160 ? 27 : 38) for (float x = -520; x < 520; x += Mathf.Abs(x) < 200 ? 27 : 40)
            {
                float px = x + Rnd(-5, 5), pz = z + Rnd(-5, 5); if (Mathf.Abs(px) < 36 && pz < 42 || Mathf.Abs(px) > 90 + z * 1.4f || rng.NextDouble() < 0.12 || Mathf.Abs(px + pz * 0.32f - 26) < 15) continue; seed = (byte)rng.Next(1, 250);
                float far = Mathf.InverseLerp(40, 420, pz), t = Mathf.Pow(Rnd(0, 1), 2.1f), y1 = Mathf.Lerp(-56, Mathf.Lerp(-6, 44, far), t); float w = Rnd(12, 21), d = Rnd(12, 21); Tube(new Vector3(px, 0, pz), w, d, Base, y1, rng.Next(4) == 0 ? Rnd(-20, 20) : 0, wall[rng.Next(wall.Length)]);
            }
            // tháp bậc kiểu bó ống, đỉnh nhọn
            var L = new Vector3(118, 0, 300); float[] hs = { 34, 52, 40, 66, 92, 60, 44, 56, 30 }; for (int i = 0; i < 9; i++) { seed = (byte)(200 + i); Tube(L + new Vector3((i % 3 - 1) * 13, 0, (i / 3 - 1) * 13), 12.4f, 12.4f, Base, hs[i], 0, i % 2 == 0 ? 0x8FA6B8 : 0xA6BAC8); }
            r.color = H(0xB9C6D0); r.Rod(L + Vector3.up * 90, L + Vector3.up * 128, 0.9f, 8); red.Ellipsoid(L + Vector3.up * 128.5f, Vector3.one * 1.1f, 6, 5);
            // tháp búp sen có sân đỗ trực thăng
            var T = new Vector3(-128, 0, 265); const int N = 28; float[] ty = { Base, -20, 20, 50, 74 }, tr = { 13, 15.5f, 15, 11.5f, 5 }; b.color = H(0x7C98B0); b.color.a = 77;
            for (int j = 0; j < 4; j++) for (int i = 0; i < N; i++) { float a0 = -i * Mathf.PI * 2 / N, a1 = -(i + 1) * Mathf.PI * 2 / N, arc = 90f / N; Vector3 A(float a, int l) => T + new Vector3(Mathf.Cos(a) * tr[l], ty[l], Mathf.Sin(a) * tr[l] * 0.8f); b.Face(A(a1, j), A(a1, j + 1), A(a0, j + 1), A(a0, j), new Rect(i * arc, ty[j], arc, ty[j + 1] - ty[j])); }
            r.Loft(new[] { new Ring(T + new Vector3(0, 33, -15), 12, 11, H(0xDADDE0)), new Ring(T + new Vector3(0, 31, -14), 10, 9, H(0x9AA2AA)) }, 24);
            r.color = H(0x33383E); r.Face(new Vector3(-800, Base, -200), new Vector3(-800, Base, 900), new Vector3(800, Base, 900), new Vector3(800, Base, -200));
            // sông uốn qua phố
            var w2 = new MeshKit(); w2.color = H(0x3E6A80); for (int i = 0; i < 24; i++) { Vector3 E(float z, float s) => new Vector3(26 - z * 0.32f + s * 13, Base + 0.5f, z); float z0 = -40 + i * 30, z1 = z0 + 30; w2.Face(E(z0, -1), E(z1, -1), E(z1, 1), E(z0, 1)); }
            b.Spawn("City", new Material(Mats.Sh("City")), root, false); r.Spawn("CityRoofs", Mats.Surf("cityroof", 0.08f, 0.02f, 0.25f, detailScale: 0.05f), root, false); w2.Spawn("River", Mats.Surf("river", 0.95f, 0.9f, 0.05f, detailScale: 0.03f), root, false);
        }

        // ---------- Sân làng quê ----------
        static float FieldH(float x, float z) => -0.05f + (Mathf.PerlinNoise(x * 0.2f + 31, z * 0.2f + 17) - 0.5f) * 0.10f - Mathf.InverseLerp(26, 29, z) * 0.45f;
        /// Mái đình / mái tranh: dốc cong, góc hất lên.
        void Roof(MeshKit k, Vector3 c, Quaternion q, float w, float d, float h, float curl, int c0, int c1, float thick)
        {
            const int nx = 48, nz = 28; Vector3 P(int i, int j, float dy) { float x = (i / (float)nx * 2 - 1) * w, z = (j / (float)nz * 2 - 1) * d, t = Mathf.Clamp01(Mathf.Min((w - Mathf.Abs(x)) / d, (d - Mathf.Abs(z)) / d)); return c + q * new Vector3(x, h * Mathf.Pow(t, 1.28f) + curl * Mathf.Pow(Mathf.Abs(x) / w, 9) * Mathf.Pow(Mathf.Abs(z) / d, 6) + dy, z); }
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
            {
                k.color = Color32.Lerp(H(c0), H(c1), (i + j) % 2 * 0.35f + Rnd(0, 0.5f)); k.Face(P(i, j, 0), P(i, j + 1, 0), P(i + 1, j + 1, 0), P(i + 1, j, 0)); k.color = Color32.Lerp(H(c0), Color.black, 0.45f); k.Face(P(i + 1, j, -thick), P(i + 1, j + 1, -thick), P(i, j + 1, -thick), P(i, j, -thick));
            }
            k.color = Color32.Lerp(H(c0), Color.black, 0.2f); for (int i = 0; i < nx; i++) { k.Face(P(i, 0, -thick), P(i, 0, 0), P(i + 1, 0, 0), P(i + 1, 0, -thick)); k.Face(P(i + 1, nz, -thick), P(i + 1, nz, 0), P(i, nz, 0), P(i, nz, -thick)); } for (int j = 0; j < nz; j++) { k.Face(P(0, j + 1, -thick), P(0, j + 1, 0), P(0, j, 0), P(0, j, -thick)); k.Face(P(nx, j, -thick), P(nx, j, 0), P(nx, j + 1, 0), P(nx, j + 1, -thick)); }
        }

        void Village()
        {
            // sân đất, cỏ, đường làng
            var k = new MeshKit(); const int nx = 120, nz = 60;
            for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
            {
                float x = Mathf.Lerp(-75, 75, i / (float)nx), z = Mathf.Lerp(-24, 30, j / (float)nz), n = Mathf.PerlinNoise(x * 0.3f + 7, z * 0.3f + 3), n2 = Mathf.PerlinNoise(x * 0.07f + 3, z * 0.09f + 8);
                float yard = Mathf.Clamp01((14.5f + n * 3 - Mathf.Max(Mathf.Abs(x), z - 1.5f)) / 1.8f), path = Mathf.Clamp01((1.9f + n - Mathf.Abs(x - 3.6f)) / 0.9f) * Mathf.InverseLerp(9, 12, z); var dirt = Color32.Lerp(H(0xA9794C), H(0xC79B6A), n); var grass = Color32.Lerp(H(0x4F7A2C), H(0x8CA441), n * 0.7f + n2 * 0.4f);
                k.color = Color32.Lerp(grass, dirt, Mathf.Max(yard, path)); k.V(new Vector3(x, Mathf.Abs(x) < 9 && z < 10.4f ? -0.3f : FieldH(x, z), z));
            }
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int a = j * (nx + 1) + i; k.Quad(a, a + nx + 1, a + nx + 2, a + 1); }
            // ruộng lúa từng thửa, bờ đất
            for (int j = 0; j < 22; j++) for (int i = -20; i < 20; i++)
            {
                float x0 = i * 17 + (j % 2) * 6, z0 = 29 + j * 14, sz = 14; int m = rng.Next(10); var c = m < 6 ? Color32.Lerp(H(0x6FA62E), H(0x94C043), Rnd(0, 1)) : m < 9 ? Color32.Lerp(H(0xC9B03C), H(0xDCC458), Rnd(0, 1)) : H(0x7FA3A0);
                k.color = c; k.Face(new Vector3(x0 + 0.4f, -0.42f, z0 + 0.4f), new Vector3(x0 + 0.4f, -0.42f, z0 + sz - 0.4f), new Vector3(x0 + 16.6f, -0.42f, z0 + sz - 0.4f), new Vector3(x0 + 16.6f, -0.42f, z0 + 0.4f)); k.color = H(0x7A6A3C); k.Box(new Vector3(x0 + 8.5f, -0.45f, z0), new Vector3(17, 0.3f, 0.8f)); k.Box(new Vector3(x0, -0.45f, z0 + sz / 2), new Vector3(0.8f, 0.3f, sz));
            }
            k.Spawn("Fields", Mats.Surf("ground"), root, false);
            k = new MeshKit(); for (int i = 0; i < 5200; i++)
            {
                bool rice = i > 1500; float x = Rnd(-36, 36), z = rice ? Rnd(29.6f, 46) : Rnd(11, 27); if (!rice && (Mathf.Abs(x - 3.6f) < 3 || z < 16.5f && Mathf.Abs(x) < 17)) continue; float h = rice ? Rnd(0.35f, 0.6f) : Rnd(0.07f, 0.2f), a = Rnd(0, 6.28f); var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (rice ? 0.10f : 0.05f); var p = new Vector3(x, rice ? -0.42f : FieldH(x, z), z);
                k.color = Color32.Lerp(H(0x5C8A2C), H(rice ? 0xB9C44C : 0x93A548), Rnd(0, 1)); int s = k.V(p - r); k.V(p + r); k.V(p + Vector3.up * h + r * Rnd(-1.5f, 1.5f)); k.Tri(s, s + 2, s + 1);
            }
            k.Spawn("Rice", Mats.Surf("leafy"), root, false);

            k = new MeshKit(); var lf = new MeshKit();
            // rào tre
            AlongRail((a, b, q, L) =>
            {
                int n = Mathf.RoundToInt(L / 0.62f); for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); k.color = Color32.Lerp(H(0xC7A85A), H(0x9E8A44), Rnd(0, 1)); k.Rod(p, p + Vector3.up * Rnd(0.80f, 0.90f), 0.032f, 7); if (i < n) { var p1 = Vector3.Lerp(a, b, (i + 1f) / n); var f = q * Vector3.forward * 0.03f; k.Rod(p + Vector3.up * 0.16f + f, p1 + Vector3.up * 0.66f + f, 0.017f, 5); k.Rod(p + Vector3.up * 0.66f - f, p1 + Vector3.up * 0.16f - f, 0.017f, 5); } }
                k.color = H(0xD2B568); k.Rod(a + Vector3.up * 0.70f, b + Vector3.up * 0.70f, 0.028f, 7); k.Rod(a + Vector3.up * 0.14f, b + Vector3.up * 0.14f, 0.028f, 7);
            });
            // đình làng
            {
                var o = new Vector3(4.2f, -0.05f, 23.6f); var q = Quaternion.Euler(0, 180, 0); k.color = H(0xA79C8C); k.Box(o + Vector3.up * 0.22f, new Vector3(13.0f, 0.55f, 6.6f)); k.color = H(0xB9AE9C); k.Box(o + new Vector3(0, 0.12f, -3.6f), new Vector3(3.4f, 0.32f, 0.9f));
                k.color = H(0x8C2F22); for (int i = 0; i < 6; i++) for (int s = 0; s < 2; s++) { float x = -5.6f + i * 2.24f; var p = o + new Vector3(x, 0.5f, -2.7f + s * 5.4f); k.Rod(p, p + Vector3.up * 2.5f, 0.15f, 10); }
                k.color = H(0x7A3A22); k.Box(o + new Vector3(0, 1.75f, 0.9f), new Vector3(11.4f, 2.5f, 3.4f)); k.color = H(0x4A2014); for (int i = 0; i < 5; i++) k.Box(o + new Vector3(-4.48f + i * 2.24f, 1.55f, -0.83f), new Vector3(1.5f, 2.0f, 0.08f)); k.color = H(0xD9A93A); k.Box(o + new Vector3(0, 2.92f, -2.75f), new Vector3(11.6f, 0.26f, 0.12f));
                Roof(k, o + Vector3.up * 2.95f, q, 7.9f, 4.7f, 3.0f, 1.0f, 0x8E3B26, 0xB9583A, 0.16f); k.color = H(0x7A3020); k.Box(o + Vector3.up * 5.98f, new Vector3(6.6f, 0.30f, 0.32f)); for (int s = -1; s <= 1; s += 2) { k.color = H(0xD9A93A); var pt = new List<Vector3>(); for (int i = 0; i < 8; i++) { float a = i * 0.5f; pt.Add(o + new Vector3(s * (3.3f - Mathf.Sin(a) * 0.32f), 6.1f + i * 0.09f, 0)); } k.Tube(pt, t => 0.12f * (1 - t * 0.7f), 7); }
                k.color = H(0xF0C850); k.Ellipsoid(o + Vector3.up * 6.45f, Vector3.one * 0.30f, 12, 8);
            }
            // nhà tranh
            void Hut(Vector3 o, float yaw) { var q = Quaternion.Euler(0, yaw, 0); k.color = H(0xC9A56C); k.Box(o + Vector3.up * 1.1f, new Vector3(6.0f, 2.2f, 3.4f), q); k.color = H(0x5A3A22); k.Box(o + q * new Vector3(0, 0.95f, -1.72f), new Vector3(1.1f, 1.9f, 0.06f), q); for (int s = -1; s <= 1; s += 2) k.Box(o + q * new Vector3(s * 1.9f, 1.25f, -1.72f), new Vector3(0.9f, 0.8f, 0.06f), q); k.color = H(0x7A5A34); for (int i = 0; i < 4; i++) k.Rod(o + q * new Vector3(-2.9f + i * 1.93f, 0, -2.4f), o + q * new Vector3(-2.9f + i * 1.93f, 2.1f, -2.4f), 0.06f); Roof(k, o + Vector3.up * 2.05f, q, 3.9f, 2.9f, 2.3f, 0, 0xA98A4C, 0xCDB070, 0.28f); }
            Hut(new Vector3(-17.5f, -0.05f, 20.5f), 18); Hut(new Vector3(20.5f, -0.05f, 18.5f), -24); Hut(new Vector3(-29, -0.05f, 14), 40);
            // đống rơm
            foreach (var p in new[] { new Vector3(13.6f, -0.1f, 13.2f), new Vector3(-19, -0.1f, 14.2f), new Vector3(27, -0.1f, 14) }) { k.color = H(0x7A5A34); k.Rod(p, p + Vector3.up * 3.3f, 0.05f); k.Loft(new[] { new Ring(p + Vector3.up * 3.0f, 0.10f, 0.10f, H(0xD8B85A)), new Ring(p + Vector3.up * 2.3f, 0.85f, 0.85f, H(0xE2C468)) { pleat = 0.05f }, new Ring(p + Vector3.up * 1.2f, 1.35f, 1.35f, H(0xCFAE50)) { pleat = 0.05f }, new Ring(p, 1.15f, 1.15f, H(0xB99A44)) { pleat = 0.05f } }, 22); }
            // cây đa có rễ buông
            {
                var o = new Vector3(-10.8f, -0.1f, 15.8f); k.color = H(0x7A6650); for (int i = 0; i < 9; i++) { float a = i * 0.7f, r = 0.45f; k.Tube(new[] { o + new Vector3(Mathf.Cos(a) * (r + 0.75f), 0, Mathf.Sin(a) * (r + 0.75f)), o + new Vector3(Mathf.Cos(a) * r, 0.9f, Mathf.Sin(a) * r), o + new Vector3(Mathf.Cos(a) * r * 0.8f, 2.6f, Mathf.Sin(a) * r * 0.8f), o + new Vector3(Mathf.Cos(a) * 1.4f, 4.4f, Mathf.Sin(a) * 1.4f), o + new Vector3(Mathf.Cos(a) * 3.0f, 5.8f, Mathf.Sin(a) * 2.6f) }, t => Mathf.Lerp(0.36f, 0.12f, t), 8); }
                k.color = H(0x8E7A60); for (int i = 0; i < 26; i++) { float a = Rnd(0, 6.28f), r = Rnd(1.2f, 3.3f); var p = o + new Vector3(Mathf.Cos(a) * r, Rnd(0, 1) < 0.4f ? 0 : Rnd(1.4f, 3.2f), Mathf.Sin(a) * r); k.Rod(p, new Vector3(p.x + Rnd(-0.2f, 0.2f), o.y + 5.4f, p.z), Rnd(0.018f, 0.045f), 4); }
                for (int i = 0; i < 9; i++) { float a = i * 0.7f, r = i == 0 ? 0 : 2.9f; Leaves(lf, o + new Vector3(Mathf.Cos(a) * r, 6.2f + (i == 0 ? 1.4f : Rnd(-0.4f, 0.6f)), Mathf.Sin(a) * r * 0.9f), new Vector3(2.1f, 1.5f, 1.9f), 420, 0.21f, 0x24521F, 0x79A33E); }
            }
            // bụi tre
            void Bamboo(float x, float z, int n) { for (int i = 0; i < n; i++) { float a = Rnd(0, 6.28f), r = Rnd(0.1f, 1.1f), lean = Rnd(0.6f, 2.4f), h = Rnd(5.5f, 8.5f); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var o = new Vector3(x, FieldH(x, z), z) + d * r; var pt = new List<Vector3>(); for (int j = 0; j <= 8; j++) { float t = j / 8f; pt.Add(o + d * (lean * t * t) + Vector3.up * (h * t * (1 - 0.12f * t * t))); } var c = Color32.Lerp(H(0x5E8A34), H(0xA9A84C), Rnd(0, 1)); k.color = c; k.Tube(pt, t => Mathf.Lerp(0.055f, 0.012f, t), 6); for (int j = 3; j <= 8; j++) Leaves(lf, pt[j], new Vector3(0.75f, 0.45f, 0.75f), 26, 0.17f, 0x3E7428, 0xA4C050); } }
            Bamboo(13.6f, 20.5f, 16); Bamboo(17.2f, 24, 14); Bamboo(-24, 18, 16); Bamboo(-22, 25, 14); Bamboo(27, 21, 16); Bamboo(-7.2f, 25.5f, 12); Bamboo(33, 15, 14);
            // chuối
            void Banana(float x, float z) { var o = new Vector3(x, FieldH(x, z), z); k.color = H(0x9AA65A); k.Rod(o, o + Vector3.up * 1.9f, 0.13f, 9); for (int i = 0; i < 8; i++) { var q = Quaternion.Euler(0, i * 137.5f, 0); var p = o + Vector3.up * 1.8f; float ang = Rnd(48, 72); const int seg = 9; for (int j = 0; j < seg; j++) { var d = q * (Quaternion.Euler(-ang, 0, 0) * Vector3.forward); var p1 = p + d * 0.24f; Vector3 s = q * Vector3.right; float W(float t) => 0.30f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.08f, 0.97f, t)); lf.color = Color32.Lerp(H(0x4C8A2E), H(0x9CC04A), Rnd(0, 0.8f)); float w0 = W(j / (float)seg), w1 = W((j + 1f) / seg); var up = Vector3.up * 0.06f; int v0 = lf.V(p); lf.V(p1); lf.V(p1 + s * w1 + up); lf.V(p + s * w0 + up); lf.Quad(v0, v0 + 1, v0 + 2, v0 + 3); v0 = lf.V(p); lf.V(p - s * w0 + up); lf.V(p1 - s * w1 + up); lf.V(p1); lf.Quad(v0, v0 + 1, v0 + 2, v0 + 3); p = p1; ang -= 13; } } }
            Banana(-13.8f, 19.4f); Banana(-14.9f, 18.2f); Banana(15.8f, 16.4f); Banana(17.0f, 15.4f); Banana(24, 16.5f); Banana(-21, 17.5f);
            // cờ hội ngũ sắc
            int[] cc = { 0xC8302A, 0xE8C23A, 0x2E6FB0, 0xF2EEE2, 0x2F8A4C }; foreach (var p in new[] { new Vector3(-8.2f, 0, 11.6f), new Vector3(-3.6f, 0, 12.0f), new Vector3(0.2f, 0, 12.0f), new Vector3(7.4f, 0, 11.8f), new Vector3(10.6f, 0, 9.6f), new Vector3(-11.2f, 0, 8.6f) }) { k.color = H(0xC7A85A); k.Rod(p, p + Vector3.up * 4.3f, 0.035f); for (int i = 0; i < 5; i++) { float s = 1.25f - i * 0.25f; k.color = H(cc[i]); k.Box(p + new Vector3(0.68f, 3.55f, 0), new Vector3(s, s, 0.012f + i * 0.006f)); } }
            // con trâu
            {
                var o = new Vector3(9.4f, -0.42f, 33.5f); var g = H(0x4A4440); k.color = g; k.Ellipsoid(o + Vector3.up * 1.05f, new Vector3(1.05f, 0.52f, 0.46f), 14, 9); k.Ellipsoid(o + new Vector3(-1.25f, 1.05f, 0), new Vector3(0.42f, 0.25f, 0.21f), 10, 7, Quaternion.Euler(0, 0, 22)); foreach (var l in new[] { new Vector2(-0.65f, -0.25f), new Vector2(-0.65f, 0.25f), new Vector2(0.65f, -0.25f), new Vector2(0.65f, 0.25f) }) k.Rod(o + new Vector3(l.x, 0, l.y), o + new Vector3(l.x, 0.8f, l.y), 0.12f, 7);
                k.color = H(0x2A2624); for (int s = -1; s <= 1; s += 2) k.Tube(new[] { o + new Vector3(-1.12f, 1.25f, s * 0.12f), o + new Vector3(-1.05f, 1.42f, s * 0.42f), o + new Vector3(-0.85f, 1.62f, s * 0.55f) }, t => 0.06f * (1.15f - t), 6);
            }
            // cau cao
            var areca = PalmMesh(21, 9.0f, new Vector2(0.15f, 0.1f)); var pm = Mats.Surf("palm"); foreach (var p in new[] { new Vector3(-3.4f, 0, 21.4f), new Vector3(12.0f, 0, 22.4f), new Vector3(-20.4f, 0, 23), new Vector3(24, 0, 23.5f), new Vector3(16.8f, 0, 20.4f) }) { var g = new GameObject("areca", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root, false); g.transform.localPosition = p + Vector3.down * 0.1f; g.transform.localRotation = Quaternion.Euler(0, p.x * 50, 0); g.transform.localScale = new Vector3(0.62f, 0.92f, 0.62f); g.GetComponent<MeshFilter>().sharedMesh = areca; g.GetComponent<MeshRenderer>().sharedMaterial = pm; }
            // quán nước
            { var s = new Vector3(10.6f, 0, 13.6f); k.color = H(0x8A6238); k.Box(s + Vector3.up * 0.5f, new Vector3(2.4f, 1.0f, 0.8f), Quaternion.Euler(0, 28, 0)); Umbrella(k, s + new Vector3(0.2f, 0, 0.7f), 1.7f, true, 0); }
            k.Spawn("Village", Mats.Surf("village", 0.10f, 0.04f, 0.16f, twoSided: true), root); lf.Spawn("Trees", Mats.Surf("leafy"), root);
            var sg = new MeshKit(); Board(sg, new Vector3(4.2f, 2.52f, 20.72f), 2.3f, 0.58f, 0, Uv(5, 0, 0.5f)); Board(sg, new Vector3(10.40f, 0.55f, 13.22f), 2.1f, 0.56f, 28, Uv(5, 0.5f, 1)); sg.Spawn("VillageSigns", Signs2, root); SideSigns(2);
        }
    }
}
