using UnityEngine;
using HB = Pickle.View.HumanBuilder;

namespace Pickle.View
{
    public enum Mood { Ready, Idle, Happy, Sad, Sit }

    /// Hoạt hình hoàn toàn bằng công thức: bước chân khoá đất, tay IK theo vợt, thân xoay theo cú vung.
    public class HumanRig : MonoBehaviour
    {
        public Transform[] b;
        public SkinnedMeshRenderer smr;
        public float yaw;                 // độ, 0 = nhìn +Z
        public Vector2 pos, vel;
        public Vector3 lookAt;
        public Mood mood = Mood.Ready;
        public bool holdBall;
        public ServeStyle serve; public int ritual = 3; public float ritualT, dribble = -1;   // kiểu giao, trò khởi động, độ cao bóng khi đập nảy
        public bool glance = true; public float stride, arms; float beat; public int guard;   // ngoái nhìn bóng, độ chạy tới (0..1), phía sân đang phải giữ chân ngoài bếp
        float headY;
        public float seed, sitHeight = 0.42f;
        public Transform paddle;

        // cú vung
        Shot shot; bool swinging, back; Vector3 contact; float swingT, swingTotal, post = 9f;
        Vector3 hand, pdir, pface, lhand;  // toạ độ theo hướng người
        float jump, twist, crouch = 0.1f, leanX, leanZ, moodT;
        Vector2 lastVel;
        struct Foot { public Vector3 p, from, to; public float t, dur; public bool moving; public float yaw, yawFrom; }
        readonly Foot[] ft = new Foot[2];
        Vector3 ponyV, ponyP; bool init;

        public static HumanRig Create(string name, Look look, Transform parent, int paddleFace = -1, int paddleEdge = 0)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var r = g.AddComponent<HumanRig>();
            r.smr = HB.Build(look, g.transform, out r.b);
            r.seed = name.GetHashCode() % 97 * 0.37f;
            if (paddleFace >= 0) r.paddle = HB.Paddle(r.b[HB.HaR], paddleFace, paddleEdge).transform;
            return r;
        }

        public void Teleport() { init = false; }

        public void BeginSwing(Shot s, bool backhand, Vector3 at, float inSeconds)
        { swinging = true; shot = s; back = backhand; contact = at; swingT = 0; swingTotal = Mathf.Max(0.05f, inSeconds); post = 9; }
        public void Struck(Vector3 at) { swinging = false; contact = at; post = 0; }
        public void CancelSwing() { swinging = false; }
        public void UpdateContact(Vector3 at, float left) { contact = at; swingTotal = swingT + Mathf.Max(0.001f, left); }

        static Vector3 Hermite(Vector3 a, Vector3 m, Vector3 c, float t) => Vector3.Lerp(Vector3.Lerp(a, m, t), Vector3.Lerp(m, c, t), t);
        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }

        void LateUpdate() { if (mood != Mood.Sit) Tick(Time.deltaTime); }

        public void Tick(float dt)
        {
            dt = Mathf.Min(dt, 0.05f);
            var q = Quaternion.Euler(0, yaw, 0); var inv = Quaternion.Inverse(q);
            var root = new Vector3(pos.x, 0, pos.y);
            float H = transform.localScale.x;
            if (!init) { init = true; for (int i = 0; i < 2; i++) { ft[i] = default; ft[i].p = root + q * new Vector3(i == 0 ? -0.16f : 0.16f, 0, 0); ft[i].yaw = yaw; } hand = new Vector3(0.12f, 1.0f, 0.36f); pdir = new Vector3(-0.3f, 0.85f, 0.3f); pface = Vector3.forward; lhand = new Vector3(-0.12f, 1.05f, 0.36f); ponyP = root + Vector3.up * 1.4f; lastVel = vel; }
            float speed = vel.magnitude;
            moodT += dt;
            Feet(dt, q, root, speed);

            // --- thân
            var acc = (vel - lastVel) / Mathf.Max(dt, 0.001f); lastVel = vel;
            var la = inv * new Vector3(acc.x, 0, acc.y); var lv = inv * new Vector3(vel.x, 0, vel.y);
            float sm = 1 - Mathf.Exp(-9 * dt);
            float wantCrouch = mood == Mood.Ready ? Mathf.Lerp(0.13f + Mathf.Clamp01(speed / 5f) * 0.03f, 0.055f, stride) : mood == Mood.Sad ? 0.05f : 0.03f;
            Vector3 lc = inv * (contact - root);
            float swingK = swinging ? Ease(swingT / swingTotal) : Mathf.Clamp01(1 - post / 0.45f);
            if (swinging || post < 0.3f)
            {
                if (shot == Shot.Serve && serve == ServeStyle.Power) wantCrouch = swinging && swingT / swingTotal < 0.6f ? 0.22f : 0.02f;
                else if (shot == Shot.Smash || lc.y > 1.7f) wantCrouch = 0.0f;
                else if (lc.y < 0.75f) wantCrouch = Mathf.Lerp(0.18f, 0.40f, Mathf.InverseLerp(0.75f, 0.2f, lc.y));
            }
            crouch = Mathf.Lerp(crouch, wantCrouch, 1 - Mathf.Exp(-13 * dt));
            leanZ = Mathf.Lerp(leanZ, Mathf.Clamp(la.z * 0.7f + lv.z * 2.2f, -13, 17), sm);
            leanX = Mathf.Lerp(leanX, Mathf.Clamp(la.x * 0.6f + lv.x * 1.6f, -13, 13), sm);
            float breathe = Mathf.Sin(Time.time * 2.1f + seed);

            Pose(dt, lc, out var tHand, out var tDir, out var tFace, out var tL, out float tTwist);
            float follow = swinging || post < 0.2f ? 1 - Mathf.Exp(-38 * dt) : 1 - Mathf.Exp(-Mathf.Lerp(10, 22, arms) * dt);
            hand = Vector3.Lerp(hand, tHand, follow); pdir = Vector3.Slerp(pdir, tDir, follow).normalized; pface = Vector3.Slerp(pface, tFace, follow).normalized;
            lhand = Vector3.Lerp(lhand, tL, 1 - Mathf.Exp(-Mathf.Lerp(12, 22, arms) * dt)); twist = Mathf.Lerp(twist, tTwist, 1 - Mathf.Exp(-20 * dt));

            float hop = mood == Mood.Happy ? Mathf.Abs(Mathf.Sin(moodT * 7f)) * 0.10f : 0;
            var mid = (ft[0].p + ft[1].p) * 0.5f; mid.y = 0;
            var hipXZ = Vector3.Lerp(root, mid, 0.45f);
            float run = Mathf.Clamp01(speed / 4f);
            float hipY = (0.95f - crouch) * H + breathe * 0.004f + run * 0.018f * Mathf.Sin((ft[0].moving ? ft[0].t / ft[0].dur : ft[1].moving ? ft[1].t / ft[1].dur : 0) * Mathf.PI) + hop;
            // đập bóng: bật người khỏi mặt sân, chạm bóng ở đỉnh rồi rơi xuống
            float jh = shot == Shot.Smash ? Mathf.Clamp(lc.y - 1.85f, 0.14f, 0.50f) : 0;
            jump = shot != Shot.Smash ? 0 : swinging ? jh * Ease((swingT / swingTotal - 0.35f) / 0.65f) : post < 0.26f ? jh * (1 - post / 0.26f * (post / 0.26f)) : 0; hipY += jump;
            // với người về phía bóng
            var reach = Vector3.zero;
            if (swinging || post < 0.25f) { reach = new Vector3(Mathf.Clamp(lc.x * 0.16f, -0.16f, 0.16f), 0, Mathf.Clamp(lc.z * 0.12f, -0.03f, 0.12f)) * Mathf.Clamp01(swingK * 1.6f); }
            b[0].position = hipXZ + Vector3.up * hipY + q * (reach + new Vector3(0, 0, -crouch * 0.38f));
            float sideLean = -leanX - reach.x * 55f;
            float pitch = leanZ + crouch * 62f + reach.z * 50f + (mood == Mood.Sad ? 12 : 0) - (shot == Shot.Smash && swinging ? 26 * (1 - swingK) : 0) + (shot == Shot.Smash && !swinging && post < 0.45f ? 24 * Mathf.Sin(post / 0.45f * Mathf.PI) : 0);
            b[0].rotation = q * Quaternion.Euler(pitch * 0.35f, twist * 0.35f, sideLean * 0.4f);
            b[1].rotation = q * Quaternion.Euler(pitch * 0.62f, twist * 0.65f, sideLean * 0.7f);
            b[2].rotation = q * Quaternion.Euler(pitch * 0.85f + breathe * 0.5f, twist, sideLean);

            // --- đầu nhìn bóng
            var toBall = inv * (lookAt - b[4].position);
            float ha = Mathf.Atan2(toBall.x, toBall.z) * Mathf.Rad2Deg; if (Mathf.Abs(ha) > 140 && Mathf.Abs(headY) > 5) ha = Mathf.Abs(ha) * Mathf.Sign(headY);   // bóng ngay sau lưng: giữ nguyên bên đang ngoái
            float hy = headY = !glance && stride > 0.3f ? 0 : Mathf.Clamp(ha, -78, 78);
            float hp = Mathf.Clamp(-Mathf.Atan2(toBall.y, new Vector2(toBall.x, toBall.z).magnitude) * Mathf.Rad2Deg, -45, 38);
            if (mood == Mood.Sad) { hp = 28; hy = 0; } else if (mood == Mood.Happy) { hp = -10; hy = 0; }
            var headT = q * Quaternion.Euler(hp * 0.8f, hy, 0);
            b[3].rotation = Quaternion.Slerp(b[2].rotation, headT, 0.4f);
            b[4].rotation = Quaternion.Slerp(b[4].rotation, headT, 1 - Mathf.Exp(-14 * dt));

            // --- chân
            for (int i = 0; i < 2; i++)
            {
                int th = i == 0 ? HB.ThL : HB.ThR; float s = i == 0 ? -1 : 1;
                float k = ft[i].moving ? ft[i].t / ft[i].dur : 0;
                float pitchF = ft[i].moving ? Mathf.Lerp(28, -14, k) * Mathf.Clamp01(speed * 0.4f) : 0;
                var fq = Quaternion.Euler(0, ft[i].yaw + s * 9, 0);
                var ankle = ft[i].p + Vector3.up * (0.085f * H + Mathf.Max(0, pitchF) * 0.0016f + hop + jump * (i == 0 ? 1f : 1.35f));
                var knee = q * new Vector3(s * (0.16f + crouch * 0.9f), 0, 1f);
                Limb(b[th], b[th + 1], ankle, knee, 0.415f * H, 0.41f * H, true);
                b[th + 2].rotation = fq * Quaternion.Euler(pitchF + hop * 200 + jump * 95, 0, 0);
            }

            // --- tay
            var wHand = root + q * (hand * 1f);
            wHand.y = hand.y * 1f + hop;
            Limb(b[HB.UaR], b[HB.FaR], wHand, q * Vector3.Lerp(new Vector3(0.45f, -0.75f, -0.45f), new Vector3(0.08f, -0.2f, -1f), arms), 0.28f * H, 0.255f * H, false);
            b[HB.HaR].rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(q * pface, q * pdir), -(q * pdir));
            var wl = root + q * lhand; wl.y = lhand.y + hop;
            Limb(b[HB.UaL], b[HB.FaL], wl, q * Vector3.Lerp(new Vector3(-0.55f, -0.75f, -0.4f), new Vector3(-0.08f, -0.2f, -1f), arms), 0.28f * H, 0.255f * H, false);
            b[HB.HaL].rotation = b[HB.FaL].rotation * Quaternion.Euler(-12, 0, 0);
            Pony(dt);
        }

        /// Đích của tay theo hệ người (x phải, y lên, z trước).
        void Pose(float dt, Vector3 lc, out Vector3 h, out Vector3 d, out Vector3 f, out Vector3 l, out float tw)
        {
            float low = mood == Mood.Ready ? 0 : 1;
            h = new Vector3(0.13f, 1.08f - crouch * 0.75f, 0.40f); d = new Vector3(-0.42f, 0.82f, 0.36f).normalized; f = new Vector3(0.1f, 0.1f, 1f);
            l = new Vector3(-0.13f, 1.12f - crouch * 0.75f, 0.42f); tw = 0;
            float sp = vel.magnitude;
            if (arms > 0.01f && mood == Mood.Ready && !holdBall)
            {   // chạy: hai tay buông xuôi, đánh nhịp ngược với chân; chạy nhanh thì gập khuỷu và vung rộng hơn
                if (ft[0].moving) beat = -Mathf.Cos(Mathf.PI * Mathf.Clamp01(ft[0].t / ft[0].dur)); else if (ft[1].moving) beat = Mathf.Cos(Mathf.PI * Mathf.Clamp01(ft[1].t / ft[1].dur));
                float A = Mathf.Lerp(0.16f, 0.36f, Mathf.InverseLerp(1.2f, 4.2f, sp)), lift = Mathf.InverseLerp(2.5f, 4.8f, sp) * 0.05f, dn = crouch * 0.9f;
                Vector3 Swing(float side, float s) => new Vector3(side * (0.27f - 0.05f * Mathf.Max(0, s)), 0.84f - dn + lift + Mathf.Max(0, s) * A * 0.62f + Mathf.Max(0, -s) * A * 0.18f, 0.03f + s * A);
                h = Vector3.Lerp(h, Swing(1, beat), arms); l = Vector3.Lerp(l, Swing(-1, -beat), arms); d = Vector3.Slerp(d, new Vector3(0.10f, -0.62f + 0.45f * beat, 0.80f).normalized, arms); f = Vector3.Slerp(f, new Vector3(1, 0, 0.1f), arms);
            }
            if (mood == Mood.Idle || mood == Mood.Sad)
            {
                float w = Mathf.Sin(Time.time * 1.3f + seed) * 0.015f;
                h = new Vector3(0.27f, 0.84f + w, 0.10f); d = new Vector3(0.12f, -0.75f, 0.62f).normalized; f = new Vector3(1, 0, 0.1f); l = new Vector3(-0.27f, 0.83f - w, 0.09f);
            }
            else if (mood == Mood.Happy)
            {
                float w = Mathf.Sin(moodT * 7f) * 0.05f;
                h = new Vector3(0.26f, 1.86f + w, 0.14f); d = new Vector3(0.15f, 0.95f, 0.1f).normalized; l = new Vector3(-0.28f, 1.80f - w, 0.16f);
            }
            if (holdBall && !swinging) { l = new Vector3(0.16f, 0.86f, 0.40f); h = new Vector3(0.34f, 0.92f, 0.05f); d = new Vector3(0.3f, -0.5f, 0.7f).normalized; }
            var hold = serve == ServeStyle.Backhand ? new Vector3(-0.10f, 0.90f, 0.50f) : serve == ServeStyle.Drop ? new Vector3(0.12f, 1.02f, 0.46f) : new Vector3(0.16f, 0.86f, 0.40f);
            if (holdBall && !swinging)
            {
                l = hold;
                if (serve == ServeStyle.Backhand) { h = new Vector3(-0.02f, 0.92f, 0.30f); d = new Vector3(-0.75f, -0.1f, 0.45f).normalized; }
                else if (serve == ServeStyle.Power) { h = new Vector3(0.38f, 1.02f, -0.02f); d = new Vector3(0.25f, 0.6f, 0.45f).normalized; }
                if (dribble >= 0) l = new Vector3(0.10f, Mathf.Max(dribble, 0.60f) + 0.09f, 0.42f);
                else if (ritual == 1 && ritualT > 0.35f && ritualT < 1.45f) { h = new Vector3(0.24f, 1.04f, 0.38f); d = new Vector3(0.1f, 0.95f, 0.25f).normalized; float a = (ritualT - 0.35f) * 13f; f = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); }
                else if (ritual == 2 && ritualT > 0.35f && ritualT < 1.25f) { h = new Vector3(0.26f, 1.30f, 0.50f); d = new Vector3(-0.05f, 0.22f, 0.97f).normalized; f = Vector3.up; tw = -10; }
            }
            if (swinging) swingT += dt;
            post += dt;
            if (!swinging && post > 0.5f) return;

            // chọn dáng theo loại cú đánh
            Vector3 hb, db, hc, dc, hf, df; float t0, t1, t2; float side = back ? -1 : 1;
            bool over = shot == Shot.Smash || lc.y > 1.65f, soft = shot == Shot.Soft;
            if (shot == Shot.Serve)
            {
                dc = new Vector3(0.35f, -0.62f, 0.62f); hb = new Vector3(0.36f, 0.90f, -0.42f); db = new Vector3(0.2f, -0.45f, -0.85f);
                hf = new Vector3(0.02f, 1.50f, 0.50f); df = new Vector3(-0.35f, 0.85f, 0.3f); t0 = 38; t1 = 2; t2 = -30;
                switch (serve)
                {
                    case ServeStyle.Drop: dc = new Vector3(0.50f, -0.72f, 0.48f); hb = new Vector3(0.50f, 1.08f, -0.36f); db = new Vector3(0.35f, 0.55f, -0.75f); hf = new Vector3(-0.16f, 1.46f, 0.46f); df = new Vector3(-0.6f, 0.7f, 0.2f); t0 = 48; t1 = 6; t2 = -36; break;
                    case ServeStyle.Backhand: dc = new Vector3(-0.60f, -0.50f, 0.62f); hb = new Vector3(-0.32f, 0.84f, 0.06f); db = new Vector3(-0.65f, -0.1f, -0.70f); hf = new Vector3(0.46f, 1.42f, 0.46f); df = new Vector3(0.6f, 0.72f, 0.25f); t0 = -44; t1 = -8; t2 = 28; break;
                    case ServeStyle.Side: dc = new Vector3(0.86f, -0.28f, 0.42f); hb = new Vector3(0.62f, 0.96f, -0.28f); db = new Vector3(0.75f, 0.05f, -0.65f); hf = new Vector3(-0.26f, 1.24f, 0.44f); df = new Vector3(-0.85f, 0.35f, 0.3f); t0 = 54; t1 = 8; t2 = -46; break;
                    case ServeStyle.Power: dc = new Vector3(0.32f, -0.66f, 0.66f); hb = new Vector3(0.42f, 1.30f, -0.48f); db = new Vector3(0.15f, 0.70f, -0.70f); hf = new Vector3(-0.14f, 1.70f, 0.40f); df = new Vector3(-0.5f, 0.75f, -0.35f); t0 = 60; t1 = 0; t2 = -50; break;
                }
            }
            else if (over)
            {
                dc = new Vector3(0.12f, 0.92f, 0.36f); hb = new Vector3(0.34f, 1.70f, -0.30f); db = new Vector3(0.1f, -0.25f, -0.95f);
                hf = new Vector3(-0.24f, 0.86f, 0.48f); df = new Vector3(-0.35f, -0.75f, 0.55f); t0 = 58; t1 = 0; t2 = -52;
            }
            else
            {
                float dip = Mathf.InverseLerp(0.95f, 0.25f, lc.y);
                dc = new Vector3(0.86f * side, Mathf.Lerp(0.18f, -0.72f, dip), 0.40f);
                float a = soft ? 0.35f : shot == Shot.Lob ? 0.7f : 1f;
                hb = new Vector3(side * (back ? 0.30f : 0.46f), Mathf.Clamp(lc.y + (soft ? 0.05f : 0.10f), 0.55f, 1.35f), Mathf.Lerp(0.20f, -0.26f, a));
                db = new Vector3(0.62f * side, soft ? -0.1f : 0.35f, Mathf.Lerp(0.2f, -0.72f, a));
                hf = new Vector3(back ? 0.34f : -0.14f * a, Mathf.Min(1.55f, Mathf.Lerp(lc.y + 0.25f, shot == Shot.Lob ? 1.6f : 1.42f, a)), 0.50f);
                df = new Vector3((back ? 0.5f : -0.5f) * a + 0.3f * side * (1 - a), 0.72f, 0.45f);
                t0 = side * 44 * a; t1 = side * 4; t2 = -side * 30 * a;
            }
            dc.Normalize(); db.Normalize(); df.Normalize();
            hc = lc - dc * 0.30f;
            var fc = Vector3.ProjectOnPlane(new Vector3(0, soft || shot == Shot.Lob ? 0.45f : over ? -0.25f : 0.05f, 1), dc).normalized;
            if (swinging)
            {
                float u = swingT / swingTotal, pre = Mathf.Clamp01(u / 0.52f), go = Mathf.Clamp01((u - 0.52f) / 0.48f);
                if (u < 0.52f) { h = Vector3.Lerp(h, hb, Ease(pre)); d = Vector3.Slerp(d, db, Ease(pre)); tw = Mathf.Lerp(0, t0, Ease(pre)); f = Vector3.Slerp(f, fc, pre); }
                else { float g = go * go * (2 - go); var midp = Vector3.Lerp(hb, hc, 0.5f) + new Vector3(side * 0.10f, -0.05f, -0.04f); h = Hermite(hb, midp, hc, g); d = Vector3.Slerp(db, dc, g); tw = Mathf.Lerp(t0, t1, g); f = fc; }
            }
            else
            {
                float g = Mathf.Clamp01(post / 0.17f), rel = Ease((post - 0.22f) / 0.28f); g = 1 - (1 - g) * (1 - g);
                var hh = Vector3.Lerp(hc, hf, g); var dd = Vector3.Slerp(dc, df, g); float tt = Mathf.Lerp(t1, t2, g);
                h = Vector3.Lerp(hh, h, rel); d = Vector3.Slerp(dd, d, rel); tw = Mathf.Lerp(tt, tw, rel); f = Vector3.Slerp(fc, f, rel);
            }
            if (shot == Shot.Serve && swinging && swingT / swingTotal < (serve == ServeStyle.Drop ? 0.12f : 0.5f)) l = hold;
            else if (!back) l = Vector3.Lerp(l, over && swinging ? new Vector3(-0.22f, 1.72f, 0.34f) : new Vector3(-0.42f, 1.10f, 0.24f), 0.8f);
            else l = Vector3.Lerp(l, new Vector3(-0.36f, 1.02f, 0.05f), post < 0.3f ? 0.8f : 0.2f);
        }

        /// Bàn chân (cả mũi giày) không lấn vạch bếp khi vô-lê.
        Vector3 Guard(Vector3 p) { p.z = guard * Mathf.Max(guard * p.z, Court.Kitchen + 0.20f); return p; }
        void Feet(float dt, Quaternion q, Vector3 root, float speed)
        {
            float stance = mood == Mood.Ready ? Mathf.Lerp(0.205f, 0.10f, stride) : 0.115f;
            var v3 = new Vector3(vel.x, 0, vel.y);
            float dur = Mathf.Lerp(0.23f, 0.135f, speed / 4.5f), thr = 0.09f + speed * 0.035f;
            for (int i = 0; i < 2; i++)
            {
                if (!ft[i].moving) continue;
                ft[i].t += dt; float k = Mathf.Clamp01(ft[i].t / ft[i].dur);
                var home = root + q * new Vector3(i == 0 ? -stance : stance, 0, i == 0 ? 0.05f : -0.05f) + v3 * ft[i].dur * 0.75f;
                ft[i].to = Vector3.Lerp(ft[i].to, home, 0.35f);
                float e = Ease(k);
                ft[i].p = Vector3.Lerp(ft[i].from, ft[i].to, e) + Vector3.up * Mathf.Sin(k * Mathf.PI) * (0.045f + speed * 0.026f);
                ft[i].yaw = Mathf.LerpAngle(ft[i].yawFrom, yaw, e);
                if (guard != 0) { ft[i].p = Guard(ft[i].p); ft[i].to = Guard(ft[i].to); }
                if (k >= 1) { ft[i].moving = false; ft[i].p.y = 0; }
            }
            if (ft[0].moving || ft[1].moving) return;
            float worst = 0; int w = -1;
            for (int i = 0; i < 2; i++)
            {
                var home = root + q * new Vector3(i == 0 ? -stance : stance, 0, i == 0 ? 0.05f : -0.05f);
                float err = (ft[i].p - home).magnitude + Mathf.Abs(Mathf.DeltaAngle(ft[i].yaw, yaw)) * 0.004f;
                if (err > worst) { worst = err; w = i; }
            }
            if (worst < thr) return;
            ft[w].moving = true; ft[w].t = 0; ft[w].dur = dur; ft[w].from = ft[w].p; ft[w].yawFrom = ft[w].yaw;
            ft[w].to = root + q * new Vector3(w == 0 ? -stance : stance, 0, 0) + v3 * dur * 0.75f;
        }

        /// IK hai khúc; trục -Y của xương chỉ về khớp kế tiếp.
        static void Limb(Transform up, Transform lo, Vector3 target, Vector3 pole, float l1, float l2, bool leg)
        {
            var o = up.position; var d = target - o; float L = Mathf.Clamp(d.magnitude, 0.08f, (l1 + l2) * 0.9985f);
            var n = d.sqrMagnitude > 1e-8f ? d.normalized : Vector3.down;
            float ca = Mathf.Clamp((l1 * l1 + L * L - l2 * l2) / (2 * l1 * L), -1, 1);
            var side = Vector3.ProjectOnPlane(pole, n).normalized;
            var j = o + n * (l1 * ca) + side * (l1 * Mathf.Sqrt(1 - ca * ca));
            var end = o + n * L; var z = leg ? side : -side;
            Vector3 d1 = (j - o).normalized, d2 = (end - j).normalized;
            up.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(z, d1), -d1);
            lo.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(z, d2), -d2);
        }

        void Pony(float dt)
        {
            var anchor = b[HB.Po1].position; var rest = anchor + b[HB.Head].rotation * new Vector3(0, -0.23f, -0.06f);
            ponyV += ((rest - ponyP) * 95f - ponyV * 8f + Vector3.down * 2f) * dt; ponyP += ponyV * dt;
            var d = Vector3.ClampMagnitude(ponyP - anchor, 0.27f).normalized;
            var fw = b[HB.Head].rotation * Vector3.forward;
            b[HB.Po1].rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(fw, d), -d);
            b[HB.Po2].rotation = Quaternion.Slerp(b[HB.Po1].rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(fw, Vector3.down), Vector3.up), 0.35f);
        }

        /// Tư thế ngồi/đứng tĩnh cho khán giả, sau đó nướng thành mesh thường cho nhẹ máy.
        public GameObject Bake(bool sit, int variant, Transform parent, Vector3 at, float yawDeg)
        {
            var q = Quaternion.identity; float H = transform.localScale.x, hy = sit ? sitHeight + 0.09f : 0.93f * H;
            b[0].position = new Vector3(0, hy, 0); float lean = sit ? 12 + variant % 3 * 5 : 2;
            b[0].rotation = Quaternion.Euler(lean * 0.3f, 0, 0); b[1].rotation = Quaternion.Euler(lean * 0.7f, 0, 0); b[2].rotation = Quaternion.Euler(lean, 0, 0);
            b[4].rotation = Quaternion.Euler(4, (variant * 37 % 50) - 25, 0);
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1 : 1; int th = i == 0 ? HB.ThL : HB.ThR;
                var foot = sit ? new Vector3(s * 0.15f, 0.085f, 0.40f + (variant + i) % 2 * 0.08f) : new Vector3(s * 0.12f, 0.085f, i * 0.06f);
                Limb(b[th], b[th + 1], foot, new Vector3(s * 0.25f, 0.4f, 1), 0.415f * H, 0.41f * H, true); b[th + 2].rotation = q;
            }
            Vector3 hl, hr;
            if (sit) { hl = new Vector3(-0.15f, hy + 0.12f, 0.36f); hr = new Vector3(0.15f, hy + 0.12f, 0.36f); if (variant % 3 == 0) { hl = new Vector3(-0.04f, hy + 0.42f, 0.32f); hr = new Vector3(0.04f, hy + 0.42f, 0.32f); } }
            else { hl = new Vector3(-0.24f, 0.86f, 0.05f); hr = new Vector3(0.24f, 0.86f, 0.05f); if (variant % 3 == 1) { hl = new Vector3(-0.05f, 1.18f, 0.28f); hr = new Vector3(0.05f, 1.18f, 0.28f); } if (variant % 3 == 2) hr = new Vector3(0.36f, 1.72f, 0.18f); }
            Limb(b[HB.UaL], b[HB.FaL], hl, new Vector3(-0.6f, -0.6f, -0.4f), 0.28f * H, 0.255f * H, false); Limb(b[HB.UaR], b[HB.FaR], hr, new Vector3(0.6f, -0.6f, -0.4f), 0.28f * H, 0.255f * H, false);
            var m = new Mesh { name = "crowd" }; smr.BakeMesh(m, true);
            var go = new GameObject("fan", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false); go.transform.localPosition = at; go.transform.localRotation = Quaternion.Euler(0, yawDeg, 0); go.transform.localScale = Vector3.one * H;
            go.GetComponent<MeshFilter>().sharedMesh = m; go.GetComponent<MeshRenderer>().sharedMaterial = smr.sharedMaterial;
            return go;
        }
    }
}
