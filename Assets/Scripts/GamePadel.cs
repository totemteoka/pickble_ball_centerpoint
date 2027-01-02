using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Chơi thử padel: trang giới thiệu so với pickleball, một trận ngắn có chỉ dẫn, rồi trở lại trang so sánh.
    public partial class Game
    {
        bool PadelOn => sp == Sp.Padel && !demo; Mesh feltMesh, holeMesh; Material holeMat; int padelSaid; bool padelTwo, padelGlass;

        bool PadelAct(string a)
        {
            switch (a)
            {
                case "padel": Leave(); hud.ShowPadel(PlayerPrefs.GetInt("padelRally", 0), PlayerPrefs.GetInt("padelGlass", 0)); Go("padel"); return true;
                case "padelplay":
                    Fresh(Sp.Padel); int x, y; do x = Random.Range(0, 8); while (x == youAre || x == mateOf); do y = Random.Range(0, 8); while (y == youAre || y == mateOf || y == x);
                    cast = new[] { youAre, mateOf, x, y }; NewMatch(false); Go("play"); return true;
            }
            return false;
        }

        /// Đổi bóng, vợt, sân giữa pickleball và padel; gọi trước khi dựng người.
        void PadelGear()
        {
            bool on = PadelOn; hud.PadelBoard(on); HumanBuilder.padel = on; world.Padel(on); var f = ball.GetComponent<MeshFilter>(); var r = ball.GetComponent<MeshRenderer>(); if (!holeMesh) { holeMesh = f.sharedMesh; holeMat = r.sharedMaterial; }
            if (on && !feltMesh)
            {
                var k = new MeshKit(); k.Ellipsoid(Vector3.zero, Vector3.one * 0.058f, 44, 30); for (int i = 0; i < k.v.Count; i++) { var p = k.v[i] / 0.058f; float seam = Mathf.Abs(p.z - 0.85f * (p.x * p.x - p.y * p.y)); k.c[i] = Color32.Lerp(new Color32(250, 250, 240, 255), new Color32(214, 236, 40, 255), Mathf.Clamp01((seam - 0.07f) / 0.05f)); } feltMesh = k.Build("felt");
            }
            f.sharedMesh = on ? feltMesh : holeMesh; r.sharedMaterial = on ? Mats.Surf("felt", 0.08f, 0.16f, 0.10f, 0.4f).Bare() : holeMat;
            if (on) { padelSaid = 0; padelTwo = padelGlass = false; }
        }

        void PadelPresent()
        {
            var u = sim.rules; hud.PadelScore(Padel.Point(u.points[0]), Padel.Point(u.points[1]), u.servingTeam, u.secondServe ? 1 : 2, u.score[0], u.score[1]); if (sim.phase != Phase.ServePrep || sim.phaseTime < 0.05f) return;
            if (sim.phaseTime < 1.05f && !u.secondServe) for (int t = 0; t < 2; t++) if (u.Golden || u.GamePoint(t) && u.score[t] == u.target - 1) { hud.Message(u.Golden ? "DECIDING POINT" : "MATCH POINT", u.Golden ? "40 – 40: the next point wins the game" : t == 0 ? "One point to win" : "Save this one", t == 0 || u.Golden ? Color.white : new Color(1f, 0.72f, 0.62f), 0.2f); break; }
            if (sim.phaseTime < 0.3f) return; string say = padelSaid == 0 ? "Glass all round! Let deep balls bounce off it, then hit" : padelSaid == 1 && u.points[0] + u.points[1] > 0 ? "No kitchen here: volley from anywhere" : padelSaid == 2 && u.points[0] + u.points[1] > 1 ? "The serve must bounce first, and you get two tries" : null;
            if (say != null) { padelSaid++; hud.Toast(Lang.T(say), 4.5f); }
        }
        /// Lỗi lạ với người chơi pickleball thì nói rõ lý do một lần.
        void PadelFault(SimEvent e)
        {
            if (sim.straightIn && !padelGlass) { padelGlass = true; hud.Toast(Lang.T("The ball must bounce before it touches the glass"), 4f); } sim.straightIn = false;
            bool me = e.team == 0; var u = sim.rules; string tail = e.result == RallyResult.Game ? Lang.T(me ? "Game!" : "Game to them") + "  " + u.score[0] + " – " + u.score[1] : e.result == RallyResult.Again ? Lang.T("Second serve") : Lang.T(me ? "Point!" : "Point to them") + "  " + Padel.Point(u.points[0]) + " – " + Padel.Point(u.points[1]);
            hud.Message(lastFault, tail, me ? Color.white : new Color(1f, 0.72f, 0.62f), sim.pointPause - sim.phaseTime - 0.3f);
        }

        void FinishPadel(bool win, int a, int b)
        {
            bool best = sim.longestRally > PlayerPrefs.GetInt("padelRally", 0); if (best) PlayerPrefs.SetInt("padelRally", sim.longestRally); PlayerPrefs.SetInt("padelGlass", PlayerPrefs.GetInt("padelGlass", 0) + sim.offGlass); PlayerPrefs.Save();
            int pay = win ? 20 : 8; prog.coins += pay; prog.Track(Task.Play, 1); if (win) prog.Track(Task.Win, 1); Keep(); hud.Result(win, a, b, 0, smashes, winners, fastest * 3.6f, sim.longestRally); hud.Stat2(Lang.T("Hits off the glass"), sim.offGlass.ToString()); hud.After(null, "Play again", "padelplay", "Padel or pickleball?", "padel"); Prize(pay);
        }
    }
}
