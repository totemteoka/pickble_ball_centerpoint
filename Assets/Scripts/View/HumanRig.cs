using UnityEngine;
using HB = Pickle.View.HumanBuilder;

namespace Pickle.View
{
    public enum Mood { Ready, Idle, Happy, Sad, Sit, Argue }

    /// Hoạt hình hoàn toàn bằng công thức: bước chân khoá đất, tay IK theo vợt, thân xoay theo cú vung.
    public partial class HumanRig : MonoBehaviour
    {
        public Transform[] b;
        public SkinnedMeshRenderer smr;
        public float yaw;                 // độ, 0 = nhìn +Z
        public Vector2 pos, vel;
        public Vector3 lookAt;
        public Mood mood = Mood.Ready;
        public bool holdBall; public float carry;   // carry: 1 = thõng tay cầm bóng, 0 = đưa bóng lên trước người
        public Transform inHand;         // bóng đang nằm trong tay, dán theo tay sau khi tính dáng
        public Vector3 Palm => b[HB.HaL].position + Vector3.Lerp(Vector3.down, b[HB.HaL].rotation * Vector3.down, carry) * 0.10f;
        public ServeStyle serve; public int ritual = 3; public float ritualT, dribble = -1;   // kiểu giao, trò khởi động, độ cao bóng khi đập nảy
        public bool glance = true; public float stride, arms; float beat; public int guard;   // ngoái nhìn bóng, độ chạy tới (0..1), phía sân đang phải giữ chân ngoài bếp
        float headY;
        public bool talking, pointing; public Vector3 spot;   // cãi nhau: đang nói, đang chỉ chỗ bóng rơi
        public float five; public Vector3 fiveAt;   // đập tay với đồng đội
        float twoHand, flare = 1, flareV, lastHipY, lastTw; Vector3 skA, skV;
        public float fem;                 // 0 = dáng nam, 1 = dáng nữ: chân khép, hông đưa, tay sát người, bước gọn
        public float seed, sitHeight = 0.42f;
        public Transform paddle; public bool show;   // show: đứng trong cửa hàng, giơ vợt lên cho thấy mặt vợt
        static readonly Vector3 Inward = new Vector3(-1, 0, 0.1f);   // tay buông thì lòng bàn tay úp vào người

        // cú vung
        Shot shot; bool swinging, back; Vector3 contact; float swingT, swingTotal, post = 9f;
        Vector3 hand, pdir, pface, lhand;  // toạ độ theo hướng người
        float jump, twist, crouch = 0.1f, leanX, leanZ, moodT;
        Vector2 lastVel; float legs, legsV; bool backing; int lunge = -1; bool lunged; float lungeW, lungeAmt; Vector3 lungeAt;   // hông và chân lệch khỏi hướng ngực bao nhiêu độ để bước xuôi theo đường chạy
        struct Foot { public Vector3 p, from, to; public float t, dur, h, yaw, yawFrom, pitch, pitchFrom; public bool moving; }
        readonly Foot[] ft = new Foot[2]; public bool Lifted(int i) => ft[i].moving;
        Vector3 ponyV, ponyP; bool init;
        public int gesture;               // kiểu ăn mừng / thất vọng
        float along, side, sinceLift = 9, cycle = 0.6f, duty = 0.6f, brace, sway, drop, loco, splitT = 9, hipTwist, step; int lastFoot, lastLunge; Mood lastMood;
        Vector3 reachS, poleR = new Vector3(0.45f, -0.75f, -0.45f), poleL = new Vector3(-0.55f, -0.75f, -0.4f); Quaternion headQ = Quaternion.identity;
        /// Nhún tách chân đón bóng, gọi ngay trước lúc đối thủ chạm bóng.
        public void SplitStep() { if (splitT > 0.45f && !swinging && post > 0.4f && mood == Mood.Ready && vel.magnitude < 1.8f) splitT = 0; }

        public static HumanRig Create(string name, Look look, Transform parent, int paddleFace = -1, int paddleEdge = 0)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var r = g.AddComponent<HumanRig>();
            r.smr = HB.Build(look, g.transform, out r.b);
            r.fem = look.skirt ? 1 : 0; if (look.skirt) r.smr.quality = SkinQuality.Bone4;
            r.seed = name.GetHashCode() % 97 * 0.37f;
            if (paddleFace >= 0) r.paddle = HB.Paddle(r.b[HB.HaR], paddleFace, paddleEdge, look.art).transform;
            return r;
        }

        public void Teleport() { init = false; }
        GameObject medal;
        /// Đeo huy chương lên cổ: 0 đồng, 1 bạc, 2 vàng.
        public void Medal(int m)
        {
            if (medal) return; var k = new MeshKit(); float z = fem > 0.5f ? 0.125f : 0.138f; var o = HumanBuilder.Bind[HumanBuilder.Chest]; Vector3 V(float x, float y, float q) => new Vector3(x, y, q) - o;
            for (int s = -1; s <= 1; s += 2) { k.color = MeshKit.Hex(s < 0 ? 0x2F6FC0 : 0xE5484D); k.Tube(new[] { V(0, 1.488f, -0.080f), V(0.064f * s, 1.482f, -0.042f), V(0.082f * s, 1.458f, 0.022f), V(0.064f * s, 1.415f, z - 0.034f), V(0.034f * s, 1.350f, z - 0.004f), V(0, 1.268f, z + 0.006f) }, _ => 0.0085f, 6); }
            var c = MeshKit.Hex(new[] { 0xC57A3E, 0xD5DCE4, 0xFFC93A }[m]); k.color = c; k.Ellipsoid(V(0, 1.225f, z + 0.010f), new Vector3(0.052f, 0.052f, 0.010f), 22, 10); k.color = Color32.Lerp(c, new Color32(255, 255, 255, 255), 0.45f); k.Ellipsoid(V(0, 1.225f, z + 0.017f), new Vector3(0.032f, 0.032f, 0.007f), 5, 6);
            medal = k.Spawn("medal", Mats.Surf("medal", 0.62f, 0.25f, 0), b[HumanBuilder.Chest]);
        }

        public void BeginSwing(Shot s, bool backhand, Vector3 at, float inSeconds)
        { swinging = true; stab = false; lost = 9; punch = (Volley || block) && s != Shot.Smash && s != Shot.Serve; diveOn = Diving; shot = s; back = backhand; contact = at; swingT = 0; swingTotal = Mathf.Max(0.05f, inSeconds); post = 9; splitT = 9; sH = hand; sD = pdir; sF = pface; sL = lhand; sTw = twist; sHip = hipTwist; }
        public void Struck(Vector3 at) { swinging = false; stab = false; contact = at; post = 0; if (block) jolt = 1; }
        /// Đối thủ sắp đập: hạ thấp người, vợt chắn trước bụng. wary do Game đặt, wear là giá trị đã làm mượt.
        public bool wary, block; bool stab; float wear, jolt, lost = 9;
        /// Bóng đập quá tầm: vẫn bước và với vợt theo đường bóng, hụt thì thu người, ngoái nhìn bóng rồi thả lỏng.
        public void Stab(Vector3 at, float inSeconds) { if (swinging || fallW > 0) return; Volley = true; Diving = false; block = false; BeginSwing(Shot.Drive, (Quaternion.Euler(0, -yaw, 0) * (at - new Vector3(pos.x, 0, pos.y))).x < -0.05f, at, inSeconds); stab = true; }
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
            if (!init) { init = true; skA = skV = Vector3.zero; flare = 1; flareV = twoHand = 0; for (int i = 0; i < 2; i++) { ft[i] = default; ft[i].p = root + q * new Vector3(i == 0 ? -0.16f : 0.16f, 0, 0); ft[i].yaw = yaw; } hand = new Vector3(0.12f, 1.0f, 0.36f); pdir = new Vector3(-0.3f, 0.85f, 0.3f); pface = Vector3.forward; lhand = new Vector3(-0.12f, 1.05f, 0.36f); ponyP = root + Vector3.up * 1.4f; lastVel = vel; legs = legsV = 0; lunge = -1; lungeW = 0; sinceLift = 9; headQ = q; accS = Vector3.zero; drop = sway = loco = along = beat = step = brace = 0; splitT = 9; diveOn = false; fallT = 9; fallW = 0; aLift = aSpin = tiltS = 0; }
            float speed = vel.magnitude;
            if (mood != lastMood) { lastMood = mood; moodT = 0; } moodT += dt; splitT += dt; lost += dt; jolt = Mathf.MoveTowards(jolt, 0, dt * 3.2f); wear = Mathf.MoveTowards(wear, wary && !swinging && mood == Mood.Ready ? 1 : 0, dt * (wary ? 7 : 4));
            if (stab && swinging && swingT >= swingTotal) { swinging = stab = false; post = 0; lost = 0; }
            brace = Mathf.MoveTowards(brace, mood == Mood.Ready && shot != Shot.Serve && (swinging || post < 0.60f) ? 1 : 0, dt * (swinging ? 9 : 3));   // đánh bóng thì dạng chân trụ vững
            step = Mathf.Lerp(step, StepIn(), 1 - Mathf.Exp(-14 * dt));
            {   // bóng ở xa bên cạnh: chân phía bóng bước hẳn ra đỡ người, không đổ thân sang
                bool flat = shot != Shot.Smash && shot != Shot.Serve && contact.y < 1.65f * H; float left = Mathf.Max(0, swingTotal - swingT); var at = root + new Vector3(vel.x, 0, vel.y) * (Mathf.Min(left, 0.25f) * 0.6f); var c = inv * (contact - at);
                if (swinging && flat)
                {
                    if (lunge < 0 && left < 0.36f && Mathf.Abs(c.x) > 0.40f) { lunge = c.x > 0 ? 1 : 0; lunged = false; }
                    if (lunge >= 0 && c.x * (lunge == 1 ? 1 : -1) < 0.12f) lunge = -1;   // bóng đổi bên: thôi bước với
                    if (lunge >= 0) { float s = lunge == 1 ? 1 : -1, d = c.x * s; lungeAmt = Mathf.InverseLerp(0.32f, 0.75f, d); lungeAt = at + q * new Vector3(s * Mathf.Clamp(d - 0.20f, 0.40f - 0.05f * fem, 0.72f - 0.12f * fem), 0, Mathf.Clamp(c.z - 0.25f, -0.08f, 0.24f)); lungeAt.y = 0; }
                }
                else if (!flat || post > 0.32f) lunge = -1;
                lungeW = Mathf.Lerp(lungeW, lunge >= 0 ? lungeAmt : 0, 1 - Mathf.Exp(-(lunge >= 0 ? 13 : 8) * dt));
            }
            {   // ngực vẫn nhìn bóng, hông và chân xoay theo hướng chạy; lùi thì xoay hông theo chiều ngược lại
                var m = inv * new Vector3(vel.x, 0, vel.y); float ang = Mathf.Atan2(m.x, m.z) * Mathf.Rad2Deg; if (speed > 0.8f) backing = Mathf.Abs(ang) > (backing ? 100 : 122); else if (speed < 0.3f) backing = false;
                if (backing) ang = Mathf.DeltaAngle(180, ang); float w = Mathf.InverseLerp(1.1f, 2.3f, speed) * (swinging ? 0.6f : 1); float lim = Mathf.Lerp(20, backing ? 40 : 58, Mathf.InverseLerp(2.9f, 3.9f, speed)); if (stride > 0.3f) lim = 58; float turn = Mathf.Clamp(ang, -lim, lim) * w; if (lunge >= 0) turn = (lunge == 1 ? 24 : -24) * lungeAmt;
                legs = Mathf.SmoothDamp(legs, turn, ref legsV, 0.10f, 520, Mathf.Max(dt, 0.0001f)); if (dt <= 0) legsV = 0;
            }
            var ql = Quaternion.Euler(0, yaw + legs, 0);
            Feet(dt, ql, root, speed);
            float split = splitT > 0.08f && splitT < 0.28f ? 0.055f * Mathf.Sin((splitT - 0.08f) / 0.20f * Mathf.PI) : 0;

            // --- thân
            var acc = (vel - lastVel) / Mathf.Max(dt, 0.001f); lastVel = vel; if (dt > 0) accS = Vector3.Lerp(accS, Vector3.ClampMagnitude(new Vector3(acc.x, 0, acc.y), 14), 1 - Mathf.Exp(-25 * dt));
            var la = inv * new Vector3(acc.x, 0, acc.y); var lv = inv * new Vector3(vel.x, 0, vel.y);
            float sm = 1 - Mathf.Exp(-7 * dt);
            float wantCrouch = mood == Mood.Ready ? Mathf.Lerp(0.13f - 0.045f * fem + Mathf.Clamp01(speed / 5f) * 0.02f, Mathf.Lerp(0.045f, 0.075f, Mathf.InverseLerp(1.8f, 4.2f, speed)), Mathf.Max(Mathf.Max(stride, arms), along * 0.75f)) : mood == Mood.Sad ? 0.05f : 0.03f;
            wantCrouch = Mathf.Lerp(wantCrouch, 0.035f, carry);
            if (mood == Mood.Ready && splitT < 0.45f) wantCrouch += splitT < 0.08f || splitT > 0.26f ? 0.06f : -0.03f;
            Act(dt); if (mood == Mood.Happy) wantCrouch += aCrouch; if (mood == Mood.Happy && gesture == 0) wantCrouch = 0.02f + 0.10f * (1 - Mathf.Abs(Mathf.Sin(moodT * 7f)));
            Vector3 lc = inv * (contact - root);
            float swingK = swinging ? Ease(swingT / swingTotal) : Mathf.Clamp01(1 - post / 0.45f);
            if (shot == Shot.Serve) { if (swinging ? swingT < swingTotal * 0.62f : false) wantCrouch = serve == ServeStyle.Power ? 0.20f : 0.16f; else if (swinging || post < 0.55f) wantCrouch = 0.045f; }   // chùng gối lấy đà rồi duỗi chân đẩy lên
            else
            if (swinging || post < 0.3f)
            {
                if (shot == Shot.Smash || lc.y > 1.7f) wantCrouch = 0.0f;
                else if (lc.y < 0.75f) wantCrouch = Mathf.Lerp(0.18f, 0.40f, Mathf.InverseLerp(0.75f, 0.2f, lc.y));
            }
            wantCrouch += 0.07f * wear + 0.05f * Mathf.Sin(Mathf.Clamp01(jolt) * Mathf.PI) + (lost < 1.6f && lost > 0.3f ? -0.05f : 0);
            FallClock(dt, root); diveK = fallW; if (diveK > 0) { lunge = -1; wantCrouch = Mathf.Lerp(wantCrouch, 0.10f, diveK); } lungeW *= 1 - diveK; if (lunge >= 0) wantCrouch = Mathf.Max(wantCrouch, 0.12f + 0.10f * lungeAmt);
            crouch = Mathf.Lerp(crouch, wantCrouch, 1 - Mathf.Exp(-13 * dt));
            leanZ = Mathf.Lerp(leanZ, Mathf.Clamp(la.z * 0.35f + lv.z * (2.2f - 0.6f * fem), -3, 14), sm);
            leanX = Mathf.Lerp(leanX, Mathf.Clamp(la.x * 0.25f + lv.x * 0.9f, -6, 6), sm);
            float breathe = Mathf.Sin(Time.time * 2.1f + seed), still = Mathf.Clamp01(1 - speed / 0.8f) * (mood == Mood.Ready ? 1 : 0.6f);

            Pose(dt, lc, out var tHand, out var tDir, out var tFace, out var tL, out float tTwist, out float tHip);
            bool serving = shot == Shot.Serve && (swinging || post < ServeEnd); float follow = serving ? 1 - Mathf.Exp(-90 * dt) : swinging || post < 0.2f ? 1 - Mathf.Exp(-38 * dt) : 1 - Mathf.Exp(-Mathf.Lerp(10, 22, arms) * dt);
            hand = Vector3.Lerp(hand, tHand, follow); pdir = Vector3.Slerp(pdir, tDir, follow).normalized; pface = Vector3.Slerp(pface, tFace, follow).normalized;
            if (five > 0) tL = Vector3.Lerp(tL, inv * (fiveAt - root), five); lhand = Vector3.Lerp(lhand, tL, 1 - Mathf.Exp(-Mathf.Max(Mathf.Lerp(12, 22, arms), Mathf.Max(serving ? 45 : 38 * twoHand, 24 * five)) * dt)); float tf = 1 - Mathf.Exp(-(serving ? 60 : 22) * dt); twist = Mathf.Lerp(twist, tTwist, tf); hipTwist = Mathf.Lerp(hipTwist, tHip, tf);

            float hop = (mood == Mood.Happy && gesture == 0 ? Mathf.Abs(Mathf.Sin(moodT * 7f)) * (0.10f - 0.03f * fem) : 0) + split;
            var mid = (ft[0].p + ft[1].p) * 0.5f; mid.y = 0;
            // dồn trọng tâm lên chân trụ; lúc chờ thì đảo nhẹ từ chân này sang chân kia
            float wantSway = loco > 0.3f ? (ft[0].moving && !ft[1].moving ? 1 : ft[1].moving && !ft[0].moving ? -1 : 0) : Mathf.Sin(Time.time * (mood == Mood.Ready ? 2.6f : 0.9f) + seed) * (0.5f + 0.75f * fem) * still + (mood == Mood.Idle ? 1.5f * fem : 0) + aSway;
            sway = Mathf.Lerp(sway, wantSway, 1 - Mathf.Exp(-(loco > 0.3f ? 15 : 7) * dt));
            // hai chân bắt chéo nhịp với hai tay: đo thẳng từ vị trí bàn chân nên luôn khớp
            float span = Mathf.Max(0.42f, speed * cycle * 0.42f), wantBeat = Mathf.Clamp((Quaternion.Inverse(ql) * (ft[0].p - ft[1].p)).z / span, -1, 1) * loco;
            beat = Mathf.Lerp(beat, wantBeat, 1 - Mathf.Exp(-22 * dt));
            var hipXZ = Vector3.Lerp(root, mid, Mathf.Lerp(0.45f, Mathf.Lerp(0.16f, 0.38f, side), loco)); hipXZ = Vector3.Lerp(hipXZ, root, diveK);
            if (lungeW > 0.01f)
            {   // dồn trọng tâm sang chân vừa bước ra
                int k = lunge >= 0 ? lunge : lastLunge; lastLunge = k; var w = ft[k].p * 0.62f + ft[1 - k].p * 0.38f; w.y = 0; hipXZ = Vector3.Lerp(hipXZ, root + Vector3.ClampMagnitude(w - root, 0.34f), lungeW);
            }
            float run = Mathf.InverseLerp(1.8f, 4.2f, speed), air = (1 - duty) * cycle - cycle * 0.5f, peak = air > 0 ? air * 0.5f : (1 - duty) * cycle * 0.5f;
            float bob = Mathf.Cos((Mathf.Min(sinceLift, cycle * 0.5f) - peak) / (cycle * 0.5f) * 6.28318f) * Mathf.Lerp(0.017f - 0.005f * fem, 0.036f - 0.012f * fem, Mathf.Max(run, side * 0.6f)) * loco;
            float hipY = (0.95f - crouch) * H + breathe * 0.004f + bob + Mathf.Sin(Time.time * 5.2f + seed * 2) * 0.008f * still + hop;
            // đập bóng: bật người khỏi mặt sân, chạm bóng ở đỉnh rồi rơi xuống
            float jh = shot == Shot.Smash ? Mathf.Clamp(lc.y - 2.12f * H, 0.08f, 0.45f) : 0;
            jump = shot != Shot.Smash ? 0 : swinging ? jh * Ease((swingT / swingTotal - 0.35f) / 0.65f) : post < 0.26f ? jh * (1 - post / 0.26f * (post / 0.26f)) : 0; hipY += jump;
            // với người về phía bóng, dồn trọng lượng từ chân sau ra chân trước
            var reach = Vector3.zero;
            if (swinging || post < 0.30f)
            {
                float u = swinging ? swingT / swingTotal : 1, load = swinging ? (u < 0.5f ? -0.06f * Ease(u * 2) : Mathf.Lerp(-0.06f, 0.07f, Ease(u * 2 - 1))) : 0.07f;
                reach = new Vector3(Mathf.Clamp(lc.x * 0.16f, -0.16f, 0.16f), 0, Mathf.Clamp(lc.z * 0.12f, -0.03f, 0.12f)) * Mathf.Clamp01(swingK * 1.6f) + Vector3.forward * (shot == Shot.Soft ? load * 0.4f : load);
            }
            reach.z -= 0.09f * jolt * (1 - loco);   // chặn cú đập: bị dội lùi người một nhịp
            if (serving) reach = new Vector3(0.015f, 0, serveLoad);
            reachS = Vector3.Lerp(reachS, reach, 1 - Mathf.Exp(-(swinging || serving ? 30 : 11) * dt)); reach = reachS * (1 - diveK);
            float sideLean = -leanX * 0.5f * (1 - 0.7f * lungeW) * (1 - diveK) - reach.x * Mathf.Lerp(26f, 16f, lungeW), arch = shot != Shot.Smash ? 0 : swinging ? -24 * Mathf.Sin(Mathf.Clamp01(swingT / swingTotal) * Mathf.PI) : post < 0.55f ? 26 * Mathf.Sin(Mathf.Sqrt(post / 0.55f) * Mathf.PI) : 0; arch += aPitch; ShoulderTilt(dt);
            float pitch = leanZ + crouch * 62f + reach.z * 50f + (mood == Mood.Argue && talking ? 9 + 3 * Mathf.Sin(moodT * 9f) : mood == Mood.Sad && gesture != 1 ? 12 : mood == Mood.Ready ? ((13 - 7 * fem) * (1 - Mathf.Max(stride, along * 0.6f)) + 5 * (1 - fem) * Mathf.Max(stride, along * 0.6f)) * (1 - carry) + 3 * (1 - fem) * carry * loco : 0) + arch - 7 * jolt + (lost > 0.35f && lost < 1.7f && mood == Mood.Ready ? 7 : 0) * Mathf.Clamp01((lost - 0.35f) * 4), gy = beat * (Mathf.Lerp(3.5f, 8, run) + 4f * fem), roll = sway * (0.5f + 3.6f * fem) * (1 - brace);
            b[0].rotation = q * Quaternion.Euler(pitch * 0.35f, hipTwist + gy + legs * (0.60f + 0.12f * fem), sideLean * 0.4f + roll + aRoll * 0.4f);
            var pelvis = hipXZ + q * (reach + new Vector3(sway * (0.016f + 0.026f * fem), 0, -crouch * 0.38f)); pelvis.y = hipY;
            // bàn chân: gót nhấc dần khi người đã vượt qua, lăn quanh mũi chân
            float low = 0;
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1 : 1, tp;
                var fw = Quaternion.Euler(0, ft[i].yaw + s * Mathf.Lerp(15, 3, Mathf.Max(stride, along)) * (1 - 0.8f * fem), 0);
                if (ft[i].moving)
                {
                    float k = ft[i].t / ft[i].dur, up = Mathf.Lerp(18, 62 - 8 * fem, run) * stride + 10 * (1 - stride);
                    tp = k < 0.35f ? Mathf.Lerp(ft[i].pitchFrom, up, Ease(k / 0.35f)) : Mathf.Lerp(up, Mathf.Lerp(4, Mathf.Lerp(-16, -6, run), stride), Ease((k - 0.35f) / 0.5f));
                    ft[i].pitch = tp;
                }
                else
                {
                    float d = Vector3.Dot(pelvis - ft[i].p, fw * Vector3.forward); tp = Mathf.Clamp01((d - 0.10f) / 0.42f) * 48 + (mood == Mood.Ready ? 5 * still : 0);
                    if (i == 1 && !back && !punch && loco < 0.3f && shot != Shot.Serve && post < 0.55f && !swinging) tp = Mathf.Max(tp, (26 + 6 * fem) * Mathf.Sin(Mathf.Clamp01(post / 0.55f) * Mathf.PI));   // gót sau nhấc theo hông
                    if (fem > 0.5f && i == 0 && mood == Mood.Idle) tp = Mathf.Max(tp, 16);
                    ft[i].pitch = Mathf.Lerp(ft[i].pitch, tp, 1 - Mathf.Exp(-24 * dt));
                }
                float a = ft[i].pitch + hop * 180 + jump * 95; float piv = a >= 0 ? 0.13f : -0.05f;
                ank[i] = ft[i].p + Vector3.up * (hop + jump * (i == 0 ? 1f : 1.35f)) + fw * new Vector3(0, 0, piv * H) + fw * Quaternion.Euler(a, 0, 0) * new Vector3(0, 0.085f, -piv) * H;
                b[i == 0 ? HB.ThL + 2 : HB.ThR + 2].rotation = fw * Quaternion.Euler(a, 0, 0);
                if (jump > 0.01f) { float kick = Mathf.Clamp01(jump / 0.30f); ank[i] += q * (i == 1 ? new Vector3(0, 0.11f, -0.26f) : new Vector3(0, 0.02f, 0.10f)) * kick; b[i == 0 ? HB.ThL + 2 : HB.ThR + 2].rotation = fw * Quaternion.Euler(a + (i == 1 ? 38 : 6) * kick, 0, 0); }   // bật lên thì đá chân sau, chân trước đón đất
                if (aFoot[i].sqrMagnitude > 1e-6f) { ank[i] += q * aFoot[i]; b[i == 0 ? HB.ThL + 2 : HB.ThR + 2].rotation = fw * Quaternion.Euler(a + aFoot[i].y * 90, 0, 0); if (aFoot[i].y > 0.03f) continue; }
                if (diveK > 0) continue;
                // chân trụ không với tới thì hạ hông, không để bàn chân hụt khỏi sân
                if (ft[i].moving && ft[i].t < ft[i].dur * 0.8f) continue;
                var j = pelvis + b[0].rotation * new Vector3(s * 0.092f, -0.04f, 0) * H; float dx = new Vector2(j.x - ank[i].x, j.z - ank[i].z).magnitude, L = 0.808f * H;
                low = Mathf.Max(low, j.y - ank[i].y - Mathf.Sqrt(Mathf.Max(0.16f, L * L - dx * dx)));
            }
            drop = Mathf.Lerp(drop, Mathf.Min(low, 0.20f), 1 - Mathf.Exp(-30 * dt)); pelvis.y -= drop;
            b[0].position = pelvis;
            b[1].rotation = q * Quaternion.Euler(pitch * 0.62f, Mathf.Lerp(hipTwist, twist, 0.5f) - gy * 0.2f + legs * (0.42f - 0.08f * fem), sideLean * 0.7f + tiltS * 0.4f + aRoll * 0.7f);
            b[2].rotation = q * Quaternion.Euler(pitch * 0.85f + breathe * 0.5f, twist - gy * Mathf.Lerp(0.95f, 0.75f, fem) + legs * 0.26f * (1 - fem) * (1 - brace), sideLean - roll * 0.4f + tiltS + aRoll);

            // --- đầu nhìn bóng
            var toBall = inv * ((!swinging && post < 0.10f ? contact : lookAt) - b[4].position);
            float ha = Mathf.Atan2(toBall.x, toBall.z) * Mathf.Rad2Deg; if (Mathf.Abs(ha) > 140 && Mathf.Abs(headY) > 5) ha = Mathf.Abs(ha) * Mathf.Sign(headY);   // bóng ngay sau lưng: giữ nguyên bên đang ngoái
            float hy = headY = !glance && stride > 0.3f ? 0 : Mathf.Clamp(ha, -78, 78);
            float hp = Mathf.Clamp(-Mathf.Atan2(toBall.y, new Vector2(toBall.x, toBall.z).magnitude) * Mathf.Rad2Deg, -45, 38);
            if (mood == Mood.Sad) { hp = gesture == 1 ? -24 : 32; hy = Mathf.Sin(moodT * 3f) * 9 * (1 - loco); } else if (mood == Mood.Happy) { hp = gesture == 0 ? -10 : 4; hy = 0; }
            var headT = q * Quaternion.Euler(hp * 0.8f, hy, fem * (mood == Mood.Idle ? 8 : mood == Mood.Happy ? 6 * Mathf.Sin(moodT * 3.5f) : 0) + aRoll * 0.6f); if (aHead != 0) headT = q * Quaternion.Euler(aHead, hy, aRoll);
            headQ = Quaternion.Slerp(headQ, headT, 1 - Mathf.Exp(-15 * dt));
            b[3].rotation = Quaternion.Slerp(b[2].rotation, headQ, 0.4f); b[4].rotation = headQ;

            FallBody(root, H);
            // --- chân
            for (int i = 0; i < 2; i++)
            {
                int th = i == 0 ? HB.ThL : HB.ThR; float s = i == 0 ? -1 : 1; var fr = b[th + 2].rotation;
                Limb(b[th], b[th + 1], ank[i], FallKnee(ql * new Vector3(s * Mathf.Lerp(0.16f + crouch * 0.9f, 0.05f, Mathf.Max(stride, along)) * (1 - 0.8f * fem), 0, 1f), s), 0.415f * H, 0.41f * H, true);
                b[th + 2].rotation = fr;
            }

            // --- tay
            bool high = (swinging || post < 0.2f) && (shot == Shot.Smash || lc.y > 1.65f); float pk = 1 - Mathf.Exp(-14 * dt);
            poleR = Vector3.Slerp(poleR, aElbow ? new Vector3(1f, -0.25f, -0.35f) : high ? new Vector3(0.85f, 0.05f, -0.5f) : swinging && !back && shot != Shot.Serve ? new Vector3(0.12f, -0.90f, -0.42f) : Vector3.Lerp(new Vector3(0.45f - 0.27f * fem, -0.75f, -0.45f), new Vector3(0.18f - 0.10f * fem, -0.35f, -1f), arms), pk);
            poleL = Vector3.Slerp(poleL, aElbow ? new Vector3(-1f, -0.25f, -0.35f) : hipHand ? new Vector3(-1f, 0.1f, -0.5f) : twoHand > 0.02f ? new Vector3(-0.30f, -0.95f, -0.05f) : back && shot != Shot.Serve && (swinging || post < 0.45f) ? new Vector3(-0.32f, -0.45f, -0.85f) : Vector3.Lerp(new Vector3(-0.55f + 0.37f * fem, -0.75f, -0.4f), new Vector3(-0.18f + 0.10f * fem, -0.35f, -1f), arms), pk);
            // hai tay gắn với thân: ngực xoay, nhún, nghiêng tới đâu tay theo tới đó (trừ lúc vung vợt)
            float hug = holdBall && carry < 1 ? 0 : swinging ? 0 : Mathf.Clamp01((post - 0.3f) / 0.3f); var body = Quaternion.Euler(0, -gy * 1.15f * (1 - arms) * hug, 0);
            var shift = new Vector3((inv * (b[2].position - root)).x * 0.8f, (bob - drop * 0.8f), 0) * hug;
            var hr = body * hand + shift; var wHand = root + q * hr; wHand.y = hr.y + hop; FallHand(root, H, true, ref wHand);
            wHand = Clear(wHand, b[HB.UaR].position, q, 1);
            Limb(b[HB.UaR], b[HB.FaR], wHand, q * Elbow(ref elbR, inv * (wHand - b[HB.UaR].position), inv * FallElbow(q * poleR, 1), dt), 0.28f * H, 0.255f * H, false);
            b[HB.HaR].rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(q * pface, q * pdir), -(q * pdir));
            var hl = body * lhand + shift + new Vector3((inv * (b[2].position - root)).x * 0.9f, 0, 0) * ((1 - hug) * brace * (1 - twoHand)); var wl = root + q * hl; wl.y = hl.y + hop; FallHand(root, H, false, ref wl);
            wl = Clear(wl, b[HB.UaL].position, q, -1);
            Limb(b[HB.UaL], b[HB.FaL], wl, q * Elbow(ref elbL, inv * (wl - b[HB.UaL].position), inv * FallElbow(q * poleL, -1), dt), 0.28f * H, 0.255f * H, false);
            b[HB.HaL].rotation = b[HB.FaL].rotation * Quaternion.Euler(-4 - 24 * fem * (1 - (holdBall ? 1 : 0)), 0, -8 * fem);
            FallPalm(); Express(dt); Pony(dt); if (fem > 0.5f) { SkirtSwing(dt, inv, lv, la, speed); Drape(dt); } if (aLift != 0) b[0].position += Vector3.up * aLift; if (aSpin != 0) b[0].rotation = Quaternion.AngleAxis(aSpin, Vector3.up) * b[0].rotation; if (inHand) inHand.position = Palm;
        }

        /// Đích của tay theo hệ người (x phải, y lên, z trước).
        bool hipHand; readonly Vector3[] ank = new Vector3[2];
        void Pose(float dt, Vector3 lc, out Vector3 h, out Vector3 d, out Vector3 f, out Vector3 l, out float tw, out float th)
        {
            th = 0; hipHand = false; twoHand = 0;
            h = new Vector3(0.13f, 1.08f - crouch * 0.75f, 0.40f); d = new Vector3(-0.42f, 0.82f, 0.36f).normalized; f = new Vector3(0.1f, 0.1f, 1f);
            l = new Vector3(-0.13f, 1.12f - crouch * 0.75f, 0.42f); tw = 0;
            float sp = vel.magnitude;

            if (holdBall && carry > 0) { float w = Mathf.Sin(Time.time * 1.3f + seed) * 0.012f; h = new Vector3(0.27f, 0.84f + w, 0.08f); d = new Vector3(0.12f, -0.75f, 0.62f).normalized; f = Inward; l = new Vector3(-0.27f, 0.83f - w, 0.07f); h.x += 0.03f * (1 - fem); l.x -= 0.03f * (1 - fem); }
            if (mood == Mood.Ready && !holdBall)
            {   // nhích trong pha bóng: vợt vẫn trước người, hai tay mở ra và đưa nhẹ theo nhịp chân
                float w = loco * Mathf.InverseLerp(0.9f, 2.6f, sp); h += new Vector3(0.08f - 0.04f * fem, -0.06f, -0.05f + beat * 0.09f) * w; l += new Vector3(-0.13f + 0.05f * fem, -0.12f + 0.05f * fem, -0.12f - beat * 0.13f * (1 - 0.3f * fem)) * w;
            }
            if (wear > 0 && mood == Mood.Ready && !holdBall)
            {   // thế chờ đỡ đập: vợt thấp trước bụng, mặt vợt mở, tay kia xoè ra giữ thăng bằng
                float w = Ease(wear) * (1 - arms); h = Vector3.Lerp(h, new Vector3(0.12f, 0.80f - crouch * 0.6f, 0.46f), w); d = Vector3.Slerp(d, new Vector3(-0.55f, 0.30f, 0.62f).normalized, w); l = Vector3.Lerp(l, new Vector3(-0.27f, 0.90f - crouch * 0.6f, 0.36f), w);
            }
            if (lost < 1.7f && mood == Mood.Ready)
            {   // với hụt: hai tay buông thõng dần
                float w = Ease((lost - 0.25f) / 0.4f); h = Vector3.Lerp(h, new Vector3(0.25f, 0.82f, 0.16f), w); d = Vector3.Slerp(d, new Vector3(0.12f, -0.60f, 0.72f).normalized, w); l = Vector3.Lerp(l, new Vector3(-0.25f, 0.82f, 0.12f), w);
            }
            if (arms > 0.01f && mood == Mood.Ready)
            {   // đi thì tay buông xuôi, chạy thì gập khuỷu đánh tay từ hông lên ngang ngực
                float rn = Mathf.InverseLerp(1.8f, 4.2f, sp), A = Mathf.Lerp(0.15f, 0.30f, rn) * (1 - 0.28f * fem), y = Mathf.Lerp(0.84f, 0.99f + 0.05f * fem, rn) - crouch * 0.9f;
                Vector3 Swing(float side, float s) => new Vector3(side * (0.30f - 0.065f * fem - Mathf.Lerp(0.02f, 0.11f, rn) * Mathf.Max(0, s)), y + Mathf.Max(0, s) * Mathf.Lerp(0.07f, 0.22f, rn) - Mathf.Max(0, -s) * Mathf.Lerp(-0.03f, 0.05f, rn), Mathf.Lerp(0.03f, 0.10f, rn) + s * A);
                h = Vector3.Lerp(h, Swing(1, beat), arms); l = Vector3.Lerp(l, Swing(-1, -beat), arms); d = Vector3.Slerp(d, new Vector3(0.10f, Mathf.Lerp(-0.62f, -0.05f, rn) + 0.45f * beat, 0.80f).normalized, arms); f = Vector3.Slerp(f, Inward, arms);
            }
            if (mood == Mood.Idle || mood == Mood.Sad)
            {
                float w = Mathf.Sin(Time.time * 1.3f + seed) * 0.015f;
                h = new Vector3(0.27f, 0.84f + w, 0.10f); d = new Vector3(0.12f, -0.75f, 0.62f).normalized; f = Inward; l = new Vector3(-0.27f, 0.83f - w, 0.09f);
                h.x += 0.035f - 0.08f * fem; l.x -= 0.035f - 0.08f * fem;
                if (fem > 0.5f && mood == Mood.Idle)
                {   // chống hông, thỉnh thoảng vuốt tóc
                    if (gesture == 1 && moodT > 0.35f && moodT < 1.5f) l = new Vector3(-0.13f + 0.03f * Mathf.Sin(moodT * 5), 1.52f, 0.04f - 0.06f * Mathf.InverseLerp(0.6f, 1.4f, moodT));
                    else { hipHand = true; l = new Vector3(-0.165f, 0.99f - crouch, 0.03f); }
                }
                else if (gesture == 2 && moodT > 0.3f && moodT < 1.7f)
                {   // xoay cán vợt trong tay
                    h = new Vector3(0.17f, 1.02f, 0.36f); d = new Vector3(-0.10f, 0.95f, 0.28f).normalized; float a = Ease((moodT - 0.5f) / 0.9f) * 720 * Mathf.Deg2Rad; f = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); l = new Vector3(-0.25f, 0.88f, 0.12f);
                }
                else if (gesture == 1 && mood == Mood.Idle && moodT > 0.3f && moodT < 1.5f) { l = moodT < 0.5f || moodT > 1.36f ? new Vector3(-0.30f, 1.24f, 0.36f) : new Vector3(-0.10f + 0.14f * Mathf.InverseLerp(0.7f, 1.3f, moodT), 1.62f, 0.25f); }   // lau mồ hôi trán
                else if (gesture != 0) { hipHand = true; l = new Vector3(-0.20f, 0.99f - crouch, 0.02f); }                     // chống tay vào hông
                else if (mood == Mood.Sad && moodT < 1.1f) { h = new Vector3(0.20f, 0.92f, 0.24f + 0.06f * Mathf.Sin(moodT * 9)); }   // vỗ vợt vào đùi
                else if (mood == Mood.Idle && moodT > 0.4f && moodT < 1.6f) { h = new Vector3(0.14f, 1.10f, 0.36f); d = new Vector3(-0.35f, 0.85f, 0.35f).normalized; l = new Vector3(-0.02f, 1.24f, 0.42f); }   // ngắm lại mặt vợt
            }
            if (show && mood == Mood.Idle) { float w = Mathf.Sin(Time.unscaledTime * 1.3f) * 0.012f; h = new Vector3(0.30f - 0.05f * fem, 1.02f + w, 0.20f); d = new Vector3(0.26f, 0.90f, 0.22f).normalized; f = new Vector3(-0.35f, 0, -0.94f); if (fem < 0.5f) { hipHand = false; l = new Vector3(-0.285f, 0.83f - w, 0.08f); } }
            if (mood == Mood.Argue)
            {   // tay phải buông vợt; tay trái chỉ xuống sân, khua lên khi nói, còn lại thì chống hông
                h = new Vector3(0.24f, 0.86f, 0.10f); d = new Vector3(0.12f, -0.65f, 0.72f).normalized; f = Inward; var sh = new Vector3(-0.17f, 1.34f, 0);
                var to = Quaternion.Euler(0, -yaw, 0) * (spot - new Vector3(pos.x, 0, pos.y)) - sh; to = Quaternion.Euler(0, Mathf.Clamp(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, -95, 35), 0) * new Vector3(0, to.y, new Vector2(to.x, to.z).magnitude);
                if (loco > 0.4f) { h.z -= beat * 0.12f; l = new Vector3(-0.24f, 0.86f, 0.08f + beat * 0.14f); }
                else if (pointing && !talking) l = sh + to.normalized * 0.47f;
                else if (talking) { float u = Mathf.Sin(moodT * 9f), v = Mathf.Sin(moodT * 4.1f); l = v > 0.1f ? sh + to.normalized * (0.45f + 0.03f * u) : new Vector3(-0.27f, 1.20f + 0.07f * u, 0.36f); h.y += 0.08f + 0.04f * u; h.x += 0.05f; tw = 6 * u; }
                else { hipHand = true; l = new Vector3(-0.19f + 0.02f * fem, 0.99f - crouch, 0.03f); }
            }
            if (mood == Mood.Sad && gesture == 0) { float a = beat * 0.10f; h.z += a; l.z -= a; h.y -= 0.02f; l.y -= 0.02f; }   // lê bước, tay đưa rất khẽ
            if (mood == Mood.Happy)
            {
                float w = Mathf.Sin(moodT * 7f) * 0.05f;
                if (gesture >= Cheers) Cheer(gesture - Cheers, moodT, ref h, ref d, ref f, ref l, ref tw, ref th);
                else if (gesture == 4) { h = new Vector3(0.24f, 0.88f, 0.10f); d = new Vector3(0.12f, -0.6f, 0.75f).normalized; f = Inward; l = new Vector3(-0.22f, 0.86f, 0.10f); }
                else if (fem > 0.5f && gesture == 0)
                {   // nhún nhảy vỗ tay rồi vẫy hai tay chào khán giả
                    if (moodT % 3.4f < 1.7f) { float c = Mathf.Abs(Mathf.Sin(moodT * 8f)) * 0.09f; h = new Vector3(0.045f + c, 1.27f, 0.29f); d = new Vector3(0.35f, 0.92f, 0.1f).normalized; l = new Vector3(-0.015f - c, 1.29f, 0.30f); }
                    else { float a = Mathf.Sin(moodT * 8f) * 0.08f; h = new Vector3(0.24f + a, 1.74f, 0.12f); d = new Vector3(0.2f + a * 3, 0.95f, 0.1f).normalized; l = new Vector3(-0.24f + a, 1.74f, 0.14f); }
                }
                else if (fem > 0.5f && gesture == 1)
                {   // nắm hai tay nhỏ trước ngực
                    float a = moodT < 1.2f ? Mathf.Abs(Mathf.Cos(moodT * 6f)) * 0.07f : 0; h = new Vector3(0.12f, 1.16f + a, 0.27f); d = new Vector3(0.15f, 0.95f, 0.25f).normalized; l = new Vector3(-0.12f, 1.20f + a, 0.27f);
                }
                else if (fem > 0.5f)
                {   // vẫy tay
                    h = new Vector3(0.225f, 0.86f, 0.10f); d = new Vector3(0.12f, -0.6f, 0.75f).normalized; f = Inward; l = moodT < 1.7f ? new Vector3(-0.24f + 0.06f * Mathf.Sin(moodT * 11), 1.60f, 0.16f) : new Vector3(-0.22f, 0.85f, 0.08f);
                }
                else if (gesture == 0) { h = new Vector3(0.26f, 1.86f + w, 0.14f); d = new Vector3(0.15f, 0.95f, 0.1f).normalized; l = new Vector3(-0.28f, 1.80f - w, 0.16f); }
                else if (gesture == 1)
                {   // nắm tay giật xuống hai nhịp rồi buông
                    float a = moodT < 1.2f ? Mathf.Pow(Mathf.Abs(Mathf.Cos(moodT * 5.2f)), 0.7f) : 0, keep = Mathf.Clamp01((1.7f - moodT) * 4);
                    l = Vector3.Lerp(new Vector3(-0.27f, 0.85f, 0.08f), new Vector3(-0.17f, 1.12f + 0.24f * a, 0.30f + 0.08f * a), keep); h = new Vector3(0.28f, 0.92f, 0.12f); d = new Vector3(0.15f, -0.35f, 0.9f).normalized; f = Inward; tw = 8 * a * keep;
                }
                else { float up = Mathf.Clamp01((1.5f - moodT) * 3); h = Vector3.Lerp(new Vector3(0.27f, 0.86f, 0.10f), new Vector3(0.24f, 1.80f, 0.20f), up); d = Vector3.Slerp(new Vector3(0.12f, -0.6f, 0.75f).normalized, new Vector3(0.05f, 0.98f, 0.15f).normalized, up); l = new Vector3(-0.27f, 0.85f, 0.08f); }   // giơ vợt chào
            }
            Vector3 ch = h, cd = d, cf = f, cl = l;   // dáng thõng tay
            if (holdBall && !swinging) { l = new Vector3(0.16f, 0.86f, 0.40f); h = new Vector3(0.34f, 0.92f, 0.05f); d = new Vector3(0.3f, -0.5f, 0.7f).normalized; }
            var hold = serve == ServeStyle.Drop ? new Vector3(0.12f, 1.02f, 0.46f) : new Vector3(0.16f, 0.86f, 0.40f);
            if (holdBall && !swinging)
            {
                l = hold;
                if (serve == ServeStyle.Power) { h = new Vector3(0.38f, 1.02f, -0.02f); d = new Vector3(0.25f, 0.6f, 0.45f).normalized; }
                if (dribble >= 0) l = new Vector3(0.10f, Mathf.Max(dribble, 0.60f) + 0.09f, 0.42f);
                else if (ritual == 1 && ritualT > 0.35f && ritualT < 1.45f) { h = new Vector3(0.24f, 1.04f, 0.38f); d = new Vector3(0.1f, 0.95f, 0.25f).normalized; float a = (ritualT - 0.35f) * 13f; f = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); }
                else if (ritual == 2 && ritualT > 0.35f && ritualT < 1.25f) { h = new Vector3(0.26f, 1.30f, 0.50f); d = new Vector3(-0.05f, 0.22f, 0.97f).normalized; f = Vector3.up; tw = -10; }
                float c = Ease(carry); h = Vector3.Lerp(h, ch, c); d = Vector3.Slerp(d, cd, c); f = Vector3.Slerp(f, cf, c); l = Vector3.Lerp(l, cl, c); tw *= 1 - c;
            }
            if (swinging) swingT += dt;
            post += dt; serveLoad = 0;
            if (shot == Shot.Serve) { if (swinging || post < ServeEnd) ServePath(lc, ref h, ref d, ref f, ref l, ref tw, ref th); return; }
            if (!swinging && post > 0.62f) return;

            // chọn dáng theo loại cú đánh
            Vector3 hb, db, hc, dc, hf, df; float t0, t1, t2; float side = back ? -1 : 1;
            bool over = shot == Shot.Smash || lc.y > 1.65f, soft = shot == Shot.Soft;
            if (over)
            {
                dc = new Vector3(0.12f, 0.92f, 0.36f); hb = new Vector3(0.46f, 1.74f + jump, -0.26f); db = new Vector3(0.1f, -0.25f, -0.95f);
                hf = new Vector3(-0.24f, 0.86f, 0.48f); df = new Vector3(-0.35f, -0.75f, 0.55f); t0 = 64; t1 = 0; t2 = -58;
            }
            else
            {
                float dip = Mathf.InverseLerp(0.95f, 0.25f, lc.y);
                dc = new Vector3(0.86f * side, Mathf.Lerp(0.18f, -0.72f, dip), 0.40f);
                float a = soft ? 0.35f : shot == Shot.Lob ? 0.7f : 1f; a *= Mathf.Lerp(0.4f, 1, Mathf.InverseLerp(0.20f, 0.38f, swingTotal));   // bóng tới gấp thì vung gọn
                hb = new Vector3(side * (back ? 0.30f : 0.46f), Mathf.Clamp(lc.y + (soft ? 0.05f : 0.10f), 0.55f, 1.35f), Mathf.Lerp(0.20f, -0.26f, a));
                db = new Vector3(0.62f * side, soft ? -0.1f : 0.35f, Mathf.Lerp(0.2f, -0.72f, a));
                hf = new Vector3(back ? 0.34f : -0.14f * a, Mathf.Min(1.55f, Mathf.Lerp(lc.y + 0.25f, shot == Shot.Lob ? 1.6f : 1.42f, a)), 0.50f);
                df = new Vector3((back ? 0.5f : -0.5f) * a + 0.3f * side * (1 - a), 0.72f, 0.45f);
                t0 = side * (58 - 6 * fem) * a; t1 = side * 4; t2 = -side * 36 * a;
                if (punch)
                {   // vô-lê: gần như không lấy đà, đẩy gọn mặt vợt ra trước rồi thu về
                    hb = lc - dc.normalized * 0.30f + new Vector3(side * 0.05f, 0.05f, -0.24f); db = new Vector3(0.74f * side, 0.42f, -0.05f); t0 = side * 20; t2 = -side * 6;
                }
            }
            float hp = 0.5f + 0.2f * fem; bool two = fem > 0.5f && back && !over && !soft && !punch && swingTotal > 0.28f && Mathf.Abs(lc.x) < 0.72f && lc.y > 0.42f;
            if (fem > 0.5f && !over && !soft)
            {   // nữ: vung mềm, kết thúc gọn trên vai; trái tay cầm hai tay
                float a = Mathf.InverseLerp(0.20f, 0.38f, swingTotal);
                if (two) { hf = new Vector3(0.13f, Mathf.Lerp(lc.y + 0.2f, 1.45f, a), 0.38f); df = new Vector3(0.55f, 0.62f, Mathf.Lerp(0.3f, -0.35f, a)); }
                else if (!back) { hf = Vector3.Lerp(hf, new Vector3(-0.17f, 1.47f, 0.30f), a); df = Vector3.Lerp(df, new Vector3(-0.50f, 0.50f, -0.60f), a); }
            }
            dc.Normalize(); db.Normalize(); df.Normalize();
            hc = lc - dc * 0.30f; if (punch && !over) { hf = hc + new Vector3(-side * 0.05f, 0.05f, 0.17f); df = (dc + new Vector3(-0.10f * side, 0.12f, 0.35f)).normalized; }
            var fc = Vector3.ProjectOnPlane(new Vector3(0, soft || shot == Shot.Lob ? 0.45f : over ? -0.25f : 0.05f, 1), dc).normalized;
            if (swinging)
            {
                float u = swingT / swingTotal, pre = Mathf.Clamp01(u / 0.52f), go = Mathf.Clamp01((u - 0.52f) / 0.48f);
                if (u < 0.52f) { h = Vector3.Lerp(h, hb, Ease(pre)); d = Vector3.Slerp(d, db, Ease(pre)); tw = Mathf.Lerp(0, t0, Ease(pre)); th = Mathf.Lerp(0, t0 * hp, Ease(pre)); f = Vector3.Slerp(f, fc, pre); }
                else { float g = go * go * (2 - go); var midp = Vector3.Lerp(hb, hc, 0.5f) + (over ? new Vector3(0.16f, 0.16f, -0.02f) : new Vector3(side * 0.10f, -0.05f, -0.04f)); h = Hermite(hb, midp, hc, g); d = Vector3.Slerp(db, dc, Mathf.Pow(g, 1.35f)); tw = Mathf.Lerp(t0, t1, Ease(go * 1.15f)); th = Mathf.Lerp(t0 * hp, t2 * hp * 0.5f, Ease(go * 1.6f)); f = fc; }   // hông mở trước, rồi vai, tay, cuối cùng mới tới đầu vợt
            }
            else
            {
                float g = Mathf.Clamp01(post / 0.22f), rel = Ease((post - 0.24f) / 0.38f); g = 1 - (1 - g) * (1 - g);
                var hh = Vector3.Lerp(hc, hf, g) + (over ? new Vector3(0.05f, 0.04f, 0.20f) * Mathf.Sin(g * Mathf.PI) : Vector3.zero); var dd = Vector3.Slerp(dc, df, g); float tt = Mathf.Lerp(t1, t2, g);
                h = Vector3.Lerp(hh, h, rel); d = Vector3.Slerp(dd, d, rel); tw = Mathf.Lerp(tt, tw, rel); th = Mathf.Lerp(Mathf.Lerp(t2 * hp * 0.5f, t2 * hp, g), 0, rel); f = Vector3.Slerp(fc, f, rel);
            }
            {   // tay kia: chỉ theo bóng lúc lấy đà rồi thu về; trái tay thì đỡ cổ vợt rồi bung ra sau giữ thăng bằng
                float u = swinging ? swingT / swingTotal : 1, on = swinging ? Ease(u / 0.35f) : 1 - Ease((post - 0.10f) / 0.45f), open = swinging ? Ease((u - 0.5f) / 0.5f) : 1;
                Vector3 a0 = over ? new Vector3(-0.12f, 1.86f, 0.34f) : back ? hb + new Vector3(0.02f, 0.02f, 0.05f) : new Vector3(-0.10f, Mathf.Clamp(lc.y + 0.32f, 0.95f, 1.18f + 0.17f * fem), 0.46f);
                Vector3 a1 = over ? new Vector3(-0.20f, 1.16f, 0.24f) : back ? Vector3.Lerp(new Vector3(-0.36f, 1.04f, 0.27f), new Vector3(-0.38f, 1.06f, 0.12f), fem) : new Vector3(-0.32f - 0.08f * fem, 1.12f + 0.08f * fem, 0.20f - 0.06f * fem);
                l = Vector3.Lerp(l, Vector3.Lerp(a0, a1, open), on * (soft ? 0.6f : 0.95f));
                twoHand = two ? swinging ? Ease(u / 0.30f) : 1 - Ease((post - 0.03f) / 0.13f) : 0; if (two) l = Vector3.Lerp(l, h + d * 0.085f, twoHand);
            }
        }

        // ---------- Giao bóng: một đường vung liền từ tay cầm bóng, lấy đà, hạ vợt dưới bóng, chạm bóng, theo đà lên vai rồi thu về ----------
        const float ServeEnd = 0.95f; const int KN = 10;
        Vector3 sH, sD, sF, sL; float sTw, sHip, serveLoad;
        readonly float[] kt = new float[KN]; readonly Vector3[] kh = new Vector3[KN], kd = new Vector3[KN], kf = new Vector3[KN], kl = new Vector3[KN], kb = new Vector3[KN];   // kb: vặn vai, vặn hông, dồn trọng tâm

        /// Đường cong đi qua mọi mốc, vận tốc liền nhau ở từng mốc nên không khựng, không giật.
        static Vector3 Spline(float[] t, Vector3[] p, int i, float x)
        {
            float w = t[i + 1] - t[i], u = Mathf.Clamp01((x - t[i]) / w), u2 = u * u, u3 = u2 * u;
            var m0 = i == 0 ? Vector3.zero : (p[i + 1] - p[i - 1]) / (t[i + 1] - t[i - 1]); var m1 = i + 2 >= KN ? Vector3.zero : (p[i + 2] - p[i]) / (t[i + 2] - t[i]);
            return p[i] * (2 * u3 - 3 * u2 + 1) + m0 * (w * (u3 - 2 * u2 + u)) + p[i + 1] * (3 * u2 - 2 * u3) + m1 * (w * (u3 - u2));
        }

        void ServePath(Vector3 lc, ref Vector3 h, ref Vector3 d, ref Vector3 f, ref Vector3 l, ref float tw, ref float th)
        {
            float T = swingTotal, x = (swinging ? swingT - T : post) + 0.011f; bool lob = serve == ServeStyle.Lob, power = serve == ServeStyle.Power, drop = serve == ServeStyle.Drop;
            // đầu vợt luôn chúc xuống dưới cổ tay lúc chạm bóng, vung từ thấp lên cao
            var dc = (lob ? new Vector3(0.28f, -0.74f, 0.60f) : power ? new Vector3(0.45f, -0.64f, 0.62f) : drop ? new Vector3(0.50f, -0.72f, 0.48f) : new Vector3(0.60f, -0.56f, 0.56f)).normalized; var hc = lc - dc * 0.30f;
            var hb = lob ? new Vector3(0.33f, 0.80f, -0.40f) : power ? new Vector3(0.48f, 1.22f, -0.40f) : drop ? new Vector3(0.52f, 1.06f, -0.34f) : new Vector3(0.52f, 1.00f, -0.36f);
            var db = lob ? new Vector3(0.15f, -0.45f, -0.88f) : power ? new Vector3(0.35f, 0.62f, -0.70f) : new Vector3(0.45f, 0.30f, -0.84f);
            var hf = lob ? new Vector3(0.12f, 1.66f, 0.46f) : power ? new Vector3(-0.24f, 1.42f, 0.32f) : new Vector3(-0.23f, 1.33f, 0.35f);
            var df = lob ? new Vector3(-0.12f, 0.96f, 0.22f) : power ? new Vector3(-0.62f, 0.60f, -0.50f) : new Vector3(-0.66f, 0.68f, -0.15f);
            float t0 = (lob ? 28 : power ? 58 : 50) * (1 - 0.1f * fem), t1 = 4, t2 = (lob ? -14 : power ? -48 : -40) * (1 - 0.1f * fem), hp = 0.5f + 0.15f * fem, low = lob ? 0.10f : 0.04f;
            void K(int i, float t, Vector3 hh, Vector3 dd, Vector3 ff, Vector3 ll, float a, float b, float load) { kt[i] = t; kh[i] = hh; kd[i] = dd.normalized; kf[i] = ff.normalized; kl[i] = ll; kb[i] = new Vector3(a, b, load); }
            var open = new Vector3(-0.35f, 1.12f, 0.16f); var toss = drop ? new Vector3(-0.10f, 1.10f, 0.44f) : new Vector3(0.12f, 0.93f, 0.44f);
            K(0, -T, sH, sD, sF, sL, sTw, sHip, 0);
            K(1, -T * 0.74f, Vector3.Lerp(sH, hb, 0.5f) + new Vector3(0.06f, lob ? -0.03f : -0.02f, 0.02f), power ? new Vector3(0.70f, 0.70f, 0.10f) : lob ? new Vector3(0.35f, -0.92f, 0.05f) : new Vector3(0.90f, -0.35f, 0.05f), new Vector3(0, 0, 1), drop ? toss : Vector3.Lerp(sL, toss, 0.35f), t0 * 0.55f, t0 * hp * 0.6f, -0.05f);
            K(2, -T * 0.45f, hb, db, power ? new Vector3(0.90f, -0.20f, 0.30f) : new Vector3(0.35f, -0.88f, -0.10f), drop ? new Vector3(-0.22f, 1.18f, 0.36f) : toss, t0, t0 * hp, -0.10f);
            K(3, -0.105f, Vector3.Lerp(hb, hc, 0.48f) + new Vector3(0.05f, -low, -0.02f), lob ? new Vector3(0.28f, -0.92f, -0.30f) : power ? new Vector3(0.72f, -0.50f, -0.48f) : new Vector3(0.80f, -0.52f, -0.30f), new Vector3(0.28f, -0.20f, 0.92f), new Vector3(-0.24f, 1.12f, 0.32f), t0 * 0.50f, -t0 * hp * 0.05f, -0.01f);
            K(4, 0, hc, dc, Vector3.ProjectOnPlane(new Vector3(0, lob ? 0.45f : 0.05f, 1), dc), open + new Vector3(0.05f, 0, 0.08f), t1, t2 * hp * 0.6f, 0.07f);
            K(5, 0.12f, Vector3.Lerp(hc, hf, 0.52f) + new Vector3(0.06f, 0, 0.12f), lob ? new Vector3(0.05f, 0.45f, 0.90f) : new Vector3(0.05f, 0.18f, 0.97f), lob ? new Vector3(-0.10f, 0.90f, -0.45f) : new Vector3(-0.35f, 0.92f, -0.15f), open, Mathf.Lerp(t1, t2, 0.70f), t2 * hp, 0.11f);
            K(6, 0.29f, hf, df, new Vector3(-0.45f, -0.10f, -0.88f), open + new Vector3(0.02f, 0, 0.02f), t2, t2 * hp, 0.11f);
            K(7, 0.46f, hf + new Vector3(0.02f, -0.05f, -0.02f), df + new Vector3(0, 0.05f, 0.05f), new Vector3(-0.80f, -0.05f, -0.60f), new Vector3(-0.30f, 1.10f, 0.22f), t2 * 0.85f, t2 * hp * 0.8f, 0.08f);
            K(8, 0.70f, Vector3.Lerp(hf, h, 0.60f), Vector3.Lerp(df.normalized, d, 0.6f), new Vector3(-0.85f, 0.05f, 0.50f), Vector3.Lerp(open, l, 0.65f), t2 * 0.30f + tw * 0.7f, t2 * hp * 0.25f, 0.03f);
            K(9, ServeEnd, h, d, f, l, tw, 0, 0);
            int n = 0; while (n < KN - 2 && x >= kt[n + 1]) n++;
            h = Spline(kt, kh, n, x); d = Spline(kt, kd, n, x).normalized; f = Spline(kt, kf, n, x).normalized; l = Spline(kt, kl, n, x); var bd = Spline(kt, kb, n, x); tw = bd.x; th = bd.y; serveLoad = bd.z;
        }

        /// Bước chân vào cú đánh: thuận tay thì chân trái lên trước, trái tay thì chân phải.
        float StepIn()
        {
            if (holdBall || shot == Shot.Serve && (swinging || post < 0.55f)) return 1 - carry;
            if (mood != Mood.Ready || !swinging && post > 0.30f || swinging && swingTotal < 0.28f) return 0;
            return (back ? -1 : 1) * (shot == Shot.Soft ? 0.6f : 1f) * (1 - lungeW);
        }

        /// Bàn chân (cả mũi giày) không lấn vạch bếp khi vô-lê.
        Vector3 Guard(Vector3 p) { p.z = guard * Mathf.Max(guard * p.z, Court.Kitchen + 0.20f); return p; }
        Vector3 Home(int i, Quaternion q, Vector3 root)
        {
            float stance = mood == Mood.Ready ? Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(0.265f - 0.090f * fem, 0.315f - 0.030f * fem, brace) + (splitT < 0.6f ? 0.04f : 0) + 0.03f * wear, 0.13f - 0.045f * fem, carry), 0.085f - 0.05f * fem, stride * (1 - 0.8f * brace)) : 0.165f - 0.095f * fem, s = i == 0 ? 1 : -1; if (mood == Mood.Ready) stance = Mathf.Lerp(stance, 0.095f - 0.035f * fem, along * (1 - stride));   // chạy thẳng lên hay lùi thì hai chân khép lại dưới hông
            return root + q * new Vector3(-s * stance, 0, s * ((0.05f + (mood == Mood.Ready ? 0 : 0.035f * fem)) * (1 - stride) + 0.15f * step * (1 - loco)));
        }
        /// Dáng đi theo chu kỳ: mỗi chân có pha trụ (khoá đất) và pha đưa; chạy nhanh thì pha trụ ngắn, có lúc cả hai chân rời đất.
        void Feet(float dt, Quaternion q, Vector3 root, float speed)
        {
            var v3 = new Vector3(vel.x, 0, vel.y); var lv = Quaternion.Inverse(q) * v3; bool go = speed > 0.55f;
            loco = Mathf.MoveTowards(loco, go ? 1 : 0, dt * 6);
            float fwd = speed > 0.1f ? Mathf.Clamp01(lv.z / speed) : 0, sideways = speed > 0.1f ? Mathf.Abs(lv.x) / speed : 0;
            // bước/giây và tỉ lệ chạm đất: đi bộ ~2, chạy ~3.5; lướt ngang và lùi thì bước ngắn, dồn hơn
            float cad = Mathf.Lerp(Mathf.Lerp(3.0f, 6.0f, Mathf.InverseLerp(0.6f, 3.2f, speed)), Mathf.Lerp(2.1f, 4.5f, Mathf.InverseLerp(1f, 4.4f, speed)), fwd * fwd);
            cad *= (1 + 0.09f * fem) * (mood == Mood.Sad ? 0.84f : 1); cycle = 2 / cad; duty = Mathf.Lerp(Mathf.Lerp(0.62f, 0.54f, Mathf.InverseLerp(1f, 3.5f, speed)), Mathf.Lerp(0.63f, 0.45f, Mathf.InverseLerp(2.2f, 4.5f, speed)), fwd * fwd); if (swinging || post < 0.25f) duty = Mathf.Max(duty, 0.56f); side = Mathf.Lerp(side, go ? 1 - fwd * fwd : 0, 1 - Mathf.Exp(-9 * dt));
            along = Mathf.Lerp(along, go ? Mathf.InverseLerp(0.80f, 0.96f, 1 - sideways * sideways) * Mathf.InverseLerp(0.7f, 1.7f, speed) * (lunge >= 0 ? 0 : 1 - 0.7f * brace) : 0, 1 - Mathf.Exp(-9 * dt));
            // chân đặt đón trước để khi thân lướt tới vẫn nằm trên hai chân; ngang và lùi cần đón nhiều hơn
            float early = Mathf.Lerp(Mathf.Lerp(0.72f, 0.95f, sideways * sideways), 0.46f, fwd * fwd);
            float run = Mathf.InverseLerp(1.8f, 4.2f, speed), stanceT = duty * cycle; sinceLift += dt;
            if (lunge >= 0 && !lunged)
            {
                lunged = true; int k = lunge; if (ft[1 - k].moving) ft[1 - k].dur = Mathf.Min(ft[1 - k].dur, ft[1 - k].t + 0.05f);   // chân trụ phải chạm sân đã rồi mới bước với
                ft[k].from = ft[k].p; ft[k].yawFrom = ft[k].yaw; ft[k].pitchFrom = ft[k].pitch; ft[k].to = lungeAt; ft[k].t = 0; ft[k].dur = Mathf.Clamp(swingTotal - swingT, 0.14f, 0.27f); ft[k].h = 0.07f; ft[k].moving = true; lastFoot = k; sinceLift = 0;
            }
            for (int i = 0; i < 2; i++)
            {
                if (!ft[i].moving) continue;
                ft[i].t += dt; float k = Mathf.Clamp01(ft[i].t / ft[i].dur), left = Mathf.Max(0, ft[i].dur - ft[i].t);
                var land = i == lunge ? Apart(i, q, lungeAt) : Land(i, q, root, v3, left, stanceT * early);
                ft[i].to = Vector3.Lerp(ft[i].to, land, (1 - Mathf.Exp(-20 * dt)) * (1 - k * k));
                if (guard != 0) ft[i].to = Guard(ft[i].to);
                float e = Ease(k); ft[i].p = Vector3.Lerp(ft[i].from, ft[i].to, e) + Vector3.up * Mathf.Sin(Mathf.Pow(k, 0.8f) * Mathf.PI) * ft[i].h;
                ft[i].yaw = Mathf.LerpAngle(ft[i].yawFrom, yaw + legs, e);
                if (guard != 0) ft[i].p = Guard(ft[i].p);
                if (k >= 1) { ft[i].moving = false; ft[i].p.y = 0; }
            }
            int w = -1; float quick = 0;
            float Out(int i) => (Quaternion.Inverse(q) * (ft[i].p - root)).x * (i == 0 ? -1 : 1);   // chân đang ở ngoài thân bao xa, về phía của nó
            if (go && stride < 0.5f && sideways > 0.40f)
            {   // dồn ngang: chân phía đang tới bước ra trước đỡ thân, chân kia dồn theo; thân luôn nằm giữa hai chân
                if (!ft[0].moving && !ft[1].moving)
                {
                    int a = lv.x < 0 ? 0 : 1, z = 1 - a; float half = Mathf.Abs((Quaternion.Inverse(q) * (Home(a, q, root) - root)).x);
                    if (Out(z) > half + (lastFoot == a ? 0.02f : 0.26f)) w = z; else if (Out(a) < 0.17f) w = a; else if (Out(z) > half + 0.02f) w = z;   // chân kia bị bỏ lại thì tới lượt nó
                    else for (int i = 0; i < 2; i++) if (Mathf.Abs((Quaternion.Inverse(q) * (ft[i].p - Home(i, q, root))).z) > 0.34f) w = i;
                    quick = Mathf.Lerp(0.19f, 0.13f, Mathf.InverseLerp(0.6f, 2.6f, Mathf.Abs(lv.x)));
                }
            }
            else if (go)
            {
                bool fresh = sinceLift > cycle; int next = 1 - lastFoot;
                if (fresh) { float a = Vector3.Dot(ft[0].p - ft[1].p, v3); next = sideways > 0.7f ? (lv.x < 0 ? 0 : 1) : a < 0 ? 0 : 1; }   // lướt ngang: chân cùng phía đi trước; còn lại: chân sau bước trước
                bool lead = sideways > 0.7f && next == (lv.x < 0 ? 0 : 1);
                float wait = cycle * 0.5f * (1 + (sideways > 0.7f ? (lead ? 0.22f : -0.22f) : 0));
                float lag = Vector3.Dot(Home(next, q, root) - ft[next].p, v3.normalized);
                if (!ft[next].moving && (fresh || sinceLift >= wait || lag > 0.42f && sinceLift > wait * 0.6f)) w = next;
            }
            else if (!ft[0].moving && !ft[1].moving)
            {
                float worst = 0.09f; quick = Mathf.Min(Out(0), Out(1)) < 0.04f ? 0.14f : 0;
                for (int i = 0; i < 2; i++) { float err = (ft[i].p - Home(i, q, root)).magnitude + Mathf.Abs(Mathf.DeltaAngle(ft[i].yaw, yaw + legs)) * 0.004f; if (err > worst) { worst = err; w = i; } }
            }
            if (lunge >= 0) { int o = 1 - lunge; bool lost = Out(o) < 0.02f; if (lost) quick = 0.14f; w = !ft[o].moving && (!ft[lunge].moving || lost && ft[lunge].t > ft[lunge].dur * 0.55f) && (lost || (ft[o].p - root).magnitude > 0.80f - 0.06f * fem) ? o : -1; }
            bool cross = false;
            if (w < 0 && brace > 0.3f && !ft[0].moving && !ft[1].moving && (Quaternion.Inverse(q) * (ft[1].p - ft[0].p)).x < 0.36f - 0.02f * fem)
            {   // hai chân díu vào nhau lúc đánh: bước ngay một chân ra
                cross = true; w = lunge >= 0 ? 1 - lunge : (ft[0].p - Home(0, q, root)).sqrMagnitude > (ft[1].p - Home(1, q, root)).sqrMagnitude ? 0 : 1;
            }   // chân kia trụ lại, chỉ kéo theo khi đã quá xa
            if (lunge < 0 && stride < 0.6f)
            {   // thân đã trôi qua khỏi một chân: chân đó bước ngay sang bên thân nghiêng, không đợi nhịp
                int m = Out(0) < Out(1) ? 0 : 1; if (lastFoot == m && Out(1 - m) > 0.42f) m = 1 - m; var o = ft[1 - m]; if (Mathf.Min(Out(0), Out(1)) < Mathf.Lerp(0.02f, -0.07f, along) && !ft[m].moving && (!o.moving || o.t > o.dur * 0.55f)) { w = m; quick = 0.13f; }
            }
            if (w >= 0 && (swinging || post < 0.25f) && shot != Shot.Smash && ft[1 - w].moving && ft[1 - w].dur - ft[1 - w].t > 0.03f) w = -1;   // đang đánh thì luôn có một chân bám sân
            if (w < 0) return;
            float dur = cross ? 0.15f : quick > 0 ? quick : go ? (1 - duty) * cycle : 0.22f;
            ft[w].moving = true; ft[w].t = 0; ft[w].dur = dur; ft[w].from = ft[w].p; ft[w].yawFrom = ft[w].yaw; ft[w].pitchFrom = ft[w].pitch;
            ft[w].h = go ? Mathf.Lerp(0.07f, Mathf.Lerp(0.08f, 0.24f - 0.05f * fem, run), fwd * fwd) : 0.05f;
            ft[w].to = Land(w, q, root, v3, dur, stanceT * early); if (guard != 0) ft[w].to = Guard(ft[w].to); lastFoot = w; sinceLift = 0;
        }
        Vector3 accS;
        /// Chỗ đặt chân, không cho hai chân vướng, bắt chéo hay xoạc quá rộng khi lướt ngang.
        Vector3 Land(int i, Quaternion q, Vector3 root, Vector3 v, float left, float hold)
        {
            // chỗ thân sẽ tới lúc chân chạm đất, tính cả đang hãm lại
            float av = Vector3.Dot(accS, v), tt = av < -0.01f ? Mathf.Min(left, v.sqrMagnitude / -av) : left; var at = root + v * tt + accS * (0.5f * tt * tt); var end = av < 0 ? v + accS * tt : v;
            var home = Home(i, q, root) - root; var p = home + at + end * hold; if (stride > 0.5f && brace < 0.3f) return p;
            // mỗi chân đặt về phía của nó so với chỗ ấy
            var inv = Quaternion.Inverse(q); float s = i == 0 ? -1 : 1, half = (inv * home).x * s;
            var d = inv * (p - at); d.x = s * Mathf.Max(Mathf.Lerp(0.11f - 0.03f * fem, 0.05f, along), half + Mathf.Clamp((inv * end).x * s * 0.09f, -0.17f, 0.25f));
            return Apart(i, q, at + q * d);
        }
        Vector3 Apart(int i, Quaternion q, Vector3 p)
        {
            var o = ft[1 - i].moving ? ft[1 - i].to : ft[1 - i].p; var d = Quaternion.Inverse(q) * (p - o); float s = i == 0 ? -1 : 1, side = d.x * s;
            return p + q * new Vector3(s * (Mathf.Clamp(side, Mathf.Lerp(Mathf.Lerp(0.30f - 0.16f * fem, Mathf.Lerp(0.18f - 0.04f * fem, 0.12f - 0.03f * fem, along), loco), 0.50f - 0.05f * fem, brace), 0.95f - 0.12f * fem) - side), 0, 0);
        }

        Vector3 elbR, elbL;
        /// Bàn tay không đi xuyên qua vai: tay vợt vòng ra trước, tay kia vòng ra ngoài.
        static Vector3 Clear(Vector3 h, Vector3 shoulder, Quaternion q, float side)
        {
            const float M = 0.25f; var d = Quaternion.Inverse(q) * (h - shoulder); if (d.sqrMagnitude >= M * M) return h;
            if (side > 0) d.z = Mathf.Sqrt(M * M - d.x * d.x - d.y * d.y); else d.x = -Mathf.Sqrt(M * M - d.z * d.z - d.y * d.y);
            return shoulder + q * d;
        }
        /// Hướng khuỷu có quán tính: khi tay gần thẳng hàng với hướng mong muốn thì giữ phía cũ, không lật đột ngột.
        static Vector3 Elbow(ref Vector3 mem, Vector3 arm, Vector3 want, float dt)
        {
            if (mem == Vector3.zero) mem = want; float k = 1 - Mathf.Exp(-16 * dt);
            var v = Vector3.ProjectOnPlane(mem, arm) * (1 - k) + Vector3.ProjectOnPlane(want.normalized, arm) * k; if (v.sqrMagnitude < 1e-5f) v = Vector3.ProjectOnPlane(Vector3.down + Vector3.back * 0.1f, arm);
            return mem = v.normalized;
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

        /// Váy trễ theo người: chạy thì vạt bay về sau, xoay hông thì xoè ra, dừng thì đung đưa rồi lắng.
        void SkirtSwing(float dt, Quaternion inv, Vector3 lv, Vector3 la, float speed)
        {
            if (dt <= 0) return;
            float hy = b[0].position.y, vy = Mathf.Clamp((hy - lastHipY) / dt, -3, 3), tw = hipTwist + yaw, vt = Mathf.Clamp(Mathf.DeltaAngle(lastTw, tw) / dt, -400, 400); lastHipY = hy; lastTw = tw;
            var want = new Vector3(Mathf.Clamp(lv.z * 3.0f + la.z * 0.35f, -13, 17), beat * 9 - vt * 0.05f, Mathf.Clamp(-lv.x * 3.0f - la.x * 0.35f, -14, 14) + sway * 3.5f * loco);
            skV += ((want - skA) * 150f - skV * 11f) * dt; skA += skV * dt; skA = new Vector3(Mathf.Clamp(skA.x, -20, 24), Mathf.Clamp(skA.y, -30, 30), Mathf.Clamp(skA.z, -20, 20));
            float wf = 1 + Mathf.Clamp(Mathf.Abs(vt) * 0.0006f + Mathf.Max(0, -vy) * 0.16f + 0.05f * loco, 0, 0.24f); flareV += ((wf - flare) * 170f - flareV * 12f) * dt; flare = Mathf.Clamp(flare + flareV * dt, 0.96f, 1.28f);
            b[HB.Skirt].localRotation = Quaternion.Euler(skA); b[HB.Skirt].localScale = new Vector3(flare, 2 - flare < 0.8f ? 0.8f : 1 - (flare - 1) * 0.5f, flare);
        }

        readonly float[] lift = new float[HB.Panels], need = new float[HB.Panels];
        /// Vải phủ lên đùi: mỗi mảnh váy mở ra vừa đủ để nằm ngoài cả hai đùi, hết vướng thì rủ xuống; hai đùi cùng gập ra xa hoặc người nằm sấp thì rủ sát vào.
        void Drape(float dt)
        {
            var S = b[HB.Skirt]; Vector3 a0 = S.InverseTransformPoint(b[HB.ThL].position), k0 = S.InverseTransformPoint(b[HB.ShL].position), a1 = S.InverseTransformPoint(b[HB.ThR].position), k1 = S.InverseTransformPoint(b[HB.ShR].position), g = S.InverseTransformDirection(Vector3.down);
            for (int k = 0; k < HB.Panels; k++)
            {
                var u = HB.Around(k); float dl = Vector3.Dot((k0 - a0).normalized, u), dr = Vector3.Dot((k1 - a1).normalized, u); bool l = dl > 0.12f, r = dr > 0.12f;
                need[k] = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(Mathf.Min(Mathf.Max(dl, dr), Vector3.Dot(g, u)), -1, 0)) * Mathf.Rad2Deg * 0.45f, -15, 0); if (!l && !r) continue;
                for (float a = 126; a >= 0; a -= 14)
                {   // dò từ trên xuống để đùi đang ở phía trên mảnh váy vẫn được tính là phải phủ qua
                    if (!(l && Poke(k, u, a, a0, k0) || r && Poke(k, u, a, a1, k1))) continue;
                    float lo = a, hi = a + 14; for (int i = 0; i < 4; i++) { float m = (lo + hi) * 0.5f; if (l && Poke(k, u, m, a0, k0) || r && Poke(k, u, m, a1, k1)) lo = m; else hi = m; } need[k] = hi; break;
                }
            }
            for (int k = 0; k < HB.Panels; k++)
            {
                float n = Mathf.Max(need[(k + 1) % HB.Panels], need[(k + HB.Panels - 1) % HB.Panels]), w = n > 0 ? Mathf.Max(need[k], 0.55f * n) : need[k]; lift[k] = w > lift[k] ? w : Mathf.Lerp(lift[k], w, 1 - Mathf.Exp(-16 * dt));
                b[HB.Panel + k].localRotation = Quaternion.LookRotation(HB.Around(k)) * Quaternion.Euler(-lift[k], 0, 0); float up = Mathf.InverseLerp(28, 80, lift[k]);   // co gối cao thì cạp váy cũng bị đùi đội lên
                b[HB.Panel + k].localPosition = HB.Hinge(k) - HB.Bind[HB.Skirt] + (Vector3.up * 0.050f + HB.Around(k) * 0.020f) * up;
            }
        }
        /// Mảnh váy k mở góc a có chạm đùi (từ hông A tới gối K) không.
        static bool Poke(int k, Vector3 u, float a, Vector3 A, Vector3 K)
        {
            var piv = HB.Hinge(k) - HB.Bind[HB.Skirt]; float s = Mathf.Sin(a * Mathf.Deg2Rad), c = Mathf.Cos(a * Mathf.Deg2Rad), r0 = new Vector2(piv.x, piv.z).magnitude; var ax = K - A; float L2 = Mathf.Max(ax.sqrMagnitude, 1e-5f);
            for (int j = 0; j < 3; j++)
            {
                float y = 0.120f + 0.050f * j, o = new Vector2(u.x * (0.190f + 0.015f * j), u.z * (0.162f + 0.015f * j)).magnitude - r0; var q = piv + u * (o * c + y * s) + Vector3.up * (o * s - y * c);
                for (int i = -1; i <= 1; i++) { var p = q + new Vector3(-u.z, 0, u.x) * (0.045f * i) - A; float h = Mathf.Clamp01(Vector3.Dot(p, ax) / L2), R = Mathf.Lerp(0.084f, 0.066f, h); if ((p - ax * h).sqrMagnitude < R * R) return true; }
            }
            return false;
        }

        void Pony(float dt)
        {
            var anchor = b[HB.Po1].position; var rest = anchor + b[HB.Head].rotation * new Vector3(0, -0.23f, -0.06f);
            ponyV += ((rest - ponyP) * (95f - 20f * fem) - ponyV * (8f - 3f * fem) + Vector3.down * 2f) * dt; ponyP += ponyV * dt;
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
            if (fem > 0.5f) Drape(1);
            var m = new Mesh { name = "crowd" }; smr.BakeMesh(m, true);
            var go = new GameObject("fan", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false); go.transform.localPosition = at; go.transform.localRotation = Quaternion.Euler(0, yawDeg, 0); go.transform.localScale = Vector3.one * H;
            go.GetComponent<MeshFilter>().sharedMesh = m; go.GetComponent<MeshRenderer>().sharedMaterial = smr.sharedMaterial;
            return go;
        }
    }
}
