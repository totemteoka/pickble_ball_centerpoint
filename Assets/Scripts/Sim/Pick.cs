using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    /// Kết cục của một cách đánh: ăn điểm, bóng còn trong cuộc, bị đánh trả mất điểm, rúc lưới, hoặc để bóng đi.
    public enum Fate { Win, Hold, Punish, Net, Leave }
    /// Một cách xử lý: đánh gì, vào đâu, tốt tới mức nào (2 tốt nhất, 1 tạm được, 0 không nên) và vì sao.
    public class Way
    {
        public string say, why; public Shot use; public Vector2 to; public int worth; public Fate fate; public float power = 0.5f;
        public Way(string say, int worth, Fate fate, Shot use, float x, float z, string why) { this.say = say; this.worth = worth; this.fate = fate; this.use = use; to = new Vector2(x, z); this.why = why; }
    }

    /// Một tình huống có ba cách xử lý. Chín tình huống đầu trùng với chín bài của thầy.
    public class Pick
    {
        public Lesson at; public Way[] ways; public const int Round = 6;
        public static int Stars(int good) => good >= Round ? 3 : good >= Round - 1 ? 2 : good >= Round - 2 ? 1 : 0;
        static Pick P(Lesson at, params Way[] w) => new Pick { at = at, ways = w };
        static Lesson L(int i) => Lesson.All[i];

        public static readonly Pick[] All =
        {
            P(L(0), new Way("Drive it deep", 2, Fate.Hold, Shot.Drive, 0, 5.4f, L(0).why), new Way("Drop it short", 0, Fate.Punish, Shot.Soft, 0.6f, 2.0f, "A short return lets them walk in and attack."), new Way("Lob it high and deep", 1, Fate.Hold, Shot.Lob, 0, 5.6f, "It gives you time to come forward, but a short lob gets smashed.")),
            P(L(1), new Way("Drop it in the kitchen", 2, Fate.Hold, Shot.Soft, 0, 1.6f, L(1).why), new Way("Drive it at them", 0, Fate.Punish, Shot.Drive, 1.0f, 5.6f, "They wait at the net and punch it back past you."), new Way("Lob it over them", 1, Fate.Hold, Shot.Lob, 0, 5.8f, "It can work, but from so far back it is easy to reach.")),
            P(L(2), new Way("Dink it across", 2, Fate.Hold, Shot.Soft, -2.0f, 1.6f, L(2).why), new Way("Dink it straight ahead", 1, Fate.Hold, Shot.Soft, 1.9f, 1.6f, "The path is shorter and the net is higher there, so you have less room."), new Way("Drive it hard", 0, Fate.Net, Shot.Drive, 0.4f, 5.6f, "The ball is below the net. Hit hard, it has nowhere to go.")),
            P(L(3), new Way("Smash it", 2, Fate.Win, Shot.Smash, 0, 4.7f, L(3).why) { power = 0.8f }, new Way("Drop it softly", 1, Fate.Hold, Shot.Soft, 0.4f, 1.8f, "You keep the rally going, but you let them off the hook."), new Way("Lob it back", 0, Fate.Punish, Shot.Lob, 1.0f, 4.6f, "Now they have the high ball instead of you.")),
            P(L(4), new Way("Punch it between them", 2, Fate.Hold, Shot.Drive, 0, 5.6f, L(4).why) { power = 1 }, new Way("Punch it at one rival", 1, Fate.Hold, Shot.Drive, 1.8f, 5.8f, "They only need to hold the paddle still to block it."), new Way("Lob it", 0, Fate.Punish, Shot.Lob, 1.0f, 4.9f, "They stand deep, so the lob drops right to them.")),
            P(L(5), new Way("Lob it over them", 2, Fate.Hold, Shot.Lob, 0, 5.8f, L(5).why), new Way("Dink it again", 1, Fate.Hold, Shot.Soft, 0.3f, 1.5f, "It is safe, but they are already waiting for it."), new Way("Drive it at them", 0, Fate.Punish, Shot.Drive, 1.0f, 5.9f, "They stand so close that they block it down at your feet.")),
            P(L(6), new Way("Drive it into the gap", 2, Fate.Win, Shot.Drive, 2.3f, 5.3f, L(6).why) { power = 0.8f }, new Way("Drive it at a rival", 1, Fate.Hold, Shot.Drive, -2.4f, 5.6f, "You hit it where they already stand, so nobody has to run."), new Way("Drop it short", 0, Fate.Punish, Shot.Soft, -1.0f, 2.1f, "The rival near the net gets there first and attacks.")),
            P(L(7), new Way("Lift it softly", 2, Fate.Hold, Shot.Soft, 0, 1.6f, L(7).why), new Way("Drive it hard", 0, Fate.Net, Shot.Drive, 0.3f, 5.6f, "The ball is below the net. Hit hard, it has nowhere to go."), new Way("Lob it over them", 1, Fate.Hold, Shot.Lob, 0, 5.6f, "Safer than a hard shot, but from down there it often falls short.")),
            P(L(8), new Way("Leave the ball", 2, Fate.Leave, Shot.Drive, 0, 0, L(8).why), new Way("Hit it back hard", 0, Fate.Punish, Shot.Drive, 0.8f, 5.4f, "That ball was going out. You gave them a second chance."), new Way("Block it softly", 1, Fate.Hold, Shot.Soft, 0, 1.9f, "You stay in the rally, but the point was already yours.")),
            P(new Lesson { name = "Rivals at the back", see = "Both rivals are stuck at the back. You are close to the net.", use = Shot.Soft, paddle = Paddle.Open, me = new Vector2(0.1f, -2.8f), foe = new Vector2(1.5f, 6.5f), foe2 = new Vector2(-1.6f, 6.6f), fromY = 0.8f, speed = 10, margin = 0.45f, to = new Vector2(0.5f, -5.4f), target = new Vector2(-0.2f, 1.5f), tol = 1.2f },
                new Way("Drop it short", 2, Fate.Hold, Shot.Soft, -0.2f, 1.5f, "They must run forward and lift the ball up to you."), new Way("Drive it deep", 1, Fate.Hold, Shot.Drive, 1.2f, 5.7f, "It keeps them back, but they stand right there to return it."), new Way("Lob it", 0, Fate.Punish, Shot.Lob, 1.0f, 4.7f, "A lob lands where they already stand.")),
            P(new Lesson { name = "Pulled wide", see = "You were pulled far off to the side. Your court is open.", use = Shot.Lob, paddle = Paddle.Open, me = new Vector2(3.1f, -5.6f), foe = new Vector2(1.3f, 3.0f), foe2 = new Vector2(-1.5f, 3.0f), fromY = 1.0f, speed = 9, margin = 0.5f, to = new Vector2(2.8f, -4.6f), target = new Vector2(-1.2f, 5.7f), tol = 1.4f, bounce = true },
                new Way("Lob it deep across", 2, Fate.Hold, Shot.Lob, -1.2f, 5.7f, "A high ball gives you time to get back into the court."), new Way("Drive down the line", 0, Fate.Punish, Shot.Drive, 1.9f, 5.6f, "One block into the open court and you cannot get there."), new Way("Drop it in the middle", 1, Fate.Hold, Shot.Soft, 0.2f, 1.6f, "It can work, but you have little time to run back.")),
            P(new Lesson { name = "Deep on the line", see = "A high ball drops close to your baseline.", use = Shot.Drive, paddle = Paddle.Flat, me = new Vector2(0.1f, -6.3f), foe = new Vector2(1.4f, 5.9f), foe2 = new Vector2(-1.5f, 5.7f), fromY = 0.8f, speed = 6.0f, margin = 1.5f, to = new Vector2(0.3f, -5.9f), target = new Vector2(0, 5.4f), tol = 1.5f, bounce = true, feed = Shot.Lob },
                new Way("Let it bounce, drive deep", 2, Fate.Hold, Shot.Drive, 0, 5.4f, "You have time, and a deep ball keeps them back too."), new Way("Leave the ball", 0, Fate.Leave, Shot.Drive, 0, 0, "It lands inside the line. When in doubt, play the ball."), new Way("Drop it short", 1, Fate.Hold, Shot.Soft, 0.3f, 1.7f, "From so deep it is a hard shot, and one that sits up is easy to attack.")),
        };
    }

    public enum PickAt { Feed, Ask, Play, Told }
    /// Bóng dừng giữa chừng, bạn chọn cách xử lý rồi xem kết cục thật của từng cách.
    public partial class MatchSim
    {
        public Pick pick; public Way way; public PickAt pickAt; public int pickNo; public int[] shown = { 0, 1, 2 }; public bool struck, replied, pickOdd, pickFresh, leftOut; int[] pickOrder; float pickEnd, pickFor;
        /// Cú ăn điểm: người đỡ gần nhất còn thiếu bao nhiêu giây mới tới được bóng.
        public float WinReach; public bool PickFrozen => pick != null && pickAt == PickAt.Ask;

        void BeginPick(int only)
        {
            pickOrder = new int[Pick.All.Length]; for (int i = 0; i < pickOrder.Length; i++) pickOrder[i] = i; for (int i = pickOrder.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); (pickOrder[i], pickOrder[j]) = (pickOrder[j], pickOrder[i]); }
            if (only >= 0) pickOrder[0] = only; pickNo = 0; coachHold = false; NextPick(); feedIn = 1.9f; foreach (var a in agents) { a.pos = a.home; a.vel = Vector2.zero; } HoldBall();
        }
        void NextPick()
        {
            pick = Pick.All[pickOrder[pickNo]]; lesson = pick.at; mirror = rng.Next(2) * 2 - 1; way = null; pickFresh = true; pickAt = PickAt.Feed;
            for (int i = 2; i > 0; i--) { int j = rng.Next(i + 1); (shown[i], shown[j]) = (shown[j], shown[i]); } Rewind(1.6f);
        }
        void Rewind(float wait) { Setup(); struck = replied = leftOut = false; pickEnd = -1; pickFor = 0; feedIn = wait; }
        /// Chọn cách thứ i (theo thứ tự trong Pick.ways). Lần đầu: bóng bay tiếp. Xem cách khác: bơm lại từ đầu.
        public void Choose(int i) { bool again = pickAt == PickAt.Told; if (!again && pickAt != PickAt.Ask) return; way = pick.ways[i]; pickAt = PickAt.Play; if (again) Rewind(1.3f); if (way.fate != Fate.Leave) drillTarget = new Vector3(way.to.x * mirror, 0, way.to.y); }
        public void PickOn()
        {
            if (pickAt != PickAt.Told) return; if (++pickNo < Pick.Round) { NextPick(); return; }
            phase = Phase.MatchOver; phaseTime = 0; rules.score[0] = 99; Emit(new SimEvent { kind = EvKind.MatchOver, team = 0 });
        }

        void StepPick()
        {
            var a = agents[0]; foreach (var g in agents) if (g.recover > 0) g.recover -= Dt;
            if (pickAt == PickAt.Told) { if (idx + 1 < path.Count) AdvanceBall(false); return; }
            if (!live) { Feeding(); return; }
            pickFor += Dt; AdvanceBall(false); var s = path[idx]; if (s.mark == BallMark.Bounce) rules.bounces = s.bounces;
            if (pickEnd > 0 && (pickEnd -= Dt) <= 0 || pickFor > 9) { pickOdd = pickFor > 9; pickAt = PickAt.Told; coachTries += pickFresh ? 1 : 0; if (pickFresh && way != null && way.worth == 2) coachGood++; pickFresh = false; return; }
            if (pickEnd > 0) return;
            if (!struck)
            {
                Plan(a); if (way == null) { a.home = planStand; if (lesson.leave ? ballPos.z < 0.9f : plan.i >= 0 && plan.i * Dt < 0.5f) pickAt = PickAt.Ask; return; }
                if (way.fate == Fate.Leave) { a.home = a.pos; if (s.mark == BallMark.Bounce) { if (s.bounces == 1) leftOut = !Court.InBounds(s.pos); if (leftOut || s.bounces > 1) pickEnd = 0.45f; } return; }
                if (a.swinging) { a.swingTime += Dt; a.contactIn -= Dt; if (a.contactIn <= 0) Contact(a); return; }
                if (s.bounces > 1) { pickOdd = true; pickEnd = 0.3f; return; }
                a.home = planStand; armedFor = 0.12f; armedBtn = way.use == Shot.Soft ? 1 : way.use == Shot.Lob ? 2 : 0; armedPower = way.power; armedAim = Vector2.zero; HumanSwing(a); return;
            }
            if (replied)
            {
                if (way.fate == Fate.Hold) { Plan(a); a.home = planStand; if (s.mark == BallMark.Bounce) pickEnd = 0.25f; }
                else if (s.mark == BallMark.Bounce && s.bounces > 1 || ballPos.z < -9) pickEnd = 0.3f;
                return;
            }
            if (way.fate == Fate.Net) { if (s.mark == BallMark.Bounce) pickEnd = 0.5f; return; }
            if (way.fate == Fate.Win) { if (s.mark == BallMark.Bounce && s.bounces > 1 || ballPos.z > 9) pickEnd = 0.4f; return; }
            var r = agents[responder]; if (s.bounces > 1) { pickOdd = true; pickEnd = 0.3f; return; }
            if (r.swinging) { r.swingTime += Dt; r.contactIn -= Dt; if (r.contactIn <= 0) Answer(r); return; }
            Plan(r); r.home = planStand; if (plan.i >= 0 && plan.i * Dt <= SwingLead) StartSwing(r, way.fate == Fate.Punish ? Shot.Drive : Shot.Soft, plan.i);
        }
        /// Cú đánh của bạn theo đúng cách đã chọn.
        void Strike(Agent a)
        {
            struck = true; if (pick != Pick.All[0]) rules.hitCount = Mathf.Max(rules.hitCount, 4); var (speed, margin) = Speeds(a.shot, way.power); var to = new Vector3(way.to.x * mirror, Court.BallR, way.to.y); if (way.fate == Fate.Net) { speed = 17; to = new Vector3(Mathf.Lerp(ballPos.x, to.x, 0.45f), 0.48f, -0.02f); }   // nhắm giữa mặt lưới cho rúc hẳn
            Launch(a, ballPos, to, speed, margin, a.shot);
            if (way.fate == Fate.Win) { WinReach = 9; for (int i = 2; i < 4; i++) { var o = BestIntercept(agents[i], Mathf.CeilToInt(0.2f / Dt)); WinReach = Mathf.Min(WinReach, o.i < 0 ? 9 : o.shortage); } } if (way.fate == Fate.Win) for (int i = 2; i < 4; i++) { var f = agents[i]; f.home = f.pos + Vector2.ClampMagnitude(new Vector2(landing.x, landing.z) - f.pos, 1.4f); }
        }
        /// Đối thủ đánh trả: phạt thì dứt điểm vào chỗ trống, còn lại chỉ đưa được bóng nhẹ về phía bạn.
        void Answer(Agent r)
        {
            r.swinging = false; r.recover = 0.34f; replied = true; rules.hitCount = Mathf.Max(rules.hitCount, 4); var me = agents[0]; bool hard = way.fate == Fate.Punish; float x = hard ? (me.pos.x > 0 ? -2.1f : 2.1f) : Mathf.Clamp(me.pos.x * 0.6f, -1.6f, 1.6f);
            if (hard) { var (speed, margin) = Speeds(r.shot, 0.5f); Launch(r, ballPos, new Vector3(x, Court.BallR, -5.0f), speed, margin, r.shot); me.home = me.pos + Vector2.ClampMagnitude(new Vector2(x, -5.6f) - me.pos, 1.3f); }
            else Launch(r, ballPos, new Vector3(x, Court.BallR, -3.9f), 7.2f, 0.45f, Shot.Soft);
        }
    }
}
