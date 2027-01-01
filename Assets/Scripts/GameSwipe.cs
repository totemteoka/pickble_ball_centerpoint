using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Đánh bằng một ngón, nút PLAY, menu mở dần và những thứ làm cú đánh đã tay.
    public partial class Game
    {
        bool swipes; bool SwipeNow => swipes && !demo && !watch && sp != Sp.Duo && !sim.coach && sim.pro == null;
        void SwipeStart()
        {
            hud.fingers = () => swipes; if (!PlayerPrefs.HasKey("swipe") && Newcomer) PlayerPrefs.SetInt("swipe", 1); swipes = PlayerPrefs.GetInt("swipe", 0) == 1;
            if (!PlayerPrefs.HasKey("allopen")) { PlayerPrefs.SetInt("allopen", Newcomer ? 0 : 1); PlayerPrefs.SetInt("menuseen", 1); }   // ai đã chơi từ bản trước thì giữ nguyên mọi nút
        }
        int MenuLevel => PlayerPrefs.GetInt("allopen", 0) == 1 ? MenuPlan.Top : MenuPlan.Level(prog);
        string ControlName => swipes ? "Swipe" : autoRun ? "Buttons" : "Run yourself";
        /// Ba kiểu: vuốt, nút bấm với máy tự chạy, nút bấm và tự chạy lấy.
        void NextControl() { if (swipes) { SetSwipe(false); autoRun = true; } else if (autoRun) autoRun = false; else { autoRun = true; SetSwipe(true); } }
        void SetSwipe(bool on) { swipes = on; PlayerPrefs.SetInt("swipe", on ? 1 : 0); PlayerPrefs.Save(); }

        bool SwipeAct(string a)
        {
            if (a == "go") { hud.stageAt = prog.PlayNext(Random.Range(0, 999)); Act("careerplay"); return true; }
#if PICKLE_POPS
            // chỉ có trong bản chụp thử: mở từng hộp thoại để soi
            if (a == "pop1") { PlayerPrefs.DeleteKey("swipe"); PlayerPrefs.SetInt("menuseen", 99); MenuNews(); return true; } if (a == "pop2") { levelUps = 2; LevelNews(); return true; } if (a == "pop3") { Restore(Backup.Write(Pack())); return true; }
            if (a == "pop4") { hud.Ask(Lang.T("New outfit"), Lang.T(fest.Prize.name), "Wear it now", "Later", null, icon: "gift", gift: true); return true; } if (a == "pop5") { hud.Ask(Lang.T("Daily reminder?"), Lang.T("Evening messages about new challenges and events. You can turn them off in Settings."), "Remind me", "No thanks", icon: "bell"); return true; }
            if (a == "pop6" || a == "pop7") { bool w = a == "pop6"; hud.Result(w, w ? 11 : 6, w ? 7 : 11, 0, 4, 9, 71, 14); hud.ExpNote(prog, w); Prize(20, ""); Go("result"); return true; }
            if (a == "netend") { if (host && sim != null) { sim.rules.score[0] = 10; sim.rules.score[1] = 9; } return true; }
#endif
            if (!a.StartsWith("shut:")) return false; int l = MenuPlan.Opens(a.Substring(5)); hud.Toast(string.Format(Lang.T("Unlocks at level {0}, or matches played: {1}"), l, MenuPlan.GamesFor(l)), 2.6f); return true;
        }
        /// Về menu: báo nút vừa mở, và mời người chơi cũ thử kiểu vuốt đúng một lần.
        void MenuNews()
        {
            int l = MenuLevel, was = PlayerPrefs.GetInt("menuseen", 1); hud.Gates(l); if (shooting || hud.Asking) return;
            if (l > was) { PlayerPrefs.SetInt("menuseen", l); if (PlayerPrefs.GetInt("allopen", 0) == 0) { string s = ""; for (int i = 0; i < MenuPlan.Gated.Length; i++) { int o = MenuPlan.Opens(MenuPlan.Gated[i]); if (o > was && o <= l) s += (s == "" ? "" : ", ") + Lang.T(MenuPlan.Names[i]); } sfx.Chime(); hud.Toast(Lang.T("Now open") + ": " + s, 3.5f); return; } }
            if (PlayerPrefs.HasKey("swipe") || Newcomer) return; PlayerPrefs.SetInt("swipe", 0); PlayerPrefs.Save();
            hud.Ask(Lang.T("New: play with one finger"), Lang.T("Swipe to hit the ball. You run on your own. Change it any time in Settings."), "Try it", "Later", () => { autoRun = true; PlayerPrefs.SetInt("auto", 1); SetSwipe(true); hud.RefreshOptions(); }, icon: "hand", demo: true);
        }
        /// Đọc vệt vuốt: đang vuốt thì chỉ hướng, xong thì ra cú đánh và chờ bóng tới.
        void ReadSwipe(ref HumanInput i)
        {
            var p = hud.swipe; bool serve = sim.phase == Phase.ServePrep && MyServe; float x = sim.agents[0].pos.x; bool high = sim.SmashChance;
            if (p.done is Vector2 d) { p.done = null; hud.Swiped(); var s = Swipe.Read(d, high); i.released = s.btn; i.power = s.power; i.aim = s.Aim(x, serve); i.keep = 1.25f; i.steer = Vector2.zero; return; }
            if (!p.down || p.fired) return; var n = Swipe.Read(p.Move, high); if (!n.tap) i.steer = n.Aim(x, serve);
        }

        // ---------- Đã tay ----------
        float glory, punch;
        /// Cú đánh của bạn: rung theo lực, máy quay giật nhẹ, đánh mạnh thì khựng một nhịp rất ngắn.
        void Feel(SimEvent e)
        {
            if (demo || shooting) return; bool mine = !watch && (e.agent == 0 || sp == Sp.Duo && sim.agents[e.agent].human), sm = e.shot == Shot.Smash; if (!mine) return;
            Phone.Buzz(sm ? 2 : e.strength > 0.55f ? 1 : 0); punch = Mathf.Max(punch, sm ? 1 : 0.25f + 0.45f * e.strength); if (!sm && e.strength > 0.6f) { slowUntil = Time.unscaledTime + 0.035f; Burst(e.pos, true); burstSmall = true; }
        }
        bool burstSmall;
        /// Bóng bay qua tầm với: chậm lại một thoáng, khán giả hò reo.
        void Glory() { if (demo || shooting || sim.drill) return; bool us = sim.rules.lastTeam == 0; if (us || watch || Versus) { glory = 0.5f; sfx.Roar(0.75f); world.Cheer(1.3f); } else sfx.Ooh(0.5f); }
        int oohAt;
        /// Loạt bóng càng dài khán giả càng ồ.
        void Tension() { if (demo || sim.drill) return; int n = sim.phase == Phase.Rally ? sim.rules.hitCount : 0; if (n < oohAt) oohAt = 0; if (n >= 10 && n / 6 > oohAt / 6) { oohAt = n; sfx.Ooh(Mathf.Min(0.6f, 0.25f + n * 0.012f)); world.Cheer(0.5f); } }
        float Slow()
        {
            float dt = Time.unscaledDeltaTime; punch = Mathf.MoveTowards(punch, 0, dt * 4.5f); glory = Mathf.MoveTowards(glory, 0, dt); Tension();
            if (Online) return 1; return Time.unscaledTime < slowUntil ? 0.12f : tipSlow > 0 ? 0.25f : glory > 0 ? Mathf.Lerp(CoachPace, 0.35f, Mathf.Clamp01(glory / 0.18f)) : CoachPace;
        }
    }
}
