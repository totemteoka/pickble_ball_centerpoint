using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang chơi thử padel: bảng so hai môn và nút vào trận.
    public partial class Hud
    {
        static readonly string[] PadelRows = { "Court", "6.1 × 13.4 m", "10 × 20 m", "Around it", "Open", "Glass and wire mesh", "Serve", "One try", "Two tries, after a bounce", "At the net", "Kitchen: no volleys", "Volley from anywhere", "Score", "To 11, serving side only", "15, 30, 40, like tennis", "Ball", "Plastic with holes", "Felt, like tennis", "Racket", "Flat and solid", "Thick, with holes" };
        Text padelBest;
        void BuildPadel()
        {
            var b = PageBox("padel", "Try padel", "practice"); var t = R("table", b, Mid, new Vector2(-152, -36), new Vector2(624, 350)); Img(t, "round", Shade); Tall(t, 0, 112, 1, 460, 480);
            void Head(string s, float x, float w, Color c, float tx, float tw) { var r = R("head", t, Mid, new Vector2(x, 150), new Vector2(w, 36)); Img(r, "round", c); Tx(r, s, 22, Color.white, Mid, new Vector2(0, 1), new Vector2(w - 14, 30), shadow: false); Tall(r, tx, 212, 1, tw, 36); }
            Head("Pickleball", -52, 226, Teal, -38, 158); Head("Padel", 186, 230, Coral, 132, 170);
            for (int i = 0; i < 7; i++)
            {
                float y = 110 - i * 43, ty = 164 - i * 57; void Cell(string s, float x, float w, Color c, float tx, float tw) { var q = Tx(t, s, 19, c, Mid, new Vector2(x, y), new Vector2(w, 42), shadow: false); Wrap(q, 19); Tall(q, tx, ty, 1, tw, 54); }
                if (i > 0) { var l = R("line", t, Mid, new Vector2(0, y + 21.5f), new Vector2(596, 1)); Img(l, null, new Color(1, 1, 1, 0.14f)); Tall(l, 0, ty + 28.5f, 1, 436, 1); }
                Cell(PadelRows[i * 3], -236, 130, Gold, -172, 100); Cell(PadelRows[i * 3 + 1], -52, 220, Color.white, -38, 152); Cell(PadelRows[i * 3 + 2], 186, 228, Color.white, 132, 166);
            }
            var c2 = R("go", b, Mid, new Vector2(318, -36), new Vector2(292, 350)); Img(c2, "round", Panel); Img(Fill("l", c2, 4), "round_line", new Color(1, 1, 1, 0.25f)); Tall(c2, 0, -282, 1, 460, 282);
            var pic = R("i", c2, Mid, new Vector2(0, 112), Vector2.one * 92); Img(pic, "court", Color.white); Tall(pic, -168, 86, 0.9f); var d = Tx(c2, "A short doubles match on a glass court. First to win 2 games.", 21, Color.white, Mid, new Vector2(0, 16), new Vector2(264, 90), shadow: false); Wrap(d, 21); Tall(d, 46, 86, 1, 310, 90);
            padelBest = Tx(c2, "", 18, Gold, Mid, new Vector2(0, -58), new Vector2(264, 50), shadow: false); Wrap(padelBest, 18); Tall(padelBest, 0, 6, 1, 420, 46); Tall(Icon(c2, "Play padel", new Vector2(0, -128), new Vector2(248, 66), null, Gold, () => Do("padelplay"), 29), 0, -72, 1, 380, 76);
        }
        public void ShowPadel(int rally, int glass) => padelBest.text = rally == 0 ? Lang.T("Which one is more fun? See for yourself.") : Lang.T("Your longest rally") + ": " + rally + "\n" + Lang.T("Hits off the glass") + ": " + glass;

        /// Ô đếm cú thành ô số ván: rộng hơn, chữ nhỏ hơn. Trận pickleball thì trả như cũ.
        public void PadelBoard(bool on)
        {
            shotBox.sizeDelta = new Vector2(on ? 92 : 56, 54); shotBox.anchoredPosition = new Vector2(on ? 78 : 58, shotBox.anchoredPosition.y); shots.fontSize = on ? 32 : 43; shots.rectTransform.sizeDelta = new Vector2(on ? 88 : 60, 50); shotL.rectTransform.anchoredPosition = new Vector2(on ? 135 : 97, shotL.rectTransform.anchoredPosition.y); ((RectTransform)shotBox.Find("cut")).sizeDelta = shotBox.sizeDelta * new Vector2(1, 0) + Vector2.up; if (!on) { shotL.text = Lang.T("shots"); lastShots = -1; }
        }

        /// Bảng điểm padel: điểm trong ván kiểu quần vợt, số ván ở ô bên dưới; số bóng cạnh tên là số quả giao còn lại.
        public void PadelScore(string a, string b, int serving, int tries, int ga, int gb)
        {
            for (int t = 0; t < 2; t++) { var s = t == 0 ? a : b; if (scoreT[t].text != s) { scoreT[t].text = s; flipT[t] = 0; } for (int i = 0; i < 2; i++) balls[t][i].enabled = serving == t && i < tries; }
            var g = ga + "–" + gb; if (shots.text != g) { shots.text = g; shotPop = 1; } lastShots = -1; shotL.text = Lang.T("games");
        }
    }
}
