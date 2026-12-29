using UnityEngine;

namespace Pickle
{
    /// Bài tập: huấn luyện viên bơm bóng, bạn đánh vào vòng đích trong một phút.
    public partial class MatchSim
    {
        public bool drill, drillSmash; public float drillLeft = 60; public int drillScore, drillCombo; public Vector3 drillTarget;
        float feedIn = 2.6f; bool live; int feeds;

        public void BeginDrill(bool smash)
        {
            drill = true; drillSmash = smash; phase = Phase.Rally; phaseTime = 0; ballInHand = false; hasLanding = false; responder = -1; rules.BeginRally();
            Vector2[] at = { new Vector2(0, -5.6f), new Vector2(-5.2f, -5.6f), new Vector2(0.6f, 6.2f), new Vector2(5.2f, 6f) };
            for (int i = 0; i < 4; i++) { agents[i].pos = agents[i].home = at[i]; agents[i].atNet = false; }
            NextTarget(); ballPos = agents[2].pos.x * Vector3.right + new Vector3(-0.3f, 1f, agents[2].pos.y - 0.4f);
        }
        void NextTarget() { float x = new[] { -1.9f, 0, 1.9f }[(feeds + rng.Next(1, 3)) % 3]; bool near = !drillSmash && feeds % 3 == 2; drillTarget = new Vector3(x, 0, near ? 1.75f : drillSmash ? 4.7f : 5.3f); }

        void StepDrill()
        {
            var a = agents[0]; var c = agents[2]; if (feeds > 0) drillLeft = Mathf.Max(0, drillLeft - Dt);
            if (a.recover > 0) a.recover -= Dt;
            if (!live)
            {
                a.home = new Vector2(0, drillSmash ? -4.6f : -5.6f); if (drillLeft <= 0) { phase = Phase.MatchOver; phaseTime = 0; rules.score[0] = 99; Emit(new SimEvent { kind = EvKind.MatchOver, team = 0 }); return; }
                feedIn -= Dt; if (feedIn > 0.5f) return;
                if (!c.swinging) { c.swinging = true; c.shot = drillSmash ? Shot.Lob : Shot.Drive; c.backhand = false; c.swingTime = 0; c.contactPos = new Vector3(c.pos.x - 0.55f, 0.95f, c.pos.y - 0.4f); }
                c.swingTime += Dt; c.contactIn = feedIn; ballPos = c.contactPos; if (feedIn > 0) return;
                c.swinging = false; feeds++; live = true; rules.BeginRally(); rules.hitCount = 4; rules.lastTeam = 0;
                float x = R * 3.2f - 1.6f; Launch(c, c.contactPos, new Vector3(x, Court.BallR, drillSmash ? -4.2f : -4.9f), drillSmash ? 5.4f : 9.5f, drillSmash ? 1.7f : 0.5f, drillSmash ? Shot.Lob : Shot.Drive); responder = 0; planLeave = false; return;
            }
            AdvanceBall(false); var s = path[idx]; bool mine = rules.lastTeam == 0;
            if (s.mark == BallMark.Bounce) { if (!mine) rules.bounces = s.bounces; else { Score(s.pos); return; } }
            if (s.bounces > 1 || idx + 1 >= path.Count || !mine && s.mark == BallMark.Net) { Miss(); return; }
            if (mine) return;
            if (a.swinging) { a.swingTime += Dt; a.contactIn -= Dt; if (a.contactIn <= 0) Contact(a); return; }
            HumanSwing(a); Plan(a); a.home = planStand;
        }
        /// Càng gần tâm càng nhiều điểm; trúng liên tiếp được cộng thêm, đập trúng được gấp đôi.
        void Score(Vector3 p)
        {
            float d = new Vector2(p.x - drillTarget.x, p.z - drillTarget.z).magnitude; int n = p.z < 0 || !Court.InBounds(p) ? 0 : d < 0.7f ? 5 : d < 1.3f ? 3 : d < 2.1f ? 1 : 0;
            if (n == 0) { Miss(); return; }
            n += Mathf.Min(drillCombo, 3); if (drillSmash && lastShot == Shot.Smash) n *= 2; drillCombo++; drillScore += n; Next(); Emit(new SimEvent { kind = EvKind.Drill, team = 0, pos = p, strength = n });
        }
        void Miss() { drillCombo = 0; Next(); Emit(new SimEvent { kind = EvKind.Drill, team = 0, pos = ballPos }); }
        void Next() { live = false; hasLanding = false; responder = -1; armedFor = 0; agents[0].swinging = false; agents[0].momentum = 0; feedIn = 1.15f; NextTarget(); }
    }
}
