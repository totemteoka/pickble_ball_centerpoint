using UnityEngine;
using UnityEngine.Rendering.Universal;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Thử thách ngày, mùa giải, đội câu lạc bộ, trang trí sân và hai người chơi chung một máy.
    public partial class Game
    {
        enum Sp { None, Daily, League, Crew, Duo, First, Fest, Try, Show, Grad, Online, Padel }
        Sp sp; bool duoTeam; Daily daily; RenderTexture[] guestFaces; bool Versus => sp == Sp.Duo && !duoTeam && !demo; bool Both => watch || sp == Sp.Duo;
        /// Mã người từ 100 trở lên là khách của câu lạc bộ.
        const int Guest = 100; static Character Who(int c) => c < Guest ? GameConfig.Of(c) : c > Pupil ? new Character(Persona.Names[c - Pupil - 1], 6, 6, 6) : Crew.Guests[c - Guest];
        /// Mã từ 121 trở lên là học trò: 121 cộng số thứ tự tên.
        const int Pupil = Wardrobe.Pupil; Club.Kid gradKid; Club.Kid[] gradFoe;
        string NameOf(int seat) => Online && seat == 0 && Who(cast[0]).name == Who(cast[Pal]).name ? Lang.T("You") : sp == Sp.Duo && !demo && (duoTeam ? seat < 2 : seat == 0 || seat == 2) ? string.Format(Lang.T("Player {0}"), seat == 0 ? 1 : 2) : Lang.T(Who(cast[seat]).name);
        static int DaysLeft => Season.DaysLeft(System.DateTime.Now); int Second => duoTeam ? 1 : 2;

        bool ModeAct(string a)
        {
            if (sp == Sp.Duo && a == "pick") a = duoTeam ? "duoteam" : "duovs"; else if (a == "pick") sp = Sp.None;
            if (a.StartsWith("crewpick:")) { if (prog.crew.Pick(int.Parse(a.Substring(9)))) Keep(); hud.ShowTeam(prog, guestFaces); return true; }
            if (a.StartsWith("crew:")) { if (prog.crew.Pay(int.Parse(a.Substring(5)), prog)) { sfx.Chime(); Keep(); } hud.ShowTeam(prog, guestFaces); return true; }
            bool done = false; PackAct(a, ref done); if (!done) AdAct(a, ref done); if (done || ShowAct(a) || MeAct(a)) return true;
            switch (a)
            {
                case "league": Leave(); teamFor = "cup"; if (prog.season.Sync(Season.Month(System.DateTime.Now))) Keep(); hud.ShowLeague(prog, youAre, mateOf, DaysLeft); Go("league"); return true;
                case "leagueteam": teamFor = "league"; Faces(); hud.BeginPick(2); Go("pick"); return true;
                case "leagueplay": { var s = prog.season; if (s.Over) return true; Fresh(Sp.League); var f = s.Faces(s.Foe, youAre, mateOf); cast = new[] { youAre, mateOf, f[0], f[1] }; NewMatch(false); Go("play"); return true; }
                case "daily": Leave(); prog.Today(Today); daily = Daily.Get(Today, youAre, mateOf); hud.ShowDaily(prog, daily, Today); Go("daily"); return true;
                case "dailyplay": Fresh(Sp.Daily); daily = Daily.Get(Today, youAre, mateOf); one = daily.solo; cast = daily.cast; NewMatch(false); Go("play"); return true;
                case "team": Leave(); GuestFaces(); hud.ShowTeam(prog, guestFaces); Go("team"); return true;
                case "crewplay": case "crewwatch": { var w = prog.crew; if (!w.Ready) return true; Fresh(Sp.Crew); watch = a == "crewwatch"; var f = w.Foes; cast = new[] { Guest + w.a, Guest + w.b, Guest + f[0], Guest + f[1] }; NewMatch(false); Go("play"); return true; }
                case "duo": Leave(); Go("duo"); return true;
                case "duovs": case "duoteam": Leave(); Fresh(Sp.Duo); duoTeam = a == "duoteam"; one = !duoTeam; Faces(); hud.BeginPick(2, false, one, duoTeam, true); Go("pick"); return true;
                case "start": if (hud.picks.Count < hud.need) return true;
                    if (sp == Sp.Duo && duoTeam) { cast = new[] { hud.picks[0], hud.picks[1], 0, 0 }; var o = new System.Collections.Generic.List<int>(); for (int i = 0; i < GameConfig.Roster.Length; i++) if (!hud.picks.Contains(i)) o.Add(i); for (int i = 2; i < 4; i++) { int k = Random.Range(0, o.Count); cast[i] = o[k]; o.RemoveAt(k); } NewMatch(false); Go("play"); return true; }
                    if (sp == Sp.None && !one && hud.need == 2 && teamFor == "league") { youAre = hud.picks[0]; mateOf = hud.picks[1]; PlayerPrefs.SetInt("you", youAre); PlayerPrefs.SetInt("mate", mateOf); return ModeAct("league"); }
                    return false;
                case "gradplay": { var c = prog.club; if (c.kid == null || c.kid.done < Club.Course) return true; Go("play"); Fresh(Sp.Grad); gradKid = c.kid; gradFoe = c.Rivals(); cast = new[] { youAre, Pupil + 1 + gradKid.name, Pupil + 1 + gradFoe[0].name, Pupil + 1 + gradFoe[1].name }; NewMatch(false); return true; }
                case "gradout": Leave(); hud.townTab = 3; Act("club"); if (clubOn) Act("town"); return true;
                case "decor": hud.tryKind = -1; hud.ShowDecor(prog, !hud.Decorating); clubV.Paint(prog.decor); clubV.Show(prog.club, false, prog.club.Annex(prog)); return true;
                case "decortry": { if (prog.Has(hud.tryKind, hud.tryStyle)) { prog.Paint(hud.tryKind, hud.tryStyle); hud.tryKind = -1; Keep(); } ShowPaint(); return true; }
                case "decorbuy": if (hud.tryKind >= 0 && prog.Paint(hud.tryKind, hud.tryStyle)) { hud.tryKind = -1; sfx.Chime(); Keep(); } ShowPaint(); return true;
                case "skip": EndReplay(); return true;
            }
            return false;
        }
        /// Về một trang ngoài trận: phía sau là trận máy tự đánh.
        void Leave() { bool was = screen != "menu" && screen != "club" && demo == false; sp = Sp.None; one = false; stage = -1; if (was) Lobby(); else { watch = inCup = false; drill = -1; } }
        void Fresh(Sp kind) { watch = inCup = one = false; stage = drill = -1; sp = kind; }
        void ShowPaint() { var d = (int[])prog.decor.Clone(); if (hud.tryKind >= 0) d[hud.tryKind] = hud.tryStyle; clubV.Paint(d); clubV.Show(prog.club, true, prog.club.Annex(prog)); hud.ShowDecor(prog, true); }
        void GuestFaces() { bool lost = guestFaces == null; if (!lost) foreach (var t in guestFaces) if (!t || !t.IsCreated()) lost = true; if (lost) guestFaces = Portraits(guestFaces, Guest, Crew.Size, 116, 104); }

        // ---------- Dựng trận ----------
        Skill SkillOf(int seat, bool isDemo)
        {
            if (sp == Sp.Grad && !isDemo && seat > 0) return (seat == 1 ? gradKid : gradFoe[seat - 2]).Play; if (sp != Sp.Crew || isDemo) return watch && !isDemo ? Skill.Master(Who(cast[seat])) : Bot(seat) && !isDemo && deal.kind == Wire.Rivals ? new Skill() : Skill.Of(Who(cast[seat]), (one || Online && !Bot(seat)) && !isDemo);
            var w = prog.crew; int id = cast[seat] - Guest; return Skill.Of(seat < 2 ? w.Of(id) : Crew.At(id, w.FoeLevel));
        }
        int TargetOf(int usual) => sp == Sp.Padel ? Padel.Games : sp == Sp.Online ? deal.target : sp == Sp.Show ? 21 : sp == Sp.First || sp == Sp.Try ? 3 : sp == Sp.Daily ? daily.target : sp == Sp.League ? prog.season.Target : sp == Sp.Crew ? prog.crew.Target : sp == Sp.Grad ? 7 : usual;
        Level LevelOf(Level usual) => sp == Sp.First || sp == Sp.Try || sp == Sp.Show ? Level.Easy : sp == Sp.Daily ? daily.level : sp == Sp.League ? prog.season.Level : sp == Sp.Crew ? watch ? Level.Normal : prog.crew.Level : Versus || sp == Sp.Online && deal.kind != Wire.Mates ? Level.Normal : usual;
        (int, int) VenueOf() => sp == Sp.Padel ? (1, 0) : sp == Sp.Online ? (deal.court, deal.time) : sp == Sp.Fest ? fest.kind == Fest.NewYear ? (2, 2) : fest.kind == Fest.Tet ? (3, 0) : fest.kind == Fest.Summer ? (0, 0) : (2, 1) : sp == Sp.Daily ? (daily.venue, daily.time) : sp == Sp.League ? (prog.season.Venue, prog.season.Time) : sp == Sp.Crew ? (prog.crew.Venue, 0) : sp == Sp.Grad ? (3, 0) : (court, tod);
        void BeginMode(bool isDemo)
        {
            EndReplay(); wantReplay = false; tapeN = 0; hitAt = -1; if (!isDemo && sp == Sp.Daily && daily.a + daily.b > 0) { sim.Begin(daily.a, daily.b, 0); } if (!isDemo && sp == Sp.Duo) { sim.AddSecond(Second); if (Versus) sim.drama = false; } if (!isDemo && sp == Sp.Online) { sim.AddSecond(Pal); sim.drama = false; } pad[0].btn = pad[1].btn = -1; cam.nearClipPlane = 0.3f;
        }
        void AfterMode(bool isDemo) { hud.Duo(isDemo || sp != Sp.Duo ? 0 : duoTeam ? 2 : 1); if (!isDemo && sp == Sp.Crew && watch) hud.WatchText("Your team on tour"); if (!isDemo && sp == Sp.Grad) hud.Toast(string.Format(Lang.T("{0} is on your side today!"), Lang.T(Persona.Names[gradKid.name])), 3.5f); youRing2.gameObject.SetActive(!isDemo && sp == Sp.Duo); aimRing2.gameObject.SetActive(false); }

        // ---------- Hai người chung một máy ----------
        class PadIn { public int btn = -1; public float hold; public Vector2 aim; }
        readonly PadIn[] pad = { new PadIn(), new PadIn() }; Transform youRing2, aimRing2; static readonly KeyCode[][] PadKeys = { new[] { KeyCode.A, KeyCode.S, KeyCode.D }, new[] { KeyCode.J, KeyCode.K, KeyCode.L } };
        bool Holding(Agent a) => Online && a.id == Pal ? sim.puppet ? sim.wireHold[a.id] : foeIn.held >= 0 : sp == Sp.Duo && !demo ? pad[a.id == 0 ? 0 : 1].btn >= 0 : heldBtn >= 0;
        /// Hướng trượt ngón tay trên màn hình đổi sang hướng trên sân, theo góc nhìn của từng người.
        Vector2 PadAim(int k, Vector2 v) => !Versus ? v : cam.aspect < 1 ? (k == 0 ? v : new Vector2(v.x, -v.y)) : new Vector2(-v.y, k == 0 ? v.x : -v.x);
        HumanInput PadInput(int k)
        {
            var i = HumanInput.None; if (demo || sp != Sp.Duo || screen != "play") return i; var p = pad[k]; int b = -1; Vector2 aim = Vector2.zero; for (int n = 0; n < 3; n++) { if (hud.duoBtn[k][n].down) { b = n; aim = PadAim(k, hud.duoBtn[k][n].aim); } else if (Input.GetKey(PadKeys[k][n])) b = n; }
            if (b >= 0) { if (p.btn != b) p.hold = 0; p.btn = b; p.hold += Time.deltaTime; p.aim = aim; i.held = b; } else if (p.btn >= 0) { i.released = p.btn; var q = hud.duoBtn[k][p.btn]; if (q.released) { p.aim = PadAim(k, q.aim); q.released = false; } }
            i.power = Mathf.Clamp01(p.hold / 0.85f); i.aim = p.aim; hud.DuoCharge(k, i.held, i.power, sim.SmashFor(k == 0 ? 0 : Second)); if (b < 0) { p.btn = -1; p.hold = 0; } return i;
        }
        void DuoPresent(float dt)
        {
            if (sp != Sp.Duo || demo) return; var r = rigs[Second]; youRing2.position = new Vector3(r.pos.x, 0.010f, r.pos.y); bool on = sim.Aiming2 && (sim.phase == Phase.Rally || sim.HumanServing); aimRing2.gameObject.SetActive(on); if (on) aimRing2.position = Vector3.Lerp(aimRing2.position, new Vector3(sim.AimTarget2.x, 0.014f, sim.AimTarget2.z), 1 - Mathf.Exp(-22 * dt));
        }
        /// Hai người đấu nhau: máy đặt ngang thì nhìn từ bên hông sân, màn dọc thì nhìn thẳng từ trên xuống, bên nào cũng rõ như nhau.
        bool VersusCam()
        {
            bool on = Versus && (screen == "play" || screen == "pause" || screen == "result"); if (!on) { cam.nearClipPlane = 0.3f; return false; }
            const float fov = 30; float tan = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), asp = cam.aspect, d; Quaternion q; Vector3 look; if (asp < 1) { q = Quaternion.Euler(90, 0, 0); d = Mathf.Max(8.3f / (tan * 0.66f), 4.0f / (tan * asp)); look = new Vector3(0, 0, 0.8f); } else { q = Quaternion.Euler(47, -90, 0); d = Mathf.Max(9.4f / (tan * asp), 5.6f / tan); look = new Vector3(0.9f, 0, 0); }
            cam.fieldOfView = fov; cam.nearClipPlane = Mathf.Max(0.3f, d - (asp < 1 ? 5.5f : 8.5f)); cam.transform.SetPositionAndRotation(look - q * Vector3.forward * d + (Vector3)Random.insideUnitCircle * shake * 0.05f, q); return true;
        }

        /// Trận tốt nghiệp: thua cũng không buồn, thầy trò ở lại sân ăn mừng huy chương.
        bool Proud(Agent a) => sp == Sp.Grad && !demo && a.team == 0 && sim.phase == Phase.MatchOver && sim.phaseTime > 0.35f && sim.rules.Winner != 0;
        float honor;
        /// Lúc trao huy chương, máy quay tiến lại gần học trò.
        void Honor(float dt, ref Vector3 p, ref float py, ref float yw)
        {
            bool on = sp == Sp.Grad && !demo && sim.phase == Phase.MatchOver && sim.phaseTime > 0.9f; honor = Mathf.MoveTowards(honor, on ? 1 : 0, on ? dt / 1.1f : 1); if (honor <= 0) return; float k = Mathf.SmoothStep(0, 1, honor), tan = Mathf.Tan(fitFov * 0.5f * Mathf.Deg2Rad); var g = rigs[1].pos; var at = new Vector3(Mathf.Lerp(g.x, rigs[0].pos.x, (rigs[0].pos - g).magnitude < 2.5f ? 0.35f : 0), 1.05f, g.y);
            var c = at + new Vector3(0, 0.55f, -Mathf.Max(1.45f / tan, 1.15f / (tan * cam.aspect))); var q = Quaternion.LookRotation(at - c).eulerAngles; p = Vector3.Lerp(p, c, k); py = Mathf.LerpAngle(py, q.x, k); yw = Mathf.LerpAngle(yw, q.y, k);
        }

        // ---------- Hết trận ----------
        void FinishMode(bool win)
        {
            int a = sim.rules.score[0], b = sim.rules.score[1], pay, kmh = Mathf.RoundToInt(fastest * 3.6f); Confetti.Burst(transform, 7); StartCoroutine(ResultSoon());
            if (sp == Sp.Try) { hud.Result(win, a, b, 0, smashes, winners, fastest * 3.6f, sim.longestRally); hud.After(Lang.T("How was it?"), "Back to skills", "supers", "Try again", "supertry"); return; }
            if (sp == Sp.Padel) { FinishPadel(win, a, b); return; }
            if (sp == Sp.Duo)
            {
                prog.coins += pay = 10; prog.Track(Task.Play, 1); Keep(); hud.Result(win, a, b, duoTeam ? 0 : 4, smashes, winners, fastest * 3.6f, sim.longestRally, Versus ? string.Format(Lang.T("Player {0} wins!"), win ? 1 : 2) : null); hud.After(null, "Play again", "play", "Change players", "pick"); Prize(pay); return;
            }
            if (!watch)
            {
                PlayerPrefs.SetInt("games", PlayerPrefs.GetInt("games", 0) + 1); PlayerPrefs.SetInt("wins", PlayerPrefs.GetInt("wins", 0) + (win ? 1 : 0)); PlayerPrefs.SetInt("streak", win ? PlayerPrefs.GetInt("streak", 0) + 1 : 0); PlayerPrefs.Save();
                prog.Count(win, smashes, winners, sim.longestRally, kmh, false); prog.Track(Task.Play, 1); if (win) prog.Track(Task.Win, 1); prog.Track(Task.Smash, smashes); prog.Track(Task.Winner, winners); prog.Track(Task.Rally, sim.longestRally);
            }
            hud.Result(win, a, b, 0, smashes, winners, fastest * 3.6f, sim.longestRally);
            if (sp == Sp.First) { prog.coins += pay = 100; hud.After(Lang.T("Well played!"), prog.me.made ? "Continue" : "Create your player", prog.me.made ? "menu" : "me"); }
            else if (sp == Sp.Fest) { prog.coins += pay = win ? 20 : 8; hud.After(null, "Event", "fest", "Play again", "festplay"); hud.Stat2(Lang.T(Festival.Names[(int)fest.kind]), prog.festPts + "/" + Festival.Need[2]); }
            else if (sp == Sp.Crew) { pay = prog.PlayCrew(win); hud.After(null, "Continue", "team", win ? "Next match" : "Play again", watch ? "crewwatch" : "crewplay"); }
            else if (sp == Sp.Grad)
            {
                prog.coins += pay = win ? 20 : 8; pay += prog.club.Graduate(prog, win, out int m); m = Mathf.Max(0, m); rigs[1].Medal(m); sfx.Chime(); hud.After(Lang.T(Club.Medal[m]), "Continue", "gradout"); hud.Stat2(Lang.T("Student"), Lang.T(Persona.Names[gradKid.name]));
            }
            else if (sp == Sp.Daily) { int mask = daily.Judge(win, b, smashes, sim.longestRally); prog.coins += pay = win ? 20 : 8; bool ok = mask == 3; if (ok) pay += prog.WinDaily(Today); hud.DailyGoals(daily, mask); hud.After(Lang.T(ok ? "Challenge won!" : "Not yet"), ok ? "Continue" : "Play again", ok ? "daily" : "dailyplay"); }
            else
            {
                prog.coins += pay = win ? 20 : 8; var s = prog.season; int bonus = prog.PlaySeason(win, a - b, out bool fresh); pay += bonus; hud.After(null, "League table", "league", s.Over ? null : "Next match", "leagueplay");
                if (s.Over) { hud.After(string.Format(Lang.T("Season place: {0}"), s.rank), "League table", "league"); if (fresh) hud.Stat2(Lang.T("New outfit"), Lang.T(Progress.Prizes[s.Outfit].name)); }
            }
            string more = sp == Sp.First || watch ? "" : MatchExp(win); Keep(); Prize(pay, more);
        }
    }
}
