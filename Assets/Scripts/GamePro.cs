using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Bài tập kiểu dân chuyên: chọn bài, tường tập, nhận xét và chấm sao.
    public partial class Game
    {
        const int ProRun = 3; int proAt; Transform wall, lane; float tipLeft;

        bool ProAct(string a)
        {
            if (a.StartsWith("pro:")) { StartPro(int.Parse(a.Substring(4)), true); return true; }
            switch (a)
            {
                case "prolist": if (screen != "practice") Lobby(); one = false; hud.ShowPros(prog); Go("pro"); return true;
                case "cardback": case "learnlist": return drill == ProRun ? ProAct("prolist") : CoachAct("coach");
                case "cardgo": if (drill != ProRun) return CoachAct("coachtry"); sim.ProGo(); Guide(); Go("play"); return true;
                case "redo": if (drill == ProRun) StartPro(proAt, false); else StartLesson(lessonAt, false); return true;
            }
            return false;
        }
        void StartPro(int k, bool card)
        {
            watch = inCup = false; stage = -1; drill = ProRun; proAt = k; one = ProDrill.All[k].kind == ProKind.Seven; NewMatch(false); if (!one) { hud.Tags(0, null, false); hud.Tags(1, Lang.T("Coach"), true); hud.Tags(2, null, false); hud.Tags(3, null, false); }
            if (card) { hud.ShowPro(k, prog); Go("lesson"); } else { sim.ProGo(); Guide(); Go("play"); }
        }
        void Guide() { var d = sim.pro; hud.CoachTip(Lang.T(d.name), Lang.T(d.kind == ProKind.Seven ? d.tip : d.how), new Color(1f, 0.83f, 0.30f)); tipLeft = 6; }
        void ProMark(SimEvent e)
        {
            var m = (Mark)(int)e.strength;
            if (m <= Pickle.Mark.GoodLeave) { sfx.Chime(); Burst(e.pos, sim.Wall); if (e.team == 2) hud.Message("+2", "", new Color(1f, 0.85f, 0.35f), 0.5f); if (sim.proStreak % 10 == 0) { world.Cheer(0.5f); bubbleT = Lang.T("Perfect!"); bubble = 1.6f; } return; }
            string body = m == Pickle.Mark.WrongShot ? string.Format(Lang.T(Advice[(int)m]), Lang.T((sim.Wall ? sim.pro.use : sim.beat.use).ToString())) : sim.pro.volley && m == Pickle.Mark.Late ? sim.pro.how : sim.Wall && m == Pickle.Mark.Net ? "Aim above the line." : Advice[(int)m];
            hud.CoachTip(Lang.T(Titles[(int)m]), Lang.T(body), new Color(1f, 0.62f, 0.45f)); tipLeft = 2.6f; bubbleT = Lang.T(Titles[(int)m]); bubble = 1.6f;
        }
        void FinishPro(bool win)
        {
            var d = sim.pro; bool sv = sim.Seven; int n = sv ? sim.rules.score[0] : sim.drillScore, st = sv ? ProDrill.SevenStars(n, sim.rules.score[1]) : d.StarsFor(n); bool fresh = n > prog.proBest[proAt] && !sv; int extra = Mathf.Min(25, sv ? n * 2 : 5 + 10 * n / d.goals[1]), pay = prog.Drilled(proAt, n, st) + extra; prog.coins += extra; if (fresh || st == 3) Confetti.Burst(transform, 7);
            prog.Track(Task.Drill, n); Keep(); hud.Result(win, 0, 0, 0, 0, 0, 0, 0); hud.ProResult(d, sv ? n + " – " + sim.rules.score[1] : n.ToString(), prog.proBest[proAt], sim.longestRally, st, fresh, win); hud.Prize("+" + pay + " " + Lang.T("coins") + (n > 0 ? DrillExp(st) : "")); StartCoroutine(ResultSoon());
        }
        void ProPresent(float dt)
        {
            bool on = sim.pro != null && !demo, w = on && sim.Wall; if (w && !wall) MakeWall(); if (wall) wall.gameObject.SetActive(w); bool lv = on && sim.Seven; if (lv && !lane) MakeLane(); if (lane) lane.gameObject.SetActive(lv); world.netTop.gameObject.SetActive(!w);
            if (!on) { goal.localRotation = Quaternion.identity; return; }
            if (tipLeft > 0 && screen == "play" && (tipLeft -= dt) <= 0) hud.Tip(-1); hud.Point(screen == "play" ? sim.ProButton : -1); bubble -= dt;
            if (!sim.Seven) { string b = bubble > 0 ? bubbleT : null; hud.Say(1, b, b == null ? default : cam.WorldToViewportPoint(rigs[1].b[HumanBuilder.Head].position + Vector3.up * 0.36f)); }
            if (!sim.Seven) { goal.gameObject.SetActive((sim.phase == Phase.Rally || sim.phase == Phase.ServePrep) && !(sim.pro.kind == ProKind.Rally && sim.beat.tol > 5)); }
            if (w) { goal.localRotation = Quaternion.Euler(-90, 0, 0); goal.localScale = Vector3.one * 0.40f; goal.position = new Vector3(sim.drillTarget.x, sim.drillTarget.y, MatchSim.WallFace - 0.015f); aimRing.rotation = goal.localRotation; aimRing.position = new Vector3(sim.aimTarget.x, sim.aimTarget.y, MatchSim.WallFace - 0.025f); }
            else { goal.localRotation = aimRing.rotation = Quaternion.identity; if (sim.pro.kind == ProKind.Rally) goal.localScale = Vector3.one * Mathf.Min(1.2f, sim.beat.tol / 1.35f); }
        }
        void MakeWall()
        {
            var k = new MeshKit(); float top = MatchSim.WallTop, f = MatchSim.WallFace, t = 0.36f; k.color = MeshKit.Hex(0x1F6F78); k.Box(new Vector3(0, top * 0.5f, f + t * 0.5f), new Vector3(6.6f, top, t));
            k.color = MeshKit.Hex(0xF4F1E6); k.Box(new Vector3(0, MatchSim.WallLine - 0.03f, f), new Vector3(6.6f, 0.06f, 0.012f)); k.Box(new Vector3(0, top + 0.05f, f + t * 0.5f), new Vector3(6.72f, 0.10f, t + 0.08f));
            k.color = MeshKit.Hex(0x2B8791); for (int i = -1; i <= 1; i += 2) k.Box(new Vector3(i * 1.65f, top * 0.5f, f), new Vector3(0.03f, top, 0.008f)); wall = k.Spawn("PracticeWall", Mats.Surf("props", 0.25f, 0.05f, 0.08f), transform).transform;
        }
        /// Tô mờ nửa sân không dùng tới.
        void MakeLane()
        {
            var q = new MeshKit(); float a = -Court.HalfW - 0.05f, z = Court.HalfL + 0.05f; q.Face(new Vector3(a, 0.008f, -z), new Vector3(a, 0.008f, z), new Vector3(0, 0.008f, z), new Vector3(0, 0.008f, -z), new Rect(0, 0, 1, 1)); lane = q.Spawn("OffLane", Mats.Fx(3, new Color(0.02f, 0.05f, 0.10f, 0.55f)), transform, false).transform;
        }
    }
}
