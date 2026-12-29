using UnityEngine;

namespace Pickle
{
    public enum ProKind { Rally, Wall, Serve, Seven }
    /// Một nhịp trong bài: bạn tập đánh tới đâu, bạn nên trả bằng cú gì vào đâu. basket = hết nhịp thì bơm quả mới.
    public class Beat { public Shot use; public Vector2 me, foe, to, target; public float speed = 8, margin = 0.4f, tol = 1.2f; public Shot feed = Shot.Drive; public bool basket; }
    /// Các bài dân chuyên hay tập, một phút mỗi bài.
    public class ProDrill
    {
        public string name, how, tip; public ProKind kind; public Beat[] beats = { }; public bool mix, rising; public Shot use; public bool volley; public float home; public int[] goals = { 6, 12, 18 };
        static Vector2 V(float x, float y) => new Vector2(x, y);
        static Beat Dink(float tx) => new Beat { use = Shot.Soft, me = V(0, -2.65f), foe = V(0, 2.65f), to = V(0, -1.55f), target = V(tx, 1.55f), tol = 1.15f, speed = 5.4f, margin = 0.3f, feed = Shot.Soft };
        static Beat Walk(float z) => new Beat { use = Shot.Soft, me = V(0, z), foe = V(0, 2.75f), to = V(0, Mathf.Min(-1.6f, z + 1.3f)), target = V(0, 1.6f), tol = 1.25f, speed = z < -4 ? 8 : 6, margin = 0.4f };
        public static readonly ProDrill[] All =
        {
            new ProDrill { name = "Wall dinks", goals = new[] { 20, 45, 70 }, kind = ProKind.Wall, use = Shot.Soft, home = -3.0f, how = "Stand close and tap the ball softly against the wall, above the line.", tip = "Hold the paddle loosely. Hit the ring for a double point." },
            new ProDrill { name = "Wall volleys", goals = new[] { 30, 65, 100 }, kind = ProKind.Wall, use = Shot.Drive, volley = true, home = -3.2f, how = "Keep the ball in the air. Do not let it bounce.", tip = "Short punches, paddle up in front of your chest." },
            new ProDrill { name = "Wall drives", goals = new[] { 14, 30, 48 }, kind = ProKind.Wall, use = Shot.Drive, home = -5.6f, how = "Step back and drive the ball low, just above the line.", tip = "Let it bounce once, then hit through the ball." },
            new ProDrill { name = "Cross-court dinks", goals = new[] { 5, 10, 16 }, how = "Dink diagonally with your partner and keep the rally alive.", tip = "Low and patient. Sides change at half time.",
                beats = new[] { new Beat { use = Shot.Soft, me = V(1.6f, -2.65f), foe = V(-1.6f, 2.65f), to = V(1.6f, -1.55f), target = V(-1.75f, 1.55f), tol = 1.15f, speed = 5.6f, margin = 0.3f, feed = Shot.Soft } } },
            new ProDrill { name = "Dinks all around", goals = new[] { 5, 10, 16 }, how = "Dink left, middle and right in turn.", tip = "Follow the ring with the stick.", beats = new[] { Dink(-1.7f), Dink(0), Dink(1.7f), Dink(0) } },
            new ProDrill { name = "Third shot drops", how = "From the baseline, drop every ball into the kitchen.", tip = "Open the paddle face and lift with a slow swing.", goals = new[] { 3, 7, 11 },
                beats = new[] { new Beat { use = Shot.Soft, me = V(0, -6.4f), foe = V(0.6f, 2.75f), to = V(0.3f, -5f), target = V(0, 1.6f), speed = 9.5f, margin = 0.5f, basket = true } } },
            new ProDrill { name = "Drive, then drop", goals = new[] { 5, 11, 17 }, how = "Drive the first ball. Your partner blocks it, then you drop the next one.", tip = "Hard first, soft second.",
                beats = new[] { new Beat { use = Shot.Drive, me = V(0, -6.2f), foe = V(0, 2.75f), to = V(0.2f, -5f), target = V(0, 5.4f), tol = 2.2f, speed = 8.5f, margin = 0.6f }, new Beat { use = Shot.Soft, me = V(0, -5.2f), foe = V(0, 2.75f), to = V(0.1f, -4.1f), target = V(0, 1.6f), speed = 7, margin = 0.35f, feed = Shot.Soft, basket = true } } },
            new ProDrill { name = "Baseline to net", goals = new[] { 6, 12, 19 }, how = "Move one step closer after every soft ball, then work your way back.", tip = "Stop your feet before you hit.", beats = new[] { Walk(-6.3f), Walk(-5.2f), Walk(-4.1f), Walk(-2.75f), Walk(-4.1f), Walk(-5.2f) } },
            new ProDrill { name = "Fast hands", goals = new[] { 12, 26, 40 }, rising = true, how = "Both at the net, volley back and forth. It gets faster and faster.", tip = "Press early and keep the paddle in front of you.",
                beats = new[] { new Beat { use = Shot.Drive, me = V(0, -2.8f), foe = V(0, 2.8f), to = V(0.3f, -5.8f), target = V(0, 5.2f), tol = 9, speed = 6.6f, margin = 0.38f } } },
            new ProDrill { name = "Soft resets", goals = new[] { 7, 15, 23 }, how = "Your partner hits hard at you. Calm every ball down into the kitchen.", tip = "Do not swing back hard. Use Soft and absorb the pace.",
                beats = new[] { new Beat { use = Shot.Soft, me = V(0, -4.3f), foe = V(0.5f, 2.75f), to = V(0.3f, -4.9f), target = V(0, 1.6f), tol = 1.25f, speed = 11, margin = 0.15f } } },
            new ProDrill { name = "Attack the high dink", goals = new[] { 5, 10, 16 }, mix = true, how = "Dink patiently. When one floats up high, attack it.", tip = "Low ball: Soft. High ball: Drive.",
                beats = new[] { Dink(0), new Beat { use = Shot.Drive, me = V(0, -2.8f), foe = V(0, 2.65f), to = V(0.2f, -3.9f), target = V(0, 4.9f), tol = 3, speed = 4.6f, margin = 1.0f, feed = Shot.Soft, basket = true } } },
            new ProDrill { name = "Deep serves", kind = ProKind.Serve, how = "Serve deep into the ring, right box and left box in turn.", tip = "Hold longer for a deeper serve.", goals = new[] { 7, 15, 24 } },
            new ProDrill { name = "Deep returns", how = "Return every serve deep, to one corner and then the other.", tip = "Deep returns keep the serving team back.", goals = new[] { 3, 7, 11 },
                beats = new[] { Ret(-1.5f), Ret(1.5f) } },
            new ProDrill { name = "The 7–11 game", kind = ProKind.Seven, how = "Half court, one against one. You start at the back and need 7 points. Your rival starts at the net and needs 11.", tip = "Drop the ball softly, then move up to the net." },
        };
        static Beat Ret(float tx) => new Beat { use = Shot.Drive, me = V(0, -6.7f), foe = V(-tx * 0.5f, 6.7f), to = V(0.2f, -5.2f), target = V(tx, 5.4f), tol = 1.4f, speed = 11, margin = 0.5f, basket = true };
        public static int Count => All.Length;
        public int StarsFor(int n) => n >= goals[2] ? 3 : n >= goals[1] ? 2 : n >= goals[0] ? 1 : 0;
        /// Trận 7–11: thắng là có sao, đối thủ được càng ít điểm càng nhiều sao.
        public static int SevenStars(int mine, int theirs) => mine < 7 ? 0 : theirs <= 4 ? 3 : theirs <= 7 ? 2 : 1;
    }

    /// Bài tập kiểu dân chuyên: đánh với tường, đánh qua lại với bạn tập, giao bóng, và trận nửa sân 7–11.
    public partial class MatchSim
    {
        public const float WallFace = -0.30f, WallLine = 0.92f, WallTop = 2.7f;
        public ProDrill pro; public bool proHold; public int proK, proStreak; public bool Wall => pro != null && pro.kind == ProKind.Wall; public bool Seven => pro != null && pro.kind == ProKind.Seven; public Beat beat => pro.beats[beatAt];
        int beatAt, wallAt, serveAt; bool proMine, proDone; Mark proMark; float partnerIn = -1; Vector3 wallHit; bool swapped;

        /// Cú đánh nên dùng lúc này (để sáng nút), -1 là không gợi ý.
        public int ProButton => pro == null || Seven || pro.mix ? -1 : pro.kind == ProKind.Serve ? (phase == Phase.ServePrep ? 0 : -1) : (Wall ? pro.use : beat.use) == Shot.Soft ? 1 : 0;

        public void BeginPro(int k)
        {
            proK = k; pro = ProDrill.All[k]; proHold = true; phaseTime = 0; hasLanding = false; responder = -1; rules.BeginRally(); mirror = 1;
            if (Seven) { rules.seven = true; rules.servingTeam = 1; rules.server = 0; EnterServe(); foreach (var a in squad) a.pos = a.home; var r = agents[2].skill; r.reach += 0.45f; r.react *= 0.6f; agents[2].skill = r; return; }   // nửa sân hẹp mà giữ một mình: với xa hơn để đỡ được cú đập
            drill = true; beatAt = 0; if (pro.kind == ProKind.Serve) { rules.servingTeam = 0; rules.server = 0; ServeAgain(); }
            else { phase = Phase.Rally; ballInHand = false; ProSpots(); feedIn = 1.4f; if (Wall) WallRing(); }
            foreach (var a in agents) { a.pos = a.home; a.vel = Vector2.zero; } ProHand();
        }
        public void ProGo() { proHold = false; }
        void ProHand() { if (Seven) { ballPos = HandBall(agents[2]); return; } if (pro.kind == ProKind.Serve) { ballPos = HandBall(agents[0]); return; } var c = agents[Wall ? 1 : 2]; ballPos = Wall ? new Vector3(c.pos.x + 0.35f, 0.95f, c.pos.y + 0.42f) : new Vector3(c.pos.x - 0.35f, 0.95f, c.pos.y - 0.42f); ballVel = Vector3.zero; }
        void ProSpots()
        {
            agents[1].home = CoachSpot; agents[3].home = new Vector2(40, 6); if (Wall) { agents[0].home = new Vector2(0, pro.home); agents[2].home = new Vector2(40, 3); }
            else if (pro.kind == ProKind.Rally) { agents[0].home = Flip(beat.me); agents[2].home = Flip(beat.foe); Aim(); } foreach (var a in agents) a.atNet = false;
        }
        void Aim() => drillTarget = new Vector3(beat.target.x * mirror, 0, beat.target.y);
        void WallRing() { wallAt++; drillTarget = new Vector3(wallAt % 2 == 0 ? -0.9f : 0.9f, pro.use == Shot.Soft ? 1.25f : pro.volley ? 1.5f : 1.35f, WallFace); }
        void ServeAgain()
        {
            rules.rightPlayer[0] = serveAt % 2; EnterServe(); ProSpots(); agents[0].home = SpotFor(agents[0]); agents[2].home = new Vector2(serveAt % 2 == 0 ? -1.7f : 1.7f, Court.HalfL + 1.2f);
            float side = serveAt % 2 == 0 ? 1 : -1; drillTarget = new Vector3(side * (serveAt / 2 % 2 == 0 ? 2.0f : 1.1f), 0, 5.6f); side = Mathf.Sign(ServeTarget(agents[0], 0.5f, Vector2.zero).x); drillTarget.x = side * Mathf.Abs(drillTarget.x);
        }

        /// Đếm giờ và giữ bóng lúc còn đang đọc thẻ bài. Trả về true thì bước này không chạy gì thêm.
        bool ProClock()
        {
            if (proHold) { phaseTime = 0; ProHand(); return true; }
            if (Seven) { if (phase != Phase.ServePrep) return false; StepSevenFeed(); return true; }
            if (phase == Phase.Rally || phase == Phase.ServePrep) drillLeft = Mathf.Max(0, drillLeft - Dt);
            if (phase == Phase.ServePrep && drillLeft <= 0 && !agents[0].swinging) { ProOver(); return true; }
            return false;
        }
        void ProOver() { phase = Phase.MatchOver; phaseTime = 0; rules.score[0] = 99; Emit(new SimEvent { kind = EvKind.MatchOver, team = 0 }); }

        void StepPro()
        {
            var a = agents[0]; if (a.recover > 0) a.recover -= Dt; if (agents[2].recover > 0) agents[2].recover -= Dt;
            if (pro.kind == ProKind.Serve)
            {   // chỉ chấm điểm rơi của quả giao
                AdvanceBall(false); var p = path[idx]; if (p.mark != BallMark.Bounce && idx + 1 < path.Count) return;
                bool box = Court.InServiceBox(p.pos, 1, rules.ServeFromRight); ProScore(p.pos.z < 0 ? Mark.Net : !box ? Mark.Long : Off(p.pos) > 1.5f ? Mark.Off : Mark.Good, box && Off(p.pos) < 0.75f); serveAt++; if (phase == Phase.Rally) ServeAgain(); return;
            }
            if (!live) { ProFeed(); return; }
            AdvanceBall(false); var s = path[idx]; bool mine = rules.lastTeam == 0;
            if (Wall) { StepWall(a, s, mine); return; }
            var c = agents[2]; if (s.mark == BallMark.Bounce && !mine) rules.bounces = s.bounces;
            if (!mine) { if (s.bounces > 1 || idx + 1 >= path.Count || s.mark == BallMark.Net) { ProScore(Mark.Late); Refeed(); return; } ProSwing(a); return; }
            if (partnerIn >= 0)
            {   // bạn tập chạy tới và đánh trả
                partnerIn -= Dt; if (!c.swinging && partnerIn < 0.3f) { c.swinging = true; c.swingTime = 0; c.shot = NextBeat().feed; c.contactPos = path[Mathf.Min(path.Count - 1, idx + Mathf.RoundToInt(partnerIn / Dt))].pos; c.backhand = (c.contactPos.x - c.pos.x) * -1 < -0.08f; }
                if (c.swinging) { c.swingTime += Dt; c.contactIn = partnerIn; }
                if (partnerIn > 0) { if (s.mark == BallMark.Bounce && !proDone) ProScore(proMark); return; }
                c.swinging = false; c.recover = 0.3f; partnerIn = -1; if (!proDone) ProScore(proMark); if (drillLeft <= 0) { ProOver(); return; }
                if (!swapped && proK == 3 && drillLeft < 30) { swapped = true; mirror = -1; Refeed(); return; }   // nửa thời gian thì đổi bên
                beatAt = NextAt(); ProSpots(); Send(c, ballPos); return;
            }
            if (s.mark == BallMark.Bounce || s.mark == BallMark.Net && proMark == Mark.Net || idx + 1 >= path.Count) { if (!proDone) ProScore(proMark); if (s.mark != BallMark.Net) Refeed(); else { live = true; proMark = Mark.Net; Refeed(); } }
        }
        int nextRoll = -1; int NextAt() { if (nextRoll < 0) nextRoll = pro.mix ? (beatAt == 0 && R < 0.38f ? 1 : 0) : (beatAt + 1) % pro.beats.Length; int n = nextRoll; return n; }
        Beat NextBeat() => pro.beats[NextAt()];
        void Refeed()
        {
            live = false; hasLanding = false; responder = -1; partnerIn = -1; armedFor = 0; foreach (var g in agents) { g.swinging = false; g.momentum = 0; } feedIn = 1.0f;
            if (!Wall) { if (proMark <= Mark.GoodLeave && proDone && beat.basket) beatAt = (beatAt + 1) % pro.beats.Length; else if (pro.beats[0].basket == false) beatAt = pro.beats[pro.beats.Length - 1].basket ? 0 : beatAt; nextRoll = -1; } ProSpots(); proDone = false;
        }
        void ProFeed()
        {
            if (drillLeft <= 0) { ProOver(); return; }
            var a = agents[0]; var c = agents[Wall ? 1 : 2]; bool ready = (a.pos - a.home).magnitude < 0.5f && (c.pos - c.home).magnitude < 0.5f; if (feedIn > 0.4f || ready) feedIn -= Dt; if (feedIn > 0.4f || !ready && !c.swinging) { ProHand(); return; }
            var from = Wall ? new Vector3(c.pos.x + 0.5f, 0.9f, c.pos.y + 0.45f) : new Vector3(c.pos.x - 0.45f, 0.9f, c.pos.y - 0.42f);
            if (!c.swinging) { c.swinging = true; c.shot = Wall ? Shot.Soft : beat.feed; c.backhand = false; c.swingTime = 0; c.contactPos = from; }
            c.swingTime += Dt; c.contactIn = feedIn; ballPos = Vector3.Lerp(ballPos, c.contactPos, 0.1f); if (feedIn > 0) return; c.swinging = false; live = true; proDone = false; rules.BeginRally(); rules.hitCount = 4;
            if (Wall) { ToWall(c, from, new Vector3(-0.4f, 1.5f, WallFace), 7); feedRebound = true; } else Send(c, from);
        }
        bool feedRebound;
        /// Bạn tập đánh quả của nhịp hiện tại sang sân bạn.
        void Send(Agent c, Vector3 from)
        {
            var b = beat; nextRoll = -1; proDone = false; float speed = pro.rising ? Mathf.Min(10.5f, b.speed + proStreak * 0.3f) : b.speed; rules.hitCount = 4; rules.lastTeam = 0; rules.bounces = 1; float x = b.to.x * mirror + (R - 0.5f) * 0.5f;
            Launch(c, from, new Vector3(x, Court.BallR, b.to.y), speed, b.margin, b.feed); landingIn = true; responder = 0; planLeave = false;
        }
        void ProSwing(Agent a)
        {
            if (!a.swinging) { HumanSwing(a); Plan(a); a.home = planStand; return; }
            a.swingTime += Dt; a.contactIn -= Dt; if (a.contactIn > 0) return;
            bool inAir = rules.bounces == 0; float by = ballPos.y; Contact(a); if (!live || rules.lastTeam != 0) return;
            if (Wall) return;
            var b = beat; proDone = false; bool right = lastShot == b.use || b.use == Shot.Drive && lastShot == Shot.Smash; proMark = !hasLanding || landing.z < 0 ? Mark.Net : !landingIn ? Mark.Long : !right ? Mark.WrongShot : Off(landing) > b.tol ? Mark.Off : Mark.Good;
            a.home = Flip(b.basket ? b.me : NextBeat().me); partnerIn = -1; if (proMark != Mark.Good || b.basket) return;
            int best = -1; float top = 0; float fz = agents[2].home.y;
            for (int i = 24; i < path.Count && path[i].bounces < 2; i++) { var q = path[i]; if (q.pos.z < 0.5f) continue; if (q.pos.z >= fz - 0.4f && q.pos.y > 0.35f && q.pos.y < 2.1f && (q.bounces == 1 || fz > Court.VolleyLine)) { best = i; break; } if (q.bounces == 1 && q.pos.y > top) { top = q.pos.y; best = i; } }
            if (best < 0) return; partnerIn = best * Dt; var h = path[best].pos; agents[2].home = new Vector2(h.x + 0.5f, Mathf.Max(0.6f, h.z + 0.38f)); if (path[best].bounces == 0) agents[2].home.y = Mathf.Max(agents[2].home.y, Court.VolleyLine + 0.05f);
        }
        float Off(Vector3 p) => new Vector2(p.x - drillTarget.x, p.z - drillTarget.z).magnitude;
        void ProScore(Mark m, bool bull = false)
        {
            proDone = true; proMark = m; bool ok = m <= Mark.GoodLeave; if (ok) { drillScore += bull ? 2 : 1; proStreak++; drillCombo = proStreak; longestRally = Mathf.Max(longestRally, proStreak); } else { proStreak = 0; drillCombo = 0; }
            Emit(new SimEvent { kind = EvKind.Coach, team = bull ? 2 : 0, pos = ballPos, strength = (int)m });
        }

        // ---------- Tường ----------
        Vector3 WallPoint(Shot s, float power, Vector2 aim) => new Vector3(Mathf.Clamp(aim.x * 1.6f, -1.9f, 1.9f), Mathf.Clamp((s == Shot.Soft ? 1.15f : s == Shot.Lob ? 2.0f : pro.volley ? 1.42f : 1.22f) + power * 0.25f + aim.y * 0.25f, 0.5f, WallTop - 0.1f), WallFace);
        /// Điểm nhắm để vẽ vòng: trên tường khi tập với tường, còn lại trên sân.
        Vector3 AimPoint(Agent a, Shot s, float power, Vector2 aim) => Wall ? WallPoint(s, power, aim) : Target(a, s, power, aim, true);
        void ToWall(Agent a, Vector3 from, Vector3 at, float speed)
        {
            float flat = new Vector2(at.x - from.x, at.z - from.z).magnitude; var v = BallPath.Solve(from, at, Mathf.Max(0.15f, flat / speed)); BallPath.Compute(from, v, path, 2.5f); idx = 0; ballPos = from; ballVel = v; rules.hitCount = 5; rules.lastTeam = 0; rules.bounces = 0; hasLanding = false; responder = -1; feedRebound = false; wallHit = at;
            Emit(new SimEvent { kind = EvKind.Hit, agent = a.id, team = a.team, shot = a.shot, pos = from, strength = Mathf.Clamp01(v.magnitude / 18f) });
        }
        void HitWall(Agent a)
        {
            bool bounced1 = rules.bounces > 0; var s = a.shot == Shot.Smash ? Shot.Drive : a.shot; lastShot = s; var at = WallPoint(s, a.power, a.aim); at.x += Gauss() * 0.10f; at.y += Gauss() * 0.07f;
            proMark = s != pro.use ? Mark.WrongShot : pro.volley && bounced1 ? Mark.Late : at.y < WallLine ? Mark.Net : Mark.Good; proDone = false; ToWall(a, ballPos, at, s == Shot.Soft ? 5.2f : s == Shot.Lob ? 5.5f : pro.volley ? 7f : 12f); a.home = new Vector2(0, pro.home);
        }
        void StepWall(Agent a, BallSample s, bool mine)
        {
            if (mine)
            {
                if (s.pos.z < WallFace - Court.BallR && s.bounces == 0) return;
                bool fed = feedRebound; if (!fed) { bool ok = proMark == Mark.Good; float d = new Vector2(s.pos.x - drillTarget.x, s.pos.y - drillTarget.y).magnitude; ProScore(proMark, ok && d < 0.5f); if (ok) WallRing(); if (!ok) { Refeed(); return; } }
                if (drillLeft <= 0) { ProOver(); return; }
                // bóng bật lại: mất bớt lực, bay chéo ít hơn để không trôi khỏi chỗ đứng
                float deep = pro.use == Shot.Soft ? -2.0f : pro.volley ? -4.6f : -4.3f, x = Mathf.Clamp(s.pos.x * 0.75f, -1.3f, 1.3f) + (R - 0.5f) * 0.3f; var from = new Vector3(s.pos.x, s.pos.y, WallFace - Court.BallR);
                var v = BallPath.Solve(from, new Vector3(x, Court.BallR, deep), pro.use == Shot.Soft ? 0.62f : pro.volley ? 0.92f : 0.66f); BallPath.Compute(from, v, path); idx = 0; ballPos = from; ballVel = v; rules.lastTeam = 1; rules.hitCount = 5; rules.bounces = 0; responder = 0; planLeave = false; plannedFor = -1; feedRebound = false;
                foreach (var q in path) if (q.mark == BallMark.Bounce) { landing = q.pos; hasLanding = landingIn = true; break; } Emit(new SimEvent { kind = EvKind.Bounce, pos = from, strength = 0.7f }); return;
            }
            if (s.mark == BallMark.Bounce) rules.bounces = s.bounces;
            if (s.bounces > (pro.volley ? 0 : 1) && !a.swinging || s.bounces > 1 || idx + 1 >= path.Count) { ProScore(Mark.Late); Refeed(); return; }
            ProSwing(a);
        }

        // ---------- Trận nửa sân 7–11 ----------
        public const float Lane = 1.52f;
        void StepSevenFeed()
        {
            var c = agents[2]; ballPos = HandBall(c); ballVel = Vector3.zero; c.settled = (c.pos - c.home).magnitude < 0.3f && (agents[0].pos - agents[0].home).magnitude < 0.4f ? c.settled + Dt : 0; if (phaseTime < 1.4f || c.settled < 0.4f && phaseTime < 5) return;
            ballInHand = false; phase = Phase.Rally; phaseTime = 0; rules.hitCount = 1; rules.lastTeam = 0; rules.bounces = 1; Launch(c, ballPos, new Vector3(Lane + (R - 0.5f), Court.BallR, -5.2f), 8.5f, 0.5f, Shot.Drive); c.atNet = true; agents[0].atNet = false; c.recover = 0.3f;
        }
    }
}
