using UnityEngine;

namespace Pickle
{
    /// Xem trước kỹ năng: máy diễn trên sân thật, nhân vật mặc đúng bộ đồ của kỹ năng. Không tính thưởng.
    public partial class Game
    {
        Showman showman; bool Showing => sp == Sp.Show && !demo;
        /// Đồ mặc trong trận sắp tới; lúc xem trước thì mượn đồ của kỹ năng đang xem.
        int[] Worn { get { if (sp != Sp.Show || tryAt < 0) return prog.wear; var w = (int[])prog.wear.Clone(); foreach (var g in Supers.GearFor(tryAt)) w[(int)g.kind] = g.id; return w; } }

        /// Trang gói kỹ năng, chỉ có khi dựng với PACKS=1 (GamePacks.cs).
        partial void PackAct(string a, ref bool done); partial void PackTick(); partial void PackBack();
        /// Quảng cáo, chỉ có khi dựng với ADS=1 (GameAds.cs). lend: kỹ năng mượn cho trận tới, lentOn: trận này đang dùng.
        partial void AdLoad(); partial void AdAct(string a, ref bool done); partial void AdTick(); partial void AdBreak(bool real); partial void AdPay(int pay); bool adOn, noAds, lentOn; int lend = -1;
        /// Dòng tiền thưởng trên bảng kết quả.
        void Prize(int pay, string more = "") { hud.Prize("+" + pay + " " + UI.Lang.T("coins") + more); AdPay(pay); }
        bool ShowAct(string a)
        {
            switch (a)
            {
                case "supershow": Preview(hud.SkillAt); return true;
                case "peek": if (hud.OfferAt >= 0) Preview(hud.OfferAt); return true;
                case "showprev": case "shownext": Preview((tryAt + (a == "shownext" ? 1 : Supers.Count - 1)) % Supers.Count); return true;
                case "showbuy": if (prog.Learn(tryAt)) { prog.Track(Task.Upgrade, 1); sfx.Chime(); Keep(); } Act("supers"); return true;
            }
            return false;
        }
        void Preview(int k) { Fresh(Sp.Show); one = true; tryAt = k; Restage(); hud.ShowPreview(prog, k); Go("supershow"); }
        void Restage() { cast = new[] { youAre, mateOf, Coach(), Coach(1) }; showman = new Showman(System.Environment.TickCount); NewMatch(false); sim.drama = false; }
        System.Collections.IEnumerator Fell() { yield return new WaitForSeconds(0.09f); sfx.Thud(); }
        System.Collections.IEnumerator ShowAgain() { var s = sim; yield return new WaitForSeconds(2.5f); if (sim == s && Showing) Restage(); }
        /// Sau trận thật thì gợi ý một kỹ năng chưa có.
        void Tempt() { bool real = !watch && drill < 0 && !demo && sp != Sp.Try && sp != Sp.Duo && sp != Sp.Online && sp != Sp.First; hud.Offer(real ? prog.Tempt(PlayerPrefs.GetInt("games", 0)) : -1); }
    }
}
