using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Cả mặt sân là chỗ vuốt: một ngón, vuốt đủ dài thì đánh luôn, không đợi nhấc tay.
    public class SwipePad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public bool down, fired; public Vector2 from, at; public Vector2? done; int ptr = -99;
        static float Side => Mathf.Max(1, Mathf.Min(Screen.width, Screen.height)); public Vector2 Move => (at - from) / Side;
        public void OnPointerDown(PointerEventData e) { if (down) return; down = true; fired = false; ptr = e.pointerId; from = at = e.position; }
        public void OnDrag(PointerEventData e) { if (e.pointerId != ptr || fired) return; at = e.position; if (Move.magnitude > Swipe.Fire) { fired = true; done = Move; } }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != ptr) return; if (!fired) { at = e.position; done = Move; } down = false; ptr = -99; }
        void OnDisable() { down = fired = false; done = null; ptr = -99; }
    }

    /// Kiểu chơi một ngón và menu mở dần.
    public partial class Hud
    {
        public SwipePad swipe; RectTransform swLine, swTip; Image swLineI, swTipI; Text swT, swHint; RectTransform swBar; Image swBarI; int swDone; bool swOn, swHigh; float swA; static readonly Color[] SwCol = { new Color32(255, 196, 50, 255), new Color32(70, 220, 190, 255), new Color32(120, 190, 255, 255) };
        static readonly string[] SwName = { "Drive", "Soft", "Lob" };
        void BuildSwipe()
        {
            var p = play.transform; var r = Fill("Swipe", p); r.SetAsFirstSibling(); r.offsetMin = Vector2.one * -400; r.offsetMax = Vector2.one * 400; Img(r, null, Color.clear, true); swipe = r.gameObject.AddComponent<SwipePad>();
            swLine = R("line", p, Vector2.zero, Vector2.zero, new Vector2(10, 16), new Vector2(0, 0.5f)); swLineI = Img(swLine, "round", Gold); swTip = R("tip", p, Vector2.zero, Vector2.zero, Vector2.one * 46, Mid); swTipI = Img(swTip, "disc", Gold); swT = Tx(p, "", 30, Color.white, Vector2.zero, Vector2.zero, new Vector2(240, 40), w: true); swT.rectTransform.pivot = Mid;
            swBar = R("hint", p, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(560, 36)); swBarI = Img(swBar, "round", new Color(0.03f, 0.12f, 0.2f, 0.8f)); swHint = Tx(swBar, "", 20, Color.white, Mid, Vector2.zero, new Vector2(540, 34), shadow: false); swLine.gameObject.SetActive(false); swTip.gameObject.SetActive(false); r.gameObject.SetActive(false); swBar.gameObject.SetActive(false);
        }
        public void Swiped() => swDone++;
        /// Bật tắt kiểu vuốt: giấu cần và ba nút, trả lại đúng như cũ khi tắt.
        public void Swiping(bool on)
        {
            if (on != swOn) { swOn = on; swipe.gameObject.SetActive(on); swBar.gameObject.SetActive(on); if (!on) { swA = 0; foreach (var g in new Component[] { swLine, swTip, swT }) g.gameObject.SetActive(false); stick.gameObject.SetActive(true); hint.gameObject.SetActive(true); foreach (var b in btn) b.gameObject.SetActive(true); } }
            if (!on) return; if (stick.gameObject.activeSelf) { stick.gameObject.SetActive(false); hint.gameObject.SetActive(false); foreach (var b in btn) b.gameObject.SetActive(false); }
            bool move = swipe.down || swA > 0; swA = swipe.down && !swipe.fired ? 1 : Mathf.MoveTowards(swA, 0, Time.unscaledDeltaTime * 3.2f); var s = Swipe.Read(swipe.Move, swHigh); bool see = move && swA > 0 && !(s.tap && swipe.down); foreach (var g in new Component[] { swLine, swTip, swT }) if (g.gameObject.activeSelf != see) g.gameObject.SetActive(see);
            if (see)
            {
                var box = (RectTransform)play.transform; RectTransformUtility.ScreenPointToLocalPointInRectangle(box, swipe.from, null, out var a); RectTransformUtility.ScreenPointToLocalPointInRectangle(box, swipe.at, null, out var z); a -= box.rect.min; z -= box.rect.min; var d = z - a; var c = s.btn == 0 && swHigh ? new Color(1, 0.48f, 0.14f) : SwCol[s.btn];
                swLine.anchoredPosition = a; swLine.sizeDelta = new Vector2(d.magnitude, 18); swLine.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); swTip.anchoredPosition = z; swTip.localScale = Vector3.one * (1 + (1 - swA) * 0.8f); c.a = 0.55f * swA; swLineI.color = c; c.a = 0.9f * swA; swTipI.color = c;
                swT.text = Lang.T(s.btn == 0 && swHigh ? "SMASH" : SwName[s.btn]); c.a = swA; swT.color = Color.Lerp(c, new Color(1, 1, 1, swA), 0.5f); swT.rectTransform.anchoredPosition = z + new Vector2(0, 52);
            }
            // lời nhắc dưới đáy: đánh quen tay rồi thì chỉ còn hiện lúc có bóng để đập
            bool show = swHigh || swDone < 8 && tipOn < 0; if (swBar.gameObject.activeSelf != show) swBar.gameObject.SetActive(show); if (!show) return; float w = ((RectTransform)play.transform).rect.width, q = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 16); swHint.text = Lang.T(swHigh ? "Swipe up to smash!" : "Swipe up: drive. Short: soft. Down: lob.");
            swBar.sizeDelta = new Vector2(Mathf.Min(swHint.preferredWidth + 44, w - 30), 36); swHint.rectTransform.sizeDelta = swBar.sizeDelta - new Vector2(28, 2); swBarI.color = swHigh ? Color.Lerp(new Color(0.95f, 0.40f, 0.08f, 0.95f), new Color(1f, 0.66f, 0.12f, 1), q) : new Color(0.03f, 0.12f, 0.2f, 0.8f); swBar.localScale = Vector3.one * (swHigh ? 1.35f + 0.08f * q : 1);
        }

        // ---------- Menu mở dần ----------
        class Gate { public string act; public GameObject go, pad; public Text lv; public CanvasGroup g; }
        readonly List<Gate> gates = new List<Gate>(); int menuLv = MenuPlan.Top;
        RectTransform Gated(RectTransform r, string act)
        {
            var k = new Gate { act = act, go = r.gameObject, g = r.gameObject.AddComponent<CanvasGroup>() }; var b = r.GetComponent<Button>(); b.onClick.RemoveAllListeners(); b.onClick.AddListener(() => Do(Shut(act) ? "shut:" + act : act));
            var c = R("gate", r, new Vector2(0, 1), new Vector2(-4, 8), new Vector2(70, 26)); Img(c, "round", Gold); Img(R("k", c, Mid, new Vector2(-22, 0), Vector2.one * 20), "lock", Color.white); k.lv = Tx(c, "", 15, Ink, Mid, new Vector2(10, 0), new Vector2(42, 20), shadow: false); k.pad = c.gameObject; gates.Add(k); return r;
        }
        bool Shut(string act) => MenuPlan.Opens(act) > menuLv && prog?.Next?.go != act;
        /// Nút đã mở thì sáng, nút của cấp kế tiếp thì mờ kèm khoá, xa hơn nữa thì giấu hẳn cho thoáng.
        public void Gates(int level) { menuLv = level; foreach (var k in gates) { bool shut = Shut(k.act); k.go.SetActive(!shut || MenuPlan.Opens(k.act) == level + 1); k.pad.SetActive(shut); k.g.alpha = shut ? 0.55f : 1; k.lv.text = string.Format(Lang.T("Lv {0}"), MenuPlan.Opens(k.act)); } clubTile.gameObject.SetActive(level >= MenuPlan.Opens("club") || prog.ClubOpen); }
    }
}
