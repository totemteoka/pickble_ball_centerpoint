using System.Collections.Generic;
using UnityEngine;
using HB = Pickle.View.HumanBuilder;

namespace Pickle.View
{
    /// Nét mặt: mỗi hình là một blendshape trên lưới người, trộn được với nhau.
    public enum Face { Blink, Smile, Grin, Shout, Up, Focus, Worry, Frown, LookL, LookR }

    public static partial class HumanBuilder
    {
        enum Fp { Skin, Eye, Iris, Lash, Brow, LipU, LipL, Mouth, Teeth }
        struct Part { public Fp kind; public int side, from, to; public Vector3 c; }
        static readonly List<Part> parts = new List<Part>();
        const float LipY = 1.6065f;
        static void Mark(MeshKit k, Fp kind, int side, Vector3 c, int from) => parts.Add(new Part { kind = kind, side = side, c = c, from = from, to = k.v.Count });

        /// Điểm trên da mặt tại (x, y), đẩy ra khỏi da một đoạn off.
        static Vector3 OnFace(float x, float y, float off, bool fem)
        {
            float dy = (y - 1.655f) / (y > 1.655f ? 0.113f : 0.114f); var flat = HeadShape(new Vector3(1, dy, 0), fem); float dx = x / flat.x;
            return HeadShape(new Vector3(dx, dy, Mathf.Sqrt(Mathf.Max(0.02f, 1 - dx * dx - dy * dy))), fem) + Vector3.forward * off;
        }
        const int Mu = 14, Mv = 6;
        /// Khoang miệng: lúc ngậm thì ép thành một đường nằm dưới da, lúc cười hay hét mới mở ra.
        static void BuildMouth(MeshKit k, bool fem)
        {
            foreach (var teeth in new[] { false, true })
            {
                int s0 = k.v.Count; for (int j = 0; j <= Mv; j++) for (int i = 0; i <= Mu; i++) { float u = i * 2f / Mu - 1, w = j / (float)Mv; k.color = teeth ? MeshKit.Hex(0xFBF8F2) : MeshKit.Hex(w > 0.62f && Mathf.Abs(u) < 0.62f ? 0xD4606A : 0x4A1216); k.V(Shut(u, w, teeth, fem)); }
                for (int j = 0; j < Mv; j++) for (int i = 0; i < Mu; i++) { int a = s0 + j * (Mu + 1) + i; k.Quad(a + 1, a, a + Mu + 1, a + Mu + 2); }
                Mark(k, teeth ? Fp.Teeth : Fp.Mouth, 0, Vector3.zero, s0);
            }
        }
        static Vector3 Shut(float u, float w, bool teeth, bool fem) => OnFace(u * 0.014f, LipY + (0.5f - w) * 0.0012f, teeth ? -0.0065f : -0.0055f, fem);
        static Vector3 Open(float u, float w, bool teeth, bool shout, bool fem)
        {
            float a = Mathf.Sqrt(Mathf.Max(0, 1 - u * u));
            if (shout) return teeth ? OnFace(u * 0.0088f, 1.5995f + Mathf.Lerp(0.0128f * Mathf.Sqrt(1 - u * u * 0.25f), 0.0082f - 0.0004f * u * u, w), 0.0021f, fem) : OnFace(u * 0.0145f, 1.5995f + Mathf.Lerp(0.0135f, -0.0165f, w) * a, 0.0014f, fem);
            float top = 1.6105f + 0.0045f * u * u, deep = 0.0215f * Mathf.Pow(a, 0.8f); return OnFace(u * 0.0225f, top - (teeth ? w * Mathf.Min(0.0062f, deep) : w * deep), teeth ? 0.0021f : 0.0014f, fem);
        }

        static Vector3 Move(Face f, in Part q, Vector3 p, int n, bool fem)
        {
            float es = q.side; var o = p; Vector3 Skin(Vector3 to) { to.z = p.z + OnFace(to.x, to.y, 0, fem).z - OnFace(p.x, p.y, 0, fem).z; return to; }
            if (q.kind == Fp.Mouth || q.kind == Fp.Teeth) { if (f != Face.Grin && f != Face.Shout) return Vector3.zero; return Open(n % (Mu + 1) * 2f / Mu - 1, n / (Mu + 1) / (float)Mv, q.kind == Fp.Teeth, f == Face.Shout, fem) - p; }
            if (q.kind == Fp.LipU || q.kind == Fp.LipL)
            {
                float u = Mathf.Clamp(p.x / 0.020f, -1, 1), a = Mathf.Sqrt(1 - u * u); bool low = q.kind == Fp.LipL;
                switch (f)
                {
                    case Face.Smile: o.x *= 1.22f; o.y += 0.0075f * u * u - 0.0016f; return Skin(o) - p;
                    case Face.Grin: o.x *= low ? 1.30f : 1.16f; o.y += low ? -0.0180f * a + 0.0040f * u * u : 0.0035f + 0.0030f * u * u; return Skin(o) - p;
                    case Face.Shout: o.x *= 0.72f; o.y += low ? -0.0160f * a : 0.0065f * a; return Skin(o) - p;
                    case Face.Frown: o.x *= 0.96f; o.y += 0.0030f - 0.0095f * u * u; return Skin(o) - p;
                }
                return Vector3.zero;
            }
            if (q.kind == Fp.Skin)
            {
                float chin = f == Face.Grin ? 0.0060f : f == Face.Shout ? 0.0090f : 0; if (chin > 0 && p.y < LipY && p.z > -0.03f) return new Vector3(0, -chin * Mathf.Clamp01((LipY - p.y) / 0.025f) * Mathf.InverseLerp(-0.03f, 0.04f, p.z), 0);
                if ((f == Face.Smile || f == Face.Grin) && p.z > 0.02f) { float b = Mathf.Exp(-Mathf.Pow((Mathf.Abs(p.x) - 0.044f) / 0.017f, 2) - Mathf.Pow((p.y - 1.632f) / 0.016f, 2)); return new Vector3(Mathf.Sign(p.x) * 0.002f, 0.003f, 0.0045f) * b; }
                return Vector3.zero;
            }
            float h = p.y - q.c.y;
            if (q.kind == Fp.Brow)
            {
                float inn = Mathf.Clamp((q.c.x - p.x) * es / 0.018f, -1, 1);   // 1 = đầu mày phía mũi
                return f == Face.Up ? new Vector3(0, 0.0105f, -0.0020f) : f == Face.Focus ? new Vector3(-es * 0.0020f, -0.0020f - 0.0068f * inn, 0.0012f) : f == Face.Worry ? new Vector3(0, 0.0025f + 0.0080f * inn, 0) : f == Face.Grin ? new Vector3(0, 0.0040f, -0.0008f) : Vector3.zero;
            }
            if (q.kind == Fp.Lash) return new Vector3(0, f == Face.Blink ? -0.0150f : f == Face.Up ? 0.0022f : f == Face.Focus ? -0.0038f + 0.0016f * (p.x - q.c.x) * es / 0.018f : f == Face.Worry ? -0.0016f : f == Face.Grin ? -0.0030f : f == Face.Smile ? -0.0010f : 0, f == Face.Blink ? 0.0010f : 0);
            if (f == Face.LookL || f == Face.LookR) { if (q.kind != Fp.Iris) return Vector3.zero; float d = f == Face.LookL ? -1 : 1; return new Vector3(d * 0.0062f, 0, d * es > 0 ? -0.0030f : 0.0006f); }
            switch (f)
            {   // lòng trắng và lòng đen co giãn theo mí
                case Face.Blink: return new Vector3(0, -h * 0.94f - 0.0030f, -0.0060f);
                case Face.Up: return q.kind == Fp.Eye ? new Vector3(0, h * 0.14f + 0.0006f, 0) : Vector3.zero;
                case Face.Focus: return new Vector3(0, h > 0 ? -h * 0.34f : -h * 0.10f, 0);
                case Face.Grin: return new Vector3(0, h > 0 ? -h * 0.22f : -h * 0.42f, 0);
                case Face.Smile: return new Vector3(0, h > 0 ? 0 : -h * 0.26f, 0);
                case Face.Worry: return new Vector3(0, h > 0 ? -h * 0.14f : 0, 0);
            }
            return Vector3.zero;
        }

        /// Gắn mười nét mặt vào lưới. rest = vị trí đỉnh trước khi phóng đầu.
        static void AddFaces(Mesh m, List<Vector3> rest, int from, bool fem)
        {
            var nr = m.normals; foreach (var q in parts) if (q.kind == Fp.Mouth || q.kind == Fp.Teeth) for (int i = q.from; i < q.to; i++) nr[i] = new Vector3(0, -0.15f, 1).normalized; m.normals = nr;
            for (int f = 0; f <= (int)Face.LookR; f++)
            {
                var d = new Vector3[m.vertexCount]; foreach (var q in parts) for (int i = q.from; i < q.to; i++) { var at = rest[i - from]; var mv = Move((Face)f, q, at, i - q.from, fem); if (mv != Vector3.zero) d[i] = OnHead(at + mv, fem) - OnHead(at, fem); }
                m.AddBlendShapeFrame(((Face)f).ToString(), 100, d, null, null);
            }
        }
    }

    public partial class HumanRig
    {
        /// Nét mặt giữ nguyên cho ảnh chân dung: cười tươi, nhếch mép, tập trung, hào hứng.
        public static void Pose(SkinnedMeshRenderer r, params (Face f, float w)[] set) { for (int i = 0; i <= (int)Face.LookR; i++) r.SetBlendShapeWeight(i, 0); foreach (var (f, w) in set) r.SetBlendShapeWeight((int)f, w * 100); }
        public static void Portrait(SkinnedMeshRenderer r, int who)
        {
            switch (who % 5)
            {
                case 0: Pose(r, (Face.Smile, 1f), (Face.Grin, 0.35f), (Face.Up, 0.2f)); break;
                case 1: Pose(r, (Face.Grin, 0.85f), (Face.Up, 0.25f)); break;
                case 2: Pose(r, (Face.Focus, 0.5f), (Face.Smile, 0.9f)); break;
                case 3: Pose(r, (Face.Grin, 0.8f), (Face.Up, 0.45f)); break;
                default: Pose(r, (Face.Grin, 1f)); break;
            }
        }

        readonly float[] fw = new float[10], ft0 = new float[10]; float blinkAt = 1, blinkT = 9, gaze;
        /// Nét mặt theo tình huống: gồng lúc đập, tròn mắt lúc thủ, cười khi thắng, tiếc khi hỏng. Mắt liếc theo bóng.
        void Express(float dt)
        {
            if (!smr || smr.sharedMesh.blendShapeCount == 0) return; for (int i = 0; i < 10; i++) ft0[i] = 0; void S(Face f, float w) => ft0[(int)f] = Mathf.Max(ft0[(int)f], w); float t = moodT, slow = Mathf.Sin((Time.time + seed * 7) * 0.9f);
            switch (mood)
            {
                case Mood.Happy: if (t < 0.25f && !show) { S(Face.Up, 1); S(Face.Shout, 0.7f); } else if (gesture % 3 == 1 && t % 2.4f < 0.7f) { if (show) S(Face.Grin, 1); else S(Face.Shout, 0.9f); S(Face.Up, 0.8f); } else { S(Face.Grin, 0.92f + 0.08f * Mathf.Sin(t * 9)); S(Face.Up, 0.35f); } break;
                case Mood.Sad: if (t < 0.55f) { S(Face.Up, 1); S(Face.Shout, 0.75f); } else { S(Face.Worry, 1); S(Face.Frown, 1); if (t % 3.1f < 1.1f) S(Face.Blink, 0.85f); } break;
                case Mood.Argue: S(Face.Focus, 0.95f); if (talking) S(Face.Shout, 0.35f + 0.5f * Mathf.Abs(Mathf.Sin(t * 8.5f + seed))); else S(Face.Frown, 0.9f); break;
                case Mood.Idle: case Mood.Sit: S(Face.Smile, 0.85f + 0.15f * slow); S(Face.Up, show ? 0.30f : 0.15f); if (show && t % 5 > 2.6f && t % 5 < 4.2f) S(Face.Grin, 0.9f); break;
                default:
                    if (fallW > 0.2f) { S(Face.Shout, 0.9f); S(Face.Up, 0.8f); }
                    else if (swinging || post < 0.28f) { bool hit = shot == Shot.Smash; S(Face.Focus, hit ? 1 : 0.8f); if (hit) S(Face.Shout, 1); else if (swingT > swingTotal * 0.55f || post < 0.28f) S(Face.Shout, diveOn ? 0.9f : 0.35f); }
                    else if (lost < 1.5f) { S(Face.Worry, 0.9f); S(Face.Frown, 0.9f); if (lost < 0.4f) S(Face.Shout, 0.6f); }
                    else if (wear > 0.1f) { S(Face.Up, wear); S(Face.Shout, 0.35f * wear); }
                    else if (show) S(Face.Smile, 0.9f); else { S(Face.Focus, 0.45f); S(Face.Smile, 0.25f); }
                    break;
            }
            var to = Quaternion.Inverse(b[HB.Head].rotation) * (lookAt - b[HB.Head].position); gaze = Mathf.Lerp(gaze, to.z < 0 ? 0 : Mathf.Clamp(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg / 22, -1, 1), 1 - Mathf.Exp(-18 * dt)); ft0[(int)Face.LookL] = Mathf.Max(0, -gaze); ft0[(int)Face.LookR] = Mathf.Max(0, gaze);
            blinkT += dt; if ((blinkAt -= dt) < 0) { blinkAt = 1.8f + Mathf.Repeat(seed * 3.7f + Time.time * 1.3f, 3.2f); blinkT = 0; }
            float wink = blinkT < 0.15f ? Mathf.Sin(blinkT / 0.15f * Mathf.PI) : 0, k = dt <= 0 ? 1 : 1 - Mathf.Exp(-17 * dt);
            for (int i = 0; i < 10; i++) { float was = fw[i]; fw[i] = Mathf.Lerp(fw[i], ft0[i], k); float w = i == 0 ? Mathf.Max(wink, fw[0]) : fw[i]; if (i == 0 || Mathf.Abs(was - fw[i]) > 0.0005f) smr.SetBlendShapeWeight(i, w * 100); }
        }
    }
}
