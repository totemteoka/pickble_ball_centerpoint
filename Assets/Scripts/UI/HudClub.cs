using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang quản lý sân: sơ đồ sáu sân có khách chạy, sáu hạng mục nâng cấp, một ngày kéo dài vài giây.
    public partial class Hud
    {
        readonly Image[] tileBg = new Image[6]; readonly GameObject[] tileLock = new GameObject[6]; readonly RectTransform[][] tileP = new RectTransform[6][]; readonly Image[][] upPip = new Image[6][]; readonly Text[] upCost = new Text[6]; readonly Image[] upBtn = new Image[6];
        Text clubRate, clubPrice, clubGo, clubLeft, clubClock, evT, evA, evB, endT; readonly Text[] endL = new Text[4], endV = new Text[4]; Image clubGoI, clubSky; GameObject evBox, endBox; Club club; float dayT = -1; bool dayWait; public bool ClubBusy => dayT >= 0;
        static readonly string[] Prices = { "Low", "Fair", "High" }; static readonly Color[] Shirts = { new Color32(240, 200, 60, 255), new Color32(235, 95, 80, 255), new Color32(110, 200, 235, 255), new Color32(245, 245, 245, 255) };
        void BuildClub()
        {
            var b = PageBox("club", "My club"); CoinPill(b, new Vector2(324, 190)); var map = R("map", b, Mid, new Vector2(-186, 46), new Vector2(552, 232)); clubSky = Img(map, "round", new Color32(58, 120, 84, 255)); Tall(map, 0, 226, 0.84f);
            for (int i = 0; i < 6; i++)
            {
                var r = R("t" + i, map, Mid, new Vector2((i % 3 - 1) * 180, 54 - i / 3 * 108), new Vector2(168, 98)); tileBg[i] = Img(r, "round", Teal); var f = R("f", r, Mid, Vector2.zero, new Vector2(146, 74)); Img(f, null, new Color32(36, 92, 160, 255));
                void Line(float x, float y, float w, float h, Color c) => Img(R("l", f, Mid, new Vector2(x, y), new Vector2(w, h)), null, c); var W = new Color(1, 1, 1, 0.85f); Line(0, 36, 146, 2, W); Line(0, -36, 146, 2, W); Line(-72, 0, 2, 74, W); Line(72, 0, 2, 74, W); Line(-24, 0, 2, 74, W); Line(24, 0, 2, 74, W); Line(-48, 0, 48, 2, W); Line(48, 0, 48, 2, W); Line(0, 0, 3, 80, new Color(0.05f, 0.08f, 0.12f, 0.9f));
                tileP[i] = new RectTransform[5]; for (int p = 0; p < 5; p++) { tileP[i][p] = R("p" + p, f, Mid, Vector2.zero, Vector2.one * (p == 4 ? 7 : 15)); Img(tileP[i][p], "disc", p == 4 ? Gold : Shirts[(i + p) % 4]); } var l = R("lock", r, Mid, Vector2.zero, Vector2.one * 40); Img(l, "lock", Pale); tileLock[i] = l.gameObject;
            }
            clubClock = Tx(map, "", 26, Gold, new Vector2(0.5f, 1), new Vector2(0, 2), new Vector2(120, 34));
            var pr = Icon(b, "Ticket price", new Vector2(-376, -112), new Vector2(172, 64), null, Panel, () => Do("clubprice"), 18); foreach (Transform t in pr) ((RectTransform)t).anchoredPosition = new Vector2(0, 14); clubPrice = Tx(pr, "", 24, Gold, Mid, new Vector2(0, -13), new Vector2(150, 30), shadow: false);
            var rt = R("rate", b, Mid, new Vector2(-186, -112), new Vector2(190, 64)); Img(rt, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f)); Tx(rt, "Guest rating", 18, Pale, Mid, new Vector2(0, 14), new Vector2(170, 26), shadow: false); Img(R("s", rt, Mid, new Vector2(-34, -13), Vector2.one * 24), "star", Gold); clubRate = Tx(rt, "", 24, Color.white, Mid, new Vector2(16, -13), new Vector2(70, 30), shadow: false);
            var lf = R("left", b, Mid, new Vector2(4, -112), new Vector2(172, 64)); Img(lf, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f)); Tx(lf, "Days left today", 18, Pale, Mid, new Vector2(0, 14), new Vector2(156, 26), shadow: false); clubLeft = Tx(lf, "", 24, Color.white, Mid, new Vector2(0, -13), new Vector2(150, 30), shadow: false);
            var go = R("go", b, Mid, new Vector2(-186, -182), new Vector2(552, 62)); clubGoI = Img(go, "round", Gold, true); clubGo = Tx(go, "", 29, Ink, Mid, Vector2.zero, new Vector2(520, 44), shadow: false); go.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("clubopen")); Tall(pr, -153, 90, 0.86f); Tall(rt, 0, 90, 0.8f); Tall(lf, 153, 90, 0.86f); Tall(go, 0, 24, 0.84f);
            for (int i = 0; i < 6; i++)
            {
                int k = i; var pl = Club.Places[i]; var r = R("up" + i, b, Mid, new Vector2(288, 132 - i * 60.5f), new Vector2(360, 55)); Img(r, "round", Panel); Tx(r, pl.name, 21, Color.white, Mid, new Vector2(-104, 11), new Vector2(136, 26), shadow: false); var w = Tx(r, pl.what, 15, Pale, Mid, new Vector2(-62, -13), new Vector2(222, 20), shadow: false);
                int m = i == 0 ? 6 : 5; upPip[i] = new Image[m]; for (int s = 0; s < m; s++) upPip[i][s] = Img(R("p" + s, r, Mid, new Vector2(-20 + s * 14, 11), Vector2.one * 11), "disc", Gold);
                var bt = R("b", r, Mid, new Vector2(120, 0), new Vector2(104, 43)); upBtn[i] = Img(bt, "round", Gold, true); upCost[i] = Tx(bt, "", 20, Ink, Mid, Vector2.zero, new Vector2(92, 32), shadow: false); bt.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (!ClubBusy) Do("up:" + k); }); Tall(r, 0, -52 - i * 70, 1.27f);
            }
            RectTransform Pop(string n, float h, out GameObject o) { var v = Fill(n, b); v.offsetMin = Vector2.one * -900; v.offsetMax = Vector2.one * 900; Img(v, null, new Color(0, 0.02f, 0.05f, 0.45f), true); var c = R("c", v, Mid, Vector2.zero, new Vector2(450, h)); Img(c, "round", new Color32(16, 58, 98, 255), true); Img(Fill("l", c, 5), "round_line", new Color(1, 1, 1, 0.45f)); o = v.gameObject; o.SetActive(false); return c; }
            var e = Pop("event", 250, out evBox); evT = Tx(e, "", 27, Color.white, Mid, new Vector2(0, 70), new Vector2(400, 74), shadow: false); Wrap(evT, 27); evA = Tx(Icon(e, "", new Vector2(0, -12), new Vector2(390, 60), null, Teal, () => Do("cluba")), "", 24, Color.white, Mid, Vector2.zero, new Vector2(366, 36), shadow: false); evB = Tx(Icon(e, " ", new Vector2(0, -80), new Vector2(390, 60), null, Plum, () => Do("clubb")), "", 24, Color.white, Mid, Vector2.zero, new Vector2(366, 36), shadow: false);
            var q = Pop("end", 330, out endBox); endT = Tx(q, "", 30, Gold, Mid, new Vector2(0, 128), new Vector2(400, 42)); string[] n4 = { "Guests", "Income", "Costs", "Guest rating" }; for (int i = 0; i < 4; i++) { endL[i] = Tx(q, n4[i], 23, Pale, Mid, new Vector2(-90, 74 - i * 40), new Vector2(220, 32), TextAnchor.MiddleLeft, shadow: false); endV[i] = Tx(q, "", 25, Color.white, Mid, new Vector2(130, 74 - i * 40), new Vector2(140, 34), TextAnchor.MiddleRight, shadow: false); }
            Icon(q, "Continue", new Vector2(0, -118), new Vector2(300, 62), null, Gold, () => Do("clubdone"), 27);
        }
        public void ShowClub(Progress p, int today)
        {
            club = p.club; Coins(p.coins); dayT = -1; dayWait = false; evBox.SetActive(false); endBox.SetActive(false); clubClock.text = ""; int left = club.Left(today); clubLeft.text = left + "/" + Club.PerDay; clubPrice.text = Lang.T(Prices[club.price]); clubRate.text = (club.rating / 20f).ToString("0.0");
            clubGo.text = left == 0 ? Lang.T("Come back tomorrow") : string.Format(Lang.T(club.CupDay ? "Open day {0}: tournament day" : "Open day {0}"), club.day); clubGoI.color = left == 0 ? new Color(0.6f, 0.6f, 0.6f, 0.8f) : Gold;
            for (int i = 0; i < 6; i++) { int c = club.Cost(i); upCost[i].text = c == 0 ? Lang.T("Full") : c.ToString(); upBtn[i].color = c == 0 ? Teal : p.coins >= c ? Gold : new Color(0.55f, 0.58f, 0.62f, 1); upCost[i].color = c == 0 ? Color.white : Ink; for (int s = 0; s < upPip[i].Length; s++) upPip[i][s].color = s < club.lv[i] ? Gold : new Color(1, 1, 1, 0.18f); }
            Tiles(0);
        }
        void Tiles(int busy)
        {
            for (int i = 0; i < 6; i++) { bool own = club != null && i < club.lv[0]; tileLock[i].SetActive(!own); tileBg[i].color = own ? Teal : new Color(0.1f, 0.16f, 0.2f, 0.9f); tileBg[i].transform.Find("f").gameObject.SetActive(own); for (int p = 0; p < 5; p++) tileP[i][p].gameObject.SetActive(i < busy); }
        }
        static string Tag(Club.Choice c, float k) => Lang.T(c.text) + (c.coins != 0 ? "   " + (c.coins > 0 ? "+" : "–") + Mathf.RoundToInt(Mathf.Abs(c.coins) * k) : "");
        public void RunDay(Club c) { club = c; dayT = 0; dayWait = false; var d = c.today; float k = 1 + 0.25f * (c.lv[0] - 1); evT.text = Lang.T(d.ev.text); evA.text = Tag(d.ev.a, k); evB.text = Tag(d.ev.b, k); clubGo.text = Lang.T("Open now"); clubGoI.color = Teal; }
        public void ResumeDay() { dayWait = false; evBox.SetActive(false); dayT = Mathf.Max(dayT, 3.01f); }
        const float DayLong = 6.5f;
        void ClubTick()
        {
            if (dayT < 0 || club == null || club.today == null) return; var d = club.today; float t = Time.unscaledTime;
            if (!dayWait) { float was = dayT; dayT += Time.unscaledDeltaTime; if (was < 3 && dayT >= 3 && !d.done) { dayT = 3; dayWait = true; evBox.SetActive(true); } }
            float h = Mathf.Lerp(8, 18 + 0.8f * club.lv[1], dayT / DayLong); clubClock.text = (int)h + ":" + ((int)(h * 6) % 6) + "0"; clubSky.color = Color.Lerp(new Color32(58, 120, 84, 255), new Color32(24, 48, 70, 255), Mathf.InverseLerp(16, 20, h));
            int busy = Mathf.Clamp(Mathf.CeilToInt(d.guests / Mathf.Max(1f, club.Room / (float)club.lv[0])), 1, club.lv[0]); if (endBox.activeSelf) return; Tiles(busy);
            for (int i = 0; i < busy; i++)
            {
                float b = Mathf.PingPong(t * 0.9f + i * 0.37f, 1); for (int p = 0; p < 4; p++) { float side = p < 2 ? -1 : 1; tileP[i][p].anchoredPosition = new Vector2(side * (46 + 10 * Mathf.Sin(t * 1.7f + p * 2 + i)), (p % 2 == 0 ? 17 : -17) + 7 * Mathf.Sin(t * 2.3f + p * 1.3f + i * 2)); }
                tileP[i][4].anchoredPosition = new Vector2(Mathf.Lerp(-40, 40, b), 20 * Mathf.Sin(t * 1.1f + i));
            }
            if (dayT < DayLong || !d.done) return; dayT = DayLong; endBox.SetActive(true); endT.text = (d.net >= 0 ? "+" : "–") + Mathf.Abs(d.net) + " " + Lang.T("coins"); endV[0].text = d.guests + (d.turned > 0 ? " / " + (d.guests + d.turned) : ""); endV[1].text = "+" + d.income; endV[2].text = d.costs > 0 ? "–" + d.costs : "0"; endV[3].text = (d.rating >= 0 ? "+" : "–") + (Mathf.Abs(d.rating) / 20f).ToString("0.0#"); endV[3].color = d.rating < 0 ? new Color(1, 0.6f, 0.5f) : new Color(0.6f, 1, 0.6f);
        }

        // ---------- Nâng cấp bản thân ----------
        readonly Image[][] selfPip = new Image[4][]; readonly Text[] selfCost = new Text[4]; readonly Image[] selfBtn = new Image[4];
        void BuildSelf()
        {
            var b = PageBox("self", "Upgrades"); CoinPill(b, new Vector2(324, 190)); string[] ic = { "up", "ball", "target", "paddle" };
            for (int i = 0; i < 4; i++)
            {
                int k = i; var r = R("k" + i, b, Mid, new Vector2(i * 235 - 352.5f, -24), new Vector2(226, 310)); Img(r, "round", i % 2 == 0 ? Panel : Teal); Img(R("i", r, Mid, new Vector2(0, 98), Vector2.one * 74), ic[i], Gold); Tx(r, Training.Kinds[i].name, 27, Color.white, Mid, new Vector2(0, 36), new Vector2(206, 38), shadow: false); Tx(r, Training.Kinds[i].what, 19, Pale, Mid, new Vector2(0, 4), new Vector2(206, 28), shadow: false);
                selfPip[i] = new Image[Training.Max]; for (int s = 0; s < Training.Max; s++) selfPip[i][s] = Img(R("p" + s, r, Mid, new Vector2((s - 2) * 32, -42), Vector2.one * 24), "disc", Gold); var bt = R("b", r, Mid, new Vector2(0, -108), new Vector2(190, 60)); selfBtn[i] = Img(bt, "round", Gold, true); selfCost[i] = Tx(bt, "", 25, Ink, Mid, Vector2.zero, new Vector2(170, 38), shadow: false); bt.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("train:" + k)); Tall(r, i % 2 == 0 ? -117 : 117, i < 2 ? 176 : -156);
            }
        }
        public void ShowSelf(Progress p)
        {
            Coins(p.coins); for (int i = 0; i < 4; i++) { int c = Training.Cost(p.self[i]); selfCost[i].text = c == 0 ? Lang.T("Full") : c + " " + Lang.T("coins"); selfBtn[i].color = c == 0 ? Teal : p.coins >= c ? Gold : new Color(0.55f, 0.58f, 0.62f, 1); selfCost[i].color = c == 0 ? Color.white : Ink; for (int s = 0; s < Training.Max; s++) selfPip[i][s].color = s < p.self[i] ? Gold : new Color(1, 1, 1, 0.2f); }
        }
    }
}
