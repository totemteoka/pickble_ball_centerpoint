using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Hộp thoại bật nảy khi hiện, nền tối dần, tia sáng xoay và huy hiệu nhún nhẹ.
    public class PopIn : MonoBehaviour
    {
        public Image dim; public RectTransform rays, badge; public Zoom zoom; float t; const float Dark = 0.66f;
        void OnEnable() { t = 0; Step(); }
        void LateUpdate() { t += Mathf.Min(Time.unscaledDeltaTime, 0.05f); Step(); }
        void Step()
        {
            float u = Mathf.Clamp01(t / 0.34f) - 1, pop = 1 + 2.4f * u * u * u + 1.4f * u * u; transform.localScale = Vector3.one * ((zoom ? zoom.k : 1) * Mathf.LerpUnclamped(0.72f, 1, pop));
            if (dim) { var c = dim.color; c.a = Dark * Mathf.Clamp01(t / 0.18f); dim.color = c; }
            if (rays) rays.localRotation = Quaternion.Euler(0, 0, -t * 14);
            if (badge) { float b = Mathf.Clamp01((t - 0.12f) / 0.36f) - 1; badge.localScale = Vector3.one * Mathf.Max(0, 1 + 3.2f * b * b * b + 2.2f * b * b + 0.025f * Mathf.Sin(t * 3)); }
        }
    }

    /// Hình động chỉ cách chơi: ngón tay vuốt lên, bóng bay qua lưới rồi về.
    public class SwipeDemo : MonoBehaviour
    {
        public RectTransform hand, trail, ball; public Image trailI; float t;
        void OnEnable() => t = 0;
        void Update()
        {
            t += Time.unscaledDeltaTime; float c = Mathf.Repeat(t, 2.2f), s = Mathf.SmoothStep(0, 1, c / 0.34f), back = Mathf.SmoothStep(0, 1, (c - 0.75f) / 0.6f), y = Mathf.Lerp(-44, 22, s - back);
            hand.anchoredPosition = new Vector2(-112, y - 14); hand.localScale = Vector3.one * (c < 0.5f ? 0.92f : 1); trail.sizeDelta = new Vector2(16, Mathf.Max(16, y + 44 + 16)); var k = trailI.color; k.a = c < 0.34f ? 0.95f : Mathf.Clamp01(0.95f - (c - 0.34f) * 2.6f); trailI.color = k;
            float f = Mathf.Clamp01((c - 0.24f) / 0.85f), r = Mathf.Clamp01((c - 1.15f) / 1.05f), x = r > 0 ? Mathf.Lerp(150, -38, r) : Mathf.Lerp(-38, 150, f), up = r > 0 ? r : f; ball.anchoredPosition = new Vector2(x, -22 + Mathf.Sin(up * Mathf.PI) * 52); ball.localRotation = Quaternion.Euler(0, 0, -t * 300);
        }
    }

    public partial class Hud
    {
        /// Khung hộp thoại dùng chung: tia sáng, viền bóng, dải tiêu đề. room: chiều cao tối thiểu phải nhìn thấy.
        RectTransform Card(string n, out GameObject g, float h, float room = 0)
        {
            var r = Fill(n, transform); g = r.gameObject; var dim = Img(r, null, new Color(0, 0.03f, 0.08f, 0), true); var c = R("card", r, Mid, Vector2.zero, new Vector2(400, h)); var rays = R("rays", c, Mid, Vector2.zero, Vector2.one * 980); Img(rays, "pop_rays", new Color(1, 0.86f, 0.42f, 0.36f));
            var bg = Fill("bg", c, -10); var i = Img(bg, "pop_card", Color.white, true); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.6f; var z = Fit(c, 480, room > 0 ? room : h + 40, false); z.tall = true; var p = c.gameObject.AddComponent<PopIn>(); p.dim = dim; p.rays = rays; p.zoom = z; return c;
        }
        /// Dải ruy băng vắt ngang, chữ tự co cho vừa.
        Text Ribbon(RectTransform c, float y, float w, Color col, Color ink, int font, out Image bg) { var r = R("ribbon", c, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(w, 72)); r.pivot = Mid; bg = Img(r, "pop_ribbon", col); bg.type = Image.Type.Sliced; bg.pixelsPerUnitMultiplier = 1.5f; return Tx(r, "", font, ink, Mid, new Vector2(0, 8), new Vector2(w - 116, 46), w: true, shadow: false); }

        void BuildPause()
        {
            bool swap = GameConfig.ChoosePlayers; var c = Card("PauseP", out pause, swap ? 290 : 220, 400); c.GetComponent<PopIn>().rays.gameObject.SetActive(false); var t = Ribbon(c, -8, 410, Coral, Color.white, 32, out _); relabel.Add(() => t.text = Lang.T("Paused")); t.text = Lang.T("Paused");
            float y = swap ? 50 : 14; Pill(c, "Resume", "resume", new Vector2(0, y), new Vector2(320, 68), true); if (swap) Pill(c, "Change players", "pick", new Vector2(0, y - 74), new Vector2(320, 56), false); Pill(c, "Quit match", "menu", new Vector2(0, swap ? y - 138 : y - 72), new Vector2(320, 56), false).GetComponent<Image>().color = new Color32(58, 130, 226, 255);
        }

        // ---------- Hộp hỏi ----------
        GameObject ask, askDemo, askRays; Text askA, askB, askY, askN; Image askRib, askI; RectTransform askC, askIn, askYesR, askNoR, askChips; readonly RectTransform[] chip = new RectTransform[2]; readonly Image[] chipI = new Image[2]; readonly Text[] chipT = new Text[2]; Action askYes, askElse;
        void BuildAsk()
        {
            askC = Card("Ask", out ask, 300, 420); var pop = askC.GetComponent<PopIn>(); askRays = pop.rays.gameObject; askIn = R("in", askC, new Vector2(0.5f, 1), Vector2.zero, Vector2.zero); Img(askIn, "round", new Color32(238, 246, 255, 255)).pixelsPerUnitMultiplier = 1.2f;
            askB = Tx(askIn, "", 22, new Color32(26, 52, 100, 255), new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(340, 84), shadow: false); Wrap(askB, 22);
            askChips = R("chips", askIn, new Vector2(0.5f, 1), new Vector2(0, -34), new Vector2(340, 50)); for (int i = 0; i < 2; i++) { var r = chip[i] = R("chip" + i, askChips, Mid, new Vector2(i * 172 - 86, 0), new Vector2(164, 50)); Img(r, "round", new Color32(20, 66, 148, 255)); chipI[i] = Img(R("i", r, Mid, new Vector2(-56, 0), Vector2.one * 40), "coin", Color.white); chipT[i] = Tx(r, "", 22, Gold, Mid, new Vector2(20, 0), new Vector2(106, 34), shadow: false); }
            var d = R("demo", askIn, new Vector2(0.5f, 1), new Vector2(0, -32), new Vector2(344, 116)); askDemo = d.gameObject; d.gameObject.AddComponent<RectMask2D>(); Img(d, "round", new Color32(70, 168, 232, 255)); var fl = R("floor", d, new Vector2(0.5f, 0), Vector2.zero, new Vector2(344, 34)); Img(fl, "round", new Color32(22, 128, 140, 255)); Img(R("line", d, Mid, new Vector2(0, -48), new Vector2(316, 4)), null, new Color(1, 1, 1, 0.8f)); Img(R("net", d, Mid, new Vector2(56, -28), new Vector2(5, 40)), null, Color.white); var tr = R("trail", d, Mid, new Vector2(-118, -44), new Vector2(16, 16), new Vector2(0.5f, 0)); var ti = Img(tr, "round", Gold); var ba = R("ball", d, Mid, Vector2.zero, Vector2.one * 30); Img(ba, "ball", Color.white); var ha = R("hand", d, Mid, Vector2.zero, Vector2.one * 66); ha.pivot = new Vector2(0.4f, 0.7f); Img(ha, "hand", Color.white); var sd = d.gameObject.AddComponent<SwipeDemo>(); sd.hand = ha; sd.trail = tr; sd.ball = ba; sd.trailI = ti;
            askA = Ribbon(askC, -48, 452, Coral, Color.white, 28, out askRib); var bd = R("badge", askC, new Vector2(0.5f, 1), new Vector2(0, 28), Vector2.one * 92); bd.pivot = Mid; Img(bd, "disc", new Color32(14, 38, 92, 255)); Img(Fill("a", bd, 3), "disc", Color.white); Img(Fill("b", bd, 9), "disc", new Color32(66, 160, 244, 255)); askI = Img(R("i", bd, Mid, Vector2.zero, Vector2.one * 62), "star", Color.white); pop.badge = bd;
            RectTransform P(bool main, Action act, out Text t) { var r = R("b", askC, new Vector2(0.5f, 0), Vector2.zero, new Vector2(180, 60)); Img(r, "round", main ? Gold : Teal, true); t = Tx(r, "", main ? 25 : 22, main ? Ink : Color.white, Mid, new Vector2(0, 3), new Vector2(160, 40), shadow: !main); r.gameObject.AddComponent<Button>().onClick.AddListener(() => { ask.SetActive(false); Do("tick"); act?.Invoke(); }); return r; }
            askYesR = P(true, () => askYes?.Invoke(), out askY); askNoR = P(false, () => askElse?.Invoke(), out askN); ask.SetActive(false);
        }
        /// no rỗng: chỉ báo tin, một nút. gift: tin vui, có tia sáng và dải vàng. chips: "biểu tượng:chữ|biểu tượng:chữ". demo: hình động cách vuốt.
        public void Ask(string title, string body, string yes, string no = null, Action act = null, Action other = null, string icon = "star", bool gift = false, string chips = null, bool demo = false)
        {
            askElse = other; askYes = act; askA.text = title; askB.text = body; askY.text = Lang.T(yes); if (no != null) askN.text = Lang.T(no); askI.sprite = Sp(Pic(icon)); askRays.SetActive(gift); askRib.color = gift ? Gold : Coral; askA.color = gift ? Ink : Color.white; askDemo.SetActive(demo); askChips.gameObject.SetActive(chips != null);
            if (chips != null) { var l = chips.Split('|'); for (int i = 0; i < 2; i++) { chip[i].gameObject.SetActive(i < l.Length); if (i >= l.Length) continue; int k = l[i].IndexOf(':'); chipI[i].sprite = Sp(Pic(l[i].Substring(0, k))); chipT[i].text = l[i].Substring(k + 1); chip[i].anchoredPosition = new Vector2(l.Length == 1 ? 0 : i * 172 - 86, 0); } }
            float tall = body == "" ? 0 : Mathf.Clamp(FitWrap.Tall(askB, 22, 340) + 6, 34, 118), top = demo ? 124 : chips != null ? 58 : 0, inner = 32 + top + (tall > 0 ? tall + 14 : 4), h = 62 + inner + 14 + 60 + 20;
            askB.rectTransform.sizeDelta = new Vector2(340, tall); askIn.sizeDelta = new Vector2(372, inner); askIn.anchoredPosition = new Vector2(0, -62); askC.sizeDelta = new Vector2(400, h); askC.anchoredPosition = new Vector2(0, -22); askC.GetComponent<Zoom>().h = Mathf.Max(420, h + 110);
            bool two = no != null; askNoR.gameObject.SetActive(two); askYesR.sizeDelta = new Vector2(two ? 206 : 260, 60); askYesR.anchoredPosition = new Vector2(two ? 83 : 0, 20); askNoR.sizeDelta = new Vector2(158, 60); askNoR.anchoredPosition = new Vector2(-107, 20); askY.rectTransform.sizeDelta = new Vector2(askYesR.sizeDelta.x - 20, 40); askN.rectTransform.sizeDelta = new Vector2(142, 40);
            ask.transform.SetAsLastSibling(); ask.SetActive(true);
        }
        public bool Asking => ask.activeSelf;
    }
}
