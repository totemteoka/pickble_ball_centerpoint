using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    public enum BallMark : byte { None, Bounce, Net }

    public struct BallSample
    {
        public Vector3 pos, vel;
        public byte bounces;   // số lần nảy tính cả mẫu này
        public BallMark mark;
        public byte walls;     // padel: số lần đã chạm kính hoặc lưới thép
        public bool fence;     // lần chạm gần nhất là lưới thép
    }

    /// Vật lý bóng: trọng lực + cản gió + nảy + chạm lưới. Mỗi cú đánh tính sẵn cả đường bay,
    /// nên AI, vòng báo điểm rơi và bóng thật luôn khớp nhau tuyệt đối.
    public static class BallPath
    {
        public const float Dt = 1f / 120f;
        const float G = 9.81f; static float Drag => Court.padel ? 0.020f : 0.034f; static float BounceY => Court.padel ? 0.74f : 0.68f; static float BounceXZ => Court.padel ? 0.78f : 0.80f;

        static void Step(ref Vector3 p, ref Vector3 v)
        {
            v += (Vector3.down * G - v * (Drag * v.magnitude)) * Dt;
            p += v * Dt;
        }

        public static void Compute(Vector3 p, Vector3 v, List<BallSample> path, float maxTime = 5f, Vector3 wind = default, float bounce = 1f)
        {
            path.Clear();
            path.Add(new BallSample { pos = p, vel = v });
            int bounces = 0, walls = 0; bool fence = false; int n = Mathf.CeilToInt(maxTime / Dt);
            for (int i = 0; i < n; i++)
            {
                var prev = p;
                Step(ref p, ref v); if (v.y != 0) v += wind * Dt;   // bóng lăn sát đất thì gió không đẩy nữa
                var mark = BallMark.None;
                if (prev.z * p.z <= 0f && prev.z != 0f && Mathf.Abs(prev.z - p.z) > 1e-6f)
                {
                    float k = prev.z / (prev.z - p.z);
                    var c = Vector3.Lerp(prev, p, k);
                    float top = Court.NetHeight(c.x);
                    if (Mathf.Abs(c.x) < Court.PostX && c.y < top + Court.BallR)
                    {
                        mark = BallMark.Net;
                        if (c.y > top - 0.01f)
                        {   // sượt mép lưới: vẫn qua nhưng chậm lại
                            v = new Vector3(v.x * 0.6f, Mathf.Abs(v.y) * 0.3f + 0.9f, v.z * 0.45f);
                        }
                        else
                        {
                            p = new Vector3(c.x, c.y, Mathf.Sign(prev.z) * 0.05f);
                            v = new Vector3(v.x * 0.15f, v.y * 0.2f, -v.z * 0.07f);
                        }
                    }
                }
                if (Court.padel && Padel.Hit(prev, ref p, ref v, ref fence)) walls++;
                if (p.y < Court.BallR && v.y < 0f)
                {
                    p.y = Court.BallR;
                    v = new Vector3(v.x * BounceXZ, -v.y * BounceY * bounce, v.z * BounceXZ);
                    if (v.y < 0.35f) v.y = 0f;
                    bounces++;
                    mark = BallMark.Bounce;
                }
                path.Add(new BallSample { pos = p, vel = v, bounces = (byte)Mathf.Min(bounces, 200), mark = mark, walls = (byte)Mathf.Min(walls, 200), fence = fence });
            }
        }

        /// Vận tốc đầu để bóng tới đích đúng sau T giây (có tính cản gió).
        public static Vector3 Solve(Vector3 from, Vector3 to, float T)
        {
            int n = Mathf.Max(6, Mathf.RoundToInt(T / Dt));
            float tt = n * Dt;
            var v0 = (to - from) / tt + Vector3.up * (0.5f * G * tt);
            for (int it = 0; it < 7; it++)
            {
                Vector3 p = from, v = v0;
                for (int i = 0; i < n; i++) Step(ref p, ref v);
                var err = to - p;
                v0 += err / tt;
                if (err.sqrMagnitude < 1e-5f) break;
            }
            return v0;
        }

        /// Khoảng hở phía trên lưới; dương là qua được.
        public static float NetClearance(Vector3 p, Vector3 v)
        {
            for (int i = 0; i < 600; i++)
            {
                var prev = p;
                Step(ref p, ref v);
                if (prev.z * p.z <= 0f)
                {
                    var c = Vector3.Lerp(prev, p, prev.z / (prev.z - p.z));
                    return c.y - Court.NetHeight(c.x) - Court.BallR;
                }
                if (p.y < -1f) return -1f;
            }
            return -1f;
        }

        /// Cú đánh nhanh nhất có thể (không nhanh hơn speed) mà vẫn qua lưới.
        public static Vector3 SolveOverNet(Vector3 from, Vector3 to, float speed, float margin, float maxTop = 3.6f, float push = 0)
        {
            var flat = new Vector2(to.x - from.x, to.z - from.z).magnitude;
            float T = Mathf.Max(0.18f, flat / speed);
            var v = Solve(from, to, T);
            // điểm rơi sát ngay sau lưới thì phải câu bóng rất cao mới tới: đẩy ra xa lưới một chút
            if (from.z * to.z < 0 && Mathf.Abs(to.z) < 0.9f) { to.z = Mathf.Sign(to.z) * 0.9f; v = Solve(from, to, T); }
            // đánh xa mà quá chậm thì bóng thành pháo hoa: đánh nhanh lên cho vừa trần
            for (int i = 0; i < 30 && v.y > 0 && from.y + v.y * v.y / (2 * G) > maxTop; i++) { T *= 0.95f; v = Solve(from, to, T); }
            // đánh hỏng, điểm rơi nằm bên sân mình: không bao giờ qua lưới, đừng cố nâng bóng
            if (from.z * to.z >= 0) return v;
            for (int i = 0; i < 40 && NetClearance(from, v) < margin; i++)
            {
                T *= 1.07f; var w = Solve(from, to, T);
                if (from.y + w.y * w.y / (2 * G) > maxTop) break;   // không vọt quá trần, thà rúc lưới
                v = w;
            }
            // đẩy bóng là là: còn hở nhiều phía trên lưới thì đánh thẳng hơn, tới tốc độ push
            for (int i = 0; i < 20 && push > 0 && flat / (T * 0.94f) < push; i++)
            {
                var w = Solve(from, to, T * 0.94f); if (NetClearance(from, w) < margin) break;
                T *= 0.94f; v = w;
            }
            return v;
        }
    }
}
