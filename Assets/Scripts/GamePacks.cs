#if PICKLE_PACKS
using System;
using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Trang gói kỹ năng. Nút dẫn vào chỉ hiện khi cửa hàng đã trả giá thật, nên chưa tạo gói trên Play Console hay App Store Connect thì người chơi không thấy gì.
    public partial class Game
    {
        readonly string[] price = new string[Packs.All.Length]; float storeAt; bool storeOn;
        partial void PackAct(string a, ref bool done)
        {
            if (a == "packs") { if (screen == "supershow" || screen == "result") Leave(); tryAt = -1; hud.ShowPacks(prog, price); Go("packs"); }
            else if (a.StartsWith("packsee:")) Preview(int.Parse(a.Substring(8)));
            else if (a.StartsWith("packbuy:")) { int k = int.Parse(a.Substring(8)); if (!prog.HasPack(k) && price[k] != null) Store.Buy(Packs.All[k].id); }
            else if (a == "packback") Store.Restore();
            else return; done = true;
        }
        partial void PackTick()
        {
            if (Time.unscaledTime < storeAt) return; storeAt = Time.unscaledTime + 0.3f;
            if (!storeOn) { storeOn = true; Store.Start(string.Join(",", Packs.All.Select(p => p.id))); hud.PacksOpen(false); }
            for (string s; (s = Store.Next()) != "";)
            {
                var f = s.Split('|'); int k = f.Length > 1 ? Array.FindIndex(Packs.All, p => p.id == f[1]) : -1;
                if (f[0] == "price" && k >= 0) { price[k] = f[2]; hud.PacksOpen(true); }
                else if ((f[0] == "sold" || f[0] == "own") && k >= 0) { if (!prog.HasPack(k)) { prog.GivePack(k); Keep(); } if (f[0] == "sold") { sfx.Chime(); hud.Toast(UI.Lang.T("Thank you! Your new skills are ready."), 3); } }
                else if (f[0] == "back") hud.Toast(UI.Lang.T(f[1] == "0" ? "Nothing to restore" : "Purchases restored"), 2.5f);
                else if (f[0] == "wait") hud.Toast(UI.Lang.T("Payment is pending. The pack arrives when it clears."), 3.5f);
                else if (f[0] == "fail") hud.Toast(UI.Lang.T("The purchase did not go through. Please try again."), 3);
                if (f[0] != "price") Debug.Log("[STORE] " + s);
                if (screen == "packs") hud.ShowPacks(prog, price);
            }
        }
        /// Quay lại từ trang thanh toán hoặc trả tiền ở nơi khác: hỏi lại cửa hàng.
        partial void PackBack() { if (storeOn) Store.Start(string.Join(",", Packs.All.Select(p => p.id))); }
    }
}
#endif
