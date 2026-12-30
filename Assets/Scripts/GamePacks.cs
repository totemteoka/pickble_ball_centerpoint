#if PICKLE_PACKS
using UnityEngine;

namespace Pickle
{
    /// Trang gói kỹ năng. Chưa nối thanh toán: bấm mua hay khôi phục chỉ báo "sắp có".
    /// Khi mở bán: xin giá và mua qua StoreKit 2 / Google Play Billing, giao dịch xong thì prog.GivePack(k) rồi Keep().
    public partial class Game
    {
        partial void PackAct(string a, ref bool done)
        {
            if (a == "packs") { if (screen == "supershow" || screen == "result") Leave(); tryAt = -1; hud.ShowPacks(prog); Go("packs"); }
            else if (a.StartsWith("packsee:")) Preview(int.Parse(a.Substring(8)));
            else if (a.StartsWith("packbuy:") || a == "packback") hud.Toast(UI.Lang.T("Coming soon"), 2);
            else return; done = true;
        }
    }
}
#endif
