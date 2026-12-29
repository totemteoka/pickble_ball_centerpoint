using System.Collections.Generic;
using UnityEngine;

namespace Pickle.View
{
    /// Dựng mesh bằng code: hộp, ống, khối tròn xoay, thân loft; kèm màu đỉnh và trọng số xương.
    public class MeshKit
    {
        public readonly List<Vector3> v = new List<Vector3>();
        public readonly List<Color32> c = new List<Color32>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<int> t = new List<int>();
        public readonly List<BoneWeight> w = new List<BoneWeight>();
        public Color32 color = Color.white;
        public Matrix4x4 xf = Matrix4x4.identity;
        public BoneWeight bone = One(0);

        public static BoneWeight One(int b) => new BoneWeight { boneIndex0 = b, weight0 = 1 };
        public static BoneWeight Mix(int a, int b, float k) => new BoneWeight { boneIndex0 = a, weight0 = 1 - k, boneIndex1 = b, weight1 = k };
        public static Color32 Hex(int h, float a = 1) => new Color32((byte)(h >> 16), (byte)(h >> 8), (byte)h, (byte)(a * 255));

        public int V(Vector3 p, Vector2 u = default)
        {
            v.Add(xf.MultiplyPoint3x4(p)); c.Add(color); uv.Add(u); w.Add(bone); return v.Count - 1;
        }
        public void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }
        public void Quad(int a, int b, int d, int e) { Tri(a, b, d); Tri(a, d, e); }
        /// a,b,d,e theo chiều kim đồng hồ khi nhìn từ mặt trước.
        public void Face(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Rect r = default)
        {
            int i = V(a, new Vector2(r.xMin, r.yMin)); V(b, new Vector2(r.xMin, r.yMax)); V(d, new Vector2(r.xMax, r.yMax)); V(e, new Vector2(r.xMax, r.yMin));
            Quad(i, i + 1, i + 2, i + 3);
        }

        public void Box(Vector3 center, Vector3 size, Quaternion? rot = null)
        {
            var q = rot ?? Quaternion.identity; var h = size * 0.5f;
            foreach (var n in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
            {
                var a = Mathf.Abs(n.y) > 0.5f ? Vector3.forward : Vector3.up; var b = Vector3.Cross(a, n);
                Vector3 P(float x, float y) => center + q * Vector3.Scale(n + a * y + b * x, h);
                Face(P(1, -1), P(1, 1), P(-1, 1), P(-1, -1));
            }
        }

        public struct Ring
        {
            public Vector3 c; public float rx, rz; public Color32 col; public BoneWeight w; public float sq; public Quaternion q; public float pleat;
            public Ring(Vector3 c, float rx, float rz, Color32 col, BoneWeight w = default, float sq = 0)
            { this.c = c; this.rx = rx; this.rz = rz; this.col = col; this.w = w.weight0 == 0 ? One(0) : w; this.sq = sq; q = Quaternion.identity; pleat = 0; }
        }

        /// Nối các vành thành thân mềm. Vành đi từ trên xuống dưới (theo -trục).
        public void Loft(IList<Ring> rings, int seg = 16, bool capA = true, bool capB = true)
        {
            int s0 = v.Count; var keepB = bone; var keepC = color;
            foreach (var r in rings)
            {
                bone = r.w; color = r.col;
                for (int i = 0; i < seg; i++)
                {
                    float a = i * Mathf.PI * 2 / seg, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    float k = 1f;
                    if (r.sq > 0) k = Mathf.Lerp(1f, 1f / Mathf.Max(Mathf.Abs(ca), Mathf.Abs(sa)), r.sq);
                    if (r.pleat != 0) k *= 1 + r.pleat * (i % 2 == 0 ? 1 : -1);
                    var qq = r.q.w == 0 && r.q.x == 0 && r.q.y == 0 && r.q.z == 0 ? Quaternion.identity : r.q;
                    V(r.c + qq * new Vector3(ca * r.rx * k, 0, sa * r.rz * k), new Vector2(i / (float)seg, 0));
                }
            }
            for (int j = 0; j + 1 < rings.Count; j++)
                for (int i = 0; i < seg; i++)
                {
                    int a = s0 + j * seg + i, b = s0 + j * seg + (i + 1) % seg;
                    Quad(a, b, b + seg, a + seg);
                }
            if (capA) { bone = rings[0].w; color = rings[0].col; int m = V(rings[0].c); for (int i = 0; i < seg; i++) Tri(m, s0 + (i + 1) % seg, s0 + i); }
            if (capB)
            {
                var r = rings[rings.Count - 1]; int o = s0 + (rings.Count - 1) * seg; bone = r.w; color = r.col; int m = V(r.c);
                for (int i = 0; i < seg; i++) Tri(m, o + i, o + (i + 1) % seg);
            }
            bone = keepB; color = keepC;
        }

        /// Ống theo đường cong bất kỳ.
        public void Tube(IList<Vector3> p, System.Func<float, float> radius, int seg = 8, System.Func<float, Color32> col = null, System.Func<float, BoneWeight> wt = null)
        {
            var rings = new List<Ring>();
            for (int i = 0; i < p.Count; i++)
            {
                float k = i / (float)(p.Count - 1);
                var d = (p[Mathf.Min(i + 1, p.Count - 1)] - p[Mathf.Max(i - 1, 0)]).normalized;
                float r = radius(k);
                rings.Add(new Ring(p[i], r, r, col != null ? col(k) : color, wt != null ? wt(k) : bone) { q = Quaternion.FromToRotation(Vector3.down, d) });
            }
            Loft(rings, seg);
        }
        public void Rod(Vector3 a, Vector3 b, float r, int seg = 6) => Tube(new[] { a, b }, _ => r, seg);

        public void Ellipsoid(Vector3 ce, Vector3 r, int seg = 14, int rows = 9, Quaternion? rot = null)
        {
            var q = rot ?? Quaternion.identity; int s0 = v.Count;
            for (int j = 0; j <= rows; j++)
                for (int i = 0; i <= seg; i++)
                {
                    float th = Mathf.PI * j / rows, ph = Mathf.PI * 2 * i / seg;
                    var d = new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph));
                    V(ce + q * Vector3.Scale(d, r), new Vector2(i / (float)seg, 1 - j / (float)rows));
                }
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < seg; i++) { int a = s0 + j * (seg + 1) + i; Quad(a, a + 1, a + seg + 2, a + seg + 1); }
        }

        public Mesh Build(string name, Transform[] bones = null, Transform root = null)
        {
            var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(v); m.SetColors(c); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals();
            WeldNormals(m);
            m.RecalculateBounds();
            if (bones != null)
            {
                m.boneWeights = w.ToArray();
                var bp = new Matrix4x4[bones.Length];
                for (int i = 0; i < bp.Length; i++) bp[i] = bones[i].worldToLocalMatrix * root.localToWorldMatrix;
                m.bindposes = bp;
            }
            return m;
        }

        /// Làm mượt đường nối ellipsoid (đỉnh trùng vị trí, pháp tuyến gần nhau).
        void WeldNormals(Mesh m)
        {
            var n = m.normals; var map = new Dictionary<Vector3Int, List<int>>();
            for (int i = 0; i < v.Count; i++)
            {
                var k = Vector3Int.RoundToInt(v[i] * 5000);
                if (!map.TryGetValue(k, out var l)) map[k] = l = new List<int>(2);
                l.Add(i);
            }
            var o = (Vector3[])n.Clone();
            foreach (var l in map.Values)
            {
                if (l.Count < 2) continue;
                foreach (var i in l)
                {
                    var s = Vector3.zero;
                    foreach (var j in l) if (Vector3.Dot(n[i], n[j]) > 0.72f) s += n[j];
                    if (s.sqrMagnitude > 1e-6f) o[i] = s.normalized;
                }
            }
            m.normals = o;
        }

        public GameObject Spawn(string name, Material mat, Transform parent, bool shadow = true)
        {
            var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(parent, false);
            g.GetComponent<MeshFilter>().sharedMesh = Build(name);
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = mat;
            r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return g;
        }
    }

    public static class Mats
    {
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        public static void Clear() => cache.Clear();
        public static Texture2D Tex(string n) => Resources.Load<Texture2D>("Tex/" + n);
        public static Shader Sh(string n) => Resources.Load<Shader>("Shaders/" + n);
        public static Material Surf(string key, float smooth = 0.15f, float rim = 0.05f, float detail = 0.12f, float skin = 0, float trans = 0, float wind = 0, bool twoSided = false, string tex = null, float detailScale = 0.6f)
        {
            if (cache.TryGetValue(key, out var m) && m) return m;
            m = new Material(Sh("Surface")) { name = key, enableInstancing = true };
            m.SetFloat("_Smooth", smooth); m.SetFloat("_Rim", rim); m.SetFloat("_Detail", detail); m.SetFloat("_Skin", skin);
            m.SetFloat("_Trans", trans); m.SetFloat("_Wind", wind); m.SetFloat("_Cull", twoSided ? 0 : 2); m.SetFloat("_DetailScale", detailScale);
            if (tex != null) m.SetTexture("_BaseMap", Tex(tex));
            return cache[key] = m;
        }
        /// Người, bóng, vợt: không bị tuyết phủ hay ướt theo cảnh.
        public static Material Bare(this Material m) { m.SetFloat("_Bare", 1); return m; }
        public static Material Fx(int mode, Color col, bool add = false)
        {
            var m = new Material(Sh("Fx")); m.SetFloat("_Mode", mode); m.SetColor("_Color", col); m.SetFloat("_Dst", add ? 1 : 10); return m;
        }
    }
}
