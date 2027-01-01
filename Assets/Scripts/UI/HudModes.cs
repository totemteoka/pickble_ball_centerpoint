using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang mùa giải, thử thách ngày, hai người chơi, đội câu lạc bộ, trang trí sân, và lớp phủ lúc quay chậm.
    public partial class Hud
    {
        static readonly Color Off = new Color(0.55f, 0.58f, 0.62f, 1), Faint = new Color(1, 1, 1, 0.18f), Shade = new Color(0.02f, 0.08f, 0.14f, 0.85f);
        Text Line(Transform p, string s, int size, Color c, float x, float y, float w, TextAnchor a = TextAnchor.MiddleCenter) => Tx(p, s, size, c, Mid, new Vector2(x, y), new Vector2(w, size + 10), a, shadow: false);
        static string VenueText(int v, int t) => Lang.T(View.BeachWorld.Venues[v]) + (v == 1 ? "" : " · " + Lang.T(View.BeachWorld.Times[t]));
        static string GoalOf(Goal g, int need) => GoalText(new Career { goals = new[] { g }, need = new[] { need } }, 0);
        static readonly string[] Divs = { "Bronze league", "Silver league", "Gold league" };

        // ---------- Mùa giải ----------
        readonly Image[] lgBg = new Image[Season.Teams]; readonly Text[][] lgT = new Text[Season.Teams][]; Text lgDiv, lgDays, lgHead, lgFoe, lgNote; readonly RawImage[] lgF = new RawImage[2]; CanvasGroup lgGo; GameObject lgCup;
        void BuildLeague()
        {
            var b = PageBox("league", "League"); CoinPill(b, new Vector2(324, 190)); var t = R("table", b, Mid, new Vector2(-152, -36), new Vector2(606, 346)); Img(t, "round", Shade);
            lgDiv = Line(t, "", 25, Gold, -140, 148, 290, TextAnchor.MiddleLeft); lgDays = Line(t, "", 18, Pale, 140, 148, 290, TextAnchor.MiddleRight);
            for (int i = 0; i < Season.Teams; i++)
            {
                var r = R("row" + i, t, Mid, new Vector2(0, 100 - i * 49), new Vector2(586, 45)); lgBg[i] = Img(r, "round", Panel); lgT[i] = new[] { Line(r, "", 23, Gold, -264, 0, 40), Line(r, "", 23, Color.white, -80, 0, 310, TextAnchor.MiddleLeft), Line(r, "", 23, Color.white, 150, 0, 110), Line(r, "", 21, Pale, 246, 0, 76) };
                if (i < 2) { var up = R("up", r, Mid, new Vector2(92, 0), Vector2.one * 20); Img(up, "up", new Color32(96, 210, 130, 255)); }
            }
            var c = R("next", b, Mid, new Vector2(318, -36), new Vector2(302, 346)); Img(c, "round", Panel); lgHead = Line(c, "", 20, Pale, 0, 142, 280); lgFoe = Line(c, "", 30, Gold, 0, 106, 280); lgF[1] = Face(c, "fb", new Vector2(46, 40), 92, Coral); lgF[0] = Face(c, "fa", new Vector2(-46, 40), 92, Gold);
            var cup = R("cup", c, Mid, new Vector2(0, 60), Vector2.one * 90); Img(cup, "trophy", Gold); lgCup = cup.gameObject;
            var go = Icon(c, "Play match", new Vector2(0, -46), new Vector2(262, 66), null, Gold, () => Do("leagueplay"), 28); lgGo = go.gameObject.AddComponent<CanvasGroup>(); Icon(c, "Change team", new Vector2(0, -104), new Vector2(262, 42), null, Teal, () => Do("leagueteam"), 20);
            lgNote = Tx(c, "", 17, Pale, Mid, new Vector2(0, -148), new Vector2(276, 40), shadow: false); Wrap(lgNote, 17); Tall(t, 0, 176, 0.78f); Tall(c, 0, -186, 1.24f);
        }
        public void ShowLeague(Progress p, int a, int m, int daysLeft)
        {
            var s = p.season; Coins(p.coins); lgDiv.text = Lang.T(Divs[s.div]); lgDays.text = string.Format(Lang.T("{0} days left"), daysLeft); var o = s.Table();
            for (int i = 0; i < Season.Teams; i++) { int t = o[i]; lgT[i][0].text = (i + 1).ToString(); lgT[i][1].text = Lang.T(Season.Clubs[t]); lgT[i][2].text = s.won[t] + " – " + (s.round - s.won[t]); lgT[i][3].text = (s.diff[t] > 0 ? "+" : "") + s.diff[t]; lgBg[i].color = t == 0 ? Teal : Panel; }
            var f = s.Faces(s.Foe, a, m); lgHead.text = s.Over ? Lang.T("Season finished") : string.Format(Lang.T("Round {0}"), s.round + 1) + "/" + Season.Rounds; lgFoe.text = s.Over ? "" : Lang.T(Season.Clubs[s.Foe]); for (int i = 0; i < 2; i++) { lgF[i].texture = FaceOf(f[i]); lgF[i].transform.parent.parent.gameObject.SetActive(!s.Over); }
            lgCup.SetActive(s.Over); lgGo.alpha = s.Over ? 0.35f : 1; lgNote.text = Lang.T(s.Over ? "A new season starts next month." : "Finish in the top two to move up and win the season outfit.");
        }

        // ---------- Thử thách ngày ----------
        readonly RawImage[] dyF = new RawImage[2]; Text dyName, dyA, dyB, dyC, dyPay, dyRun; Text dyGo;
        void BuildDaily()
        {
            var b = PageBox("daily", "Daily challenge"); CoinPill(b, new Vector2(324, 190)); var c = R("card", b, Mid, new Vector2(0, -36), new Vector2(640, 346)); Img(c, "round", Panel); Img(Fill("l", c, 4), "round_line", new Color(1, 1, 1, 0.25f));
            Img(R("i", c, Mid, new Vector2(-226, 72), Vector2.one * 118), "flame", new Color32(255, 140, 50, 255)); dyRun = Line(c, "", 19, Pale, -226, -8, 170); dyName = Tx(c, "", 36, Gold, Mid, new Vector2(80, 128), new Vector2(430, 48), w: true, shadow: false);
            dyA = Line(c, "", 25, Color.white, 80, 82, 430); dyB = Line(c, "", 25, Color.white, 80, 48, 430); dyC = Line(c, "", 25, Color.white, 80, 14, 430); dyF[1] = Face(c, "fb", new Vector2(106, -42), 78, Coral); dyF[0] = Face(c, "fa", new Vector2(50, -42), 78, Gold); Img(R("ci", c, Mid, new Vector2(-262, -54), Vector2.one * 32), "coin", Gold); dyPay = Line(c, "", 32, Gold, -206, -54, 80);
            dyGo = Icon(c, "Play match", new Vector2(0, -122), new Vector2(560, 70), null, Gold, () => Do("dailyplay"), 30).GetComponentInChildren<Text>(); Tall(c, 0, 90, 0.74f);
        }
        public void ShowDaily(Progress p, Daily d, int today)
        {
            Coins(p.coins); dyName.text = Lang.T(d.name); dyA.text = d.a + d.b > 0 ? string.Format(Lang.T("You start at {0}"), d.a + " – " + d.b) : d.target + " " + Lang.T("points"); dyB.text = GoalOf(Goal.Win, 0); dyC.text = d.goal == Goal.Win ? "" : GoalOf(d.goal, d.need);
            for (int i = 0; i < 2; i++) { dyF[i].texture = FaceOf(d.cast[2 + i]); dyF[i].transform.parent.parent.gameObject.SetActive(i == 0 || !d.solo); } bool done = p.DailyDone(today); dyPay.text = "+" + p.DailyPrize(today); int run = p.DailyStreak(today); dyRun.text = run > 0 ? Lang.T("Streak") + ": " + run : ""; dyGo.text = Lang.T(done ? "Done. Play again" : "Play match");
        }

        // ---------- Hai người một máy ----------
        void BuildDuoPage()
        {
            var b = PageBox("duo", "2 players"); string[] n = { "Online", "Face to face", "Same team" }, d = { "One against one with a friend, wherever they are.", "One against one. Hold the phone upright to sit across from each other.", "The two of you against the computer." }, a = { "online", "duovs", "duoteam" }, pic = { "globe", "duel", "duo" }, go = { "Play with a friend", "Play", "Play together" }; Color[] bg = { Panel, Coral, Teal };
            for (int i = 0; i < 3; i++) { int k = i; var c = R("d" + i, b, Mid, new Vector2(i * 308 - 308, -30), new Vector2(296, 330)); Img(c, "round", bg[i]); Img(R("i", c, Mid, new Vector2(0, 92), Vector2.one * 124), pic[i], i == 0 ? Color.white : Gold); Tx(c, n[i], 34, Color.white, Mid, new Vector2(0, 8), new Vector2(270, 44), shadow: false); var t = Tx(c, d[i], 20, Color.white, Mid, new Vector2(0, -52), new Vector2(264, 72), shadow: false); Wrap(t, 20); Icon(c, go[i], new Vector2(0, -122), new Vector2(262, 64), null, Gold, () => Do(a[k]), 26); if (i == 0) Tall(c, 0, 136, 1.3f); else Tall(c, i == 1 ? -116 : 116, -232, 0.76f); }
        }
        public readonly ShotButton[][] duoBtn = { new ShotButton[3], new ShotButton[3] }; readonly RectTransform[] duoRow = new RectTransform[2]; readonly Image[][] duoCh = { new Image[3], new Image[3] }, duoBg = { new Image[3], new Image[3] }; readonly Text[] duoL = new Text[2]; int duoMode; Vector2 duoSeen;
        static readonly Color[] DuoCol = { new Color32(247, 184, 44, 255), new Color32(80, 200, 255, 255) };
        void BuildDuoPad()
        {
            string[] n = { "Drive", "Soft", "Lob" }; for (int k = 0; k < 2; k++)
            {
                var row = duoRow[k] = R("duo" + k, play.transform, Mid, Vector2.zero, new Vector2(300, 100)); duoL[k] = Line(row, "", 20, DuoCol[k], 0, 62, 240);
                for (int i = 0; i < 3; i++)
                {
                    float d = i == 0 ? 96 : 78; var r = R(n[i], row, Mid, new Vector2(i == 0 ? 0 : i == 1 ? -96 : 96, 0), Vector2.one * d); duoBg[k][i] = Img(r, "disc", Glass, true); Img(Fill("r", r), "ring", DuoCol[k]); var ch = Img(Fill("charge", r, -5), "ring_thick", Color.white); ch.type = Image.Type.Filled; ch.fillMethod = Image.FillMethod.Radial360; ch.fillOrigin = 2; ch.fillAmount = 0; duoCh[k][i] = ch;
                    var ic = R("icon", r, Mid, new Vector2(0, 10), Vector2.one * 32); Img(ic, i == 0 ? "ball" : "up", Color.white); if (i == 1) ic.localScale = new Vector3(1, -1, 1); Tx(r, n[i], 17, Color.white, Mid, new Vector2(0, -22), new Vector2(d - 8, 24)); duoBtn[k][i] = r.gameObject.AddComponent<ShotButton>(); duoBtn[k][i].id = i;
                }
                row.gameObject.SetActive(false);
            }
        }
        /// 0 tắt, 1 đấu nhau, 2 cùng đội. Màn dọc đấu nhau thì hàng nút của người thứ hai quay ngược lại phía họ.
        public void Duo(int mode)
        {
            duoMode = mode; duoSeen = Vector2.zero; for (int k = 0; k < 2; k++) { duoRow[k].gameObject.SetActive(mode > 0); duoL[k].text = string.Format(Lang.T("Player {0}"), k + 1); } if (mode == 0) return; stick.gameObject.SetActive(false); hint.gameObject.SetActive(false); foreach (var b in btn) b.gameObject.SetActive(false);
        }
        void DuoTick()
        {
            if (duoMode == 0 || !play.activeInHierarchy) return; var s = ((RectTransform)play.transform).rect.size; if (s == duoSeen || s.y < 1) return; duoSeen = s; bool up = s.y > s.x * 1.1f;
            for (int k = 0; k < 2; k++)
            {
                var r = duoRow[k]; bool top = up && duoMode == 1 && k == 1; float x = k == 0 ? 0 : 1; r.localRotation = Quaternion.Euler(0, 0, top ? 180 : 0); r.localScale = Vector3.one * (up ? duoMode == 1 ? 1.7f : 1.2f : 1);
                r.anchorMin = r.anchorMax = up && duoMode == 1 ? new Vector2(0.5f, k) : new Vector2(x, 0); r.anchoredPosition = up && duoMode == 1 ? new Vector2(0, k == 0 ? 130 : -236) : new Vector2((k == 0 ? 1 : -1) * (up ? 188 : 172), up ? 110 : 78);
            }
        }
        public void DuoCharge(int k, int id, float v, bool smash) { for (int i = 0; i < 3; i++) duoCh[k][i].fillAmount = i == id ? Mathf.Max(0.03f, v) : 0; float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 16); duoBg[k][0].color = smash ? Color.Lerp(new Color(0.95f, 0.40f, 0.08f, 0.85f), new Color(1f, 0.66f, 0.12f, 0.95f), p) : Glass; }

        // ---------- Đội câu lạc bộ ----------
        class Mate { public Image bg, line, btn, coin; public RawImage face; public Text name, rate, cost; public Image[] pip; public CanvasGroup g; }
        readonly Mate[] mates = new Mate[Crew.Size]; Text cwClub, cwWho, cwAt, cwPay, cwNote; CanvasGroup cwPlay, cwWatch;
        void BuildTeam()
        {
            var b = PageBox("team", "Club team", "club"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < Crew.Size; i++)
            {
                int k = i; var m = mates[i] = new Mate(); var r = R("m" + i, b, Mid, new Vector2(-394 + i % 4 * 156, 88 - i / 4 * 122), new Vector2(150, 116)); m.bg = Img(r, "round", Panel, true); m.line = Img(Fill("l", r), "round_line", Gold); m.g = r.gameObject.AddComponent<CanvasGroup>(); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("crewpick:" + k));
                m.face = R("face", r, Mid, new Vector2(-40, 25), new Vector2(58, 52)).gameObject.AddComponent<RawImage>(); m.face.raycastTarget = false; m.name = Line(r, "", 20, Color.white, 31, 39, 76); Img(R("s", r, Mid, new Vector2(12, 14), Vector2.one * 18), "star", Gold); m.rate = Line(r, "", 20, Gold, 42, 14, 44);
                m.pip = new Image[Crew.Max]; for (int s = 0; s < Crew.Max; s++) m.pip[s] = Img(R("p" + s, r, Mid, new Vector2((s - 2) * 17, -12), Vector2.one * 12), "disc", Gold); var bt = R("b", r, Mid, new Vector2(0, -38), new Vector2(136, 31)); m.btn = Img(bt, "round", Gold, true); m.cost = Line(bt, "", 18, Ink, 0, 0, 126); bt.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("crew:" + k)); Tall(r, (i % 3 - 1) * 157, 300 - i / 3 * 119);
            }
            var c = R("away", b, Mid, new Vector2(324, -34), new Vector2(284, 360)); Img(c, "round", Plum); Line(c, "Away match", 20, Pale, 0, 154, 260); cwClub = Line(c, "", 29, Gold, 0, 120, 264); cwWho = Line(c, "", 22, Color.white, 0, 84, 264); cwAt = Line(c, "", 18, Pale, 0, 56, 264); Img(R("c", c, Mid, new Vector2(-34, 20), Vector2.one * 28), "coin", Gold); cwPay = Line(c, "", 27, Gold, 16, 20, 80);
            cwPlay = Icon(c, "Play match", new Vector2(0, -36), new Vector2(250, 60), null, Gold, () => Do("crewplay"), 26).gameObject.AddComponent<CanvasGroup>(); cwWatch = Icon(c, "Watch them play", new Vector2(0, -98), new Vector2(250, 48), null, Faint, () => Do("crewwatch"), 20).gameObject.AddComponent<CanvasGroup>(); cwNote = Tx(c, "", 16, Pale, Mid, new Vector2(0, -150), new Vector2(262, 44), shadow: false); Wrap(cwNote, 16); Tall(c, 0, -290, 0.98f);
        }
        public void ShowTeam(Progress p, Texture[] faces)
        {
            var w = p.crew; Coins(p.coins); int served = p.total[(int)Pickle.Stat.Served]; for (int i = 0; i < Crew.Size; i++)
            {
                var m = mates[i]; bool on = w.In(i), open = on || served >= Crew.Needs(i); int c = w.Cost(i); var g = w.Of(i); m.face.texture = faces[i]; m.name.text = Lang.T(g.name); m.rate.text = ((g.speed + g.power + g.control) / 3f).ToString("0.0"); m.bg.color = on ? Teal : Panel; m.line.enabled = w.Starts(i); m.g.alpha = open ? 1 : 0.62f;
                for (int s = 0; s < Crew.Max; s++) m.pip[s].color = s < w.lv[i] - 1 ? Gold : Faint; m.cost.text = !open ? string.Format(Lang.T("{0} guests"), served + "/" + Crew.Needs(i)) : c == 0 ? Lang.T("Full") : Lang.T(on ? "Train" : "Invite") + "  " + c; bool can = open && c > 0 && p.coins >= c; m.btn.color = c == 0 ? Teal : can ? Gold : open ? Off : Faint; m.cost.color = open && c > 0 ? Ink : Color.white;
            }
            var f = w.Foes; cwClub.text = Lang.T(Season.Clubs[w.FoeClub]); cwWho.text = Lang.T(Crew.Guests[f[0]].name) + " · " + Lang.T(Crew.Guests[f[1]].name); cwAt.text = VenueText(w.Venue, 0) + " · " + w.Target + " " + Lang.T("points"); cwPay.text = "+" + w.Prize(true); cwPlay.alpha = cwWatch.alpha = w.Ready ? 1 : 0.35f; cwNote.text = Lang.T(w.Ready ? "Tap a teammate to put them in the starting pair." : "Invite two guests to start your team.");
        }

        // ---------- Trang trí sân ----------
        readonly Image[][] dcA = new Image[Decor.Kinds][], dcB = new Image[Decor.Kinds][], dcL = new Image[Decor.Kinds][]; readonly GameObject[][] dcLock = new GameObject[Decor.Kinds][]; GameObject decorBox, dcTab; Text dcBuy, dcTabT; Image dcBtn; public bool Decorating => decorBox.activeSelf; public int tryKind = -1, tryStyle;
        void BuildDecor(RectTransform b)
        {
            var tm = Icon(b, "Club team", new Vector2(-410, 134), new Vector2(110, 50), null, Plum, () => Do("team"), 19); var dt = Icon(b, "Decorate", new Vector2(-410, 76), new Vector2(110, 50), null, Coral, () => Do("decor"), 19); dcTabT = dt.GetComponentInChildren<Text>(); Tall(tm, -170, 344); Tall(dt, 170, 344);
            var box = R("decor", b, Mid, new Vector2(288, -28), new Vector2(360, 372)); Img(box, "round", new Color32(12, 44, 76, 255), true); decorBox = box.gameObject; Tall(box, 0, -318, 0.80f, 590, 322);
            for (int k = 0; k < Decor.Kinds; k++)
            {
                var t = Line(box, Decor.Names[k], 18, Pale, -80, 168 - k * 77, 170, TextAnchor.MiddleLeft); Tall(t, -195, 118 - k * 58); dcA[k] = new Image[Decor.Styles]; dcB[k] = new Image[Decor.Styles]; dcL[k] = new Image[Decor.Styles]; dcLock[k] = new GameObject[Decor.Styles];
                for (int s = 0; s < Decor.Styles; s++)
                {
                    int kk = k, ss = s; var r = R("c" + k + s, box, Mid, new Vector2((s - 2) * 68, 134 - k * 77), new Vector2(62, 44)); var (x, y) = Decor.Paint[k][s]; dcA[k][s] = Img(r, "round", View.MeshKit.Hex(x), true); Img(R("in", r, Mid, Vector2.zero, new Vector2(34, 20)), "round", View.MeshKit.Hex(y)); dcL[k][s] = Img(Fill("l", r, -4), "round_line", Gold); var l = R("lock", r, Mid, Vector2.zero, Vector2.one * 22); Img(l, "lock", Color.white); dcLock[k][s] = l.gameObject;
                    r.gameObject.AddComponent<Button>().onClick.AddListener(() => { tryKind = kk; tryStyle = ss; Do("decortry"); }); Tall(r, -60 + s * 76, 118 - k * 58);
                }
            }
            var bt = R("buy", box, Mid, new Vector2(0, -162), new Vector2(336, 38)); dcBtn = Img(bt, "round", Gold, true); dcBuy = Line(bt, "", 21, Ink, 0, 0, 320); bt.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("decorbuy")); Tall(bt, 0, -122, 1, 540, 44); decorBox.SetActive(false);
        }
        public void ShowDecor(Progress p, bool on)
        {
            TownOff(); decorBox.SetActive(on); if (on) brandBox.SetActive(false); dcTabT.text = Lang.T(on ? "Upgrades" : "Decorate"); if (!on) { tryKind = -1; return; } Coins(p.coins); for (int k = 0; k < Decor.Kinds; k++) for (int s = 0; s < Decor.Styles; s++) { dcL[k][s].enabled = s == (k == tryKind ? tryStyle : p.decor[k]); dcLock[k][s].SetActive(!p.Has(k, s)); }
            bool want = tryKind >= 0 && !p.Has(tryKind, tryStyle); int c = want ? Decor.Cost(tryStyle) : 0; bool can = want && p.coins >= c; dcBtn.color = can ? Gold : Faint; dcBuy.color = can ? Ink : Color.white; dcBuy.text = !want ? Lang.T("Pick a style to try it") : can ? Lang.T("Buy") + " · " + c + " " + Lang.T("coins") : string.Format(Lang.T("Need {0} more coins"), c - p.coins);
        }

        // ---------- Quay chậm ----------
        GameObject replay; Image replayDot; CanvasGroup playG2;
        void BuildReplay()
        {
            var r = Fill("Replay", transform); replay = r.gameObject; Img(r, null, new Color(0, 0, 0, 0), true); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("skip")); for (int i = 0; i < 2; i++) { var q = R("bar", r, new Vector2(0.5f, i), Vector2.zero, Vector2.zero); q.anchorMin = new Vector2(0, i); q.anchorMax = new Vector2(1, i); q.sizeDelta = new Vector2(0, 66); Img(q, null, new Color(0, 0, 0, 0.86f)); }
            replayDot = Img(R("dot", r, new Vector2(0.5f, 1), new Vector2(-86, -23), Vector2.one * 20), "disc", new Color32(232, 48, 48, 255)); Tx(r, "REPLAY", 30, Color.white, new Vector2(0.5f, 1), new Vector2(16, -10), new Vector2(170, 46), w: true, shadow: false); Tx(r, "Tap to skip", 19, Pale, new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(300, 30), shadow: false); replay.SetActive(false); playG2 = play.AddComponent<CanvasGroup>();
        }
        public void Replay(bool on) { replay.SetActive(on); playG2.alpha = on ? 0 : 1; }
        void ReplayTick() { if (replay.activeSelf) replayDot.canvasRenderer.SetAlpha(Mathf.Repeat(Time.unscaledTime, 0.9f) < 0.55f ? 1 : 0.15f); }

        // ---------- Sau trận của các chế độ mới ----------
        GameObject bOne, bTwo; Text bOneT, bTwoT; string actOne, actTwo;
        void BuildAfter(RectTransform c, Vector2 big1, Vector2 sz, Vector2 two, Vector2 s2)
        {
            RectTransform P(Vector2 at, Vector2 size, bool main, System.Action act, out Text t) { var r = R("x", c, Mid, at, size); Img(r, "round", main ? Gold : Teal, true); t = Tx(r, "", main ? 30 : 23, main ? Ink : Color.white, Mid, Vector2.zero, size, shadow: !main); r.gameObject.AddComponent<Button>().onClick.AddListener(() => act()); return r; }
            bOne = P(big1, sz, true, () => Do(actOne), out bOneT).gameObject; bOne.AddComponent<CanvasGroup>(); bTwo = P(two, s2, false, () => Do(actTwo), out bTwoT).gameObject;
        }
        /// Thay hai nút dưới bảng kết quả; nhãn rỗng thì ẩn.
        public void After(string title, string one, string act1, string two = null, string act2 = null)
        {
            foreach (var o in new[] { bAgain, bNext, bNewCup, bChange, bBracket, bStage, bMap, bLesson, bRedo, bLessons }) o.SetActive(false); if (title != null) { resTitle.text = title; resTitle.fontSize = title.Length > 14 ? 30 : 42; }
            bOne.SetActive(true); bOne.GetComponent<CanvasGroup>().alpha = 1; bOneT.text = Lang.T(one); actOne = act1; bTwo.SetActive(two != null); if (two != null) { bTwoT.text = Lang.T(two); actTwo = act2; }
        }
        /// Hai dòng đầu của bảng kết quả là hai điều kiện của thử thách.
        public void DailyGoals(Daily d, int mask) { for (int g = 0; g < 2; g++) { bool show = g == 0 || d.goal != Goal.Win, ok = (mask >> g & 1) != 0; statL[g].text = show ? GoalOf(g == 0 ? Goal.Win : d.goal, d.need) : ""; statV[g].text = show ? Lang.T(ok ? "Done" : "Missed") : ""; statV[g].color = ok ? Gold : Pale; } }
        public void Stat2(string l, string v) { statL[0].text = l; statV[0].text = v; statV[0].color = Gold; }
    }
}
