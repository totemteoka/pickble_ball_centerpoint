using UnityEngine;

namespace Pickle.View
{
    /// Động tác toàn thân: điệu ăn mừng riêng, nghiêng vai theo cú đánh, bay người cứu bóng.
    public partial class HumanRig
    {
        /// Từ số này trở lên là điệu ăn mừng riêng (gesture = Cheers + số điệu).
        public const int Cheers = 10, CheerCount = 8;
        public bool Volley, Diving;       // đặt trước khi gọi BeginSwing
        bool punch, diveOn, aElbow; float diveT = 9, diveK, diveHand, diveUp, tiltS, aCrouch, aSway, aPitch, aRoll, aLift, aSpin, aHead; readonly Vector3[] aFoot = new Vector3[2];

        static float Hump(float t, float a, float b) => t <= a || t >= b ? 0 : Mathf.Sin((t - a) / (b - a) * Mathf.PI);
        static float Arc(float t, float a, float b) { float u = (t - a) / (b - a); return u <= 0 || u >= 1 ? 0 : 4 * u * (1 - u); }

        /// Vai bên vợt hạ xuống khi lấy đà rồi nhấc lên lúc với tới bóng.
        void ShoulderTilt(float dt)
        {
            float want = 0; if (shot != Shot.Serve && mood == Mood.Ready && (swinging || post < 0.35f))
            {
                float s = back ? -1 : 1, u = swinging ? swingT / swingTotal : 1; bool over = shot == Shot.Smash; float amp = over ? 17 : punch ? 3 : shot == Shot.Soft ? 4 : 8;
                want = over ? (u < 0.5f ? -amp : amp) : s * (u < 0.55f ? -amp : amp * 0.7f);
            }
            tiltS = Mathf.Lerp(tiltS, want, 1 - Mathf.Exp(-(swinging ? 16 : 8) * dt));
        }

        /// Bay người: cả thân đổ về phía bóng quanh mũi chân, chống tay rồi bật dậy.
        void DiveNow(Vector3 root, Quaternion q, out Vector3 at, out Quaternion rot)
        {
            at = root; rot = Quaternion.identity; diveHand = diveUp = 0; if (!diveOn) return;
            var to = Quaternion.Inverse(q) * (contact - root); to.y = 0; to = to.sqrMagnitude < 0.04f ? Vector3.forward : to.normalized; float u = swinging ? Mathf.Clamp01(swingT / swingTotal) : 1, k = swinging ? Ease(u * 1.05f) : 1 - Ease((post - 0.34f) / 0.55f);
            if (!swinging && post > 0.95f) { diveOn = false; return; }
            float ang = swinging ? 60 * k : 60 * k + 12 * Hump(post, 0, 0.6f); rot = Quaternion.AngleAxis(ang, q * new Vector3(to.z, 0, -to.x)); diveHand = swinging ? 1 : 1 - Ease((post - 0.1f) / 0.4f); diveUp = swinging ? 0.09f * k + 0.08f * Hump(u, 0.35f, 1.6f) : 0.09f * k + 0.04f * Hump(post, 0, 0.35f);
        }

        /// Phần thân của điệu ăn mừng: nhún, lắc, nhảy, xoay, nhấc chân.
        void Act(float dt)
        {
            aCrouch = aSway = aPitch = aRoll = aHead = 0; aFoot[0] = aFoot[1] = Vector3.zero; aElbow = false; float t = moodT; if (mood != Mood.Happy || gesture < Cheers) { aLift = Mathf.MoveTowards(aLift, 0, dt * 2); aSpin = 0; return; }
            aLift = aSpin = 0; float beat8 = t * 7.4f, s = Mathf.Sin(beat8);
            switch (gesture - Cheers)
            {
                case 0: { float p = Mathf.Repeat(t, 0.62f) / 0.62f, on = t < 1.9f ? 1 : 0; aCrouch = 0.10f * Hump(p, 0, 0.55f) * on; aPitch = 13 * on; aFoot[1] = new Vector3(0, 0.26f, 0.20f) * (Hump(p, 0.30f, 0.98f) * on); break; }          // giật nắm đấm, co gối
                case 1: { float c = Mathf.Repeat(t, 2.6f); aCrouch = 0.20f * Hump(c, 0, 0.36f) + 0.16f * Hump(c, 0.92f, 1.25f); aLift = 0.42f * Arc(c, 0.30f, 0.96f); aSpin = 360 * Ease((c - 0.30f) / 0.62f) % 360; float a = Arc(c, 0.32f, 0.92f); aFoot[0] = new Vector3(0, 0.12f, -0.12f) * a; aFoot[1] = new Vector3(0, 0.20f, -0.22f) * a; break; }   // nhảy xoay một vòng
                case 2: { float w = Mathf.Sin(t * 3.0f); aRoll = 15 * w; aSway = 2.2f * w; aPitch = 9; aCrouch = 0.05f; aSpin = 26 * Mathf.Sin(t * 1.5f); aFoot[0] = Vector3.up * (0.13f * Mathf.Max(0, s)); aFoot[1] = Vector3.up * (0.13f * Mathf.Max(0, -s)); break; }   // máy bay lượn
                case 3: aSway = 2.4f * Mathf.Sin(t * 3.4f); aRoll = -5 * Mathf.Sin(t * 3.4f); aHead = -6; aElbow = true; aCrouch = 0.02f + 0.02f * Mathf.Abs(s); break;                                                  // thả tim
                case 4: { float b = Hump(t, 0.25f, 1.45f) + 0.6f * Hump(t, 1.75f, 2.6f); aPitch = 52 * b; aHead = 26 * b + 1; aFoot[0] = new Vector3(0, 0, 0.10f) * Mathf.Clamp01(t * 4); break; }                                         // cúi chào
                case 5: { aSway = 3.4f * Mathf.Sin(beat8 * 0.5f); aRoll = 6 * Mathf.Sin(beat8 * 0.5f); aCrouch = 0.05f + 0.05f * Mathf.Abs(s); aFoot[0] = new Vector3(0, 0.12f, 0.05f) * Mathf.Max(0, Mathf.Sin(beat8 * 0.5f)); aFoot[1] = new Vector3(0, 0.12f, 0.05f) * Mathf.Max(0, -Mathf.Sin(beat8 * 0.5f)); aSpin = 360 * Ease((Mathf.Repeat(t, 3.4f) - 2.5f) / 0.8f) % 360; break; }   // nhảy theo nhạc
                case 6: { aElbow = true; float g = Mathf.Repeat(t, 2.4f) < 1.2f ? 1 : -1; aRoll = 4 * g; aSway = 1.4f * g; aCrouch = 0.03f + 0.03f * Hump(Mathf.Repeat(t, 1.2f), 0, 0.35f); aPitch = -4; break; }                                 // khoe cơ bắp
                default: aPitch = -9 - 5 * s; aHead = 12 + 11 * s; aSway = 1.6f * Mathf.Sin(beat8 * 0.5f); aCrouch = 0.05f + 0.025f * s; aFoot[1] = new Vector3(0.03f, 0.05f * Mathf.Max(0, s), 0.12f); break;                              // đàn ghi-ta bằng vợt
            }
        }

        /// Phần tay của điệu ăn mừng.
        void Cheer(int g, float t, ref Vector3 h, ref Vector3 d, ref Vector3 f, ref Vector3 l, ref float tw, ref float th)
        {
            float beat8 = t * 7.4f, s = Mathf.Sin(beat8); Vector3 low = new Vector3(0.28f, 0.88f, 0.10f), lowD = new Vector3(0.14f, -0.5f, 0.85f).normalized, side = new Vector3(1, 0, 0.1f);
            switch (g)
            {
                case 0: { float p = Mathf.Repeat(t, 0.62f) / 0.62f, k = t < 1.9f ? Hump(p, 0.05f, 0.75f) : 0; h = low + new Vector3(0.03f, 0.10f, -0.04f); d = lowD; f = side; l = Vector3.Lerp(new Vector3(-0.22f, 1.06f, 0.20f), new Vector3(-0.17f, 1.50f, 0.36f), k); tw = 14 * k; th = 6 * k; break; }
                case 1: { float c = Mathf.Repeat(t, 2.6f), up = Ease((c - 0.26f) / 0.24f) * (1 - Ease((c - 2.1f) / 0.4f)); h = Vector3.Lerp(new Vector3(0.30f, 0.92f, -0.12f), new Vector3(0.24f, 1.88f, 0.10f), up); d = Vector3.Slerp(lowD, new Vector3(0.12f, 0.98f, 0.08f).normalized, up); l = Vector3.Lerp(new Vector3(-0.30f, 0.92f, -0.12f), new Vector3(-0.24f, 1.86f, 0.10f), up); break; }
                case 2: h = new Vector3(0.66f, 1.36f, 0.04f); d = new Vector3(0.98f, 0.05f, 0.1f).normalized; f = Vector3.up; l = new Vector3(-0.66f, 1.36f, 0.04f); break;
                case 3: { float a = 0.02f * Mathf.Abs(s); h = new Vector3(0.10f, 1.86f + a, 0.10f); d = new Vector3(-0.55f, 0.80f, 0.05f).normalized; l = new Vector3(-0.07f, 1.88f + a, 0.10f); break; }
                case 4: { float b = Mathf.Clamp01(Hump(t, 0.20f, 1.55f) * 1.6f); h = Vector3.Lerp(low, new Vector3(-0.02f, 1.06f - 0.16f * b, 0.34f), b); d = Vector3.Slerp(lowD, new Vector3(-0.92f, 0.1f, 0.2f).normalized, b); f = b > 0.5f ? Vector3.forward : side; l = Vector3.Lerp(new Vector3(-0.26f, 0.88f, 0.08f), new Vector3(-0.50f, 1.22f, -0.10f), b); break; }
                case 5: { float a = Mathf.Sin(beat8 * 0.5f); h = new Vector3(0.27f + 0.08f * a, 1.24f + 0.26f * a, 0.26f); d = new Vector3(0.2f, 0.95f, 0.15f).normalized; l = new Vector3(-0.27f + 0.08f * a, 1.24f - 0.26f * a, 0.26f); tw = 14 * a; th = -10 * a; break; }
                case 6: { bool two = Mathf.Repeat(t, 2.4f) < 1.2f; float a = 0.03f * Hump(Mathf.Repeat(t, 1.2f), 0.1f, 0.6f); if (Mathf.Repeat(t, 1.2f) < 0.13f && t > 0.5f) { h = new Vector3(0.36f, 1.26f, 0.32f); d = new Vector3(-0.6f, 0.8f, 0.2f).normalized; l = new Vector3(-0.36f, 1.26f, 0.32f); } else if (two) { h = new Vector3(0.40f, 1.66f - a, 0.03f); d = new Vector3(-0.45f, 0.88f, 0.05f).normalized; l = new Vector3(-0.37f, 1.64f - a, 0.03f); } else { h = new Vector3(0.12f, 1.03f + a, 0.30f); d = new Vector3(-0.90f, 0.35f, 0.2f).normalized; l = new Vector3(0.06f, 1.02f + a, 0.33f); tw = 24; } break; }
                default: h = new Vector3(0.10f, 1.04f, 0.29f); d = new Vector3(-0.90f, 0.42f, 0.16f).normalized; f = Vector3.forward; l = new Vector3(-0.03f, 1.10f + 0.10f * Mathf.Sin(beat8 * 2), 0.36f); tw = -12; break;
            }
        }
    }
}
