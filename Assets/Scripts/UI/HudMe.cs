using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Chạm xuống là ăn ngay, không đợi nhấc tay.
    public class TapDown : MonoBehaviour, IPointerDownHandler { public Action act; public void OnPointerDown(PointerEventData e) => act?.Invoke(); }

    /// Nhân vật của tôi: tự tạo, kỹ năng và nút kỹ năng trong trận.
    public partial class Hud
    {
        /// Ba trang chung một hàng thẻ: Nhân vật, Kỹ năng, Tập luyện.
        void HubTabs(RectTransform b, int on)
        {
            string[] n = { "Character", "Skills", "Training" }, a = { "me", "supers", "self" };
            for (int i = 0; i < 3; i++) { int k = i; var r = Icon(b, n[i], new Vector2((i - 1) * 204, 134), new Vector2(196, 44), null, i == on ? Teal : Panel, () => Do(a[k]), 23); Tall(r, (i - 1) * 151, 332, 1, 145, 46); }
        }

        // ---------- Tự tạo nhân vật ----------
        readonly Text[] partT = new Text[Persona.Fields]; readonly Image[] partC = new Image[Persona.Fields]; RawImage meFit; Image meGo; Text meGoT;
        void BuildMe()
        {
            var b = PageBox("me", "My player"); CoinPill(b, new Vector2(324, 190)); HubTabs(b, 0);
            meFit = R("fit", b, Mid, new Vector2(-330, -52), new Vector2(236, 322)).gameObject.AddComponent<RawImage>(); meFit.raycastTarget = false; meFit.uvRect = new Rect(0, 0.03f, 1, 0.94f); Img(Fill("l", meFit.transform), "round_line", new Color(1, 1, 1, 0.4f)); Tall(meFit, 0, 152, 0.92f);
            for (int i = 0; i < Persona.Fields; i++)
            {
                int k = i; var r = R("part" + i, b, Mid, new Vector2(-34 + i % 2 * 332, 74 - i / 2 * 63), new Vector2(322, 57)); Img(r, "round", Panel);
                Tx(r, Persona.Parts[i], 16, Pale, Mid, new Vector2(0, 14), new Vector2(130, 22), shadow: false); partT[i] = Tx(r, "", 23, Color.white, Mid, new Vector2(0, -9), new Vector2(130, 30), shadow: false); partC[i] = Img(R("c", r, Mid, new Vector2(0, -10), new Vector2(70, 22)), "round", Color.white);
                for (int s = -1; s <= 1; s += 2) { int by = s; var q = R("turn" + (s < 0 ? "L" : "R"), r, new Vector2(s < 0 ? 0 : 1, 0.5f), new Vector2(s * -4, 0), new Vector2(46, 49)); Img(q, "round", Teal, true); var ar = R("i", q, Mid, Vector2.zero, Vector2.one * 38); Img(ar, "up", Color.white); ar.localRotation = Quaternion.Euler(0, 0, s < 0 ? 90 : -90); q.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("part:" + k + (by < 0 ? "-" : "+"))); }
                Tall(r, i % 2 == 0 ? -117 : 117, -32 - i / 2 * 68, 1, 228, 62);
            }
            Tall(Icon(b, "Random look", new Vector2(-95, -186), new Vector2(200, 52), null, new Color(1, 1, 1, 0.18f), () => Do("meroll"), 23), -150, -316, 1, 160, 58);
            var g = Icon(b, "Play as this character", new Vector2(234, -186), new Vector2(446, 52), null, Gold, () => Do("meplay"), 25); meGo = g.GetComponent<Image>(); meGoT = g.GetComponentInChildren<Text>(); Tall(g, 84, -316, 1, 296, 58);
        }
        public void ShowMe(Progress p, bool playing, Texture t)
        {
            Coins(p.coins); meFit.texture = t; var v = p.me.v; string[][] w = { Persona.Bodies, null, null, null, null, Persona.Heights, Persona.Builds, Persona.Styles };
            for (int i = 0; i < Persona.Fields; i++) { bool col = i == 2 || i == 4; partC[i].enabled = col; if (col) partC[i].color = View.MeshKit.Hex((i == 2 ? Persona.Skins : Persona.Hairs)[v[i]]); partT[i].text = col ? "" : i == 1 ? Persona.Names[v[1]] : i == 3 ? v[3] + 1 + "/" + p.me.Options(3) : Lang.T(w[i][v[i]]); }
            meGo.color = playing ? Teal : Gold; meGoT.color = playing ? Color.white : Ink; meGoT.text = Lang.T(playing ? "You play as this character" : "Play as this character");
        }

        // ---------- Kỹ năng ----------
        class Sk { public Image bg, line, icon; public Text state; public Image coin; public readonly Image[] pip = new Image[Supers.Max]; }
        readonly Sk[] sks = new Sk[Supers.Count]; int skAt; Text skName, skWhat, skBuyT; Image skBuy; public int SkillAt => skAt;
        void BuildSupers()
        {
            var b = PageBox("supers", "My player"); CoinPill(b, new Vector2(324, 190)); HubTabs(b, 1);
            for (int i = 0; i < Supers.Count; i++)
            {
                int k = i; var s = sks[i] = new Sk(); var r = R("sk" + i, b, Mid, new Vector2((i % 4 - 1.5f) * 230, i < 4 ? 46 : -68), new Vector2(222, 106)); s.bg = Img(r, "round", Panel, true); s.line = Img(Fill("l", r), "round_line", Gold); s.icon = Img(R("i", r, Mid, new Vector2(-70, 4), Vector2.one * 58), Supers.Info[i].icon, Gold);
                Tx(r, Supers.Info[i].name, 22, Color.white, Mid, new Vector2(36, 28), new Vector2(136, 30), shadow: false); for (int n = 0; n < Supers.Max; n++) s.pip[n] = Img(R("p" + n, r, Mid, new Vector2(10 + n * 26, 0), Vector2.one * 18), "disc", Gold);
                s.coin = Img(R("c", r, Mid, new Vector2(-6, -30), Vector2.one * 20), "coin", Gold); s.state = Tx(r, "", 20, Gold, Mid, new Vector2(36, -30), new Vector2(136, 26), shadow: false); r.gameObject.AddComponent<Button>().onClick.AddListener(() => { skAt = k; Do("superpick"); });
                Tall(r, i % 2 == 0 ? -117 : 117, 244 - i / 2 * 114);
            }
            var box = R("info", b, Mid, new Vector2(-150, -176), new Vector2(608, 80)); Img(box, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f)); skName = Tx(box, "", 24, Gold, Mid, new Vector2(0, 19), new Vector2(580, 32), shadow: false); skWhat = Tx(box, "", 20, Color.white, Mid, new Vector2(0, -15), new Vector2(580, 30), shadow: false); Tall(box, 0, -218, 0.78f);
            var y = Icon(b, "Buy", new Vector2(306, -176), new Vector2(292, 80), null, Gold, () => Do("superbuy"), 26); skBuy = y.GetComponent<Image>(); skBuyT = y.GetComponentInChildren<Text>(); Tall(y, 0, -304, 1, 460, 66);
            var how = Tx(b, "Good shots fill the skill button. When it glows, tap it.", 19, Pale, Mid, new Vector2(0, -400), new Vector2(460, 28), shadow: false); how.gameObject.SetActive(false); Tall(how, 0, -368); skHow = how.gameObject;
        }
        GameObject skHow;
        public void ShowSupers(Progress p, bool open = false)
        {
            if (open) skAt = p.using_; Coins(p.coins); skHow.SetActive(Screen.height > Screen.width);
            for (int i = 0; i < Supers.Count; i++) { var s = sks[i]; int lv = p.skill[i]; bool own = lv > 0, on = own && p.using_ == i; s.line.enabled = i == skAt; s.bg.color = on ? Teal : Panel; s.icon.color = own ? Gold : new Color(1, 1, 1, 0.45f); for (int n = 0; n < Supers.Max; n++) s.pip[n].color = n < lv ? Gold : new Color(1, 1, 1, 0.2f); s.coin.enabled = !own; s.state.text = own ? Lang.T(on ? "In use" : "Owned") : Supers.Cost(i, 0).ToString(); }
            int c = Supers.Cost(skAt, p.skill[skAt]); skName.text = Lang.T(Supers.Info[skAt].name); skWhat.text = Lang.T(Supers.Info[skAt].what); bool can = c > 0 && p.coins >= c; skBuy.color = c == 0 ? Teal : can ? Gold : new Color(1, 1, 1, 0.25f); skBuyT.color = can ? Ink : Color.white;
            skBuyT.text = c == 0 ? Lang.T("Full") : can ? Lang.T(p.skill[skAt] == 0 ? "Buy" : "Upgrade") + " · " + c + " " + Lang.T("coins") : string.Format(Lang.T("Need {0} more coins"), c - p.coins);
        }

        // ---------- Nút kỹ năng trong trận ----------
        RectTransform superR; Image superFill, superBg, superIcon, superRim; int superKind = -2; static readonly Color Dim = new Color(0.03f, 0.09f, 0.15f, 0.72f);
        void BuildSuper(Transform p)
        {
            superR = R("Super", p, new Vector2(1, 0), new Vector2(-70, 272), Vector2.one * 78, Mid); superBg = Img(superR, "disc", Dim, true); superRim = Img(Fill("r", superR), "ring", new Color(1, 1, 1, 0.8f)); superFill = Img(Fill("f", superR, -5), "ring_thick", Gold); superFill.type = Image.Type.Filled; superFill.fillMethod = Image.FillMethod.Radial360; superFill.fillOrigin = 2;
            superIcon = Img(R("i", superR, Mid, Vector2.zero, Vector2.one * 48), "s_bolt", Color.white); superR.gameObject.AddComponent<TapDown>().act = () => onAction?.Invoke("super"); superR.gameObject.SetActive(false);
        }
        /// fill: đã nạp bao nhiêu hoặc còn hiệu lực bao lâu; live: đang có tác dụng.
        public void SuperState(int kind, float fill, bool ready, bool live)
        {
            if (kind != superKind) { superKind = kind; superR.gameObject.SetActive(kind >= 0); if (kind >= 0) superIcon.sprite = Sp(Supers.Info[kind].icon); } if (kind < 0) return;
            superFill.fillAmount = fill; superFill.color = live ? new Color(0.35f, 0.95f, 1f) : Gold; superBg.color = ready ? (Color)Gold : live ? new Color(0.05f, 0.45f, 0.60f, 0.9f) : Dim; superIcon.color = ready ? (Color)Ink : new Color(1, 1, 1, live ? 1 : 0.7f + 0.3f * fill); superR.localScale = Vector3.one * (ready ? 1.06f + 0.07f * Mathf.Sin(Time.unscaledTime * 7) : 1);
        }
    }
}
