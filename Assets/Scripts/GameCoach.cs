using System.Collections.Generic;
using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Lớp học với thầy: thẻ giải thích tình huống, đánh mẫu chậm, rồi bạn đánh và được nhận xét từng quả.
    public partial class Game
    {
        const int CoachDrill = 2; int lessonAt; bool said; LineRenderer inLine, outLine; readonly List<Vector3> inP = new List<Vector3>(), outP = new List<Vector3>(); Lesson lined; int linedM;

        bool CoachAct(string a)
        {
            if (a.StartsWith("lesson:")) { StartLesson(int.Parse(a.Substring(7)), true); return true; }
            switch (a)
            {
                case "coach": if (screen != "practice") Lobby(); hud.ShowLessons(prog); Go("coach"); return true;
                case "coachwatch": sim.CoachGo(true); Remember(); Brief(); Go("play"); return true;
                case "coachtry": sim.CoachGo(false); Remember(); Brief(); Go("play"); return true;
                case "coachnext": StartLesson(Mathf.Min(lessonAt + 1, Lesson.Count), true); return true;
                case "coachagain": StartLesson(lessonAt, false); return true;
            }
            return false;
        }
        void StartLesson(int k, bool card)
        {
            watch = inCup = one = false; stage = -1; drill = CoachDrill; lessonAt = k; NewMatch(false); hud.Tags(0, null, false); hud.Tags(1, Lang.T("Coach"), true); hud.Tags(2, null, false); hud.Tags(3, null, false);
            if (sim.pick != null) { StartChoose(); return; } if (card) { hud.ShowLesson(k); Go("lesson"); } else { sim.CoachGo(false); Brief(); Go("play"); }
        }
        /// Dòng nhắc trên đầu màn hình khi chuẩn bị nhận bóng.
        void Brief()
        {
            said = false; var l = sim.lesson; if (sim.coachTest) { hud.CoachTip(Lang.T("Read the ball"), Lang.T("What would you play?"), Color.white); hud.Point(-1); return; }
            hud.CoachTip(Lang.T(sim.coachDemo ? "Watch first" : "Your turn") + ": " + Lang.T(l.name), Lang.T(l.how), new Color(1f, 0.83f, 0.30f)); hud.Point(sim.coachDemo || l.leave ? -1 : l.use == Shot.Soft ? 1 : l.use == Shot.Lob ? 2 : 0);
        }
        static readonly string[] Titles = { "Perfect!", "Good eye!", "Too late", "Another shot", "Into the net", "Too long", "Right shot, wrong spot", "Leave it!", "Mind the kitchen" };
        static readonly string[] Advice = { null, null, "Press a little earlier, while the ball is still coming.", "Use {0} here.", "Open the paddle face a bit more and lift.", "Let go of the button sooner.", "Push the stick toward the ring.", "That ball was going out. Do not swing.", "In the air, hit from behind the kitchen line." };
        Lesson marked; float bubble; string bubbleT;
        void Mark(SimEvent e)
        {
            var m = (Mark)(int)e.strength; bool ok = m <= Pickle.Mark.GoodLeave; var l = marked ?? sim.lesson; if (e.team == 1) { hud.ShowLesson(lessonAt); Go("lesson"); return; }   // đánh mẫu xong: về thẻ bài để bạn bấm thử
            string body = ok ? l.why : m == Pickle.Mark.WrongShot ? string.Format(Lang.T(Advice[(int)m]), Lang.T(l.use == Shot.Smash ? "SMASH" : l.use.ToString())) : Advice[(int)m]; hud.CoachTip(Lang.T(Titles[(int)m]), Lang.T(body), ok ? new Color(0.55f, 1f, 0.55f) : new Color(1f, 0.62f, 0.45f)); hud.Point(-1);
            bubbleT = Lang.T(Titles[(int)m]); bubble = 2f; said = true; if (ok) { sfx.Chime(); world.Cheer(0.4f); Burst(e.pos, false); }
        }
        void FinishCoach()
        {
            int k = lessonAt; bool test = sim.coachTest; int st = sim.pick != null ? Pick.Stars(sim.coachGood) : Lesson.Stars(test, sim.coachGood, sim.coachTries), pay = prog.Learned(k, st); if (st == 3) Confetti.Burst(transform, 7); if (sim.coachGood > 0) prog.Track(Task.Drill, sim.coachGood * 5); Keep();
            hud.Result(true, 0, 0, 0, 0, 0, 0, 0); hud.CoachResult(test, sim.coachGood, sim.coachTries, st); hud.Prize((pay > 0 ? "+" + pay + " " + Lang.T("coins") : "") + (sim.coachGood > 0 ? DrillExp(st) : "")); StartCoroutine(ResultSoon());
        }
        LineRenderer Path3(string n, Color c)
        {
            var g = new GameObject(n); g.transform.SetParent(transform, false); var l = g.AddComponent<LineRenderer>(); l.sharedMaterial = Mats.Fx(2, c); l.widthMultiplier = 0.085f; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.numCapVertices = 2; l.numCornerVertices = 2; l.startColor = l.endColor = Color.white; return l;
        }
        /// Mỗi khung hình: nhịp chậm lúc đánh mẫu, đường bóng gợi ý, lời thầy.
        void CoachPresent(float dt)
        {
            bool on = sim.coach && !demo; if (!on) { if (sim.pro != null && !demo) { if (inLine) inLine.enabled = outLine.enabled = false; return; } if (inLine) { inLine.enabled = outLine.enabled = false; } hud.Point(-1); return; }
            if (sim.pick != null) { ChoosePresent(); return; } if (!sim.coachLive || marked == null) { if (!said) marked = sim.lesson; }
            if (said && !sim.coachLive && sim.agents[2].swinging) Brief();   // thầy bơm quả mới: đổi từ nhận xét sang lời nhắc
            if (!said) marked = sim.lesson;
            if (!inLine) { Lines(); }
            bool show = !sim.coachTest && sim.phase == Phase.Rally && (screen == "lesson" || sim.coachDemo || !said && sim.coachTries < 2); inLine.enabled = show && (screen == "lesson" || sim.coachDemo || !sim.coachLive); outLine.enabled = show && !sim.lesson.leave;
            if (show && (lined != sim.lesson || linedM != sim.mirror)) { lined = sim.lesson; linedM = sim.mirror; sim.CoachLines(inP, outP); inLine.positionCount = inP.Count; inLine.SetPositions(inP.ToArray()); outLine.positionCount = outP.Count; outLine.SetPositions(outP.ToArray()); }
            bubble -= dt; string b = bubble > 0 ? bubbleT : screen == "play" && sim.coachDemo && !sim.coachLive ? Lang.T("Watch first") : null; hud.Say(1, b, b == null ? default : cam.WorldToViewportPoint(rigs[1].b[HumanBuilder.Head].position + Vector3.up * 0.36f));
        }
        /// Đánh mẫu và quả đầu tiên chạy chậm để kịp nhìn.
        float CoachPace => sim.pick != null && !demo ? sim.PickFrozen ? 0 : sim.pickAt == PickAt.Play ? 0.75f : 0.85f : Showing && fx >= 0 ? 0.6f : !sim.coach || demo || !sim.coachLive ? 1 : sim.coachDemo ? 0.5f : !sim.coachTest && sim.coachTries == 0 && sim.rules.lastTeam == 1 ? 0.65f : 1;
    }
}
