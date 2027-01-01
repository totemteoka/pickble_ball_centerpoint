#if PICKLE_ADS
using UnityEngine;
using Pickle.UI;

namespace Pickle
{
    /// Quảng cáo trong game: một loại tự hiện giữa hai trận (AdPlan quyết định), và ba chỗ người chơi tự chọn xem để nhận thưởng:
    /// gấp đôi xu sau trận, mượn một kỹ năng trả tiền cho trận tới, gấp đôi tiền câu lạc bộ trong ít phút.
    public partial class Game
    {
        AdPlan plan; bool adStarted, earned; string adFor; float adAt, adOpenBy; int extra, boostTo;
        static int Seconds => (int)(System.DateTime.UtcNow - new System.DateTime(2020, 1, 1)).TotalSeconds;
        int BoostLeft => Mathf.Clamp(boostTo - Seconds, 0, AdPlan.BoostMinutes * 60);

        partial void AdLoad() { plan = new AdPlan(PlayerPrefs.GetInt("adGames", 0)); lend = PlayerPrefs.GetInt("lend", -1); if (lend >= Supers.Count) lend = -1; boostTo = PlayerPrefs.GetInt("boostTo", 0); noAds = PlayerPrefs.GetInt("noads", 0) == 1; }
        partial void AdPay(int pay) => extra = pay;

        partial void AdAct(string a, ref bool done)
        {
            switch (a)
            {
                case "adcoins": if (extra > 0) Watch(a); break;
                case "adskill": if (tryAt >= 0) Watch(a + ":" + tryAt); break;
                case "adclub": if (BoostLeft == 0) Watch(a); break;
                case "privacy": if (!Ads.Choices) return; hud.Ask(Lang.T("Privacy"), Lang.T("Change your ad choices or read the privacy policy."), "Ad choices", "Privacy policy", Ads.Choose, () => Application.OpenURL(GameConfig.PrivacyUrl), "lock"); break;
                default: return;
            }
            done = true;
        }
        void Watch(string why)
        {
            if (adOn) return; if (!Ads.Ready(Ads.Gift)) { hud.Toast(Lang.T("No video right now. Please try again later."), 2.5f); return; }
            adFor = why; AdOpen(Ads.Gift);
        }
        void AdOpen(int kind) { earned = false; adOn = true; adOpenBy = Time.unscaledTime + 8; Time.timeScale = 0; AudioListener.pause = true; Ads.Show(kind); }
        void AdShut()
        {
            if (!adOn) return; adOn = false; AudioListener.pause = false; Time.timeScale = paused ? 0 : 1; plan.Seen(Time.realtimeSinceStartupAsDouble); var f = (adFor ?? "").Split(':'); adFor = null; if (!earned) return;
            if (f[0] == "adcoins") { prog.coins += extra; hud.Coins(prog.coins); hud.Toast("+" + extra + " " + Lang.T("coins"), 2.5f); extra = 0; Keep(); }
            else if (f[0] == "adskill") { lend = int.Parse(f[1]); PlayerPrefs.SetInt("lend", lend); hud.Toast(string.Format(Lang.T("{0} is yours for the next match!"), Lang.T(Supers.Info[lend].name)), 3.5f); }
            else if (f[0] == "adclub") { boostTo = Seconds + AdPlan.BoostMinutes * 60; PlayerPrefs.SetInt("boostTo", boostTo); hud.Toast(Lang.T("Double club coins!"), 2.5f); }
            PlayerPrefs.Save(); sfx.Chime();
        }

        /// Gọi ngay trước khi bảng kết quả hiện ra: trận đã xong và bảng mới chưa mở nên không cắt ngang gì cả.
        partial void AdBreak(bool real)
        {
            if (!real) return; plan.Match(); PlayerPrefs.SetInt("adGames", plan.total); if (lentOn) { lend = -1; lentOn = false; PlayerPrefs.SetInt("lend", -1); }
            if (shooting || !plan.Pop(Time.realtimeSinceStartupAsDouble, noAds, bigWin) || !Ads.Ready(Ads.Pop)) return; happy = false; adFor = null; AdOpen(Ads.Pop);   // vừa xem quảng cáo thì không mời chấm sao
        }

        partial void AdTick()
        {
            if (shooting) return; if (!adStarted) { if (screen != "menu" || prog.total[0] < 1) return; adStarted = true; Ads.Start(); }   // người mới chơi xong trận đầu mới hỏi đồng ý
            for (string s; (s = Ads.Next()) != "";)
            {
                if (s == "open") adOpenBy = float.MaxValue; else if (s == "reward") earned = true; else if (s == "shut") AdShut();
                else if (s == "fail") { bool asked = adFor != null; AdShut(); if (asked) hud.Toast(Lang.T("No video right now. Please try again later."), 2.5f); }
                Debug.Log("[ADS] " + s);
            }
            if (adOn && Time.unscaledTime > adOpenBy) { Debug.Log("[ADS] không mở được"); AdShut(); }   // không bao giờ để game đứng chờ mãi
            if (Time.unscaledTime < adAt) return; adAt = Time.unscaledTime + 0.3f; bool gift = !adOn && Ads.Ready(Ads.Gift); int left = BoostLeft;
            hud.AdCoins(gift && screen == "result" && extra > 0 ? extra : 0); hud.AdSkill(gift && screen == "supershow" && lend < 0 && tryAt >= 0 && Packs.Of(tryAt) >= 0 && !prog.HasPart(tryAt));
            if (clubOn) { hud.AdClub(gift || left > 0, left); if (life != null) life.bonus = left > 0 ? 2 : 1; }
        }
    }
}
#endif
