using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Phóng khung vừa khít màn hình. Cầm ngang dùng bố cục gốc; cầm dọc dùng khung 480 x 960 với chỗ đứng riêng của từng phần (Tall).
    public class BoxFit : MonoBehaviour
    {
        struct Spot { public RectTransform r; public Vector2 at, size, wideAt, wideSize; public float k; }
        public float w, h; public Action<bool> after; Vector2 seen; readonly List<Spot> spots = new List<Spot>(); bool up; public bool Up => up;
        public void Tall(RectTransform r, float x, float y, float k = 1, float sx = 0, float sy = 0) => spots.Add(new Spot { r = r, at = new Vector2(x, y), k = k, size = sx > 0 ? new Vector2(sx, sy) : r.sizeDelta, wideAt = r.anchoredPosition, wideSize = r.sizeDelta });
        void OnEnable() => seen = Vector2.zero;
        void Update()
        {
            var s = ((RectTransform)transform.parent).rect.size; if (s == seen || s.y < 1) return; seen = s; bool tall = s.y > s.x * 1.1f && spots.Count > 0;
            if (tall != up) { up = tall; foreach (var p in spots) { p.r.anchoredPosition = up ? p.at : p.wideAt; p.r.sizeDelta = up ? p.size : p.wideSize; p.r.localScale = Vector3.one * (up ? p.k : 1); } }
            transform.localScale = Vector3.one * (up ? Mathf.Min(s.x / 480, s.y / 960, 2.4f) : Mathf.Min(s.x / w, s.y / h, 2.4f)); after?.Invoke(up);
        }
    }

    /// Menu chính, cài đặt, hành trình, tập luyện, nhiệm vụ và cửa hàng.
    public partial class Hud
    {
        static readonly Color Panel = new Color32(16, 58, 98, 245), Teal = new Color32(28, 122, 128, 245), Plum = new Color32(112, 62, 140, 245), Coral = new Color32(196, 84, 62, 245), Ink = new Color32(30, 34, 40, 255), Pale = new Color(1, 1, 1, 0.75f); static readonly Vector2 Mid = Vector2.one * 0.5f;
        readonly Dictionary<string, GameObject> pages = new Dictionary<string, GameObject>(); readonly List<Text> coinT = new List<Text>();

        static void Tall(Component c, float x, float y, float k = 1, float sx = 0, float sy = 0) => c.GetComponentInParent<BoxFit>(true).Tall((RectTransform)c.transform, x, y, k, sx, sy);
        static void Tall(RectTransform box, string child, float x, float y, float k = 1, float sx = 0, float sy = 0) => Tall(box.Find(child), x, y, k, sx, sy);
        RectTransform PageBox(string name, string title, string back = "menu")
        {
            var root = Fill(name, transform); pages[name] = root.gameObject; Img(root, null, new Color(0.02f, 0.07f, 0.13f, name == "menu" ? 0.36f : name == "club" || name == "supershow" ? 0 : 0.72f), true); var area = Fill("safe", root); area.gameObject.AddComponent<SafeArea>();
            var b = R("box", area, Mid, Vector2.zero, new Vector2(940, 440)); var f = b.gameObject.AddComponent<BoxFit>(); f.w = 960; f.h = 450; if (title == null) return b;
            Tall(Icon(b, "Back", new Vector2(-410, 190), new Vector2(110, 44), null, new Color(1, 1, 1, 0.18f), () => onAction?.Invoke(back)), -172, 440); Tall(Tx(b, title, 32, Color.white, Mid, new Vector2(0, 190), new Vector2(500, 44), w: true), 0, 385, 0.92f); return b;
        }
        void CoinPill(RectTransform b, Vector2 at) { var c = R("coins", b, Mid, at, new Vector2(124, 40)); Img(c, "round", new Color(0.02f, 0.08f, 0.14f, 0.9f)); Img(R("i", c, Mid, new Vector2(-42, 0), Vector2.one * 26), "coin", Gold); Tall(c, 165, 440); coinT.Add(Tx(c, "", 23, Color.white, Mid, new Vector2(14, 0), new Vector2(80, 30), shadow: false)); }
        public void Coins(int n) { foreach (var t in coinT) t.text = n.ToString(); }
        /// Nút có biểu tượng phía trên chữ, hoặc chỉ chữ khi icon rỗng.
        RectTransform Icon(Transform p, string label, Vector2 at, Vector2 size, string icon, Color bg, Action act, int font = 21)
        {
            var r = R(label, p, Mid, at, size); Img(r, "round", bg, true); bool gold = bg == Gold; var ink = gold ? Ink : Color.white; float up = icon == null ? 0 : -size.y * 0.27f;
            if (icon != null) Img(R("i", r, Mid, new Vector2(0, size.y * 0.13f), Vector2.one * size.y * 0.42f), icon, ink); Tx(r, label, font, ink, Mid, new Vector2(0, up), new Vector2(size.x - 18, 30), shadow: !gold); r.gameObject.AddComponent<Button>().onClick.AddListener(() => act()); return r;
        }
        void Do(string a) => onAction?.Invoke(a);

        // ---------- Menu ----------
        Text goSub; GameObject dot, dot2, dot3, dot4; Text dotT, lvTile;
        void BuildMenu()
        {
            var b = PageBox("menu", null); menu = pages["menu"]; pages.Remove("menu");
            var lg = R("logo", b, Mid, new Vector2(-235, 122), new Vector2(430, 119)); Img(lg, "logo_wide", Color.white); record = Tx(b, "", 19, Color.white, Mid, new Vector2(-235, 44), new Vector2(440, 28)); BuildStep(b);
            var go = R("career", b, Mid, new Vector2(-235, -22), new Vector2(420, 84)); Img(go, "round", Gold, true); Img(R("i", go, Mid, new Vector2(-168, 0), Vector2.one * 50), "map", Ink); Tx(go, "Journey", 32, Ink, Mid, new Vector2(24, 13), new Vector2(300, 40), shadow: false); goSub = Tx(go, "", 20, new Color32(80, 60, 20, 255), Mid, new Vector2(24, -21), new Vector2(300, 28), shadow: false); Btn(go, "career");
            Icon(b, "Quick match", new Vector2(-377, -122), new Vector2(136, 92), "ball", Teal, () => Do("play"), 19); Icon(b, "1 vs 1", new Vector2(-235, -122), new Vector2(136, 92), "duel", Coral, () => Do("one"), 23); Icon(b, "Cup", new Vector2(-93, -122), new Vector2(136, 92), "trophy", Teal, () => Do("cup"), 19);
            var sz = new Vector2(104, 116); string[] n = { "Practice", "My club", "League", "Challenge", "Daily tasks", "Shop", "My player", "2 players" }, ic = { "target", "club", "league", "flame", "gift", "bag", "user", "duo" }, ac = { "practice", "club", "league", "daily", "tasks", "shop", "me", "duo" }; Color[] bg = { Panel, Teal, Plum, Coral, Coral, Panel, Teal, Plum }; var tile = new RectTransform[8];
            for (int i = 0; i < 8; i++) { int k = i; tile[i] = Icon(b, n[i], new Vector2(72 + i % 4 * 112, i < 4 ? 66 : -60), sz, ic[i], bg[i], () => Do(ac[k]), 18); Tall(tile[i], (i % 4 - 1.5f) * 113, i < 4 ? -84 : -216, 1.05f); }
            var t = tile[4]; string[] m = { "Watch AI", "Medals", "Settings" }, ma = { "watch", "medals", "settings" }; for (int i = 0; i < 3; i++) { int k = i; var q = Icon(b, m[i], new Vector2(90 + i * 150, -146), new Vector2(140, 44), null, new Color(0.02f, 0.08f, 0.14f, 0.8f), () => Do(ma[k]), 20); Tall(q, (i - 1) * 151, -322, 1.05f); }
            var d3 = R("dot3", tile[3], Vector2.one, new Vector2(4, 4), Vector2.one * 24); Img(d3, "disc", new Color32(230, 50, 50, 255)); dot3 = d3.gameObject;
            { var d5 = R("dot5", tile[1], Vector2.one, new Vector2(4, 4), Vector2.one * 24); Img(d5, "disc", new Color32(230, 50, 50, 255)); dot5 = d5.gameObject; clubTile = tile[1].GetComponent<Image>(); var cp = R("lv", tile[1], new Vector2(0, 1), new Vector2(5, -5), new Vector2(66, 24)); Img(cp, "round", Gold); Img(R("k", cp, Mid, new Vector2(-21, 0), Vector2.one * 18), "lock", Ink); clubLv = Tx(cp, "", 15, Ink, Mid, new Vector2(9, 0), new Vector2(42, 20), shadow: false); clubLock = cp.gameObject; }
            { var d4 = R("dot4", tile[6], Vector2.one, new Vector2(4, 4), Vector2.one * 24); Img(d4, "disc", new Color32(230, 50, 50, 255)); dot4 = d4.gameObject; var lp = R("lv", tile[6], new Vector2(0, 1), new Vector2(5, -5), new Vector2(46, 22)); Img(lp, "round", Gold); lvTile = Tx(lp, "", 15, Ink, Mid, Vector2.zero, new Vector2(42, 20), shadow: false); }
            var d = R("dot", t, Vector2.one, new Vector2(6, 6), Vector2.one * 32); Img(d, "disc", new Color32(230, 50, 50, 255)); dotT = Tx(d, "", 20, Color.white, Mid, Vector2.zero, Vector2.one * 32, shadow: false); dot = d.gameObject; var d2 = R("dot2", b, Mid, new Vector2(306, -128), Vector2.one * 24); Img(d2, "disc", new Color32(230, 50, 50, 255)); dot2 = d2.gameObject;
            BuildFestButton(b); CoinPill(b, new Vector2(320, 158)); Tall(lg, 0, 320, 1.05f); Tall(record, 0, 232); Tall(go, 0, 152, 1.08f); Tall(b, "Quick match", -151, 40, 1.05f); Tall(b, "1 vs 1", 0, 40, 1.05f); Tall(b, "Cup", 151, 40, 1.05f); Tall(d2, 68, -302);
        }
        Image stepBg, stepC; Text stepT, stepN; GameObject stepGo;
        void BuildStep(RectTransform b)
        {
            var r = R("step", b, Mid, new Vector2(-235, 43), new Vector2(420, 35)); stepGo = r.gameObject; stepBg = Img(r, "round", Panel, true); Img(Fill("l", r), "round_line", Gold); stepN = Tx(r, "", 18, Gold, Mid, new Vector2(-180, 0), new Vector2(44, 28), shadow: false); stepT = Tx(r, "", 20, Color.white, Mid, new Vector2(-22, 0), new Vector2(264, 30), shadow: false);
            stepC = Img(R("i", r, Mid, new Vector2(132, 0), Vector2.one * 24), "coin", Gold); stepP = Tx(r, "", 20, Gold, Mid, new Vector2(174, 0), new Vector2(56, 30), shadow: false); Btn(r, "step"); Tall(r, 0, 232, 1.08f);
        }
        Text stepP;
        void ShowStep(Progress p)
        {
            var s = p.Next; stepGo.SetActive(s != null); record.gameObject.SetActive(s == null); if (s == null) return; bool ok = p.NextReady; stepBg.color = ok ? Coral : new Color(0.02f, 0.08f, 0.14f, 0.92f);
            stepN.text = p.guide + 1 + "/" + Guide.Count; stepT.text = (ok ? Lang.T("Claim") + ": " : "") + string.Format(Lang.T(s.text), s.num); stepP.text = "+" + s.coins; stepN.color = stepP.color = stepC.color = ok ? Color.white : Gold;
        }
        GameObject dot5, clubLock; Image clubTile; Text clubLv;
        public void Home(Progress p, int today) { int n = p.GiftReady(today) ? 1 : 0; for (int i = 0; i < 3; i++) if (p.Ready(i)) n++; dot.SetActive(n > 0); bool md = false; for (int i = 0; i < Progress.Medals.Length; i++) md |= p.MedalReady(i); dot2.SetActive(md); dot3.SetActive(!p.DailyDone(today)); dot4.SetActive(p.Points > 0); dot5.SetActive(p.ClubNew); clubLock.SetActive(!p.ClubOpen); clubTile.color = p.ClubOpen ? Teal : Color.Lerp(Teal, new Color(0.25f, 0.3f, 0.35f), 0.7f); clubLv.text = string.Format(Lang.T("Lv {0}"), Growth.Club); ShowStep(p); lvTile.text = string.Format(Lang.T("Lv {0}"), p.Level); dotT.text = n.ToString(); goSub.text = Lang.T("Stage") + " " + (p.Unlocked + 1) + "/" + Career.Count + "   ·   " + p.StarSum + "/" + Career.Count * 3 + " " + Lang.T("stars"); Coins(p.coins); }

        void BuildSettings()
        {
            var b = PageBox("settings", "Settings"); string[] op = { "Difficulty", "level", "Points to win", "points", "Court", "court", "Time of day", "time", "Auto-run", "auto", "Sound", "sound", "Language", "lang", "Weather", "weather", "Graphics", "gfx", "Reminders", "remind" }; int[] sl = { 0, 1, 2, 3, 5, 6, 7, 4, 8, 9 }, up = { 0, 1, 2, 3, 5, 6, 7, 4, 8, 9 }; int no = Phone.CanRemind ? 10 : 9;
            for (int i = 0; i < no; i++) Option(b, op[i * 2], op[i * 2 + 1], sl[i] < 5 ? -190 : 190, 118 - sl[i] % 5 * 57);
            bool fb = GameConfig.FeedbackUrl != ""; string[] go = fb ? new[] { "How to play", "Feedback", "Backup", "Privacy policy" } : new[] { "How to play", "Backup", "Privacy policy" }, ga = fb ? new[] { "help", "feedback", "backup", "privacy" } : new[] { "help", "backup", "privacy" }; float gw = 744f / go.Length;
            for (int i = 0; i < go.Length; i++) { int k = i; bool main = ga[i] == "help" || ga[i] == "feedback"; var g = Icon(b, go[i], new Vector2((i - (go.Length - 1) * 0.5f) * gw, -178), new Vector2(gw - 12, 46), null, main ? Teal : new Color(1, 1, 1, 0.18f), () => Do(ga[k])); if (fb) Tall(g, i % 2 == 0 ? -106 : 106, i < 2 ? -318 : -372, 1, 202, 46); else Tall(g, (i - 1) * 142, -330, 1, 134, 48); Tall(g.GetComponentInChildren<Text>(), 0, 0, 1, fb ? 186 : 120, 30); }
            for (int i = 0; i < no; i++) Tall(b, op[i * 2], 0, 330 - up[i] * 62, 1.14f);
        }

        static readonly string[] HelpText =
        {
            "Serve", "Hold a button, then let go. The longer you hold, the deeper the ball.", "Return", "Press a button when the ball comes to you. You run on your own.", "Aim", "Push the left stick to choose a side. Leave it and the ball goes to the open side.",
            "Smash", "When the button glows orange, press it to smash the high ball.", "Kitchen", "In the zone next to the net, let the ball bounce before you hit it.", "Scoring", "Only the serving team scores. After the serve, the ball must bounce once on each side.",
        };
        static void Wrap(Text t, int size) { t.horizontalOverflow = HorizontalWrapMode.Wrap; var f = t.GetComponent<FitText>(); if (f) Destroy(f); t.verticalOverflow = VerticalWrapMode.Truncate; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = size; }
        void BuildHelp()
        {
            var b = PageBox("help", "How to play", "settings"); for (int i = 0; i < 6; i++) { var r = R("h" + i, b, Mid, new Vector2((i % 3 - 1) * 308, 66 - i / 3 * 172), new Vector2(298, 162)); Img(r, "round", i == 3 ? Coral : i == 4 ? Teal : Panel); var a = Tx(r, HelpText[i * 2], 26, Gold, Mid, new Vector2(0, 52), new Vector2(276, 36), shadow: false); var c = Tx(r, HelpText[i * 2 + 1], 20, Color.white, Mid, new Vector2(0, -20), new Vector2(270, 100), shadow: false); Wrap(c, 20); Tall(r, 0, 288 - i * 128, 1, 452, 120); Tall(a, 0, 38); Tall(c, 0, -18, 1, 424, 66); }
        }
        const int MedN = Progress.PerPage; int medAt; Text medPg; readonly Image[] medBg = new Image[MedN], medI = new Image[MedN], medBar = new Image[MedN]; readonly Text[] medT = new Text[MedN], medW = new Text[MedN], medP = new Text[MedN];
        void BuildMedals()
        {
            var b = PageBox("medals", "Medals"); CoinPill(b, new Vector2(324, 190)); int pages = (Progress.Medals.Length + MedN - 1) / MedN; var pg = Icon(b, "page", new Vector2(190, 190), new Vector2(110, 44), null, Teal, () => { medAt = (medAt + 1) % pages; Do("tick"); ShowMedals(prog); }); medPg = pg.GetComponentInChildren<Text>(); Tall(pg, 0, 440);
            for (int i = 0; i < MedN; i++)
            {
                int k = i; var r = R("m" + i, b, Mid, new Vector2((i % 4 - 1.5f) * 232, 96 - i / 4 * 122), new Vector2(224, 114)); medBg[i] = Img(r, "round", Panel, true); medI[i] = Img(R("i", r, Mid, new Vector2(-80, 14), Vector2.one * 46), "trophy", Gold); medT[i] = Tx(r, "", 20, Color.white, Mid, new Vector2(28, 34), new Vector2(156, 28), shadow: false); medW[i] = Tx(r, "", 16, Pale, Mid, new Vector2(28, 10), new Vector2(156, 22), shadow: false); medP[i] = Tx(r, "", 18, Gold, Mid, new Vector2(28, -14), new Vector2(156, 24), shadow: false);
                Tall(r, i % 2 == 0 ? -117 : 117, 290 - i / 2 * 121); var bar = R("bar", r, Mid, new Vector2(0, -40), new Vector2(200, 8)); Img(bar, null, new Color(0, 0, 0, 0.4f)); medBar[i] = Img(R("v", bar, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 8)), null, Gold); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("medal:" + (medAt * MedN + k)));
            }
        }
        public void ShowMedals(Progress p)
        {
            prog = p; Coins(p.coins); int pages = (Progress.Medals.Length + MedN - 1) / MedN; bool more = false; for (int i = 0; i < Progress.Medals.Length; i++) more |= i / MedN != medAt && p.MedalReady(i); medPg.text = medAt + 1 + "/" + pages + "  >"; medPg.transform.parent.GetComponent<Image>().color = more ? Coral : Teal;
            for (int i = 0; i < MedN; i++)
            {
                int id = medAt * MedN + i; medBg[i].gameObject.SetActive(id < Progress.Medals.Length); if (id >= Progress.Medals.Length) continue; var m = Progress.Medals[id]; medT[i].text = Lang.T(m.name); medW[i].text = Lang.T(m.what); int v = Mathf.Min(m.need, p.Value(m.stat)); bool ready = p.MedalReady(id), got = p.medal[id] == 1; medBg[i].color = ready ? Coral : got ? Teal : Panel; medI[i].color = got || ready ? Gold : new Color(1, 1, 1, 0.25f); medBar[i].rectTransform.sizeDelta = new Vector2(200f * v / m.need, 8);
                medP[i].text = ready ? Lang.T("Claim") + "  +" + m.coins : got ? Lang.T("Done") : v + "/" + m.need;
            }
        }

        readonly Image[] langBg = new Image[Lang.Codes.Length];
        void BuildLanguage()
        {
            var b = PageBox("language", "Language", "settings"); for (int i = 0; i < Lang.Codes.Length; i++) { int k = i; langBg[i] = Icon(b, Lang.Names[i], new Vector2((i % 3 - 1) * 300, 76 - i / 3 * 96), new Vector2(284, 80), null, Panel, () => Do("lang:" + Lang.Codes[k]), 27).GetComponent<Image>(); Tall(langBg[i], 0, 300 - i * 84, 1, 420, 74); }
            relabel.Add(() => { for (int i = 0; i < langBg.Length; i++) langBg[i].color = Lang.Codes[i] == Lang.code ? Teal : Panel; });
        }

        // ---------- Hành trình ----------
        readonly Image[] chapBg = new Image[Career.Chapters]; readonly Text[] chapT = new Text[Career.Chapters], chapS = new Text[Career.Chapters], stN = new Text[Career.Per], stFoe = new Text[Career.Per], stPt = new Text[Career.Per], goalT = new Text[3]; readonly Image[] stBg = new Image[Career.Per], stLine = new Image[Career.Per], goalI = new Image[3]; readonly Image[][] stStar = new Image[Career.Per][]; readonly GameObject[] stLock = new GameObject[Career.Per]; readonly CanvasGroup[] stG = new CanvasGroup[Career.Per]; CanvasGroup playG; Text teamT; Progress prog; int you, mate; public int stageAt;
        void BuildCareer()
        {
            var b = PageBox("career", "Journey"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < Career.Chapters; i++)
            {
                int c = i; var r = R("chap" + i, b, Mid, new Vector2((i - 1.5f) * 232, 128), new Vector2(222, 50)); chapBg[i] = Img(r, "round", Panel, true); chapT[i] = Tx(r, "", 21, Color.white, Mid, new Vector2(-24, 0), new Vector2(160, 30), shadow: false); Img(R("s", r, Mid, new Vector2(58, 1), Vector2.one * 20), "star", Gold); chapS[i] = Tx(r, "", 19, Color.white, Mid, new Vector2(88, 0), new Vector2(40, 30), shadow: false);
                r.gameObject.AddComponent<Button>().onClick.AddListener(() => { stageAt = c * Career.Per + (prog.Unlocked / Career.Per == c ? prog.Unlocked % Career.Per : 0); Do("tick"); ShowCareer(prog, you, mate); });
            }
            for (int i = 0; i < Career.Per; i++)
            {
                int k = i; var r = R("st" + i, b, Mid, new Vector2((i - 2) * 186, 10), new Vector2(178, 166)); stBg[i] = Img(r, "round", Panel, true); stLine[i] = Img(Fill("l", r), "round_line", Gold); stG[i] = r.gameObject.AddComponent<CanvasGroup>(); stN[i] = Tx(r, "", 23, Color.white, Mid, new Vector2(0, 60), new Vector2(170, 30), shadow: false); stFoe[i] = Tx(r, "", 21, Gold, Mid, new Vector2(0, 25), new Vector2(170, 28), shadow: false); stPt[i] = Tx(r, "", 17, Pale, Mid, new Vector2(0, -3), new Vector2(170, 24), shadow: false);
                stStar[i] = new Image[3]; for (int s = 0; s < 3; s++) stStar[i][s] = Img(R("s" + s, r, Mid, new Vector2((s - 1) * 42, -48), Vector2.one * 36), "star", Gold); var l = R("lock", r, Mid, new Vector2(0, -46), Vector2.one * 42); Img(l, "lock", Pale); stLock[i] = l.gameObject;
                r.gameObject.AddComponent<Button>().onClick.AddListener(() => { stageAt = stageAt / Career.Per * Career.Per + k; Do("tick"); ShowCareer(prog, you, mate); });
            }
            for (int g = 0; g < 3; g++) { goalI[g] = Img(R("gi" + g, b, Mid, new Vector2(-444, -104 - g * 35), Vector2.one * 26), "star", Gold); goalT[g] = Tx(b, "", 21, Color.white, Mid, new Vector2(-200, -104 - g * 35), new Vector2(440, 30), TextAnchor.MiddleLeft); }
            teamT = Tx(b, "", 21, Color.white, Mid, new Vector2(140, -100), new Vector2(260, 30)); Icon(b, "Change team", new Vector2(140, -153), new Vector2(210, 54), null, new Color(1, 1, 1, 0.18f), () => Do("careerteam"));
            var go = Icon(b, "Play match", new Vector2(354, -138), new Vector2(200, 84), null, Gold, () => { if (stageAt <= prog.Unlocked) Do("careerplay"); }, 28); playG = go.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < Career.Chapters; i++) Tall(chapBg[i], i % 2 == 0 ? -115 : 115, 318 - i / 2 * 56); for (int i = 0; i < Career.Per; i++) Tall(stBg[i], i < 3 ? (i - 1) * 156 : i == 3 ? -80 : 80, i < 3 ? 154 : 4, 0.84f);
            for (int g = 0; g < 3; g++) { Tall(goalI[g], -214, -106 - g * 38); Tall(goalT[g], 14, -106 - g * 38, 1, 420, 30); } Tall(teamT, 0, -234); Tall(b, "Change team", -118, -300); Tall(go, 114, -300);
        }
        public static string GoalText(Career c, int g)
        {
            string f = c.goals[g] == Goal.Win ? "Win the match" : c.goals[g] == Goal.Margin ? "Win by {0} or more" : c.goals[g] == Goal.HoldTo ? "Concede at most {0}" : c.goals[g] == Goal.Smashes ? "Hit {0} smashes" : c.goals[g] == Goal.Winners ? "Hit {0} winners" : "A rally of {0} shots"; return string.Format(Lang.T(f), c.need[g]);
        }
        public void ShowCareer(Progress p, int a, int m)
        {
            prog = p; you = a; mate = m; Coins(p.coins); int ch = stageAt / Career.Per; string N(int i) => Lang.T(GameConfig.Of(i).name); teamT.text = N(a) + " · " + N(m);
            for (int i = 0; i < Career.Chapters; i++) { int s = 0; for (int k = 0; k < Career.Per; k++) s += Career.Stars(p.stars[i * Career.Per + k]); chapT[i].text = Lang.T(View.BeachWorld.Venues[Career.Venues[i]]); chapS[i].text = s + "/15"; chapBg[i].color = i == ch ? Teal : Panel; }
            for (int i = 0; i < Career.Per; i++)
            {
                int id = ch * Career.Per + i; var c = Career.Get(id, a, m); bool open = id <= p.Unlocked; stN[i].text = c.Big ? Lang.T("Big match") : Lang.T("Stage") + " " + (id + 1); stFoe[i].text = N(c.cast[2]) + " · " + N(c.cast[3]); stPt[i].text = c.target + " " + Lang.T("points") + " · " + Lang.T(c.level.ToString()); stG[i].alpha = open ? 1 : 0.55f; stLock[i].SetActive(!open); stLine[i].enabled = id == stageAt; stBg[i].color = c.Big ? Plum : Panel;
                for (int s = 0; s < 3; s++) { stStar[i][s].enabled = open; stStar[i][s].color = s < Career.Stars(p.stars[id]) ? Gold : new Color(1, 1, 1, 0.18f); }
            }
            var cur = Career.Get(stageAt, a, m); for (int g = 0; g < 3; g++) { goalT[g].text = GoalText(cur, g); goalI[g].color = (p.stars[stageAt] >> g & 1) != 0 ? Gold : new Color(1, 1, 1, 0.25f); } playG.alpha = stageAt <= p.Unlocked ? 1 : 0.35f;
        }

        // ---------- Tập luyện ----------
        readonly Text[] bestT = new Text[2]; readonly Text[] learnT = new Text[2];
        void BuildPractice()
        {
            var b = PageBox("practice", "Practice"); string[] n = { "Aim training", "Smash training" }, d = { "Hit the ball into the ring. The closer, the more points.", "Smash the high balls into the ring. Smashes count double." };
            for (int c = 0; c < 2; c++)
            {
                bool pr = c == 1; var co = R("learn" + c, b, Mid, new Vector2(c * 235 - 352.5f, -24), new Vector2(226, 310)); Img(co, "round", pr ? Coral : Teal); Img(R("i", co, Mid, new Vector2(0, 98), Vector2.one * 78), pr ? "trophy" : "people", Gold); Tx(co, pr ? "Pro drills" : "Coach", 29, Gold, Mid, new Vector2(0, 36), new Vector2(208, 40));
                var cd = Tx(co, pr ? "Practice wall and the drills the pros use." : "Learn what to play in every situation.", 19, Color.white, Mid, new Vector2(0, -8), new Vector2(204, 56), shadow: false); Wrap(cd, 19); learnT[c] = Tx(co, "", 21, Gold, Mid, new Vector2(0, -56), new Vector2(206, 30), shadow: false); Icon(co, pr ? "Train" : "Learn", new Vector2(0, -110), new Vector2(190, 60), null, Gold, () => Do(pr ? "prolist" : "coach"), 27); Tall(co, c * 234 - 117, 176);
            }
            for (int i = 0; i < 2; i++)
            {
                int k = i; var r = R("drill" + i, b, Mid, new Vector2(i == 0 ? 117.5f : 352.5f, -24), new Vector2(226, 310)); Img(r, "round", i == 0 ? Panel : Plum); Img(R("i", r, Mid, new Vector2(0, 98), Vector2.one * 72), i == 0 ? "target" : "ball", Color.white); Tx(r, n[i], 27, Color.white, Mid, new Vector2(0, 36), new Vector2(208, 40)); var t = Tx(r, d[i], 19, Pale, Mid, new Vector2(0, -8), new Vector2(204, 56), shadow: false); Wrap(t, 19);
                bestT[i] = Tx(r, "", 21, Gold, Mid, new Vector2(0, -56), new Vector2(206, 30), shadow: false); Icon(r, "Start", new Vector2(0, -110), new Vector2(190, 60), null, Gold, () => Do("drill" + k), 27); Tall(r, i == 0 ? -117 : 117, -156);
            }
        }
        public void ShowPractice(Progress p) { int s = 0; foreach (int x in p.lesson) s += x; int s2 = 0; foreach (int x in p.pro) s2 += x; learnT[0].text = s + "/" + p.lesson.Length * 3 + " " + Lang.T("stars"); learnT[1].text = s2 + "/" + p.pro.Length * 3 + " " + Lang.T("stars"); for (int i = 0; i < 2; i++) bestT[i].text = Lang.T("Best") + ": " + p.best[i] + " " + Lang.T("points"); }

        // ---------- Nhiệm vụ ngày ----------
        readonly Text[] taskT = new Text[3], taskP = new Text[3], taskB = new Text[3], giftT = new Text[7]; readonly Image[] taskBar = new Image[3], taskBg = new Image[3], giftBg = new Image[7]; Text giftB; Image giftBtn;
        void BuildTasks()
        {
            var b = PageBox("tasks", "Daily tasks"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < 7; i++) { var r = R("gift" + i, b, Mid, new Vector2(-406 + i * 98, 106), new Vector2(92, 84)); giftBg[i] = Img(r, "round", Panel); giftT[i] = Tx(r, "", 17, Pale, Mid, new Vector2(0, 26), new Vector2(90, 24), shadow: false); Img(R("c", r, Mid, new Vector2(-20, -12), Vector2.one * 26), "coin", Gold); Tx(r, Progress.Gift[i].ToString(), 23, Color.white, Mid, new Vector2(16, -12), new Vector2(50, 30), shadow: false); Tall(r, i < 4 ? -168 + i * 112 : -112 + (i - 4) * 112, i < 4 ? 294 : 200, 1.08f); }
            var g = Icon(b, "Get gift", new Vector2(372, 106), new Vector2(164, 84), null, Gold, () => Do("gift"), 24); Tall(g, 0, 98, 1, 300, 72); giftBtn = g.GetComponent<Image>(); giftB = g.GetComponentInChildren<Text>();
            for (int i = 0; i < 3; i++)
            {
                int k = i; var r = R("task" + i, b, Mid, new Vector2(0, 6 - i * 82), new Vector2(908, 74)); Img(r, "round", Panel); taskT[i] = Tx(r, "", 23, Color.white, Mid, new Vector2(-210, 13), new Vector2(440, 32), TextAnchor.MiddleLeft, shadow: false); var bar = R("bar", r, Mid, new Vector2(-210, -18), new Vector2(440, 10)); Img(bar, null, new Color(0, 0, 0, 0.4f)); taskBar[i] = Img(R("v", bar, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 10)), null, Gold); taskP[i] = Tx(r, "", 21, Color.white, Mid, new Vector2(70, 0), new Vector2(90, 30), shadow: false);
                Img(R("c", r, Mid, new Vector2(160, 0), Vector2.one * 28), "coin", Gold); taskB[i] = Tx(r, "", 24, Color.white, Mid, new Vector2(206, 0), new Vector2(60, 30), shadow: false); var c = Icon(r, "Claim", new Vector2(354, 0), new Vector2(164, 52), null, Gold, () => Do("claim" + k), 23); taskBg[i] = c.GetComponent<Image>(); Tall(r, 0, -24 - i * 142, 1, 456, 132); Tall(taskT[i], 0, 42, 0.95f); Tall(bar, 0, 14, 0.95f); Tall(taskP[i], -166, -30); Tall(r, "c", -70, -30); Tall(taskB[i], -24, -30); Tall(c, 128, -30);
            }
        }
        static readonly string[] TaskText = { "Play {0} matches", "Win {0} matches", "Hit {0} smashes", "Hit {0} winners", "A rally of {0} shots", "Score {0} in practice", "Earn {0} new stars", "Serve {0} club guests", "Learn a lesson with the coach", "Finish {0} pro drills", "Buy an upgrade", "Play a club team match", "Win the daily challenge" };
        public void ShowTasks(Progress p, int today)
        {
            Coins(p.coins); bool ready = p.GiftReady(today); int step = p.GiftStep(today); giftBtn.color = ready ? Gold : new Color(1, 1, 1, 0.25f); giftB.text = Lang.T(ready ? "Get gift" : "Come back tomorrow");
            for (int i = 0; i < 7; i++) { giftT[i].text = string.Format(Lang.T("Day {0}"), i + 1); giftBg[i].color = i == step ? Coral : i < step ? Teal : Panel; }
            for (int i = 0; i < 3; i++) { var t = p.TaskAt(i); taskT[i].text = string.Format(Lang.T(TaskText[(int)t.kind]), t.need); taskP[i].text = p.got[i] + "/" + t.need; taskBar[i].rectTransform.sizeDelta = new Vector2(440f * p.got[i] / t.need, 10); taskB[i].text = t.coins.ToString(); taskBg[i].color = p.Ready(i) ? Gold : new Color(1, 1, 1, 0.25f); taskBg[i].GetComponentInChildren<Text>().text = Lang.T(p.paid[i] == 1 ? "Done" : "Claim"); }
        }

        // ---------- Cửa hàng ----------
        class Cell { public Image line, a, b; public Text name, price; public Image coin; public GameObject tick; }
        readonly Cell[] cells = new Cell[8]; const int Tabs = 7, PerPage = 8; readonly Image[] tabBg = new Image[Tabs]; RawImage fit; Text buyT, buyP; Image buyBg, buyCoin; int tab, pickAt, page; GameObject pager; Text pagerT; static readonly Item[][] shelf = Shelves(); Item At(int i) { i += page * PerPage; return i < shelf[tab].Length ? shelf[tab][i] : null; } public Item Chosen => At(pickAt);
        static Item[][] Shelves() { var order = new[] { Wear.Outfit, Wear.Paddle, Wear.Shoes, Wear.Hat, Wear.Extra, Wear.Move }; var s = new Item[Tabs][]; for (int i = 0; i < order.Length; i++) { var k = order[i]; s[i] = Array.FindAll(Progress.Shop, x => x.kind == k); } s[Tabs - 1] = Progress.Prizes; return s; }
        int Pages => (shelf[tab].Length + PerPage - 1) / PerPage; void Flip(int t, int p) { tab = t; page = p; pickAt = 0; Do("tick"); ShowShop(prog); }
        /// Mở thẳng một mục, dùng khi chụp hình kiểm tra.
        public void ShopTo(Item it, Progress p) { prog = p; for (int t = 0; t < Tabs; t++) { int i = Array.IndexOf(shelf[t], it); if (i >= 0) { ShopAt(t, i / PerPage, i % PerPage); return; } } }
        public void ShopAt(int t, int p, int i) { tab = t; page = p; pickAt = i; ShowShop(prog); } public Func<Item, (int, int)> itemColors; public Func<Item, Texture> tryOn;
        void BuildShop()
        {
            var b = PageBox("shop", "Shop"); CoinPill(b, new Vector2(324, 190)); fit = R("fit", b, Mid, new Vector2(-326, -36), new Vector2(256, 372)).gameObject.AddComponent<RawImage>(); fit.raycastTarget = false; Img(Fill("l", fit.transform), "round_line", new Color(1, 1, 1, 0.4f)); string[] n = { "Outfits", "Paddles", "Shoes", "Hats", "Extras", "Moves", "Season" };
            for (int i = 0; i < Tabs; i++) { int k = i; tabBg[i] = Icon(b, n[i], new Vector2(-138.5f + i * 94, 126), new Vector2(89, 46), null, Panel, () => Flip(k, 0), 20).GetComponent<Image>(); }
            for (int i = 0; i < 8; i++)
            {
                int k = i; var c = cells[i] = new Cell(); var r = R("cell" + i, b, Mid, new Vector2(-104 + i % 4 * 165, 36 - i / 4 * 122), new Vector2(156, 114)); Img(r, "round", Panel, true); c.line = Img(Fill("l", r), "round_line", Gold); c.a = Img(R("a", r, Mid, new Vector2(-14, 27), Vector2.one * 42), "disc", Color.white); c.b = Img(R("b", r, Mid, new Vector2(16, 27), Vector2.one * 42), "disc", Color.white); c.name = Tx(r, "", 19, Color.white, Mid, new Vector2(0, -12), new Vector2(150, 26), shadow: false);
                c.coin = Img(R("c", r, Mid, new Vector2(-24, -38), Vector2.one * 20), "coin", Gold); c.price = Tx(r, "", 19, Gold, Mid, new Vector2(12, -38), new Vector2(110, 24), shadow: false); var t = R("t", r, Vector2.one, new Vector2(-8, -8), Vector2.one * 24); Img(t, "check", Gold); c.tick = t.gameObject; r.gameObject.AddComponent<Button>().onClick.AddListener(() => { pickAt = k; Do("tick"); ShowShop(prog); });
            }
            BuildPaddleStats(); var y = R("buy", b, Mid, new Vector2(144, -184), new Vector2(650, 58)); buyBg = Img(y, "round", Gold, true); Tall(fit, 0, 224, 0.74f); for (int i = 0; i < Tabs; i++) Tall(tabBg[i], i < 4 ? (i - 1.5f) * 117 : (i - 5) * 117, i < 4 ? 66 : 24, 1, 110, 37); for (int i = 0; i < 8; i++) Tall(b, "cell" + i, i < 6 ? (i % 3 - 1) * 156 : i == 6 ? -78 : 78, -60 - i / 3 * 110, 0.93f); Tall(y, 0, -380, 1, 440, 58); var pg = Icon(b, "1/2", new Vector2(422, -184), new Vector2(94, 58), null, Teal, () => Flip(tab, (page + 1) % Pages), 24); Tall(pg, 183, -380, 1, 84, 58); pager = pg.gameObject; pagerT = pg.GetComponentInChildren<Text>(); buyT = Tx(y, "", 27, Ink, Mid, Vector2.zero, new Vector2(400, 40), shadow: false); Btn(y, "buy");
        }
        public void ShowShop(Progress p)
        {
            prog = p; Coins(p.coins); for (int i = 0; i < Tabs; i++) tabBg[i].color = i == tab ? Teal : Panel; pager.SetActive(Pages > 1); pagerT.text = (page + 1) + "/" + Pages + "  >"; var bar = buyBg.rectTransform; var fitBox = bar.GetComponentInParent<BoxFit>(true); fitBox.after = tall => { bar.sizeDelta = new Vector2((tall ? 440 : 650) - (Pages > 1 ? 104 : 0), bar.sizeDelta.y); bar.anchoredPosition = new Vector2((tall ? 0 : 144) - (Pages > 1 ? 52 : 0), bar.anchoredPosition.y); }; fitBox.after(fitBox.Up);
            for (int i = 0; i < 8; i++)
            {
                var it = At(i); var c = cells[i]; c.line.transform.parent.gameObject.SetActive(it != null); if (it == null) continue; bool sold = it.price > 0, own = p.owned.Contains(it.Key), on = own && p.wear[(int)it.kind] == it.id; var (x, z) = itemColors(it); c.a.color = View.MeshKit.Hex(x); c.b.color = View.MeshKit.Hex(z); c.name.text = Lang.T(it.name); c.line.enabled = i == pickAt; c.tick.SetActive(on); c.coin.enabled = !own && sold; bool shut = !own && sold && p.Level < Growth.Open(it); c.coin.sprite = Sp(shut ? "lock" : "coin"); c.coin.rectTransform.sizeDelta = Vector2.one * (shut ? 26 : 20); c.coin.rectTransform.anchoredPosition = new Vector2(shut ? -36 : -24, shut ? -36 : -38); c.price.color = shut ? Color.white : Gold; if (shut) { var fade = new Color(1, 1, 1, 0.35f); c.a.color *= fade; c.b.color *= fade; } c.price.text = shut ? string.Format(Lang.T("Lv {0}"), Growth.Open(it)) : own ? Lang.T(on ? (it.kind == Wear.Move ? "In use" : "Wearing") : "Owned") : sold ? it.price.ToString() : Lang.T(it.id > 11 ? "Event prize" : "League prize"); c.price.rectTransform.anchoredPosition = new Vector2(own || !sold ? 0 : 12, -38);
            }
            var s = Chosen; bool has = p.owned.Contains(s.Key), low = p.Level < Growth.Open(s), can = has || s.price > 0 && p.coins >= s.price && !low; buyBg.color = can ? Gold : new Color(1, 1, 1, 0.25f); buyT.color = can ? Ink : Color.white; buyT.text = has ? Lang.T(p.wear[(int)s.kind] == s.id ? "Take off" : "Use") : s.price == 0 ? Lang.T(s.id > 11 ? "Win it in a holiday event" : "Finish in the top two of the league") : low ? string.Format(Lang.T("Reach level {0} to unlock"), Growth.Open(s)) : can ? Lang.T("Buy") + " · " + s.price + " " + Lang.T("coins") : string.Format(Lang.T("Need {0} more coins"), s.price - p.coins); fit.texture = tryOn(s); PaddleStats(s);
        }

        // ---------- Trong bài tập và sau trận ----------
        public void DrillBoard(int score, int left, int combo) { if (nameA != Lang.T("Score")) Names(Lang.T("Score"), Lang.T("Seconds")); shotL.text = Lang.T("Streak"); Score(score, left, -1, 0); Shots(combo); }
        Text prize; public void Prize(string s) => prize.text = s;
        /// Kết quả một chặng: ba dòng đầu là ba mục tiêu.
        public void Goals(Career c, int mask, bool win) { for (int g = 0; g < 3; g++) { statL[g].text = GoalText(c, g); statV[g].text = Lang.T((mask >> g & 1) != 0 ? "Done" : "Missed"); statV[g].color = (mask >> g & 1) != 0 ? Gold : Pale; } bool next = win && c.index < Career.Count - 1; bAgain.SetActive(!next); bStage.SetActive(next); bChange.SetActive(false); bMap.SetActive(true); }
        public void DrillResult(int score, int best, bool fresh) { resTitle.fontSize = 34; resTitle.text = Lang.T(fresh ? "New record!" : "Time!"); resScore.text = score.ToString(); for (int i = 0; i < 4; i++) statL[i].text = statV[i].text = ""; statL[0].text = Lang.T("Best"); statV[0].text = best.ToString(); bAgain.SetActive(true); foreach (var o in new[] { bNext, bNewCup, bChange, bBracket, bStage, bMap }) o.SetActive(false); }
        GameObject bStage, bMap;
    }
}
