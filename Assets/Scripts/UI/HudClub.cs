using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Màn quản lý sân: khu sân 3D chạy phía sau, bên cạnh là sáu hạng mục nâng cấp; xu bay lên khi khách trả tiền.
    public partial class Hud
    {
        /// Bắt kéo và chạm trên khoảng trống để dời khung nhìn, nhặt xu.
        class ClubTouch : MonoBehaviour, IDragHandler, IPointerClickHandler
        {
            public Vector2 drag, tap; public bool tapped; public void OnDrag(PointerEventData e) => drag += new Vector2(e.delta.x / Screen.width, e.delta.y / Screen.height);
            public void OnPointerClick(PointerEventData e) { if (e.dragging) return; tapped = true; tap = new Vector2(e.position.x / Screen.width, e.position.y / Screen.height); }
        }
        class PopUp { public RectTransform r; public Text t; public Image i; public float age = 9; public Vector2 at; }
        ClubTouch clubTouch; RectTransform clubFrame, clubBell, popLayer; readonly PopUp[] pops = new PopUp[14]; int popN; Image clubStar, clubDayBar, bellIcon; readonly Vector3[] four = new Vector3[4];
        readonly Image[][] upPip = new Image[6][]; readonly Text[] upCost = new Text[6]; readonly Image[] upBtn = new Image[6]; Text clubRate, clubPrice, clubPace, clubClock, evT, evA, evB, awayT, awayN; GameObject evBox, awayBox;
        static readonly string[] Prices = { "Low", "Fair", "High" }, ClubTabs = { "Upgrades", "Staff", "Areas", "Goals" };
        public int clubTab; readonly Image[] ctBtn = new Image[4]; readonly GameObject[] ctDot = new GameObject[4], upRow = new GameObject[6]; readonly Text[] upName = new Text[6], upWhat = new Text[6]; RectTransform clubVip;
        void BuildClub()
        {
            var b = PageBox("club", "My club"); var root = pages["club"].transform; clubTouch = root.gameObject.AddComponent<ClubTouch>(); CoinPill(b, new Vector2(324, 190)); clubFrame = R("frame", b, Mid, new Vector2(-194, 4), new Vector2(552, 330)); Tall(clubFrame, 0, 152, 1, 480, 468);
            for (int i = 0; i < 4; i++) { int k = i; var t = Icon(b, ClubTabs[i], new Vector2(288 + (i - 1.5f) * 91, 146), new Vector2(87, 36), null, Panel, () => Do("clubtab:" + k), 18); ctBtn[i] = t.GetComponent<Image>(); var dt = R("dot", t, new Vector2(1, 1), new Vector2(-6, -5), Vector2.one * 14, new Vector2(0.5f, 0.5f)); Img(dt, "disc", Coral); ctDot[i] = dt.gameObject; Tall(t, (i - 1.5f) * 118, -163, 1, 112, 38); }
            popLayer = Fill("pops", root); popLayer.SetAsFirstSibling(); for (int i = 0; i < pops.Length; i++) { var q = pops[i] = new PopUp(); q.r = R("pop" + i, popLayer, Mid, Vector2.zero, new Vector2(90, 40)); q.i = Img(R("i", q.r, Mid, new Vector2(-24, 0), Vector2.one * 28), "coin", Gold); q.t = Tx(q.r, "", 30, Gold, Mid, new Vector2(16, 0), new Vector2(70, 38)); q.r.gameObject.SetActive(false); }
            clubBell = R("bell", popLayer, Mid, Vector2.zero, Vector2.one * 56, new Vector2(0.5f, 0)); Img(clubBell, "disc", Coral, true); bellIcon = Img(R("i", clubBell, Mid, Vector2.zero, Vector2.one * 31), "trophy", Color.white); Tx(clubBell, "!", 40, Color.white, Mid, new Vector2(0, 1), Vector2.one * 60, w: true, shadow: false); clubBell.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("clubevent")); clubBell.gameObject.SetActive(false);
            clubVip = R("vip", popLayer, Mid, Vector2.zero, Vector2.one * 58, new Vector2(0.5f, 0)); Img(clubVip, "disc", Gold, true); Img(R("i", clubVip, Mid, Vector2.zero, Vector2.one * 36), "star", Color.white); clubVip.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("clubvip")); clubVip.gameObject.SetActive(false);
            var cl = R("clock", b, Mid, new Vector2(-194, 152), new Vector2(210, 34)); Img(cl, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f)); clubClock = Tx(cl, "", 20, Color.white, Mid, new Vector2(0, 2), new Vector2(196, 28), shadow: false); var bar = R("bar", cl, Mid, new Vector2(0, -13), new Vector2(180, 4)); Img(bar, null, new Color(1, 1, 1, 0.2f)); clubDayBar = Img(R("v", bar, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 4)), null, Gold); Tall(cl, 0, 346, 1.15f);
            RectTransform Info(string n, float x, float tx, Color c, out Text v) { var r = R(n, b, Mid, new Vector2(x, -186), new Vector2(178, 60)); Img(r, "round", c, true); Tx(r, n, 17, Pale, Mid, new Vector2(0, 13), new Vector2(164, 24), shadow: false); v = Tx(r, "", 24, Color.white, Mid, new Vector2(0, -12), new Vector2(150, 30), shadow: false); Tall(r, tx, -113, 0.86f); return r; }
            var dark = new Color(0.02f, 0.08f, 0.14f, 0.85f); var pr = Info("Ticket price", -378, -156, Panel, out clubPrice); clubPrice.color = Gold; pr.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("clubprice")); var ra = Info("Guest rating", -194, 0, dark, out clubRate); clubRate.rectTransform.anchoredPosition = new Vector2(14, -12); clubStar = Img(R("s", ra, Mid, new Vector2(-32, -12), Vector2.one * 22), "star", Gold); Info("Coins per minute", -10, 156, dark, out clubPace);
            for (int i = 0; i < 6; i++)
            {
                int k = i; var r = R("up" + i, b, Mid, new Vector2(288, 99 - i * 55.5f), new Vector2(360, 51)); upRow[i] = r.gameObject; Img(r, "round", Panel, true); var nt = upName[i] = Tx(r, "", 21, Color.white, Mid, new Vector2(-104, 12), new Vector2(136, 26), shadow: false); var wt = upWhat[i] = Tx(r, "", 15, Pale, Mid, new Vector2(-62, -13), new Vector2(222, 20), shadow: false); nt.alignment = wt.alignment = TextAnchor.MiddleLeft;
                int m = 6; upPip[i] = new Image[m]; for (int s = 0; s < m; s++) upPip[i][s] = Img(R("p" + s, r, Mid, new Vector2(-20 + s * 14, 12), Vector2.one * 11), "disc", Gold);
                var bt = R("b", r, Mid, new Vector2(120, 0), new Vector2(104, 41)); upBtn[i] = Img(bt, "round", Gold, true); upCost[i] = Tx(bt, "", 20, Ink, Mid, Vector2.zero, new Vector2(92, 32), shadow: false); bt.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("up:" + k));
                Tall(r, i % 2 == 0 ? -119 : 119, -232 - i / 2 * 86, 1, 232, 78); Tall(nt, -46, 22, 0.95f); Tall(wt, -2, -23, 0.98f); Tall(bt, 72, 13, 0.76f); for (int s = 0; s < m; s++) Tall(upPip[i][s], -100 + s * 15, 0);
            }
            RectTransform Pop(string n, float h, out GameObject o) { var v = Fill(n, b); v.offsetMin = Vector2.one * -900; v.offsetMax = Vector2.one * 900; Img(v, null, new Color(0, 0.02f, 0.05f, 0.45f), true); var c = R("c", v, Mid, Vector2.zero, new Vector2(450, h)); Img(c, "round", new Color32(16, 58, 98, 255), true); Img(Fill("l", c, 5), "round_line", new Color(1, 1, 1, 0.45f)); o = v.gameObject; o.SetActive(false); return c; }
            var e = Pop("event", 250, out evBox); evT = Tx(e, "", 27, Color.white, Mid, new Vector2(0, 70), new Vector2(400, 74), shadow: false); Wrap(evT, 27); evA = Tx(Icon(e, "", new Vector2(0, -12), new Vector2(390, 60), null, Teal, () => Do("cluba")), "", 24, Color.white, Mid, Vector2.zero, new Vector2(366, 36), shadow: false); evB = Tx(Icon(e, " ", new Vector2(0, -80), new Vector2(390, 60), null, Plum, () => Do("clubb")), "", 24, Color.white, Mid, Vector2.zero, new Vector2(366, 36), shadow: false);
            var a = Pop("away", 250, out awayBox); awayT = Tx(a, "", 28, Color.white, Mid, new Vector2(0, 82), new Vector2(410, 40), shadow: false); Img(R("i", a, Mid, new Vector2(-70, 14), Vector2.one * 56), "coin", Gold); awayN = Tx(a, "", 48, Gold, Mid, new Vector2(36, 14), new Vector2(170, 60), shadow: false); Icon(a, "Claim", new Vector2(0, -76), new Vector2(300, 62), null, Gold, () => awayBox.SetActive(false), 27);
            BuildBrand(b); BuildDecor(b); BuildTown(b); evBox.transform.SetAsLastSibling(); awayBox.transform.SetAsLastSibling();
        }
        public void ShowClub(Progress p)
        {
            var club = p.club; clubTitle.text = club.name == "" ? Lang.T("My club") : club.name; clubLogo.Set(club.logo); Coins(p.coins); clubPrice.text = Lang.T(Prices[club.price]); var grey = new Color(0.55f, 0.58f, 0.62f, 1); int t = clubTab;
            for (int i = 0; i < 4; i++) { ctBtn[i].color = i == t ? Teal : Panel; ctDot[i].SetActive(i != t && club.Hot(i, p)); }
            for (int i = 0; i < 6; i++)
            {
                var x = t == 1 && i < Club.Staff.Length ? Club.Staff[i] : t == 2 && i < Club.Areas.Length ? Club.Areas[i] : null; bool vip = t == 2 && i == 3, lot = t == 2 && i == 4, wide = t == 0 && i == 0 && club.land > 0, shut = x != null && p.Level < x.level || vip && p.Level < Club.VipLevel || lot && club.land < Club.Lots && p.Level < club.NextLot; upRow[i].SetActive(t == 0 || t == 3 || x != null || vip || lot); if (!upRow[i].activeSelf) continue;
                int at = t == 0 ? club.lv[i] : t == 3 ? club.goal[i] : vip ? 0 : lot ? club.land : t == 1 ? club.staff[i] : club.area[i], top = wide ? 0 : t == 0 ? club.Max(i) : t == 3 ? Club.Steps : vip ? 0 : lot ? Club.Lots : Club.Top, c = t == 0 ? club.Cost(i) : t == 3 ? club.Reward(i) : vip ? 0 : lot ? club.LandCost : t == 1 ? club.StaffCost(i) : club.AreaCost(i);
                upName[i].text = Lang.T(t == 0 ? Club.Places[i].name : t == 3 ? Club.Aims[i] : vip ? "VIP guests" : lot ? "More land" : x.name) + (wide ? "  " + at + " / " + club.Max(0) : ""); upWhat[i].text = t == 3 ? Mathf.Min(club.Now(i, p), club.Aim(i)) + " / " + club.Aim(i) : Lang.T(t == 0 && i == 0 && club.lv[0] >= club.Max(0) && club.land < Club.Lots ? "Buy land to build more" : lot ? "Space for 2 more courts" : t == 0 ? Club.Places[i].what : vip ? "Tap the star to greet them" : x.what);
                bool full = c == 0, can = t == 3 ? club.Ready(i, p) : p.coins >= c; upCost[i].text = shut ? string.Format(Lang.T("Level {0}"), vip ? Club.VipLevel : lot ? club.NextLot : x.level) : vip ? "+" + club.VipTip : full ? Lang.T("Full") : t == 3 ? "+" + c : c.ToString(); upBtn[i].color = shut ? new Color(0, 0, 0, 0.35f) : full ? Teal : can ? Gold : grey; upCost[i].color = shut || full ? Color.white : Ink; upBtn[i].GetComponent<Button>().interactable = !shut && !vip;
                for (int s = 0; s < upPip[i].Length; s++) { upPip[i][s].gameObject.SetActive(s < top); upPip[i][s].color = s < at ? Gold : new Color(1, 1, 1, 0.18f); }
            }
        }
        static string Tag(Club.Choice c, float k) => Lang.T(c.text) + (c.coins != 0 ? "   " + (c.coins > 0 ? "+" : "–") + Mathf.RoundToInt(Mathf.Abs(c.coins) * k) : "");
        public void ClubShut() { evBox.SetActive(false); awayBox.SetActive(false); }
        public void ClubAsk(Club.Event e, float k) { evT.text = Lang.T(e.text); evA.text = Tag(e.a, k); evB.text = Tag(e.b, k); evBox.SetActive(true); }
        public void ClubBox(string title, int n) { awayT.text = Lang.T(title); awayN.text = "+" + n; awayBox.SetActive(true); }
        /// Cập nhật đồng hồ, đánh giá, chuông báo chuyện phát sinh.
        public void ClubNow(Club c, ClubLife life, Vector3 bell)
        {
            clubClock.text = string.Format(Lang.T("Day {0}"), c.day) + "  ·  " + (int)life.hour + ":" + (int)(life.hour * 6) % 6 + "0"; bool fun = life.fun >= 0; if (fun) clubClock.text = Lang.T(Club.Funs[life.fun].name) + "  ·  " + Mathf.CeilToInt(life.funLeft) + "s"; clubDayBar.color = fun ? Rose : Gold; clubDayBar.rectTransform.sizeDelta = new Vector2(180 * (fun ? life.funLeft / Club.FunTime : Mathf.InverseLerp(8, 24, life.hour)), 4); clubRate.text = (c.rating / 20f).ToString("0.0"); clubPace.text = c.Rate.ToString("0.0");
            bool on = bell.z > 0; clubBell.gameObject.SetActive(on); if (!on) return; bool cup = life.pending == Club.Cup; bellIcon.gameObject.SetActive(cup); clubBell.Find("!")?.gameObject.SetActive(!cup); Place(clubBell, new Vector2(Mathf.Clamp(bell.x, 0.08f, 0.92f), bell.y)); float s = PopScale * (1 + 0.09f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4))); clubBell.localScale = Vector3.one * s; clubBell.localRotation = Quaternion.Euler(0, 0, 7 * Mathf.Sin(Time.unscaledTime * 9));
        }
        /// Ngôi sao trên đầu khách VIP đang đợi: chạm để ra đón.
        public void ClubVip(Vector3 at) { bool on = at.z > 0; clubVip.gameObject.SetActive(on); if (!on) return; Place(clubVip, new Vector2(Mathf.Clamp(at.x, 0.06f, 0.94f), at.y)); clubVip.localScale = Vector3.one * PopScale * (1 + 0.08f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5))); }
        float PopScale => Mathf.Min(popLayer.rect.width, popLayer.rect.height) / 868f * 1.25f;
        static void Place(RectTransform r, Vector2 view) { r.anchorMin = r.anchorMax = view; r.anchoredPosition = Vector2.zero; }
        /// Xu bay lên; n = 0 là khách bỏ về vì phải chờ lâu.
        public void ClubPop(Vector3 view, int n, bool big = false)
        {
            if (big && n == 0) return; var q = pops[popN++ % pops.Length]; q.age = 0; q.at = view; q.t.text = n == 0 ? "–" : (n > 0 ? "+" : "–") + Mathf.Abs(n); q.i.sprite = Sp(Pic(n == 0 ? "star" : "coin")); var c = n > 0 ? Gold : new Color(1f, 0.45f, 0.38f); q.t.color = q.i.color = c; q.r.localScale = Vector3.one * PopScale * (big ? 1.35f : 1); q.r.gameObject.SetActive(true);
        }
        void ClubTick()
        {
            if (!pages.TryGetValue("club", out var g) || !g.activeSelf) return; foreach (var q in pops) { if (q.age > 1.2f) continue; q.age += Time.unscaledDeltaTime; if (q.age > 1.2f) { q.r.gameObject.SetActive(false); continue; } Place(q.r, q.at + Vector2.up * 0.09f * (1 - Mathf.Pow(1 - q.age / 1.2f, 2))); float a = Mathf.Clamp01((1.2f - q.age) * 3); q.t.canvasRenderer.SetAlpha(a); q.i.canvasRenderer.SetAlpha(a); }
        }
        /// Phần màn hình dành cho khu sân, tính theo tỉ lệ 0..1.
        public Rect ClubFrame() { clubFrame.GetWorldCorners(four); var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera; Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, four[0]), b = RectTransformUtility.WorldToScreenPoint(cam, four[2]); return new Rect(a.x / Screen.width, a.y / Screen.height, (b.x - a.x) / Screen.width, (b.y - a.y) / Screen.height); }
        public Vector2 ClubDrag() { var d = clubTouch.drag; clubTouch.drag = Vector2.zero; return d; }
        public bool ClubTap(out Vector2 at) { at = clubTouch.tap; bool t = clubTouch.tapped; clubTouch.tapped = false; return t; }

        // ---------- Nâng cấp bản thân ----------
        readonly Image[][] selfPip = new Image[4][]; readonly Text[] selfCost = new Text[4]; readonly Image[] selfBtn = new Image[4];
        Text selfNote; readonly Image[] ptBtn = new Image[4]; readonly Text[] ptT = new Text[4];
        void BuildSelf()
        {
            var b = PageBox("self", "My player"); CoinPill(b, new Vector2(324, 190)); HubTabs(b, 2); string[] ic = { "up", "ball", "target", "paddle" };
            selfNote = Tx(b, "", 20, Gold, Mid, new Vector2(0, 86), new Vector2(900, 30), shadow: false); Wrap(selfNote, 20); Tall(selfNote, 0, 284, 1, 440, 46);
            RectTransform B(RectTransform r, float y, float h, string act, out Image i, out Text t) { var q = R("b", r, Mid, new Vector2(0, y), new Vector2(204, h)); i = Img(q, "round", Gold, true); t = Tx(q, "", 22, Ink, Mid, Vector2.zero, new Vector2(188, 34), shadow: false); q.gameObject.AddComponent<Button>().onClick.AddListener(() => Do(act)); return q; }
            for (int i = 0; i < 4; i++)
            {
                var r = R("k" + i, b, Mid, new Vector2(i * 235 - 352.5f, -76), new Vector2(226, 280)); Img(r, "round", i % 2 == 0 ? Panel : Teal); Img(R("i", r, Mid, new Vector2(0, 104), Vector2.one * 58), ic[i], Gold); Tx(r, Training.Kinds[i].name, 26, Color.white, Mid, new Vector2(0, 54), new Vector2(206, 36), shadow: false); Tx(r, Training.Kinds[i].what, 19, Pale, Mid, new Vector2(0, 26), new Vector2(206, 28), shadow: false);
                selfPip[i] = new Image[Training.Max]; for (int s = 0; s < Training.Max; s++) selfPip[i][s] = Img(R("p" + s, r, Mid, new Vector2((s - 2) * 32, -6), Vector2.one * 22), "disc", Gold); B(r, -52, 50, "train:" + i, out selfBtn[i], out selfCost[i]); B(r, -108, 50, "point:" + i, out ptBtn[i], out ptT[i]); Tall(r, i % 2 == 0 ? -117 : 117, i < 2 ? 118 : -174);
            }
        }
        public void ShowSelf(Progress p)
        {
            Coins(p.coins); Levels(p); int left = p.Points; selfNote.text = left > 0 ? string.Format(Lang.T("Skill points to use: {0}"), left) : Lang.T("Play and train as your own character to level up and get points.");
            for (int i = 0; i < 4; i++)
            {
                int c = Training.Cost(p.self[i]); selfCost[i].text = c == 0 ? Lang.T("Full") : c + " " + Lang.T("coins"); selfBtn[i].color = c == 0 ? new Color(0, 0, 0, 0.25f) : p.coins >= c ? Gold : new Color(0.55f, 0.58f, 0.62f, 1); selfCost[i].color = c == 0 ? Color.white : Ink; for (int s = 0; s < Training.Max; s++) selfPip[i][s].color = s < p.self[i] ? Gold : new Color(1, 1, 1, 0.2f);
                bool can = left > 0 && p.up[i] < Growth.StatMax; ptBtn[i].color = can ? Gold : new Color(0, 0, 0, 0.25f); ptT[i].color = can ? Ink : Color.white; ptT[i].text = Lang.T("Points") + " " + p.up[i] + "/" + Growth.StatMax + (can ? "   +1" : "");
            }
        }
    }
}
