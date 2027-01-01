using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Giao diện dựng bằng code, bố cục theo ảnh mẫu.
    public partial class Hud : MonoBehaviour
    {
        public Canvas canvas; public Joystick stick; public ShotButton[] btn = new ShotButton[3];
        public Action<string> onAction;
        Font cond, wide; RectTransform safe; GameObject play, menu, pause, result;
        readonly Text[] scoreT = new Text[2], names = new Text[2]; readonly Image[][] balls = new Image[2][]; readonly RectTransform[] flip = new RectTransform[2]; readonly float[] flipT = { 9, 9 };
        readonly Image[] charge = new Image[3]; Text shots, big, small, hint, resTitle, resScore; CanvasGroup msg; float msgT; RectTransform shotBox, scoreBox, scoreSh; string nameA = "", nameB = ""; Text toast; CanvasGroup toastG; float toastT; float shotPop; int lastShots = -1;
        readonly List<Action> relabel = new List<Action>();
        static readonly Color Navy = new Color32(18, 78, 134, 235), Dark = new Color32(13, 20, 30, 235), Gold = new Color32(247, 184, 44, 255), Glass = new Color(0.10f, 0.16f, 0.18f, 0.34f);

        public static Hud Create()
        {
            var h = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).AddComponent<Hud>(); h.Build();
            if (!FindAnyObjectByType<EventSystem>()) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            return h;
        }

        static readonly Dictionary<string, Sprite> sp = new Dictionary<string, Sprite>();
        public static Sprite Sp(string n)
        {
            if (sp.TryGetValue(n, out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/" + n);
            float b = n.StartsWith("round") ? 20 : 0; if (n == "round_btn") return sp[n] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, new Vector4(20, 27, 20, 20)); return sp[n] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, Vector4.one * b);
        }
        static RectTransform R(string n, Transform p, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? anchor; r.anchoredPosition = pos; r.sizeDelta = size; return r; }
        static readonly Dictionary<string, bool> pics = new Dictionary<string, bool>();
        /// Tên bản nhiều màu của biểu tượng nếu có ("c_gift" cho "gift").
        static string Pic(string n) { if (!pics.TryGetValue(n, out bool on)) pics[n] = on = n.Length > 1 && n[1] != '_' && Resources.Load<Texture2D>("UI/c_" + n); return on ? "c_" + n : n; }
        /// Tấm bấm được có gờ nổi; biểu tượng tự lấy bản nhiều màu.
        static Image Img(RectTransform r, string s, Color c, bool ray = false)
        {
            var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = ray; if (s == null) return i; bool box = s.StartsWith("round"); if (box) { if (s == "round" && ray && c.a > 0.95f) s = "round_btn"; } else { var k = Pic(s); if (k != s) { s = k; i.color = new Color(1, 1, 1, c.a); i.preserveAspect = true; } }
            i.sprite = Sp(s); if (box) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = s == "round_btn" ? 1.9f : 1.6f; } return i;
        }
        /// Ảnh chân dung trong khung tròn.
        static RawImage Face(Transform p, string n, Vector2 at, float d, Color rim)
        {
            var r = R(n, p, Mid, at, Vector2.one * d); Img(r, "disc", rim); var m = Fill("m", r, d * 0.055f); Img(m, "disc", new Color32(70, 160, 236, 255)); m.gameObject.AddComponent<Mask>(); var f = Fill("f", m).gameObject.AddComponent<RawImage>(); f.raycastTarget = false; f.uvRect = new Rect(0.09f, 0.08f, 0.82f, 0.92f); return f;
        }
        public Action needFaces; Texture[] face; Texture FaceOf(int i) { needFaces?.Invoke(); return face != null && i >= 0 && i < face.Length ? face[i] : null; }
        /// Nền trang giữ đúng tỉ lệ ở mọi cỡ màn hình.
        static void Backdrop(RectTransform root) { Img(root, null, new Color32(14, 36, 78, 255), true); var r = Fill("bg", root); Img(r, "backdrop", Color.white); var a = r.gameObject.AddComponent<AspectRatioFitter>(); a.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; a.aspectRatio = 1; }
        static RectTransform Fill(string n, Transform p, float inset = 0) { var r = R(n, p, Vector2.zero, Vector2.zero, Vector2.zero); r.anchorMax = Vector2.one; r.offsetMin = Vector2.one * inset; r.offsetMax = Vector2.one * -inset; return r; }
        Text Tx(Transform p, string s, int size, Color c, Vector2 anchor, Vector2 pos, Vector2 box, TextAnchor al = TextAnchor.MiddleCenter, bool w = false, bool shadow = true)
        {
            var r = R("t", p, anchor, pos, box); var t = r.gameObject.AddComponent<Text>(); t.font = w ? wide : cond; t.fontSize = size; t.color = c; t.alignment = al; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            if (shadow) { var sh = r.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.55f); sh.effectDistance = new Vector2(1.2f, -1.6f); }
            r.gameObject.AddComponent<FitText>(); if (s != "") relabel.Add(() => t.text = Lang.T(s)); t.text = Lang.T(s); return t;
        }

        void Build()
        {
            cond = Resources.Load<Font>("Fonts/PickleCond"); wide = Resources.Load<Font>("Fonts/PickleWide");
            canvas = GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var cs = GetComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(760, 868); cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; cs.dynamicPixelsPerUnit = 2;
            safe = Fill("Safe", transform); safe.gameObject.AddComponent<SafeArea>();
            BuildPlay(); BuildSwipe(); BuildMenu(); BuildSettings(); BuildLanguage(); BuildHelp(); BuildMedals(); BuildCareer(); BuildPractice(); BuildCoach(); BuildPros(); BuildClub(); BuildSelf(); BuildMe(); BuildSupers(); BuildLeague(); BuildDaily(); BuildDuoPage(); BuildTeam(); BuildTasks(); BuildShop(); BuildPick(); BuildCup(); BuildPause(); BuildResult(); BuildReplay(); BuildMore(); BuildAds();
        }

        static Zoom Fit(RectTransform r, float w, float h, bool fill = true) { var z = r.gameObject.AddComponent<Zoom>(); z.w = w; z.h = h; z.fill = fill; return z; }
        /// Báo cho trang web biết nút tạm dừng chiếm tới đâu để đặt nút toàn màn hình bên cạnh.
        void TellPage() => Page.State(Lang.code, play.activeSelf ? 110f * play.transform.lossyScale.x / Mathf.Max(1, Screen.width) : 0);

        void BuildPlay()
        {
            var p = Fill("Play", safe); play = p.gameObject; Fit(p, 760, 500).layout = _ => { TellPage(); PlaceTip(); }; Vector2 TL = new Vector2(0, 1), TR = Vector2.one, BL = Vector2.zero, BR = new Vector2(1, 0), C = Vector2.one * 0.5f;
            // bảng điểm
            var sh = scoreSh = R("shadow", p, TL, new Vector2(34, -30), new Vector2(226, 80)); Img(sh, "round", new Color(0, 0, 0, 0.35f));
            var b = scoreBox = R("Score", p, TL, new Vector2(32, -26), new Vector2(226, 80)); Img(b, "round", Navy); Img(Fill("line", b, 3), "round_line", new Color(1, 1, 1, 0.92f));
            for (int t = 0; t < 2; t++)
            {
                float y = t == 0 ? 17 : -17; names[t] = Tx(b, "", 21, Color.white, new Vector2(0, 0.5f), new Vector2(14, y), new Vector2(120, 30), TextAnchor.MiddleLeft);
                balls[t] = new Image[2]; for (int i = 0; i < 2; i++) balls[t][i] = Img(R("ball", b, new Vector2(1, 0.5f), new Vector2(-54 - i * 16, y), new Vector2(15, 15)), "ball", Color.white);
                var d = R("num", b, new Vector2(1, 0.5f), new Vector2(-28, y), new Vector2(40, 30), C); flip[t] = d; Img(d, "round", Dark); scoreT[t] = Tx(d, "0", 27, Color.white, C, new Vector2(0, 0), new Vector2(40, 30)); Img(R("cut", d, C, Vector2.zero, new Vector2(40, 1)), null, new Color(1, 1, 1, 0.14f));
            }
            shotBox = R("Shots", p, TL, new Vector2(58, -146), new Vector2(56, 54), C); Img(shotBox, "round", Dark); Img(R("cut", shotBox, C, Vector2.zero, new Vector2(56, 1)), null, new Color(1, 1, 1, 0.16f));
            shots = Tx(shotBox, "0", 43, Gold, C, new Vector2(0, 0), new Vector2(60, 50)); shotL = Tx(p, "shots", 22, Color.white, TL, new Vector2(97, -132), new Vector2(80, 28), TextAnchor.MiddleLeft);
            // tạm dừng
            var pz = R("Pause", p, TR, new Vector2(-44, -26), new Vector2(52, 52)); Img(pz, "disc", new Color(0.16f, 0.20f, 0.24f, 0.72f), true); Img(R("i", pz, C, Vector2.zero, new Vector2(40, 40)), "pause", Color.white); Btn(pz, "pause");
            // cần chạy
            var j = R("Stick", p, BL, new Vector2(146, 176), new Vector2(128, 128), C); Img(j, "disc", Glass, true); Img(Fill("r", j), "ring", new Color(1, 1, 1, 0.8f)); stick = j.gameObject.AddComponent<Joystick>();
            var kn = R("knob", j, C, Vector2.zero, new Vector2(38, 38)); Img(kn, "disc", new Color(0.86f, 0.89f, 0.88f, 0.92f)); stick.knob = kn; stickRing = j.Find("r").GetComponent<Image>(); stickT = Tx(j, "Run", 19, Color.white, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(90, 24));
            // nút đánh
            ShotBtn(0, "Drive", new Vector2(-119, 169), 102, "ball", 38, 20); ShotBtn(1, "Soft", new Vector2(-220, 151), 77, "up", 40, 18, true); ShotBtn(2, "Lob", new Vector2(-184, 249), 77, "up", 40, 18); BuildSuper(p);
            hint = Tx(p, "Hold: power. Slide: aim", 17, Color.white, BR, new Vector2(-84, 80), new Vector2(190, 24), TextAnchor.MiddleRight);
            watchTag = Tx(p, "Masters exhibition", 20, Gold, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(400, 28)); watchTag.gameObject.SetActive(false);
            BuildDuoPad();
            // thông báo giữa sân
            var m = R("Msg", p, new Vector2(0.5f, 0.5f), new Vector2(0, 26), new Vector2(520, 120)); msg = m.gameObject.AddComponent<CanvasGroup>(); msg.blocksRaycasts = false; big = Tx(m, "", 50, Color.white, C, new Vector2(0, 16), new Vector2(520, 60), w: true); small = Tx(m, "", 25, Gold, C, new Vector2(0, -30), new Vector2(520, 34)); msg.alpha = 0;
            smashT = Tx(p, "SMASH!", 84, Gold, C, new Vector2(0, 190), new Vector2(700, 110), w: true); smashT.raycastTarget = false; smashT.canvasRenderer.SetAlpha(0); smashK = Tx(p, "", 34, Color.white, C, new Vector2(0, 128), new Vector2(300, 44)); smashK.canvasRenderer.SetAlpha(0);
            tipR = R("Tip", p, new Vector2(0.5f, 1), new Vector2(0, -86), new Vector2(520, 84)); Img(tipR, "round", new Color(0.03f, 0.12f, 0.2f, 0.92f)); Img(Fill("l", tipR), "round_line", Gold); tipG = tipR.gameObject.AddComponent<CanvasGroup>(); tipG.alpha = 0; tipG.blocksRaycasts = false; tipA = Tx(tipR, "", 21, Gold, C, new Vector2(0, 26), new Vector2(490, 26), shadow: false); tipB = Tx(tipR, "", 19, Color.white, C, new Vector2(0, -12), new Vector2(490, 50), shadow: false); Wrap(tipB, 19);
            var over = Fill("Over", transform); over.gameObject.AddComponent<SafeArea>(); var notes = Fill("Notes", over); Fit(notes, 760, 500).layout = _ => PlaceTip();   // lớp riêng nằm trên cùng: báo được cả khi đang ở menu
            var ts = toastR = R("Toast", notes, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(300, 48)); Img(ts, "round", new Color(0.03f, 0.12f, 0.2f, 0.97f)); Img(Fill("l", ts), "round_line", Gold); toastG = ts.gameObject.AddComponent<CanvasGroup>(); toastG.alpha = 0; toastG.blocksRaycasts = false; toast = Tx(ts, "", 25, Gold, C, Vector2.zero, new Vector2(290, 40), shadow: false);
        }

        void ShotBtn(int id, string label, Vector2 pos, float d, string icon, float ic, int fs, bool flipY = false)
        {
            var C = Vector2.one * 0.5f; var r = R(label, play.transform, new Vector2(1, 0), pos, Vector2.one * d, C); Img(r, "disc", Glass, true); Img(Fill("r", r), "ring", new Color(1, 1, 1, 0.8f));
            var ch = Img(Fill("charge", r, -5), "ring_thick", Gold); ch.type = Image.Type.Filled; ch.fillMethod = Image.FillMethod.Radial360; ch.fillOrigin = 2; ch.fillAmount = 0; charge[id] = ch;
            var i = R("icon", r, C, new Vector2(0, d * 0.12f), Vector2.one * ic); Img(i, icon, Color.white); if (flipY) i.localScale = new Vector3(1, -1, 1);
            var lt = Tx(r, label, fs, Color.white, new Vector2(0.5f, 0), new Vector2(0, d * 0.13f), new Vector2(d, 24)); if (id == 0) { driveT = lt; driveBg = r.GetComponent<Image>(); } btn[id] = r.gameObject.AddComponent<ShotButton>(); btn[id].id = id;
        }

        void Btn(RectTransform r, string act) { var b = r.gameObject.AddComponent<Button>(); b.onClick.AddListener(() => onAction?.Invoke(act)); }
        RectTransform Pill(Transform p, string label, string act, Vector2 pos, Vector2 size, bool main)
        { var C = Vector2.one * 0.5f; var r = R(label, p, C, pos, size); Img(r, "round", main ? Gold : new Color(1, 1, 1, 0.14f), true); Tx(r, label, main ? 30 : 23, main ? new Color32(30, 34, 40, 255) : (Color)Color.white, C, Vector2.zero, size, shadow: !main); Btn(r, act); return r; }

        readonly Dictionary<string, Text> optT = new Dictionary<string, Text>(); public Func<string, string> optionValue;
        static string OptIcon(string a) => a == "level" ? "level" : a == "points" ? "trophy" : a == "court" ? "court" : a == "time" ? "clock" : a == "auto" ? "run" : a == "sound" ? "sound" : a == "lang" ? "globe" : a == "weather" ? "sun" : a == "gfx" ? "tv" : "bell";
        void Option(Transform p, string label, string act, float x, float y)
        {
            var C = Vector2.one * 0.5f; var r = R(label, p, C, new Vector2(x, y), new Vector2(364, 50)); Img(r, "round", Panel, true); Btn(r, act); Img(R("i", r, C, new Vector2(-154, 2), Vector2.one * 36), OptIcon(act), Color.white);
            Tx(r, label, 21, new Color(1, 1, 1, 0.85f), new Vector2(0, 0.5f), new Vector2(54, 2), new Vector2(150, 30), TextAnchor.MiddleLeft, shadow: false); optT[act] = Tx(r, "", 22, Gold, new Vector2(1, 0.5f), new Vector2(-18, 2), new Vector2(150, 30), TextAnchor.MiddleRight, shadow: false);
        }

        RectTransform Card(string n, out GameObject g, float h) { var r = Fill(n, transform); g = r.gameObject; Img(r, null, new Color(0, 0.03f, 0.06f, 0.55f), true); var c = R("card", r, Vector2.one * 0.5f, Vector2.zero, new Vector2(400, h)); Img(c, "round", new Color32(24, 88, 170, 255)); Img(Fill("l", c, 5), "round_line", new Color(1, 1, 1, 0.5f)); Fit(c, 460, h + 40, false); return c; }
        void BuildPause() { var c = Card("PauseP", out pause, GameConfig.ChoosePlayers ? 370 : 300); Tx(c, "Paused", 40, Color.white, new Vector2(0.5f, 1), new Vector2(0, -26), new Vector2(360, 50), w: true); float y = GameConfig.ChoosePlayers ? 41 : 6; Pill(c, "Resume", "resume", new Vector2(0, y), new Vector2(310, 64), true); if (GameConfig.ChoosePlayers) Pill(c, "Change players", "pick", new Vector2(0, y - 78), new Vector2(310, 56), false); Pill(c, "Quit match", "menu", new Vector2(0, GameConfig.ChoosePlayers ? y - 148 : -76), new Vector2(310, 56), false); }
        public void Show(string s) { play.SetActive(s == "play" || s == "pause"); menu.SetActive(s == "menu"); pick.SetActive(s == "pick"); cupP.SetActive(s == "cup"); ask.SetActive(false); shareP.SetActive(false); pause.SetActive(s == "pause"); result.SetActive(s == "result"); foreach (var g in pages) g.Value.SetActive(g.Key == s); if (s == "menu" || s == "settings" || s == "language") RefreshOptions(); TellPage(); }
        public void RefreshOptions() { TellPage(); foreach (var a in relabel) a(); foreach (var o in optT) o.Value.text = optionValue?.Invoke(o.Key) ?? ""; ApplyNames(); RefreshPick(); StickAims(aims); }
        RectTransform tagBox; CanvasGroup tagG; readonly RectTransform[] tags = new RectTransform[4]; readonly Text[] tagT = new Text[4]; bool tagOn;
        /// Tên trên đầu bốn người lúc mới vào trận.
        public void Tags(int i, string name, bool me)
        {
            if (!tagBox)
            {
                tagBox = Fill("Tags", transform); tagBox.SetAsFirstSibling(); tagG = tagBox.gameObject.AddComponent<CanvasGroup>(); tagG.alpha = 0; tagG.blocksRaycasts = tagG.interactable = false;
                for (int k = 0; k < 4; k++)
                {
                    tags[k] = R("tag" + k, tagBox, Vector2.one * 0.5f, Vector2.zero, new Vector2(100, 42), new Vector2(0.5f, 0)); Img(tags[k], "round", new Color(0.02f, 0.07f, 0.12f, 0.78f));
                    var t = Fill("t", tags[k]).gameObject.AddComponent<Text>(); t.font = cond; t.fontSize = 28; t.alignment = TextAnchor.MiddleCenter; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; tagT[k] = t;
                }
            }
            tags[i].gameObject.SetActive(name != null); tagT[i].text = name ?? ""; tagT[i].color = me ? new Color(1f, 0.83f, 0.30f) : Color.white; tags[i].sizeDelta = new Vector2(tagT[i].preferredWidth + 30, 42); tagG.alpha = 0;
        }
        public void TagAt(int i, Vector3 view) { tags[i].anchorMin = tags[i].anchorMax = new Vector2(view.x, view.y); tags[i].anchoredPosition = Vector2.zero; tags[i].localScale = Vector3.one * Mathf.Min(tagBox.rect.width, tagBox.rect.height) / 868f; }
        /// Trả về true khi còn thấy tên trên màn hình.
        public bool TagsVisible(bool on) { tagG.alpha = Mathf.MoveTowards(tagG.alpha, on ? 1 : 0, Time.deltaTime * (on ? 4f : 2.5f)); return tagG.alpha > 0; }

        readonly RectTransform[] says = new RectTransform[5]; readonly Text[] sayT = new Text[5];
        /// Bong bóng lời nói: 0..3 là người chơi, 4 là trọng tài. Chữ rỗng thì ẩn.
        public void Say(int i, string s, Vector3 view)
        {
            if (string.IsNullOrEmpty(s)) { if (says[i]) says[i].gameObject.SetActive(false); return; }
            if (!says[i])
            {
                says[i] = R("say" + i, transform, Vector2.one * 0.5f, Vector2.zero, new Vector2(100, 50), new Vector2(0.5f, 0)); says[i].SetSiblingIndex(1); Img(says[i], "round", i == 4 ? new Color(1f, 0.80f, 0.22f) : Color.white);
                var tail = R("tail", says[i], new Vector2(0.5f, 0), Vector2.zero, new Vector2(16, 16), Vector2.one * 0.5f); tail.localRotation = Quaternion.Euler(0, 0, 45); Img(tail, null, i == 4 ? new Color(1f, 0.80f, 0.22f) : Color.white);
                var t = Fill("t", says[i]).gameObject.AddComponent<Text>(); t.font = cond; t.fontSize = 32; t.color = new Color(0.08f, 0.10f, 0.16f); t.alignment = TextAnchor.MiddleCenter; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; sayT[i] = t;
            }
            if (!says[i].gameObject.activeSelf || sayT[i].text != s) { says[i].gameObject.SetActive(true); sayT[i].text = s; says[i].sizeDelta = new Vector2(sayT[i].preferredWidth + 34, 50); pop[i] = 0; }
            var box = (RectTransform)transform; pop[i] = Mathf.Min(1, pop[i] + Time.deltaTime * 7); float k = Mathf.Min(box.rect.width, box.rect.height) / 868f * (1 + 0.25f * Mathf.Sin(pop[i] * Mathf.PI)) * Mathf.Lerp(0.5f, 1, pop[i]), half = says[i].sizeDelta.x * k * 0.5f / box.rect.width + 0.01f;
            says[i].anchorMin = says[i].anchorMax = new Vector2(Mathf.Clamp(view.x, half, 1 - half), view.y); says[i].anchoredPosition = Vector2.zero; says[i].localScale = Vector3.one * k;
        }
        readonly float[] pop = new float[5];

        public void Names(string a, string b) {  nameA = a; nameB = b; ApplyNames(); }
        /// Bảng điểm tự rộng theo tên dài nhất, chừa sẵn chỗ cho hai quả bóng giao.
        /// Màn ngang: khung mách nước nằm giữa bảng tỉ số và nút tạm dừng, không đè lên bên nào.
        void PlaceTip()
        {
            var r = ((RectTransform)toastR.parent).rect; if (r.width <= r.height * 1.2f) { float up = Mathf.Clamp((r.width - 40) / 520, 1, 1.4f); tipR.localScale = Vector3.one * up; toastR.localScale = Vector3.one * Mathf.Min(up, 1.2f); tipR.anchoredPosition = new Vector2(0, -190); toastR.anchoredPosition = new Vector2(0, -206); return; }
            float left = 32 + scoreBox.sizeDelta.x + 12, k = Mathf.Clamp((r.width - left - 96) / 520, 0.5f, 1); tipR.localScale = Vector3.one * k; tipR.anchoredPosition = new Vector2(Mathf.Max(0, left + 260 * k - r.width / 2), -14); toastR.localScale = tipR.localScale; toastR.anchoredPosition = tipR.anchoredPosition + new Vector2(0, -16);
        }
        void ApplyNames()
        {
            names[0].text = nameA; names[1].text = nameB; float w = Mathf.Max(204, 16 + Mathf.Max(names[0].preferredWidth, names[1].preferredWidth) + 14 + 85);
            scoreBox.sizeDelta = scoreSh.sizeDelta = new Vector2(w, 80); PlaceTip();
        }
        Text driveT, smashT, smashK; Image driveBg; bool ready; float smashA;
        /// Bóng bổng đập được: nút Mạnh sáng cam và đổi chữ.
        public void SmashReady(bool on)
        {
            swHigh = on; if (on != ready) { ready = on; driveT.text = Lang.T(on ? "SMASH" : "Drive"); if (!on) { driveBg.color = Glass; driveBg.transform.localScale = Vector3.one; } }
            if (on) { float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 16); driveBg.color = Color.Lerp(new Color(0.95f, 0.40f, 0.08f, 0.85f), new Color(1f, 0.66f, 0.12f, 0.95f), p); driveBg.transform.localScale = Vector3.one * (1.10f + p * 0.08f); }
        }
        public void Smash(bool mine, float kmh) { smashA = 1; smashK.text = Mathf.RoundToInt(kmh) + " km/h"; smashT.color = mine ? new Color(1f, 0.72f, 0.15f, 1) : new Color(1f, 0.42f, 0.32f, 1); }
        RectTransform tipR, toastR; Text tipA, tipB; CanvasGroup tipG; int tipOn = -1;
        /// Mẹo cho người mới, dùng chung chữ với trang Cách chơi.
        static readonly string[] SwipeText = { "Swipe up to serve. A longer swipe sends the ball deeper.", "Swipe when the ball comes to you. You run on your own.", "Swipe toward the left or right to choose a side. A light tap plays a soft ball to the open side.", "A high ball! Swipe up to smash it." };
        public void Tip(int i, bool finger = false) { tipOn = i; if (i < 0) return; tipA.color = Gold; tipA.text = Lang.T(HelpText[i * 2]); tipB.text = Lang.T(finger && i < SwipeText.Length ? SwipeText[i] : HelpText[i * 2 + 1]); }
        public void Toast(string t, float time = 1.5f) { toastR.parent.parent.SetAsLastSibling(); toast.text = t; toast.fontSize = 25; var room = ((RectTransform)toastR.parent).rect.width / toastR.localScale.x - 84; float w = Mathf.Min(toast.preferredWidth + 2, room); toastR.sizeDelta = new Vector2(w + 44, 48); toast.rectTransform.sizeDelta = new Vector2(w, 40); toastT = time; }
        public void Score(int a, int b, int serving, int num)
        {
            for (int t = 0; t < 2; t++) { var s = (t == 0 ? a : b).ToString(); if (scoreT[t].text != s) { scoreT[t].text = s; flipT[t] = 0; } for (int i = 0; i < 2; i++) balls[t][i].enabled = serving == t && i < num; }
        }
        Text shotL;
        public void Shots(int n) { if (n == lastShots) return; lastShots = n; shots.text = n.ToString(); if (n > 0) shotPop = 1; }
        public void Message(string b, string s, Color c, float time = 1.7f, bool low = false) { ((RectTransform)msg.transform).anchoredPosition = new Vector2(0, low ? -138 : Screen.height > Screen.width * 1.1f ? 78 : 26); big.text = Lang.T(b); small.text = Lang.T(s); big.color = c; msgT = time; }
        public void HideMessage() => msgT = 0;
        /// Mode xem: giấu cần chạy và nút đánh, chỉ còn bảng điểm.
        public void Watching(bool on) { shotL.text = Lang.T("shots"); stick.gameObject.SetActive(!on); hint.gameObject.SetActive(!on); foreach (var b in btn) b.gameObject.SetActive(!on); watchTag.gameObject.SetActive(on); if (on) watchTag.text = Lang.T("Masters exhibition"); }
        public void WatchText(string s) => watchTag.text = Lang.T(s);
        Text watchTag, stickT; bool aims; Image stickRing;
        /// Tự chạy: cần trái chỉ hướng đánh. Tự điều khiển: cần trái để chạy.
        public void StickAims(bool on) { aims = on; stickT.text = Lang.T(on ? "Aim" : "Run"); hint.text = Lang.T(on ? "Hold: power. Left stick: aim" : "Hold: power. Slide: aim"); stickRing.color = on ? Gold : new Color(1, 1, 1, 0.8f); }
        public void Charge(int id, float v) { for (int i = 0; i < 3; i++) charge[i].fillAmount = i == id ? Mathf.Max(0.03f, v) : 0; }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; smashA = Mathf.MoveTowards(smashA, 0, dt * 1.25f); smashT.canvasRenderer.SetAlpha(Mathf.Clamp01(smashA * 2.2f)); smashK.canvasRenderer.SetAlpha(Mathf.Clamp01(smashA * 2.2f)); smashT.transform.localScale = Vector3.one * (0.92f + Mathf.Pow(Mathf.Max(0, smashA - 0.8f) * 5, 2) * 0.8f); tipG.alpha = Mathf.MoveTowards(tipG.alpha, tipOn >= 0 ? 1 : 0, dt * 5); toastT -= dt; toastG.alpha = Mathf.MoveTowards(toastG.alpha, toastT > 0 && tipOn < 0 ? 1 : 0, dt * 6); msgT -= dt; msg.alpha = Mathf.MoveTowards(msg.alpha, msgT > 0 ? 1 : 0, dt * 7); msg.transform.localScale = Vector3.one * (1 + (1 - msg.alpha) * 0.12f);
            PulsePoint(); ClubTick(); DuoTick(); ReplayTick(); shotPop = Mathf.MoveTowards(shotPop, 0, dt * 5); shotBox.localScale = Vector3.one * (1 + shotPop * 0.13f);
            for (int t = 0; t < 2; t++) { flipT[t] += dt * 3.2f; flip[t].localScale = new Vector3(1, flipT[t] < 1 ? Mathf.Abs(Mathf.Cos(flipT[t] * Mathf.PI)) : 1, 1); }
        }
    }
}
