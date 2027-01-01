using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Thời tiết, sự kiện, trận đầu tiên, lời nhắc, đánh giá, chia sẻ và sao lưu.
    public partial class Game
    {
        int skyOpt; Weather air; Festival fest; bool happy; static readonly string[] SkyNames = { "Auto", "Clear sky", "Wind", "Rain", "Snow" };
        void MoreStart()
        {
            skyOpt = Mathf.Clamp(PlayerPrefs.GetInt("weather", 0), 0, 4); SyncFest(); if (Phone.CanRemind) Phone.Quiet(); Push();
        }
        System.DateTime? when; void SyncFest() { fest = Festival.At(when ?? System.DateTime.Now); prog?.Join(fest); world.Festive(fest.kind); }

        /// Trời cho trận sắp tới: theo lựa chọn trong Cài đặt, còn Tự động thì theo dịp lễ và theo mùa.
        Weather Forecast(int v)
        {
            int seed = System.Environment.TickCount, month = (when ?? System.DateTime.Now).Month; if (v == 1 || !demo && (drill >= 0 || sp == Sp.Show || sp == Sp.Grad || sp == Sp.Online)) return default;
            if (!demo && sp == Sp.First) { var w = Weather.Make(fest.Mood, 1); w.wind = 0; return w; }
            if (skyOpt > 0) return Weather.Make((Sky)(skyOpt - 1), seed); if (!demo && sp == Sp.Daily) return Weather.Pick(month, Today * 31 + 7, v);
            if (!demo && sp == Sp.Fest || fest.Mood != Sky.Clear && (demo || Random.value < 0.5f)) return Weather.Make(fest.Mood, seed); return Weather.Pick(month, seed, v);
        }
        static string SkyHint(Sky s) => s == Sky.Wind ? "The wind pushes the ball. Watch the arrow." : s == Sky.Rain ? "Wet court: the ball bounces lower." : "Snowy court: the ball bounces lower.";
        /// Mũi tên gió, tính theo góc máy đang nhìn.
        void ShowWind() { if (demo || air.wind == 0) { hud.Wind(0, 0); return; } var a = cam.WorldToViewportPoint(Vector3.zero); var b = cam.WorldToViewportPoint(Vector3.right * Mathf.Sign(air.wind)); hud.Wind(air.wind, Mathf.Atan2(b.y - a.y, (b.x - a.x) * cam.aspect) * Mathf.Rad2Deg); }

        bool MoreAct(string a)
        {
            if (a.StartsWith("festgift:"))
            {
                int i = a[9] - '0', c = prog.TakeFest(fest, i, out bool fresh); if (c == 0 && !fresh) return true; sfx.Chime(); Keep(); hud.ShowFest(prog, fest);
                if (fresh) { Confetti.Burst(transform, 7); hud.Ask(Lang.T("New outfit"), Lang.T(fest.Prize.name), "Wear it now", "Later", () => { if (prog.Use(fest.Prize)) { Keep(); sfx.Chime(); } }, icon: "gift", gift: true); } return true;
            }
            switch (a)
            {
                case "welcomeplay": Greeted(); Fresh(Sp.First); cast = new[] { youAre, mateOf, Coach(), Coach(1) }; NewMatch(false); Go("play"); return true;
                case "welcomeskip": Greeted(); Go("menu"); return true;
                case "fest": Leave(); SyncFest(); if (fest.kind == Fest.None) { Go("menu"); return true; } hud.ShowFest(prog, fest); Go("fest"); return true;
                case "festplay": Fresh(Sp.Fest); cast = new[] { youAre, mateOf, 0, 0 }; { int n = Random.Range(0, 6), m = (n + Random.Range(1, 6)) % 6; cast[2] = Coach(n); cast[3] = Coach(m); } NewMatch(false); Go("play"); return true;
                case "weather": skyOpt = (skyOpt + 1) % 5; PlayerPrefs.SetInt("weather", skyOpt); PlayerPrefs.Save(); Place(court, tod); hud.RefreshOptions(); return true;
                case "remind": SetRemind(PlayerPrefs.GetInt("remind", 0) != 1); hud.RefreshOptions(); return true;
                case "backup": Go("backup"); return true;
                case "backupcopy": Phone.Copy(Backup.Write(Pack())); hud.Ask(Lang.T("Copied"), Lang.T("Send the code to yourself in a message or a note."), "OK", icon: "calendar"); return true;
                case "backuppaste": Restore(Phone.Paste(Lang.T("Paste a code"))); return true;
                case "share": StartCoroutine(Share()); return true;
            }
            return false;
        }
        /// Dải "bước tiếp theo" ở menu: xong thì nhận thưởng, chưa xong thì đưa tới đúng chỗ.
        bool GuideAct(string a)
        {
            if (a != "step") return false; int c = prog.TakeStep(); if (c == 0) { if (prog.Next != null) Act(prog.Next.go); return true; }
            sfx.Chime(); Confetti.Burst(transform, 5); Keep(); hud.Home(prog, Today); hud.Toast("+" + c + " " + Lang.T("coins") + (prog.Next == null ? "  ·  " + Lang.T("You know the whole club now!") : ""), 2.5f); return true;
        }
        void Greeted() { PlayerPrefs.SetInt("welcome", 1); PlayerPrefs.Save(); }
        bool Newcomer => !PlayerPrefs.HasKey("welcome") && prog.total[0] == 0 && tips == 0 && prog.StarSum == 0;

        // ---------- Sao lưu ----------
        static readonly string[] Saved = { "level", "points", "auto", "time", "venue", "you", "mate", "tips", "wins", "games", "streak", "cups", "welcome", "weather", "swipe", "allopen", "menuseen" };
        string Pack() { Keep(); var l = new List<string> { prog.Pack() }; foreach (var k in Saved) if (PlayerPrefs.HasKey(k)) l.Add(k + "=" + PlayerPrefs.GetInt(k)); l.Add("cup=" + PlayerPrefs.GetString("cup", "")); return string.Join("\n", l); }
        void Restore(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) { hud.Ask(Lang.T("No code found"), Lang.T("Copy the whole code first, then come back here."), "OK", icon: "target"); return; }
            var body = Backup.Read(code); var ln = body?.Split('\n'); if (ln == null || !ln[0].Contains("|")) { hud.Ask(Lang.T("This code does not work"), Lang.T("Copy the whole code first, then come back here."), "OK", icon: "target"); return; }
            var p = Progress.Unpack(ln[0]); hud.Ask(Lang.T("Replace this game?"), Lang.T("Stage") + " " + (p.Unlocked + 1) + "/" + Career.Count + "   ·   " + p.coins + " " + Lang.T("coins") + "\n" + Lang.T("The progress on this phone will be lost."), "Replace", "Cancel", () =>
            {
                foreach (var k in Saved) PlayerPrefs.DeleteKey(k); PlayerPrefs.SetString("progress", p.Pack());
                for (int i = 1; i < ln.Length; i++) { int e = ln[i].IndexOf('='); if (e < 0) continue; string k = ln[i].Substring(0, e), v = ln[i].Substring(e + 1); if (k == "cup") PlayerPrefs.SetString("cup", v); else if (System.Array.IndexOf(Saved, k) >= 0 && int.TryParse(v, out int n)) PlayerPrefs.SetInt(k, n); }
                PlayerPrefs.Save(); Time.timeScale = 1; SceneManager.LoadScene(0);
            }, icon: "gear");
        }

        // ---------- Lời nhắc ----------
        void SetRemind(bool on) { PlayerPrefs.SetInt("remind", on ? 1 : 0); PlayerPrefs.Save(); if (on) Phone.AskRemind(); else Phone.Quiet(); Push(); }
        /// Lời nhắc bật thì nhận cả thông báo đẩy, theo ngôn ngữ đang chọn; chưa từng bật thì không đụng tới Firebase.
        void Push()
        {
            bool on = PlayerPrefs.GetInt("remind", 0) == 1; string old = PlayerPrefs.GetString("pushLang", ""); if (!Phone.CanRemind || !on && old == "") return;
            Phone.Push(on, Lang.code, old); PlayerPrefs.SetString("pushLang", on ? Lang.code : ""); PlayerPrefs.Save();
        }
        /// Rời game thì hẹn nhắc lúc 19 giờ các ngày 1, 3, 7 sau đó và ngày có sự kiện (Nudge.Plan); quay lại là huỷ hết nên không bao giờ quá một lần một ngày.
        void Bells(bool leaving)
        {
            if (!Phone.CanRemind || prog == null) return; Phone.Quiet(); if (!leaving || PlayerPrefs.GetInt("remind", 0) != 1) return; var now = System.DateTime.Now; var plan = Nudge.Plan(prog, Today, now);
            for (int i = 0; i < plan.Count && i < Phone.Bells; i++) Phone.Remind(i, (int)(now.Date.AddDays(plan[i].day).AddHours(19) - now).TotalSeconds, "Pickleball Center Point", string.Format(Lang.T(plan[i].say), Lang.T(plan[i].what)));
        }

        // ---------- Sau trận ----------
        /// Tính cho mọi trận thật của người chơi: điểm sự kiện, pháo hoa, và nhớ lúc vui để mời đánh giá.
        void Party(bool win) { happy = false; if (watch || drill >= 0 || sp == Sp.Duo) return; prog.Celebrate(fest, win); happy = win && sp != Sp.First; if (win && (fest.kind == Fest.NewYear || fest.kind == Fest.Tet) && court >= 0 && world.Outdoor) Fireworks.Burst(transform, sfx.Boom); }
        /// Hỏi nhiều nhất một điều sau trận: bật lời nhắc trước, rồi mới tới đánh giá.
        IEnumerator Perk()
        {
            int games = PlayerPrefs.GetInt("games", 0); yield return new WaitForSeconds(1.2f); if (screen != "result" || hud.Asking) yield break;
            if (Phone.CanRemind && games >= 3 && !PlayerPrefs.HasKey("remind")) { PlayerPrefs.SetInt("remind", 0); hud.Ask(Lang.T("Daily reminder?"), Lang.T("Evening messages about new challenges and events. You can turn them off in Settings."), "Remind me", "No thanks", () => SetRemind(true), icon: "bell"); yield break; }
            int asked = PlayerPrefs.GetInt("rates", 0); if (!Phone.CanRate || !happy || games < 5 || asked >= 3 || Today - PlayerPrefs.GetInt("rateDay", -999) < 45 || PlayerPrefs.GetInt("streak", 0) < 2 && !bigWin) yield break;
            PlayerPrefs.SetInt("rates", asked + 1); PlayerPrefs.SetInt("rateDay", Today); PlayerPrefs.Save(); if (!Phone.AskFirst) { Phone.Rate(); yield break; }
            hud.Ask(Lang.T("Enjoying the game?"), Lang.T("A rating helps other players find it."), "Rate the game", "Not now", () => { PlayerPrefs.SetInt("rates", 3); PlayerPrefs.Save(); Phone.Rate(); }, icon: "heart");
        }
        bool bigWin;   // vô địch cúp

        // ---------- Chia sẻ ----------
        IEnumerator Share()
        {
            bool real = drill < 0 && !(sim.coach || sim.pro != null); string line = sp == Sp.Daily && prog.DailyStreak(Today) > 0 ? Lang.T("Challenge streak") + ": " + prog.DailyStreak(Today) : real ? Lang.T("Longest rally") + ": " + sim.longestRally + "   ·   " + Mathf.RoundToInt(fastest * 3.6f) + " km/h" : "";
            hud.SharePose(true, real ? Team(0) + "   –   " + Team(1) : NameOf(0), line); yield return null; yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); hud.SharePose(false);
            var png = t.EncodeToPNG(); Destroy(t); string score = hud.ResultScore; Phone.Share(png, (score == "" ? "" : hud.ResultTitle + " " + score + ". ") + Lang.T("Play with me in Pickleball Center Point!") + " " + GameConfig.SiteUrl);
        }
    }
}
