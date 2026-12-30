using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Thời tiết và đồ trang trí theo dịp lễ, dùng chung cho mọi sân ngoài trời.
    public partial class BeachWorld
    {
        public Sky sky; public float wind; Sky wasSky; float wasWind; readonly GameObject[] fall = new GameObject[3]; Fest fest; GameObject festive; Material leafM;

        /// Trời u ám: bớt nắng, mây dày, sương gần lại. Ban đêm giữ đèn sân.
        static Tone Gloom(Tone t, Sky s)
        {
            if (s == Sky.Clear || s == Sky.Wind) return t; bool rain = s == Sky.Rain; float L = t.haze.x * 0.3f + t.haze.y * 0.5f + t.haze.z * 0.2f, amb = t.sky.x * 0.3f + t.sky.y * 0.5f + t.sky.z * 0.2f; bool dark = t.night > 0;
            Vector4 Mix(Vector4 a, Vector3 g, float k) => new Vector4(Mathf.Lerp(a.x, g.x, k), Mathf.Lerp(a.y, g.y, k), Mathf.Lerp(a.z, g.z, k), a.w); var tint = rain ? new Vector3(0.86f, 0.95f, 1.04f) * 0.66f : new Vector3(0.94f, 0.98f, 1.05f) * 1.02f; var g0 = tint * L;
            var h = Mix(t.haze, g0, 0.88f); h.w = t.haze.w * (rain ? 3.0f : 2.6f); var a0 = new Vector3(0.92f, 0.98f, 1.08f) * amb * (rain ? 1.05f : 1.12f);
            return new Tone { dir = t.dir, sun = Color.Lerp(t.sun, new Color(0.88f, 0.94f, 1), 0.7f), power = t.power * (dark ? 0.88f : rain ? 0.42f : 0.66f), shadow = t.shadow * (dark ? 0.9f : rain ? 0.5f : 0.75f), night = t.night, sky = Mix(t.sky, a0, 0.8f), eq = Mix(t.eq, a0 * 0.92f, 0.7f), ground = t.ground, haze = h, zenith = Mix(t.zenith, g0 * 0.72f, 0.88f), cloudA = Mix(t.cloudA, g0 * 0.66f, 0.85f), cloudB = Mix(t.cloudB, g0 * 1.08f, 0.85f), sea = Mix(t.sea, new Vector3(0.62f, 0.70f, 0.76f) * (dark ? 0.3f : 1), 0.8f) };
        }

        public bool Outdoor => venue != 1;
        void Air(Weather w)
        {
            void F(string n, float v) => Shader.SetGlobalFloat(n, v); F("_PkSnow", w.sky == Sky.Snow ? 1 : 0); F("_PkWet", w.sky == Sky.Rain ? 1 : 0); F("_PkGust", w.sky == Sky.Wind ? 1.6f : w.sky == Sky.Rain ? 0.6f : 0); F("_PkCover", w.sky == Sky.Rain ? 1 : w.sky == Sky.Snow ? 0.75f : w.sky == Sky.Wind ? 0.12f : 0);
            bool petals = w.sky == Sky.Clear && fest == Fest.Tet && venue != 1; F("_PkWindX", petals ? 0.35f : w.wind);
            for (int i = 0; i < 3; i++) { bool on = i == 0 ? w.sky == Sky.Rain : i == 1 ? w.sky == Sky.Snow : w.sky == Sky.Wind || petals; if (on && !fall[i]) fall[i] = Bits(i); if (fall[i]) fall[i].SetActive(on); }
            if (leafM) leafM.SetColor("_Tint", petals ? new Color(1.6f, 0.55f, 0.85f) : new Color(0.95f, 0.62f, 0.16f));
        }

        /// Đám hạt đứng yên trong hộp đơn vị, vertex shader lo phần rơi.
        GameObject Bits(int kind)
        {
            int n = kind == 0 ? 1500 : kind == 1 ? 1300 : 70; var q = new System.Random(5 + kind); float N() => (float)q.NextDouble(); var v = new Vector3[n * 4]; var u = new Vector2[n * 4]; var c = new Color[n * 4]; var t = new int[n * 6];
            for (int i = 0; i < n; i++) { var p = new Vector3(N(), N(), N()); var k = new Color(N(), N(), N(), 1); for (int j = 0; j < 4; j++) { v[i * 4 + j] = p; c[i * 4 + j] = k; u[i * 4 + j] = new Vector2(j >> 1, j & 1); } int o = i * 4; t[i * 6] = o; t[i * 6 + 1] = o + 1; t[i * 6 + 2] = o + 3; t[i * 6 + 3] = o; t[i * 6 + 4] = o + 3; t[i * 6 + 5] = o + 2; }
            var m = new Mesh { name = "fall" + kind, vertices = v, uv = u, colors = c, triangles = t, bounds = new Bounds(Vector3.zero, Vector3.one * 90) }; var g = new GameObject("Fall" + kind, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(transform, false); g.GetComponent<MeshFilter>().sharedMesh = m;
            var mat = new Material(Mats.Sh("Fall")); mat.SetFloat("_Kind", kind); mat.SetColor("_Tint", kind == 0 ? new Color(1.5f, 1.65f, 1.8f) : new Color(1.5f, 1.55f, 1.65f)); if (kind == 2) leafM = mat; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return g;
        }

        // ---------- Trang trí ngày lễ ----------
        static readonly Vector3 CornerL = new Vector3(-7.0f, 0, 9.5f), CornerR = new Vector3(6.6f, 0, 9.6f);
        public void Festive(Fest f)
        {
            if (f == fest) return; fest = f; if (festive) { foreach (var m in festive.GetComponentsInChildren<MeshFilter>()) Destroy(m.sharedMesh); Destroy(festive); } festive = null; if (f == Fest.None) return;
            festive = new GameObject("Festive"); festive.transform.SetParent(transform, false); var k = new MeshKit(); var g = new MeshKit(); var q = new System.Random(8); float N(float a, float b) => a + (float)q.NextDouble() * (b - a); Color32 C(int h) => H(h);
            void Fir(Vector3 p, float s)
            {
                k.color = C(0x5A4030); k.Rod(p, p + Vector3.up * 0.5f * s, 0.09f * s, 8);
                for (int i = 0; i < 4; i++) { float y = (0.35f + i * 0.52f) * s, r = (0.92f - i * 0.20f) * s; k.Loft(new[] { new Ring(p + Vector3.up * (y + 0.85f * s), 0.02f, 0.02f, C(0x2C7446)), new Ring(p + Vector3.up * (y + 0.3f * s), r * 0.62f, r * 0.62f, C(0x226038)), new Ring(p + Vector3.up * y, r, r, C(0x1B5230)), new Ring(p + Vector3.up * (y + 0.08f * s), r * 0.4f, r * 0.4f, C(0x123A22)) }, 14, true, false); }
                int[] bl = { 0xD8242E, 0xF2C038, 0x3C8CE0, 0xF4F1E8 }; for (int i = 0; i < 34; i++) { float h = (i + 0.5f) / 34, a = i * 2.4f, y = (0.45f + h * 1.75f) * s, r = (0.90f * (1 - h) + 0.10f) * s; var o = p + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); if (i % 2 == 0) { k.color = C(bl[i / 2 % 4]); k.Ellipsoid(o, Vector3.one * 0.065f * s, 8, 6); } else { g.color = Color.white; g.Ellipsoid(o, Vector3.one * 0.034f * s, 6, 4); } }
                var top = p + Vector3.up * 2.86f * s; g.color = Color.white; for (int i = 0; i < 5; i++) { float a = Mathf.PI * 2 * i / 5 + Mathf.PI / 2; g.Rod(top, top + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.17f * s, 0.035f * s, 5); }
            }
            void Gift(Vector3 p, float s, int a, int b) { var r = Quaternion.Euler(0, N(-30, 30), 0); k.color = C(a); k.Box(p + Vector3.up * s * 0.4f, new Vector3(s, s * 0.8f, s), r); k.color = C(b); k.Box(p + Vector3.up * s * 0.41f, new Vector3(s * 0.18f, s * 0.83f, s * 1.02f), r); k.Box(p + Vector3.up * s * 0.41f, new Vector3(s * 1.02f, s * 0.83f, s * 0.18f), r); for (int e = -1; e <= 1; e += 2) k.Ellipsoid(p + Vector3.up * s * 0.90f + r * new Vector3(e * s * 0.14f, 0, 0), new Vector3(s * 0.15f, s * 0.08f, s * 0.07f), 8, 5, r); }
            void Snowman(Vector3 p, float s)
            {
                k.color = C(0xF2F5FA); k.Ellipsoid(p + Vector3.up * 0.42f * s, Vector3.one * 0.48f * s, 18, 12); k.Ellipsoid(p + Vector3.up * 1.08f * s, Vector3.one * 0.35f * s, 16, 11); k.Ellipsoid(p + Vector3.up * 1.60f * s, Vector3.one * 0.25f * s, 16, 11);
                k.color = C(0x1C1E24); for (int e = -1; e <= 1; e += 2) k.Ellipsoid(p + new Vector3(e * 0.09f, 1.66f, -0.225f) * s, Vector3.one * 0.03f * s, 6, 5); for (int i = 0; i < 3; i++) k.Ellipsoid(p + new Vector3(0, 0.94f + i * 0.14f, -0.335f + Mathf.Abs(i - 1) * 0.02f) * s, Vector3.one * 0.03f * s, 6, 5);
                k.color = C(0xF08020); k.Loft(new[] { new Ring(p + new Vector3(0, 1.60f, -0.46f) * s, 0.006f, 0.006f, k.color) { q = Quaternion.Euler(-90, 0, 0) }, new Ring(p + new Vector3(0, 1.60f, -0.23f) * s, 0.04f * s, 0.04f * s, k.color) { q = Quaternion.Euler(-90, 0, 0) } }, 8, true, true);
                k.color = C(0xD0282C); k.Loft(new[] { new Ring(p + Vector3.up * 1.43f * s, 0.19f * s, 0.19f * s, k.color), new Ring(p + Vector3.up * 1.39f * s, 0.26f * s, 0.26f * s, k.color), new Ring(p + Vector3.up * 1.32f * s, 0.24f * s, 0.24f * s, k.color) }, 16, false, false); k.Box(p + new Vector3(0.12f, 1.17f, -0.33f) * s, new Vector3(0.12f, 0.36f, 0.05f) * s, Quaternion.Euler(-12, 0, 6));
                k.color = C(0x20242C); k.Loft(new[] { new Ring(p + Vector3.up * 2.12f * s, 0.18f * s, 0.18f * s, k.color), new Ring(p + Vector3.up * 1.82f * s, 0.18f * s, 0.18f * s, k.color), new Ring(p + Vector3.up * 1.81f * s, 0.30f * s, 0.30f * s, k.color), new Ring(p + Vector3.up * 1.78f * s, 0.30f * s, 0.30f * s, k.color) }, 18, true, true);
                k.color = C(0x5A4030); k.Rod(p + new Vector3(0.28f, 1.15f, 0) * s, p + new Vector3(0.78f, 1.45f, -0.1f) * s, 0.022f * s, 5); k.Rod(p + new Vector3(-0.28f, 1.15f, 0) * s, p + new Vector3(-0.78f, 1.38f, -0.1f) * s, 0.022f * s, 5);
            }
            void Blossom(Vector3 p, float s, int a, int b)
            {
                k.color = C(0xB4481E); k.Loft(new[] { new Ring(p + Vector3.up * 0.55f, 0.46f, 0.46f, C(0xD8662A)), new Ring(p + Vector3.up * 0.50f, 0.46f, 0.46f, C(0xD8662A)), new Ring(p + Vector3.up * 0.44f, 0.40f, 0.40f, C(0xB4481E)), new Ring(p, 0.28f, 0.28f, C(0xA03E1A)) }, 18, true, false);
                void Arm(Vector3 o, Vector3 d, float len, float r, int deep)
                {
                    var e = o + d * len; k.color = C(0x6A4A36); k.Rod(o, e, r, 6); if (deep == 0) { for (int i = 0; i < 7; i++) { var c = Vector3.Lerp(o, e, N(0.1f, 1.1f)) + new Vector3(N(-0.13f, 0.13f), N(-0.10f, 0.13f), N(-0.13f, 0.13f)); k.color = Color32.Lerp(C(a), C(b), N(0, 1)); k.Ellipsoid(c, new Vector3(0.058f, 0.045f, 0.058f) * N(0.8f, 1.35f), 6, 4); } return; }
                    for (int i = 0; i < 3; i++) Arm(Vector3.Lerp(o, e, 0.65f + i * 0.17f), (d + new Vector3(N(-0.9f, 0.9f), N(-0.1f, 0.5f), N(-0.7f, 0.7f))).normalized, len * 0.66f, r * 0.62f, deep - 1);
                }
                Arm(p + Vector3.up * 0.5f, new Vector3(0.05f, 1, 0).normalized, 0.85f * s, 0.055f, 3); for (int i = 0; i < 9; i++) { var o = p + new Vector3(N(-0.6f, 0.6f), N(1.1f, 1.9f), N(-0.55f, -0.3f)) * s; k.color = C(0xD8202A); k.Box(o, new Vector3(0.10f, 0.17f, 0.012f)); k.color = C(0xF6C840); k.Box(o, new Vector3(0.045f, 0.045f, 0.02f)); }
            }
            void Lantern(Vector3 p, float s)
            {
                k.color = C(0xE8B838); k.Rod(p + Vector3.up * 0.30f * s, p + Vector3.up * 0.75f * s, 0.008f, 4); for (int e = -1; e <= 1; e += 2) k.Loft(new[] { new Ring(p + Vector3.up * (e * 0.24f + 0.035f) * s, 0.12f * s, 0.12f * s, k.color), new Ring(p + Vector3.up * (e * 0.24f - 0.035f) * s, 0.12f * s, 0.12f * s, k.color) }, 12); k.Rod(p + Vector3.down * 0.28f * s, p + Vector3.down * 0.55f * s, 0.022f * s, 5);
                k.color = C(0xE0202A); k.Ellipsoid(p, new Vector3(0.30f, 0.25f, 0.30f) * s, 16, 10);
            }
            void Post(Vector3 p, float side) { k.color = C(0x7A2A1E); k.Rod(p, p + Vector3.up * 2.9f, 0.05f, 8); k.Rod(p + new Vector3(-0.1f * side, 2.75f, 0), p + new Vector3(0.95f * side, 2.75f, 0), 0.035f, 6); Lantern(p + new Vector3(0.45f * side, 2.02f, 0), 0.95f); Lantern(p + new Vector3(0.90f * side, 2.02f, 0), 0.75f); }
            if (f == Fest.Christmas) { Fir(CornerL, 1.15f); Fir(CornerR, 1.05f); Gift(CornerL + new Vector3(0.75f, 0, -0.75f), 0.42f, 0xC8242E, 0xF6E8C0); Gift(CornerL + new Vector3(1.25f, 0, -0.25f), 0.32f, 0x2A7AC0, 0xF4F1E8); Gift(CornerR + new Vector3(-0.8f, 0, -0.7f), 0.40f, 0xE8B838, 0xC8242E); Gift(CornerR + new Vector3(-1.25f, 0, -0.1f), 0.30f, 0x2E8A50, 0xF6E8C0); }
            else if (f == Fest.NewYear) { Snowman(CornerL, 1.0f); Fir(CornerL + new Vector3(-1.35f, 0, 0.9f), 0.95f); Fir(CornerR, 1.1f); Gift(CornerR + new Vector3(-0.85f, 0, -0.6f), 0.38f, 0x24368A, 0xE8C050); Gift(CornerR + new Vector3(-1.25f, 0, 0), 0.30f, 0xE8C050, 0x24368A); }
            else if (f == Fest.Tet) { Blossom(CornerL, 1.15f, 0xF27AA6, 0xFFC2D6); Blossom(CornerR, 1.15f, 0xF6BE1E, 0xFFE678); Post(new Vector3(-8.5f, 0, 7.9f), 1); Post(new Vector3(8.3f, 0, 7.9f), -1); }
            else
            {   // hè: ván lướt, phao và bóng bãi biển
                int[] sb = { 0xF2603C, 0x20B8C0, 0xF6C83A }; for (int i = 0; i < 3; i++) { var p = CornerL + new Vector3(i * 0.62f - 0.3f, 0, 0.2f + i % 2 * 0.2f); var r = Quaternion.Euler(-8, 0, (i - 1) * -6); k.color = C(sb[i]); k.Ellipsoid(p + r * Vector3.up * 1.12f, new Vector3(0.27f, 1.14f, 0.045f), 16, 14, r); k.color = C(0xF8F6EE); k.Ellipsoid(p + r * new Vector3(0, 1.12f, -0.03f), new Vector3(0.05f, 1.02f, 0.03f), 8, 12, r); }
                var b = CornerR; for (int i = 0; i < 6; i++) { k.color = C(i % 2 == 0 ? 0xF8F6EE : new[] { 0xE23A3A, 0x2A8AD8, 0xF6C83A }[i / 2]); int s0 = k.v.Count; for (int y = 0; y <= 10; y++) for (int x = 0; x <= 4; x++) { float th = Mathf.PI * y / 10, ph = Mathf.PI * 2 * (i + x / 4f) / 6; k.V(b + new Vector3(0, 0.42f, 0) + new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph)) * 0.42f); } for (int y = 0; y < 10; y++) for (int x = 0; x < 4; x++) { int o = s0 + y * 5 + x; k.Quad(o, o + 1, o + 6, o + 5); } }
                for (int i = 0; i < 18; i++) { float a = Mathf.PI * 2 * i / 18, a2 = Mathf.PI * 2 * (i + 1) / 18; k.color = C(i / 3 % 2 == 0 ? 0xFF8A3C : 0xF8F6EE); k.Rod(b + new Vector3(-1.1f + Mathf.Cos(a) * 0.42f, 0.13f, 0.1f + Mathf.Sin(a) * 0.42f), b + new Vector3(-1.1f + Mathf.Cos(a2) * 0.42f, 0.13f, 0.1f + Mathf.Sin(a2) * 0.42f), 0.13f, 8); }
            }
            k.Spawn("Things", Mats.Surf("festive", 0.35f, 0.08f, 0.05f), festive.transform); if (g.v.Count > 0) g.Spawn("Lights", Mats.Fx(3, new Color(3.2f, 2.3f, 1.1f, 1)), festive.transform, false);
        }
    }

    /// Pháo hoa trên trời khi thắng trận trong dịp năm mới và Tết.
    public class Fireworks : MonoBehaviour
    {
        const int Shells = 9, Each = 64, N = Shells * Each; readonly Vector3[] p = new Vector3[N], vel = new Vector3[N], v = new Vector3[N * 4]; readonly Color[] c = new Color[N * 4], tint = new Color[Shells]; readonly float[] at = new float[Shells]; Mesh m; float t; System.Action bang;
        float fat = 1; public static void Burst(Transform parent, System.Action bang, float glow = 1, float fat = 1)
        {
            var f = new GameObject("Fireworks", typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<Fireworks>(); f.transform.SetParent(parent, false); f.bang = bang; f.fat = fat; Color[] col = { new Color(3, 1.1f, 0.5f), new Color(0.7f, 1.8f, 3), new Color(3, 0.6f, 1.4f), new Color(2.8f, 2.4f, 1), new Color(0.8f, 2.8f, 1.2f) };
            for (int s = 0; s < Shells; s++) { f.at[s] = 0.3f + s * 0.75f; f.tint[s] = col[s % 5] * glow; var o = new Vector3(Random.Range(-15f, 15f), Random.Range(5.5f, 9.5f), Random.Range(20f, 28f)); for (int i = 0; i < Each; i++) { f.p[s * Each + i] = o; f.vel[s * Each + i] = Random.onUnitSphere * Random.Range(5.5f, 7.5f); } }
            var u = new Vector2[N * 4]; var q = new int[N * 6]; for (int i = 0; i < N; i++) { int o = i * 4; for (int j = 0; j < 4; j++) u[o + j] = new Vector2(j >> 1, j & 1); q[i * 6] = o; q[i * 6 + 1] = o + 1; q[i * 6 + 2] = o + 3; q[i * 6 + 3] = o; q[i * 6 + 4] = o + 3; q[i * 6 + 5] = o + 2; }
            f.m = new Mesh { name = "sparks", vertices = f.v, uv = u, triangles = q, bounds = new Bounds(Vector3.zero, Vector3.one * 200) }; f.m.MarkDynamic(); f.GetComponent<MeshFilter>().sharedMesh = f.m; var r = f.GetComponent<MeshRenderer>(); r.sharedMaterial = Mats.Fx(2, Color.white, true); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        void Update()
        {
            float dt = Time.deltaTime, was = t; t += dt; if (t > Shells * 0.75f + 2.6f) { Destroy(m); Destroy(GetComponent<MeshRenderer>().sharedMaterial); Destroy(gameObject); return; } var cam = Camera.main; if (!cam) return; var eye = transform.InverseTransformPoint(cam.transform.position);
            for (int s = 0; s < Shells; s++)
            {
                float a = t - at[s]; if (was < at[s] && a >= 0) bang?.Invoke(); bool on = a > 0 && a < 2.2f; float fade = Mathf.Clamp01(1 - a / 2.2f);
                for (int i = s * Each; i < (s + 1) * Each; i++)
                {
                    int o = i * 4; if (!on) { v[o] = v[o + 1] = v[o + 2] = v[o + 3] = Vector3.zero; continue; } vel[i] += (Vector3.down * 2.2f - vel[i] * 0.9f) * dt; p[i] += vel[i] * dt; var tail = vel[i] * 0.10f * fat; var side = Vector3.Cross(vel[i], eye - p[i]).normalized * 0.07f * fat;
                    v[o] = p[i] - tail - side; v[o + 1] = p[i] - tail + side; v[o + 2] = p[i] + side * -1; v[o + 3] = p[i] + side; var k = tint[s]; k.a = fade * (i % 3 == 0 && a > 0.9f ? Mathf.PerlinNoise(i, t * 14) * 1.6f : 1); c[o] = c[o + 1] = c[o + 2] = c[o + 3] = k;
                }
            }
            m.vertices = v; m.colors = c;
        }
    }
}
