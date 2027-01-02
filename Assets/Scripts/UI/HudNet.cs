using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang chơi với bạn qua mạng: mở phòng lấy mã, gõ mã của bạn, chờ bạn vào; và mấy thứ nhỏ trong trận.
    public partial class Hud
    {
        public static readonly string[] Says = { "Nice shot!", "So close!", "Ha ha!", "Good game!" };
        GameObject rmPick, rmWait; Text rmNote, rmCode, rmInfo, rmWaitT; readonly Text[] rmDig = new Text[6]; string rmTyped = ""; GameObject rmBusy; float rmT;
        void BuildOnline()
        {
            var b = PageBox("online", "Play with a friend", "duo"); rmNote = Tx(b, "", 21, Color.white, Mid, new Vector2(0, -198), new Vector2(880, 30), shadow: false); var nb = rmNote.rectTransform; Tall(rmNote, 0, -418, 1, 440, 60); Wrap(rmNote, 21);
            // chọn: mời bạn hoặc vào phòng của bạn
            var p = R("pick", b, Mid, Vector2.zero, new Vector2(940, 400)); rmPick = p.gameObject; var c = R("make", p, Mid, new Vector2(-222, -12), new Vector2(420, 336)); Img(c, "round", Coral); Tx(c, "Invite a friend", 32, Color.white, Mid, new Vector2(0, 138), new Vector2(390, 40), shadow: false);
            for (int i = 0; i < 4; i++) KindRow(c, i); Icon(c, "Create room", new Vector2(0, -124), new Vector2(310, 64), null, Gold, () => Do("makeroom"), 29); Tall(c, 0, 186);
            var j = R("join", p, Mid, new Vector2(222, -12), new Vector2(420, 336)); Img(j, "round", Teal); Tx(j, "Join a friend", 32, Color.white, Mid, new Vector2(0, 138), new Vector2(390, 40), shadow: false); var h = Tx(j, "Type the 6 numbers your friend sent you.", 20, Color.white, Mid, new Vector2(0, 104), new Vector2(390, 28), shadow: false); Tall(j, 0, -170);
            for (int i = 0; i < 6; i++) { var r = R("d" + i, j, Mid, new Vector2((i - 2.5f) * 62, 54), new Vector2(54, 58)); Img(r, "round", new Color(0.02f, 0.10f, 0.20f, 0.85f)); rmDig[i] = Tx(r, "", 40, Gold, Mid, Vector2.zero, new Vector2(54, 54), shadow: false); }
            for (int i = 0; i < 11; i++) { int k = i; string s = i < 10 ? ((i + 1) % 10).ToString() : ""; var r = R("k" + i, j, Mid, new Vector2((i % 6 - 2.5f) * 65, -28 - i / 6 * 74), new Vector2(60, 66)); if (i == 10) { r.sizeDelta = new Vector2(125, 66); r.anchoredPosition += new Vector2(32.5f, 0); } Img(r, "round", i == 10 ? Coral : Panel, true); if (i == 10) { var a = R("i", r, Mid, new Vector2(-2, 3), Vector2.one * 30); Img(a, "arrow", Color.white); a.localScale = new Vector3(-1, 1, 1); } else Tx(r, s, 34, Color.white, Mid, new Vector2(0, 3), new Vector2(58, 44)); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Digit(k == 10 ? "" : s)); }
            // chờ bạn vào
            var w = R("wait", b, Mid, new Vector2(0, -12), new Vector2(600, 336)); rmWait = w.gameObject; Img(w, "round", Panel); Img(Fill("l", w, 4), "round_line", new Color(1, 1, 1, 0.25f)); Tx(w, "Room code", 24, Pale, Mid, new Vector2(0, 138), new Vector2(560, 30), shadow: false); rmCode = Tx(w, "", 92, Gold, Mid, new Vector2(0, 74), new Vector2(560, 100), w: true); rmInfo = Tx(w, "", 21, Pale, Mid, new Vector2(0, 14), new Vector2(560, 28), shadow: false);
            Icon(w, "Send invite", new Vector2(0, -48), new Vector2(380, 74), null, Gold, () => Do("invite"), 32); var q = R("busy", w, Mid, new Vector2(0, -122), Vector2.one * 44); Img(q, "ball", Color.white); rmBusy = q.gameObject; rmWaitT = Tx(w, "Waiting for your friend…", 24, Color.white, Mid, new Vector2(0, -122), new Vector2(440, 34), shadow: false); Tall(w, 0, 60, 0.76f); BuildChat();
        }
        void Digit(string s) { if (s == "") { if (rmTyped.Length > 0) rmTyped = rmTyped.Substring(0, rmTyped.Length - 1); } else if (rmTyped.Length < 6) rmTyped += s; Do("tick"); rmNote.text = ""; Typed(); if (s != "" && rmTyped.Length == 6) Do("code:" + rmTyped); }
        void Typed() { for (int i = 0; i < 6; i++) rmDig[i].text = i < rmTyped.Length ? rmTyped[i].ToString() : ""; }
        /// Bốn kiểu chơi: ba kiểu chạy được, kiểu bốn người thật còn khoá tới khi có máy chủ lớn hơn.
        public static readonly string[] KindNames = { "One on one", "Doubles as rivals", "Doubles as a team", "Four players" }, KindHelp = { "A fair match: skills and gear do not count here.", "You and your friend each get an AI partner.", "You and your friend against two AI players." };
        readonly Image[] rmKind = new Image[4]; readonly Text[] rmKindT = new Text[4];
        void KindRow(RectTransform c, int i)
        {
            bool soon = i == 3; var r = R("kind" + i, c, Mid, new Vector2(0, 92 - i * 52), new Vector2(392, 47)); rmKind[i] = Img(r, "round", new Color(0.02f, 0.10f, 0.20f, 0.55f), true); Img(R("i", r, Mid, new Vector2(-168, 2), Vector2.one * 34), soon ? "lock" : new[] { "duel", "court", "duo" }[i], Color.white);
            var t = rmKindT[i] = Tx(r, KindNames[i], 23, Color.white, Mid, new Vector2(soon ? -48 : 22, 2), new Vector2(soon ? 190 : 330, 34), shadow: false); t.alignment = TextAnchor.MiddleLeft; r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("netkind:" + i));
            if (soon) { var g = R("soon", r, Mid, new Vector2(120, 1), new Vector2(140, 32)); Img(g, "round", Gold); Tx(g, "Coming soon", 18, Ink, Mid, new Vector2(0, 1), new Vector2(126, 26), shadow: false); }
        }
        public void NetKind(int n) { for (int i = 0; i < 4; i++) { rmKind[i].color = i == n ? Gold : new Color(0.02f, 0.10f, 0.20f, 0.55f); rmKindT[i].color = i == n ? Ink : i == 3 ? Pale : Color.white; } rmNote.color = Pale; rmNote.text = Lang.T(KindHelp[n]); }
        public void ShowOnline(int kind) { rmPick.SetActive(true); rmWait.SetActive(false); rmTyped = ""; Typed(); NetKind(kind); }
        /// Dòng chữ dưới trang; sai thì xoá mã đã gõ để gõ lại.
        public void RoomNote(string s, bool bad) { rmNote.text = Lang.T(s); rmNote.color = bad ? new Color(1f, 0.78f, 0.42f) : Color.white; if (bad) { rmTyped = ""; Typed(); rmPick.SetActive(true); rmWait.SetActive(false); } }
        public void Room(string code, string info) { rmPick.SetActive(false); rmWait.SetActive(true); rmCode.text = code.Substring(0, 3) + " " + code.Substring(3); rmInfo.text = info; rmNote.text = ""; }

        // ---------- Trong trận ----------
        GameObject chatBtn, chatBox; RectTransform netR; Text netT; Image netPing; string netSay;
        void BuildChat()
        {
            var p = play.transform; var r = R("Chat", p, Vector2.one, new Vector2(-44, -88), new Vector2(52, 52)); Img(r, "disc", new Color(0.16f, 0.20f, 0.24f, 0.72f), true); Img(R("i", r, Mid, Vector2.zero, Vector2.one * 34), "heart", Color.white); chatBtn = r.gameObject; r.gameObject.AddComponent<Button>().onClick.AddListener(() => chatBox.SetActive(!chatBox.activeSelf));
            var b = R("ChatBox", p, Vector2.one, new Vector2(-104, -88), new Vector2(190, 4 * 50 + 8)); Img(b, "round", new Color(0.03f, 0.12f, 0.2f, 0.94f), true); chatBox = b.gameObject; for (int i = 0; i < Says.Length; i++) { int k = i; var q = R("s" + i, b, new Vector2(0.5f, 1), new Vector2(0, -6 - i * 50), new Vector2(178, 46)); Img(q, "round", Panel, true); Tx(q, Says[i], 22, Color.white, Mid, new Vector2(0, 2), new Vector2(164, 34), shadow: false); q.gameObject.AddComponent<Button>().onClick.AddListener(() => { chatBox.SetActive(false); Do("say:" + k); }); }
            netR = R("NetWait", p, Mid, new Vector2(0, 96), new Vector2(380, 54)); Img(netR, "round", new Color(0.03f, 0.12f, 0.2f, 0.94f)); Img(Fill("l", netR), "round_line", Gold); netT = Tx(netR, "", 25, Gold, Mid, Vector2.zero, new Vector2(350, 40), shadow: false); var d = R("Ping", p, Vector2.one, new Vector2(-102, -44), Vector2.one * 15); netPing = Img(d, "disc", Color.white); Chats(false);
        }
        public void Chats(bool on) { chatBtn.SetActive(on); chatBox.SetActive(false); netPing.gameObject.SetActive(on); if (!on) NetState(null, 0); }
        /// Chữ chờ giữa sân, và chấm màu báo đường truyền: xanh tốt, vàng hơi chậm, đỏ chậm.
        public void NetState(string s, float ms) { netR.gameObject.SetActive(s != null); if (s != null && s != netSay) netT.text = Lang.T(s); netSay = s; netPing.color = ms < 160 ? new Color32(96, 220, 130, 255) : ms < 320 ? Gold : new Color32(240, 84, 64, 255); }
        public void AgainWait() { bOneT.text = Lang.T("Waiting for your friend…"); bOne.GetComponent<CanvasGroup>().alpha = 0.6f; }
        public void NoAgain() => bOne.SetActive(false);
        void OnlineTick() { if (!rmWait.activeInHierarchy) return; rmT += Time.unscaledDeltaTime; float k = Mathf.Repeat(rmT, 0.7f) / 0.7f; var r = (RectTransform)rmBusy.transform; r.anchoredPosition = new Vector2(-rmWaitT.preferredWidth * 0.5f * rmWaitT.transform.localScale.x - 36, -130 + 26 * 4 * k * (1 - k)); r.localRotation = Quaternion.Euler(0, 0, -rmT * 200); }
    }
}
