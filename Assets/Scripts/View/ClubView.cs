using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Khu sân nhìn từ trên xuống: sân, quán nước, cửa hàng, khán đài, đường cái và xe. Dựng theo bậc nâng cấp.
    /// Cả khu thu nhỏ 0.4 lần để vừa tầm bóng đổ của máy quay.
    public class ClubView : MonoBehaviour
    {
        public const float K = 0.4f; static readonly Vector3 At = new Vector3(0, 0, -400);
        readonly Dictionary<string, (GameObject g, int lv)> built = new Dictionary<string, (GameObject, int)>(); readonly Dictionary<string, float> bounce = new Dictionary<string, float>();
        MiniCrowd crowd; readonly Transform[] balls = new Transform[7], coins = new Transform[8], cars = new Transform[3]; readonly float[] carX = { -30, 44, 12 }, carV = { 9, -8, 7 }; GameObject glow; readonly MiniCrowd.Pose[] staff = new MiniCrowd.Pose[4];
        static Color32 H(int h) => MeshKit.Hex(h); static Material Props => Mats.Surf("clubprops", 0.18f, 0.06f, 0.06f, detailScale: 1.4f);

        public static ClubView Create()
        {
            var v = new GameObject("Club").AddComponent<ClubView>(); v.transform.position = At; v.transform.localScale = Vector3.one * K; v.Ground(); v.crowd = MiniCrowd.Create(v.transform, 60);
            var k = new MeshKit { color = H(0xF6DC2E) }; k.Ellipsoid(Vector3.zero, Vector3.one * 0.19f, 8, 6); for (int i = 0; i < 7; i++) v.balls[i] = (i == 0 ? k.Spawn("ball", Props, v.transform) : Instantiate(v.balls[0].gameObject, v.transform)).transform;
            k = new MeshKit(); var gold = H(0xFFC02E); var dark = H(0xD98E12); k.Loft(new[] { new Ring(new Vector3(0, 0.07f, 0), 0.36f, 0.36f, gold), new Ring(new Vector3(0, 0.07f, 0), 0.42f, 0.42f, dark), new Ring(new Vector3(0, -0.07f, 0), 0.42f, 0.42f, dark), new Ring(new Vector3(0, -0.07f, 0), 0.36f, 0.36f, gold) }, 14);
            for (int i = 0; i < 8; i++) v.coins[i] = (i == 0 ? k.Spawn("coin", Mats.Surf("clubcoin", 0.6f, 0.5f, 0), v.transform) : Instantiate(v.coins[0].gameObject, v.transform)).transform;
            int[] paint = { 0xE5484D, 0xF4F1E8, 0x2F9BE0 }; for (int i = 0; i < 3; i++) v.cars[i] = Car(H(paint[i]), i == 1).Spawn("car", Props, v.transform).transform; return v;
        }
        public Vector3 World(Vector2 p, float h = 0) => At + new Vector3(p.x, h, p.y) * K;

        static void Flat(MeshKit k, float x0, float z0, float x1, float z1, float y, Color32 c) { k.color = c; k.Face(new Vector3(x0, y, z0), new Vector3(x0, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, z0)); }
        static void Box(MeshKit k, float x, float y, float z, float w, float h, float d, Color32 c, float yaw = 0) { k.color = c; k.Box(new Vector3(x, y + h / 2, z), new Vector3(w, h, d), Quaternion.Euler(0, yaw, 0)); }
        static void Shade(MeshKit k, float x, float z, float y, float r, Color32 a, Color32 b)
        {   // dù tám múi hai màu
            for (int i = 0; i < 8; i++) { float u = i * Mathf.PI / 4, w = u + Mathf.PI / 4; k.color = i % 2 == 0 ? a : b; int o = k.V(new Vector3(x, y + 0.5f, z)); k.V(new Vector3(x + Mathf.Cos(u) * r, y, z + Mathf.Sin(u) * r)); k.V(new Vector3(x + Mathf.Cos(w) * r, y, z + Mathf.Sin(w) * r)); k.Tri(o, o + 2, o + 1); }
            k.color = H(0xD8DCE0); k.Rod(new Vector3(x, 0, z), new Vector3(x, y + 0.5f, z), 0.05f, 6);
        }
        static void Palm(MeshKit k, float x, float z, float s, int i)
        {
            float h = 3.1f * s, bend = (i % 3 - 1) * 0.35f; k.color = H(0x9A7A54); k.Rod(new Vector3(x, 0, z), new Vector3(x + bend * 0.4f, h * 0.55f, z), 0.13f * s, 6); k.Rod(new Vector3(x + bend * 0.4f, h * 0.55f, z), new Vector3(x + bend, h, z), 0.10f * s, 6); var (a, b) = Decor.Paint[1][3];
            for (int l = 0; l < 8; l++) { float u = (l + i * 0.37f) * Mathf.PI / 4; k.color = H(l % 2 == 0 ? a : b); for (int q = 0; q < 2; q++) k.Ellipsoid(new Vector3(x + bend + Mathf.Cos(u) * (0.5f + q * 0.62f) * s, h + (0.12f - q * 0.36f) * s, z + Mathf.Sin(u) * (0.5f + q * 0.62f) * s), new Vector3(0.40f - q * 0.08f, 0.12f, 0.40f - q * 0.08f) * s, 6, 4); }
        }
        static void Tree(MeshKit k, float x, float z, float s, int kind, int style)
        {
            k.color = H(0x7A5A3C); k.Rod(new Vector3(x, 0, z), new Vector3(x, 1.4f * s, z), 0.16f * s, 6); int[] g = { 0x4E8F3A, 0x6BA544, 0x3F7F3C, 0x86B04A }; if (style > 0 && style != 3) { var (a, b) = Decor.Paint[1][style]; g = new[] { a, b, b, a }; }
            k.color = H(g[kind % 4]); k.Ellipsoid(new Vector3(x, 2.1f * s, z), new Vector3(1.15f, 1.0f, 1.15f) * s, 9, 6); k.color = H(g[(kind + 1) % 4]); k.Ellipsoid(new Vector3(x + 0.35f * s, 2.8f * s, z - 0.2f * s), new Vector3(0.75f, 0.7f, 0.75f) * s, 9, 6);
        }
        static MeshKit Car(Color32 c, bool van)
        {
            var k = new MeshKit(); var glass = H(0x24435C); Box(k, 0, 0.35f, 0, 3.6f, 0.75f, 1.7f, c); if (van) { Box(k, -0.35f, 1.1f, 0, 2.7f, 0.95f, 1.6f, c); Box(k, 1.02f, 1.12f, 0, 0.1f, 0.6f, 1.4f, glass); Box(k, 0.5f, 1.25f, 0, 0.7f, 0.5f, 1.64f, glass); } else { Box(k, -0.15f, 1.1f, 0, 1.9f, 0.62f, 1.45f, glass); Box(k, -0.15f, 1.7f, 0, 1.6f, 0.08f, 1.4f, c); }
            for (int i = 0; i < 4; i++) { k.color = H(0x1C1F24); float x = i < 2 ? 1.1f : -1.1f, z = i % 2 == 0 ? 0.78f : -0.78f; k.Tube(new[] { new Vector3(x, 0.36f, z - 0.14f), new Vector3(x, 0.36f, z + 0.14f) }, _ => 0.36f, 10); k.Ellipsoid(new Vector3(x, 0.36f, z), new Vector3(0.36f, 0.36f, 0.17f), 10, 6); }
            Box(k, 1.8f, 0.65f, 0.5f, 0.06f, 0.2f, 0.35f, H(0xFFF3C4)); Box(k, 1.8f, 0.65f, -0.5f, 0.06f, 0.2f, 0.35f, H(0xFFF3C4)); return k;
        }

        void Ground()
        {
            var k = new MeshKit(); var rng = new System.Random(3); float R(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());
            const int nx = 50, nz = 40; for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++) { float x = Mathf.Lerp(-95, 95, i / (float)nx), z = Mathf.Lerp(-60, 80, j / (float)nz); k.color = Color32.Lerp(H(0x6E9A44), H(0x8DB457), Mathf.PerlinNoise(x * 0.17f + 40, z * 0.17f + 40)); k.V(new Vector3(x, -0.03f, z)); }
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int a = j * (nx + 1) + i; k.Quad(a, a + nx + 1, a + nx + 2, a + 1); }
            Flat(k, -18.8f, -10.1f, 18.8f, 14.8f, 0, H(0xCFC6B4)); Flat(k, -95, -12.8f, 95, -10.3f, 0, H(0xBFBAB0)); Flat(k, -95, -16.4f, 95, -12.8f, 0, H(0x4A4F57)); Flat(k, -95, -18.2f, 95, -16.4f, 0, H(0xBFBAB0)); Flat(k, -1.7f, -10.4f, 1.7f, -10f, 0.01f, H(0xCFC6B4));
            for (int i = -23; i <= 23; i++) Flat(k, i * 4 - 0.9f, -14.7f, i * 4 + 0.9f, -14.5f, 0.02f, H(0xF1EDE0)); for (int i = 0; i < 7; i++) Flat(k, -1.7f + i * 0.52f, -16.2f, -1.4f + i * 0.52f, -13f, 0.02f, H(0xF1EDE0));
            k.Spawn("ground", Mats.Surf("clubground", 0.04f, 0.02f, 0.22f, detailScale: 1.1f), transform, false);
            k = new MeshKit();   // hàng rào cây, cổng, cây to
            void Hedge(float x0, float z0, float x1, float z1) { float L = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(z1 - z0)); int n = Mathf.RoundToInt(L / 0.75f); for (int i = 0; i <= n; i++) { float u = i / (float)n; k.color = Color32.Lerp(H(0x3F7F3C), H(0x5C9A45), R(0, 1)); k.Ellipsoid(new Vector3(Mathf.Lerp(x0, x1, u), 0.38f, Mathf.Lerp(z0, z1, u)), new Vector3(0.55f, R(0.45f, 0.58f), 0.45f), 7, 5); } }
            Hedge(-18.9f, -10.2f, -2.1f, -10.2f); Hedge(2.1f, -10.2f, 18.9f, -10.2f); Hedge(-19, -10.2f, -19, 14.9f); Hedge(19, -10.2f, 19, 14.9f); Hedge(-19, 15, 19, 15);
            k.Spawn("green", Props, transform);
        }

        // ---------- Trang trí ----------
        int[] decor = new int[Decor.Kinds];
        public void Paint(int[] d) { decor = (int[])d.Clone(); var (a, b) = Decor.Paint[3][decor[3]]; crowd.Uniform(a, b); }
        /// Cổng, biển hiệu và quầy lễ tân; kiểu sau có thêm cờ hoặc đèn.
        static MeshKit Gate(int style)
        {
            var k = new MeshKit(); var (m, n) = Decor.Paint[2][style]; for (int s = -1; s <= 1; s += 2) { Box(k, s * 1.75f, 0, 0, 0.4f, 2.7f, 0.4f, style == 4 ? H(m) : H(0xF4F1E8)); Box(k, s * 1.75f, 2.7f, 0, 0.55f, 0.16f, 0.55f, H(n)); if (style > 0) { k.color = H(0xD8DCE0); k.Rod(new Vector3(s * 1.75f, 2.8f, 0), new Vector3(s * 1.75f, 4.3f, 0), 0.04f, 5); Box(k, s * 1.75f + 0.42f, 3.75f, 0, 0.8f, 0.5f, 0.04f, H(m)); Box(k, s * 1.75f + 0.42f, 3.93f, -0.01f, 0.8f, 0.14f, 0.05f, H(n)); } }
            float w = style > 2 ? 4.3f : 3.3f, h = style > 2 ? 0.85f : 0.62f; Box(k, 0, 2.55f, 0, w, h, 0.2f, H(m)); if (style > 0) { Box(k, 0, 2.55f + h, 0, w + 0.1f, 0.09f, 0.26f, H(n)); Box(k, 0, 2.47f, 0, w + 0.1f, 0.09f, 0.26f, H(n)); } k.color = H(0xF6DC2E); k.Ellipsoid(new Vector3(0, 2.55f + h / 2, -0.16f), new Vector3(0.24f, 0.24f, 0.08f) * (style > 2 ? 1.35f : 1), 10, 6);
            Box(k, 3.4f, 0, 1.1f, 1.7f, 0.85f, 0.6f, H(m)); Box(k, 3.4f, 0.85f, 1.1f, 1.9f, 0.1f, 0.75f, H(0xF4F1E8)); Shade(k, 3.4f, 1.4f, 1.75f, 1.35f, style == 0 ? H(0xE5484D) : H(m), H(0xF4F1E8)); return k;
        }
        static MeshKit Trees(int style)
        {
            var k = new MeshKit(); var rng = new System.Random(4);
            float[] tx = { -22, -25.5f, -21.8f, -24.5f, -22, -25, 22, 25.2f, 21.9f, 24.4f, 22.3f, 25, -17, -11, -4, 3, 10, 16.5f, -20, 20, -14, 0, 13, -31, 31, -30, 30, -9, 7, -27, -16, -6, 8, 18, 28 }, tz = { -8, -3, 2, 6, 11, 15, -8, -4, 1, 6, 10.5f, 15, 17.5f, 18.5f, 17.2f, 18.4f, 17.6f, 18.2f, 18, 17.8f, 22, 22.5f, 22, 0, 2, 12, 13, 26, 26, -21, -20.6f, -21.5f, -20.4f, -21.3f, -21 };
            for (int i = 0; i < tx.Length; i++) { float s = 0.85f + 0.4f * (float)rng.NextDouble(); if (style == 3 && i % 4 != 3) Palm(k, tx[i], tz[i], s, i); else Tree(k, tx[i], tz[i], s, i, style); } return k;
        }

        // ---------- Những thứ đổi theo bậc nâng cấp ----------
        public void Show(Club c, bool pop)
        {
            for (int i = 0; i < 6; i++) { int n = i; Put("court" + i, c.lv[0] > i ? 1 + decor[0] * 10 : 0, ClubLife.CourtAt(i), l => CourtTile(n, l), pop); }
            Put("trees", decor[1], Vector2.zero, Trees, false); Put("gate", decor[2], new Vector2(0, -10.2f), Gate, pop);
            Put("cafe", c.lv[2], new Vector2(-12.8f, 12.4f), Cafe, pop); Put("shop", c.lv[3], new Vector2(-4.4f, 12.4f), Shop, pop); Put("coach", c.lv[4], new Vector2(12.9f, 12.4f), Wall, pop); Put("stand", c.lv[5], new Vector2(4, 12), Stand, pop); Put("light", c.lv[1], Vector2.zero, Lights, false);
        }
        void Put(string n, int lv, Vector2 at, System.Func<int, MeshKit> make, bool pop)
        {
            if (built.TryGetValue(n, out var b)) { if (b.lv == lv) return; foreach (var f in b.g.GetComponentsInChildren<MeshFilter>()) Destroy(f.sharedMesh); Destroy(b.g); if (pop) bounce[n] = 0; }
            var g = make(lv).Spawn(n, Props, transform); g.transform.localPosition = new Vector3(at.x, 0, at.y); built[n] = (g, lv); if (n != "light") return;
            var k = new MeshKit { color = H(0xFFFFFF) }; for (int i = 0; i < lv; i++) { var p = Mast[i]; for (int s = -1; s <= 1; s += 2) k.Box(new Vector3(p.x + s * 0.42f, 5.13f, p.y - 0.1f), new Vector3(0.66f, 0.13f, 0.62f)); } glow = k.Spawn("glow", Mats.Fx(3, new Color(4.2f, 4.0f, 3.2f, 1)), g.transform, false); glow.SetActive(false);
        }
        static readonly Vector2[] Mast = { new Vector2(-5.8f, 0.5f), new Vector2(5.8f, 0.5f), new Vector2(-17.9f, 0.5f), new Vector2(17.9f, 0.5f), new Vector2(0, 8.9f) };
        static MeshKit Lights(int lv) { var k = new MeshKit(); Flat(k, 0, 0, 0.01f, 0.01f, -0.02f, H(0xCFC6B4)); for (int i = 0; i < lv; i++) { var p = Mast[i]; k.color = H(0x3A4450); k.Rod(new Vector3(p.x, 0, p.y), new Vector3(p.x, 5.2f, p.y), 0.09f, 7); Box(k, p.x, 5.15f, p.y, 1.7f, 0.14f, 0.55f, H(0x3A4450)); } return k; }

        static MeshKit CourtTile(int i, int lv)
        {
            var k = new MeshKit(); if (lv == 0)
            {   // chưa mở: bãi cỏ có cọc và biển dấu cộng
                Flat(k, -5.2f, -3.2f, 5.2f, 3.2f, 0.02f, H(0x9DB26A)); Flat(k, -4.6f, -2.6f, 4.6f, 2.6f, 0.03f, H(0x8FA75E)); for (int s = 0; s < 4; s++) Box(k, s < 2 ? -5 : 5, 0, s % 2 == 0 ? -3 : 3, 0.16f, 0.6f, 0.16f, H(0xF4F1E8)); Box(k, 0, 0, 0, 0.14f, 1.1f, 0.14f, H(0x8A6A48)); Box(k, 0, 0.95f, -0.02f, 1.5f, 0.95f, 0.12f, H(0xF7B82C)); Box(k, 0, 1.36f, -0.1f, 0.62f, 0.14f, 0.08f, H(0x1E2228)); Box(k, 0, 1.12f, -0.1f, 0.14f, 0.62f, 0.08f, H(0x1E2228)); return k;
            }
            int[] outer = { 0x1F8A84, 0x2F7D4F, 0x7A4A8C, 0xB85A3A, 0x2B6CA3, 0x3E8F5E }, inner = { 0x1F5FA8, 0x2B6CB8, 0x2C5FA0, 0x1F7F8A, 0x2F8A5A, 0x2A5FB0 }; var W = H(0xFFFFFF); if (lv > 10) { var (a, b) = Decor.Paint[0][lv / 10]; outer[i] = a; inner[i] = b; }
            Flat(k, -5.2f, -3.2f, 5.2f, 3.2f, 0.02f, H(outer[i])); Flat(k, -4.4f, -2.4f, 4.4f, 2.4f, 0.035f, H(inner[i])); Flat(k, -1.4f, -2.4f, 1.4f, 2.4f, 0.045f, Color32.Lerp(H(inner[i]), H(0xE8864A), 0.75f));
            void L(float x0, float z0, float x1, float z1) => Flat(k, x0, z0, x1, z1, 0.06f, W); const float t = 0.06f; L(-4.4f, 2.4f - t, 4.4f, 2.4f + t); L(-4.4f, -2.4f - t, 4.4f, -2.4f + t); L(-4.4f - t, -2.4f, -4.4f + t, 2.4f); L(4.4f - t, -2.4f, 4.4f + t, 2.4f); L(-1.4f - t, -2.4f, -1.4f + t, 2.4f); L(1.4f - t, -2.4f, 1.4f + t, 2.4f); L(-4.4f, -t, -1.4f, t); L(1.4f, -t, 4.4f, t);
            for (int s = -1; s <= 1; s += 2) { k.color = H(0x22303C); k.Rod(new Vector3(0, 0, s * 2.7f), new Vector3(0, 0.95f, s * 2.7f), 0.06f, 6); }
            Box(k, 0, 0.12f, 0, 0.03f, 0.68f, 5.4f, H(0x37434F)); Box(k, 0, 0.78f, 0, 0.09f, 0.1f, 5.4f, W); Box(k, -4.9f, 0, 2.95f, 0.5f, 0.35f, 0.3f, H(0xF7B82C)); return k;
        }
        static void Empty(MeshKit k, float w, float d) { Flat(k, -w / 2, -d / 2, w / 2, d / 2, 0.02f, H(0xB7AE9B)); for (int s = 0; s < 4; s++) Box(k, (s < 2 ? -1 : 1) * w / 2, 0, (s % 2 == 0 ? -1 : 1) * d / 2, 0.14f, 0.5f, 0.14f, H(0xF7B82C)); Box(k, 0, 0, 0, 0.14f, 0.9f, 0.14f, H(0x8A6A48)); Box(k, 0, 0.8f, 0, 1.2f, 0.75f, 0.1f, H(0xF7B82C)); Box(k, 0, 1.12f, -0.08f, 0.5f, 0.12f, 0.06f, H(0x1E2228)); Box(k, 0, 0.93f, -0.08f, 0.12f, 0.5f, 0.06f, H(0x1E2228)); }
        static void House(MeshKit k, float w, float h, Color32 wall, Color32 a, Color32 b)
        {
            Box(k, 0, 0, 1.1f, w, h, 1.9f, wall); Box(k, 0, h, 1.1f, w + 0.3f, 0.18f, 2.2f, a); int n = Mathf.RoundToInt(w / 0.6f); for (int i = 0; i < n; i++) { float x = -w / 2 + (i + 0.5f) * w / n; k.color = i % 2 == 0 ? a : b; k.Box(new Vector3(x, h - 0.35f, -0.25f), new Vector3(w / n, 0.09f, 1.0f), Quaternion.Euler(-22, 0, 0)); }
            Box(k, 0, 0.75f, 0.1f, w * 0.82f, 0.75f, 0.08f, H(0x24435C)); Box(k, 0, 0.6f, 0.0f, w * 0.88f, 0.12f, 0.4f, H(0xF4F1E8));
        }
        static MeshKit Cafe(int lv)
        {
            var k = new MeshKit(); if (lv == 0) { Empty(k, 6.5f, 2.6f); return k; } House(k, 5.2f, 2.1f, H(0xF3E3C8), H(0xE5484D), H(0xF4F1E8)); k.color = H(0xF4F1E8); k.Loft(new[] { new Ring(new Vector3(1.6f, 3.3f, 1.1f), 0.42f, 0.42f, H(0xF4F1E8)), new Ring(new Vector3(1.6f, 2.35f, 1.1f), 0.3f, 0.3f, H(0xF4F1E8)) }, 12); k.color = H(0x6B4226); k.Ellipsoid(new Vector3(1.6f, 3.3f, 1.1f), new Vector3(0.37f, 0.05f, 0.37f), 12, 4);
            for (int i = 0; i < lv; i++)
            {
                float x = -16.6f + i * 1.75f + 12.8f, z = -1.8f; k.color = H(0xF4F1E8); k.Loft(new[] { new Ring(new Vector3(x, 0.72f, z), 0.34f, 0.34f, H(0xF4F1E8)), new Ring(new Vector3(x, 0.66f, z), 0.34f, 0.34f, H(0xF4F1E8)) }, 12); Box(k, x + 0.08f, 0.72f, z, 0.1f, 0.16f, 0.1f, H(0xE8864A));
                for (int s = -1; s <= 1; s += 2) Box(k, x + s * 0.58f, 0, z, 0.34f, 0.42f, 0.36f, H(0xB07A4A)); Shade(k, x, z + 0.25f, 1.9f, 0.95f, H(i % 2 == 0 ? 0x2F9BE0 : 0xF7B82C), H(0xF4F1E8));
            }
            return k;
        }
        static MeshKit Shop(int lv)
        {
            var k = new MeshKit(); if (lv == 0) { Empty(k, 5, 2.6f); return k; } House(k, 4.6f, 2.1f, H(0xD9ECF2), H(0x2B6CA3), H(0xF4F1E8)); int[] c = { 0xE5484D, 0xF7B82C, 0x45B36B, 0x7A4A8C, 0x2F9BE0 };
            for (int i = 0; i < lv; i++) { float x = -1.7f + i * 0.85f; k.color = H(c[i]); k.Ellipsoid(new Vector3(x, 1.15f, -0.02f), new Vector3(0.24f, 0.30f, 0.05f), 10, 6); Box(k, x, 0.68f, -0.02f, 0.08f, 0.22f, 0.06f, H(0x1E2228)); }
            k.color = H(0xE5484D); k.Ellipsoid(new Vector3(-1.2f, 3.0f, 1.1f), new Vector3(0.55f, 0.68f, 0.12f), 14, 8); Box(k, -1.2f, 2.0f, 1.1f, 0.18f, 0.5f, 0.14f, H(0x1E2228)); k.color = H(0xF6DC2E); k.Ellipsoid(new Vector3(-0.3f, 2.65f, 1.1f), Vector3.one * 0.27f, 10, 7); return k;
        }
        static MeshKit Wall(int lv)
        {
            var k = new MeshKit(); if (lv == 0) { Empty(k, 5.5f, 2.6f); return k; } Flat(k, -2.9f, -2.7f, 2.9f, 1.5f, 0.02f, H(0x2F7D4F)); Box(k, 0, 0, 1.55f, 5.8f, 2.3f, 0.25f, H(0x14746F)); Box(k, 0, 0.9f, 1.40f, 5.8f, 0.09f, 0.06f, H(0xFFFFFF)); int[] c = { 0xE5484D, 0xF7B82C, 0x2F9BE0, 0xE8864A, 0x45B36B };
            for (int i = 0; i < lv; i++) { k.color = H(c[i]); k.Ellipsoid(new Vector3(-2.2f + i * 1.1f, 1.6f, 1.40f), new Vector3(0.33f, 0.33f, 0.05f), 14, 6); k.color = H(0xFFFFFF); k.Ellipsoid(new Vector3(-2.2f + i * 1.1f, 1.6f, 1.38f), new Vector3(0.17f, 0.17f, 0.06f), 12, 6); }
            Box(k, 2.4f, 0, -0.9f, 0.6f, 0.5f, 0.6f, H(0xD8DCE0)); k.color = H(0xF6DC2E); for (int i = 0; i < 5; i++) k.Ellipsoid(new Vector3(2.25f + i % 3 * 0.15f, 0.54f, -1f + i / 3 * 0.2f), Vector3.one * 0.13f, 6, 5); return k;
        }
        static MeshKit Stand(int lv)
        {
            var k = new MeshKit(); if (lv == 0) { Empty(k, 6.4f, 2.6f); return k; } int rows = ClubLife.StandRows(lv); int[] c = { 0xE5484D, 0xF4F1E8, 0x2F9BE0 };
            for (int r = 0; r < rows; r++) { Box(k, 0, 0, -1.3f + r * 0.9f, 6.8f, 0.35f + r * 0.45f, 0.9f, H(0x9AA3AC)); for (int i = 0; i < 8; i++) Box(k, -2.8f + i * 0.8f, 0.35f + r * 0.45f, -1.15f + r * 0.9f, 0.62f, 0.12f, 0.45f, H(c[(i + r) % 3])); }
            if (lv > 3) { float b = -1.3f + rows * 0.9f; for (int s = -1; s <= 1; s += 2) { k.color = H(0xD8DCE0); k.Rod(new Vector3(s * 3.3f, 0, b), new Vector3(s * 3.3f, 3.9f, b), 0.07f, 6); } k.color = H(0x14746F); k.Box(new Vector3(0, 3.9f, b - 0.9f), new Vector3(7.2f, 0.12f, 2.6f), Quaternion.Euler(-8, 0, 0)); }
            if (lv > 4) for (int i = 0; i < 7; i++) { float x = -3 + i; k.color = H(0xD8DCE0); k.Rod(new Vector3(x, 3.9f, 1.5f), new Vector3(x, 5.1f, 1.5f), 0.03f, 5); Box(k, x + 0.28f, 4.7f, 1.5f, 0.5f, 0.36f, 0.03f, H(c[i % 3])); }
            return k;
        }

        // ---------- Mỗi khung hình ----------
        public void Tick(ClubLife life, float dt)
        {
            foreach (var n in new List<string>(bounce.Keys)) { float t = bounce[n] += dt; float s = t > 0.7f ? 1 : 1 + Mathf.Sin(t * 14) * 0.16f * (1 - t / 0.7f); built[n].g.transform.localScale = new Vector3(1 / s, s, 1 / s); if (t > 0.7f) bounce.Remove(n); }
            crowd.Begin(); foreach (var g in life.guests) crowd.Add(g.id, new MiniCrowd.Pose { at = new Vector3(g.pos.x, g.h, g.pos.y), yaw = g.yaw, act = Act(g), speed = g.speed, swing = g.swing });
            float now = Time.time; crowd.Add(9001, new MiniCrowd.Pose { at = new Vector3(3.4f, 0, -8.3f), yaw = 180, act = life.Waiting > 0 ? MiniCrowd.Act.Wave : MiniCrowd.Act.Stand, swing = 9 }); if (life.club.lv[2] > 0) crowd.Add(9002, new MiniCrowd.Pose { at = new Vector3(-13.6f, 0, 12.0f), yaw = 180, act = MiniCrowd.Act.Stand, swing = 9 });
            if (life.club.lv[4] > 0) crowd.Add(9003, new MiniCrowd.Pose { at = new Vector3(14.3f, 0, 10.9f), yaw = -70, act = life.guests.Exists(g => g.st == ClubLife.St.Lesson) ? MiniCrowd.Act.Wave : MiniCrowd.Act.Stand, swing = 9 }); crowd.End(now);
            for (int i = 0; i < 6; i++) { var r = life.courts[i]; bool on = r.p != null && r.on; balls[i].gameObject.SetActive(on); if (on) { var b = r.Ball; balls[i].localPosition = r.pause > 0 ? new Vector3(r.to.x, 0.2f, r.to.z) : b; } }
            var les = life.guests.Find(g => g.st == ClubLife.St.Lesson); balls[6].gameObject.SetActive(les != null); if (les != null) { float u = Mathf.PingPong(les.t * 1.25f, 1); balls[6].localPosition = new Vector3(les.pos.x + 0.3f, 0.75f + 0.7f * u, Mathf.Lerp(les.pos.y + 0.4f, 13.75f, u)); if (u < 0.08f && les.swing > 0.5f) les.swing = 0; }
            for (int i = 0; i < 8; i++) { bool on = i < life.coins.Count; coins[i].gameObject.SetActive(on); if (!on) continue; var c = life.coins[i]; float hop = c.t < 0.5f ? Mathf.Sin(c.t * 2 * Mathf.PI) * 1.2f : 0; coins[i].localPosition = new Vector3(c.pos.x, 0.75f + hop + 0.1f * Mathf.Sin(now * 3 + i), c.pos.y); coins[i].localRotation = Quaternion.Euler(0, now * 170 + i * 40, 0) * Quaternion.Euler(90, 0, 0); coins[i].localScale = Vector3.one * (c.t > 13 && Mathf.Repeat(now * 5, 1) < 0.4f ? 0.6f : 1.15f); }
            for (int i = 0; i < 3; i++) { carX[i] += carV[i] * dt; if (Mathf.Abs(carX[i]) > 60) carX[i] = -60 * Mathf.Sign(carV[i]); cars[i].localPosition = new Vector3(carX[i], 0, carV[i] > 0 ? -15.4f : -13.7f); cars[i].localRotation = Quaternion.Euler(0, carV[i] > 0 ? 0 : 180, 0); }
            if (glow) glow.SetActive(life.hour > 17.5f);
        }
        static MiniCrowd.Act Act(ClubLife.Guest g) => g.st == ClubLife.St.Walk ? MiniCrowd.Act.Walk : g.st == ClubLife.St.Play || g.st == ClubLife.St.Lesson ? MiniCrowd.Act.Play : g.st == ClubLife.St.Sit ? MiniCrowd.Act.Sit : g.st == ClubLife.St.Watch ? MiniCrowd.Act.Cheer : g.st == ClubLife.St.Angry ? MiniCrowd.Act.Angry : MiniCrowd.Act.Stand;
    }

    /// Đám đông tí hon: mọi người chung một lưới, tính lại mỗi khung hình, nên mấy chục người vẫn chỉ tốn một lần vẽ.
    public class MiniCrowd : MonoBehaviour
    {
        public enum Act { Stand, Walk, Play, Sit, Cheer, Angry, Wave }
        public struct Pose { public Vector3 at; public float yaw, speed, swing; public Act act; }
        class Slot { public int id = -1; public bool used, girl, cap; public Pose p; public float phase; }
        const float Big = 1.28f; const int Torso = 0, Head = 1, ArmL = 2, ArmR = 3, LegL = 4, LegR = 5, Bat = 6, Tail = 7, Skirt = 8, Cap = 9, Parts = 10;
        static Vector3[] tv, tn; static int[] tt, tp; static byte[] ts; Slot[] slots; Vector3[] v, n; Color32[] col; Mesh mesh; readonly Vector3[] pos = new Vector3[Parts]; readonly Quaternion[] rot = new Quaternion[Parts]; bool paint;

        /// Một người mẫu gồm mười mảnh, màu ghi bằng số ô để tô riêng từng người.
        static void Template()
        {
            var V = new List<Vector3>(); var N = new List<Vector3>(); var T = new List<int>(); var P = new List<int>(); var S = new List<byte>();
            void Add(int part, int slot, System.Action<MeshKit> make) { var k = new MeshKit(); make(k); var m = k.Build("p"); int o = V.Count; V.AddRange(k.v); N.AddRange(m.normals); foreach (var i in k.t) T.Add(o + i); for (int i = 0; i < k.v.Count; i++) { P.Add(part); S.Add((byte)slot); } Destroy(m); }
            Add(Torso, 2, k => k.Ellipsoid(new Vector3(0, 0.27f, 0), new Vector3(0.24f, 0.33f, 0.18f), 9, 6)); Add(Torso, 3, k => k.Ellipsoid(new Vector3(0, 0.02f, 0), new Vector3(0.22f, 0.16f, 0.18f), 8, 5));
            Add(Head, 0, k => k.Ellipsoid(new Vector3(0, 0.22f, 0.01f), new Vector3(0.24f, 0.25f, 0.24f), 10, 7)); Add(Head, 1, k => k.Ellipsoid(new Vector3(0, 0.29f, -0.045f), new Vector3(0.265f, 0.225f, 0.245f), 10, 7)); for (int s = -1; s <= 1; s += 2) Add(Head, 6, k => k.Ellipsoid(new Vector3(s * 0.09f, 0.22f, 0.235f), new Vector3(0.028f, 0.04f, 0.02f), 5, 4));
            for (int s = 0; s < 2; s++) { Add(ArmL + s, 2, k => k.Ellipsoid(new Vector3(0, -0.09f, 0), new Vector3(0.09f, 0.15f, 0.09f), 6, 5)); Add(ArmL + s, 0, k => k.Ellipsoid(new Vector3(0, -0.30f, 0), new Vector3(0.065f, 0.17f, 0.065f), 6, 5)); Add(LegL + s, 3, k => k.Ellipsoid(new Vector3(0, -0.10f, 0), new Vector3(0.12f, 0.16f, 0.12f), 6, 5)); Add(LegL + s, 0, k => k.Ellipsoid(new Vector3(0, -0.29f, 0), new Vector3(0.075f, 0.18f, 0.075f), 6, 5)); Add(LegL + s, 4, k => k.Ellipsoid(new Vector3(0, -0.46f, 0.05f), new Vector3(0.09f, 0.065f, 0.15f), 6, 4)); }
            Add(Bat, 5, k => { k.Ellipsoid(new Vector3(0, -0.72f, 0), new Vector3(0.17f, 0.2f, 0.035f), 9, 5); k.Ellipsoid(new Vector3(0, -0.49f, 0), new Vector3(0.03f, 0.09f, 0.03f), 5, 4); });
            Add(Tail, 1, k => k.Ellipsoid(new Vector3(0, 0.18f, -0.31f), new Vector3(0.08f, 0.19f, 0.08f), 6, 5)); Add(Skirt, 3, k => k.Loft(new[] { new Ring(new Vector3(0, 0.12f, 0), 0.20f, 0.17f, Color.white), new Ring(new Vector3(0, -0.16f, 0), 0.33f, 0.30f, Color.white) }, 10, false, false));
            Add(Cap, 5, k => { k.Ellipsoid(new Vector3(0, 0.37f, -0.02f), new Vector3(0.275f, 0.16f, 0.26f), 9, 5); k.Ellipsoid(new Vector3(0, 0.34f, 0.25f), new Vector3(0.17f, 0.025f, 0.15f), 7, 4); });
            tv = V.ToArray(); tn = N.ToArray(); tt = T.ToArray(); tp = P.ToArray(); ts = S.ToArray();
        }

        public static MiniCrowd Create(Transform parent, int max)
        {
            if (tv == null) Template(); var c = new GameObject("People", typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<MiniCrowd>(); c.transform.SetParent(parent, false); int m = tv.Length; c.slots = new Slot[max]; for (int i = 0; i < max; i++) c.slots[i] = new Slot(); c.v = new Vector3[m * max]; c.n = new Vector3[m * max]; c.col = new Color32[m * max];
            var t = new int[tt.Length * max]; for (int i = 0; i < max; i++) for (int j = 0; j < tt.Length; j++) t[i * tt.Length + j] = tt[j] + i * m; c.mesh = new Mesh { name = "people", indexFormat = m * max > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; c.mesh.MarkDynamic();
            c.mesh.vertices = c.v; c.mesh.normals = c.n; c.mesh.colors32 = c.col; c.mesh.uv = new Vector2[m * max]; c.mesh.triangles = t; c.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200); c.GetComponent<MeshFilter>().sharedMesh = c.mesh; c.GetComponent<MeshRenderer>().sharedMaterial = Mats.Surf("minipeople", 0.12f, 0.10f, 0); return c;
        }
        void OnDestroy() => Destroy(mesh);

        public void Begin() { foreach (var s in slots) s.used = false; }
        public void Add(int id, Pose p)
        {
            Slot free = null; foreach (var s in slots) { if (s.id == id) { s.p = p; s.used = true; return; } if (s.id < 0 && free == null) free = s; }
            if (free == null) return; free.id = id; free.used = true; free.p = p; free.phase = id * 1.7f; Dress(free, id);
        }
        int coat = 0x14746F, trim = 0xF7B82C;
        /// Đổi đồng phục nhân viên: xoá chỗ cũ để khung sau mặc lại.
        public void Uniform(int a, int b) { if (coat == a && trim == b) return; coat = a; trim = b; foreach (var s in slots) if (s.id > 9000) s.id = -1; }
        static readonly int[] Skin = { 0xF0C49E, 0xE3AE85, 0xC98A5E, 0x9A6440, 0xF5D2B3 }, Hair = { 0x2A1C16, 0x15120F, 0x5A3820, 0xB98A4A, 0x3A2A22 }, Shirt = { 0xE5484D, 0x2F9BE0, 0xF7B82C, 0xF4F1E8, 0x45B36B, 0xE77FA0, 0x7A4A8C, 0xE8864A, 0x1F8A84, 0x33475E }, Pants = { 0x24262C, 0xF4F1E8, 0x2B4A78, 0x7C8590, 0x3A2F4A }, Shoe = { 0xF4F1E8, 0xE5484D, 0x2F9BE0, 0x24262C };
        void Dress(Slot s, int id)
        {
            var r = new System.Random(id * 7919 + 13); s.girl = r.Next(2) == 0; s.cap = r.Next(3) == 0; Color32 P(int[] a) => MeshKit.Hex(a[r.Next(a.Length)]); bool staff = id > 9000;
            var c = new[] { P(Skin), P(Hair), staff ? MeshKit.Hex(coat) : P(Shirt), P(Pants), P(Shoe), staff ? MeshKit.Hex(trim) : P(Shirt), MeshKit.Hex(0x1C1512) }; if (staff) s.cap = true; int o = System.Array.IndexOf(slots, s) * ts.Length; for (int i = 0; i < ts.Length; i++) col[o + i] = c[ts[i]]; paint = true;
        }

        public void End(float now)
        {
            int m = tv.Length; for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i]; int o = i * m; if (!s.used) { if (s.id >= 0) { s.id = -1; System.Array.Clear(v, o, m); } continue; } Stage(s, now);
                for (int j = 0; j < m; j++) { int p = tp[j]; bool hide = p == Bat && s.p.act != Act.Play && s.p.act != Act.Walk && s.p.act != Act.Stand || p == Bat && s.id > 9000 || p == Tail && !s.girl || p == Skirt && !s.girl || p == Cap && !s.cap; v[o + j] = hide ? pos[p] : pos[p] + rot[p] * (tv[j] * Big); n[o + j] = rot[p] * tn[j]; }
            }
            mesh.vertices = v; mesh.normals = n; if (paint) { mesh.colors32 = col; paint = false; }
        }
        /// Tính vị trí mười mảnh theo việc đang làm.
        void Stage(Slot s, float now)
        {
            var p = s.p; float t = now + s.phase, lift = 0, lean = 0, roll = 0, hip = 0.52f, aL = 6, aR = 6, oL = 8, oR = 8, lL = 0, lR = 0, look = 0, spread = 0; bool sit = false;
            switch (p.act)
            {
                case Act.Walk: { float w = t * p.speed * 3.3f, k = Mathf.Sin(w); lL = -k * 38; lR = k * 38; aL = k * 34; aR = -k * 26; lift = Mathf.Abs(Mathf.Cos(w)) * 0.055f; lean = 5; roll = Mathf.Cos(w) * 3; break; }
                case Act.Play: { float w = t * 9; hip = 0.48f; lL = -10 + 9 * Mathf.Sin(w); lR = -10 - 9 * Mathf.Sin(w); spread = 11; lean = 12; lift = Mathf.Abs(Mathf.Sin(w)) * 0.03f; aL = -45; oL = 18; aR = -62; oR = 14; if (p.swing < 0.42f) { float u = p.swing / 0.42f; aR = Mathf.Lerp(-10, -128, Mathf.SmoothStep(0, 1, u * 1.7f)); oR = Mathf.Lerp(62, -22, u); } break; }
                case Act.Sit: sit = true; hip = 0.50f; lL = lR = -82; aL = -34 - 26 * Mathf.Max(0, Mathf.Sin(t * 0.9f)); aR = -34 - 60 * Mathf.Max(0, Mathf.Sin(t * 0.6f + 2)); look = 14 * Mathf.Sin(t * 0.7f); break;
                case Act.Cheer: { float k = Mathf.Max(0, Mathf.Sin(t * 1.3f)); aL = aR = Mathf.Lerp(-20, -165, k); oL = oR = Mathf.Lerp(8, 20, k); lift = k * Mathf.Abs(Mathf.Sin(t * 8)) * 0.14f; look = 12 * Mathf.Sin(t * 1.1f); break; }
                case Act.Angry: aL = aR = -30; oL = oR = 48; roll = 5 * Mathf.Sin(t * 16); lift = 0.03f * Mathf.Abs(Mathf.Sin(t * 16)); break;
                case Act.Wave: aR = -160; oR = 14 + 18 * Mathf.Sin(t * 7); look = 6 * Mathf.Sin(t); break;
                default: roll = 2.2f * Mathf.Sin(t * 1.4f); aL = 4 * Mathf.Sin(t * 1.4f); aR = -aL; look = 26 * Mathf.Sin(t * 0.55f) * Mathf.Sin(t * 0.23f); break;
            }
            var q = Quaternion.Euler(0, p.yaw, 0); var hipAt = p.at + Vector3.up * ((sit ? 0.5f : hip * Big) + lift); var body = q * Quaternion.Euler(lean, 0, roll); Vector3 B(float x, float y, float z) => hipAt + body * (new Vector3(x, y, z) * Big);
            pos[Torso] = pos[Skirt] = hipAt; rot[Torso] = body; rot[Skirt] = sit ? body * Quaternion.Euler(-35, 0, 0) : body; pos[Head] = pos[Tail] = pos[Cap] = B(0, 0.55f, 0); rot[Head] = rot[Tail] = rot[Cap] = q * Quaternion.Euler(lean * 0.3f, look, roll);
            pos[ArmL] = B(-0.25f, 0.44f, 0); rot[ArmL] = body * Quaternion.Euler(0, 0, -oL) * Quaternion.Euler(aL, 0, 0); pos[ArmR] = pos[Bat] = B(0.25f, 0.44f, 0); rot[ArmR] = rot[Bat] = body * Quaternion.Euler(0, 0, oR) * Quaternion.Euler(aR, 0, 0);
            pos[LegL] = hipAt + q * new Vector3(-0.12f * Big, 0, 0); pos[LegR] = hipAt + q * new Vector3(0.12f * Big, 0, 0); rot[LegL] = q * Quaternion.Euler(lL, 0, -spread); rot[LegR] = q * Quaternion.Euler(lR, 0, spread);
        }
    }
}
