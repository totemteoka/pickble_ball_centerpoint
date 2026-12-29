using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Màn chọn nhân vật: bạn -> đồng đội -> hai đối thủ; đánh đơn: bạn -> đối thủ. Kèm ba mức độ khó.
    public partial class Hud
    {
        public readonly List<int> picks = new List<int>();
        static readonly string[] Step = { "Choose your player", "Choose your partner", "Choose opponent 1", "Choose opponent 2", "Ready to play" }, WStep = { "Choose team 1", "Choose team 1", "Choose team 2", "Choose team 2", "Ready to play" }, WSlot = { "Team 1", "Team 1", "Team 2", "Team 2" }, Slot = { "You", "Partner", "Opponent 1", "Opponent 2" },
            OStep = { "Choose your player", "Choose your opponent", "", "", "Ready to play" }, OSlot = { "You", "Opponent", "", "" }, DStep = { "Player 1, choose", "Player 2, choose", "", "", "Ready to play" }, DSlot = { "Player 1", "Player 2", "", "" };
        string[] Steps => duoPick ? DStep : watchPick ? WStep : onePick ? OStep : Step; string[] Slots => duoPick ? DSlot : watchPick ? WSlot : onePick ? OSlot : Slot;
        bool onePick, levelPick, duoPick; public System.Func<int> levelOf; RectTransform levelR; readonly Image[] levelBg = new Image[3]; readonly Text[] levelT = new Text[3];
        static readonly Color[] SlotCol = { new Color32(247, 184, 44, 255), new Color32(64, 190, 170, 255), new Color32(232, 96, 78, 255), new Color32(232, 96, 78, 255) };
        class Card3 { public Image frame, tagBg; public Text tag; public CanvasGroup g; public RawImage face; public Text name; public readonly Image[] bar = new Image[3]; public GameObject add; }
        Color ColOf(int i) => watchPick ? SlotCol[i < 2 ? 1 : 2] : onePick && i > 0 ? SlotCol[2] : SlotCol[i];   // mode xem: mỗi đội một màu
        GameObject pick; Text pickTitle; readonly Card3[] cards = new Card3[9]; readonly Text[] slotName = new Text[4], slotTag = new Text[4]; bool watchPick; readonly Image[] slotLine = new Image[4]; Image goBg; CanvasGroup goG;

        void BuildPick()
        {
            var root = Fill("Pick", transform); pick = root.gameObject; Img(root, null, new Color(0.02f, 0.07f, 0.13f, 0.72f), true); var r = Fill("in", root); var foot = new List<RectTransform>(); var C = Vector2.one * 0.5f;
            pickTitle = Tx(r, "", 38, Color.white, C, new Vector2(0, 382), new Vector2(700, 50), w: true);
            for (int i = 0; i < 4; i++)
            {
                var s = R("slot", r, C, new Vector2((i - 1.5f) * 180, 310), new Vector2(170, 62)); Img(s, "round", new Color(0.03f, 0.10f, 0.16f, 0.9f)); slotLine[i] = Img(Fill("l", s), "round_line", SlotCol[i]);
                slotTag[i] = Tx(s, "", 16, SlotCol[i], C, new Vector2(0, 15), new Vector2(160, 20), shadow: false); slotName[i] = Tx(s, "", 23, Color.white, C, new Vector2(0, -10), new Vector2(160, 28), shadow: false);
            }
            for (int i = 0; i < cards.Length; i++)
            {   // thẻ cuối là nhân vật tự tạo, xếp lên đầu và chỉ dành cho chỗ của bạn
                int id = i; var c = GameConfig.Of(i); var k = cards[i] = new Card3();
                var b = R("card" + i, r, C, new Vector2((i % 4 - 1.5f) * 180, i < 4 ? 142 : -130), new Vector2(170, 260)); Img(b, "round", new Color32(18, 62, 104, 250), true); k.g = b.gameObject.AddComponent<CanvasGroup>();
                k.face = R("face", b, new Vector2(0.5f, 1), new Vector2(0, -9), new Vector2(152, 134)).gameObject.AddComponent<RawImage>(); k.face.raycastTarget = false;
                k.name = Tx(b, id == Persona.Id ? "" : c.name, 26, Color.white, new Vector2(0.5f, 1), new Vector2(0, -145), new Vector2(160, 32), shadow: false);
                k.bar[0] = Stat(b, "Speed", c.card[0], -182); k.bar[1] = Stat(b, "Power", c.card[1], -204); k.bar[2] = Stat(b, "Control", c.card[2], -226); if (i == Persona.Id) { var ad = R("add", b, new Vector2(0.5f, 1), new Vector2(0, -34), Vector2.one * 84); Img(ad, "user", Gold); k.add = ad.gameObject; }
                k.frame = Img(Fill("line", b), "round_line", new Color(1, 1, 1, 0.35f));
                var t = R("tag", b, new Vector2(0.5f, 1), new Vector2(0, -113), new Vector2(120, 28)); k.tagBg = Img(t, "round", Gold); k.tag = Tx(t, "", 18, new Color32(20, 26, 34, 255), C, Vector2.zero, new Vector2(120, 28), shadow: false);
                b.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (id == Persona.Id) { if (!GameConfig.Mine.made) { onAction?.Invoke("me"); return; } if (picks.Count > 0) return; } if (picks.Count < need && !picks.Contains(id)) { picks.Add(id); onAction?.Invoke("tick"); RefreshPick(); } });
            }
            levelR = R("levels", r, C, new Vector2(0, -388), new Vector2(480, 54)); Img(levelR, "round", new Color(0.03f, 0.10f, 0.16f, 0.9f));
            for (int i = 0; i < 3; i++)
            {
                int id = i; var b = R("level" + i, levelR, C, new Vector2((i - 1) * 158, 0), new Vector2(152, 44)); levelBg[i] = Img(b, "round", Gold, true); levelT[i] = Tx(b, ((Level)i).ToString(), 23, Color.white, C, Vector2.zero, new Vector2(138, 40), shadow: false);
                b.gameObject.AddComponent<Button>().onClick.AddListener(() => onAction?.Invoke("level" + id));
            }
            int first = r.childCount;
            Small(r, "Back", new Vector2(-270, -312), 170, () => { if (picks.Count == 0) onAction?.Invoke("menu"); else { picks.RemoveAt(picks.Count - 1); onAction?.Invoke("tick"); RefreshPick(); } });
            Small(r, "Random", new Vector2(-90, -312), 170, () => { while (picks.Count < need) { int x = Random.Range(0, 8); if (!picks.Contains(x)) picks.Add(x); } onAction?.Invoke("tick"); RefreshPick(); });
            var go = R("go", r, C, new Vector2(180, -312), new Vector2(350, 64)); goBg = Img(go, "round", Gold, true); goG = go.gameObject.AddComponent<CanvasGroup>(); Tx(go, "Start match", 28, new Color32(30, 34, 40, 255), C, Vector2.zero, new Vector2(340, 50), shadow: false);
            go.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (picks.Count == need) onAction?.Invoke("start"); });
            for (int i = first; i < r.childCount; i++) foot.Add((RectTransform)r.GetChild(i));
            Fit(r, 1440, 480).layout = wide =>
            {   // nằm ngang trên điện thoại: tám người một hàng
                pickTitle.rectTransform.anchoredPosition = new Vector2(0, wide ? 206 : 382); wideNow = wide; PlaceSlots();
                PlaceCards();
                foreach (var f in foot) f.anchoredPosition = new Vector2(f.anchoredPosition.x, wide ? -199 : -312);
            };
        }
        bool wideNow;
        void PlaceCards()
        {
            bool mine = !watchPick; int n = mine ? 9 : 8; cards[Persona.Id].g.gameObject.SetActive(mine);
            for (int i = 0; i < n; i++)
            {
                int p = mine ? (i + 1) % 9 : i; var r = (RectTransform)cards[i].g.transform; r.localScale = Vector3.one * (!mine ? 1 : wideNow ? 0.90f : 0.84f);
                r.anchoredPosition = wideNow ? new Vector2((p - (n - 1) * 0.5f) * (mine ? 159 : 178), -27) : !mine ? new Vector2((p % 4 - 1.5f) * 180, p < 4 ? 142 : -130) : p < 5 ? new Vector2((p - 2) * 150, 142) : new Vector2((p - 6.5f) * 150, -92);
            }
        }
        void RefreshMine() { var k = cards[Persona.Id]; var c = GameConfig.Of(Persona.Id); bool made = GameConfig.Mine.made; k.add.SetActive(!made); k.face.enabled = made; k.name.text = made ? c.name : Lang.T("Create yours"); for (int i = 0; i < 3; i++) k.bar[i].rectTransform.sizeDelta = new Vector2(made ? 84 * c.card[i] / 10f : 0, 8); }
        /// Hàng ô đã chọn; màn ngang thì nút độ khó nằm cùng hàng, cả cụm canh giữa.
        void PlaceSlots()
        {
            float y = wideNow ? 142 : 310, x0 = wideNow && levelPick ? -250 : 0;
            for (int i = 0; i < 4; i++) ((RectTransform)slotLine[i].transform.parent).anchoredPosition = new Vector2(x0 + (i - (need - 1) * 0.5f) * 180, y);
            levelR.anchoredPosition = wideNow ? new Vector2(need * 90 + 8, 142) : new Vector2(0, -388); levelR.localScale = Vector3.one * (wideNow ? 1.05f : 1);
        }
        void Small(Transform p, string label, Vector2 pos, float w, System.Action act)
        { var C = Vector2.one * 0.5f; var r = R(label, p, C, pos, new Vector2(w, 64)); Img(r, "round", new Color(1, 1, 1, 0.18f), true); Tx(r, label, 24, Color.white, C, Vector2.zero, new Vector2(w, 50)); r.gameObject.AddComponent<Button>().onClick.AddListener(() => act()); }
        Image Stat(Transform p, string label, int v, float y)
        {
            Tx(p, label, 15, new Color(1, 1, 1, 0.8f), new Vector2(0, 1), new Vector2(12, y), new Vector2(60, 18), TextAnchor.MiddleLeft, shadow: false);
            var bg = R("bg", p, new Vector2(0, 1), new Vector2(74, y - 5), new Vector2(84, 8)); Img(bg, null, new Color(0, 0, 0, 0.4f)); return Img(R("v", bg, new Vector2(0, 0.5f), Vector2.zero, new Vector2(84 * v / 10f, 8)), null, new Color32(96, 200, 190, 255));
        }

        public void SetFaces(Texture[] t) { for (int i = 0; i < cards.Length; i++) cards[i].face.texture = t[i]; }
        public int need = 4;
        /// n = 4 chọn cả trận, n = 2 chỉ chọn đội của bạn cho giải, hoặc bạn và đối thủ khi đánh đơn (one). levels = kèm nút độ khó.
        public void BeginPick(int n = 4, bool watching = false, bool one = false, bool levels = false, bool duo = false) { duoPick = duo; watchPick = watching; onePick = one; levelPick = levels; need = n; for (int i = 0; i < 4; i++) slotLine[i].transform.parent.gameObject.SetActive(i < n); PlaceSlots(); PlaceCards(); RefreshMine(); picks.Clear(); RefreshPick(); }
        void RefreshPick()
        {
            int n = picks.Count; pickTitle.text = Lang.T(Steps[n == need ? 4 : n]); levelR.gameObject.SetActive(levelPick); int lv = levelOf?.Invoke() ?? 0; for (int i = 0; i < 3; i++) { levelBg[i].color = i == lv ? Gold : new Color(1, 1, 1, 0.10f); levelT[i].color = i == lv ? new Color32(30, 34, 40, 255) : Color.white; } goG.alpha = n == need ? 1 : 0.35f;
            for (int i = 0; i < 4; i++) { slotTag[i].text = Lang.T(Slots[i]); slotName[i].text = i < n ? Lang.T(GameConfig.Of(picks[i]).name) : i == n ? "?" : "–"; var c = ColOf(i); slotTag[i].color = c; c.a = i <= n ? 1 : 0.25f; slotLine[i].color = c; }
            for (int i = 0; i < cards.Length; i++)
            {
                int at = picks.IndexOf(i); var k = cards[i]; k.tagBg.gameObject.SetActive(at >= 0); k.g.alpha = at >= 0 || n < need && !(i == Persona.Id && n > 0) ? 1 : 0.45f; k.frame.color = at >= 0 ? ColOf(at) : new Color(1, 1, 1, 0.35f);
                if (at >= 0) { k.tagBg.color = ColOf(at); k.tag.text = Lang.T(Slots[at]); }
            }
        }
    }
}
