using UnityEngine;
using HB = Pickle.View.HumanBuilder;

namespace Pickle.View
{
    /// Lao người cứu bóng: phóng ra, ngã sấp, trượt trên sân, chống tay nhổm lên, bò bốn chân, quỳ một gối rồi mới đứng.
    /// Mỗi nhịp là một khung mẫu trong hệ quay về phía bóng (x phải, y lên, z ra trước); giữa các khung thì nội suy cong.
    public partial class HumanRig
    {
        /// Giây nằm sân tính từ lúc chạm bóng tới lúc chạy lại được; kỹ năng bay người thì dậy nhanh hơn.
        public float rise = 1;
        float fallT = 9, fallW, fallZ; Vector3 fallDir = Vector3.forward; Quaternion fallQ = Quaternion.identity;
        const float FallEnd = 1.25f;
        // âm: lúc còn đang vung (−1 bắt đầu, 0 chạm bóng); dương: giây sau khi chạm bóng
        static readonly float[] Ft = { -1f, -0.45f, 0f, 0.13f, 0.36f, 0.56f, 0.74f, 0.92f, 1.10f, 1.25f };
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static readonly Vector3[]
            Fhip = { V(0, .90f, 0), V(0, .68f, 0), V(0, .36f, 0), V(0, .16f, .02f), V(0, .125f, .05f), V(0, .25f, .02f), V(0, .50f, -.02f), V(0, .52f, -.02f), V(0, .74f, 0), V(0, .88f, 0) },
            Fbend = { V(10, 14, 5), V(48, 56, 12), V(76, 70, 4), V(90, 82, 8), V(92, 80, 16), V(72, 48, 6), V(84, 80, 42), V(26, 32, 10), V(22, 28, 8), V(10, 12, 5) },        // hông, ngực, đầu: độ gập về phía trước
            FfootL = { V(-.12f, .085f, -.05f), V(-.12f, .10f, -.42f), V(-.11f, .32f, -.76f), V(-.12f, .13f, -.79f), V(-.14f, .09f, -.79f), V(-.17f, .09f, -.66f), V(-.12f, .09f, -.42f), V(-.13f, .085f, .27f), V(-.13f, .085f, .22f), V(-.13f, .085f, .08f) },
            FfootR = { V(.12f, .085f, -.05f), V(.13f, .24f, -.55f), V(.12f, .48f, -.72f), V(.13f, .30f, -.76f), V(.15f, .09f, -.78f), V(.18f, .09f, -.64f), V(.13f, .09f, -.42f), V(.12f, .15f, -.40f), V(.12f, .13f, -.24f), V(.13f, .085f, -.10f) },
            Ftoe = { V(0, 0, 0), V(45, 80, .3f), V(118, 135, .5f), V(140, 150, .7f), V(152, 152, .8f), V(135, 135, .8f), V(140, 140, .1f), V(0, 95, 0), V(0, 62, 0), V(0, 12, 0) },        // mũi chân trái, phải, độ xoè gối
            FhandR = { V(.24f, 1f, .3f), V(.24f, .7f, .7f), V(.18f, .32f, .96f), V(.20f, .09f, 1.0f), V(.24f, .055f, .98f), V(.27f, .055f, .52f), V(.24f, .055f, .50f), V(.25f, .64f, .36f), V(.21f, .86f, .36f), V(.13f, 1f, .38f) },
            FhandL = { V(-.2f, 1f, .3f), V(-.30f, .64f, .56f), V(-.32f, .30f, .66f), V(-.30f, .06f, .62f), V(-.31f, .05f, .50f), V(-.26f, .05f, .44f), V(-.23f, .05f, .48f), V(-.13f, .60f, .33f), V(-.14f, .72f, .32f), V(-.15f, 1f, .38f) },
            Fbat = { V(0, .4f, 1), V(0, .3f, 1), V(.05f, .15f, 1), V(.08f, .06f, 1), V(.10f, .05f, 1), V(.05f, .03f, 1), V(-.05f, .03f, 1), V(.05f, .35f, .9f), V(-.15f, .6f, .7f), V(-.4f, .8f, .4f) };

        static Vector3 Key(Vector3[] p, float x)
        {
            int n = Ft.Length, i = 0; while (i < n - 2 && x > Ft[i + 1]) i++; float w = Ft[i + 1] - Ft[i], u = Mathf.Clamp01((x - Ft[i]) / w), u2 = u * u, u3 = u2 * u;
            Vector3 M(int k) => k <= 0 || k >= n - 1 ? Vector3.zero : (p[k + 1] - p[k - 1]) / (Ft[k + 1] - Ft[k - 1]);
            return p[i] * (2 * u3 - 3 * u2 + 1) + M(i) * (w * (u3 - 2 * u2 + u)) + p[i + 1] * (3 * u2 - 2 * u3) + M(i + 1) * (w * (u3 - u2));
        }

        /// Đồng hồ của cú ngã: chạy theo cú vung, chạm bóng rồi thì chạy hết tới lúc đứng dậy dù có chuyện gì.
        void FallClock(float dt, Vector3 root)
        {
            if (diveOn && swinging)
            {
                fallT = Mathf.Clamp01(swingT / swingTotal) - 1; var to = contact - root; to.y = 0; if (to.sqrMagnitude > 0.04f) { fallDir = to.normalized; fallQ = Quaternion.LookRotation(fallDir); fallZ = Mathf.Clamp(to.magnitude - 1.05f, -0.10f, 0.30f); }
            }
            else if (fallT < 0) fallT = Mathf.Min(0, fallT + dt / 0.2f); else if (fallT < FallEnd) fallT += dt * rise; if (!swinging && fallT >= FallEnd) diveOn = false;
            fallW = fallT < 0 ? Ease((fallT + 0.88f) / 0.60f) : 1 - Ease((fallT - 0.98f) / 0.27f); if (fallT >= FallEnd) fallW = 0;
        }

        /// Đè dáng ngã lên thân và chân của dáng đứng.
        void FallBody(Vector3 root, float H)
        {
            if (fallW <= 0) return; float w = fallW, t = fallT; var o = root + fallDir * (fallZ * (1 - Ease(t / 0.36f))); Vector3 At(Vector3 p) => o + fallQ * p * H;
            var hip = Key(Fhip, t); var bend = Key(Fbend, t); float high = Mathf.InverseLerp(0.45f, 1.10f, contact.y) * Hump(t, -1, 0.26f); hip.y += 0.24f * high; bend -= new Vector3(16, 14, 0) * high; float wave = Hump(t, 0.52f, 0.96f) * 5;
            b[0].position = Vector3.Lerp(b[0].position, At(hip), w); b[0].rotation = Quaternion.Slerp(b[0].rotation, fallQ * Quaternion.Euler(bend.x, 0, wave), w);
            b[1].rotation = Quaternion.Slerp(b[1].rotation, fallQ * Quaternion.Euler((bend.x + bend.y) * 0.5f, 0, 0), w); b[2].rotation = Quaternion.Slerp(b[2].rotation, fallQ * Quaternion.Euler(bend.y, 0, -wave), w);
            var head = Quaternion.Slerp(b[4].rotation, fallQ * Quaternion.Euler(bend.z, 0, 0), w); b[3].rotation = Quaternion.Slerp(b[2].rotation, head, 0.4f); b[4].rotation = head;
            var toe = Key(Ftoe, t); for (int i = 0; i < 2; i++)
            {
                var p = Key(i == 0 ? FfootL : FfootR, t); p.y = Mathf.Max(0.085f, p.y); if (i == 0) p += new Vector3(-0.06f, 0.07f, 0) * Hump(t, 0.76f, 0.92f); int ft = i == 0 ? HB.FtL : HB.FtR;   // co chân trái bước lên thành thế quỳ
                ank[i] = Vector3.Lerp(ank[i], At(p), w); b[ft].rotation = Quaternion.Slerp(b[ft].rotation, fallQ * Quaternion.Euler(i == 0 ? toe.x : toe.y, (i == 0 ? -8 : 8), 0), w);
            }
        }
        Vector3 FallKnee(Vector3 pole, float s) { if (fallW <= 0) return pole; float k = Key(Ftoe, fallT).z; return Vector3.Slerp(pole.normalized, fallQ * new Vector3(s * (0.10f + k * 1.4f), 0, 1 - 0.7f * k).normalized, fallW); }

        /// Tay phải: lúc phóng ra thì vươn thẳng về phía bóng, sát lúc chạm mới theo đúng cú đánh, chạm xong hạ ngay xuống sân; tay trái chống đỡ người.
        float OwnArm => fallT < 0 ? 1 - Ease((fallT + 0.34f) / 0.30f) : Ease(fallT / 0.11f);
        void FallHand(Vector3 root, float H, bool right, ref Vector3 p) { if (fallW <= 0) return; float w = right ? fallW * OwnArm : fallW; var k = Key(right ? FhandR : FhandL, fallT); k.y = Mathf.Max(0.045f, k.y); p = Vector3.Lerp(p, root + fallDir * (fallZ * (1 - Ease(fallT / 0.36f))) + fallQ * k * H, w); }
        Vector3 FallElbow(Vector3 pole, float s) => fallW <= 0 ? pole : Vector3.Slerp(pole.normalized, fallQ * new Vector3(s * 0.80f, 0.35f, -0.50f), fallW);
        void FallPalm()
        {
            if (fallW <= 0) return; float w = fallW * OwnArm, low = 1 - Ease((fallT - 0.76f) / 0.14f);
            var d = fallQ * Key(Fbat, fallT).normalized; var f = Vector3.Slerp(fallQ * new Vector3(-1, 0, 0.1f), Vector3.down, low); b[HB.HaR].rotation = Quaternion.Slerp(b[HB.HaR].rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(f, d), -d), w);
            b[HB.HaL].rotation = Quaternion.Slerp(b[HB.HaL].rotation, Quaternion.LookRotation(fallQ * Vector3.right, fallQ * new Vector3(0, 0.12f, -1)), fallW * low * Ease((fallT + 0.2f) / 0.3f));
        }
    }
}
