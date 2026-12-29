using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Phóng khung w x h vừa khít màn hình, dùng chung một bố cục cho mọi máy.
    public class BoxFit : MonoBehaviour
    {
        public float w, h; Vector2 seen;
        void OnEnable() => seen = Vector2.zero;
        void Update() { var s = ((RectTransform)transform.parent).rect.size; if (s == seen || s.y < 1) return; seen = s; transform.localScale = Vector3.one * Mathf.Min(s.x / w, s.y / h, 2.4f); }
    }

    /// Menu chính, cài đặt, hành trình, tập luyện, nhiệm vụ và cửa hàng.
    public partial class Hud
    {
        static readonly Color Panel = new Color32(16, 58, 98, 245), Teal = new Color32(28, 122, 128, 245), Plum = new Color32(112, 62, 140, 245), Coral = new Color32(196, 84, 62, 245), Ink = new Color32(30, 34, 40, 255), Pale = new Color(1, 1, 1, 0.75f); static readonly Vector2 Mid = Vector2.one * 0.5f;
        readonly Dictionary<string, GameObject> pages = new Dictionary<string, GameObject>(); readonly List<Text> coinT = new List<Text>();

        RectTransform PageBox(string name, string title, string back = "menu")
        {
            var root = Fill(name, transform); pages[name] = root.gameObject; Img(root, null, new Color(0.02f, 0.07f, 0.13f, name == "menu" ? 0.36f : 0.72f), true); var area = Fill("safe", root); area.gameObject.AddComponent<SafeArea>();
            var b = R("box", area, Mid, Vector2.zero, new Vector2(940, 440)); var f = b.gameObject.AddComponent<BoxFit>(); f.w = 960; f.h = 450; if (title == null) return b;
            Icon(b, "Back", new Vector2(-410, 190), new Vector2(110, 44), null, new Color(1, 1, 1, 0.18f), () => onAction?.Invoke(back)); Tx(b, title, 32, Color.white, Mid, new Vector2(0, 190), new Vector2(500, 44), w: true); return b;
        }
        void CoinPill(RectTransform b, Vector2 at) { var c = R("coins", b, Mid, at, new Vector2(124, 40)); Img(c, "round", new Color(0.02f, 0.08f, 0.14f, 0.9f)); Img(R("i", c, Mid, new Vector2(-42, 0), Vector2.one * 26), "coin", Gold); coinT.Add(Tx(c, "", 23, Color.white, Mid, new Vector2(14, 0), new Vector2(80, 30), shadow: false)); }
        public void Coins(int n) { foreach (var t in coinT) t.text = n.ToString(); }
        /// Nút có biểu tượng phía trên chữ, hoặc chỉ chữ khi icon rỗng.
        RectTransform Icon(Transform p, string label, Vector2 at, Vector2 size, string icon, Color bg, Action act, int font = 21)
        {
            var r = R(label, p, Mid, at, size); Img(r, "round", bg, true); bool gold = bg == Gold; var ink = gold ? Ink : Color.white; float up = icon == null ? 0 : -size.y * 0.27f;
            if (icon != null) Img(R("i", r, Mid, new Vector2(0, size.y * 0.13f), Vector2.one * size.y * 0.42f), icon, ink); Tx(r, label, font, ink, Mid, new Vector2(0, up), new Vector2(size.x - 18, 30), shadow: !gold); r.gameObject.AddComponent<Button>().onClick.AddListener(() => act()); return r;
        }
        void Do(string a) => onAction?.Invoke(a);

        // ---------- Menu ----------
        Text goSub; GameObject dot; Text dotT;
        void BuildMenu()
        {
            var b = PageBox("menu", null); menu = pages["menu"]; pages.Remove("menu");
            var lg = R("logo", b, Mid, new Vector2(-235, 122), new Vector2(430, 119)); Img(lg, "logo_wide", Color.white); record = Tx(b, "", 19, Color.white, Mid, new Vector2(-235, 44), new Vector2(440, 28));
            var go = R("career", b, Mid, new Vector2(-235, -22), new Vector2(420, 84)); Img(go, "round", Gold, true); Img(R("i", go, Mid, new Vector2(-168, 0), Vector2.one * 50), "map", Ink); Tx(go, "Journey", 32, Ink, Mid, new Vector2(24, 13), new Vector2(300, 40), shadow: false); goSub = Tx(go, "", 20, new Color32(80, 60, 20, 255), Mid, new Vector2(24, -21), new Vector2(300, 28), shadow: false); Btn(go, "career");
            Icon(b, "Quick match", new Vector2(-342, -122), new Vector2(206, 92), "ball", Teal, () => Do("play")); Icon(b, "Cup", new Vector2(-128, -122), new Vector2(206, 92), "trophy", Teal, () => Do("cup"));
            Icon(b, "Practice", new Vector2(136, 66), new Vector2(200, 116), "target", Panel, () => Do("practice")); Icon(b, "Watch AI", new Vector2(346, 66), new Vector2(200, 116), "people", Plum, () => Do("watch"));
            var t = Icon(b, "Daily tasks", new Vector2(136, -60), new Vector2(200, 116), "gift", Coral, () => Do("tasks")); Icon(b, "Shop", new Vector2(346, -60), new Vector2(200, 116), "bag", Panel, () => Do("shop")); Icon(b, "Settings", new Vector2(241, -146), new Vector2(410, 44), null, new Color(0.02f, 0.08f, 0.14f, 0.8f), () => Do("settings"));
            var d = R("dot", t, Vector2.one, new Vector2(6, 6), Vector2.one * 32); Img(d, "disc", new Color32(230, 50, 50, 255)); dotT = Tx(d, "", 20, Color.white, Mid, Vector2.zero, Vector2.one * 32, shadow: false); dot = d.gameObject;
            CoinPill(b, new Vector2(320, 158));
        }
        public void Home(Progress p, int today) { int n = p.GiftReady(today) ? 1 : 0; for (int i = 0; i < 3; i++) if (p.Ready(i)) n++; dot.SetActive(n > 0); dotT.text = n.ToString(); goSub.text = Lang.T("Stage") + " " + (p.Unlocked + 1) + "/" + Career.Count + "   ·   " + p.StarSum + "/" + Career.Count * 3 + " " + Lang.T("stars"); Coins(p.coins); }

        void BuildSettings()
        {
            var b = PageBox("settings", "Settings"); string[] op = { "Difficulty", "level", "Points to win", "points", "Court", "court", "Time of day", "time", "Auto-run", "auto", "Sound", "sound", "Language", "lang" };
            for (int i = 0; i < 7; i++) Option(b, op[i * 2], op[i * 2 + 1], i < 4 ? -190 : 190, 96 - i % 4 * 58);
        }

        readonly Image[] langBg = new Image[Lang.Codes.Length];
        void BuildLanguage()
        {
            var b = PageBox("language", "Language", "settings"); for (int i = 0; i < Lang.Codes.Length; i++) { int k = i; langBg[i] = Icon(b, Lang.Names[i], new Vector2((i % 3 - 1) * 300, 76 - i / 3 * 96), new Vector2(284, 80), null, Panel, () => Do("lang:" + Lang.Codes[k]), 27).GetComponent<Image>(); }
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
        }
        public static string GoalText(Career c, int g)
        {
            string f = c.goals[g] == Goal.Win ? "Win the match" : c.goals[g] == Goal.Margin ? "Win by {0} or more" : c.goals[g] == Goal.HoldTo ? "Concede at most {0}" : c.goals[g] == Goal.Smashes ? "Hit {0} smashes" : c.goals[g] == Goal.Winners ? "Hit {0} winners" : "A rally of {0} shots"; return string.Format(Lang.T(f), c.need[g]);
        }
        public void ShowCareer(Progress p, int a, int m)
        {
            prog = p; you = a; mate = m; Coins(p.coins); int ch = stageAt / Career.Per; string N(int i) => GameConfig.Roster[i].name; teamT.text = N(a) + " · " + N(m);
            for (int i = 0; i < Career.Chapters; i++) { int s = 0; for (int k = 0; k < Career.Per; k++) s += Career.Stars(p.stars[i * Career.Per + k]); chapT[i].text = Lang.T(View.BeachWorld.Venues[Career.Venues[i]]); chapS[i].text = s + "/15"; chapBg[i].color = i == ch ? Teal : Panel; }
            for (int i = 0; i < Career.Per; i++)
            {
                int id = ch * Career.Per + i; var c = Career.Get(id, a, m); bool open = id <= p.Unlocked; stN[i].text = c.Big ? Lang.T("Big match") : Lang.T("Stage") + " " + (id + 1); stFoe[i].text = N(c.cast[2]) + " · " + N(c.cast[3]); stPt[i].text = c.target + " " + Lang.T("points") + " · " + Lang.T(c.level.ToString()); stG[i].alpha = open ? 1 : 0.55f; stLock[i].SetActive(!open); stLine[i].enabled = id == stageAt; stBg[i].color = c.Big ? Plum : Panel;
                for (int s = 0; s < 3; s++) { stStar[i][s].enabled = open; stStar[i][s].color = s < Career.Stars(p.stars[id]) ? Gold : new Color(1, 1, 1, 0.18f); }
            }
            var cur = Career.Get(stageAt, a, m); for (int g = 0; g < 3; g++) { goalT[g].text = GoalText(cur, g); goalI[g].color = (p.stars[stageAt] >> g & 1) != 0 ? Gold : new Color(1, 1, 1, 0.25f); } playG.alpha = stageAt <= p.Unlocked ? 1 : 0.35f;
        }

        // ---------- Tập luyện ----------
        readonly Text[] bestT = new Text[2];
        void BuildPractice()
        {
            var b = PageBox("practice", "Practice"); string[] n = { "Aim training", "Smash training" }, d = { "Hit the ball into the ring. The closer, the more points.", "Smash the high balls into the ring. Smashes count double." };
            for (int i = 0; i < 2; i++)
            {
                int k = i; var r = R("drill" + i, b, Mid, new Vector2(i == 0 ? -220 : 220, -24), new Vector2(410, 310)); Img(r, "round", i == 0 ? Panel : Plum); Img(R("i", r, Mid, new Vector2(0, 98), Vector2.one * 72), i == 0 ? "target" : "ball", Color.white); Tx(r, n[i], 29, Color.white, Mid, new Vector2(0, 36), new Vector2(390, 40)); var t = Tx(r, d[i], 19, Pale, Mid, new Vector2(0, -8), new Vector2(360, 56), shadow: false); t.horizontalOverflow = HorizontalWrapMode.Wrap; Destroy(t.GetComponent<FitText>()); t.verticalOverflow = VerticalWrapMode.Truncate; t.resizeTextForBestFit = true; t.resizeTextMinSize = 11; t.resizeTextMaxSize = 19;
                bestT[i] = Tx(r, "", 21, Gold, Mid, new Vector2(0, -56), new Vector2(380, 30), shadow: false); Icon(r, "Start", new Vector2(0, -110), new Vector2(240, 60), null, Gold, () => Do("drill" + k), 27);
            }
        }
        public void ShowPractice(Progress p) { for (int i = 0; i < 2; i++) bestT[i].text = Lang.T("Best") + ": " + p.best[i] + " " + Lang.T("points"); }

        // ---------- Nhiệm vụ ngày ----------
        readonly Text[] taskT = new Text[3], taskP = new Text[3], taskB = new Text[3], giftT = new Text[7]; readonly Image[] taskBar = new Image[3], taskBg = new Image[3], giftBg = new Image[7]; Text giftB; Image giftBtn;
        void BuildTasks()
        {
            var b = PageBox("tasks", "Daily tasks"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < 7; i++) { var r = R("gift" + i, b, Mid, new Vector2(-406 + i * 98, 106), new Vector2(92, 84)); giftBg[i] = Img(r, "round", Panel); giftT[i] = Tx(r, "", 17, Pale, Mid, new Vector2(0, 26), new Vector2(90, 24), shadow: false); Img(R("c", r, Mid, new Vector2(-20, -12), Vector2.one * 26), "coin", Gold); Tx(r, Progress.Gift[i].ToString(), 23, Color.white, Mid, new Vector2(16, -12), new Vector2(50, 30), shadow: false); }
            var g = Icon(b, "Get gift", new Vector2(372, 106), new Vector2(164, 84), null, Gold, () => Do("gift"), 24); giftBtn = g.GetComponent<Image>(); giftB = g.GetComponentInChildren<Text>();
            for (int i = 0; i < 3; i++)
            {
                int k = i; var r = R("task" + i, b, Mid, new Vector2(0, 6 - i * 82), new Vector2(908, 74)); Img(r, "round", Panel); taskT[i] = Tx(r, "", 23, Color.white, Mid, new Vector2(-210, 13), new Vector2(440, 32), TextAnchor.MiddleLeft, shadow: false); var bar = R("bar", r, Mid, new Vector2(-210, -18), new Vector2(440, 10)); Img(bar, null, new Color(0, 0, 0, 0.4f)); taskBar[i] = Img(R("v", bar, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 10)), null, Gold); taskP[i] = Tx(r, "", 21, Color.white, Mid, new Vector2(70, 0), new Vector2(90, 30), shadow: false);
                Img(R("c", r, Mid, new Vector2(160, 0), Vector2.one * 28), "coin", Gold); taskB[i] = Tx(r, "", 24, Color.white, Mid, new Vector2(206, 0), new Vector2(60, 30), shadow: false); var c = Icon(r, "Claim", new Vector2(354, 0), new Vector2(164, 52), null, Gold, () => Do("claim" + k), 23); taskBg[i] = c.GetComponent<Image>();
            }
        }
        static readonly string[] TaskText = { "Play {0} matches", "Win {0} matches", "Hit {0} smashes", "Hit {0} winners", "A rally of {0} shots", "Score {0} in practice", "Earn {0} new stars" };
        public void ShowTasks(Progress p, int today)
        {
            Coins(p.coins); bool ready = p.GiftReady(today); int step = p.GiftStep(today); giftBtn.color = ready ? Gold : new Color(1, 1, 1, 0.25f); giftB.text = Lang.T(ready ? "Get gift" : "Come back tomorrow");
            for (int i = 0; i < 7; i++) { giftT[i].text = string.Format(Lang.T("Day {0}"), i + 1); giftBg[i].color = i == step ? Coral : i < step ? Teal : Panel; }
            for (int i = 0; i < 3; i++) { var t = p.TaskAt(i); taskT[i].text = string.Format(Lang.T(TaskText[(int)t.kind]), t.need); taskP[i].text = p.got[i] + "/" + t.need; taskBar[i].rectTransform.sizeDelta = new Vector2(440f * p.got[i] / t.need, 10); taskB[i].text = t.coins.ToString(); taskBg[i].color = p.Ready(i) ? Gold : new Color(1, 1, 1, 0.25f); taskBg[i].GetComponentInChildren<Text>().text = Lang.T(p.paid[i] == 1 ? "Done" : "Claim"); }
        }

        // ---------- Cửa hàng ----------
        class Cell { public Image line, a, b; public Text name, price; public Image coin; public GameObject tick; }
        readonly Cell[] cells = new Cell[8]; readonly Image[] tabBg = new Image[3]; RawImage fit; Text buyT, buyP; Image buyBg, buyCoin; int tab, pickAt; public Item Chosen => Progress.Shop[tab * 8 + pickAt]; public Func<Item, (int, int)> itemColors; public Func<Item, Texture> tryOn;
        void BuildShop()
        {
            var b = PageBox("shop", "Shop"); CoinPill(b, new Vector2(324, 190)); fit = R("fit", b, Mid, new Vector2(-326, -36), new Vector2(256, 372)).gameObject.AddComponent<RawImage>(); fit.raycastTarget = false; Img(Fill("l", fit.transform), "round_line", new Color(1, 1, 1, 0.4f)); string[] n = { "Outfits", "Paddles", "Hats" };
            for (int i = 0; i < 3; i++) { int k = i; tabBg[i] = Icon(b, n[i], new Vector2(-76 + i * 220, 126), new Vector2(210, 46), null, Panel, () => { tab = k; pickAt = 0; Do("tick"); ShowShop(prog); }).GetComponent<Image>(); }
            for (int i = 0; i < 8; i++)
            {
                int k = i; var c = cells[i] = new Cell(); var r = R("cell" + i, b, Mid, new Vector2(-104 + i % 4 * 165, 36 - i / 4 * 122), new Vector2(156, 114)); Img(r, "round", Panel, true); c.line = Img(Fill("l", r), "round_line", Gold); c.a = Img(R("a", r, Mid, new Vector2(-14, 27), Vector2.one * 42), "disc", Color.white); c.b = Img(R("b", r, Mid, new Vector2(16, 27), Vector2.one * 42), "disc", Color.white); c.name = Tx(r, "", 19, Color.white, Mid, new Vector2(0, -12), new Vector2(150, 26), shadow: false);
                c.coin = Img(R("c", r, Mid, new Vector2(-24, -38), Vector2.one * 20), "coin", Gold); c.price = Tx(r, "", 19, Gold, Mid, new Vector2(12, -38), new Vector2(110, 24), shadow: false); var t = R("t", r, Vector2.one, new Vector2(-8, -8), Vector2.one * 24); Img(t, "check", Gold); c.tick = t.gameObject; r.gameObject.AddComponent<Button>().onClick.AddListener(() => { pickAt = k; Do("tick"); ShowShop(prog); });
            }
            var y = R("buy", b, Mid, new Vector2(144, -184), new Vector2(650, 58)); buyBg = Img(y, "round", Gold, true); buyT = Tx(y, "", 27, Ink, Mid, Vector2.zero, new Vector2(400, 40), shadow: false); Btn(y, "buy");
        }
        public void ShowShop(Progress p)
        {
            prog = p; Coins(p.coins); for (int i = 0; i < 3; i++) tabBg[i].color = i == tab ? Teal : Panel;
            for (int i = 0; i < 8; i++)
            {
                var it = Progress.Shop[tab * 8 + i]; var c = cells[i]; bool own = p.owned.Contains(it.Key), on = p.wear[tab] == it.id; var (x, z) = itemColors(it); c.a.color = View.MeshKit.Hex(x); c.b.color = View.MeshKit.Hex(z); c.name.text = Lang.T(it.name); c.line.enabled = i == pickAt; c.tick.SetActive(on); c.coin.enabled = !own; c.price.text = own ? Lang.T(on ? "Wearing" : "Owned") : it.price.ToString(); c.price.rectTransform.anchoredPosition = new Vector2(own ? 0 : 12, -38);
            }
            var s = Chosen; bool has = p.owned.Contains(s.Key), can = has || p.coins >= s.price; buyBg.color = can ? Gold : new Color(1, 1, 1, 0.25f); buyT.color = can ? Ink : Color.white; buyT.text = has ? Lang.T(p.wear[tab] == s.id ? "Take off" : "Use") : can ? Lang.T("Buy") + " · " + s.price + " " + Lang.T("coins") : string.Format(Lang.T("Need {0} more coins"), s.price - p.coins); fit.texture = tryOn(s);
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
