using UnityEngine;
using Pickle.UI;

namespace Pickle
{
    /// Hướng dẫn trong những trận đầu: mỗi mẹo hiện đúng lúc cần, làm được rồi thì không nhắc lại.
    public partial class Game
    {
        // 0 giao bóng, 1 đỡ bóng, 2 chỉ hướng, 3 đập, 4 bếp, 5 tính điểm
        int tips, tip = -1; float tipFor, tipSlow; bool tipHeld;
        void Learn(int t) { tips |= 1 << t; tip = -1; PlayerPrefs.SetInt("tips", tips); }
        void Tips(HumanInput inp)
        {
            if ((sim.coach || sim.pro != null) && !demo) { tip = -1; tipSlow = 0; return; } float dt = Time.unscaledDeltaTime; tipSlow = Mathf.MoveTowards(tipSlow, 0, dt); bool on = !demo && !watch && sp != Sp.Duo && sp != Sp.Padel && Clock > noteT && drill < 0 && !shooting && screen == "play" && tips != 63 && !sim.disputing; bool Known(int t) => (tips >> t & 1) != 0;
            if (!on) { tip = -1; hud.Tip(-1); return; }
            bool coming = sim.phase == Phase.Rally && sim.responder == 0 && sim.rules.lastTeam == 1 && !sim.agents[0].swinging; int want = -1;
            if (MyServe && !Known(0)) want = 0; else if (coming && !Known(1)) want = 1; else if (coming && sim.SmashChance && !Known(3)) want = 3;
            else if (coming && Known(1) && !Known(2)) want = 2; else if (coming && Known(2) && !Known(4) && sim.hasLanding && sim.landing.z > -Court.Kitchen) want = 4; else if (sim.phase == Phase.PointOver && Known(1) && !Known(5)) want = 5;
            if (want >= 0 && want != tip) { tip = want; tipFor = 0; if (want == 1 || want == 3 || want == 4) tipSlow = 3.2f; }
            if (tip < 0) return; tipFor += dt; hud.Tip(tip, SwipeNow);
            if ((inp.held >= 0 || inp.released >= 0 || SwipeNow && hud.swipe.down) && tipFor > 0.25f) tipSlow = 0;
            if (tip == 0 && sim.agents[0].swinging || (tip == 1 || tip == 3) && sim.agents[0].swinging && tipFor > 0.4f || tip == 2 && (inp.steer.magnitude > 0.4f && tipFor > 0.8f || tipFor > 7) || tip >= 4 && tipFor > 4.5f || tipFor > 14) { Learn(tip); hud.Tip(-1); }
            else if (want < 0 && tipFor > 3.5f && tip != 0) { if (tip == 2 || tip > 3) Learn(tip); tip = -1; hud.Tip(-1); }   // mẹo chỉ để đọc: đọc xong là thôi
        }
    }
}
