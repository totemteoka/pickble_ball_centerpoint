using System;
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Lời chào lần đầu, trang sự kiện, sao lưu, hộp hỏi, ảnh chia sẻ, mũi tên gió và chỉ số vợt.
    public partial class Hud
    {
        void BuildMore() { BuildWelcome(); BuildFest(); BuildBackup(); BuildWind(); BuildShare(); BuildAsk(); }

        void BuildWelcome()
        {
            var b = PageBox("welcome", null); var lg = R("logo", b, Mid, new Vector2(0, 118), new Vector2(500, 138)); Img(lg, "logo_wide", Color.white); Tall(lg, 0, 240, 0.92f);
            Tall(Tx(b, "Welcome to the court!", 34, Gold, Mid, new Vector2(0, 16), new Vector2(720, 46), w: true), 0, 90, 1, 450, 46); var t = Tx(b, "Play a short match to 3 points. Tips show you each button.", 23, Color.white, Mid, new Vector2(0, -30), new Vector2(720, 34)); Wrap(t, 23); Tall(t, 0, 26, 1, 440, 64);
            var c = R("prize", b, Mid, new Vector2(0, -74), new Vector2(190, 42)); Img(c, "round", new Color(0.02f, 0.08f, 0.14f, 0.9f)); Img(R("i", c, Mid, new Vector2(-52, 0), Vector2.one * 28), "coin", Gold); Tx(c, "+100", 26, Gold, Mid, new Vector2(16, 0), new Vector2(110, 34), shadow: false); Tall(c, 0, -52);
            Tall(Icon(b, "Play match", new Vector2(0, -140), new Vector2(420, 72), null, Gold, () => Do("welcomeplay"), 32), 0, -150); Tall(Icon(b, "Skip", new Vector2(0, -198), new Vector2(180, 36), null, new Color(1, 1, 1, 0.14f), () => Do("welcomeskip"), 19), 0, -240, 1.2f);
        }

        // ---------- Sự kiện ----------
        Text feName, feLeft, feMine, festBtnT; RawImage feFit; Image festBtn, festBtnI, feBar; readonly Image[] feBox = new Image[3]; readonly Text[] feGet = new Text[3], feNeed = new Text[3]; const float FeW = 600;
        void BuildFestButton(RectTransform b)
        {
            var r = R("festbtn", b, Mid, new Vector2(136, 158), new Vector2(232, 42)); festBtn = Img(r, "round", Coral, true); festBtnI = Img(R("i", r, Mid, new Vector2(-94, 0), Vector2.one * 26), "gift", Color.white); festBtnT = Tx(r, "", 21, Color.white, Mid, new Vector2(16, 0), new Vector2(180, 30), shadow: false); Btn(r, "fest"); Tall(r, -62, 440, 1.15f);
        }
        static string FestIcon(Fest f) => f == Fest.NewYear ? "flake" : f == Fest.Tet ? "flame" : f == Fest.Summer ? "ball" : "gift";
        public void FestButton(Festival f, bool ready) { festBtn.gameObject.SetActive(f.kind != Fest.None); if (f.kind == Fest.None) return; festBtnI.sprite = Sp(ready ? "gift" : FestIcon(f.kind)); festBtn.color = ready ? Gold : Coral; festBtnI.color = festBtnT.color = ready ? Ink : Color.white; festBtnT.text = Lang.T(Festival.Names[(int)f.kind]); }
        void BuildFest()
        {
            var b = PageBox("fest", "Event"); CoinPill(b, new Vector2(324, 190)); feFit = R("fit", b, Mid, new Vector2(-326, -36), new Vector2(256, 372)).gameObject.AddComponent<RawImage>(); feFit.raycastTarget = false; Img(Fill("l", feFit.transform), "round_line", new Color(1, 1, 1, 0.4f)); Tall(feFit, 0, 206, 0.72f);
            feName = Tx(b, "", 36, Gold, Mid, new Vector2(144, 122), new Vector2(600, 46), w: true); Tall(feName, 0, 42, 1, 450, 46); feLeft = Tx(b, "", 21, Pale, Mid, new Vector2(144, 86), new Vector2(600, 28)); Tall(feLeft, 0, 8); var how = Tx(b, "Any match: win +2, lose +1", 23, Color.white, Mid, new Vector2(144, 52), new Vector2(600, 30)); Tall(how, 0, -24);
            var bar = R("bar", b, Mid, new Vector2(144, 18), new Vector2(FeW, 14)); Img(bar, null, new Color(0, 0, 0, 0.45f)); Tall(bar, 0, -56, 0.72f); feBar = Img(R("v", bar, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 14)), null, Gold); feMine = Tx(b, "", 21, Gold, Mid, new Vector2(144, -8), new Vector2(300, 28)); Tall(feMine, 0, -82);
            for (int i = 0; i < 3; i++)
            {
                int k = i; var r = R("gift" + i, b, Mid, new Vector2(-56 + i * 200, -76), new Vector2(190, 96)); feBox[i] = Img(r, "round", Panel, true); Img(R("i", r, Mid, new Vector2(-62, 0), Vector2.one * 46), i == 2 ? "shirt" : "coin", Gold); feGet[i] = Tx(r, "", 25, Color.white, Mid, new Vector2(26, 16), new Vector2(124, 34), shadow: false); feNeed[i] = Tx(r, "", 19, Pale, Mid, new Vector2(26, -18), new Vector2(124, 26), shadow: false);
                r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("festgift:" + k)); Tall(r, (i - 1) * 154, -160, 0.78f);
            }
            Tall(Icon(b, "Play match", new Vector2(144, -176), new Vector2(590, 70), null, Gold, () => Do("festplay"), 30), 0, -262, 1, 440, 70);
        }
        public void ShowFest(Progress p, Festival f)
        {
            Coins(p.coins); feName.text = Lang.T(Festival.Names[(int)f.kind]); feLeft.text = string.Format(Lang.T("Days left: {0}"), f.left); feBar.rectTransform.sizeDelta = new Vector2(FeW * p.festPts / Festival.Need[2], 14); feMine.text = p.festPts + "/" + Festival.Need[2]; feFit.texture = tryOn(f.Prize);
            for (int i = 0; i < 3; i++) { bool got = (p.festGot >> i & 1) != 0, ready = p.FestReady(i); feBox[i].color = ready ? Coral : got ? Teal : Panel; feGet[i].text = i == 2 ? Lang.T("Outfit") : "+" + Festival.Coins[i]; feNeed[i].text = Lang.T(got ? "Done" : ready ? "Claim" : "") + (got || ready ? "" : Mathf.Min(p.festPts, Festival.Need[i]) + "/" + Festival.Need[i]); }
        }

        // ---------- Sao lưu ----------
        void BuildBackup()
        {
            var b = PageBox("backup", "Backup", "settings"); var t = Tx(b, "Changing phones? Copy your code, keep it somewhere safe, then paste it in the game on the new phone.", 25, Color.white, Mid, new Vector2(0, 78), new Vector2(760, 96)); Wrap(t, 25); Tall(t, 0, 220, 1, 430, 150);
            Tall(Icon(b, "Copy my code", new Vector2(0, -20), new Vector2(460, 74), null, Gold, () => Do("backupcopy"), 28), 0, 70, 1, 420, 74); Tall(Icon(b, "Paste a code", new Vector2(0, -112), new Vector2(460, 66), null, Teal, () => Do("backuppaste"), 26), 0, -20, 1, 420, 66);
        }

        // ---------- Hộp hỏi ----------
        GameObject ask; Text askA, askB, askY, askN; GameObject askNo; Action askYes, askElse; RectTransform askYesR;
        void BuildAsk()
        {
            var c = Card("Ask", out ask, 300); askA = Tx(c, "", 31, Gold, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(360, 44), w: true); askB = Tx(c, "", 23, Color.white, new Vector2(0.5f, 1), new Vector2(0, -72), new Vector2(350, 84), shadow: false); Wrap(askB, 23);
            RectTransform P(float y, float h, bool main, Action act, out Text t) { var r = R("b", c, Mid, new Vector2(0, y), new Vector2(330, h)); Img(r, "round", main ? Gold : new Color(1, 1, 1, 0.14f), true); t = Tx(r, "", main ? 28 : 22, main ? Ink : Color.white, Mid, Vector2.zero, new Vector2(310, h), shadow: !main); r.gameObject.AddComponent<Button>().onClick.AddListener(() => { ask.SetActive(false); Do("tick"); act?.Invoke(); }); return r; }
            askYesR = P(-46, 62, true, () => askYes?.Invoke(), out askY); askNo = P(-112, 48, false, () => askElse?.Invoke(), out askN).gameObject; ask.SetActive(false);
        }
        /// no rỗng: chỉ báo tin, một nút.
        public void Ask(string title, string body, string yes, string no = null, Action act = null, Action other = null) { askElse = other; askA.text = title; askB.text = body; askY.text = Lang.T(yes); askYes = act; askNo.SetActive(no != null); if (no != null) askN.text = Lang.T(no); askYesR.anchoredPosition = new Vector2(0, no == null ? -84 : -46); ask.transform.SetAsLastSibling(); ask.SetActive(true); }
        public bool Asking => ask.activeSelf;

        // ---------- Gió ----------
        RectTransform windR, windA; Text windT;
        void BuildWind() { windR = R("Wind", play.transform, Vector2.one, new Vector2(-44, -86), new Vector2(108, 36)); Img(windR, "round", new Color(0.16f, 0.20f, 0.24f, 0.72f)); windA = R("a", windR, Mid, new Vector2(-30, 0), Vector2.one * 28); Img(windA, "arrow", Gold); windT = Tx(windR, "", 19, Color.white, Mid, new Vector2(20, 0), new Vector2(66, 26), shadow: false); }
        /// angle: hướng gió trên màn hình, độ.
        public void Wind(float w, float angle) { bool on = Mathf.Abs(w) > 0.01f; if (windR.gameObject.activeSelf != on) windR.gameObject.SetActive(on); if (!on) return; windA.localRotation = Quaternion.Euler(0, 0, angle); windA.localScale = Vector3.one * (0.75f + 0.18f * Mathf.Abs(w)); string s = Mathf.RoundToInt(Mathf.Abs(w) * 12) + " km/h"; if (windT.text != s) windT.text = s; }

        // ---------- Chỉ số vợt ----------
        GameObject statBox; readonly Image[][] statPip = new Image[3][]; readonly Text[] statL2 = new Text[3]; Text statNote;
        void BuildPaddleStats()
        {
            var r = R("stats", fit.transform, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(240, 100)); Img(r, "round", new Color(0.02f, 0.08f, 0.14f, 0.86f)); statBox = r.gameObject;
            for (int i = 0; i < 3; i++) { statL2[i] = Tx(r, "", 20, Color.white, new Vector2(0, 1), new Vector2(14, -8 - i * 28), new Vector2(98, 28), TextAnchor.MiddleLeft, shadow: false); statPip[i] = new Image[Paddles.Max]; for (int s = 0; s < Paddles.Max; s++) statPip[i][s] = Img(R("p", r, new Vector2(0, 1), new Vector2(120 + s * 22, -13 - i * 28), Vector2.one * 17), "disc", Gold); }
            statNote = Tx(r, "", 17, Gold, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(226, 44), shadow: false); Wrap(statNote, 17);
        }
        /// Chỉ số của món đang xem, tác dụng riêng và kỹ năng cần tới món này.
        void PaddleStats(Item it)
        {
            bool pad = it.kind == Wear.Paddle; string one = Kit.StatName(it.kind); statBox.SetActive(pad || one != null); if (!pad && one == null) return; int rows = pad ? 3 : 1; var v = pad ? Paddles.Of(it.id) : new[] { Kit.Pips(it.kind, it.id) };
            int k = Supers.UsedBy(it); var tr = Kit.TraitOf(it.kind, it.id); string note = tr == Trait.None ? "" : Lang.T(Kit.TraitText[(int)tr]); if (k >= 0) note += (note == "" ? "" : "\n") + Lang.T("For the skill") + ": " + Lang.T(Supers.Info[k].name); statNote.text = note; ((RectTransform)statBox.transform).sizeDelta = new Vector2(240, 16 + 28 * rows + (note == "" ? 0 : 46));
            for (int i = 0; i < 3; i++) { statL2[i].text = i < rows ? Lang.T(pad ? Paddles.Names[i] : one) : ""; for (int s = 0; s < Paddles.Max; s++) { statPip[i][s].enabled = i < rows; if (i < rows) statPip[i][s].color = s < v[i] ? Gold : new Color(1, 1, 1, 0.2f); } }
        }

        // ---------- Ảnh chia sẻ ----------
        GameObject shareP; Text shTitle, shScore, shWho, shLine; Button shareBtn;
        void BuildShareButton(RectTransform c) { var r = R("share", c, Vector2.one, new Vector2(14, 14), new Vector2(62, 62)); Img(r, "disc", Coral, true); Img(R("i", r, Mid, Vector2.zero, Vector2.one * 34), "share", Color.white); shareBtn = r.gameObject.AddComponent<Button>(); shareBtn.onClick.AddListener(() => Do("share")); }
        void BuildShare()
        {
            var r = Fill("Share", transform); shareP = r.gameObject; var c = R("card", r, new Vector2(0.5f, 0), Vector2.zero, new Vector2(640, 330)); Fit(c, 680, 700, false); var bg = R("bg", c, new Vector2(0.5f, 0), new Vector2(0, -40), new Vector2(2600, 350)); Img(bg, null, new Color(0.02f, 0.09f, 0.17f, 0.80f));
            Img(R("logo", c, new Vector2(0.5f, 1), new Vector2(0, 70), new Vector2(400, 110)), "logo_wide", Color.white); shTitle = Tx(c, "", 40, Gold, new Vector2(0.5f, 1), new Vector2(0, -44), new Vector2(620, 54), w: true); shScore = Tx(c, "", 88, Color.white, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(620, 100)); shWho = Tx(c, "", 27, Color.white, new Vector2(0.5f, 1), new Vector2(0, -202), new Vector2(620, 38)); shLine = Tx(c, "", 23, Gold, new Vector2(0.5f, 1), new Vector2(0, -242), new Vector2(620, 32)); shareP.SetActive(false);
        }
        /// Thay bảng kết quả bằng tấm ảnh gọn để chụp; who, line có thể rỗng.
        public void SharePose(bool on, string who = "", string line = "") { shareP.SetActive(on); result.SetActive(!on); if (!on) return; shTitle.text = resTitle.text; shScore.text = resScore.text; shWho.text = who; shLine.text = line; }
        public string ResultTitle => resTitle.text; public string ResultScore => resScore.text;
    }
}
