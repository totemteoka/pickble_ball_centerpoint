using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Màn chọn cách xử lý và màn xem lại pha để mất. Cầm ngang: bảng ở hai bên sân; cầm dọc: bảng ở trên và dưới sân.
    public partial class Hud
    {
        static readonly Color WayGood = new Color32(24, 150, 84, 255), WayFair = new Color32(196, 128, 20, 255), WayPoor = new Color32(196, 62, 52, 255), Board = new Color32(16, 58, 98, 244);
        readonly Image[] wayBg = new Image[3]; readonly Text[] wayT = new Text[3], wayTag = new Text[3]; readonly RectTransform[] wayR = new RectTransform[3]; readonly CanvasGroup[] wayG = new CanvasGroup[3]; readonly int[] wayAt = new int[3]; Text chN, chTitle, chText; GameObject chNext; Text rvN, rvWhat, rvHow, rvWhy, rvPoint; GameObject rvNext, rvLearn;
        RectTransform Sheet(string page, Vector2 at, Vector2 size, float tx, float ty, float tw, float th) { var q = PageBox(page, null); pages[page].GetComponent<Image>().color = Color.clear; var c = R("sheet", q, Mid, at, size); Img(c, "round", Board, true); Img(Fill("l", c, 5), "round_line", new Color(1, 1, 1, 0.45f)); Tall(c, tx, ty, 1, tw, th); return q; }
        void BuildChoose()
        {
            var q = Sheet("choose", new Vector2(-345, 0), new Vector2(262, 268), 0, 324, 452, 176); var c = (RectTransform)q.Find("sheet"); Tall(BackBtn(q, () => Do("coach")), -200, 448);
            chN = Tx(c, "", 18, Pale, Mid, new Vector2(0, 112), new Vector2(236, 26), shadow: false); Tall(chN, 0, 68, 1, 420, 24); chTitle = Tx(c, "", 25, Gold, Mid, new Vector2(0, 76), new Vector2(240, 44), shadow: false); Wrap(chTitle, 25); Tall(chTitle, 0, 38, 1, 426, 36); chText = Tx(c, "", 20, Color.white, Mid, new Vector2(0, -36), new Vector2(238, 160), shadow: false); Wrap(chText, 20); Tall(chText, 0, -32, 1, 426, 94);
            chNext = Icon(q, "Next", new Vector2(-345, -176), new Vector2(240, 58), null, Gold, () => Do("waynext"), 27).gameObject; Tall(chNext.transform, 0, -446, 1, 300, 54);
            for (int i = 0; i < 3; i++)
            {
                int k = i; var r = wayR[i] = R("way" + i, q, Mid, new Vector2(345, 104 - i * 104), new Vector2(262, 94)); wayBg[i] = Img(r, "round", Panel, true); wayG[i] = r.gameObject.AddComponent<CanvasGroup>(); wayT[i] = Tx(r, "", 23, Color.white, Mid, new Vector2(0, 14), new Vector2(240, 54), shadow: false); Wrap(wayT[i], 23); wayTag[i] = Tx(r, "", 17, Color.white, Mid, new Vector2(0, -29), new Vector2(240, 24), shadow: false);
                r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("way:" + wayAt[k])); Tall(r, 0, -214 - i * 78, 1, 452, 72); Tall(wayT[i], 0, 11, 1, 426, 36); Tall(wayTag[i], 0, -21, 1, 426, 22);
            }
        }
        /// Nút phải bấm trong trận thật để đánh cú này.
        static string Key(Way w) => w.fate == Fate.Leave ? "No button" : w.use == Shot.Soft ? "Soft" : w.use == Shot.Lob ? "Lob" : "Drive";
        void Ways(bool on) { foreach (var r in wayR) r.gameObject.SetActive(on); }
        /// Thầy đang bơm bóng: chỉ nói tình huống, chưa cho chọn.
        public void ChooseWait(MatchSim s) { chN.text = (s.pickNo + 1) + " / " + Pick.Round; chTitle.text = Lang.T("Read the ball"); chTitle.color = Gold; chText.text = Lang.T(s.lesson.see); Ways(false); chNext.SetActive(false); }
        public void ChooseAsk(MatchSim s)
        {
            chTitle.text = Lang.T("What would you play?"); Ways(true); for (int i = 0; i < 3; i++) { wayAt[i] = s.shown[i]; wayT[i].text = Lang.T(s.pick.ways[wayAt[i]].say); wayTag[i].text = Lang.T(Key(s.pick.ways[wayAt[i]])); wayBg[i].color = Panel; wayG[i].alpha = 1; wayG[i].blocksRaycasts = true; }
        }
        public void ChooseRun(int way) { chNext.SetActive(false); chTitle.color = Gold; for (int i = 0; i < 3; i++) { wayG[i].blocksRaycasts = false; bool me = wayAt[i] == way; wayG[i].alpha = me ? 1 : 0; if (me) chTitle.text = wayT[i].text; } chText.text = ""; }
        public void ChooseTold(MatchSim s)
        {
            int w = s.way.worth; chTitle.text = Lang.T(w == 2 ? "Best choice!" : w == 1 ? "It works, but there is better" : "Not here"); chTitle.color = w == 2 ? new Color(0.55f, 1f, 0.55f) : w == 1 ? Gold : new Color(1f, 0.62f, 0.45f); chText.text = Lang.T(s.way.why); chNext.SetActive(true);
            for (int i = 0; i < 3; i++) { var y = s.pick.ways[wayAt[i]]; wayBg[i].color = y.worth == 2 ? WayGood : y.worth == 1 ? WayFair : WayPoor; wayG[i].alpha = 1; wayG[i].blocksRaycasts = true; wayTag[i].text = Lang.T(y == s.way ? "Watch again" : "See this one"); }
        }

        void BuildReview()
        {
            var q = Sheet("review", new Vector2(-340, -31), new Vector2(272, 354), 0, -312, 456, 320); var c = (RectTransform)q.Find("sheet"); Tall(BackBtn(q, () => Do("reviewback")), -200, 440);
            rvN = Tx(c, "", 18, Pale, Mid, new Vector2(0, 158), new Vector2(250, 24), shadow: false); Tall(rvN, 0, 134, 1, 430, 26); rvWhat = Tx(c, "", 20, Color.white, Mid, new Vector2(0, 108), new Vector2(250, 68), shadow: false); Wrap(rvWhat, 20); Tall(rvWhat, 0, 96, 1, 430, 56);
            rvPoint = Tx(c, "Better", 18, Pale, Mid, new Vector2(0, 58), new Vector2(250, 24), shadow: false); Tall(rvPoint, 0, 56, 1, 430, 24); rvHow = Tx(c, "", 21, Gold, Mid, new Vector2(0, 14), new Vector2(250, 76), shadow: false); Wrap(rvHow, 21); Tall(rvHow, 0, 16, 1, 430, 56); rvWhy = Tx(c, "", 18, Pale, Mid, new Vector2(0, -58), new Vector2(250, 66), shadow: false); Wrap(rvWhy, 18); Tall(rvWhy, 0, -36, 1, 430, 46);
            rvLearn = Icon(c, "Practice this", new Vector2(-58, -136), new Vector2(124, 58), null, Gold, () => Do("reviewlearn"), 21).gameObject; Tall(rvLearn.transform, -108, -112, 1, 206, 60); rvNext = Icon(c, "Next point", new Vector2(66, -136), new Vector2(112, 58), null, Teal, () => Do("reviewnext"), 21).gameObject; Tall(rvNext.transform, 108, -112, 1, 206, 60);
        }
        public void ReviewCard(Look k, int i, int n, string score) { rvN.text = Lang.T("Point to review") + " " + (i + 1) + " / " + n + "   ·   " + score; rvWhat.text = Lang.T(k.What); rvHow.text = Lang.T(k.How); rvWhy.text = k.Why == "" ? "" : Lang.T(k.Why); rvNext.SetActive(n > 1); }
        RectTransform resMenu; GameObject resReview; 
        /// Có pha đáng học thì nút Menu nhường nửa chỗ cho nút Xem lại.
        public void ReviewReady(bool on) { resReview.SetActive(on); resMenu.sizeDelta = new Vector2(on ? 150 : 310, 56); resMenu.anchoredPosition = new Vector2(on ? -80 : 0, -226); }
    }
}
