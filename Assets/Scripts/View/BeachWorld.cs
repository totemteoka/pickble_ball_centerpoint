using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Dựng sân, bãi biển, khán giả. Mọi thứ sinh bằng code, không dùng asset ngoài.
    public partial class BeachWorld : MonoBehaviour
    {
        public Transform netTop; public Light sun;
        readonly List<Transform> fans = new List<Transform>(); readonly List<float> fanY = new List<float>();
        MeshFilter[] digits; float cheer; Transform sail; System.Random rng = new System.Random(5);
        float Rnd(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());
        static Color32 H(int h, float a = 1) => MeshKit.Hex(h, a);

        public static BeachWorld Create()
        {
            var w = new GameObject("World").AddComponent<BeachWorld>(); w.Build(); return w;
        }

        void Build()
        {
            Transform N(string n) { var t = new GameObject(n).transform; t.SetParent(transform, false); return t; }
            for (int i = 0; i < 4; i++) venues[i] = N("Venue" + i); outdoor = N("Outdoor"); shade = N("Shade"); hills = N("Hills");
            Lighting(); Ground(); root = transform; Net(); Fence(); root = venues[0]; Palms(); BeachProps(); root = hills; Mountains(); root = transform; Courtside(); Crowd(); Lamps(); Set(0, 0);
        }

        void Lighting()
        {
            sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.SetParent(transform);
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(0.66f, -0.80f, 0.36f));
            sun.color = new Color(1f, 0.925f, 0.80f); sun.intensity = 2.35f; sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.93f; sun.shadowBias = 0.4f; sun.shadowNormalBias = 0.35f;
            RenderSettings.sun = sun; RenderSettings.fog = false; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Color.gray;
            Shader.SetGlobalVector("_PkSky", new Vector4(0.40f, 0.52f, 0.70f, 0)); Shader.SetGlobalVector("_PkEquator", new Vector4(0.36f, 0.40f, 0.44f, 0)); Shader.SetGlobalVector("_PkGround", new Vector4(0.24f, 0.22f, 0.19f, 0));
            Shader.SetGlobalVector("_PkHaze", new Vector4(0.62f, 0.72f, 0.80f, 0.00215f));
            Shader.SetGlobalTexture("_PkNoise", Mats.Tex("noise"));
            RenderSettings.skybox = new Material(Mats.Sh("Sky"));
        }

        static float SandH(float x, float z) => -0.05f - Mathf.Max(0, z - 30f) * 0.036f + (Mathf.PerlinNoise(x * 0.23f + 9, z * 0.23f + 4) - 0.5f) * 0.28f * Mathf.InverseLerp(20, 28, z);
        static float Edge(float x) => 23.5f + Mathf.Sin(x * 0.13f + 1.2f) * 2.2f + (x < -6 ? 1.5f : 0) + (Mathf.PerlinNoise(x * 0.5f, 3) - 0.5f) * 2.2f;

        void Ground()
        {
            var k = new MeshKit(); k.Face(new Vector3(-9.2f, 0, -22), new Vector3(-9.2f, 0, 10.6f), new Vector3(9.2f, 0, 10.6f), new Vector3(9.2f, 0, -22));
            cm = new Material(Mats.Sh("Court")); cm.SetTexture("_TextMap", Mats.Tex("court_text")); k.Spawn("Court", cm, transform, false);
            root = venues[0];
            // cỏ + cát
            k = new MeshKit(); const int nx = 150, nz = 96;
            for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
            {
                float x = Mathf.Lerp(-75, 75, i / (float)nx), z = Mathf.Lerp(-22, 56, j / (float)nz);
                float g = Mathf.Clamp01((Edge(x) - z) / 1.6f + 0.5f);
                float n = Mathf.PerlinNoise(x * 0.35f + 50, z * 0.35f + 50), n2 = Mathf.PerlinNoise(x * 0.09f + 5, z * 0.13f);
                var grass = Color32.Lerp(H(0x5C7A34), H(0x86983F), n * 0.8f + n2 * 0.3f); var sand = Color32.Lerp(H(0xD9C29A), H(0xE8D5B0), n);
                sand = Color32.Lerp(sand, H(0xA98F68), Mathf.InverseLerp(40, 45, z));
                k.color = Color32.Lerp(sand, grass, g); k.color.a = 255; bool pad = Mathf.Abs(x) < 9 && z < 10.5f;
                k.V(new Vector3(x, pad ? -0.3f : SandH(x, z) + 0.03f, z));
            }
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int a = j * (nx + 1) + i; k.Quad(a, a + nx + 1, a + nx + 2, a + 1); }
            k.Spawn("Beach", Mats.Surf("ground", 0.03f, 0.02f, 0.42f, detailScale: 0.55f), root, false);
            // bụi cỏ
            k = new MeshKit();
            for (int i = 0; i < 2600; i++)
            {
                float x = Rnd(-34, 34), z = Rnd(11.5f, 26); if (z > Edge(x) - 0.2f) continue;
                float h = Rnd(0.06f, 0.17f), a = Rnd(0, 6.28f); var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.05f; var p = new Vector3(x, SandH(x, z), z);
                k.color = Color32.Lerp(H(0x54752F), H(0x93A548), Rnd(0, 1)); int s = k.V(p - r); k.V(p + r); k.V(p + Vector3.up * h + r * Rnd(-1, 1)); k.Tri(s, s + 2, s + 1);
            }
            k.Spawn("Tufts", Mats.Surf("leafy", 0.05f, 0.05f, 0.05f, 0.6f, 0.4f, twoSided: true), root, false);
            k = new MeshKit(); k.Face(new Vector3(-900, -0.62f, 38), new Vector3(-900, -0.62f, 900), new Vector3(900, -0.62f, 900), new Vector3(900, -0.62f, 38));
            var sm = new Material(Mats.Sh("Sea")); sm.SetTexture("_Waves", Mats.Tex("waves")); sm.SetFloat("_ShoreZ", 45.5f); k.Spawn("Sea", sm, root, false);
            // cây bụi thấp ven cỏ
            k = new MeshKit();
            void Bush(float cx, float cz, float r, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    float a = Rnd(0, 6.28f), rr = Mathf.Sqrt(Rnd(0, 1)) * r; var p = new Vector3(cx + Mathf.Cos(a) * rr * 1.7f, SandH(cx, cz) + Rnd(0.05f, 0.42f) * (1.15f - rr / r), cz + Mathf.Sin(a) * rr * 0.7f);
                    var q = Quaternion.Euler(Rnd(-55, 10), Rnd(0, 360), Rnd(-30, 30)); float s = Rnd(0.10f, 0.20f);
                    k.color = Color32.Lerp(H(0x3F7A2E), H(0x8DB34A), Rnd(0, 1)); int o = k.V(p); k.V(p + q * new Vector3(-s * 0.55f, 0.02f, s)); k.V(p + q * new Vector3(0, 0, s * 2)); k.V(p + q * new Vector3(s * 0.55f, 0.02f, s)); k.Quad(o, o + 1, o + 2, o + 3);
                }
            }
            Bush(-6.5f, 20.5f, 2.2f, 500); Bush(-2.8f, 18.6f, 1.4f, 260); Bush(8.5f, 20.5f, 2.3f, 560); Bush(13f, 18.5f, 2.0f, 460); Bush(11.2f, 11.6f, 1.2f, 260); Bush(12.4f, 8.5f, 1.4f, 300); Bush(17, 22, 2.4f, 420); Bush(-14, 22, 2.4f, 420);
            k.Spawn("Bushes", Mats.Surf("leafy"), root);
        }

        void Net()
        {
            var k = new MeshKit(); k.color = H(0x2F6F98);
            for (int s = -1; s <= 1; s += 2)
            {
                k.color = H(0x2F78A6); k.Loft(new[] { new Ring(new Vector3(s * 3.43f, 1.02f, 0), 0.055f, 0.055f, H(0x2F78A6)), new Ring(new Vector3(s * 3.43f, 0.02f, 0), 0.055f, 0.055f, H(0x2F78A6)) }, 14);
                k.Loft(new[] { new Ring(new Vector3(s * 3.43f, 1.05f, 0), 0.03f, 0.03f, H(0x1B2A38)), new Ring(new Vector3(s * 3.43f, 1.02f, 0), 0.062f, 0.062f, H(0x1B2A38)), new Ring(new Vector3(s * 3.43f, 0.96f, 0), 0.062f, 0.062f, H(0x1B2A38)) }, 14);
                k.Loft(new[] { new Ring(new Vector3(s * 3.43f, 0.10f, 0), 0.06f, 0.06f, H(0x1B2A38)), new Ring(new Vector3(s * 3.43f, 0.0f, 0), 0.13f, 0.13f, H(0x1B2A38)) }, 14);
            }
            const int n = 24;
            for (int i = 0; i < n; i++)
            {
                float x0 = Mathf.Lerp(-3.38f, 3.38f, i / (float)n), x1 = Mathf.Lerp(-3.38f, 3.38f, (i + 1) / (float)n), y0 = Court.NetHeight(x0), y1 = Court.NetHeight(x1);
                k.color = H(0xF8F8F4); float d = 0.014f, b = 0.062f;
                k.Face(new Vector3(x0, y0 - b, -d), new Vector3(x0, y0, -d), new Vector3(x1, y1, -d), new Vector3(x1, y1 - b, -d));
                k.Face(new Vector3(x1, y1 - b, d), new Vector3(x1, y1, d), new Vector3(x0, y0, d), new Vector3(x0, y0 - b, d));
                k.Face(new Vector3(x0, y0, -d), new Vector3(x0, y0, d), new Vector3(x1, y1, d), new Vector3(x1, y1, -d));
            }
            k.color = H(0xF2F2EE); k.Box(new Vector3(0, Court.NetMid * 0.5f, 0), new Vector3(0.05f, Court.NetMid, 0.018f));
            k.Box(new Vector3(0, 0.035f, 0), new Vector3(6.7f, 0.02f, 0.02f));
            var g = k.Spawn("NetFrame", Mats.Surf("props", 0.25f, 0.05f, 0.08f), transform); netTop = g.transform;
            k = new MeshKit();
            for (int i = 0; i < n; i++)
            {
                float x0 = Mathf.Lerp(-3.38f, 3.38f, i / (float)n), x1 = Mathf.Lerp(-3.38f, 3.38f, (i + 1) / (float)n); const float cell = 21f;
                int a = k.V(new Vector3(x0, 0.04f, 0), new Vector2(x0 * cell, 0)); k.V(new Vector3(x0, Court.NetHeight(x0) - 0.05f, 0), new Vector2(x0 * cell, Court.NetHeight(x0) * cell));
                k.V(new Vector3(x1, Court.NetHeight(x1) - 0.05f, 0), new Vector2(x1 * cell, Court.NetHeight(x1) * cell)); k.V(new Vector3(x1, 0.04f, 0), new Vector2(x1 * cell, 0)); k.Quad(a, a + 1, a + 2, a + 3);
            }
            k.Spawn("NetMesh", Mats.Fx(1, new Color(0.03f, 0.05f, 0.07f, 0.80f)), netTop, false);
        }

        static Rect Uv(int row, float x0 = 0, float x1 = 1) => new Rect(x0, 1 - (row + 1) / 8f + 0.002f, x1 - x0, 1 / 8f - 0.004f);

        void Fence()
        {
            var k = new MeshKit(); k.color = H(0xF1EFE6);
            void Pickets(Vector3 a, Vector3 b)
            {
                var d = b - a; float L = d.magnitude; d /= L; var q = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)); int n = Mathf.RoundToInt(L / 0.17f);
                for (int i = 0; i <= n; i++)
                {
                    var p = a + d * (L * i / n); k.Box(p + Vector3.up * 0.33f, new Vector3(0.085f, 0.66f, 0.022f), q);
                    var t = p + Vector3.up * 0.66f; Vector3 r = d * 0.0425f, f = q * Vector3.forward * 0.011f; int s = k.V(t - r - f); k.V(t + Vector3.up * 0.07f - f); k.V(t + r - f); k.Tri(s, s + 1, s + 2); s = k.V(t - r + f); k.V(t + Vector3.up * 0.07f + f); k.V(t + r + f); k.Tri(s + 2, s + 1, s);
                }
                var m = (a + b) / 2; k.Box(m + Vector3.up * 0.20f + q * Vector3.forward * 0.02f, new Vector3(L, 0.06f, 0.025f), q); k.Box(m + Vector3.up * 0.50f + q * Vector3.forward * 0.02f, new Vector3(L, 0.06f, 0.025f), q);
            }
            Pickets(new Vector3(-8.9f, 0, 10.5f), new Vector3(8.0f, 0, 10.5f)); Pickets(new Vector3(8.0f, 0, 10.5f), new Vector3(9.6f, 0, 6.6f)); Pickets(new Vector3(9.6f, 0, 6.6f), new Vector3(10.6f, 0, -4f)); Pickets(new Vector3(-9.6f, 0, 6.5f), new Vector3(-8.9f, 0, 10.5f)); Pickets(new Vector3(-10.6f, 0, -4f), new Vector3(-9.6f, 0, 6.5f));
            k.Spawn("Fence", Mats.Surf("props"), venues[0]);
            var s2 = new MeshKit(); void Sign(Vector3 c, float w, float h, float yaw, Rect uv) => Board(s2, c, w, h, yaw, uv);
            Sign(new Vector3(-3.0f, 0.40f, 10.36f), 4.3f, 0.66f, 0, Uv(0)); Sign(new Vector3(3.15f, 0.40f, 10.36f), 4.3f, 0.66f, 0, Uv(1));
            s2.Spawn("Signs", Mats.Surf("signs", 0.15f, 0.04f, 0.05f, tex: "signs"), transform); s2 = new MeshKit();
            Sign(new Vector3(10.0f, 0.40f, 1.6f), 4.2f, 0.62f, 84, Uv(3)); Sign(new Vector3(-10.0f, 0.40f, -0.5f), 4.2f, 0.62f, -84, Uv(3));
            // quầy + bảng nội quy
            Sign(new Vector3(-7.75f, 0.52f, 6.92f), 1.30f, 0.60f, 14, Uv(2, 0, 0.5f)); Sign(new Vector3(-16.5f, 1.0f, 19.2f), 2.4f, 0.55f, 8, Uv(2, 0.5f, 1f));
            var nb = new Rect(0, 0.002f, 0.5f, 0.246f); Sign(new Vector3(7.3f, 1.62f, 13.0f), 1.25f, 1.45f, 8, nb);
            s2.Spawn("BeachSigns", Mats.Surf("signs"), venues[0]); s2 = new MeshKit();
            // bảng điểm
            Sign(new Vector3(-6.55f, 1.52f, 8.88f), 1.56f, 0.20f, -6, Uv(6, 0.5f, 1f));
            s2.Spawn("ScoreSign", Mats.Surf("signs"), transform);
            digits = new MeshFilter[2];
            for (int t = 0; t < 2; t++)
            {
                var g = new GameObject("digit" + t, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(transform, false); g.transform.position = new Vector3(-6.55f + (t * 2 - 1) * 0.37f, 1.06f, 8.86f + (t * 2 - 1) * 0.037f); g.transform.rotation = Quaternion.Euler(0, -6, 0);
                digits[t] = g.GetComponent<MeshFilter>(); g.GetComponent<MeshRenderer>().sharedMaterial = Mats.Surf("signs");
            }
            SetScore(0, 0);
        }

        public void SetScore(int a, int b)
        {
            for (int t = 0; t < 2; t++)
            {
                int n = Mathf.Clamp(t == 0 ? a : b, 0, 19); float px = 1 / 2048f; int x = n % 10 * 204, y = 1024 + n / 10 * 256;
                var uv = new Rect((x + 6) * px, 1 - (y + 250) * px, 192 * px, 244 * px); var k = new MeshKit(); float w = 0.34f, h = 0.34f;
                k.Face(new Vector3(-w, -h, 0), new Vector3(-w, h, 0), new Vector3(w, h, 0), new Vector3(w, -h, 0), uv);
                if (digits[t].sharedMesh) Destroy(digits[t].sharedMesh); digits[t].sharedMesh = k.Build("digit");
            }
        }

        Mesh PalmMesh(int seed, float h, Vector2 lean)
        {
            var r = new System.Random(seed); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble());
            var k = new MeshKit(); var p = new List<Vector3>(); int n = 26;
            for (int i = 0; i <= n; i++) { float t = i / (float)n; p.Add(new Vector3(lean.x * t * t, h * t, lean.y * t * t)); }
            k.Tube(p, t => Mathf.Lerp(0.17f, 0.095f, t) + 0.07f * Mathf.Exp(-t * 14) + ((int)(t * n) % 2 == 0 ? 0.007f : 0), 10, t => Color32.Lerp(H(0x8A7660), H(0xA8957A), ((int)(t * n) % 2) * 0.8f));
            var top = p[n];
            for (int c = 0; c < 5; c++) { float a = c * 1.256f; k.color = H(0x6E8A2E); k.Ellipsoid(top + new Vector3(Mathf.Cos(a) * 0.17f, -0.16f, Mathf.Sin(a) * 0.17f), new Vector3(0.10f, 0.125f, 0.10f), 8, 6); }
            const int F = 17;
            for (int f = 0; f < F; f++)
            {
                float yaw = f * 137.5f + R(-10, 10), up = Mathf.Lerp(62, -14, f / (float)F) + R(-6, 6), L = R(2.35f, 2.95f); var q = Quaternion.Euler(0, yaw, 0);
                var spine = new List<Vector3>(); var pos = top; float ang = up; const int seg = 15;
                for (int i = 0; i <= seg; i++) { spine.Add(pos); pos += q * (Quaternion.Euler(-ang, 0, 0) * Vector3.forward) * (L / seg); ang -= Mathf.Lerp(3.2f, 9.6f, i / (float)seg); }
                var g0 = Color32.Lerp(H(0x3E6B26), H(0x6F9A36), R(0, 1)); if (f > F - 3) g0 = H(0x9A8A48);
                for (int i = 0; i < seg; i++)
                {
                    float t = i / (float)seg; var d = (spine[i + 1] - spine[i]).normalized; var side = Vector3.Cross(Vector3.up, d).normalized; var nrm = Vector3.Cross(d, side);
                    k.color = Color32.Lerp(H(0x8E9A4A), g0, 0.4f); k.color.a = (byte)(255 * (1 - t * t));
                    int a = k.V(spine[i] - side * 0.018f); k.V(spine[i + 1] - side * 0.014f); k.V(spine[i + 1] + side * 0.014f); k.V(spine[i] + side * 0.018f); k.Quad(a, a + 1, a + 2, a + 3);
                    if (i == 0) continue;
                    for (int m = 0; m < 2; m++) for (int s = -1; s <= 1; s += 2)
                    {
                        var o = Vector3.Lerp(spine[i], spine[i + 1], m * 0.5f); float len = 0.62f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.16f, 0.90f, t)) * R(0.88f, 1.1f);
                        var ld = (side * s * 0.86f + d * 0.62f - Vector3.up * R(0.20f, 0.55f) + nrm * 0.1f).normalized; var wd = d * 0.036f;
                        var gg = Color32.Lerp(g0, H(0xA6BE58), R(0, 0.35f)); k.color = gg; k.color.a = (byte)(255 * (1 - t * t)); int b0 = k.V(o - wd); int b1 = k.V(o + wd);
                        k.color.a = (byte)(255 * (1 - Mathf.Min(1, t * t + 0.12f))); int b2 = k.V(o + ld * len * 0.55f + wd * 0.7f); int b3 = k.V(o + ld * len - Vector3.up * 0.05f); k.Tri(b0, b1, b2); k.Tri(b0, b2, b3);
                    }
                }
            }
            return k.Build("palm" + seed);
        }

        void Palms()
        {
            var meshes = new[] { PalmMesh(1, 7.2f, new Vector2(0.9f, 0.3f)), PalmMesh(2, 6.3f, new Vector2(-1.1f, -0.4f)), PalmMesh(3, 8.0f, new Vector2(0.4f, -0.6f)) };
            var mat = Mats.Surf("palm", 0.22f, 0.05f, 0.06f, 0.25f, 0.42f, 0.085f, true);
            bool shadowOnly = false; void P(float x, float z, int m, float yaw, float s = 1)
            { var g = new GameObject("palm", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(x, SandH(x, z) - 0.05f, z); g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.transform.localScale = Vector3.one * s; g.GetComponent<MeshFilter>().sharedMesh = meshes[m]; var mr = g.GetComponent<MeshRenderer>(); mr.sharedMaterial = mat; if (shadowOnly) mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; }
            // sau sân, bên trái như ảnh mẫu
            P(-5.6f, 17.5f, 0, 20); P(-4.4f, 20.2f, 2, 200, 1.04f); P(-9.4f, 15.2f, 1, 80, 0.95f); P(-12.8f, 18.6f, 2, 10); P(-15.5f, 13.5f, 0, 140); P(-11.2f, 23.2f, 1, 250); P(-20, 21, 2, 90); P(-24, 16, 0, 30);
            P(15.6f, 14.5f, 0, 170, 0.95f); P(21, 19, 1, 40); P(27, 24, 2, 0);
            // ngoài khung hình: đổ bóng lá lên sân
            shadowOnly = true; root = shade; P(-8.3f, -7.6f, 1, 35, 0.92f); P(-2.4f, -11.6f, 2, 215, 0.88f); P(-10.9f, -5.2f, 2, 60, 0.92f); P(-11.6f, -9.6f, 0, 300, 0.95f); P(-12.4f, -0.6f, 1, 190); P(-6.4f, -15.0f, 1, 120, 0.86f); P(0.4f, -17.6f, 0, 20, 0.86f); P(-12.6f, 4.2f, 0, 100, 0.9f);
        }

        void Umbrella(MeshKit k, Vector3 p, float r, bool thatch, int col, int col2 = 0xF6F2E6)
        {
            k.color = H(0x9A7B55); k.Rod(p, p + Vector3.up * 2.25f, 0.035f);
            if (thatch)
            {
                var c = new[] { H(0xB08E5A), H(0xC7A670), H(0x9C7B4A) };
                for (int t = 0; t < 3; t++) { float y0 = 2.62f - t * 0.24f, y1 = y0 - 0.40f, r0 = r * (0.06f + t * 0.28f), r1 = r * (0.48f + t * 0.26f); k.Loft(new[] { new Ring(p + Vector3.up * y0, r0, r0, c[t]), new Ring(p + Vector3.up * y1, r1, r1, c[(t + 1) % 3]) { pleat = 0.05f }, new Ring(p + Vector3.up * (y1 + 0.03f), r1 * 0.9f, r1 * 0.9f, H(0x6E5534)) }, 26, true, false); }
            }
            else
            {
                int s = 16; for (int i = 0; i < s; i++) { k.color = H(i / 2 % 2 == 0 ? col : col2); float a0 = i * Mathf.PI * 2 / s, a1 = (i + 1) * Mathf.PI * 2 / s; Vector3 A(float a, float rr, float y) => p + new Vector3(Mathf.Cos(a) * rr, y, Mathf.Sin(a) * rr); int o = k.V(A(a0, 0.02f, 2.55f)); k.V(A(a0, r * 0.6f, 2.38f)); k.V(A(a1, r * 0.6f, 2.38f)); k.V(A(a0, r, 2.05f)); k.V(A(a1, r, 2.05f)); k.Tri(o, o + 2, o + 1); k.Quad(o + 1, o + 2, o + 4, o + 3); k.color = Color32.Lerp(k.color, Color.black, 0.25f); int u = k.V(A(a0, r, 1.93f)); int w = k.V(A(a1, r, 1.93f)); k.Quad(o + 3, o + 4, w, u); }
            }
        }

        void Lounger(MeshKit k, Vector3 p, float yaw, int col)
        {
            var q = Quaternion.Euler(0, yaw, 0); Vector3 T(float x, float y, float z) => p + q * new Vector3(x, y, z);
            k.color = H(0xF2F2EE); k.Box(T(0, 0.30f, 0.35f), new Vector3(0.62f, 0.05f, 1.25f), q); k.Box(T(0, 0.52f, -0.50f), new Vector3(0.62f, 0.05f, 0.72f), q * Quaternion.Euler(38, 0, 0));
            k.color = H(col); k.Box(T(0, 0.345f, 0.35f), new Vector3(0.54f, 0.05f, 1.22f), q); k.Box(T(0, 0.565f, -0.48f), new Vector3(0.54f, 0.05f, 0.70f), q * Quaternion.Euler(38, 0, 0));
            k.color = H(0xDADAD4); foreach (var l in new[] { new Vector2(-0.27f, 0.9f), new Vector2(0.27f, 0.9f), new Vector2(-0.27f, -0.2f), new Vector2(0.27f, -0.2f) }) k.Rod(T(l.x, 0, l.y), T(l.x, 0.3f, l.y), 0.022f);
        }

        void Boat(MeshKit k, Vector3 p, float yaw, float L, int hull, int band, int trim, bool cabin)
        {
            var q = Quaternion.Euler(0, yaw, 0); const int n = 16; var cols = new[] { H(hull), H(hull), H(band), H(trim) }; float[] f = { 0.10f, 0.72f, 0.92f, 1.0f }, y = { 0.0f, 0.30f, 0.62f, 0.76f };
            Vector3 S(int i, int r, int s) { float u = i / (float)n * 2 - 1, w = Mathf.Pow(1 - Mathf.Pow(Mathf.Abs(u), 2.6f), 0.62f), sheer = u * u * 0.55f * (r / 3f) + Mathf.Max(0, Mathf.Abs(u) - 0.6f) * 0.5f; return p + q * new Vector3(u * L * 0.5f * (1 + r * 0.03f), y[r] + sheer, s * w * f[r] * L * 0.155f); }
            for (int s = -1; s <= 1; s += 2) for (int r = 0; r < 3; r++) for (int i = 0; i < n; i++) { k.color = cols[r + 1]; if (s < 0) k.Face(S(i, r, s), S(i, r + 1, s), S(i + 1, r + 1, s), S(i + 1, r, s)); else k.Face(S(i + 1, r, s), S(i + 1, r + 1, s), S(i, r + 1, s), S(i, r, s)); }
            for (int i = 0; i < n; i++) { k.color = H(0xA9855A); var d = Vector3.down * 0.16f; k.Face(S(i, 3, -1) + d, S(i, 3, 1) + d, S(i + 1, 3, 1) + d, S(i + 1, 3, -1) + d); }
            if (cabin) { k.color = H(0xE8E2CF); k.Box(p + q * new Vector3(-L * 0.16f, 1.05f, 0), new Vector3(L * 0.2f, 0.75f, L * 0.15f), q); k.color = H(0x2E7FB0); k.Box(p + q * new Vector3(-L * 0.16f, 1.46f, 0), new Vector3(L * 0.25f, 0.07f, L * 0.2f), q); }
            for (int m = -1; m <= 1; m++) { k.color = H(0xC9AE7E); k.Box(p + q * new Vector3(m * L * 0.2f + 0.3f, 0.72f, 0), new Vector3(0.12f, 0.05f, L * 0.25f), q); }
        }

        void Basket(MeshKit k, Vector3 p, float r, float tilt, float yaw)
        {   // thuyền thúng
            var q = Quaternion.Euler(tilt, yaw, 0); var a = H(0x8A6A3C); var b = H(0xB08D58); var o = H(0x4A3820);
            Ring G(float y, float rr, Color32 c) => new Ring(p + q * new Vector3(0, y, 0), rr, rr, c) { q = q };
            k.Loft(new[] { G(r * 0.46f, r * 0.93f, o), G(r * 0.50f, r * 0.96f, b), G(r * 0.52f, r * 1.02f, b), G(r * 0.44f, r * 1.02f, b), G(r * 0.40f, r * 0.98f, a), G(r * 0.18f, r * 0.82f, a), G(0.02f, r * 0.45f, a), G(0, 0.02f, a) }, 26, false, true);
            k.Loft(new[] { G(0.10f, r * 0.55f, o), G(r * 0.46f, r * 0.93f, o) }, 26, true, false);
        }

        void BeachProps()
        {
            var k = new MeshKit(); Vector3 G(float x, float z) => new Vector3(x, SandH(x, z), z);
            float[,] th = { { -1.6f, 30 }, { 2.4f, 33 }, { -5.8f, 32 }, { 11.4f, 27 }, { 14.8f, 31 }, { 19.5f, 24 }, { 21.5f, 29 }, { -10, 34 }, { 7.6f, 36 }, { -16, 30 }, { 18.4f, 19 }, { 27, 27 } };
            int[] lc = { 0x2F6FB5, 0x3D86C6, 0xF0F0EC };
            for (int i = 0; i < th.GetLength(0); i++) { Umbrella(k, G(th[i, 0], th[i, 1]), 1.55f, true, 0); Lounger(k, G(th[i, 0] - 0.75f, th[i, 1] - 0.4f), 200, lc[i % 3]); Lounger(k, G(th[i, 0] + 0.75f, th[i, 1] - 0.4f), 170, lc[(i + 1) % 3]); }
            Umbrella(k, G(9.2f, 29), 1.5f, false, 0xD23B34); Umbrella(k, G(-3.6f, 28.5f), 1.6f, false, 0x2C6FB8, 0x3F88CC); Umbrella(k, G(5.6f, 35), 1.4f, false, 0xE8B23A); Umbrella(k, G(-8.4f, 30), 1.4f, false, 0xE2582E);
            Lounger(k, G(15.6f, 20.5f), 215, 0x3D86C6); Lounger(k, G(17.2f, 21.2f), 210, 0x3D86C6);
            Boat(k, G(10.4f, 25.6f) + Vector3.down * 0.1f, 4, 5.4f, 0x2A68A8, 0xC8382E, 0xE9C24A, false); Boat(k, G(-7.5f, 36.5f), -12, 5.0f, 0xD0602E, 0x2E7F9E, 0xEDE3C8, true); Boat(k, G(24, 33), 14, 5.2f, 0x2F8A78, 0xE0B63E, 0xF1EBD8, true);
            Basket(k, G(5.4f, 30.5f), 1.0f, 4, 0); Basket(k, G(8.0f, 23.4f), 0.95f, 6, 40); Basket(k, G(14.2f, 23.0f) + Vector3.up * 0.55f, 1.05f, -62, 200); Basket(k, G(12.6f, 22.2f), 0.9f, 0, 0);
            // chòi cứu hộ
            var t = G(13.6f, 34); k.color = H(0xF0EEE6); foreach (var c in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) }) k.Rod(t + new Vector3(c.x * 0.95f, 0, c.y * 0.95f), t + new Vector3(c.x * 0.7f, 4.9f, c.y * 0.7f), 0.07f);
            k.Box(t + Vector3.up * 2.7f, new Vector3(2.1f, 0.12f, 2.1f)); for (int i = 0; i < 4; i++) { var q = Quaternion.Euler(0, i * 90, 0); k.color = H(i % 2 == 0 ? 0xE8E4D8 : 0xF0EEE6); k.Box(t + Vector3.up * 3.2f + q * Vector3.forward * 0.98f, new Vector3(1.95f, 0.7f, 0.05f), q); }
            k.Loft(new[] { new Ring(t + Vector3.up * 5.75f, 0.05f, 0.05f, H(0xD9542B)), new Ring(t + Vector3.up * 4.85f, 1.75f, 1.75f, H(0xE2622F)), new Ring(t + Vector3.up * 4.90f, 1.5f, 1.5f, H(0x8A3A1C)) }, 12); k.color = H(0xD8D4C6); for (int i = 0; i < 8; i++) k.Rod(t + new Vector3(-0.3f, 0.3f * i + 0.2f, -1.15f + i * 0.02f), t + new Vector3(0.3f, 0.3f * i + 0.2f, -1.15f + i * 0.02f), 0.025f, 5);
            // chòi cam + phao
            var h = G(-6.6f, 31.5f); k.color = H(0xE46A35); k.Box(h + Vector3.up * 1.3f, new Vector3(1.0f, 2.6f, 1.0f)); k.color = H(0x2E8FA6); k.Box(h + new Vector3(0.9f, 1.4f, -0.3f), new Vector3(0.7f, 2.8f, 0.1f));
            foreach (var b in new[] { new Vector3(4.4f, 44.5f, 0), new Vector3(16f, 60, 1), new Vector3(24, 74, 0), new Vector3(-14, 66, 1) }) { k.color = H(b.z == 0 ? 0xE9B83A : 0xD8402E); k.Box(new Vector3(b.x, 0.1f, b.y), new Vector3(0.7f, 1.0f, 0.7f)); }
            // quầy nước
            var s = new Vector3(-16.5f, -0.05f, 19.9f); k.color = H(0xD8B07A); k.Box(s + new Vector3(0, 0.55f, 0), new Vector3(2.6f, 1.1f, 0.9f)); Umbrella(k, s + new Vector3(0, 0, 0.5f), 1.9f, false, 0x2E8FA6);
            k.Spawn("BeachProps", Mats.Surf("props2", 0.12f, 0.05f, 0.18f, twoSided: true), root);
            // buồm xa
            k = new MeshKit(); k.color = H(0xFFFFFF); int o0 = k.V(new Vector3(0, 0.6f, 0)); k.V(new Vector3(0, 8, 0)); k.V(new Vector3(3.2f, 0.9f, 0)); k.Tri(o0, o0 + 1, o0 + 2); o0 = k.V(new Vector3(-0.2f, 0.8f, 0)); k.V(new Vector3(-0.2f, 6.4f, 0)); k.V(new Vector3(-1.9f, 0.9f, 0)); k.Tri(o0, o0 + 1, o0 + 2); k.color = H(0x33424E); k.Box(new Vector3(0.4f, 0.2f, 0), new Vector3(5, 0.7f, 1.2f));
            sail = k.Spawn("Sail", Mats.Surf("props2"), root, false).transform; sail.localPosition = new Vector3(24, -0.6f, 185);
        }

        void Courtside()
        {
            var k = new MeshKit(); 
            // bảng điểm gỗ
            var q = Quaternion.Euler(0, -6, 0); var c = new Vector3(-6.55f, 1.18f, 8.95f); k.color = H(0x7A4A28); k.Box(c + new Vector3(0, 0.0f, 0.02f), new Vector3(1.72f, 1.02f, 0.07f), q); k.color = H(0x5E3719);
            for (int s = -1; s <= 1; s += 2) { k.Rod(c + q * new Vector3(s * 0.74f, 0.5f, 0.04f), c + q * new Vector3(s * 0.80f, -1.18f, -0.28f), 0.035f); k.Rod(c + q * new Vector3(s * 0.74f, 0.4f, 0.06f), c + q * new Vector3(s * 0.78f, -1.18f, 0.45f), 0.03f); }
            // quầy BTC + mái che
            var d = new Vector3(-7.7f, 0, 7.4f); var qd = Quaternion.Euler(0, 14, 0); k.color = H(0x14605F); k.Box(d + Vector3.up * 0.46f, new Vector3(1.75f, 0.92f, 0.85f), qd); k.color = H(0xE9E2CE); k.Box(d + Vector3.up * 0.94f, new Vector3(1.9f, 0.05f, 1.0f), qd);
            k.color = H(0x2B2B30); k.Box(d + qd * new Vector3(0.3f, 1.1f, 0.1f), new Vector3(0.36f, 0.26f, 0.03f), qd * Quaternion.Euler(-15, 180, 0)); k.color = H(0x3F88CC); k.Loft(new[] { new Ring(d + qd * new Vector3(-0.4f, 1.18f, 0), 0.03f, 0.03f, H(0x3F88CC)), new Ring(d + qd * new Vector3(-0.4f, 0.96f, 0), 0.035f, 0.035f, H(0xBFE3F2)) }, 10);
            var shared = k; k = new MeshKit();
            k.color = H(0xDAD6CA); foreach (var u in new[] { new Vector2(-1.5f, -0.9f), new Vector2(0.9f, -0.9f), new Vector2(-1.5f, 1.4f), new Vector2(0.9f, 1.4f) }) k.Rod(d + new Vector3(u.x - 0.7f, 0, u.y + 1.2f), d + new Vector3(u.x - 0.7f, 2.15f, u.y + 1.2f), 0.03f); k.color = H(0xF4F1E8); k.Loft(new[] { new Ring(d + new Vector3(-1f, 2.62f, 1.45f), 0.15f, 0.15f, H(0xF7F5EE)), new Ring(d + new Vector3(-1f, 2.15f, 1.45f), 1.75f, 1.65f, H(0xEFEADD)) { }, new Ring(d + new Vector3(-1f, 1.98f, 1.45f), 1.75f, 1.65f, H(0xF7F5EE)), new Ring(d + new Vector3(-1f, 2.1f, 1.45f), 1.6f, 1.5f, H(0xB9B5AA)) }, 4, true, false);
            var open = k; k = shared;
            // ghế trọng tài
            var u0 = new Vector3(-5.6f, 0, 0.3f); k.color = H(0xE9E7DF); foreach (var l in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) }) k.Rod(u0 + new Vector3(l.x * 0.52f, 0, l.y * 0.45f), u0 + new Vector3(l.x * 0.27f, 1.5f, l.y * 0.27f), 0.032f, 8);
            k.color = H(0x2A6CA8); k.Box(u0 + Vector3.up * 1.52f, new Vector3(0.62f, 0.06f, 0.6f)); k.Box(u0 + new Vector3(-0.30f, 1.88f, 0), new Vector3(0.05f, 0.62f, 0.58f)); k.color = H(0xD8D6CC); for (int i = 1; i < 5; i++) k.Rod(u0 + new Vector3(0.52f - i * 0.05f, i * 0.28f, -0.42f + i * 0.03f), u0 + new Vector3(0.52f - i * 0.05f, i * 0.28f, 0.42f - i * 0.03f), 0.022f);
            // loa
            foreach (var p in new[] { new Vector3(-8.2f, 0, 11.4f), new Vector3(6.4f, 0, 10.9f), new Vector3(-9.0f, 0, 3.4f) }) { k.color = H(0x1E2024); for (int i = 0; i < 3; i++) { float a = i * 2.09f; k.Rod(p + Vector3.up * 0.75f, p + new Vector3(Mathf.Cos(a) * 0.42f, 0, Mathf.Sin(a) * 0.42f), 0.016f); } k.Rod(p, p + Vector3.up * 1.5f, 0.022f); k.color = H(0x17181B); k.Box(p + Vector3.up * 1.82f, new Vector3(0.42f, 0.68f, 0.36f), Quaternion.Euler(6, 0, 0)); k.color = H(0x34363C); k.Loft(new[] { new Ring(p + new Vector3(0, 1.74f, -0.20f), 0.14f, 0.14f, H(0x34363C)) { q = Quaternion.Euler(90, 0, 0) }, new Ring(p + new Vector3(0, 1.74f, -0.17f), 0.15f, 0.15f, H(0x34363C)) { q = Quaternion.Euler(90, 0, 0) } }, 14); }
            // chậu cây, thùng đá, cọc bảng
            k.color = H(0x8A5A34); k.Loft(new[] { new Ring(new Vector3(7.2f, 0.42f, 9.6f), 0.26f, 0.26f, H(0xB5673A)), new Ring(new Vector3(7.2f, 0, 9.6f), 0.18f, 0.18f, H(0x9A5530)) }, 14); k.color = H(0xC23A30); k.Box(new Vector3(7.6f, 0.24f, 3.4f), new Vector3(0.8f, 0.46f, 0.5f), Quaternion.Euler(0, 80, 0)); k.color = H(0xF4F4F0); k.Box(new Vector3(7.6f, 0.50f, 3.4f), new Vector3(0.84f, 0.08f, 0.54f), Quaternion.Euler(0, 80, 0));
            k = new MeshKit(); k.color = H(0x8E6C44); k.Rod(new Vector3(6.75f, 0, 13.1f), new Vector3(6.75f, 2.35f, 13.1f), 0.04f); k.Rod(new Vector3(7.85f, 0, 12.95f), new Vector3(7.85f, 2.35f, 12.95f), 0.04f);
            k.Spawn("NoticePosts", Mats.Surf("props2"), venues[0]); k = shared;
            // băng ghế, xô bóng
            k.color = H(0xB98A56); k.Box(new Vector3(7.4f, 0.42f, -2.2f), new Vector3(0.42f, 0.06f, 1.9f)); k.Box(new Vector3(7.4f, 0.2f, -2.9f), new Vector3(0.36f, 0.4f, 0.07f)); k.Box(new Vector3(7.4f, 0.2f, -1.5f), new Vector3(0.36f, 0.4f, 0.07f));
            k = open;
            // dây cờ
            int[] fl = { 0xD23B34, 0xF1C23C, 0x2F78B8, 0x3C9A5B, 0xF4F0E4, 0xE2762E };
            void Bunting(Vector3 a, Vector3 b, float sag, int n)
            {
                Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * sag * 4 * t * (1 - t); var pts = new List<Vector3>(); for (int i = 0; i <= 24; i++) pts.Add(P(i / 24f)); k.color = H(0xE8E4D6); k.Tube(pts, _ => 0.010f, 4);
                var d0 = (b - a).normalized; for (int i = 0; i < n; i++) { var p = P((i + 0.5f) / n); k.color = H(fl[i % 6]); int o = k.V(p - d0 * 0.13f); k.V(p + d0 * 0.13f); k.V(p + Vector3.down * 0.32f + Vector3.back * 0.05f); k.Tri(o, o + 1, o + 2); }
            }
            k.color = H(0xD9B23E); foreach (var p in new[] { new Vector3(-8.7f, 0, 10.9f), new Vector3(7.9f, 0, 11.2f) }) k.Rod(p, p + Vector3.up * 4.0f, 0.035f);
            Bunting(new Vector3(-8.7f, 3.75f, 10.9f), new Vector3(0, 3.5f, 11.3f), 0.35f, 21); Bunting(new Vector3(0, 3.5f, 11.3f), new Vector3(7.9f, 3.9f, 11.2f), 0.35f, 19); Bunting(new Vector3(7.9f, 3.9f, 11.2f), new Vector3(15.6f, 4.2f, 14.5f), 0.4f, 18); Bunting(new Vector3(-8.7f, 3.75f, 10.9f), new Vector3(-15.5f, 4.2f, 13.5f), 0.4f, 16);
            // bóng bay
            for (int i = 0; i < 9; i++) { k.color = H(fl[i % 4]); var p = new Vector3(8.9f + Rnd(-0.3f, 0.3f), 1.35f + Rnd(-0.2f, 0.35f), 7.6f + Rnd(-0.4f, 0.4f)); k.Ellipsoid(p, new Vector3(0.14f, 0.17f, 0.14f), 10, 8); }
            k.Spawn("Open", Mats.Surf("props2"), outdoor); shared.Spawn("Courtside", Mats.Surf("props2"), transform);
            var pl = new MeshKit(); for (int i = 0; i < 60; i++) { float a = Rnd(0, 6.28f), h = Rnd(0.35f, 0.85f); var p = new Vector3(7.2f, 0.4f, 9.6f); var e = p + new Vector3(Mathf.Cos(a) * 0.36f, h, Mathf.Sin(a) * 0.36f); var s = Vector3.Cross(Vector3.up, e - p).normalized * 0.045f; pl.color = Color32.Lerp(H(0x3D7A30), H(0x86B048), Rnd(0, 1)); int o = pl.V(p); pl.V(Vector3.Lerp(p, e, 0.6f) - s + Vector3.up * 0.08f); pl.V(e); pl.V(Vector3.Lerp(p, e, 0.6f) + s + Vector3.up * 0.08f); pl.Quad(o, o + 1, o + 2, o + 3); }
            pl.Spawn("Plant", Mats.Surf("leafy"), transform);
        }

        void Crowd()
        {
            int[] sh = { 0xE9E4D6, 0x2F78B8, 0xD2553A, 0xE8B440, 0x3E8F6A, 0xB04A6A, 0x4A5A8C, 0xF1EFEA, 0x7FB2D0 }, pn = { 0x2C2E36, 0x6A5A48, 0x3A4A66, 0xD8D2C2, 0x44525E }, sk = { 0xC98E66, 0xD9A07A, 0xB87B54, 0xE0AE88 };
            var kinds = new List<HumanRig>();
            for (int i = 0; i < 10; i++)
            {
                var L = new Look { skin = sk[i % 4], shirt = sh[i % sh.Length], shirt2 = sh[i % sh.Length], pants = pn[i % 5], longPants = i % 3 != 1, longSleeve = i % 4 == 0, hat = i % 5 < 2 ? Hat.Conical : i % 5 == 2 ? Hat.Cap : Hat.None, hatCol = sh[(i + 3) % sh.Length], hairStyle = i % 3 == 0 ? Hair.Bun : Hair.Short, shoe = 0x6A5A4A, shoe2 = 0x5A4A3C, height = 0.90f + i * 7 % 10 * 0.012f, hair = i == 7 ? 0x9A948C : 0x1A1310 };
                if (i == 0) { L.shirt = L.shirt2 = 0x86B6DC; L.pants = 0xF0EEE8; } if (i == 5) { L.shirt = L.shirt2 = 0xF3EFE6; L.pants = 0xF3EFE6; L.longSleeve = true; L.hat = Hat.Conical; }
                kinds.Add(HumanRig.Create("kind" + i, L, transform));
            }
            var stools = new MeshKit();
            void Fan(int kind, float x, float z, float yaw, bool sit, float y = 0)
            {
                var g = kinds[kind % 10].Bake(sit, kind + (int)(x * 7), root, new Vector3(x, y, z), yaw); fans.Add(g.transform); fanY.Add(y);
                if (sit) { var c = H(kind % 3 == 0 ? 0x2F6FB5 : 0xC8342E); stools.Loft(new[] { new Ring(new Vector3(x, y + 0.40f, z), 0.17f, 0.17f, c), new Ring(new Vector3(x, y + 0.36f, z), 0.19f, 0.19f, c), new Ring(new Vector3(x, y, z), 0.23f, 0.23f, c) }, 8); }
            }
            // khán đài phải
            for (int r = 0; r < 2; r++) for (int i = 0; i < 8; i++) Fan(i * 3 + r * 5 + 1, 8.25f + r * 0.85f + i * -0.03f + Rnd(-0.1f, 0.1f), 7.0f - i * 0.92f + r * 0.4f, -90 + Rnd(-14, 14), true);
            for (int i = 0; i < 6; i++) Fan(i * 7 + 2, -8.7f + Rnd(-0.3f, 0.2f), 5.4f - i * 1.0f, 90 + Rnd(-12, 12), i % 3 != 0);
            Fan(0, -5.6f, 11.6f, 172, false); Fan(5, -4.8f, 11.7f, 186, false); Fan(1, 4.3f, 11.7f, 186, false); Fan(7, 5.0f, 11.6f, 176, false); Fan(8, 5.8f, 11.8f, 190, false); Fan(3, 8.8f, 9.4f, 215, false); Fan(6, 10.0f, 8.6f, 235, false);
            Fan(4, -8.4f, 8.6f, 150, false); Fan(2, -7.2f, 8.5f, 175, false); Fan(9, -9.6f, 7.8f, 130, false);
            Fan(8, -5.62f, 0.3f, 90, true, 1.13f); // trọng tài trên ghế cao
            root = venues[0]; Fan(3, 3, 27, 200, false); Fan(6, 16.5f, 26, 250, false); Fan(1, -9, 28, 100, false); Fan(4, 1.2f, 36, 30, false);
            root = venues[2]; Fan(6, 12.2f, 12.5f, 215, false); Fan(3, 13.1f, 12.1f, 240, false); Fan(9, -9.4f, 14.6f, 160, false); Fan(1, 5.6f, 15.6f, 190, false); Fan(8, 6.6f, 15.9f, 175, false);
            root = venues[3]; Fan(5, 6.0f, 33.5f, 200, false); Fan(2, 12.5f, 14.5f, 220, false); Fan(7, -6.5f, 15.2f, 165, false); Fan(0, 1.8f, 16.4f, 185, false); Fan(4, 9.0f, 17.0f, 200, false); root = transform;
            stools.Spawn("Stools", Mats.Surf("props"), transform); foreach (var h in kinds) DestroyImmediate(h.gameObject);
        }

        void Mountains()
        {
            var k = new MeshKit();
            void Ridge(float z, float x0, float x1, float h, float seed, int c0, int c1, System.Func<float, float> env)
            {
                const int nx = 150, nz = 14; int s0 = k.v.Count;
                for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
                {
                    float u = i / (float)nx, t = j / (float)nz, x = Mathf.Lerp(x0, x1, u); float rn = Mathf.PerlinNoise(u * 7 + seed, 0.3f) * 0.6f + Mathf.PerlinNoise(u * 17 + seed, 2.3f) * 0.28f + Mathf.PerlinNoise(u * 45 + seed, 5.1f) * 0.10f;
                    float top = h * env(u) * (0.35f + rn), gully = Mathf.PerlinNoise(u * 38 + seed + t * 1.5f, t * 2.4f) - 0.5f; float y = top * Mathf.Pow(Mathf.Sin(t * Mathf.PI * 0.5f), 0.9f) * (1 + gully * 0.34f * (1 - t)) - 1.5f;
                    k.color = Color32.Lerp(H(c0), H(c1), Mathf.Clamp01(0.5f + gully * 1.7f)); k.V(new Vector3(x, y, z + t * 90 + gully * 34));
                }
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int a = s0 + j * (nx + 1) + i; k.Quad(a, a + nx + 1, a + nx + 2, a + 1); }
            }
            Ridge(430, -620, 560, 118, 3.1f, 0x3E5C3A, 0x6E8656, u => Mathf.SmoothStep(0, 1, u * 3) * Mathf.Lerp(1.0f, 0.62f, u) * (0.75f + 0.45f * Mathf.Exp(-Mathf.Pow((u - 0.42f) / 0.16f, 2))) * Mathf.SmoothStep(0, 1, (1 - u) * 5));
            Ridge(330, 40, 620, 96, 8.7f, 0x3C5A36, 0x71884E, u => Mathf.SmoothStep(0, 1, u * 1.9f) * 1.15f);
            Ridge(620, -900, 900, 165, 14.2f, 0x4A6458, 0x6A8070, u => 0.75f);
            k.Spawn("Mountains", Mats.Surf("hill", 0.02f, 0, 0.35f, detailScale: 0.021f), root, false);
        }

        public void Cheer(float a) => cheer = Mathf.Max(cheer, a);

        void Update()
        {
            cheer = Mathf.MoveTowards(cheer, 0, Time.deltaTime * 0.45f);
            for (int i = 0; i < fans.Count; i++)
            {
                float t = Time.time * (5.5f + i % 4 * 0.7f) + i * 1.7f; var p = fans[i].localPosition; p.y = fanY[i] + (cheer > 0.02f && i % 5 != 0 ? Mathf.Max(0, Mathf.Sin(t)) * 0.13f * cheer : 0); fans[i].localPosition = p;
                var e = fans[i].localEulerAngles; fans[i].localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 0.9f + i) * 1.4f, e.y, Mathf.Sin(Time.time * 0.7f + i * 2.1f) * 1.2f);
            }
            if (venue == 1) for (int i = 0; i < 3; i++) wave[i].localPosition = Vector3.up * (cheer > 0.02f ? Mathf.Max(0, Mathf.Sin(Time.time * 7.5f + i * 2.1f)) * 0.16f * cheer : 0);
            sail.localPosition = new Vector3(24 + Mathf.Sin(Time.time * 0.01f) * 10, -0.6f + Mathf.Sin(Time.time) * 0.15f, 185);
            netTop.localRotation = Quaternion.Euler(shake * Mathf.Sin(Time.time * 38), 0, 0); shake = Mathf.MoveTowards(shake, 0, Time.deltaTime * 4);
        }
        float shake; public void ShakeNet() => shake = 1.6f;
    }
}
