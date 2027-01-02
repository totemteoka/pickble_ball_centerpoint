using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Nhân vật tự tạo và kỹ năng trong trận.
    public partial class Game
    {
        Material youM; bool trick, told, off, playAsIs; int fx = -1, tryAt = -1; static readonly Color[] SuperCols = { new Color(1f, 0.85f, 0.15f, 1), new Color(0.75f, 0.35f, 1f, 1), new Color(0.35f, 0.95f, 0.55f, 1), new Color(1f, 0.40f, 0.15f, 1), new Color(0.45f, 0.95f, 1f, 1), new Color(1f, 0.55f, 0.75f, 1), new Color(0.35f, 0.60f, 1f, 1), new Color(0.65f, 0.90f, 1f, 1), new Color(0.95f, 0.95f, 0.70f, 1), new Color(1f, 0.70f, 0.10f, 1), new Color(0.85f, 0.85f, 1f, 1), new Color(0.70f, 1f, 0.25f, 1), new Color(0.40f, 0.85f, 1f, 1), new Color(1f, 0.30f, 0.05f, 1), new Color(0.95f, 0.50f, 1f, 1), new Color(1f, 0.80f, 0.25f, 1) };
        Color SuperCol => SuperCols[Mathf.Max(0, sim.super)];

        bool MeAct(string a)
        {
            if (a.StartsWith("part:")) { prog.me.Turn(a[5] - '0', a[6] == '-' ? -1 : 1); Mine(); return true; }
            switch (a)
            {
                case "me": if (screen == "pick" || screen == "result") Leave(); Mine(false); Go("me"); return true;
                case "meroll": prog.me.Shuffle(new System.Random()); Mine(); return true;
                case "meplay": youAre = Persona.Id; PlayerPrefs.SetInt("you", youAre); sfx.Chime(); Mine(); if (prog.guide == 0) Go("menu"); return true;
                case "supers": tryAt = -1; if (screen == "result" || screen == "supershow") Leave(); hud.ShowSupers(prog, screen != "result" && screen != "supershow" && screen != "skillhelp"); if (PlayerPrefs.GetInt("skillHelp", 0) == 0 && !shooting) { PlayerPrefs.SetInt("skillHelp", 1); Go("skillhelp"); } else Go("supers"); return true;
                case "skillhelp": Go("skillhelp"); return true;
                case "supertry": { int k = tryAt >= 0 ? tryAt : hud.SkillAt; Leave(); Fresh(Sp.Try); tryAt = k; cast = new[] { youAre, mateOf, Coach(), Coach(1) }; NewMatch(false); Go("play"); return true; }
                case "gear0": case "gear1": { var g = Supers.GearFor(hud.SkillAt); if (g.Length > 1) { hud.ShopTo(g[a[4] - '0'], prog); Go("shop"); } return true; }
                case "superpick": if (prog.Equip(hud.SkillAt)) { Keep(); playAsIs = false; } hud.ShowSupers(prog); return true;
                case "superbuy": if (prog.Learn(hud.SkillAt)) { prog.Track(Task.Upgrade, 1); sfx.Chime(); Keep(); } hud.ShowSupers(prog); return true;
                case "super": TrySuper(); return true;
            }
            return false;
        }
        /// Vẽ lại trang nhân vật; đã chỉnh gì là coi như đã tạo. Mũ mua sẵn bỏ ra cho thấy kiểu tóc.
        void Mine(bool changed = true)
        {
            if (changed) { if (!prog.me.made) { youAre = Persona.Id; PlayerPrefs.SetInt("you", youAre); } prog.me.made = true; Keep(); if (faces != null && faces.Length > Persona.Id && faces[Persona.Id]) faces[Persona.Id].Release(); }
            var w = (int[])prog.wear.Clone(); w[(int)Wear.Hat] = -1; hud.ShowMe(prog, youAre == Persona.Id, Model(Persona.Id, w, Wear.Outfit, 0));
        }

        // ---------- Kỹ năng ----------
        void ArmSuper(bool isDemo) { trick = told = false; fx = -1; if (!isDemo && sp == Sp.Online) { off = lentOn = false; sim.GiveSuper(-1, 0); return; } bool on = !isDemo && !watch && drill < 0 && sp != Sp.Duo && sp != Sp.First && sp != Sp.Padel; if (on && (sp == Sp.Try || sp == Sp.Show) && tryAt >= 0) { off = false; sim.GiveSuper(tryAt, Mathf.Max(1, prog.skill[tryAt])); sim.FastCharge(); return; } lentOn = on && lend >= 0; if (lentOn) { off = false; sim.GiveSuper(lend, 1, new Kit(prog.wear)); hud.Toast(Lang.T("Borrowed for this match") + ": " + Lang.T(Supers.Info[lend].name), 3.5f); return; } off = on && prog.Off(prog.using_); sim.GiveSuper(on && !off ? prog.using_ : -1, prog.skill[prog.using_], new Kit(prog.wear)); }
        static string GearNames(int k) { var g = Supers.GearFor(k); return Lang.T(g[0].name) + " + " + Lang.T(g[1].name); }
        static readonly string[] Starts = { "start", "cupplay", "careerplay", "leagueplay", "dailyplay", "festplay" };
        /// Kỹ năng đang chọn thiếu đồ thì nhắc trước khi vào trận: mặc vào, ra cửa hàng hoặc cứ đánh.
        bool Warn(string a)
        {
            int k = prog.using_; bool play = a == "play" && screen != "menu", go = play || System.Array.IndexOf(Starts, a) >= 0; if (!go || playAsIs || lend >= 0 || shooting || watch || sp == Sp.Duo || sp == Sp.First || sp == Sp.Try || !prog.Off(k)) return false;
            if (a == "start" && (hud.picks.Count < hud.need || hud.need == 2 && !one)) return false; var g = Supers.GearFor(k); bool own = prog.owned.Contains(g[0].Key) && prog.owned.Contains(g[1].Key);
            hud.Ask(Lang.T(Supers.Info[k].name) + ": " + Lang.T("off"), string.Format(Lang.T("Wear {0} to use this skill."), GearNames(k)), own ? "Wear them and play" : "See skills", "Play without it", () => { if (own) { foreach (var i in g) if (!prog.Wearing(i)) prog.Use(i); Keep(); Act(a); } else Act("supers"); }, () => { playAsIs = true; Act(a); }, "bag"); return true;
        }
        /// Đổi đồ làm tắt hoặc bật kỹ năng đang dùng thì báo ngay.
        void GearNews() { int k = prog.using_; if (!Supers.Combo(k) || Supers.UsedBy(hud.Chosen) != k) return; playAsIs = false; hud.Toast(Lang.T(Supers.Info[k].name) + ": " + (prog.Off(k) ? string.Format(Lang.T("Wear {0} to use this skill."), GearNames(k)) : Lang.T("ready to use")), 3.5f); }

        // ---------- Kinh nghiệm ----------
        int levelUps; bool Growing => cast[0] == Persona.Id && !watch;
        string Gained(int n) { levelUps += prog.AddExp(n); Keep(); return " · +" + n + " EXP"; }
        string MatchExp(bool win) { if (!Growing) { if (!watch && sp != Sp.Crew) hud.ExpHint(); return ""; } var s = Gained(prog.Earn(Growth.Match(win, smashes, winners, sim.longestRally, sim.level), win, Today, out bool first)); hud.ExpNote(prog, first); return s; }
        string DrillExp(int stars) { if (!Growing) return ""; var s = Gained(prog.Earn(Growth.Practice(stars), false, Today, out _)); hud.ExpNote(prog, false); return s; }
        string TaskExp() { levelUps += prog.AddExp(Growth.Task); return "+" + Growth.Task + " EXP"; }
        System.Collections.IEnumerator LevelSoon() { yield return new WaitForSeconds(1.1f); if (screen == "result") LevelNews(); }
        /// Vừa lên cấp: báo điểm, xu tặng và thứ mới mở.
        void LevelNews()
        {
            if (levelUps == 0 || hud.Asking || shooting) return; int now = prog.Level, was = now - levelUps, gift = 0; levelUps = 0; string open = was < Growth.Club && prog.ClubNew ? Lang.T("My club") : ""; for (int l = was + 1; l <= now; l++) gift += Growth.Gift(l); for (int k = 0; k < Supers.Count; k++) if (Supers.LevelFor(k) > was && Supers.LevelFor(k) <= now && prog.skill[k] == 0) open += (open == "" ? "" : ", ") + Lang.T(Supers.Info[k].name);
            if (prog.ClubOpen) foreach (var n in Club.OpenAt(Mathf.Max(was, Growth.Club), now)) open += (open == "" ? "" : ", ") + Lang.T(n);
            sfx.Chime(); hud.Ask(string.Format(Lang.T("Level {0}!"), now), open == "" ? "" : Lang.T("Now open") + ": " + open, "Use points", "Later", () => { if (screen == "result") Leave(); Act("self"); }, null, "trophy", true, "level:+" + (now - was) + " " + Lang.T("skill points") + "|coin:+" + gift + " " + Lang.T("coins"));
        }
        void TrySuper() { if (Online) return; if (off && screen == "play") { hud.Toast(string.Format(Lang.T("Wear {0} to use this skill."), GearNames(prog.using_)), 3); return; } if (screen == "play" && !demo && !watch) sim.UseSuper(); }
        void ShowSuper(SimEvent e)
        {
            if (e.strength > 0) { trick = true; fx = sim.super; shake = Mathf.Max(shake, 0.8f); Burst(e.pos, true); return; }
            hud.Toast(Lang.T(Supers.Info[sim.super].name) + "!", 1.6f); sfx.Chime(); world.Cheer(0.5f); Burst(new Vector3(rigs[0].pos.x, 0, rigs[0].pos.y), false); if (!shooting) Phone.Buzz(2);
        }
        void SuperTick()
        {
            bool on = sim.super >= 0 && !demo, ready = on && sim.SuperReady, live = on && (sim.primed || sim.superFor > 0); if (off && !demo) { hud.SuperState(prog.using_, 0, false, false, true); youRing.localScale = Vector3.one; youM.SetColor("_Color", new Color(1, 1, 1, 0.30f)); SuperFx(); return; } SuperFx(); hud.SuperState(on ? sim.super : -1, sim.superFor > 0 ? sim.superFor / sim.SuperLasts : sim.primed ? 1 : sim.charge / (float)Mathf.Max(1, sim.SuperNeed), ready, live);
            float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8); youRing.localScale = Vector3.one * (live ? 1.45f + 0.20f * p : ready ? 1.15f + 0.10f * p : 1); var c = SuperCol; youM.SetColor("_Color", live ? new Color(c.r * 1.6f, c.g * 1.6f, c.b * 1.6f, 0.95f) : ready ? new Color(1.6f, 1.2f, 0.35f, 0.8f) : new Color(1, 1, 1, 0.30f));
            if (ready && !told) { told = true; if (PlayerPrefs.GetInt("superTip", 0) < 3) { PlayerPrefs.SetInt("superTip", PlayerPrefs.GetInt("superTip", 0) + 1); hud.Toast(Lang.T("Skill ready! Tap the glowing button."), 3f); } }
        }

        // ---------- Hình của các kỹ năng lạ ----------
        Transform[] copies, foeRings; Material foeM;
        /// Bóng mờ, bóng giả, đuôi lửa và vòng dưới chân đối thủ; chỉ là hình, không đụng tới luật bóng.
        void SuperFx()
        {
            if (copies == null)
            {
                copies = new Transform[2]; for (int i = 0; i < 2; i++) { copies[i] = Instantiate(ball.gameObject, transform).transform; copies[i].gameObject.SetActive(false); var tr = copies[i].GetComponentInChildren<TrailRenderer>(true); if (tr) Destroy(tr.gameObject); }
                foeRings = new Transform[2]; foeM = new Material(youM); for (int i = 0; i < 2; i++) { foeRings[i] = Instantiate(youRing.gameObject, transform).transform; foeRings[i].GetComponent<MeshRenderer>().sharedMaterial = foeM; foeRings[i].gameObject.SetActive(false); }
            }
            if (fx >= 0 && (demo || Replaying || sim.phase != Phase.Rally || sim.rules.lastTeam != 0)) fx = -1; var k = (Super)fx; bool any = fx >= 0;
            float u = any ? Mathf.Clamp01(Mathf.InverseLerp(-1f, 4.5f, ballNow.z)) : 0, fade = any && k == Super.Ghost ? 1 - 0.95f * Mathf.Clamp01(Mathf.Sin(Mathf.PI * Mathf.InverseLerp(-3f, 5f, ballNow.z)) * 1.6f) : 1; ball.localScale = Vector3.one * fade; if (any && k == Super.Ghost) trail.emitting = false;
            for (int i = 0; i < 2; i++) { bool on = any && k == Super.Copy && u < 0.98f; if (copies[i].gameObject.activeSelf != on) copies[i].gameObject.SetActive(on); if (on) { float s = i == 0 ? -1 : 1, w = Mathf.Sin(Mathf.PI * Mathf.InverseLerp(-6.7f, 5.5f, ballNow.z)); copies[i].position = ballNow + new Vector3(s * 1.1f * w, 0.18f * w * s, -0.15f * w); copies[i].rotation = ball.rotation; } }
            bool honey = !demo && sim.super == (int)Super.Honey && sim.superFor > 0, ice = any && k == Super.Ice; foeM.SetColor("_Color", honey ? new Color(1.5f, 0.85f, 0.1f, 0.85f) : new Color(0.4f, 1.1f, 1.7f, 0.9f));
            for (int i = 0; i < 2; i++) { bool on = honey || ice && sim.responder == 2 + i; if (sim.singles && i == 1) on = false; if (foeRings[i].gameObject.activeSelf != on) foeRings[i].gameObject.SetActive(on); if (on) { foeRings[i].position = new Vector3(rigs[2 + i].pos.x, 0.011f, rigs[2 + i].pos.y); foeRings[i].localScale = Vector3.one * (1.7f + 0.15f * Mathf.Sin(Time.time * 6 + i)); } }
        }
    }
}
