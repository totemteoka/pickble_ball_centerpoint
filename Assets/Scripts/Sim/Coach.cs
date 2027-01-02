using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    /// Hướng mặt vợt lúc chạm bóng: ngửa, thẳng, úp, hoặc giữ yên không đánh.
    public enum Paddle { Open, Flat, Down, Still }
    public enum Mark { Good, GoodLeave, Late, WrongShot, Net, Long, Off, ShouldLeave, Kitchen }

    /// Một tình huống bóng: ai đứng đâu, bóng tới thế nào, nên đánh gì và vào đâu. Toạ độ tính cho bản không lật; lật gương thì đổi dấu x.
    public class Lesson
    {
        public string name, see, how, why; public Shot use; public Paddle paddle; public Vector2 me, foe, foe2; public float fromY, speed, margin; public Vector2 to, target; public float tol; public bool bounce, leave; public Shot feed = Shot.Drive;
        public float Tilt => paddle == Paddle.Open ? (use == Shot.Lob ? 42 : 26) : paddle == Paddle.Down ? -28 : 0;

        public static readonly Lesson[] All =
        {
            new Lesson { name = "Deep return", see = "The serve lands deep, close to your baseline.", how = "Hold Drive a little and send it deep down the middle.", why = "A deep ball keeps them far from the net.",
                use = Shot.Drive, paddle = Paddle.Flat, me = new Vector2(0, -6.7f), foe = new Vector2(1.4f, 6.8f), foe2 = new Vector2(-1.5f, 6.6f), fromY = 0.8f, speed = 11, margin = 0.5f, to = new Vector2(0.3f, -5.3f), target = new Vector2(0, 5.4f), tol = 1.5f, bounce = true },
            new Lesson { name = "Third shot drop", see = "You are at the back. Both rivals wait at the net.", how = "Use Soft so the ball drops into their kitchen.", why = "They cannot smash a low ball, and you gain time to reach the net.",
                use = Shot.Soft, paddle = Paddle.Open, me = new Vector2(0.2f, -6.4f), foe = new Vector2(1.4f, 2.75f), foe2 = new Vector2(-1.4f, 2.75f), fromY = 1.1f, speed = 9.5f, margin = 0.5f, to = new Vector2(0.4f, -5.0f), target = new Vector2(0, 1.6f), tol = 1.2f, bounce = true },
            new Lesson { name = "Dink", see = "Everyone is at the net and the ball bounces low.", how = "Use Soft and push the stick diagonally across.", why = "The diagonal is longer and the net is lower in the middle, so it is the safest path.",
                use = Shot.Soft, paddle = Paddle.Open, me = new Vector2(1.5f, -2.6f), foe = new Vector2(1.4f, 2.7f), foe2 = new Vector2(-1.5f, 2.7f), fromY = 0.6f, speed = 5.6f, margin = 0.35f, to = new Vector2(1.6f, -1.5f), target = new Vector2(-2.0f, 1.6f), tol = 1.15f, bounce = true, feed = Shot.Soft },
            new Lesson { name = "High ball", see = "The ball floats high above you.", how = "Press Drive as soon as the button glows.", why = "A high ball is your best chance to finish the point.",
                use = Shot.Smash, paddle = Paddle.Down, me = new Vector2(0, -4.6f), foe = new Vector2(1.3f, 5.2f), foe2 = new Vector2(-1.6f, 5.0f), fromY = 0.8f, speed = 5.4f, margin = 1.7f, to = new Vector2(0.3f, -4.2f), target = new Vector2(0, 4.7f), tol = 2.9f, feed = Shot.Lob },
            new Lesson { name = "Punch volley", see = "You are at the net and a fast ball comes at chest height.", how = "Press Drive early, a short punch between the two rivals.", why = "They hesitate over who should take a ball in the middle.",
                use = Shot.Drive, paddle = Paddle.Flat, me = new Vector2(0, -2.75f), foe = new Vector2(1.7f, 5.2f), foe2 = new Vector2(-1.7f, 5.0f), fromY = 0.9f, speed = 11, margin = 0.38f, to = new Vector2(0.4f, -6.0f), target = new Vector2(0, 5.2f), tol = 1.5f },
            new Lesson { name = "Lob over them", see = "Both rivals lean in, right at the net.", how = "Use Lob and send it deep over their heads.", why = "They must turn and run back while you take the net.",
                use = Shot.Lob, paddle = Paddle.Open, me = new Vector2(0.3f, -2.8f), foe = new Vector2(1.2f, 2.6f), foe2 = new Vector2(-1.3f, 2.6f), fromY = 0.6f, speed = 5.8f, margin = 0.35f, to = new Vector2(0.4f, -1.7f), target = new Vector2(0, 5.7f), tol = 1.6f, bounce = true, feed = Shot.Soft },
            new Lesson { name = "Find the gap", see = "One rival was pulled wide and left a gap.", how = "Use Drive and push the stick toward the gap.", why = "Make them run instead of hitting straight at them.",
                use = Shot.Drive, paddle = Paddle.Flat, me = new Vector2(0.2f, -5.8f), foe = new Vector2(-2.9f, 5.4f), foe2 = new Vector2(-1.3f, 3.6f), fromY = 0.8f, speed = 9.5f, margin = 0.5f, to = new Vector2(0.4f, -4.8f), target = new Vector2(2.2f, 5.4f), tol = 1.35f, bounce = true },
            new Lesson { name = "Ball at your feet", see = "A hard ball dips down to your feet.", how = "Do not hit hard. Use Soft and lift it gently over the net.", why = "Hitting a low ball hard puts it in the net or sets up their smash.",
                use = Shot.Soft, paddle = Paddle.Open, me = new Vector2(0, -4.6f), foe = new Vector2(1.2f, 2.8f), foe2 = new Vector2(-1.4f, 2.8f), fromY = 1.35f, speed = 12, margin = 0.12f, to = new Vector2(0.4f, -4.0f), target = new Vector2(0, 1.6f), tol = 1.2f, bounce = true },
            new Lesson { name = "Let it fly", see = "A hard ball flies past you, high and long.", how = "Do not press anything. Let it land outside.", why = "Hit from close range, a ball above your shoulder usually flies out.",
                use = Shot.Drive, paddle = Paddle.Still, me = new Vector2(-0.4f, -4.4f), foe = new Vector2(1.0f, 4.6f), foe2 = new Vector2(-1.6f, 4.6f), fromY = 1.3f, speed = 15, margin = 1.0f, to = new Vector2(0.9f, -8.6f), leave = true },
        };
        public const int Need = 3, TestBalls = 10; public static int Count => All.Length;
        /// Sao của một bài theo số lần thử; bài kiểm tra theo số quả đúng.
        public static int Stars(bool test, int good, int tries) => test ? (good >= 10 ? 3 : good >= 8 ? 2 : good >= 6 ? 1 : 0) : good < Need ? 0 : tries <= Need ? 3 : tries <= Need + 2 ? 2 : 1;
    }

    /// Lớp học: thầy dựng tình huống, đánh mẫu, rồi chấm từng quả của bạn.
    public partial class MatchSim
    {
        public bool coach, coachTest, coachDemo, coachHold = true; public bool coachLive => live; public Lesson lesson; public int mirror = 1, coachGood, coachTries; public bool CoachDone => !coachDemo && (coachTest ? coachTries >= Lesson.TestBalls : coachGood >= Lesson.Need);
        public static readonly Vector2 CoachSpot = new Vector2(-4.0f, -3.4f); int[] order;
        /// k = Lesson.Count là bài kiểm tra: trộn đủ các tình huống.
        public void BeginCoach(int k, int only = -1)
        {
            drill = coach = true; coachTest = k >= Lesson.Count; phase = Phase.Rally; phaseTime = 0; ballInHand = false; hasLanding = false; responder = -1; rules.BeginRally(); if (k > Lesson.Count) { coachTest = true; BeginPick(only); return; }
            if (coachTest) { order = new int[Lesson.TestBalls]; for (int i = 0; i < order.Length; i++) order[i] = i % Lesson.Count; for (int i = order.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); (order[i], order[j]) = (order[j], order[i]); } }
            lesson = Lesson.All[coachTest ? order[0] : k]; if (coachTest) mirror = rng.Next(2) * 2 - 1; Setup(); feedIn = 1.6f; foreach (var a in agents) { a.pos = a.home; a.vel = Vector2.zero; } HoldBall();
        }
        /// Đánh mẫu (demo) hoặc tới lượt bạn; đánh lại từ quả hiện tại.
        public void CoachGo(bool demo) { coachDemo = demo; coachHold = false; if (!coachTest && !demo && coachTries == 0) mirror = 1; Setup(); feedIn = demo ? 1.2f : 1.5f; }
        Vector2 Flip(Vector2 v) => new Vector2(v.x * mirror, v.y);
        void Setup()
        {
            live = false; hasLanding = false; responder = -1; armedFor = 0; var l = lesson; Vector2[] at = { Flip(l.me), CoachSpot, Flip(l.foe), Flip(l.foe2) };
            for (int i = 0; i < 4; i++) { agents[i].home = at[i]; agents[i].atNet = false; agents[i].swinging = false; agents[i].momentum = 0; } drillTarget = new Vector3(l.target.x * mirror, 0, l.target.y);
        }
        Vector3 FeedFrom => new Vector3(lesson.foe.x * mirror - 0.45f, lesson.fromY, lesson.foe.y - 0.42f);
        void HoldBall() { var c = agents[2]; ballPos = new Vector3(c.pos.x - 0.35f, 0.95f, c.pos.y - 0.42f); ballVel = Vector3.zero; }

        /// Người bơm bóng vung vợt rồi thả quả bóng của tình huống.
        void Feeding()
        {
            var c = agents[2]; var l = lesson; if (coachHold) { HoldBall(); return; }
            bool ready = true; for (int i = 0; i < 4; i++) ready &= (agents[i].pos - agents[i].home).magnitude < 0.45f; if (feedIn > 0.5f || ready) feedIn -= Dt; if (feedIn > 0.5f) { HoldBall(); return; }
            if (!c.swinging) { if (!ready) { HoldBall(); return; } c.swinging = true; c.shot = l.feed; c.backhand = false; c.swingTime = 0; c.contactPos = FeedFrom; }
            c.swingTime += Dt; c.contactIn = feedIn; ballPos = Vector3.Lerp(ballPos, c.contactPos, 0.1f); if (feedIn > 0) return;
            c.swinging = false; live = true; rules.BeginRally(); rules.hitCount = l.bounce ? 1 : 4; rules.lastTeam = 0; rules.bounces = 1;
            Launch(c, FeedFrom, new Vector3(l.to.x * mirror, Court.BallR, l.to.y), l.speed, l.margin, l.feed); landingIn = !l.leave; responder = 0; planLeave = l.leave; return;
        }
        void StepCoach()
        {
            if (pick != null) { StepPick(); return; }
            var a = agents[0]; var c = agents[2]; var l = lesson; if (a.recover > 0) a.recover -= Dt; if (c.recover > 0) c.recover -= Dt;
            if (!live)
            {
                if (CoachDone && feedIn < 0.9f) { phase = Phase.MatchOver; phaseTime = 0; rules.score[0] = 99; Emit(new SimEvent { kind = EvKind.MatchOver, team = 0 }); return; }
                Feeding(); return;
            }
            if (coachDemo && rules.lastTeam == 1 && !l.leave) { armedFor = 0.12f; armedBtn = l.use == Shot.Soft ? 1 : l.use == Shot.Lob ? 2 : 0; armedPower = 0.5f; armedAim = Vector2.zero; }
            AdvanceBall(false); var s = path[idx]; bool mine = rules.lastTeam == 0;
            if (s.mark == BallMark.Bounce)
            {
                if (mine) { Judge(s.pos); return; }
                rules.bounces = s.bounces; if (l.leave) { Rule(Mark.GoodLeave); return; }
            }
            if (s.bounces > 1 || idx + 1 >= path.Count || !mine && s.mark == BallMark.Net) { Rule(mine ? Mark.Net : Mark.Late); return; }
            if (mine) return;
            if (a.swinging)
            {
                a.swingTime += Dt; a.contactIn -= Dt; if (a.contactIn > 0) return; Contact(a); if (!live || rules.lastTeam != 0) return; if (l.leave) { Rule(Mark.ShouldLeave); return; }
                for (int i = 2; i < 4; i++) { var f = agents[i]; f.home = f.pos + Vector2.ClampMagnitude(new Vector2(landing.x, landing.z) - f.pos, 1.1f); }   // đối thủ nhào theo bóng nhưng không kịp
                return;
            }
            HumanSwing(a); if (l.leave) return; Plan(a); a.home = planStand;
        }
        void Judge(Vector3 p)
        {
            var l = lesson; bool right = lastShot == l.use || l.use == Shot.Drive && lastShot == Shot.Smash;
            Rule(!right ? (l.use == Shot.Smash && lastShot == Shot.Drive ? Mark.Late : Mark.WrongShot) : p.z < 0 ? Mark.Net : !Court.InBounds(p) ? Mark.Long : new Vector2(p.x - drillTarget.x, p.z - drillTarget.z).magnitude > l.tol ? Mark.Off : Mark.Good);
        }
        void Rule(Mark v)
        {
            bool ok = v <= Mark.GoodLeave, shown = coachDemo; if (!shown) { coachTries++; if (ok) coachGood++; }
            Emit(new SimEvent { kind = EvKind.Coach, team = shown ? 1 : 0, pos = ballPos, strength = (int)v }); if (shown) { coachHold = true; live = false; hasLanding = false; responder = -1; feedIn = 1.5f; return; }
            if (!CoachDone) { if (coachTest) lesson = Lesson.All[order[coachTries]]; mirror = coachTest ? rng.Next(2) * 2 - 1 : ok ? -mirror : mirror; }
            Setup(); feedIn = ok ? 2.7f : 3.6f;
        }

        /// Đường bóng tới và đường đánh nên có, để vẽ lên sân.
        public void CoachLines(List<Vector3> into, List<Vector3> outof)
        {
            into.Clear(); outof.Clear(); var l = lesson; var p = new List<BallSample>(700); var from = FeedFrom; BallPath.Compute(from, BallPath.SolveOverNet(from, new Vector3(l.to.x * mirror, Court.BallR, l.to.y), l.speed, l.margin, l.feed == Shot.Lob ? 5.2f : 3.6f), p);
            float line = l.me.y + 0.4f; Vector3 hit = p[0].pos;
            for (int i = 0; i < p.Count; i++) { hit = p[i].pos; if (i % 3 == 0) into.Add(hit); if (l.leave ? p[i].bounces > 0 : p[i].bounces > 1 || l.use == Shot.Smash && hit.z < 0 && p[i].vel.y < 0 && hit.y < 2.15f || l.use != Shot.Smash && hit.z < line && (p[i].bounces > 0 || !l.bounce) && (!l.bounce || p[i].vel.y < 1.2f)) break; }
            if (l.leave) return; var (speed, margin) = Speeds(l.use, 0.5f); p.Clear(); BallPath.Compute(hit, BallPath.SolveOverNet(hit, new Vector3(l.target.x * mirror, Court.BallR, l.target.y), speed, margin, l.use == Shot.Lob ? 5.2f : 3.6f), p);
            for (int i = 0; i < p.Count && p[i].bounces == 0; i += 3) outof.Add(p[i].pos);
        }
        static (float speed, float margin) Speeds(Shot s, float power) => s == Shot.Smash ? (Mathf.Lerp(21f, 29f, power), 0.10f) : s == Shot.Soft ? (Mathf.Lerp(5.6f, 6.6f, power), 0.16f) : s == Shot.Lob ? (Mathf.Lerp(5.2f, 6.2f, power), 1.9f) : (Mathf.Lerp(11f, 17f, power), 0.14f);
    }
}
