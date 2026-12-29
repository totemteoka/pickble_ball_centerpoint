using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Nhân vật tự tạo và kỹ năng trong trận.
    public partial class Game
    {
        Material youM; bool trick, told; static readonly Color[] SuperCols = { new Color(1f, 0.85f, 0.15f, 1), new Color(0.75f, 0.35f, 1f, 1), new Color(0.35f, 0.95f, 0.55f, 1), new Color(1f, 0.40f, 0.15f, 1), new Color(0.45f, 0.95f, 1f, 1), new Color(1f, 0.55f, 0.75f, 1), new Color(0.35f, 0.60f, 1f, 1), new Color(0.65f, 0.90f, 1f, 1) };
        Color SuperCol => SuperCols[Mathf.Max(0, sim.super)];

        bool MeAct(string a)
        {
            if (a.StartsWith("part:")) { prog.me.Turn(a[5] - '0', a[6] == '-' ? -1 : 1); Mine(); return true; }
            switch (a)
            {
                case "me": if (screen == "pick" || screen == "result") Leave(); Mine(false); Go("me"); return true;
                case "meroll": prog.me.Shuffle(new System.Random()); Mine(); return true;
                case "meplay": youAre = Persona.Id; PlayerPrefs.SetInt("you", youAre); sfx.Chime(); Mine(); return true;
                case "supers": hud.ShowSupers(prog, true); Go("supers"); return true;
                case "superpick": if (prog.Equip(hud.SkillAt)) Keep(); hud.ShowSupers(prog); return true;
                case "superbuy": if (prog.Learn(hud.SkillAt)) { prog.Track(Task.Upgrade, 1); sfx.Chime(); Keep(); } hud.ShowSupers(prog); return true;
                case "super": TrySuper(); return true;
            }
            return false;
        }
        /// Vẽ lại trang nhân vật; đã chỉnh gì là coi như đã tạo. Mũ mua sẵn bỏ ra cho thấy kiểu tóc.
        void Mine(bool changed = true)
        {
            if (changed) { prog.me.made = true; Keep(); if (faces != null && faces.Length > Persona.Id && faces[Persona.Id]) faces[Persona.Id].Release(); }
            var w = (int[])prog.wear.Clone(); w[(int)Wear.Hat] = -1; hud.ShowMe(prog, youAre == Persona.Id, Model(Persona.Id, w, Wear.Outfit, 0));
        }

        // ---------- Kỹ năng ----------
        void ArmSuper(bool isDemo) { trick = told = false; bool on = !isDemo && !watch && drill < 0 && sp != Sp.Duo && sp != Sp.First; sim.GiveSuper(on ? prog.using_ : -1, prog.skill[prog.using_]); }
        void TrySuper() { if (screen == "play" && !demo && !watch) sim.UseSuper(); }
        void ShowSuper(SimEvent e)
        {
            if (e.strength > 0) { trick = true; shake = Mathf.Max(shake, 0.8f); Burst(e.pos, true); return; }
            hud.Toast(Lang.T(Supers.Info[sim.super].name) + "!", 1.6f); sfx.Chime(); world.Cheer(0.5f); Burst(new Vector3(rigs[0].pos.x, 0, rigs[0].pos.y), false); if (!shooting) Haptic();
        }
        void SuperTick()
        {
            bool on = sim.super >= 0 && !demo, ready = on && sim.SuperReady, live = on && (sim.primed || sim.superFor > 0); hud.SuperState(on ? sim.super : -1, sim.superFor > 0 ? sim.superFor / Supers.Lasts(sim.superLv) : sim.primed ? 1 : sim.charge / (float)Mathf.Max(1, sim.SuperNeed), ready, live);
            float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8); youRing.localScale = Vector3.one * (live ? 1.45f + 0.20f * p : ready ? 1.15f + 0.10f * p : 1); var c = SuperCol; youM.SetColor("_Color", live ? new Color(c.r * 1.6f, c.g * 1.6f, c.b * 1.6f, 0.95f) : ready ? new Color(1.6f, 1.2f, 0.35f, 0.8f) : new Color(1, 1, 1, 0.30f));
            if (ready && !told) { told = true; if (PlayerPrefs.GetInt("superTip", 0) < 3) { PlayerPrefs.SetInt("superTip", PlayerPrefs.GetInt("superTip", 0) + 1); hud.Toast(Lang.T("Skill ready! Tap the glowing button."), 3f); } }
        }
    }
}
