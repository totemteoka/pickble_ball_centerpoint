using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang bài học, thẻ giải thích tình huống và dòng nhận xét của thầy.
    public partial class Hud
    {
        readonly Image[][] lesStar = new Image[Lesson.Count + 2][]; Text cardGoal, cardN, cardSee, cardHow, cardWhy, cardShot, cardFace; Image cardIcon; RectTransform cardPad, cardOut, cardBall; GameObject cardWatch, bLesson, bRedo, bLessons;
        static readonly string[] Faces4 = { "Open face, tilted up", "Flat face, straight ahead", "Face down", "Paddle still" };
        void Stars3(RectTransform r, int k, Vector2 at, float gap, float size) { lesStar[k] = new Image[3]; for (int s = 0; s < 3; s++) lesStar[k][s] = Img(R("s" + s, r, Mid, at + new Vector2((s - 1) * gap, 0), Vector2.one * size), "star", Gold); }
        void BuildCoach()
        {
            var b = PageBox("coach", "Coach", "practice"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < Lesson.Count; i++)
            {
                int k = i; var r = R("les" + i, b, Mid, new Vector2((i % 3 - 1) * 308, 104 - i / 3 * 94), new Vector2(298, 86)); Img(r, "round", Panel, true); var n = R("n", r, Mid, new Vector2(-118, 0), Vector2.one * 44); Img(n, "disc", Teal); Tx(n, "", 24, Color.white, Mid, Vector2.zero, Vector2.one * 40, shadow: false).text = (i + 1).ToString();
                Tx(r, Lesson.All[i].name, 22, Color.white, Mid, new Vector2(26, 16), new Vector2(222, 30), shadow: false); Stars3(r, i, new Vector2(26, -18), 30, 25); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("lesson:" + k)); Tall(r, 0, 314 - i * 67, 1, 448, 62);
            }
            var t = R("test", b, Mid, new Vector2(231, -179), new Vector2(452, 72)); Img(t, "round", Gold, true); Tx(t, "Coach's test", 25, Ink, Mid, new Vector2(-56, 14), new Vector2(300, 34), shadow: false); Tx(t, "10 mixed balls, no hints", 18, new Color32(80, 60, 20, 255), Mid, new Vector2(-56, -17), new Vector2(300, 28), shadow: false);
            Stars3(t, Lesson.Count, new Vector2(170, 0), 32, 27); t.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("lesson:" + Lesson.Count)); Tall(t, 0, -392, 1, 448, 74);
            var w = R("ways", b, Mid, new Vector2(-231, -179), new Vector2(452, 72)); Img(w, "round", Plum, true); Tx(w, "Pick the best play", 25, Color.white, Mid, new Vector2(-56, 14), new Vector2(300, 34), shadow: false); Tx(w, "The ball stops. You choose.", 18, Pale, Mid, new Vector2(-56, -17), new Vector2(300, 28), shadow: false); Stars3(w, Lesson.Count + 1, new Vector2(170, 0), 32, 27); w.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("lesson:" + (Lesson.Count + 1))); Tall(w, 0, -309, 1, 448, 74);

            var q = PageBox("lesson", null); pages["lesson"].GetComponent<Image>().color = new Color(0, 0.03f, 0.06f, 0.14f); var c = R("card", q, Mid, new Vector2(-256, 0), new Vector2(428, 436)); Img(c, "round", new Color32(16, 58, 98, 244), true); Img(Fill("l", c, 5), "round_line", new Color(1, 1, 1, 0.45f)); Tall(c, 0, -236, 1.06f);
            cardN = Tx(c, "", 28, Gold, Mid, new Vector2(0, 188), new Vector2(396, 38)); cardSee = Tx(c, "", 21, Color.white, Mid, new Vector2(0, 143), new Vector2(392, 52), shadow: false); Wrap(cardSee, 21);
            var s1 = R("shot", c, Mid, new Vector2(-133, 52), new Vector2(130, 116)); Img(s1, "round", new Color(0, 0.05f, 0.1f, 0.55f)); cardIcon = Img(R("i", s1, Mid, new Vector2(0, 14), Vector2.one * 58), "ball", Gold); cardShot = Tx(s1, "", 22, Color.white, Mid, new Vector2(0, -40), new Vector2(120, 28), shadow: false);
            var s2 = R("face", c, Mid, new Vector2(70, 52), new Vector2(256, 116)); Img(s2, "round", new Color(0, 0.05f, 0.1f, 0.55f)); cardPad = R("pad", s2, Mid, new Vector2(-34, 16), Vector2.one * 84); Img(cardPad, "paddle", Color.white); cardBall = R("b", s2, Mid, new Vector2(-14, 26), Vector2.one * 18); Img(cardBall, "ball", Gold); cardOut = R("out", s2, Mid, new Vector2(4, 26), new Vector2(62, 31), new Vector2(0, 0.5f)); Img(cardOut, "arrow", Gold); cardFace = Tx(s2, "", 19, Color.white, Mid, new Vector2(0, -42), new Vector2(244, 26), shadow: false);
            cardHow = Tx(c, "", 22, Gold, Mid, new Vector2(0, -38), new Vector2(392, 54), shadow: false); Wrap(cardHow, 22); cardWhy = Tx(c, "", 19, Pale, Mid, new Vector2(0, -93), new Vector2(392, 50), shadow: false); Wrap(cardWhy, 19);
            cardGoal = Tx(c, "", 30, Gold, Mid, new Vector2(0, 52), new Vector2(392, 60), shadow: false);
            Icon(c, "Back", new Vector2(-154, -166), new Vector2(96, 60), null, new Color(1, 1, 1, 0.16f), () => Do("cardback"), 20); cardWatch = Icon(c, "Watch", new Vector2(-34, -166), new Vector2(132, 60), null, Teal, () => Do("coachwatch"), 24).gameObject; Icon(c, "Try it", new Vector2(121, -166), new Vector2(166, 60), null, Gold, () => Do("cardgo"), 27);
        }
        public void ShowLessons(Progress p) { Coins(p.coins); for (int i = 0; i < lesStar.Length; i++) for (int s = 0; s < 3; s++) lesStar[i][s].color = s < p.lesson[i] ? (i == Lesson.Count ? (Color)Coral : Gold) : i == Lesson.Count ? new Color(0, 0, 0, 0.2f) : new Color(1, 1, 1, 0.18f); }
        public void ShowLesson(int k)
        {
            bool test = k >= Lesson.Count; var l = Lesson.All[Mathf.Min(k, Lesson.Count - 1)]; cardWatch.SetActive(!test); cardPad.parent.gameObject.SetActive(!test); cardIcon.transform.parent.gameObject.SetActive(!test); cardGoal.text = test ? "6   /   8   /   10" : "";
            cardN.text = test ? Lang.T("Coach's test") : (k + 1) + ". " + Lang.T(l.name); cardSee.text = Lang.T(test ? "10 mixed balls, no hints" : l.see); cardHow.text = Lang.T(test ? "What would you play?" : l.how); cardWhy.text = Lang.T(test ? "Look at where the ball goes and where they stand, then pick the shot and the side." : l.why); if (test) return;
            cardIcon.sprite = Sp(l.leave ? "check" : l.use == Shot.Drive || l.use == Shot.Smash ? "ball" : "up"); cardIcon.transform.localScale = new Vector3(1, l.use == Shot.Soft ? -1 : 1, 1); cardShot.text = Lang.T(l.leave ? "No swing" : l.use == Shot.Smash ? "SMASH" : l.use.ToString()); cardFace.text = Lang.T(Faces4[(int)l.paddle]);
            cardPad.localRotation = Quaternion.Euler(0, 0, l.Tilt); cardOut.gameObject.SetActive(!l.leave); cardBall.gameObject.SetActive(!l.leave); cardOut.localRotation = Quaternion.Euler(0, 0, l.paddle == Paddle.Flat ? 4 : l.Tilt);
        }
        // ---------- Bài kiểu pro ----------
        readonly Image[][] proStar = new Image[ProDrill.Count][]; readonly Text[] proBestT = new Text[ProDrill.Count];
        void BuildPros()
        {
            var b = PageBox("pro", "Pro drills", "practice"); CoinPill(b, new Vector2(324, 190));
            for (int i = 0; i < ProDrill.Count; i++)
            {
                int k = i; var d = ProDrill.All[i]; int row = i / 3, inRow = row == 4 ? 2 : 3; var r = R("p" + i, b, Mid, new Vector2((i % 3 - (inRow - 1) * 0.5f) * 308, 122 - row * 77), new Vector2(298, 70)); Img(r, "round", d.kind == ProKind.Wall ? Teal : d.kind == ProKind.Seven ? Coral : Panel, true);
                Tx(r, d.name, 22, Color.white, Mid, new Vector2(0, 14), new Vector2(276, 30), shadow: false); proStar[i] = new Image[3]; for (int s = 0; s < 3; s++) proStar[i][s] = Img(R("s" + s, r, Mid, new Vector2(-60 + s * 27, -16), Vector2.one * 23), "star", Gold); proBestT[i] = Tx(r, "", 18, Pale, Mid, new Vector2(72, -16), new Vector2(110, 24), shadow: false);
                r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("pro:" + k)); Tall(r, i % 2 == 0 ? -115 : 115, 300 - i / 2 * 106, 1, 222, 96); foreach (Transform c in r) { var q = (RectTransform)c; if (c.name[0] == 's') Tall(q, q.anchoredPosition.x - 12, -20); else if (c == proBestT[i].transform) Tall(q, 64, -20, 1, 84, 24); else Tall(q, 0, 18, 1, 206, 34); }
            }
        }
        public void ShowPros(Progress p) { Coins(p.coins); for (int i = 0; i < ProDrill.Count; i++) { for (int s = 0; s < 3; s++) proStar[i][s].color = s < p.pro[i] ? Color.white : new Color(1, 1, 1, 0.2f); proBestT[i].text = p.proBest[i] > 0 ? Lang.T("Best") + " " + p.proBest[i] : ""; } }
        public void ShowPro(int k, Progress p)
        {
            var d = ProDrill.All[k]; bool sv = d.kind == ProKind.Seven; cardWatch.SetActive(false); cardPad.parent.gameObject.SetActive(false); cardIcon.transform.parent.gameObject.SetActive(false); cardN.text = Lang.T(d.name); cardSee.text = Lang.T(d.how); cardHow.text = Lang.T(d.tip);
            cardGoal.text = sv ? "7 – 11" : string.Join("   /   ", d.goals); cardWhy.text = sv ? Lang.T("Win by more for more stars.") : Lang.T("60 seconds. Points needed for 1, 2 and 3 stars.") + (p.proBest[k] > 0 ? " " + Lang.T("Best") + ": " + p.proBest[k] : "");
        }
        public void ProResult(ProDrill d, string score, int best, int streak, int stars, bool fresh, bool win)
        {
            bool sv = d.kind == ProKind.Seven; resTitle.fontSize = 34; resTitle.text = Lang.T(sv ? win ? "You win!" : "You lose" : fresh ? "New record!" : "Time!"); resScore.text = score; for (int i = 0; i < 4; i++) statL[i].text = statV[i].text = "";
            statL[0].text = Lang.T("Stars earned"); statV[0].text = stars + "/3"; statV[0].color = Gold; if (!sv) { statL[1].text = Lang.T("Best"); statV[1].text = best.ToString(); } statL[2].text = Lang.T(sv ? "Longest rally" : "Streak"); statV[2].text = streak.ToString();
            foreach (var o in new[] { bAgain, bNext, bNewCup, bChange, bBracket, bStage, bMap, bLesson }) o.SetActive(false); bRedo.SetActive(true); bLessons.SetActive(true); bLessons.GetComponentInChildren<Text>().text = Lang.T("All drills");
        }
        /// Dòng nhắc hoặc nhận xét của thầy, dùng chung khung mẹo.
        public void CoachTip(string a, string b, Color c) { tipOn = 99; tipA.text = a; tipA.color = c; tipB.text = b; }
        int point = -1; readonly Image[] btnRing = new Image[3];
        /// Khoanh sáng nút nên bấm (-1 là thôi).
        public void Point(int id) => point = id;
        void PulsePoint()
        {
            for (int i = 0; i < 3; i++) { if (!btnRing[i]) btnRing[i] = btn[i].transform.Find("r").GetComponent<Image>(); bool on = i == point; float p = on ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7) : 0; btnRing[i].color = on ? Gold : new Color(1, 1, 1, 0.8f); btnRing[i].transform.localScale = Vector3.one * (on ? 1.06f + 0.14f * p : 1); }
        }
        public void CoachBoard(int good, int tries, int left) { if (nameA != Lang.T("Correct")) Names(Lang.T("Correct"), Lang.T("Balls")); shotL.text = Lang.T("to go"); Score(good, tries, -1, 0); Shots(left); }
        public void CoachResult(bool test, int good, int tries, int stars)
        {
            resTitle.fontSize = 32; resTitle.text = Lang.T(test ? "Test result" : "Lesson complete!"); resScore.text = good + "/" + tries; for (int i = 0; i < 4; i++) statL[i].text = statV[i].text = ""; statL[0].text = Lang.T("Stars earned"); statV[0].text = stars + "/3"; statV[0].color = Gold;
            foreach (var o in new[] { bAgain, bNext, bNewCup, bChange, bBracket, bStage, bMap }) o.SetActive(false); bLessons.GetComponentInChildren<Text>().text = Lang.T("All lessons"); bLesson.SetActive(!test); bRedo.SetActive(test); bLessons.SetActive(true);
        }
    }
}
