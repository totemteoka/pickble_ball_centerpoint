using UnityEngine;
using UnityEngine.EventSystems;

namespace Pickle.UI
{
    public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform knob; public float radius = 46; public Vector2 value; RectTransform rt;
        void Awake() => rt = (RectTransform)transform;
        public void OnPointerDown(PointerEventData e) => OnDrag(e);
        public void OnDrag(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p);
            value = Vector2.ClampMagnitude(p / radius, 1); knob.anchoredPosition = value * radius;
        }
        public void OnPointerUp(PointerEventData e) => Clear();
        void OnDisable() => Clear();
        void Clear() { value = Vector2.zero; if (knob) knob.anchoredPosition = Vector2.zero; }
    }

    /// Giữ để lấy lực, trượt để nhắm, thả để đánh.
    public class ShotButton : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public int id; public bool down, released; public Vector2 aim; Vector2 start; int ptr = -99;
        public void OnPointerDown(PointerEventData e) { if (down) return; down = true; ptr = e.pointerId; aim = Vector2.zero; start = e.position; transform.localScale = Vector3.one * 0.93f; }
        public void OnDrag(PointerEventData e) { if (e.pointerId != ptr) return; aim = Vector2.ClampMagnitude((e.position - start) / (90f * transform.lossyScale.x), 1); if (aim.magnitude < 0.16f) aim = Vector2.zero; }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != ptr) return; if (down) released = true; Reset(); }
        void OnDisable() { released = false; Reset(); }
        void Reset() { down = false; ptr = -99; transform.localScale = Vector3.one; }
    }

    /// Điện thoại nằm ngang: phóng to khung cho vừa tay, w x h là phần tối thiểu phải nhìn thấy.
    public class Zoom : MonoBehaviour
    {
        public static bool Wide => Application.isMobilePlatform && Screen.width > Screen.height * 1.5f;
        public float w, h, k = 1; public bool fill = true, tall; public System.Action<bool> layout; Vector2 seen; Vector2Int scr;
        void OnEnable() => seen = Vector2.zero;
        void Update()
        {
            var size = ((RectTransform)transform.parent).rect.size; var px = new Vector2Int(Screen.width, Screen.height); if (size.y < 1 || size == seen && px == scr) return; seen = size; scr = px;
            var r = (RectTransform)transform; k = Wide ? Mathf.Max(1, Mathf.Min(size.x / w, size.y / h)) : tall && size.y > size.x * 1.1f ? Mathf.Clamp(Mathf.Min(size.x / w, size.y / Mathf.Max(h, 980)), 1, 2.4f) : 1; r.localScale = Vector3.one * k; if (fill) r.sizeDelta = size * (1 / k - 1); layout?.Invoke(Wide);
        }
    }

    public class SafeArea : MonoBehaviour
    {
        Rect last;
        void Update()
        {
            var s = Page.Safe; if (s == last || Screen.width < 1) return; last = s; var r = (RectTransform)transform;
            r.anchorMin = new Vector2(s.xMin / Screen.width, s.yMin / Screen.height); r.anchorMax = new Vector2(s.xMax / Screen.width, s.yMax / Screen.height); r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }
}
