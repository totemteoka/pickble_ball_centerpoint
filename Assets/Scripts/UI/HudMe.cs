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
            var lp = R("level", b, Mid, new Vector2(-388, 134), new Vector2(150, 44)); Img(lp, "round", new Color(0.02f, 0.08f, 0.14f, 0.9f)); lvT.Add(Tx(lp, "", 20, Gold, Mid, new Vector2(0, 6), new Vector2(138, 26), shadow: false)); lvBar.Add(Bar(lp, new Vector2(0, -13), new Vector2(126, 7))); Tall(lp, 0, 440, 1, 150, 44);
        }
        readonly List<Text> lvT = new List<Text>(); readonly List<RectTransform> lvBar = new List<RectTransform>();
        /// Thanh ngang; trả về phần đầy bên trong.
        RectTransform Bar(Transform p, Vector2 at, Vector2 size) { var r = R("bar", p, Mid, at, size); Img(r, null, new Color(1, 1, 1, 0.22f)); var v = R("v", r, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, size.y)); Img(v, null, Gold); return v; }
        static void Fill01(RectTransform bar, float k) => bar.sizeDelta = new Vector2(((RectTransform)bar.parent).sizeDelta.x * Mathf.Clamp01(k), bar.sizeDelta.y);
        static float LevelPart(Progress p) => p.Level >= Growth.Max ? 1 : (p.exp - Growth.Total(p.Level)) / (float)Growth.Need(p.Level);
        static string LevelLine(Progress p) => string.Format(Lang.T("Level {0}"), p.Level) + (p.Level >= Growth.Max ? "" : "  ·  " + (p.exp - Growth.Total(p.Level)) + "/" + Growth.Need(p.Level) + " EXP");
        void Levels(Progress p) { foreach (var t in lvT) t.text = LevelLine(p); foreach (var b in lvBar) Fill01(b, LevelPart(p)); }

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
            { var rl = Icon(b, "Random look", new Vector2(-95, -186), new Vector2(200, 52), null, Plum, () => Do("meroll"), 23); Tall(rl, -150, -316, 1, 160, 58); Tall(rl.GetComponentInChildren<Text>(), 0, 0, 1, 146, 30); }
            var g = Icon(b, "Play as this character", new Vector2(234, -186), new Vector2(446, 52), null, Gold, () => Do("meplay"), 25); meGo = g.GetComponent<Image>(); meGoT = g.GetComponentInChildren<Text>(); Tall(g, 84, -316, 1, 296, 58);
        }
        public void ShowMe(Progress p, bool playing, Texture t)
        {
            Coins(p.coins); Levels(p); meFit.texture = t; var v = p.me.v; string[][] w = { Persona.Bodies, null, null, null, null, Persona.Heights, Persona.Builds, Persona.Styles };
            for (int i = 0; i < Persona.Fields; i++) { bool col = i == 2 || i == 4; partC[i].enabled = col; if (col) partC[i].color = View.MeshKit.Hex((i == 2 ? Persona.Skins : Persona.Hairs)[v[i]]); partT[i].text = col ? "" : i == 1 ? Persona.Names[v[1]] : i == 3 ? v[3] + 1 + "/" + p.me.Options(3) : Lang.T(w[i][v[i]]); }
            meGo.color = playing ? Teal : Gold; meGoT.color = playing ? Color.white : Ink; meGoT.text = Lang.T(playing ? "You play as this character" : "Play as this character");
        }

        // ---------- Kỹ năng ----------
        class Sk { public Image bg, line, icon, coin, shut; public Text name, state; public readonly Image[] pip = new Image[Supers.Max]; }
        const int SkPage = 8; readonly Sk[] sks = new Sk[SkPage]; int skAt, skPage; Text skName, skWhat, skBuyT, skPageT; Image skBuy; public int SkillAt => skAt;
        readonly GameObject[] reqG = new GameObject[3]; readonly Image[] needI = new Image[3]; readonly Text[] needT = new Text[3]; static readonly Color Good = new Color(0.45f, 0.95f, 0.55f), Bad = new Color(1f, 0.62f, 0.50f);
        void BuildSupers()
        {
            var b = PageBox("supers", "My player"); CoinPill(b, new Vector2(324, 190)); HubTabs(b, 1);
            var pg = Icon(b, "page", new Vector2(388, 134), new Vector2(150, 44), null, Coral, () => { skPage ^= 1; skAt = skPage * SkPage; Do("tick"); ShowSupers(prog); }, 20); skPageT = pg.GetComponentInChildren<Text>(); Tall(pg, 114, 284, 1, 220, 44);
            Tall(Icon(b, "How it works", new Vector2(201, 190), new Vector2(108, 40), null, new Color(1, 1, 1, 0.18f), () => Do("skillhelp"), 19), -114, 284, 1, 220, 44);
            for (int i = 0; i < SkPage; i++)
            {
                int k = i; var s = sks[i] = new Sk(); var r = R("sk" + i, b, Mid, new Vector2((i % 4 - 1.5f) * 235, i < 4 ? 57 : -45), new Vector2(226, 96)); s.bg = Img(r, "round", Panel, true); s.line = Img(Fill("l", r), "round_line", Gold); s.icon = Img(R("i", r, Mid, new Vector2(-72, 0), Vector2.one * 56), "s_bolt", Gold); s.shut = Img(R("shut", r, Mid, new Vector2(-52, -20), Vector2.one * 30), "lock", Color.white);
                s.name = Tx(r, "", 21, Color.white, Mid, new Vector2(36, 26), new Vector2(140, 30), shadow: false); for (int n = 0; n < Supers.Max; n++) s.pip[n] = Img(R("p" + n, r, Mid, new Vector2(10 + n * 26, 0), Vector2.one * 16), "disc", Gold);
                s.coin = Img(R("c", r, Mid, new Vector2(-14, -27), Vector2.one * 20), "coin", Gold); s.state = Tx(r, "", 19, Gold, Mid, new Vector2(36, -27), new Vector2(136, 26), shadow: false); r.gameObject.AddComponent<Button>().onClick.AddListener(() => { skAt = skPage * SkPage + k; Do("superpick"); });
                Tall(r, i % 2 == 0 ? -117 : 117, 204 - i / 2 * 102);
            }
            var box = R("info", b, Mid, new Vector2(-150, -158), new Vector2(618, 118)); Img(box, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f)); skName = Tx(box, "", 24, Gold, Mid, new Vector2(0, 39), new Vector2(590, 32), shadow: false); skWhat = Tx(box, "", 19, Color.white, Mid, new Vector2(0, 10), new Vector2(590, 28), shadow: false); Wrap(skWhat, 19); Tall(box, 0, -226, 1, 460, 138); Tall(skName, 0, 48, 0.76f); Tall(skWhat, 0, 14, 1, 440, 44);
            for (int i = 0; i < 3; i++) { int k = i; var q = R("need" + i, box, Mid, new Vector2((i - 1) * 202, -30), new Vector2(196, 44)); Img(q, "round", new Color(1, 1, 1, 0.10f), true); reqG[i] = q.gameObject; needI[i] = Img(R("i", q, Mid, new Vector2(-80, 0), Vector2.one * 24), "check", Good); needT[i] = Tx(q, "", 19, Color.white, Mid, new Vector2(12, 0), new Vector2(154, 28), shadow: false); if (k > 0) q.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("gear" + (k - 1))); Tall(q, (i - 1) * 150, -40, 0.74f); }
            var y = Icon(b, "Buy", new Vector2(314, -128), new Vector2(296, 58), null, Gold, () => Do("superbuy"), 24); skBuy = y.GetComponent<Image>(); skBuyT = y.GetComponentInChildren<Text>(); Tall(y, 0, -330, 1, 460, 56); Tall(Icon(b, "Preview", new Vector2(239, -190), new Vector2(145, 54), null, Plum, () => Do("supershow"), 23), -117, -394, 1, 226, 56); Tall(Icon(b, "Try it", new Vector2(389, -190), new Vector2(145, 54), null, Teal, () => Do("supertry"), 23), 117, -394, 1, 226, 56);
            BuildSkillHelp(); BuildPreview(); BuildPacks();
        }
        static readonly string[] SkillHelp =
        {
            "Fill the energy", "Every good shot fills the ring. Smashes fill it twice as fast.", "Let it go", "When the button glows, tap it. Your next shot or the next few seconds become special.", "Level up", "Play and train as your own character to earn EXP. Levels open skills and gear and give points.",
            "Match the gear", "Combo skills only work while you wear both items shown. Without them the skill is off.", "Gear numbers", "Shoes give speed, hats focus, outfits energy and extras reach. Some rare items do more.", "Try first", "Tap Preview to watch any skill, or Try it for a short match. Locked ones work too.",
        };
        void BuildSkillHelp()
        {
            var b = PageBox("skillhelp", "How skills work", "supers"); for (int i = 0; i < 6; i++) { var r = R("h" + i, b, Mid, new Vector2((i % 3 - 1) * 308, 66 - i / 3 * 172), new Vector2(298, 162)); Img(r, "round", i == 3 ? Coral : i == 2 ? Teal : Panel); Badge(r, new[] { "bolt", "smash", "level", "bag", "dumb", "tv" }[i]); var a = Tx(r, SkillHelp[i * 2], 26, Color.white, Mid, new Vector2(30, 46), new Vector2(206, 36), shadow: false); var c = Tx(r, SkillHelp[i * 2 + 1], 19, Color.white, Mid, new Vector2(0, -32), new Vector2(276, 84), shadow: false); Wrap(c, 20); Tall(r, 0, 288 - i * 128, 1, 452, 120); Tall(a, 30, 38); Tall(c, 42, -18, 1, 340, 66); Tall(r, "ic", -176, 0, 1, 84, 84); }
        }
        void Need(int i, string text, bool ok, bool show) { reqG[i].SetActive(show); if (!show) return; needI[i].sprite = Sp(ok ? "check" : "lock"); needI[i].color = ok ? Good : Bad; needT[i].color = ok ? Color.white : Bad; needT[i].text = text; }
        /// at: mở trang ở đúng kỹ năng này khi chụp hình kiểm tra.
        public void ShowSupers(Progress p, bool open = false, int at = -1)
        {
            prog = p; if (open) skAt = p.using_; if (at >= 0) skAt = at; skPage = skAt / SkPage; Coins(p.coins); Levels(p); skPageT.text = Lang.T(skPage == 0 ? "Combo skills" : "Basic skills") + "  >";
            for (int i = 0; i < SkPage; i++)
            {
                int k = skPage * SkPage + i; var s = sks[i]; int lv = p.skill[k]; bool own = lv > 0, on = own && p.using_ == k, shut = p.Locked(k), off = own && p.Off(k); s.icon.sprite = Sp(Supers.Info[k].icon); s.name.text = Lang.T(Supers.Info[k].name); s.line.enabled = k == skAt; s.bg.color = on ? off ? Coral : Teal : Panel; s.icon.color = own ? Gold : new Color(1, 1, 1, shut ? 0.28f : 0.6f); s.shut.enabled = shut;
                for (int n = 0; n < Supers.Max; n++) s.pip[n].color = n < lv ? Gold : new Color(1, 1, 1, 0.2f); s.coin.enabled = !own && !shut; s.state.color = shut || off ? Color.white : Gold; s.state.text = shut ? string.Format(Lang.T("Lv {0}"), Supers.LevelFor(k)) : off ? Lang.T("Needs gear") : own ? Lang.T(on ? "In use" : "Owned") : Supers.Cost(k, 0).ToString();
            }
            int c = Supers.Cost(skAt, p.skill[skAt]); bool closed = p.Locked(skAt), can = c > 0 && p.coins >= c && !closed; var g = Supers.GearFor(skAt); skName.text = Lang.T(Supers.Info[skAt].name); skWhat.text = Lang.T(Supers.Info[skAt].what);
            Need(0, string.Format(Lang.T("Level {0}"), Supers.LevelFor(skAt)), !closed, true); for (int i = 0; i < 2; i++) Need(1 + i, g.Length > i ? Lang.T(g[i].name) : "", g.Length > i && p.Wearing(g[i]), g.Length > i); if (g.Length == 0) Need(1, Lang.T("Any outfit"), true, true);
            skBuy.color = c == 0 ? Teal : can ? Gold : new Color(1, 1, 1, 0.25f); skBuyT.color = can ? Ink : Color.white; skBuyT.text = closed ? string.Format(Lang.T("Reach level {0} to unlock"), Supers.LevelFor(skAt)) : c == 0 ? Lang.T("Full") : can ? Lang.T(p.skill[skAt] == 0 ? "Buy" : "Upgrade") + " · " + c + " " + Lang.T("coins") : string.Format(Lang.T("Need {0} more coins"), c - p.coins);
        }

        // ---------- Nút kỹ năng trong trận ----------
        RectTransform superR; Image superFill, superBg, superIcon, superRim; int superKind = -2; bool superOff; Text superT; static readonly Color Dim = new Color(0.03f, 0.09f, 0.15f, 0.72f);
        void BuildSuper(Transform p)
        {
            superR = R("Super", p, new Vector2(1, 0), new Vector2(-70, 272), Vector2.one * 78, Mid); superBg = Img(superR, "disc", Dim, true); superRim = Img(Fill("r", superR), "ring", new Color(1, 1, 1, 0.8f)); superFill = Img(Fill("f", superR, -5), "ring_thick", Gold); superFill.type = Image.Type.Filled; superFill.fillMethod = Image.FillMethod.Radial360; superFill.fillOrigin = 2;
            superIcon = Img(R("i", superR, Mid, Vector2.zero, Vector2.one * 48), "s_bolt", Color.white); superT = Tx(superR, "", 15, Color.white, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(56, 18)); superR.gameObject.AddComponent<TapDown>().act = () => onAction?.Invoke("super"); superR.gameObject.SetActive(false);
        }
        /// off: kỹ năng tắt vì chưa mặc đủ đồ. fill: đã nạp bao nhiêu hoặc còn hiệu lực bao lâu; live: đang có tác dụng.
        public void SuperState(int kind, float fill, bool ready, bool live, bool off = false)
        {
            if (kind != superKind || off != superOff) { superKind = kind; superOff = off; superR.gameObject.SetActive(kind >= 0); if (kind >= 0) superIcon.sprite = Sp(off ? "c_lock" : Supers.Info[kind].icon); } if (kind < 0) return;
            string pc = off ? Lang.T("off") : ready || live ? "" : Mathf.FloorToInt(fill * 100) + "%"; if (superT.text != pc) { superT.text = pc; superIcon.rectTransform.anchoredPosition = new Vector2(0, pc == "" ? 0 : 7); superIcon.rectTransform.sizeDelta = Vector2.one * (pc == "" ? 48 : 38); }
            superFill.fillAmount = fill; superFill.color = live ? new Color(0.35f, 0.95f, 1f) : Gold; superBg.color = ready ? (Color)Gold : live ? new Color(0.05f, 0.45f, 0.60f, 0.9f) : Dim; superIcon.color = ready ? (Color)Ink : new Color(1, 1, 1, live ? 1 : 0.7f + 0.3f * fill); superR.localScale = Vector3.one * (ready ? 1.06f + 0.07f * Mathf.Sin(Time.unscaledTime * 7) : 1);
        }
    }
}
