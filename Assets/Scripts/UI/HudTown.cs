using System;
using UnityEngine;
using UnityEngine.UI;
using Pickle.View;

namespace Pickle.UI
{
    /// Bảng "Cộng đồng" trên màn quản lý sân: khách quen, hoạt động, tài trợ và học trò.
    public partial class Hud
    {
        class TownRow { public RawImage pic; public GameObject o, bar; public Image disc, icon, fill, btn, lok; public Text name, what, act; public Button b; }
        static readonly string[] TownTabs = { "Regulars", "Events", "Sponsors", "Student" }; static readonly string[] AskText = { "Serve {0} guests", "Earn {0} coins", "Host {0} events", "Win {0} team matches" }, SkillIcon = { "arrow", "flame", "target", "mark_paddle" }; public readonly Texture[] pupilFace = new Texture[Persona.Names.Length];
        BoxFit townFit; GameObject townBox, townFolk, townDot; readonly TownRow[] tr = new TownRow[6]; GameObject townPicO; RawImage townPic; Text townNote, folkName, folkBio, folkGift; Image folkBtn, folkFill; readonly Image[] ttBtn = new Image[4]; readonly GameObject[] ttDot = new GameObject[4];
        class Folk { public RawImage face; public Text name; public Image line; public Image[] heart; public CanvasGroup g; public GameObject dot, lok; }
        readonly Folk[] folk = new Folk[Crew.Size]; readonly Image[] folkHeart = new Image[Club.Hearts]; public int townTab, folkAt; RectTransform clubHi; static readonly Color Rose = new Color32(238, 92, 120, 255);
        public bool Towning => townBox.activeSelf;

        void BuildTown(RectTransform b)
        {
            var open = Icon(b, "Community", new Vector2(-410, -40), new Vector2(110, 50), null, Rose, () => Do("town"), 19); Tall(open, 170, 294); townDot = Dot(open);
            var box = R("town", b, Mid, new Vector2(288, -20), new Vector2(360, 388)); Img(box, "round", new Color32(12, 44, 76, 255), true); townBox = box.gameObject; townFit = b.GetComponent<BoxFit>(); Tall(box, 0, -306, 1, 476, 338);
            for (int i = 0; i < 4; i++) { int k = i; var t = Icon(box, TownTabs[i], new Vector2((i - 1.5f) * 87, 168), new Vector2(83, 34), null, Panel, () => Do("towntab:" + k), 15); ttBtn[i] = t.GetComponent<Image>(); ttDot[i] = Dot(t); Tall(t, (i - 1.5f) * 116, 144, 1, 111, 36); }
            // ---- khách quen: 12 ô và phần giới thiệu người đang chọn
            var f = Fill("folk", box); townFolk = f.gameObject; for (int i = 0; i < Crew.Size; i++)
            {
                int k = i; var c = folk[i] = new Folk(); var r = R("f" + i, f, Mid, new Vector2((i % 4 - 1.5f) * 87, 104 - i / 4 * 83), new Vector2(83, 79)); Img(r, "round", Panel, true); c.line = Img(Fill("l", r, -2), "round_line", Gold); c.g = r.gameObject.AddComponent<CanvasGroup>(); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("townface:" + k));
                c.face = R("face", r, Mid, new Vector2(0, 14), new Vector2(48, 43)).gameObject.AddComponent<RawImage>(); c.face.raycastTarget = false; c.name = Line(r, "", 14, Color.white, 0, -15, 78); c.heart = new Image[Club.Hearts]; for (int h = 0; h < Club.Hearts; h++) c.heart[h] = Img(R("h" + h, r, Mid, new Vector2((h - 2) * 14, -30), Vector2.one * 12), "heart", Rose); c.dot = Dot(r); var lk = R("lock", r, Mid, new Vector2(0, 14), Vector2.one * 24); Img(lk, "lock", Color.white); c.lok = lk.gameObject; Tall(r, (i % 6 - 2.5f) * 77, 80 - i / 6 * 84, 1, 74, 80);
            }
            var d = R("who", f, Mid, new Vector2(0, -146), new Vector2(346, 82)); Img(d, "round", new Color(1, 1, 1, 0.08f)); Tall(d, 0, -106, 1, 460, 112); folkName = Line(d, "", 19, Gold, -104, 24, 120, TextAnchor.MiddleLeft); Tall(folkName, -157, 38, 1.05f); for (int h = 0; h < Club.Hearts; h++) { folkHeart[h] = Img(R("h" + h, d, Mid, new Vector2(-22 + h * 20, 24), Vector2.one * 18), "heart", Rose); Tall(folkHeart[h], -40 + h * 23, 40); }
            folkBio = Tx(d, "", 14, Color.white, Mid, new Vector2(-52, -12), new Vector2(226, 40), TextAnchor.UpperLeft, shadow: false); Wrap(folkBio, 14); Tall(folkBio, -62, -2, 1, 316, 48); var ba = R("bar", d, Mid, new Vector2(-52, -34), new Vector2(226, 6)); Img(ba, null, Faint); folkFill = Bar(ba, Rose); Tall(ba, -62, -44, 1, 316, 7);
            var g = R("gift", d, Mid, new Vector2(118, -10), new Vector2(96, 46)); folkBtn = Img(g, "round", Gold, true); folkGift = Tx(g, "", 18, Ink, Mid, Vector2.zero, new Vector2(88, 32), shadow: false); g.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("towngift")); Tall(g, 164, -12, 1.1f);
            // ---- sáu hàng dùng chung cho ba thẻ còn lại
            for (int i = 0; i < 6; i++)
            {
                int k = i; var w = tr[i] = new TownRow(); var r = R("r" + i, box, Mid, new Vector2(0, 118 - i * 54.5f), new Vector2(346, 51)); w.o = r.gameObject; Img(r, "round", Panel, true); var dc = R("d", r, Mid, new Vector2(-148, 0), Vector2.one * 40); w.disc = Img(dc, "disc", Teal); w.icon = Img(R("i", dc, Mid, Vector2.zero, Vector2.one * 25), "ball", Color.white);
                dc.gameObject.AddComponent<Mask>(); w.pic = R("pic", dc, Mid, Vector2.zero, Vector2.one * 40).gameObject.AddComponent<RawImage>(); w.pic.raycastTarget = false; w.name = Line(r, "", 18, Color.white, -24, 11, 196, TextAnchor.MiddleLeft); w.what = Line(r, "", 14, Pale, -24, -11, 196, TextAnchor.MiddleLeft); var br = R("bar", r, Mid, new Vector2(-24, -21), new Vector2(196, 4)); Img(br, null, Faint); w.fill = Bar(br, Gold); w.bar = br.gameObject;
                var bt = R("b", r, Mid, new Vector2(126, 0), new Vector2(86, 39)); w.btn = Img(bt, "round", Gold, true); w.act = Tx(bt, "", 17, Ink, Mid, Vector2.zero, new Vector2(78, 30), shadow: false); w.b = bt.gameObject.AddComponent<Button>(); w.b.onClick.AddListener(() => Do("townrow:" + k)); w.lok = Img(R("lock", dc, Mid, Vector2.zero, Vector2.one * 22), "lock", Color.white);
                Tall(r, i % 2 == 0 ? -117 : 117, 76 - i / 2 * 92, 1, 229, 87); Tall(dc, -88, 14); Tall(w.name, 27, 25, 1, 160, 28); Tall(w.what, 0, -29, 1, 214, 24); Tall(br, 0, -40, 1, 214, 4); Tall(bt, 46, -1, 0.9f, 122, 32);
            }
            townNote = Tx(box, "", 17, Color.white, Mid, new Vector2(0, -126), new Vector2(330, 90), shadow: false); Wrap(townNote, 17); Tall(townNote, 0, -108, 1, 440, 86);
            var pc = R("pic", box, Mid, new Vector2(-132, -126), Vector2.one * 74); Img(pc, "disc", Teal); pc.gameObject.AddComponent<Mask>(); townPic = R("p", pc, Mid, Vector2.zero, Vector2.one * 74).gameObject.AddComponent<RawImage>(); townPic.raycastTarget = false; townPicO = pc.gameObject; Tall(pc, -176, -108, 1);
            clubHi = R("hi", popLayer, Mid, Vector2.zero, Vector2.one * 54, new Vector2(0.5f, 0)); Img(clubHi, "disc", Rose, true); Img(R("i", clubHi, Mid, new Vector2(0, -1), Vector2.one * 32), "heart", Color.white); clubHi.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("clubhi")); clubHi.gameObject.SetActive(false); townBox.SetActive(false);
        }
        GameObject Dot(RectTransform t) { var d = R("dot", t, new Vector2(1, 1), new Vector2(-6, -5), Vector2.one * 14, Mid); Img(d, "disc", Coral); return d.gameObject; }
        static Image Bar(RectTransform r, Color c) { var f = Img(Fill("v", r), null, c); f.rectTransform.pivot = new Vector2(0, 0.5f); return f; }
        static void Level(Image fill, float k) => fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(k), 1);

        public void TownOff() => townBox.SetActive(false);
        public void ShowTown(Progress p, Texture[] faces, ClubLife life, int today)
        {
            townBox.SetActive(true); var c = p.club; Coins(p.coins); for (int i = 0; i < 4; i++) { ttBtn[i].color = i == townTab ? Teal : Panel; ttDot[i].SetActive(i != townTab && c.TownHot(i, p, today)); }
            townFolk.SetActive(townTab == 0); townNote.gameObject.SetActive(townTab > 1); townPicO.SetActive(false); foreach (var r in tr) r.o.SetActive(false); if (townTab == 0) ShowFolk(p, faces); else if (townTab == 1) ShowFuns(p, life); else if (townTab == 2) ShowDeals(p); else ShowPupil(p, today);
            int n = 0; foreach (var r in tr) if (r.o.activeSelf) n++; townNote.rectTransform.anchoredPosition = new Vector2(townPicO.activeSelf ? 44 : 0, townFit.Up ? 72 - (n + 1) / 2 * 92 : 92 - n * 54.5f); townNote.rectTransform.sizeDelta = new Vector2((townFit.Up ? 440 : 330) - (townPicO.activeSelf ? 92 : 0), 90);   // ghi chú nằm ngay dưới hàng cuối
        }
        void ShowFolk(Progress p, Texture[] faces)
        {
            var c = p.club; int served = p.total[(int)Pickle.Stat.Served]; for (int i = 0; i < Crew.Size; i++)
            {
                var f = folk[i]; bool on = Club.Known(i, p); int h = c.Heart(i); f.face.texture = faces[i]; f.face.color = on ? Color.white : new Color(0.16f, 0.24f, 0.34f); f.name.text = on ? Lang.T(Crew.Guests[i].name) : string.Format(Lang.T("{0} guests"), Crew.Needs(i)); f.lok.SetActive(!on); f.line.enabled = i == folkAt; f.dot.SetActive(c.BondReady(i)); for (int k = 0; k < Club.Hearts; k++) f.heart[k].color = k < h ? Rose : Faint;
            }
            int a = folkAt; bool known = Club.Known(a, p), ready = c.BondReady(a); int hearts = c.Heart(a), next = c.BondNext(a); folkName.text = known ? Lang.T(Crew.Guests[a].name) : "?"; for (int k = 0; k < Club.Hearts; k++) folkHeart[k].color = k < hearts ? Rose : Faint;
            folkBio.text = known ? Lang.T(Club.Bio[a]) + "\n" + Lang.T("Loves") + ": " + Lang.T(Club.Funs[Club.Loves[a]].name) : string.Format(Lang.T("Visits after {0} guests"), served + " / " + Crew.Needs(a)); Level(folkFill, known ? hearts >= Club.Hearts ? 1 : c.bond[a] / (float)next : served / (float)Mathf.Max(1, Crew.Needs(a)));
            int n = c.BondCoins(a); folkBtn.color = ready ? Gold : Faint; folkGift.color = ready ? Ink : Color.white; folkGift.text = n == 0 ? Lang.T("Best friends") : ready ? "+" + n : c.bond[a] + " / " + next;
        }
        TownRow Row(int i, string icon, Color disc, string name, string what, string act, bool can, bool shut = false, float bar = -1, Color? done = null)
        {
            var r = tr[i]; r.o.SetActive(true); r.disc.color = shut ? Off : disc; r.icon.sprite = Sp(icon); r.pic.enabled = false; r.icon.enabled = !shut; r.lok.enabled = shut; r.name.text = name; r.what.text = what; r.act.text = act; r.btn.color = done ?? (shut ? new Color(0, 0, 0, 0.35f) : can ? Gold : Off); r.act.color = shut || done != null ? Color.white : Ink; r.b.interactable = !shut; r.bar.SetActive(bar >= 0); Level(r.fill, bar); return r;
        }
        void ShowFuns(Progress p, ClubLife life)
        {
            var c = p.club; for (int i = 0; i < Club.Funs.Length; i++)
            {
                var f = Club.Funs[i]; bool shut = p.Level < f.level, on = life != null && life.fun == i, busy = life != null && (life.fun >= 0 || !life.Open); int wait = c.FunWait(i);
                Row(i, f.icon, MeshKit.Hex(new[] { 0x2F9BE0, 0xE8743A, 0x45B36B, 0xEE5C78, 0x7A4A8C, 0xD8363C }[i]), Lang.T(f.name), Lang.T(f.what), shut ? string.Format(Lang.T("Level {0}"), f.level) : on ? Mathf.CeilToInt(life.funLeft) + "s" : wait == 1 ? Lang.T("1 day") : wait > 0 ? string.Format(Lang.T("{0} days"), wait) : c.FunCost(i).ToString(), !busy && c.CanHost(i, p), shut, on ? life.funLeft / Club.FunTime : -1, on ? Teal : wait > 0 ? new Color(0, 0, 0, 0.35f) : (Color?)null);
            }
        }
        string Asks(Club.Deal d) => string.Format(Lang.T(AskText[(int)d.ask]), d.need);
        void ShowDeals(Progress p)
        {
            var c = p.club; if (p.Level < Club.DealLevel) { townNote.text = string.Format(Lang.T("Reach level {0} to unlock"), Club.DealLevel); for (int i = 0; i < 3; i++) { var s = Club.Sponsors[i]; Row(i, s.icon, Off, s.name, "", string.Format(Lang.T("Level {0}"), Club.DealLevel), false, true); } return; }
            if (c.deal != null) { var d = c.deal; var s = Club.Sponsors[d.who]; int now = c.DealNow(p); bool ok = c.DealReady(p); Row(0, s.icon, MeshKit.Hex(s.color), s.name, Asks(d) + "  ·  " + now + " / " + d.need, "+" + d.coins, ok, false, now / (float)d.need); townNote.text = ok ? Lang.T("Goal reached. Collect your pay!") : string.Format(Lang.T("Days left: {0}"), c.DealDays) + "\n" + Lang.T("Their banner hangs on your fence while you work together."); return; }
            var o = c.Offers(); for (int i = 0; i < 3; i++) { var s = Club.Sponsors[o[i].who]; Row(i, s.icon, MeshKit.Hex(s.color), s.name, Asks(o[i]) + "  ·  " + string.Format(Lang.T("{0} days"), o[i].days), "+" + o[i].coins, true); } townNote.text = Lang.T("Choose one sponsor. Reach the goal in time and they pay you.") + "\n" + Lang.T("Sponsor deals done") + ": " + c.deals;
        }
        void Pic(TownRow r, int name) { var t = pupilFace[name]; if (!t || r.lok.enabled) return; r.pic.texture = t; r.pic.enabled = true; r.icon.enabled = false; }
        void ShowPupil(Progress p, int today)
        {
            var c = p.club; bool shut = !c.KidOpen(p); Color Tint(int i) => i % 2 == 0 ? Teal : Plum; if (c.kid == null)
            {
                var o = c.Kids(); for (int i = 0; i < 3; i++) Pic(Row(i, "user", Tint(i), Lang.T(Persona.Names[o[i].name]), Lang.T("Talent") + ": " + Lang.T(Training.Kinds[o[i].love].name), shut ? string.Format(Lang.T("Level {0}"), Club.KidLevel) : Lang.T("Choose"), true, shut), o[i].name);
                townNote.text = p.Level < Club.KidLevel ? string.Format(Lang.T("Reach level {0} to unlock"), Club.KidLevel) : shut ? Lang.T("Build Coaching first.") : Lang.T("Pick a student and train them three times a day.") + "\n" + Lang.T("Students graduated") + ": " + c.grads; return;
            }
            var k = c.kid; string who = Lang.T(Persona.Names[k.name]); if (k.done >= Club.Course) { Pic(Row(0, "user", Teal, who, Lang.T("Ready for the final match"), Lang.T("Play!"), true, false, 1), k.name); townNote.text = Lang.T("All lessons are done. A balanced player gets a better medal.") + "\n" + Lang.T("Play the final side by side. A win helps the medal!"); return; }
            int left = c.KidLeft(today); for (int i = 0; i < 4; i++) Row(i, SkillIcon[i], Tint(i), Lang.T(Training.Kinds[i].name) + (i == k.love ? "  +" : ""), k.skill[i] + " / " + Club.KidTop, Lang.T("Train"), left > 0, false, k.skill[i] / (float)Club.KidTop); townPic.texture = pupilFace[k.name]; townPicO.SetActive(townPic.texture);
            townNote.text = who + "  ·  " + string.Format(Lang.T("Lesson {0}"), Mathf.Min(k.done + 1, Club.Course) + " / " + Club.Course) + "\n" + (left > 0 ? string.Format(Lang.T("Lessons left today: {0}"), left) : Lang.T("Done for today. Come back tomorrow!"));
        }
        /// Chấm báo ở nút Cộng đồng và trái tim trên đầu khách quen đang đợi.
        public void ClubFriends(bool hot, Vector3 at) { townDot.SetActive(hot && !Towning); bool on = at.z > 0; clubHi.gameObject.SetActive(on); if (!on) return; Place(clubHi, new Vector2(Mathf.Clamp(at.x, 0.06f, 0.94f), at.y)); clubHi.localScale = Vector3.one * PopScale * (1 + 0.08f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4))); }
        public void HeartPop(Vector3 view) { var q = pops[popN++ % pops.Length]; q.age = 0; q.at = view; q.t.text = "+1"; q.i.sprite = Sp("heart"); q.t.color = q.i.color = Rose; q.r.localScale = Vector3.one * PopScale * 1.35f; q.r.gameObject.SetActive(true); }
    }
}
