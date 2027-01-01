#if PICKLE_PACKS
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang gói kỹ năng: ba thẻ, chạm vào kỹ năng để xem trước.
    public partial class Hud
    {
        readonly Text[] pkBuyT = new Text[3], pkNote = new Text[3]; readonly Image[] pkBuy = new Image[3]; RectTransform shPack, suPack; bool packsOn;
#if PICKLE_ADS
        const bool Calm = true;
#else
        const bool Calm = false;
#endif
        partial void BuildPacks()
        {
            var su = pages["supers"].GetComponentInChildren<BoxFit>(true).transform; Tall(suPack = Icon(su, "Skill packs", new Vector2(-222, 190), new Vector2(136, 40), null, Coral, () => Do("packs"), 19), 0, 284, 1, 145, 44); Tall(su.Find("page"), 151, 284, 1, 145, 44); Tall(su.Find("How it works"), -151, 284, 1, 145, 44);
            shPack = Icon(pages["supershow"].GetComponentInChildren<BoxFit>(true).transform, "Skill packs", new Vector2(362, -52), new Vector2(208, 58), null, Coral, () => Do("packs"), 22); Tall(shPack, 0, -226, 1, 226, 50);
            var b = PageBox("packs", "Skill packs", "supers");
            for (int i = 0; i < 3; i++)
            {
                int k = i; var p = Packs.All[i]; bool all = p.skills.Length > 2; var c = R("pack" + i, b, Mid, new Vector2((i - 1) * 311, 14), new Vector2(302, 286)); Img(c, "round", new Color32(12, 44, 76, 245), true); Img(Fill("l", c), "round_line", all ? (Color)Gold : new Color(1, 1, 1, 0.25f)); Tall(c, 0, 236 - i * 208, 1, 464, 202);
                Tall(Tx(c, p.name, 27, Gold, Mid, new Vector2(0, 116), new Vector2(280, 36), shadow: false), 0, 78);
                for (int n = 0; n < p.skills.Length; n++)
                {
                    int s = (int)p.skills[n]; var g = Supers.GearFor(s); var r = R("sk" + n, c, Mid, all ? new Vector2(0, 74 - n * 42) : new Vector2(0, 54 - n * 84), new Vector2(280, all ? 38 : 78)); Img(r, "round", new Color(1, 1, 1, 0.10f), true); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("packsee:" + s)); Tall(r, n % 2 == 0 ? -113 : 113, all ? 42 - n / 2 * 40 : 22, 1, 220, all ? 37 : 74);
                    var ic = Img(R("i", r, Mid, new Vector2(-114, 0), Vector2.one * (all ? 28 : 46)), Supers.Info[s].icon, Gold); Tall(ic, -86, 0, all ? 1 : 0.85f); var nm = Tx(r, Supers.Info[s].name, 20, Color.white, Mid, new Vector2(6, all ? 0 : 17), new Vector2(176, 28), TextAnchor.MiddleLeft, shadow: false); Tall(nm, 22, all ? 0 : 17, 1, 160, 28);
                    if (!all) { var a = Tx(r, "", 16, Pale, Mid, new Vector2(6, -13), new Vector2(176, 40), TextAnchor.MiddleLeft, shadow: false); Wrap(a, 16); Tall(a, 13, -13, 1, 142, 40); relabel.Add(() => a.text = "+ " + Lang.T(g[0].name) + ", " + Lang.T(g[1].name)); a.text = "+ " + Lang.T(g[0].name) + ", " + Lang.T(g[1].name); }
                    var eye = Tx(r, ">", 22, Pale, Mid, new Vector2(124, 0), new Vector2(24, 28), shadow: false); Tall(eye, 98, 0);
                }
                pkNote[i] = Tx(c, "", 15, Pale, Mid, new Vector2(0, -82), new Vector2(276, 20), shadow: false); pkNote[i].gameObject.SetActive(all); Tall(pkNote[i], 0, -26, 1, 440, 20);
                var y = Icon(c, "Buy", new Vector2(0, -115), new Vector2(280, 44), null, Gold, () => Do("packbuy:" + k), 23); pkBuy[i] = y.GetComponent<Image>(); pkBuyT[i] = y.GetComponentInChildren<Text>(); Tall(y, 0, -66, 1, 444, 48);
            }
            var note = Tx(b, "Buy once and keep it forever. You can also unlock these skills for free as you level up.", 18, Color.white, Mid, new Vector2(-110, -176), new Vector2(690, 44), shadow: false); Wrap(note, 18); Tall(note, 0, -312, 1, 450, 48); Tall(Icon(b, "Restore purchases", new Vector2(356, -176), new Vector2(212, 44), null, new Color(1, 1, 1, 0.18f), () => Do("packback"), 20), 0, -370, 1, 300, 48); BuildNoAds(b, note.rectTransform, (RectTransform)b.Find("Restore purchases"));
        }
        partial void BuildNoAds(RectTransform b, RectTransform note, RectTransform back); partial void NoAds(bool own, string price);
        public void ShowNoAds(bool own, string price) => NoAds(own, price);
        public void PacksOpen(bool on) { packsOn = on; suPack.gameObject.SetActive(on); if (!on) shPack.gameObject.SetActive(false); }
        /// Gói chưa có giá thật thì nút ghi "Sắp có"; đã có đủ đồ trong gói thì ghi "Đã có".
        public void ShowPacks(Progress p, string[] price)
        {
            for (int i = 0; i < 3; i++) { bool own = p.HasPack(i); bool sell = !own && price[i] != null; pkBuy[i].color = own ? Teal : sell ? Gold : new Color(1, 1, 1, 0.25f); pkBuyT[i].color = sell ? Ink : Color.white; pkBuyT[i].text = sell ? price[i] : Lang.T(own ? "Owned" : "Coming soon"); pkNote[i].text = Lang.T(p.PartOfPack(i) ? "You already have part of this" : i == 2 && Calm ? "All gear included, no pop-up ads" : "All gear included"); }
        }
        partial void PackHint(int skill) => shPack.gameObject.SetActive(packsOn && Packs.Of(skill) >= 0);
    }
}
#endif
