using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    public enum Shot { Serve, Drive, Soft, Lob, Smash }
    /// Kiểu giao: vung quả lắc, thả nảy rồi đánh, trái tay, vòng ngang, lấy đà mạnh.
    public enum ServeStyle { Drive, Drop, Lob, Power }
    public enum Phase { ServePrep, Rally, PointOver, MatchOver }
    public enum Level { Easy, Normal, Pro }

    public struct HumanInput
    {
        public Vector2 move;     // cần Run, theo trục sân
        public int held;         // nút đang giữ: -1 không, 0 Drive, 1 Soft, 2 Lob
        public int released;     // nút vừa thả trong khung này
        public float power;      // 0..1
        public Vector2 aim;      // -1..1, x sang phải, y sâu hơn
        public Vector2 steer;    // cần chỉ hướng khi tự chạy: đổi được tới sát lúc chạm bóng
        public float keep;       // cú đã thả được chờ bóng thêm bao lâu, dành cho kiểu vuốt
        public static HumanInput None => new HumanInput { held = -1, released = -1 };
    }

    public class Agent
    {
        public int id, team, slot;     // slot 0/1 trong đội
        public bool human;
        public Skill skill = new Skill();
        public Vector2 from;            // chỗ đứng lúc đối thủ vừa đánh
        public Vector2 pos, vel, home;
        public float maxSpeed = 4.6f, accel = 17f;
        public Vector2 push;            // gia tốc hiện tại: lực chân tăng giảm dần, không bật tắt tức thì
        public bool settling;           // đang chỉnh lại chỗ đứng
        public float settled;           // đã đứng vào chỗ giao bóng được bao lâu
        public bool swinging;
        public Shot shot;
        public float contactIn;        // giây tới lúc chạm bóng
        public float swingTime;        // giây kể từ lúc bắt đầu vung
        public Vector3 contactPos;
        public bool backhand;
        public float recover;
        public float down;              // còn nằm sân bao lâu sau cú lao người
        public bool dive;               // bóng xa hoặc thấp quá tầm: bay người cứu
        public bool volley;             // đang vung cú vô-lê: chân không được vào bếp
        public float outFor = 9;        // hai chân đã ở ngoài bếp được bao lâu
        public float momentum;          // còn đà sau cú vô-lê: bước vào bếp là lỗi
        public bool atNet;
        public float power = 0.4f;
        public Vector2 aim;
        public bool hasAim;
        public ServeStyle serveStyle;
        public bool eager = true;       // quả này có lao vào đập không
    }

    public enum EvKind { Hit, Bounce, Net, Fault, Result, ServeReady, MatchOver, Whiff, Save, Drill, Coach, Super, Wall }
    public struct SimEvent
    {
        public EvKind kind;
        public int agent, team;
        public Shot shot;
        public Fault fault;
        public RallyResult result;
        public Vector3 pos;
        public float strength;
    }

    /// Toàn bộ trận đấu, không phụ thuộc hình ảnh: chạy được trong test và trên server.
    public partial class MatchSim
    {
        public const float Dt = BallPath.Dt;
        const float SwingLead = 0.26f, Reach = 1.2f, SmashY = 1.42f, MaxY = 2.55f;
        Shot lastShot;

        public readonly Rules rules;
        public readonly Agent[] agents = new Agent[4];
        /// Những người thật sự ra sân. Đánh đơn: chỉ người 0 và 2, hai người kia đứng tít ngoài xa.
        public readonly Agent[] squad; public readonly bool singles;
        public readonly List<BallSample> path = new List<BallSample>(700);
        public Phase phase;
        public float phaseTime;
        public Vector3 ballPos, ballVel;
        public bool ballInHand = true;
        public int responder = -1;
        public bool hasLanding;
        public Vector3 landing;
        public bool landingIn;
        public bool autoRun = true;
        public Level level;
        public int longestRally;
        public Action<SimEvent> onEvent;
        /// Người chơi đang nhắm: để giao diện vẽ vòng đích.
        public ref Vector3 aimTarget => ref pads[0].target;
        public ref bool aiming => ref pads[0].aiming;

        readonly System.Random rng, styleRng; int lastStyle = -1;
        int idx;
        /// Trạng thái nút của một người chơi thật. Người thứ hai chỉ có khi hai người chung một máy.
        class Pad { public float armedFor, armedPower; public int armedBtn = -1; public Vector2 armedAim; public bool aiming, shown, spent; public Vector3 target; public int ball = -1; }
        readonly Pad[] pads = { new Pad(), new Pad() }; int second = -1; Pad PadOf(Agent a) => pads[a.id == second ? 1 : 0];
        ref float armedFor => ref pads[0].armedFor; ref int armedBtn => ref pads[0].armedBtn; ref float armedPower => ref pads[0].armedPower; ref Vector2 armedAim => ref pads[0].armedAim; ref bool spent => ref pads[0].spent;
        /// Trao một chỗ trên sân cho người chơi thứ hai.
        public void AddSecond(int id) { second = id; var a = agents[id]; a.human = true; a.maxSpeed = agents[0].maxSpeed / agents[0].skill.speed * a.skill.speed; }
        bool duelPop; public bool Duel => second >= 0 && agents[second].team == 1; public int Second => second; public int Kind => singles ? Wire.Single : second == 1 ? Wire.Mates : Wire.Rivals; const float IdleAt = 0.32f;
        /// Vào trận giữa chừng với tỉ số cho sẵn.
        public void Begin(int a, int b, int serving)
        {
            rules.score[0] = a; rules.score[1] = b; for (int t = 0; t < 2; t++) rules.rightPlayer[t] = singles ? 0 : rules.score[t] % 2; rules.servingTeam = serving; rules.serverNumber = 1; rules.server = rules.rightPlayer[serving];
            foreach (var g in squad) { g.pos = SpotFor(g); g.vel = Vector2.zero; } EnterServe();
        }
        /// Thời tiết của trận, mặc định trời đẹp.
        public Weather air; float spinOn;   // spinOn: độ xoáy của quả bóng đang bay tới
        int plannedFor = -1; Vector2 planStand; bool planLeave; float thinkIn;

        readonly bool showcase;
        /// showcase = trận bốn cao thủ: hai đội ngang sức tuyệt đối, ưu tiên pha bóng dài và smash.
        public MatchSim(int target, Level level, bool humanPlays, int seed, Skill[] skills = null, bool showcase = false, bool singles = false, bool padel = false)
        {
            Court.padel = this.padel = padel;
            this.singles = singles;
            this.showcase = showcase;
            rng = new System.Random(seed); styleRng = new System.Random(seed ^ 0x5E4E);
            this.level = level;
            rules = new Rules(target, rng.Next(2), singles, padel);
            for (int i = 0; i < 4; i++)
                agents[i] = new Agent { id = i, team = i / 2, slot = i % 2, human = humanPlays && i == 0, skill = skills?[i] ?? new Skill() };
            squad = singles ? new[] { agents[0], agents[2] } : agents;
            for (int t = 0; t < 2; t++) rules.rightPlayer[t] = 0;
            rules.server = rules.rightPlayer[rules.servingTeam];
            foreach (var a in agents)
            {
                a.maxSpeed = TopSpeed(a);
                a.pos = singles && a.slot == 1 ? new Vector2(40, Court.SideSign(a.team) * 3) : SpotFor(a);
            }
            EnterServe();
        }

        float TopSpeed(Agent a)
        {
            float v = a.human ? 4.5f : Mate(a) ? 4.1f : level == Level.Easy ? 3.7f : level == Level.Normal ? 4.1f : 4.6f;
            return Mathf.Lerp(v, Mathf.Max(v, 4.6f), a.skill.edge) * a.skill.speed * (padel ? Padel.Run : 1);
        }

        public Agent Server => agents[rules.servingTeam * 2 + rules.server];
        public bool HumanServing => phase == Phase.ServePrep && Server.human;
        float R => (float)rng.NextDouble();
        float Gauss() => (R + R + R + R - 2f) * 0.87f;
        void Emit(SimEvent e) => onEvent?.Invoke(e);
        /// 0 = rất chuẩn, càng lớn càng dễ hỏng.
        float Sloppy(Agent a) => Mathf.Lerp(BaseSloppy(a), Mathf.Min(BaseSloppy(a), a.team == 1 && level == Level.Easy ? 0.36f : 0.24f), a.skill.edge) * a.skill.sloppy * (Under(a, Super.Wall) ? 0.4f : Under(a, Super.Dive) ? 0.7f : Under(a, Super.Wind) ? 0.55f : Under(a, Super.Magnet) ? 0.45f : a.team == 1 && superFor > 0 && On(Super.Honey) ? 1.8f : 1);
        bool Mate(Agent a) => (a.team == 0 || Duel) && !showcase && !singles;   // hai người thật khác đội: đồng đội máy hai bên như nhau
        float Eager(Agent a) => a.human ? 1f : Mate(a) ? 0.95f : (level == Level.Easy ? 0.35f : level == Level.Normal ? 0.5f : 0.75f) + 0.2f * a.skill.edge;
        public const float GetUp = 1.05f, QuickUp = 0.70f;   // giây từ lúc chạm bóng tới lúc chạy lại được
        float ReachOf(Agent a) => Reach + a.skill.reach + (Under(a, Super.Dive) ? 0.55f : Under(a, Super.Wall) ? 0.2f : Under(a, Super.Magnet) ? 0.45f : 0);
        float BaseSloppy(Agent a) => a.human ? 0.24f : Mate(a) ? (level == Level.Pro ? 0.34f : 0.44f)
            : (level == Level.Easy ? 0.60f : level == Level.Normal ? 0.43f : 0.30f) * (singles ? GameConfig.SoloShake[(int)level] : 1);
        float Pace(Agent a) => Mathf.Lerp(BasePace(a), Mathf.Max(BasePace(a), a.team == 1 && level == Level.Easy ? 0.84f : 0.97f), a.skill.edge) * a.skill.pace;
        float BasePace(Agent a) => a.human ? 1f : Mate(a) ? 0.92f : level == Level.Easy ? 0.76f : level == Level.Normal ? 0.92f : 1f;

        bool OnRight(Agent a) => padel && a.team == rules.servingTeam ? rules.ServeFromRight == (a == Server) : singles ? rules.ServeFromRight : rules.rightPlayer[a.team] == a.slot;

        Vector2 SpotFor(Agent a)
        {
            if (Seven) return a.slot == 1 ? new Vector2(40, a.pos.y) : new Vector2(Lane, a.team == 0 ? -6.6f : 2.75f);
            float s = Court.SideSign(a.team), rx = Court.RightX(a.team) * (OnRight(a) ? 1f : -1f);
            if (padel) return PadelSpot(a, s, rx);
            if (a.team == rules.servingTeam)
                return new Vector2(rx * (singles ? 0.6f : a == Server ? 1.1f : 1.7f), s * (Court.HalfL + 0.42f));
            bool recv = a.slot == rules.Receiver;
            return recv ? new Vector2(rx * 1.75f, s * (Court.HalfL + 0.55f)) : new Vector2(rx * 1.55f, s * (Court.Kitchen + 0.52f));
        }

        void EnterServe()
        {
            phase = Phase.ServePrep; phaseTime = 0; ballInHand = true; disputing = false;
            hasLanding = false; responder = -1; plannedFor = -1; foreach (var p in pads) { p.armedFor = 0; p.aiming = false; }
            rules.BeginRally();
            int st; do st = styleRng.NextDouble() < 0.2 ? (int)ServeStyle.Lob : new[] { 0, 1, 3 }[styleRng.Next(3)]; while (st == lastStyle); lastStyle = st; Server.serveStyle = padel ? ServeStyle.Drop : (ServeStyle)st;   // đa phần drive, thỉnh thoảng lốp, không lặp kiểu liền nhau
            foreach (var a in agents)
            {
                a.swinging = false; a.recover = 0; a.down = 0; a.momentum = 0; a.settled = 0; a.home = SpotFor(a);
                a.atNet = padel ? a.team == rules.servingTeam && a != Server : a.team != rules.servingTeam && a.slot != rules.Receiver;
            }
        }

        public void Step(HumanInput input) => Step(input, HumanInput.None);
        public void Step(HumanInput input, HumanInput other)
        {
            if (PickFrozen) return; phaseTime += Dt; SuperClock();
            HandleHumanButtons(pads[0], agents[0], input); if (second >= 0) HandleHumanButtons(pads[1], agents[second], other);
            if (pro == null || !ProClock()) switch (phase)
            {
                case Phase.ServePrep: StepServe(); break;
                case Phase.Rally: if (coach) StepCoach(); else if (drill && pro != null) StepPro(); else if (drill) StepDrill(); else StepRally(); break;
                case Phase.PointOver:
                    if (!ballInHand) AdvanceBall(false);
                    if (phaseTime > pointPause)
                    {
                        if (rules.Winner >= 0) { phase = Phase.MatchOver; phaseTime = 0; Emit(new SimEvent { kind = EvKind.MatchOver, team = rules.Winner }); }
                        else EnterServe();
                    }
                    break;
            }
            foreach (var a in squad) Move(a, a.human ? (a.id == second ? other : input).move : Vector2.zero);
            SeparatePartners();
            foreach (var a in squad) Kitchen(a);
        }

        // ---------- Luật bếp ----------
        /// Được trợ giúp giữ chân ngoài vạch: máy, và bạn ở mức Dễ, Vừa. Mức Khó thì tự lo.
        bool Assisted(Agent a) => !a.human || level != Level.Pro;
        /// Kịp đưa cả hai chân ra khỏi bếp trong t giây không.
        bool CanVolley(Agent a, float t) => !Court.InKitchen(a.pos) && a.outFor > 0.08f || (Court.VolleyLine - Mathf.Abs(a.pos.y)) / a.maxSpeed + 0.25f < t;
        /// Sau mỗi bước: chặn chân ở vạch, đếm thời gian ngoài bếp, bắt lỗi theo đà.
        void Kitchen(Agent a)
        {
            if (padel) { a.outFor += Dt; a.momentum = 0; return; }
            if (Assisted(a) && a.outFor > 0 && phase != Phase.ServePrep && (a.volley && a.swinging || a.momentum > 0) && Mathf.Abs(a.pos.y) < Court.VolleyLine && Mathf.Abs(a.pos.x) <= Court.HalfW + 0.12f)
            {
                float s = Court.SideSign(a.team), step = Mathf.Abs(a.pos.y) >= Court.Kitchen + Court.Foot ? 1.2f * Dt : 9f; a.pos.y = s * Mathf.Max(Court.Kitchen + Court.Foot + 0.01f, Mathf.Min(Court.VolleyLine, Mathf.Abs(a.pos.y) + step)); if (a.vel.y * s < 0) a.vel.y = 0;
            }
            bool inside = Court.InKitchen(a.pos); a.outFor = inside ? 0 : a.outFor + Dt; if (a.momentum <= 0) return;
            a.momentum -= Dt; if (inside && phase == Phase.Rally) { a.momentum = 0; End(1 - a.team, Fault.KitchenVolley, a.id); }
        }

        // ---------- Người chơi ----------
        void HandleHumanButtons(Pad p, Agent me, HumanInput input)
        {
            p.aiming = p.shown = false;
            if (!me.human) return;
            if (input.held < 0) p.spent = false; if (p.spent) input.held = -1; bool steer = input.steer.sqrMagnitude > 0.02f; if (steer) { input.aim = input.steer; if (p.armedFor > 0) p.armedAim = input.steer; if (me.swinging) me.aim = input.steer; }
            if (input.held >= 0)
            {
                p.armedBtn = input.held; p.armedPower = input.power; p.armedAim = input.aim; p.armedFor = 0.12f;
                p.aiming = true;
                p.target = phase == Phase.ServePrep ? ServeTarget(me, p.armedPower, p.armedAim) : AimPoint(me, Want(me, p.armedBtn), p.armedPower, p.armedAim);
            }
            else if (input.released >= 0)
            {   // thả tay trước khi bóng tới: cú đánh vẫn chờ sẵn một nhịp
                p.armedBtn = input.released; p.armedPower = input.power; p.armedAim = input.aim; p.armedFor = Mathf.Max(0.75f, input.keep);
                p.ball = -1; if (input.keep > 0 && phase == Phase.Rally) { p.ball = rules.hitCount; if (responder == me.id && rules.lastTeam != me.team) p.armedFor = 4; }   // vuốt: chờ đúng quả đang bay tới
            }
            else if (p.armedFor > 0) { p.armedFor -= Dt; if (p.ball >= 0 && (phase != Phase.Rally || rules.hitCount > p.ball && rules.lastTeam == me.team)) { p.armedFor = 0; p.ball = -1; } }
            if (!p.aiming && (steer || p.armedFor > 0))
            {   // chỉ hướng hoặc đang chờ bóng: vẫn cho thấy điểm nhắm
                var aim = steer ? input.steer : p.armedAim; p.target = phase == Phase.ServePrep ? ServeTarget(me, p.armedPower, aim) : AimPoint(me, Want(me, p.armedBtn), p.armedPower, aim);
            }
            p.shown = p.aiming || steer || p.armedFor > 0;
        }
        /// Có điểm nhắm để vẽ vòng trên sân.
        public ref bool aimShown => ref pads[0].shown; public bool Ready2 => second >= 0 && (pads[1].aiming || pads[1].armedFor > 0); public bool Aiming2 => second >= 0 && pads[1].shown; public Vector3 AimTarget2 => pads[1].target;
        static Shot BtnShot(int b) => b == 1 ? Shot.Soft : b == 2 ? Shot.Lob : Shot.Drive;

        // ---------- Giao bóng ----------
        void StepServe()
        {
            var sv = Server;
            ballPos = HandBall(sv); ballVel = Vector3.zero;
            sv.settled = (sv.pos - sv.home).magnitude < 0.25f ? sv.settled + Dt : 0;
            bool ready = phaseTime > 1.1f && sv.settled > 0 || phaseTime > 5f;
            if (sv.swinging)
            {
                sv.swingTime += Dt; sv.contactIn -= Dt;
                if (sv.contactIn <= 0) DoServe(sv);
                return;
            }
            if (!ready) return;
            if (sv.human)
            {
                var p = PadOf(sv); if (p.armedFor <= 0 || p.aiming) return;
                sv.power = p.armedPower; sv.aim = p.armedAim; p.armedFor = 0;
            }
            else
            {
                if (phaseTime < 1.7f || sv.settled < 1.0f && phaseTime < 5f) return;   // tới nơi, đưa bóng lên rồi mới giao
                sv.power = 0.35f + R * 0.4f; sv.aim = new Vector2(R * 1.4f - 0.7f, 0);
            }
            sv.swinging = true; sv.shot = Shot.Serve; sv.swingTime = 0; sv.backhand = false;
            sv.contactIn = ServeSwing(sv, out sv.contactPos);
        }
        /// Cú giao theo kiểu của từng người: vung bao lâu và chạm bóng ở đâu.
        float ServeSwing(Agent sv, out Vector3 at)
        {
            // chỗ chạm bóng theo người: x bên phải, y cao (luôn dưới thắt lưng), z phía trước
            Vector3 c; float t;
            switch (sv.serveStyle)
            {
                case ServeStyle.Drop: t = 0.86f; c = new Vector3(0.38f, 0.50f, 0.52f); break;
                case ServeStyle.Lob: t = 0.82f; c = new Vector3(0.30f, 0.66f, 0.58f); break;
                case ServeStyle.Power: t = 0.78f; c = new Vector3(0.32f, 0.72f, 0.66f); break;
                default: t = 0.70f; c = new Vector3(0.42f, 0.78f, 0.58f); break;
            }
            at = new Vector3(sv.pos.x + Court.RightX(sv.team) * c.x, c.y, sv.pos.y - Court.SideSign(sv.team) * c.z); return t;
        }

        static Vector3 HandBall(Agent a)
        {
            float s = Court.SideSign(a.team), r = Court.RightX(a.team);
            return new Vector3(a.pos.x + r * 0.26f, 0.88f, a.pos.y - s * 0.42f);
        }

        Vector3 ServeTarget(Agent a, float power, Vector2 aim)
        {
            int recv = rules.ReceivingTeam;
            bool right = rules.ServeFromRight;
            float side = Court.RightX(recv) * (right ? 1f : -1f);
            if (padel) return new Vector3(side * Mathf.Clamp(2.5f + aim.x * side * 1.7f, 0.6f, 4.4f), Court.BallR, Court.SideSign(recv) * Mathf.Lerp(4.6f, 6.35f, Mathf.Clamp01(power)));
            float x = Mathf.Clamp(side * Court.HalfW * 0.5f + aim.x * 1.15f, side > 0 ? 0.3f : -2.75f, side > 0 ? 2.75f : -0.3f);
            return new Vector3(x, Court.BallR, Court.SideSign(recv) * Mathf.Lerp(3.7f, 6.25f, Mathf.Clamp01(power)));
        }

        void DoServe(Agent a)
        {
            ballInHand = false;
            var tgt = ServeTarget(a, a.power, a.aim);
            float e = Sloppy(a) * (0.7f + a.power * 0.8f);
            tgt += new Vector3(Gauss() * e * 0.8f, 0, Gauss() * e);
            if (a.serveStyle == ServeStyle.Lob)
            {   // lốp: bóng vòng cao, rơi sâu về cuối ô
                tgt.z = Mathf.Sign(tgt.z) * Mathf.Lerp(Mathf.Abs(tgt.z), 5.7f, 0.5f);
                Launch(a, a.contactPos, tgt, 6.4f, 1.6f, Shot.Serve, 0, 4.4f);
            }
            else if (a.id == 0 && primed && On(Super.Rocket)) { primed = --rockets > 0; trick = 3f; tgt.x = Mathf.Sign(tgt.x) * Mathf.Clamp(Mathf.Abs(tgt.x), 0.5f, 2.5f); tgt.z = Mathf.Sign(tgt.z) * Mathf.Clamp(Mathf.Abs(tgt.z), 4.6f, 6.2f); Emit(new SimEvent { kind = EvKind.Super, agent = 0, strength = 1, pos = a.contactPos }); Launch(a, a.contactPos, tgt, 24f, 0.08f, Shot.Serve); }
            else Launch(a, a.contactPos, tgt, Mathf.Lerp(10.5f, 15f, a.power) * (a.serveStyle == ServeStyle.Power ? 1.1f : 1f) * Pace(a), 0.26f, Shot.Serve);
            a.swinging = false; a.recover = 0.35f;
            phase = Phase.Rally; phaseTime = 0;
        }

        // ---------- Pha bóng ----------
        void StepRally()
        {
            AdvanceBall(true);
            if (phase != Phase.Rally) return;
            if (rules.hitCount > 1 && GoneOut()) { End(1 - rules.lastTeam, Fault.Out); return; }
            if (thinkIn > 0) thinkIn -= Dt;

            foreach (var a in agents)
            {
                if (a.recover > 0) a.recover -= Dt;
                if (a.swinging)
                {
                    a.swingTime += Dt; a.contactIn -= Dt;
                    if (a.contactIn <= 0) Contact(a);
                    if (phase != Phase.Rally) return;
                    continue;
                }
                if (a.human) HumanSwing(a);
            }
            int recvTeam = 1 - rules.lastTeam;
            if (responder < 0 || agents[responder].team != recvTeam) return;
            if (GameConfig.PartnerCovers && !singles) Cover();
            var r = agents[responder];
            if (!r.human && !r.swinging && thinkIn <= 0)
            {
                Plan(r); if (lastShot == Shot.Smash && !drill && plan.shortage > (padel ? Padel.Beat : GameConfig.Beaten)) beaten = true;
                if (!planLeave && !beaten) TryStartAiSwing(r);
            }
            else if (r.human) Plan(r);
            PositionTeams();
        }

        float coverIn;
        /// Bạn không với tới hoặc chưa bấm nút mà bóng sắp qua: đồng đội chủ động đỡ thay.
        void Cover()
        {
            var h = agents[responder];
            if (!h.human || h.swinging || planLeave || rules.hitCount < 2 || (coverIn -= Dt) > 0) return;
            coverIn = 0.06f; var m = agents[h.id ^ 1]; if (m.swinging) return;
            var ho = BestIntercept(h); var mo = BestIntercept(m); if (mo.i < 0) return;
            var p = PadOf(h); bool cannot = ho.i < 0 || ho.shortage > 0.2f, idle = !m.human && !p.aiming && p.armedFor <= 0 && ho.i * Dt < IdleAt && !(awaiting && h.id == second);
            if (cannot && mo.shortage < (ho.i < 0 ? 9f : ho.shortage) - 0.05f || idle && mo.shortage < 0.03f) { responder = m.id; plannedFor = -1; thinkIn = 0; }
        }

        /// Bóng đã bay hẳn ra ngoài và không ai định đánh: bắt lỗi ngay, khỏi chờ rơi xuống.
        bool GoneOut()
        {
            if (padel || landingIn || !hasLanding || path[idx].bounces > 0 || Mathf.Sign(ballPos.z) == Court.SideSign(rules.lastTeam)) return false;
            if (Mathf.Abs(ballPos.x) < Court.HalfW + 0.25f && Mathf.Abs(ballPos.z) < Court.HalfL + 0.25f) return false;
            foreach (var a in agents) if (a.swinging) return false;
            if (ballPos.y > MaxY) return true; if (awaiting && responder == second) return false;   // khách ở xa: chưa biết có vuốt quả này không
            return responder < 0 || (agents[responder].human ? !PadOf(agents[responder]).aiming && PadOf(agents[responder]).armedFor <= 0 : planLeave || plan.i < 0);
        }

        void AdvanceBall(bool live)
        {
            if (idx + 1 >= path.Count) { if (live) End(1 - rules.lastTeam, Fault.DoubleBounce); return; }
            idx++;
            var s = path[idx];
            ballPos = s.pos; ballVel = s.vel;
            // điểm xong rồi thì bóng vẫn nảy tiếp trên hình nhưng im tiếng, khỏi dồn dập
            bool quiet = phase == Phase.PointOver || phase == Phase.MatchOver;
            if (!quiet && s.mark == BallMark.Net) Emit(new SimEvent { kind = EvKind.Net, pos = s.pos });
            if (s.mark == BallMark.Bounce)
            {
                if (!quiet) Emit(new SimEvent { kind = EvKind.Bounce, pos = s.pos, strength = Mathf.Clamp01(s.vel.y / 5f) });
                if (!live) return;
                if (!bounced) { bounced = true; firstBounce = s.pos; }
                int bad = rules.OnBounce(s.pos, out var f);
                hasLanding = false;
                if (bad >= 0) End(1 - bad, f);
            }
            if (padel && s.walls != path[idx - 1].walls) TouchWall(s, live);
        }

        // ---------- Cãi nhau bóng trong hay ngoài ----------
        /// Bật cho vui khi chơi thật; chỉ là diễn, điểm vẫn theo chỗ bóng rơi.
        public bool drama;
        public const float Verdict = 4.0f;      // lúc trọng tài chốt
        public bool disputing; public int disputes, disputeKind; public Vector3 disputeSpot; public bool disputeIn;
        public readonly int[] speaker = new int[2];   // người cãi chính của mỗi đội
        public int disputeHitter;                     // đội đánh quả này: luôn bảo bóng trong
        int calm; Vector3 firstBounce; bool bounced;
        /// Độ lệch của điểm rơi so với vạch: dương là trong sân.
        public static float Inside(Vector3 p) => Mathf.Min(Court.HalfW + Court.BallR - Mathf.Abs(p.x), Court.HalfL + Court.BallR - Mathf.Abs(p.z));
        void Dispute(Fault f)
        {
            calm++; disputing = false; if (!drama || rules.Winner >= 0 || disputes >= 2 || calm < (disputes == 0 ? 3 : 8)) return;
            if (f != Fault.Out && f != Fault.DoubleBounce || f == Fault.DoubleBounce && !bounced) return;
            var spot = bounced ? firstBounce : landing; if (Mathf.Abs(Inside(spot)) > 0.42f || styleRng.NextDouble() > 0.6) return;
            disputing = true; disputes++; calm = 0; disputeSpot = new Vector3(spot.x, 0, spot.z); disputeIn = f == Fault.DoubleBounce; disputeKind = styleRng.Next(4); disputeHitter = rules.lastTeam; pointPause = 6.0f;
            float x = Mathf.Clamp(spot.x * 0.55f, -1.7f, 1.7f);
            for (int t = 0; t < 2; t++)
            {
                float s = Court.SideSign(t), side = t == 0 ? -1 : 1; var a = agents[t * 2]; var b = agents[t * 2 + 1]; if (Mathf.Abs(b.pos.x - x) + Mathf.Abs(b.pos.y) * 0.5f < Mathf.Abs(a.pos.x - x) + Mathf.Abs(a.pos.y) * 0.5f) (a, b) = (b, a);
                speaker[t] = a.id; a.home = new Vector2(x + side * 0.9f, s * 0.95f);
                // đồng đội: bên nhận chạy ra chỗ bóng rơi chỉ xuống sân, bên kia đứng chống hông sau lưng bạn mình
                if (t == disputeHitter) b.home = new Vector2(x + side * 2.3f, s * 1.5f);
                else b.home = new Vector2(spot.x - Mathf.Sign(spot.x) * 0.35f, spot.z + s * 0.75f);   // đứng sau chỗ bóng rơi, tránh xa người đang cãi ở lưới
            }
        }

        /// Nghỉ giữa hai pha: bóng ra ngoài hoặc hỏng thì ngắn, ăn điểm đẹp thì dài hơn.
        public float pointPause = 2.2f;
        void End(int winner, Fault f, int by = -1)
        {
            if (coach) { if (pick != null) pickOdd = true; else Rule(Mark.Kitchen); return; } if (drill && pro != null) { ProScore(Mark.Kitchen); Refeed(); return; } if (drill) { Miss(); return; }
            pointPause = f == Fault.DoubleBounce ? 2.2f : 1.5f; rules.onServe = rules.hitCount == 1 && f != Fault.DoubleBounce;
            int servedBy = rules.servingTeam; if (!padel) Judge(winner, f, by);
            longestRally = Mathf.Max(longestRally, rules.hitCount);
            Emit(new SimEvent { kind = EvKind.Fault, agent = by, team = 1 - winner, fault = f, pos = ballPos });
            if (winner == 0) Charge(Worn(Trait.Point) ? 3 : 1); var res = rules.EndRally(winner);
            phase = Phase.PointOver; phaseTime = 0; hasLanding = false; responder = -1; foreach (var p in pads) p.armedFor = 0;
            foreach (var a in agents) { a.swinging = false; a.home = a.pos; }
            Dispute(f); Emit(new SimEvent { kind = EvKind.Result, team = winner, result = res, agent = servedBy, fault = f });
        }

        bool Hittable(BallSample s, int team)
        {
            if (Mathf.Sign(s.pos.z) != Court.SideSign(team) || Mathf.Abs(s.pos.z) < 0.12f) return false;
            if (padel && Padel.Outside(s.pos)) return false;
            int b = s.bounces;
            // path đếm từ lúc đánh; nảy đầu có thể đã xảy ra
            return b == 1 || (b == 0 && rules.VolleyAllowed);
        }

        void HumanSwing(Agent a)
        {
            var p = PadOf(a); if (p.armedFor <= 0 || a.recover > 0.12f || rules.lastTeam == a.team || rules.lastTeam < 0 || agents[a.id ^ 1].swinging) return;
            // bóng của đồng đội: chỉ cắt khi thật gần
            float reach = responder == a.id ? ReachOf(a) + 0.25f : 0.95f;
            float best = float.MaxValue; int bi = -1;
            int look = Mathf.RoundToInt(0.42f / Dt);
            for (int i = 1; i <= look && idx + i < path.Count; i++)
            {
                var s = path[idx + i];
                if (s.bounces > 1) break;
                if (!Hittable(s, a.team) || s.pos.y < 0.16f || s.pos.y > MaxY) continue;
                // trợ lực: đang trong bếp thì chờ bóng nảy, tránh lỗi oan (trừ mức Pro)
                if (s.bounces == 0 && level != Level.Pro && !CanVolley(a, i * Dt)) continue; if (OverHead(a, s)) continue;
                var feet = a.pos + Vector2.ClampMagnitude(a.vel, 3f) * Mathf.Min(i * Dt, 0.25f);
                float d = (new Vector2(s.pos.x, s.pos.z) - feet).magnitude;
                if (d > reach) continue; if (WaitForGlass(a, s)) { p.armedFor = Mathf.Max(p.armedFor, 0.15f); continue; }
                float score = Mathf.Abs(d - 0.6f) + Mathf.Abs(s.pos.y - 0.95f) * 0.35f + (i * Dt < 0.1f ? 0.3f : 0f);
                // giữ Drive khi bóng bổng: chờ đúng tầm cao để đập
                if (p.armedBtn == 0 && CanSmash(a, s)) score = Mathf.Abs(s.pos.y - 2.15f) * 0.4f - 1f;
                if (score < best) { best = score; bi = i; }
            }
            if (bi < 0) return;
            // còn sớm mà bóng đang tới gần hơn thì chờ thêm
            if (bi * Dt > SwingLead + 0.02f) return;
            a.power = p.armedPower; a.aim = p.armedAim; a.hasAim = true;
            StartSwing(a, Want(a, p.armedBtn), bi);
            p.armedFor = 0;
        }

        void StartSwing(Agent a, Shot shot, int ahead)
        {
            var s = path[idx + ahead];
            a.swinging = true; a.swingTime = 0; a.contactIn = ahead * Dt; a.contactPos = s.pos;
            a.volley = s.bounces == 0; { var feet = a.pos + Vector2.ClampMagnitude(a.vel, 4f) * a.contactIn; float far = (new Vector2(s.pos.x, s.pos.z) - feet).magnitude; a.dive = !drill && s.pos.y < 1.15f && a.contactIn > 0.16f && far > (Under(a, Super.Dive) ? 0.95f : 1.12f) && Mathf.Abs(s.pos.z) > Court.Kitchen; }
            a.shot = shot == Shot.Drive && CanSmash(a, s) ? Shot.Smash : shot;
            a.backhand = (s.pos.x - a.pos.x) * Court.RightX(a.team) < -0.08f && s.pos.y < 1.6f;
        }

        /// Người chơi được nới tầm: thấp hơn và sâu hơn một chút vẫn đập được.
        bool CanSmash(Agent a, BallSample s) => !OverHead(a, s) && s.pos.y >= (a.human ? 1.28f : SmashY) && s.pos.y <= MaxY && Mathf.Abs(s.pos.z) < (a.human ? 6.6f : 5.6f) * (padel ? 1.3f : 1);
        /// Lốp sâu qua đầu: từ chỗ đứng lúc đối thủ đánh phải lùi quá xa thì không kịp ra sau bóng mà đập, đành quay lưng chạy về chờ bóng nảy.
        bool OverHead(Agent a, BallSample s) => lastShot == Shot.Lob && !drill && s.bounces == 0 && Mathf.Abs(s.pos.z) - Mathf.Abs(a.from.y) > GameConfig.LobOver * (padel ? 1.5f : 1);
        /// Bị đập quá tầm: không đuổi theo vô vọng, chỉ với vợt theo bóng (hình ảnh lo phần với).
        public bool beaten; public int PathAt => idx;
        /// Bóng đang tới đủ cao để bạn đập: giao diện bật sáng nút Mạnh.
        public bool SmashChance => SmashFor(0);
        public bool SmashFor(int id) => puppet ? wireSmash[id] : phase == Phase.Rally && responder == id && agents[id].human && !agents[id].swinging && plannedFor == id && !planLeave && plan.i >= 0 && plan.shortage <= 0.05f && idx + plan.i < path.Count && CanSmash(agents[id], path[idx + plan.i]);

        /// Còn bao lâu người này phải chạm bóng (9 = chưa phải lượt): để hình ảnh biết lúc nào phải quay lại thế thủ.
        public float HitIn(int id) => puppet ? wireHit[id] : agents[id].swinging ? agents[id].contactIn : phase == Phase.Rally && responder == id && plannedFor == id && !planLeave && plan.i >= 0 ? plan.i * Dt : 9f;

        struct Option { public int i; public Vector2 stand; public float shortage, cost; }

        Option BestIntercept(Agent a, int first = 6)
        {
            var best = new Option { i = -1, cost = float.MaxValue, shortage = 9f };
            float s = Court.SideSign(a.team), rx = Court.RightX(a.team);
            for (int i = first; idx + i < path.Count; i += 4)
            {
                var b = path[idx + i];
                if (b.bounces > 1) break;
                if (!Hittable(b, a.team) || b.pos.y < 0.28f || b.pos.y > MaxY) continue;
                float t = i * Dt;
                // đứng lệch để đánh thuận tay; bóng lệch hẳn bên trái thì trái tay
                float off = (b.pos.x - a.pos.x) * rx < -0.35f ? -0.5f : 0.55f;
                var stand = new Vector2(b.pos.x - rx * off, b.pos.z + s * 0.38f);
                bool volley = b.bounces == 0;
                if (volley && Mathf.Abs(stand.y) < Court.VolleyLine) stand.y = s * Court.VolleyLine;
                if (volley && !CanVolley(a, t) || OverHead(a, b)) continue;
                if (Mathf.Abs(stand.y) < 0.45f) stand.y = s * 0.45f; if (padel) stand = Padel.Stay(stand);
                float gap = (new Vector2(b.pos.x, b.pos.z) - stand).magnitude;
                if (gap > ReachOf(a)) continue;
                float dist = Mathf.Max(0, (stand - a.pos).magnitude - (ReachOf(a) - gap) * 0.45f);
                float shortage = Mathf.Max(0, dist / a.maxSpeed + 0.12f + Mathf.Max(0, a.down) - t);
                float ideal = volley ? 1.25f : 0.8f;
                float cost = shortage * 12f + Mathf.Abs(b.pos.y - ideal) * 0.55f + t * 0.35f + dist * 0.06f + (lastShot == Shot.Lob && !drill && !volley && b.vel.y > 0 ? 0.9f : 0) + GlassCost(b, s);   // bóng lốp nảy cao: chờ rơi xuống ngang hông mới đánh
                // kịp tới thì ưu tiên đập bóng cao thay vì chờ bóng rơi xuống
                if (a.eager && shortage <= 0 && CanSmash(a, b)) cost = Mathf.Abs(b.pos.y - 2.15f) * 0.5f + t * 0.35f + dist * 0.06f - 1.1f;
                if (cost < best.cost) best = new Option { i = i, stand = stand, cost = cost, shortage = shortage };
            }
            return best;
        }

        Option plan;
        void Plan(Agent a)
        {
            plan = BestIntercept(a);
            plannedFor = a.id; planStand = plan.i >= 0 ? plan.stand : a.pos;
        }

        void TryStartAiSwing(Agent a)
        {
            if (plan.i < 0 || a.recover > 0.05f) return;
            if (plan.i * Dt > SwingLead) return;
            var b = path[idx + plan.i];
            ChooseShot(a, b, out var shot, out a.power); if (Seven && (shot == Shot.Lob || shot == Shot.Soft && agents[0].pos.y < -4 && b.pos.y > 0.7f && R < 0.7f)) shot = Shot.Drive;
            a.hasAim = false;
            StartSwing(a, shot, plan.i);
        }

        void ChooseShot(Agent a, BallSample b, out Shot shot, out float power)
        {
            float depth = Mathf.Abs(b.pos.z), y = b.pos.y, r = R;
            power = 0.35f + R * 0.35f; if (padel) { ChoosePadel(a, b, out shot, ref power); return; }
            if (CanSmash(a, b) && rules.hitCount > 2) { shot = Shot.Smash; power = 0.65f + R * 0.35f; return; }
            if (rules.hitCount > 2)
            {   // bị đẩy ra sau vạch cuối sân thì hay lốp trả để có giờ về; hai đối thủ đứng sát lưới thì thỉnh thoảng lốp qua đầu
                int o = (1 - a.team) * 2; bool up = Mathf.Abs(agents[o].pos.y) < 3.7f && (singles || Mathf.Abs(agents[o + 1].pos.y) < 3.7f); float l = R;
                if (depth > 6.9f && l < 0.45f || up && y < 1.1f && l < GameConfig.LobOften) { shot = Shot.Lob; power = 0.45f + R * 0.5f; return; }
            }
            if (showcase && rules.hitCount > 2) { shot = y > 0.95f && depth < 3.6f ? (r < 0.78f ? Shot.Drive : Shot.Soft) : r < 0.40f ? Shot.Drive : r < 0.84f ? Shot.Soft : Shot.Lob; return; }
            if (rules.hitCount == 1) { shot = r < 0.8f ? Shot.Drive : Shot.Lob; return; }
            if (rules.hitCount == 2) { shot = r < 0.55f ? Shot.Soft : Shot.Drive; return; }
            if (depth < 3.6f)
            {
                if (y < 0.95f) shot = r < 0.72f ? Shot.Soft : r < 0.82f ? Shot.Lob : Shot.Drive;
                else shot = r < 0.62f ? Shot.Drive : r < 0.95f ? Shot.Soft : Shot.Lob;
                return;
            }
            shot = r < 0.5f ? Shot.Drive : r < 0.88f ? Shot.Soft : Shot.Lob;
        }

        void Contact(Agent a)
        {
            a.swinging = false; a.recover = 0.34f; a.momentum = 0;
            if (a.dive) { a.down = Under(a, Super.Dive) ? QuickUp : GetUp; a.recover = a.down; a.vel = Vector2.ClampMagnitude(new Vector2(a.contactPos.x, a.contactPos.z) - a.pos, 1) * 1.9f; }
            var bxz = new Vector2(ballPos.x, ballPos.z);
            float d = (bxz - a.pos).magnitude;
            if (d > ReachOf(a) + 0.12f || rules.lastTeam == a.team)
            {
                Emit(new SimEvent { kind = EvKind.Whiff, agent = a.id, team = a.team });
                return;   // vung hụt thì không tính là vô-lê
            }
            if (rules.bounces == 0 && rules.hitCount > 1) a.momentum = 0.45f;
            if (pro != null && drill && a.human) spent = true;   // bài tập: mỗi quả phải bấm lại, giữ nút mãi không tính
            if (Wall) { HitWall(a); return; } if (pick != null) { Strike(a); return; }
            var target = Target(a, a.shot, a.power, a.aim, a.hasAim);
            float stretch = Mathf.Clamp01((d - 0.75f) / 0.55f), low = Mathf.Clamp01((0.35f - ballPos.y) * 4f);
            float incoming = Mathf.Clamp01(ballVel.magnitude / 16f);
            if (a.skill.alt)
            {
                bool hard = rules.hitCount > 1 && (stretch > 0.45f || incoming > 0.85f || (a.pos - a.from).magnitude > 2.3f);
                if (hard) Emit(new SimEvent { kind = EvKind.Save, agent = a.id, team = a.team, pos = ballPos });
                float g = a.skill.edge; stretch *= 1 - 0.7f * g; low *= 1 - 0.7f * g; incoming *= 1 - 0.65f * g;
            }
            if (coachDemo) target = new Vector3(drillTarget.x, Court.BallR, drillTarget.z);
            float e = (coachDemo ? 0 : coach ? 0.35f : drill && pro != null ? 0.45f : 1) * Sloppy(a) * (0.7f + stretch * 1.7f + low * 0.9f + incoming * 1.3f + a.power * 0.7f);
            if (rules.hitCount > 0) e *= 1 + spinOn; if (showcase && lastShot == Shot.Smash) e *= 1.7f;
            float pull = a.team == 1 && !a.human && agents[0].human && rules.lastTeam == 0 && rules.hitCount > 1 && byHuman ? Mathf.Clamp01((Mathf.Abs(a.pos.x - a.from.x) - 0.5f) / 1.3f) : 0;
            if (Duel && rules.hitCount > 1)
            {   // hai người thật đấu nhau: bị kéo chạy xa thì đánh hỏng hoặc bổng, bên nào cũng như bên nào
                pull = Mathf.Clamp01((Mathf.Abs(a.pos.x - a.from.x) - 0.5f) / 1.3f); e *= GameConfig.DuelShake * (1 + GameConfig.DuelPull * pull); duelPop = R < 0.10f + 0.30f * pull; pull = 0;
            }
            if (padel) e *= PadelShake(a, d);
            e *= 1 + (singles ? GameConfig.SoloPull[(int)level] : GameConfig.PullGain) * pull; byHuman = a.human;
            var (speed, margin) = Speeds(a.shot, a.power); float top = 0; Infuse(a, ref target, ref speed, ref margin, ref e, ref top); if (a.id == 0) Charge(a.shot == Shot.Smash ? Worn(Trait.Smash) ? 4 : 2 : 1);
            target += new Vector3(Gauss() * e * 1.5f * (a.human && a.hasAim ? padel ? Padel.Steady : GameConfig.AimSteady : 1), 0, Gauss() * e * 2.0f);
            if (lastShot == Shot.Smash) e *= 1.4f - 0.4f * a.skill.edge;   // đỡ cú đập rất khó
            bool net = showcase && GameConfig.NetPush > 0 && rules.hitCount > 2 && Mathf.Abs(ballPos.z) < 3.8f && (a.shot == Shot.Soft || a.shot == Shot.Drive);
            margin += Gauss() * e * (a.shot == Shot.Lob ? 0.1f : padel ? Padel.NetRisk : 0.42f) * (net ? GameConfig.NetShake : 1); if (net) margin -= 0.05f;
            // đối thủ đỡ bóng hay bị nẩy bổng, ngắn: cơ hội cho bạn đập
            if (a.team == 1 && !a.human && !Duel && agents[0].human && rules.hitCount > 2 && a.shot != Shot.Lob && a.shot != Shot.Smash && R < (Seven ? 0.03f : padel ? Padel.Pop[(int)level] : singles ? GameConfig.SoloPop[(int)level] : level == Level.Easy ? 0.62f : level == Level.Normal ? 0.36f : 0.24f) * (1f - 0.6f * a.skill.edge))
            { target.z = Court.SideSign(0) * (3.6f + R * 1.5f); speed = 7f; margin = 1.0f + R * 0.7f; }
            if (duelPop) { duelPop = false; if (a.shot != Shot.Lob && a.shot != Shot.Smash) { target.z = Mathf.Sign(target.z) * (3.6f + R * 1.5f); speed = 7f; margin = 1.0f + R * 0.7f; } }
            // thỉnh thoảng thả bóng nhẹ bị bổng: cơ hội cho đối thủ đập
            if (a.shot == Shot.Soft && !a.human && R < (net ? GameConfig.NetPop : Seven ? 0.03f : showcase ? 0.17f : 0.16f * (1f - a.skill.edge))) { margin += 0.7f + R * 0.5f; net = false; }
            Launch(a, ballPos, target, speed * Pace(a), margin, a.shot, net ? GameConfig.NetPush : 0, top);
        }

        /// Điểm nhắm bên sân đối thủ.
        Vector3 Target(Agent a, Shot shot, float power, Vector2 aim, bool aimed)
        {
            int opp = 1 - a.team;
            if (padel) return PadelTarget(a, opp, shot, power, aim, aimed);
            float s = Court.SideSign(opp), depth;
            switch (shot)
            {
                case Shot.Soft: depth = 1.35f + power * 0.55f; break;
                case Shot.Lob: depth = 5.3f + power * 0.7f; break;
                case Shot.Smash: depth = 4.1f + power * 1.1f; break;
                default: depth = 4.9f + power * 1.1f; break;
            }
            float x;
            if (aimed)
            {
                x = aim.sqrMagnitude < 0.02f ? (Seven ? Lane : coach || pro != null ? 0 : OpenWing(opp, depth)) : aim.x * GameConfig.AimWide;
                depth = Mathf.Clamp(depth + aim.y * 1.0f, 0.75f, 6.45f);
            }
            else x = R < (singles ? GameConfig.SoloOpen[(int)level] : 0.55f) + 0.33f * a.skill.edge ? OpenSpot(a, opp, depth) : (R * 2f - 1f) * 2.3f;
            if (Seven) x = aimed ? Mathf.Clamp(Lane + aim.x * 1.25f, 0.3f, 2.75f) : Lane + (R * 2 - 1) * 1.1f;
            return new Vector3(Mathf.Clamp(x, -2.8f, 2.8f), Court.BallR, s * depth);
        }

        /// Bạn không chỉ hướng: chọn cánh trống hơn thay vì luôn vào giữa hai đối thủ. Giữ cánh đang chọn để vòng nhắm không nhảy qua lại.
        bool byHuman;   // cú vừa rồi là của bạn
        float wing;
        float OpenWing(int opp, float depth)
        {
            float best = -1; float W = GameConfig.WingWide * Wide, pick = 0;
            foreach (float x in new[] { -W, 0f, W })
            {
                var p = new Vector2(x, Court.SideSign(opp) * depth);
                float d = Mathf.Min((agents[opp * 2].pos - p).magnitude, (agents[opp * 2 + 1].pos - p).magnitude) + Mathf.Abs(x) * 0.45f + (x == wing ? 0.3f : 0);
                if (d > best) { best = d; pick = x; }
            }
            return wing = pick;
        }

        float OpenSpot(Agent a, int opp, float depth)
        {
            float best = -1, bx = 0;
            for (float x = -2.4f * Wide; x <= 2.41f * Wide; x += 0.6f * Wide)
            {
                var p = new Vector2(x, Court.SideSign(opp) * depth);
                float d = Mathf.Min((agents[opp * 2].pos - p).magnitude, (agents[opp * 2 + 1].pos - p).magnitude) - Mathf.Abs(x - ballPos.x) * 0.08f;
                if (d > best) { best = d; bx = x; }
            }
            return bx;
        }

        float bendTo;
        void Launch(Agent a, Vector3 from, Vector3 target, float speed, float margin, Shot shot, float push = 0, float top = 0)
        {
            if (padel) { if (a.human && rules.hitCount > 0 && path[idx].walls > 0) offGlass++; } else NoteHit(a, from, shot); var fault = rules.OnHit(a.team, Court.InKitchen(a.pos) || a.outFor < 0.05f);
            var v = BallPath.SolveOverNet(from, target, speed, margin, top > 0 ? top : shot == Shot.Lob ? 5.2f : 3.6f, push);
            BallPath.Compute(from, v, path, 5, air.Push + bend, air.Bounce * dead);
            for (int k = 0; k < 2 && bend != Vector3.zero; k++)
            {   // bóng cong: nhắm lệch để vẫn rơi đúng chỗ đã chọn, nảy lên mới chạy ra ngoài
                float want = k == 0 ? target.x : bendTo; bendTo = want; foreach (var smp in path) if (smp.mark == BallMark.Bounce) { target.x -= smp.pos.x - want; break; }
                v = BallPath.SolveOverNet(from, target, speed, margin, 3.6f, push); BallPath.Compute(from, v, path, 5, air.Push + bend, air.Bounce * dead);
            }
            if (air.wind != 0 && bend == Vector3.zero)
            {   // ai cũng biết đánh bù gió, nhưng bù không hết
                foreach (var smp in path) if (smp.mark == BallMark.Bounce) { target.x -= (smp.pos.x - target.x) * Weather.Correct; break; }
                v = BallPath.SolveOverNet(from, target, speed, margin, top > 0 ? top : shot == Shot.Lob ? 5.2f : 3.6f, push); BallPath.Compute(from, v, path, 5, air.Push, air.Bounce * dead);
            }
            spinOn = (shot == Shot.Smash ? 0 : a.skill.spin) + trick; float late = trick * 0.07f + chill; trick = chill = 0; Snake(); dead = 1; bend = Vector3.zero;
            idx = 0; bounced = false; ballPos = from; ballVel = v; lastShot = shot;
            if (a.team == 1 && !padel) NoteChance();
            Emit(new SimEvent { kind = EvKind.Hit, agent = a.id, team = a.team, shot = shot, pos = from, strength = Mathf.Clamp01(v.magnitude / 18f) });
            if (fault != Fault.None) { End(1 - a.team, fault, a.id); return; }

            hasLanding = false;
            foreach (var smp in path)
                if (smp.mark == BallMark.Bounce) { landing = smp.pos; hasLanding = true; break; }
            bool serve = rules.hitCount == 1, wallFirst = padel && WallFirst();
            landingIn = hasLanding && !wallFirst && Mathf.Sign(landing.z) != Court.SideSign(a.team) &&
                (serve ? Court.InServiceBox(landing, 1 - a.team, rules.ServeFromRight) : rules.In(landing));

            // ai đỡ quả này
            int o = (1 - a.team) * 2;
            if (serve) responder = o + rules.Receiver;
            else
            {
                float c0 = BestIntercept(agents[o]).cost, c1 = BestIntercept(agents[o + 1]).cost;
                // hai người gần ngang nhau thì ai đứng cùng phía bóng rơi đỡ
                float lx = hasLanding ? landing.x : ballPos.x;
                float side = Mathf.Clamp((Mathf.Abs(agents[o].pos.x - lx) - Mathf.Abs(agents[o + 1].pos.x - lx)) * 0.35f, -0.6f, 0.6f);
                c0 += side;
                responder = c0 <= c1 ? o : o + 1;
            }
            var r = agents[responder];
            plannedFor = -1; coverIn = 0.1f; foreach (var g in agents) { g.from = g.pos; g.eager = R < Eager(g); }

            thinkIn = Mate(r) ? 0.17f : level == Level.Easy ? 0.28f : level == Level.Normal ? 0.18f : 0.11f;
            if (shot == Shot.Smash) thinkIn += 0.05f;
            thinkIn = thinkIn * r.skill.react + late;
            beaten = false; if (shot == Shot.Smash && !drill && landingIn) { var way = BestIntercept(r, r.human ? 6 : Mathf.Max(6, Mathf.CeilToInt(thinkIn / Dt))); beaten = way.i < 0 || way.shortage > (padel ? Padel.Beat : GameConfig.Beaten); }   // tính cả nhịp phản xạ
            // bóng rõ ràng ra ngoài thì để yên
            float over = hasLanding ? Mathf.Max(Mathf.Abs(landing.x) - Court.HalfW, Mathf.Max(Mathf.Abs(landing.z) - Court.HalfL, Seven ? -landing.x : -9)) : 0;
            if (wallFirst) over = 1;
            float judge = Mathf.Lerp(0.25f + Sloppy(r) * 0.8f, 0.08f, r.skill.edge);
            planLeave = !landingIn && (over > judge || (over > 0.05f && R < 0.5f));

            if (padel) { PadelShift(a, o, shot, serve); return; }
            // đội vừa đánh: sau cú thứ ba hoặc cú trả giao thì lên lưới
            if (rules.hitCount == 2) a.atNet = true;
            if (rules.hitCount >= 3)
            {
                bool advance = shot == Shot.Soft || shot == Shot.Lob || Mathf.Abs(a.pos.y) < 4.5f;
                if (advance) { agents[a.team * 2].atNet = true; agents[a.team * 2 + 1].atNet = true; }
            }
            if (shot == Shot.Lob) { agents[o].atNet = false; agents[o + 1].atNet = false; }
        }

        void PositionTeams()
        {
            foreach (var a in squad)
            {
                if (a.id == responder && plannedFor == a.id && !planLeave) { a.home = beaten ? a.pos : planStand; continue; }
                float s = Court.SideSign(a.team);
                if (singles)
                {
                    if (Seven) { float lx = Mathf.Clamp(hasLanding ? landing.x : ballPos.x, 0, 3); a.home = new Vector2(Lane + (lx - Lane) * 0.3f, s * (a.atNet ? Court.Kitchen + 0.55f : Court.HalfL - 0.1f)); continue; }
                    // một mình giữ cả sân: về giữa góc bóng có thể tới, ở lưới thì lệch theo bóng, cuối sân thì hơi lệch ngược lại
                    float bx = Mathf.Clamp(hasLanding ? landing.x : ballPos.x, -3f, 3f); a.home = new Vector2(bx * (a.atNet ? 0.36f : -0.06f), s * (a.atNet ? Court.Kitchen + 0.6f : Court.HalfL - 0.2f)); continue;
                }
                if (padel) { PadelHome(a, s); continue; }
                var mate = agents[a.id ^ 1];
                bool chase = mate.id == responder && plannedFor == mate.id && !planLeave;   // đồng đội đang đuổi bóng: chiếm phía còn lại
                float mx = chase ? planStand.x : mate.pos.x, gapX = a.pos.x - mx;
                bool leftSide = Mathf.Abs(gapX) > 0.35f ? gapX < 0 : mate.pos.x != a.pos.x ? a.pos.x < mate.pos.x : a.id < mate.id;
                float focus = Mathf.Clamp(hasLanding ? landing.x : ballPos.x, -3f, 3f);
                float x = (leftSide ? -1.45f : 1.45f) + focus * 0.28f;
                float z = a.atNet ? Court.Kitchen + 0.5f : Court.HalfL + 0.1f;
                if (chase) x = leftSide ? Mathf.Min(x, mx - 1.5f) : Mathf.Max(x, mx + 1.5f);
                x = Mathf.Clamp(x, -3.4f, 3.4f);
                a.home = new Vector2(x, s * z);
            }
        }

        void Move(Agent a, Vector2 stick)
        {
            if (a.down > 0)
            {   // đang nằm sân: trượt thêm một đoạn rồi mới chống tay dậy, không chạy ngay được
                a.down -= Dt; a.push = Vector2.zero; a.vel *= Mathf.Exp(-6 * Dt); bool outside = Mathf.Abs(a.pos.y) >= Court.VolleyLine; a.pos += a.vel * Dt; float sd = Court.SideSign(a.team);
                a.pos = new Vector2(Mathf.Clamp(a.pos.x, -SideRoom, SideRoom), Mathf.Clamp(a.pos.y * sd, outside ? Court.VolleyLine : 0.42f, BackRoom) * sd); return;
            }
            Vector2 want;
            float top = a.maxSpeed;
            if (a.human && stick.sqrMagnitude > 0.02f && phase == Phase.Rally) want = Vector2.ClampMagnitude(stick, 1f) * (top * 1.05f);
            else if (a.human && !autoRun && phase == Phase.Rally && !(coach && !live)) want = Vector2.zero;
            else
            {
                var d = a.home - a.pos;
                float walk = phase == Phase.ServePrep ? 3.4f : phase == Phase.Rally ? (a.id == responder ? top : top * Mathf.Lerp(0.8f, 1, Mathf.InverseLerp(0.8f, 2f, d.magnitude))) : disputing ? 3.6f : 0f;
                bool chase = phase == Phase.Rally && a.id == responder; float gap = d.magnitude;
                a.settling = gap > (a.settling ? 0.07f : 0.30f);   // lệch chút ít thì đứng yên, đã đi thì đi hẳn tới nơi
                want = Yield(a, chase ? Vector2.ClampMagnitude(d * 5f, walk) : a.settling ? Vector2.ClampMagnitude(d * 3.4f, walk) : Vector2.zero);
            }
            if (a.swinging && phase == Phase.Rally)
            {   // bước với theo bóng trong lúc vung
                var b = new Vector2(a.contactPos.x, a.contactPos.z);
                var gap = b - a.pos;
                float far = gap.magnitude - 0.68f;
                want = far > 0 ? gap.normalized * Mathf.Min(top, far / Mathf.Max(0.05f, a.contactIn)) : want * 0.35f;
            }
            if (a.recover > (Mathf.Abs(a.pos.y) > 5.6f ? 0.24f : 0.15f)) want *= 0.45f;   // vừa đánh ở cuối sân: lấy lại thăng bằng rồi chạy về ngay
            if (a.volley && a.swinging && Assisted(a) && Court.InKitchen(a.pos)) want.y = Court.SideSign(a.team) * top;   // lùi hẳn ra rồi mới vô-lê
            if (Assisted(a) && (a.volley && a.swinging || a.momentum > 0))
            {   // vô-lê gần vạch bếp: hãm dần trước vạch chứ không khựng lại
                float sg = Court.SideSign(a.team), room = Mathf.Max(0, Mathf.Abs(a.pos.y) - Court.Kitchen - Court.Foot - 0.02f); if (want.y * sg < 0) want.y = -sg * Mathf.Min(-want.y * sg, room * 6);
            }
            // đạp chân: lực tăng dần tới hết cỡ rồi nhả dần khi gần đạt tốc độ
            bool line = a.volley && a.swinging || a.momentum > 0;   // giữ chân ngoài vạch bếp thì phản xạ gấp hơn
            a.push = Vector2.MoveTowards(a.push, Vector2.ClampMagnitude((want - a.vel) / (line ? 0.045f : 0.075f), a.accel * (line ? 1.6f : a.swinging ? 1.3f : 1f)), (line ? 900 : 300) * Dt);
            a.vel += a.push * Dt;
            a.pos += a.vel * Dt;
            float s = Court.SideSign(a.team);
            float z = Mathf.Clamp(a.pos.y * s, 0.42f, BackRoom);
            a.pos = new Vector2(Mathf.Clamp(a.pos.x, -SideRoom, SideRoom), z * s);
        }

        /// Ai được đi thẳng: người đuổi bóng, người giao, rồi tới bạn. Người kia nhường.
        bool GoesFirst(Agent a)
        {
            var m = agents[a.id ^ 1]; if (a.swinging != m.swinging) return a.swinging;
            if (phase == Phase.Rally && responder >= 0 && agents[responder].team == a.team) return a.id == responder;
            if (phase == Phase.ServePrep && Server.team == a.team) return a == Server;
            return a.id < m.id;
        }

        /// Nhìn trước gần một giây: sắp cắt mặt nhau thì người nhường lách sang bên và vòng qua.
        Vector2 Yield(Agent a, Vector2 want)
        {
            const float Room = 1.15f; if (phase == Phase.PointOver || phase == Phase.MatchOver || GoesFirst(a)) return want;
            var m = agents[a.id ^ 1]; var rel = m.pos - a.pos; var rv = want - m.vel; float dist = rel.magnitude;
            float t = rv.sqrMagnitude < 0.04f ? 0 : Mathf.Clamp(Vector2.Dot(rel, rv) / rv.sqrMagnitude, 0, 0.9f);
            var c = rel - rv * t; float near = Mathf.Min(c.magnitude, dist); if (near >= Room) return want;
            var dir = rv.sqrMagnitude > 0.04f ? new Vector2(-rv.y, rv.x).normalized : -rel / Mathf.Max(0.01f, dist);
            float side = Vector2.Dot(dir, -c); if (Mathf.Abs(side) < 0.12f) side = dir.y * Court.SideSign(a.team);   // đâm thẳng nhau: vòng ra phía sau
            if (rv.sqrMagnitude > 0.04f && side < 0) dir = -dir;
            float k = 1 - near / Room, top = a.maxSpeed * 0.9f;
            if (dist < Room) dir = (dir - rel / Mathf.Max(0.01f, dist) * (1.5f - dist / Room)).normalized;
            return Vector2.ClampMagnitude(want * (1 - 0.6f * k) + dir * (top * Mathf.Clamp01(k * 1.6f + 0.15f)), top);
        }

        void SeparatePartners()
        {
            for (int t = 0; t < 2; t++)
            {
                var a = agents[t * 2]; var b = agents[t * 2 + 1];
                var d = b.pos - a.pos; float m = d.magnitude;
                if (m > 0.85f) continue;
                var n = m > 0.01f ? d / m : Vector2.right;
                float push = (0.85f - m) * 0.14f; bool af = GoesFirst(a);
                if (!a.swinging) a.pos -= n * (push * (af ? 0.2f : 1f));
                if (!b.swinging) b.pos += n * (push * (af ? 1f : 0.2f));
            }
        }
    }
}
