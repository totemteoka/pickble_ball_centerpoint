using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Người chơi bên kia: ai, mặc gì. Chỉ là số thứ tự trong game, không có tên thật hay chữ tự gõ.
    public class NetCard
    {
        public int who; public Persona me = new Persona(); public int[] wear = Enumerable.Repeat(-1, 6).ToArray();
        public void Write(BinaryWriter w) { w.Write((byte)who); foreach (var v in me.v) w.Write((byte)v); foreach (var v in wear) w.Write((sbyte)v); }
        static readonly int[] Kinds = { 24, 16, 16, 8, 8, 8 };   // số món của từng loại đồ trong Wardrobe
        /// Số lạ từ máy khác gửi sang thì đưa về giá trị hợp lệ.
        public static NetCard Read(BinaryReader r)
        {
            var c = new NetCard { who = Math.Min((int)r.ReadByte(), Persona.Id) }; var a = new int[1 + Persona.Fields]; a[0] = 1; for (int i = 0; i < Persona.Fields; i++) a[1 + i] = r.ReadByte(); c.me = Persona.Load(a);
            for (int i = 0; i < 6; i++) { int v = r.ReadSByte(); c.wear[i] = v >= 0 && v < Kinds[i] ? v : -1; } return c;
        }
    }
    /// Lời mời vào trận: trận thứ mấy trong phòng, kiểu chơi, sân nào, đánh tới bao nhiêu điểm, hai người máy là ai.
    public class NetStart { public int epoch, serial, kind, court, time, target; public int[] bots = { 1, 2 }; public NetCard card = new NetCard(); }

    public class NetAgent { public Vector2 pos, vel, home; public Vector3 at; public float contactIn, swingTime, recover, down, settled, hitIn; public Shot shot; public ServeStyle style; public bool swinging, backhand, dive, volley, outside, momentum, smash, holding; }
    /// Ảnh chụp trận đấu tại một thời điểm, đã xoay về phía người xem: người xem luôn là người số 0.
    public class NetFrame
    {
        public float t, rate = 1, lag, phaseTime, pause;   // t là đồng hồ thật của máy chủ trận, rate là trận đang chạy nhanh chậm ra sao
        public Phase phase; public Vector3 ball, ballVel, landing, aim; public bool inHand, hasLanding, landingIn, beaten, aiming; public int responder, serving, server, number = 1, hits, last, bounces, longest;
        public readonly int[] score = new int[2], right = new int[2]; public readonly NetAgent[] who = { new NetAgent(), new NetAgent(), new NetAgent(), new NetAgent() }; public int kind; public readonly List<SimEvent> events = new List<SimEvent>();
    }

    /// Gói tin giữa hai máy. Máy chủ trận tính hết, gửi ảnh chụp; máy khách gửi nút bấm và vẽ lại.
    public static class Wire
    {
        /// Đổi cách gói tin thì tăng số này: hai bản khác số không vào chung phòng.
        public const int Version = 4;
        /// Kiểu chơi: một chọi một; đánh đôi khác đội, mỗi người kèm một người máy; đánh đôi cùng đội, đấu hai người máy.
        public const int Single = 0, Rivals = 1, Mates = 2, Kinds = 3;
        /// Khách ngồi ghế nào trên máy chủ trận.
        public static int GuestSeat(int kind) => kind == Mates ? 1 : 2;
        public const byte Frame = 1, Input = 2, Hello = 3, Start = 4, Again = 5, Emote = 6;
        static void S(BinaryWriter w, float v) => w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v * 1000), -32767, 32767)); static float S(BinaryReader r) => r.ReadInt16() * 0.001f;
        static void V(BinaryWriter w, Vector2 v) { S(w, v.x); S(w, v.y); } static void V(BinaryWriter w, Vector3 v) { S(w, v.x); S(w, v.y); S(w, v.z); }
        // bóng đập nhanh hơn 32 m/s, quá mức S ghi được, nên vận tốc bóng gửi đi nhân 0,4
        // phía bên kia lưới nhìn lại: xoay nửa vòng quanh giữa sân
        static Vector2 F2(BinaryReader r, float m = -1) => new Vector2(m * S(r), m * S(r)); static Vector3 F3(BinaryReader r, float m = -1) => new Vector3(m * S(r), S(r), m * S(r));
        // cùng đội thì đứng cùng phía nên không xoay, chỉ đổi chỗ hai người
        public static int Seat(int kind, int i) => i < 0 ? -1 : kind != Mates ? (i & 3) ^ 2 : i < 2 ? i ^ 1 : i & 3; static int Team(int kind, int t) => t < 0 || kind == Mates ? t : 1 - t;
        public static byte[] Pack(byte kind, Action<BinaryWriter> body = null) { var m = new MemoryStream(160); var w = new BinaryWriter(m); w.Write(kind); body?.Invoke(w); w.Flush(); return m.ToArray(); }
        public static BinaryReader Open(byte[] b) { var r = new BinaryReader(new MemoryStream(b)); r.ReadByte(); return r; }

        public static byte[] PackFrame(MatchSim s, float t, List<SimEvent> ev, bool hold0, bool hold2, float rate = 1, float lag = 0) => Pack(Frame, w =>
        {
            w.Write((byte)s.Kind); w.Write(t); S(w, rate); S(w, lag); w.Write((byte)s.phase); w.Write(s.phaseTime); S(w, s.pointPause); V(w, s.ballPos); V(w, s.ballVel * 0.4f); V(w, s.landing); V(w, s.AimTarget2);
            w.Write((byte)((s.ballInHand ? 1 : 0) | (s.hasLanding ? 2 : 0) | (s.landingIn ? 4 : 0) | (s.beaten ? 8 : 0) | (s.Aiming2 ? 16 : 0))); w.Write((sbyte)s.responder); var u = s.rules; w.Write((byte)(u.servingTeam | u.server << 1 | (u.serverNumber - 1) << 2 | u.rightPlayer[0] << 3 | u.rightPlayer[1] << 4)); w.Write((ushort)u.hitCount); w.Write((sbyte)u.lastTeam); w.Write((byte)Mathf.Min(u.bounces, 200)); w.Write((ushort)s.longestRally); w.Write((byte)u.score[0]); w.Write((byte)u.score[1]);
            foreach (var a in s.squad)
            {
                int i = a.id; V(w, a.pos); V(w, a.vel); V(w, a.home); V(w, a.contactPos); S(w, a.contactIn); S(w, a.swingTime); S(w, a.recover); S(w, a.down); S(w, a.settled); S(w, s.HitIn(i)); w.Write((byte)a.shot); w.Write((byte)a.serveStyle);
                w.Write((byte)((a.swinging ? 1 : 0) | (a.backhand ? 2 : 0) | (a.dive ? 4 : 0) | (a.volley ? 8 : 0) | (a.outFor > 0 ? 16 : 0) | (a.momentum > 0 ? 32 : 0) | (s.SmashFor(i) ? 64 : 0) | ((i == 0 ? hold0 : i == s.Second && hold2) ? 128 : 0)));
            }
            w.Write((byte)ev.Count); foreach (var e in ev) { w.Write((byte)e.kind); w.Write((sbyte)e.agent); w.Write((sbyte)e.team); w.Write((byte)e.shot); w.Write((byte)e.fault); w.Write((byte)e.result); V(w, e.pos); S(w, e.strength); }
        });
        static int Slot(int kind, int team, int slot) => kind == Mates && team == 0 ? 1 - slot : slot;
        public static NetFrame ReadFrame(byte[] b)
        {
            var r = Open(b); int kd = Mathf.Min(r.ReadByte(), Kinds - 1); float m = kd == Mates ? 1 : -1; var f = new NetFrame { kind = kd, t = r.ReadSingle(), rate = S(r), lag = S(r), phase = (Phase)Mathf.Min(r.ReadByte(), 3), phaseTime = r.ReadSingle(), pause = S(r), ball = F3(r, m), ballVel = F3(r, m) * 2.5f, landing = F3(r, m), aim = F3(r, m) };
            int g = r.ReadByte(); f.inHand = (g & 1) != 0; f.hasLanding = (g & 2) != 0; f.landingIn = (g & 4) != 0; f.beaten = (g & 8) != 0; f.aiming = (g & 16) != 0; f.responder = Seat(kd, r.ReadSByte()); if (kd == Single && f.responder % 2 != 0) f.responder = -1;
            int sv = r.ReadByte(); f.serving = Team(kd, sv & 1); f.server = Slot(kd, f.serving, sv >> 1 & 1); f.number = 1 + (sv >> 2 & 1); for (int t = 0; t < 2; t++) { int v = Team(kd, t); f.right[v] = Slot(kd, v, sv >> (3 + t) & 1); } f.hits = r.ReadUInt16(); f.last = Team(kd, Mathf.Clamp(r.ReadSByte(), -1, 1)); f.bounces = r.ReadByte(); f.longest = r.ReadUInt16(); f.score[Team(kd, 0)] = r.ReadByte(); f.score[Team(kd, 1)] = r.ReadByte();
            for (int i = 0; i < 4; i += kd == Single ? 2 : 1)
            {
                var a = f.who[Seat(kd, i)]; a.pos = F2(r, m); a.vel = F2(r, m); a.home = F2(r, m); a.at = F3(r, m); a.contactIn = S(r); a.swingTime = S(r); a.recover = S(r); a.down = S(r); a.settled = S(r); a.hitIn = S(r); a.shot = (Shot)Mathf.Min(r.ReadByte(), 4); a.style = (ServeStyle)Mathf.Min(r.ReadByte(), 3);
                int h = r.ReadByte(); a.swinging = (h & 1) != 0; a.backhand = (h & 2) != 0; a.dive = (h & 4) != 0; a.volley = (h & 8) != 0; a.outside = (h & 16) != 0; a.momentum = (h & 32) != 0; a.smash = (h & 64) != 0; a.holding = (h & 128) != 0;
            }
            int n = r.ReadByte(); for (int i = 0; i < n; i++) { var e = new SimEvent { kind = (EvKind)Mathf.Min(r.ReadByte(), 11), agent = r.ReadSByte(), team = Team(kd, r.ReadSByte() & 1), shot = (Shot)Mathf.Min(r.ReadByte(), 4), fault = (Fault)Mathf.Min(r.ReadByte(), 7), result = (RallyResult)Mathf.Min(r.ReadByte(), 2), pos = F3(r, m), strength = S(r) }; e.agent = e.kind == EvKind.Result ? Team(kd, e.agent & 1) : Seat(kd, kd == Single && e.agent > 0 ? e.agent & 2 : e.agent); f.events.Add(e); }
            return f;
        }

        /// Nút bấm của máy khách; hướng ngang đổi bên, độ sâu giữ nguyên.
        /// seen là mốc thời gian của hình đang hiện trên máy khách: nhờ đó máy chủ trận biết khách đang thấy tới đâu.
        public static byte[] PackInput(HumanInput i, float seen = 0) => Pack(Input, w => { w.Write(seen); w.Write((sbyte)i.held); w.Write((sbyte)i.released); S(w, i.power); S(w, i.keep); V(w, i.move); V(w, i.aim); V(w, i.steer); });
        public static HumanInput ReadInput(byte[] b, int kind = Single) => ReadInput(b, out _, kind);
        public static HumanInput ReadInput(byte[] b, out float seen, int kind = Single)
        {
            var r = Open(b); seen = r.ReadSingle(); float m = kind == Mates ? 1 : -1; int B() => Mathf.Clamp(r.ReadSByte(), -1, 2); var i = new HumanInput { held = B(), released = B(), power = Mathf.Clamp01(S(r)), keep = Mathf.Clamp(S(r), 0, 1.25f), move = F2(r, m) }; Vector2 A() { var v = new Vector2(m * S(r), S(r)); return new Vector2(Mathf.Clamp(v.x, -1, 1), Mathf.Clamp(v.y, -1, 1)); } i.aim = A(); i.steer = A(); return i;
        }
        public static byte[] PackHello(NetCard c) => Pack(Hello, c.Write); public static NetCard ReadHello(byte[] b) => NetCard.Read(Open(b));
        public static byte[] PackStart(NetStart s) => Pack(Start, w => { w.Write((ushort)s.epoch); w.Write((byte)s.serial); w.Write((byte)s.court); w.Write((byte)s.time); w.Write((byte)s.target); w.Write((byte)s.kind); w.Write((byte)s.bots[0]); w.Write((byte)s.bots[1]); s.card.Write(w); });
        static int Bot(BinaryReader r) => Mathf.Min(r.ReadByte(), GameConfig.Roster.Length - 1);
        public static NetStart ReadStart(byte[] b) { var r = Open(b); return new NetStart { epoch = r.ReadUInt16(), serial = r.ReadByte(), court = r.ReadByte() & 3, time = Mathf.Min(r.ReadByte(), 2), target = Mathf.Clamp(r.ReadByte(), 3, 21), kind = Mathf.Min(r.ReadByte(), Kinds - 1), bots = new[] { Bot(r), Bot(r) }, card = NetCard.Read(r) }; }
    }

    /// Phát lại các ảnh chụp cho mượt: chậm hơn thực tế một chút, đường truyền càng giật thì lùi càng xa.
    public class Playback
    {
        readonly List<NetFrame> q = new List<NetFrame>(); readonly Queue<(float now, float off)> seen = new Queue<(float, float)>(); NetFrame cur; bool on, over; float heard = -1, began = -1; public float at, delay = 0.1f;
        /// Đã nhận được hình nào chưa.
        public bool Any => heard >= 0;
        /// Đã bao lâu không nhận được gì.
        public float Silent(float now) => now - Mathf.Max(heard, began);
        public void Begin(float now) => began = now;
        public void Add(NetFrame f, float now) { if (now - heard > 0.7f) seen.Clear(); heard = now; seen.Enqueue((now, now - f.t)); while (seen.Count > 2 && now - seen.Peek().now > 3) seen.Dequeue(); q.Add(f); }
        public void Run(MatchSim sim, float now, float dt, Action<SimEvent> fire)
        {
            if (cur == null && q.Count == 0) return; float lo = float.MaxValue, hi = float.MinValue; foreach (var s in seen) { lo = Mathf.Min(lo, s.off); hi = Mathf.Max(hi, s.off); }
            float need = Mathf.Clamp(hi - lo + 0.035f, 0.06f, 0.35f); delay = Mathf.MoveTowards(delay, need, dt * (need > delay ? 0.5f : 0.04f)); float want = now - lo - delay;
            if (!on || Mathf.Abs(want - at) > 0.6f) { on = true; at = want; } else at += dt * Mathf.Clamp(1 + (want - at) * 2.5f, 0.75f, 1.3f);
            while (q.Count > 0 && q[0].t <= at)
            {
                cur = q[0]; q.RemoveAt(0); sim.Take(cur); bool late = at - cur.t > 0.5f;   // vừa quay lại game: chỉ báo điểm, không dồn mọi tiếng động một lúc
                foreach (var e in cur.events) { if (e.kind == EvKind.MatchOver) { if (over) continue; over = true; } if (!late || e.kind == EvKind.Fault || e.kind == EvKind.Result || e.kind == EvKind.MatchOver) fire(e); }
                if (cur.phase == Phase.MatchOver && !over) { over = true; fire(new SimEvent { kind = EvKind.MatchOver, team = Mathf.Max(0, sim.rules.Winner) }); }   // gói báo hết trận bị rơi lúc mất mạng
            }
            if (cur == null) return; if (q.Count == 0) at = Mathf.Min(at, cur.t + 0.12f); sim.Show(cur, q.Count > 0 ? q[0] : null, at);
        }
    }

    public partial class MatchSim
    {
        /// Trận này do máy bên kia tính, ở đây chỉ chép lại để vẽ.
        public bool puppet, awaiting; readonly float[] wireHit = { 9, 9, 9, 9 }; readonly bool[] wireSmash = new bool[4]; public readonly bool[] wireHold = new bool[4]; float flown, tookAt, tookRate; HumanInput eager = HumanInput.None; float eagerFor, eagerAt = -1; int eagerBall; Phase eagerPhase;
        /// Cú vuốt phải tới trước lúc chạm bóng bao lâu. Đánh đôi thì sớm hơn, vì chậm quá là người máy cùng đội đỡ thay.
        public float Lead(int id) { var m = agents[id ^ 1]; if (singles || m.human || m.swinging) return 0.1f; var o = BestIntercept(m); return o.i >= 0 && o.shortage < 0.03f ? IdleAt + 0.02f : 0.1f; }
        /// Kể từ bây giờ, bao lâu nữa thì quả này qua khỏi tầm vợt của người chơi này, đứng yên tại chỗ.
        public float LastTouch(int id)
        {
            var a = agents[id]; int last = 0; float reach = ReachOf(a) + 0.25f;
            for (int i = idx + 1; i < path.Count && path[i].bounces <= 1; i++) { var b = path[i]; if (b.bounces == 1 && !landingIn) break; if (Hittable(b, a.team) && b.pos.y > 0.16f && b.pos.y < MaxY && (new Vector2(b.pos.x, b.pos.z) - a.pos).sqrMagnitude <= reach * reach) last = i - idx; }
            return last * Dt;
        }
        /// Người ở máy bên kia rớt mạng: máy vào đánh thay đúng chỗ đó; quay lại thì nhận lại chỗ.
        public bool Filled => second >= 0 && !agents[second].human;
        public void StandIn(bool on)
        {
            if (second < 0 || on == Filled) return; var a = agents[second]; var p = pads[1]; p.armedFor = 0; p.ball = -1; p.aiming = p.shown = p.spent = false; awaiting = false; if (!on) { AddSecond(second); return; } a.human = false; a.maxSpeed = TopSpeed(a);
        }
        /// Trả chỗ lúc không ai bị hụt: giữa hai điểm, hoặc khi bóng đang bay khỏi phía người đó.
        public bool CanHandBack { get { var a = agents[second]; return !a.swinging && (phase != Phase.Rally || rules.lastTeam == a.team && responder != second); } }
        /// Máy đang tính trận biến mất: máy này nhận việc tính tiếp từ hình cuối cùng, giữ tỉ số và người giao, quả đang đánh dở thì đánh lại.
        public void Inherit()
        {
            puppet = awaiting = false; eagerFor = 0; eagerAt = -1; foreach (var a in agents) { a.swinging = false; a.recover = a.down = a.momentum = 0; }
            if (rules.Winner < 0) { EnterServe(); return; } phase = Phase.PointOver; phaseTime = 0; pointPause = 0.5f; ballInHand = true;
        }
        /// Nhận những thứ đổi đột ngột: pha, điểm, ai đang vung.
        public void Take(NetFrame f)
        {
            puppet = true; flown += Mathf.Clamp(f.t - tookAt, 0, 1) * tookRate; tookAt = f.t; tookRate = f.rate; ballPos = f.ball; ballVel = f.ballVel; phase = f.phase; pointPause = f.pause; ballInHand = f.inHand; hasLanding = f.hasLanding; landing = f.landing; landingIn = f.landingIn; beaten = f.beaten; responder = f.responder; longestRally = f.longest; pads[0].shown = f.aiming; pads[0].target = f.aim;
            rules.score[0] = f.score[0]; rules.score[1] = f.score[1]; rules.servingTeam = f.serving; rules.server = f.server; rules.serverNumber = f.number; rules.rightPlayer[0] = f.right[0]; rules.rightPlayer[1] = f.right[1]; rules.hitCount = f.hits; rules.lastTeam = f.last; rules.bounces = f.bounces;
            foreach (var a in squad)
            {
                var w = f.who[a.id]; a.swinging = w.swinging; a.shot = w.shot; a.backhand = w.backhand; a.dive = w.dive; a.volley = w.volley; a.outFor = w.outside ? 9 : 0; a.momentum = w.momentum ? 0.2f : 0; a.serveStyle = w.style; a.contactPos = w.at; a.home = w.home; wireSmash[a.id] = w.smash; wireHold[a.id] = w.holding;
            }
            foreach (var e in f.events) if (e.kind == EvKind.Hit) { BallPath.Compute(f.ball, f.ballVel, path); idx = 0; flown = 0; }
        }
        /// Chỗ đứng và quả bóng nằm giữa hai ảnh chụp a và b tại giờ at.
        public void Show(NetFrame a, NetFrame b, float at)
        {
            float u = Mathf.Max(0, at - a.t) * a.rate, k = b == null ? 0 : Mathf.InverseLerp(a.t, b.t, at); phaseTime = a.phaseTime + u; idx = Mathf.Clamp(Mathf.RoundToInt((flown + u) / Dt), 0, Mathf.Max(0, path.Count - 1));
            if (b != null) { ballPos = (b.ball - a.ball).sqrMagnitude > 4 ? a.ball : Vector3.Lerp(a.ball, b.ball, k); ballVel = a.ballVel; } else if (a.phase == Phase.Rally && path.Count > 0) { ballPos = path[idx].pos; ballVel = path[idx].vel; } else { ballPos = a.ball; ballVel = a.ballVel; }
            foreach (var g in squad)
            {
                int i = g.id; var p = a.who[i]; var n = b?.who[i] ?? p; g.pos = Vector2.Lerp(p.pos, n.pos, k); g.vel = Vector2.Lerp(p.vel, n.vel, k); g.contactIn = Mathf.Max(0, p.contactIn - u); g.swingTime = p.swingTime + u; g.recover = Mathf.Max(0, p.recover - u); g.down = Mathf.Max(0, p.down - u); g.settled = p.settled > 0 ? p.settled + u : 0; wireHit[i] = p.hitIn >= 9 ? 9 : Mathf.Max(0, p.hitIn - u);
            }
            Eager(a, u);
        }
        /// Khách vừa vuốt: không đợi tin từ máy bên kia, hiện vòng nhắm và vung vợt giao bóng ngay. Cú vung giao kéo dài thêm đúng bằng độ trễ nên khi tin về thì khớp nhịp.
        public void Press(HumanInput i) { if (i.released >= 0) { if (eagerAt >= 0 && eagerFor > 0 && phase == Phase.ServePrep) return;   // đang vung giao rồi, vuốt thêm không làm lại từ đầu
                eager = i; eagerFor = 0.0001f; eagerAt = -1; eagerBall = rules.hitCount; eagerPhase = phase; } else if (i.steer.sqrMagnitude > 0.02f) pads[0].armedAim = i.steer; }
        public void PressTick(float dt) { if (eagerFor > 0) eagerFor += dt; }
        void Eager(NetFrame f, float u)
        {
            if (eagerFor <= 0) return; var me = agents[0]; var p = pads[0]; bool serve = phase == Phase.ServePrep && Server == me;
            if (phase != eagerPhase || rules.hitCount > eagerBall && rules.lastTeam == 0 || eagerFor > 1.5f + f.lag) { eagerFor = 0; return; }
            if (!p.shown && !me.swinging && (serve || phase == Phase.Rally)) { p.shown = true; p.target = serve ? ServeTarget(me, eager.power, eager.aim) : AimPoint(me, Want(me, eager.released), eager.power, eager.aim); }
            if (!serve) return; if (f.who[0].swinging) { if (eagerAt >= 0) me.swingTime = eagerFor - eagerAt; return; }   // tin đã về: chạy tiếp cú đang vung, không làm lại từ đầu
            me.swinging = false; if (eagerAt < 0) { if (phaseTime < 1.1f || me.settled <= 0) return; eagerAt = eagerFor; }
            float left = ServeSwing(me, out me.contactPos) + Mathf.Max(0, f.lag - eagerAt) - (eagerFor - eagerAt); if (left < 0.25f) return; me.swinging = true; me.shot = Shot.Serve; me.backhand = false; me.contactIn = left; me.swingTime = eagerFor - eagerAt;
        }
    }

    /// Nhịp trận trên máy chủ trận. Bóng bay về phía khách thì cú vuốt của khách còn phải đi một đoạn đường xa mới tới:
    /// cho bóng chậm lại vừa đủ để khách có thời gian phản xạ bằng người mở phòng. Vuốt sớm hoặc mạng gần thì không chậm gì.
    public class Pacer
    {
        const float Floor = 0.45f; public float lag = 0.15f, rate = 1, seen; float t0, since, natural; int ball = -1; bool answered, heard; HumanInput held = HumanInput.None; float heldAt, final;
        /// Nhận một gói của khách, kèm mốc thời gian của hình khách đang thấy.
        public void Heard(float now, float shown) { if (!(shown > 0 && shown <= now)) return; seen = Mathf.Max(seen, shown); float l = Mathf.Clamp(now - shown, 0, 1); lag = heard ? Mathf.Lerp(lag, l, 0.12f) : l; heard = true; }
        public float Next(MatchSim s, float now, float dt) { rate = Mathf.MoveTowards(rate, Want(s, now), dt * 7); s.awaiting = ball >= 0 && s.responder == s.Second && !s.agents[s.Second].swinging && (held.released >= 0 || !answered && seen < t0 + Mathf.Max(natural, final)); since += dt * rate; return rate; }
        /// Cú vuốt tới nơi khi bóng bên này chưa bay tới chỗ khách đã thấy lúc vuốt thì giữ lại một chút, để khách không được lợi vì bóng chậm.
        public void Gate(ref HumanInput i, float shown) { if (i.released < 0 || ball < 0) return; float x = shown - t0; answered = true; if (since >= x - 0.01f) return; held = i; heldAt = x; i.released = -1; }
        public void Free(ref HumanInput i) { if (held.released < 0 || ball < 0 || since < heldAt) return; i.released = held.released; i.power = held.power; i.aim = held.aim; i.keep = held.keep; held.released = -1; }
        float Want(MatchSim s, float now)
        {
            int me = s.Second; if (s.Filled || s.phase != Phase.Rally || s.rules.lastTeam != 1 - s.agents[me].team) { ball = -1; return 1; }
            if (s.rules.hitCount != ball) { ball = s.rules.hitCount; t0 = now; since = natural = final = 0; answered = false; held.released = -1; }
            if (answered || s.responder != me || s.agents[me].swinging) return 1; if (s.Ready2) { answered = true; return 1; }
            float lead = s.Lead(me), q = s.HitIn(me); if (q >= 9) { lead = 0.1f; q = s.LastTouch(me); if (q <= 0) return 1; final = since + q; } q = Mathf.Max(0, q - lead); natural = Mathf.Max(natural, since + q); if (seen > t0 + natural) return 1;   // khách đã thấy hết đường bóng mà không vuốt
            float left = t0 + natural + lag - now; return left <= 0 ? 1 : Mathf.Clamp(q / left, Floor, 1);
        }
    }
}
