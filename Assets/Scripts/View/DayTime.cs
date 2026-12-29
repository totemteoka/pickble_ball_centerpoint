using System.Collections.Generic;
using UnityEngine;

namespace Pickle.View
{
    /// Buổi trong ngày: đổi nắng, trời, biển và bật dây đèn, đèn sân.
    public partial class BeachWorld
    {
        public static readonly string[] Times = { "Morning", "Sunset", "Night" };
        GameObject lamps; int time = -1, venue = -1;

        class Tone { public Vector3 dir; public Color sun; public float power, shadow, night; public Vector4 sky, eq, ground, haze, zenith, cloudA, cloudB, sea; }
        static readonly Tone[] Tones =
        {
            new Tone { dir = new Vector3(0.66f, -0.80f, 0.36f), sun = new Color(1f, 0.925f, 0.80f), power = 2.35f, shadow = 0.93f, sky = new Vector4(0.40f, 0.52f, 0.70f), eq = new Vector4(0.36f, 0.40f, 0.44f), ground = new Vector4(0.24f, 0.22f, 0.19f), haze = new Vector4(0.62f, 0.72f, 0.80f, 0.00215f), zenith = new Vector4(0.22f, 0.42f, 0.68f), cloudA = new Vector4(0.56f, 0.62f, 0.68f), cloudB = new Vector4(1f, 0.98f, 0.94f), sea = Vector4.one },
            new Tone { dir = new Vector3(0.84f, -0.46f, 0.26f), sun = new Color(1f, 0.60f, 0.32f), power = 2.75f, shadow = 0.86f, sky = new Vector4(0.42f, 0.38f, 0.56f), eq = new Vector4(0.46f, 0.34f, 0.34f), ground = new Vector4(0.26f, 0.17f, 0.13f), haze = new Vector4(0.90f, 0.56f, 0.38f, 0.0026f), zenith = new Vector4(0.20f, 0.24f, 0.50f), cloudA = new Vector4(0.52f, 0.30f, 0.38f), cloudB = new Vector4(1.15f, 0.66f, 0.42f), sea = new Vector4(1.25f, 0.80f, 0.70f) },
            new Tone { dir = new Vector3(0.28f, -0.92f, 0.26f), sun = new Color(0.90f, 0.95f, 1f), power = 2.15f, shadow = 0.62f, night = 1, sky = new Vector4(0.13f, 0.17f, 0.30f), eq = new Vector4(0.12f, 0.14f, 0.21f), ground = new Vector4(0.08f, 0.08f, 0.10f), haze = new Vector4(0.045f, 0.075f, 0.145f, 0.0030f), zenith = new Vector4(0.010f, 0.020f, 0.065f), cloudA = new Vector4(0.03f, 0.045f, 0.09f), cloudB = new Vector4(0.10f, 0.13f, 0.22f), sea = new Vector4(0.10f, 0.15f, 0.26f) },
            new Tone { dir = new Vector3(0.22f, -0.94f, 0.24f), sun = new Color(1f, 0.97f, 0.92f), power = 2.25f, shadow = 0.60f, sky = new Vector4(0.24f, 0.26f, 0.34f), eq = new Vector4(0.20f, 0.21f, 0.28f), ground = new Vector4(0.15f, 0.13f, 0.12f), haze = new Vector4(0.05f, 0.07f, 0.13f, 0.0035f), zenith = new Vector4(0.01f, 0.01f, 0.02f), cloudA = Vector4.zero, cloudB = Vector4.zero, sea = Vector4.one },
        };

        /// Đổi sân và buổi. Nhà thi đấu dùng ánh sáng riêng, không theo buổi.
        public void Set(int v, int i)
        {
            v = Mathf.Clamp(v, 0, 3); i = Mathf.Clamp(i, 0, 2); if (i == time && v == venue && sky == wasSky && wind == wasWind) return; wasSky = sky; wasWind = wind; bool moved = v != venue; time = i; venue = v; if (moved) ShowVenue();
            var t = Tones[v == 1 ? 3 : i]; if (v != 1) t = Gloom(t, sky);
            sun.transform.rotation = Quaternion.LookRotation(t.dir); sun.color = t.sun; sun.intensity = t.power; sun.shadowStrength = t.shadow;
            void G(string n, Vector4 x) => Shader.SetGlobalVector(n, x);
            G("_PkSky", t.sky); G("_PkEquator", t.eq); G("_PkGround", t.ground); G("_PkHaze", t.haze); G("_PkZenith", t.zenith); G("_PkCloudA", t.cloudA); G("_PkCloudB", t.cloudB); G("_PkSea", t.sea);
            Shader.SetGlobalFloat("_PkNight", t.night); Shader.SetGlobalFloat("_PkFall", v == 1 ? 0.62f : t.night); Shader.SetGlobalVector("_PkFallAt", new Vector4(0, 0, 1)); Shader.SetGlobalFloat("_PkGlow", i == 0 ? 0 : i == 1 ? 0.45f : 1);
            lamps.SetActive((i > 0 || sky == Sky.Rain) && v != 1); Air(v == 1 ? default : new Weather { sky = sky, wind = wind });
        }

        /// Trời đổi dần theo giờ ở màn quản lý sân; ra khỏi đó thì gọi Restore.
        public void Clock(float hour, float lights, Vector3 at)
        {
            float x = Mathf.InverseLerp(15.5f, 18f, hour) + Mathf.InverseLerp(18.3f, 20.3f, hour), k = x > 1 ? x - 1 : x; Tone a = Tones[x > 1 ? 1 : 0], b = Tones[x > 1 ? 2 : 1]; if (time != -1) Air(default); time = -1;
            sun.transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(Low(a.dir)), Quaternion.LookRotation(Low(b.dir)), k); sun.color = Color.Lerp(a.sun, b.sun, k); sun.intensity = Mathf.Lerp(a.power, b.power * (b.night > 0 ? Mathf.Lerp(0.26f, 0.60f, lights) : 1), k); sun.shadowStrength = Mathf.Lerp(a.shadow, b.shadow, k);
            void G(string n, Vector4 p, Vector4 q) => Shader.SetGlobalVector(n, Vector4.Lerp(p, q, k)); G("_PkSky", a.sky, b.sky * (1 + 0.35f * b.night)); G("_PkEquator", a.eq, b.eq * (1 + 0.35f * b.night)); G("_PkGround", a.ground, b.ground); G("_PkHaze", a.haze, b.haze);
            Shader.SetGlobalFloat("_PkNight", Mathf.Lerp(a.night, b.night, k)); Shader.SetGlobalFloat("_PkFall", Mathf.Lerp(a.night, b.night, k)); Shader.SetGlobalVector("_PkFallAt", new Vector4(at.x, at.z, 1.9f)); Shader.SetGlobalFloat("_PkGlow", 0);
        }
        static Vector3 Low(Vector3 d) => new Vector3(d.x, d.y, Mathf.Abs(d.z));
        public void Restore(int v, int t) { time = -1; Set(v, t); }

        /// Dây bóng đèn chạy theo dây cờ và mặt đèn trên hai cột cao.
        void Lamps()
        {
            var k = new MeshKit(); k.color = H(0xFFFFFF);
            void Line(Vector3 a, Vector3 b, float sag, int n) { for (int i = 0; i <= n; i++) { float u = i / (float)n; k.Ellipsoid(Vector3.Lerp(a, b, u) + Vector3.down * (sag * 4 * u * (1 - u) - 0.09f), Vector3.one * 0.055f, 6, 4); } }
            Line(new Vector3(-8.7f, 3.75f, 10.9f), new Vector3(0, 3.5f, 11.3f), 0.35f, 15); Line(new Vector3(0, 3.5f, 11.3f), new Vector3(7.9f, 3.9f, 11.2f), 0.35f, 14); Line(new Vector3(7.9f, 3.9f, 11.2f), new Vector3(15.6f, 4.2f, 14.5f), 0.4f, 13); Line(new Vector3(-8.7f, 3.75f, 10.9f), new Vector3(-15.5f, 4.2f, 13.5f), 0.4f, 12);
            lamps = k.Spawn("Lamps", Mats.Fx(3, new Color(3.4f, 2.2f, 1.0f, 1)), transform, false);
            var f = new MeshKit(); f.color = H(0xFFFFFF); var p = new MeshKit(); p.color = H(0xC9CDD2);
            for (int s = -1; s <= 1; s += 2)
            {
                var c = new Vector3(s * 10.4f, 0, 11.6f); var q = Quaternion.LookRotation(new Vector3(-s * 0.55f, -0.55f, -1)); var top = c + Vector3.up * 6.6f;
                p.Rod(c, top, 0.07f, 8); p.Box(top, new Vector3(1.7f, 0.95f, 0.14f), q);
                for (int x = -1; x <= 1; x++) for (int y = 0; y < 2; y++) f.Box(top + q * new Vector3(x * 0.52f, y * 0.42f - 0.21f, 0.09f), new Vector3(0.40f, 0.32f, 0.03f), q);
            }
            p.Spawn("Masts", Mats.Surf("props2"), outdoor); f.Spawn("Flood", Mats.Fx(3, new Color(4.2f, 4.5f, 5.0f, 1)), lamps.transform, false);
        }
    }

    /// Giấy màu rơi khi thắng trận.
    public class Confetti : MonoBehaviour
    {
        const int N = 170; readonly Vector3[] p = new Vector3[N], vel = new Vector3[N], ax = new Vector3[N]; readonly float[] ph = new float[N]; readonly Vector3[] v = new Vector3[N * 4], nm = new Vector3[N * 4]; Mesh m; float t;
        public static void Burst(Transform parent, float seconds = 7)
        {
            var c = new GameObject("Confetti").AddComponent<Confetti>(); c.transform.SetParent(parent, false); c.t = seconds; var k = new MeshKit(); int[] col = { 0xF7B82C, 0xE5484D, 0x2F9BE0, 0x45B36B, 0xF4F1E8, 0xE77FA0 };
            for (int i = 0; i < N; i++)
            {
                c.p[i] = new Vector3(Random.Range(-4.5f, 4.5f), Random.Range(3.2f, 8.5f), Random.Range(-6.5f, 3f)); c.vel[i] = new Vector3(Random.Range(-0.4f, 0.4f), -Random.Range(0.9f, 1.7f), Random.Range(-0.3f, 0.3f)); c.ax[i] = Random.onUnitSphere; c.ph[i] = Random.value * 9;
                k.color = MeshKit.Hex(col[i % col.Length]); int o = k.V(Vector3.zero); k.V(Vector3.up); k.V(Vector3.right); k.V(Vector3.one); k.Quad(o, o + 1, o + 2, o + 3);
            }
            var g = k.Spawn("bits", Mats.Surf("confetti", 0.3f, 0.1f, 0, twoSided: true).Bare(), c.transform, false); c.m = Instantiate(g.GetComponent<MeshFilter>().sharedMesh); g.GetComponent<MeshFilter>().mesh = c.m; c.m.MarkDynamic(); c.m.bounds = new Bounds(Vector3.zero, Vector3.one * 60); c.Update();
        }
        void Update()
        {
            float dt = Time.deltaTime; t -= dt; if (t < 0) { Destroy(m); Destroy(gameObject); return; }
            for (int i = 0; i < N; i++)
            {
                bool down = p[i].y <= 0.02f; if (!down) { ph[i] += dt; p[i] += (vel[i] + new Vector3(Mathf.Sin(ph[i] * 2.3f) * 0.6f, 0, Mathf.Cos(ph[i] * 1.9f) * 0.4f)) * dt; } else p[i].y = 0.018f;
                var q = down ? Quaternion.Euler(90, ph[i] * 57, 0) : Quaternion.AngleAxis(ph[i] * 260, ax[i]); Vector3 a = q * new Vector3(0.055f, 0, 0), b = q * new Vector3(0, 0.035f, 0), n = q * Vector3.back; int o = i * 4;
                v[o] = p[i] - a - b; v[o + 1] = p[i] - a + b; v[o + 2] = p[i] + a + b; v[o + 3] = p[i] + a - b; nm[o] = nm[o + 1] = nm[o + 2] = nm[o + 3] = down ? Vector3.up : n;
            }
            m.vertices = v; m.normals = nm;
        }
    }
}
