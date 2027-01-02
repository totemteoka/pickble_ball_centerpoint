using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Bảng giải đấu và phần thống kê sau trận.
    public partial class Hud
    {
        GameObject cupP; Text cupTeam; readonly Text[] cupAt = new Text[3], cupVs = new Text[3], cupSt = new Text[3]; readonly Image[] cupLine = new Image[3]; readonly CanvasGroup[] cupG = new CanvasGroup[3];
        void BuildCup()
        {
            var root = Fill("Cup", transform); cupP = root.gameObject; Backdrop(root); var r = Fill("in", root); var C = Vector2.one * 0.5f;
            Tx(r, "PICKBALL CENTER POINT CUP", 38, Gold, C, new Vector2(0, 318), new Vector2(740, 50), w: true); cupTeam = Tx(r, "", 28, Color.white, C, new Vector2(0, 262), new Vector2(700, 40));
            for (int i = 0; i < 3; i++)
            {
                var b = R("round" + i, r, C, new Vector2(0, 166 - i * 126), new Vector2(620, 112)); Img(b, "round", new Color32(18, 62, 104, 245)); cupG[i] = b.gameObject.AddComponent<CanvasGroup>(); cupLine[i] = Img(Fill("l", b), "round_line", Color.white);
                Tx(b, Cup.Rounds[i], 30, Color.white, new Vector2(0, 0.5f), new Vector2(26, 20), new Vector2(260, 36), TextAnchor.MiddleLeft); cupAt[i] = Tx(b, "", 21, new Color(1, 1, 1, 0.75f), new Vector2(0, 0.5f), new Vector2(26, -20), new Vector2(260, 28), TextAnchor.MiddleLeft, shadow: false);
                cupVs[i] = Tx(b, "", 27, Color.white, new Vector2(1, 0.5f), new Vector2(-26, 20), new Vector2(320, 36), TextAnchor.MiddleRight); cupSt[i] = Tx(b, "", 22, Gold, new Vector2(1, 0.5f), new Vector2(-26, -20), new Vector2(320, 28), TextAnchor.MiddleRight, shadow: false);
            }
            Pill(r, "Play match", "cupplay", new Vector2(0, -232), new Vector2(620, 74), true); Pill(r, "Menu", "menu", new Vector2(-158, -314), new Vector2(304, 58), false); Pill(r, "New cup", "cupnew", new Vector2(158, -314), new Vector2(304, 58), false);
        }
        public void ShowCup(Cup c)
        {
            string N(int i) => Lang.T(GameConfig.Of(c.who[i]).name); cupTeam.text = N(0) + " · " + N(1);
            for (int i = 0; i < 3; i++)
            {
                cupAt[i].text = Lang.T(View.BeachWorld.Venues[GameConfig.CupVenues[i]]) + (GameConfig.CupVenues[i] == 1 ? "" : " · " + Lang.T(View.BeachWorld.Times[i])); bool done = i < c.round, now = i == c.round; cupVs[i].text = N(2 + i * 2) + " · " + N(3 + i * 2); cupSt[i].text = done ? Lang.T("Won") + " " + c.won[i] + " – " + c.lost[i] : now ? Lang.T("Next match") + " · " + c.Target + " " + Lang.T("points") : "–";
                cupLine[i].color = now ? Gold : new Color(1, 1, 1, 0.3f); cupG[i].alpha = done || now ? 1 : 0.55f;
            }
        }

        readonly Text[] statV = new Text[4], statL = new Text[4]; static readonly string[] Mine = { "Your smashes", "Your winners" }, All = { "Smashes", "Winners" }; Image resRib; GameObject resRays, bAgain, bNext, bNewCup, bChange, bBracket; Text record;
        GameObject resExp; Text resExpT; RectTransform resBar;
        /// Thanh kinh nghiệm dưới bảng kết quả.
        public void ExpNote(Progress p, bool first) { resExp.SetActive(true); resBar.parent.gameObject.SetActive(true); resExpT.color = Color.white; resExpT.text = (first ? Lang.T("First win today: double EXP") + "  ·  " : "") + LevelLine(p); Fill01(resBar, LevelPart(p)); }
        public void ExpHint() { resExp.SetActive(true); resBar.parent.gameObject.SetActive(false); resExpT.color = Gold; resExpT.text = Lang.T("Play as your own character to earn EXP"); }
        void BuildResult()
        {
            var c = Card("Result", out result, 640); var inn = R("in", c, new Vector2(0.5f, 1), new Vector2(0, -178), new Vector2(372, 136)); Img(inn, "round", new Color(0.02f, 0.10f, 0.26f, 0.55f)); resTitle = Ribbon(c, -42, 440, Gold, Ink, 42, out resRib); resRib.transform.SetAsLastSibling(); resRays = c.GetComponent<PopIn>().rays.gameObject; resScore = Tx(c, "", 76, Color.white, new Vector2(0.5f, 1), new Vector2(0, -84), new Vector2(380, 90));
            string[] s = { "Your smashes", "Your winners", "Fastest shot", "Longest rally" };
            for (int i = 0; i < 4; i++) { float y = -186 - i * 31; statL[i] = Tx(c, s[i], 21, new Color(1, 1, 1, 0.8f), new Vector2(0, 1), new Vector2(34, y), new Vector2(230, 28), TextAnchor.MiddleLeft, shadow: false); statV[i] = Tx(c, "", 23, Color.white, new Vector2(1, 1), new Vector2(-34, y), new Vector2(118, 28), TextAnchor.MiddleRight, shadow: false); }
            var big1 = new Vector2(0, -78); var sz = new Vector2(310, 64); var two = new Vector2(0, -156); var s2 = new Vector2(310, 56);
            bAgain = Pill(c, "Play again", "play", big1, sz, true).gameObject; bNext = Pill(c, "Next round", "cupopen", big1, sz, true).gameObject; bNewCup = Pill(c, "New cup", "cupnew", big1, sz, true).gameObject;
            bChange = Pill(c, "Change players", "pick", two, s2, false).gameObject; bBracket = Pill(c, "Bracket", "cupopen", two, s2, false).gameObject; resMenu = (RectTransform)Pill(c, "Menu", "menu", new Vector2(0, -226), s2, false).transform; resReview = Pill(c, "Review", "review", new Vector2(80, -226), new Vector2(150, 56), false).gameObject; ReviewReady(false);
            BuildShareButton(c); { var x = R("exp", c, Mid, new Vector2(0, -284), new Vector2(340, 50)); resExp = x.gameObject; resExpT = Tx(x, "", 19, Color.white, Mid, new Vector2(0, 11), new Vector2(340, 26), shadow: false); resBar = Bar(x, new Vector2(0, -12), new Vector2(320, 9)); } prize = Tx(c, "", 25, Gold, new Vector2(0.5f, 1), new Vector2(0, -318), new Vector2(380, 34)); bStage = Pill(c, "Next stage", "careernext", big1, sz, true).gameObject; bMap = Pill(c, "Journey", "career", two, s2, false).gameObject;
            bLesson = Pill(c, "Next lesson", "coachnext", big1, sz, true).gameObject; bRedo = Pill(c, "Try again", "redo", big1, sz, true).gameObject; bLessons = Pill(c, "All lessons", "learnlist", two, s2, false).gameObject; BuildAfter(c, big1, sz, two, s2); BuildOffer(c);
        }
        /// mode: 0 trận thường, 1 thua ở giải, 2 qua vòng, 3 vô địch, 4 xem máy đấu (champs = đội thắng).
        public void Result(bool win, int a, int b, int mode, int smashes, int winners, float kmh, int rally, string champs = null)
        {
            ReviewReady(false); prize.text = ""; resExp.SetActive(false); bOne.SetActive(false); bTwo.SetActive(false); bLesson.SetActive(false); bRedo.SetActive(false); bLessons.SetActive(false); bStage.SetActive(false); bMap.SetActive(false); foreach (var v in statV) v.color = Color.white; statL[2].text = Lang.T("Fastest shot"); statL[3].text = Lang.T("Longest rally");
            for (int i = 0; i < 2; i++) statL[i].text = Lang.T((mode == 4 ? All : Mine)[i]); resTitle.fontSize = mode == 4 ? 30 : 42; bool joy = win || mode > 2; resRays.SetActive(joy); resRib.color = joy ? Gold : new Color32(120, 146, 190, 255); resTitle.color = joy ? Ink : Color.white;
            resTitle.text = mode == 4 ? champs : Lang.T(mode == 3 ? "CHAMPIONS!" : win ? "You win!" : "You lose"); resScore.text = a + " – " + b;
            statV[0].text = smashes.ToString(); statV[1].text = winners.ToString(); statV[2].text = Mathf.RoundToInt(kmh) + " km/h"; statV[3].text = rally + " " + Lang.T("shots");
            bAgain.SetActive(mode < 2 || mode == 4); bNext.SetActive(mode == 2); bNewCup.SetActive(mode == 3); bChange.SetActive((mode == 0 || mode == 4) && GameConfig.ChoosePlayers); bBracket.SetActive(mode == 1);
        }
        public void Record(int wins, int games, int streak, int cups) => record.text = games == 0 ? "" : Lang.T("Wins") + " " + wins + "/" + games + "   ·   " + Lang.T("Streak") + " " + streak + "   ·   " + Lang.T("Cups") + " " + cups;
    }
}
