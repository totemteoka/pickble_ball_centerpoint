using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Quản lý sân: nối phần luật (ClubLife), khu sân 3D (ClubView) và màn hình; cùng trang nâng cấp bản thân.
    public partial class Game
    {
        bool clubOn; ClubLife life; ClubView clubV; float clubKeep, seatA, clubGo; Vector2 clubPan, clubSlide;
        static int Minute => (int)(System.DateTime.UtcNow - new System.DateTime(2020, 1, 1)).TotalMinutes;

        bool ClubAct(string a)
        {
            var c = prog.club; if (a.StartsWith("up:")) { int k = int.Parse(a.Substring(3)), t = hud.clubTab; if (t == 3) { int n = c.Claim(k, prog); if (n > 0) { sfx.Clap(0.5f); hud.ClubPop(new Vector3(0.5f, 0.6f, 1), n, true); Keep(); } } else if (t == 0 ? c.Upgrade(k, prog) : t == 1 ? c.Hire(k, prog) : k == 4 ? Buy() : c.Expand(k, prog)) { sfx.Chime(); clubV.Show(c, true, c.Annex(prog)); Keep(); } hud.ShowClub(prog); return true; }
            bool Buy() { if (!c.BuyLand(prog)) return false; clubGo = c.land % 2 == 1 ? 1.4f : -1.4f; return true; }   // đưa máy quay sang lô vừa mua
            if (a.StartsWith("logo:")) { var q = a.Split(':'); c.Pick(int.Parse(q[1]), int.Parse(q[2])); sfx.Tick(); Named(); return true; }
            if (a.StartsWith("clubtab:")) { hud.clubTab = int.Parse(a.Substring(8)); sfx.Tick(); hud.ShowClub(prog); return true; }
            if (a.StartsWith("towntab:")) { hud.townTab = int.Parse(a.Substring(8)); sfx.Tick(); Town(); return true; }
            if (a.StartsWith("townface:")) { hud.folkAt = int.Parse(a.Substring(9)); sfx.Tick(); Town(); return true; }
            if (a.StartsWith("townrow:")) { TownRow(int.Parse(a.Substring(8))); return true; }
            if (a.StartsWith("train:")) { if (Training.Train(prog, int.Parse(a.Substring(6)))) { sfx.Chime(); Keep(); } hud.ShowSelf(prog); return true; }
            if (a.StartsWith("point:")) { if (prog.Raise(int.Parse(a.Substring(6)))) { sfx.Chime(); Keep(); } hud.ShowSelf(prog); return true; }
            switch (a)
            {
                case "club":
                    if (!prog.ClubOpen) { sfx.Tick(); hud.Ask(Lang.T("My club"), string.Format(Lang.T("Reach level {0} to unlock"), Growth.Club) + "\n" + Lang.T("Play and train as your own character to level up and get points."), "My player", "Later", () => Act("me"), icon: "club"); return true; }
                    hud.ShowClub(prog); Go("club"); return true;
                case "self": hud.ShowSelf(prog); Go("self"); return true;
                case "brand": if (!clubOn) return true; hud.ShowDecor(prog, false); hud.ShowBrand(c, !hud.Branding); return true;
                case "town": if (!clubOn) return true; if (hud.Towning) { hud.TownOff(); return true; } hud.ShowDecor(prog, false); hud.ShowBrand(c, false); clubV.Paint(prog.decor); clubV.Show(c, false, c.Annex(prog)); GuestFaces(); Town(); return true;
                case "towngift": { int n = c.ClaimBond(hud.folkAt, prog); if (n > 0) { sfx.Clap(0.4f); hud.ClubPop(new Vector3(0.5f, 0.6f, 1), n, true); Keep(); } hud.ShowClub(prog); Town(); return true; }
                case "clubhi": { var g = life?.Regular; if (g == null) return true; var at = cam.WorldToViewportPoint(clubV.World(g.g[0].pos, 2.4f)); int w = life.Hello(); sfx.Chime(); hud.HeartPop(at); hud.Toast(Lang.T(Crew.Guests[w].name) + "  ·  " + Lang.T(Club.Bio[w]), 2.4f); return true; }
                case "clubname": c.Call(hud.TypedName); Named(); return true;
                case "clubidea": { var o = System.Array.IndexOf(Club.Ideas, c.name); c.Call(Club.Ideas[o < 0 ? Random.Range(0, Club.Ideas.Length) : (o + 1) % Club.Ideas.Length]); sfx.Tick(); Named(); return true; }
                case "clubprice": c.price = (c.price + 1) % 3; Keep(); hud.ShowClub(prog); return true;
                case "clubvip": if (life != null && life.Greet()) { sfx.Chime(); hud.ShowClub(prog); } return true;
                case "clubevent": if (life?.pending != null) hud.ClubAsk(life.pending, c.Scale); return true;
                case "cluba": case "clubb": hud.ClubShut(); if (life == null) return true; hud.ClubPop(new Vector3(0.5f, 0.6f, 1), life.Answer(a == "cluba"), true); sfx.Clap(0.4f); Keep(); hud.ShowClub(prog); return true;
            }
            return false;
        }

        float townT;
        void Town() { if (hud.townTab == 3) PupilFaces(); hud.ShowTown(prog, guestFaces, life, Today); }
        /// Chụp chân dung học trò nào sắp hiện ra trong bảng thôi.
        void PupilFaces() { var c = prog.club; foreach (var k in c.kid != null ? new[] { c.kid } : c.Kids()) { var t = hud.pupilFace[k.name]; if (!t || !((RenderTexture)t).IsCreated()) hud.pupilFace[k.name] = Portraits(t ? new[] { (RenderTexture)t } : null, Pupil + 1 + k.name, 1, 104, 104)[0]; } }
        /// Nút ở hàng thứ i trong bảng Cộng đồng: mở hoạt động, ký hoặc nhận tiền tài trợ, nhận và dạy học trò.
        void TownRow(int i)
        {
            var c = prog.club; if (hud.townTab == 1) { if (life != null && life.Host(i)) { sfx.Clap(0.7f); hud.TownOff(); hud.Toast(Lang.T(Club.Funs[i].name) + "!", 2); Keep(); hud.ShowClub(prog); return; } if (life != null && !life.Open) hud.Toast(Lang.T("The club is closed for the night."), 2); sfx.Tick(); }
            else if (hud.townTab == 2) { if (c.deal == null) { if (c.Sign(i, prog)) { sfx.Chime(); clubV.Ad(c); Keep(); } } else { int n = c.ClaimDeal(prog); if (n > 0) { sfx.Clap(0.6f); hud.ClubPop(new Vector3(0.5f, 0.6f, 1), n, true); clubV.Ad(c); Keep(); } else sfx.Tick(); } }
            else if (c.kid == null) { if (c.Adopt(i, prog)) { sfx.Chime(); Keep(); } }
            else if (c.kid.done >= Club.Course) { Act("gradplay"); return; }
            else if (i < 4) { int n = c.Teach(i, Today); if (n > 0) { sfx.Chime(); hud.Toast(Lang.T(Training.Kinds[i].name) + " +" + n); Keep(); } else sfx.Tick(); }
            hud.ShowClub(prog); Town();
        }
        void Named() { clubV.Brand(prog.club); hud.ShowClub(prog); hud.ShowBrand(prog.club, true); Keep(); }
        void ClubScene(bool on)
        {
            clubOn = on; foreach (var r in rigs) if (r) r.gameObject.SetActive(!on); if (!on) { life?.EndFun(); sfx.Festive(-1); prog.club.seen = Minute; Keep(); life = null; if (clubV) clubV.gameObject.SetActive(false); world.Restore(court, tod); return; }
            int gift = prog.club.Away(Minute, prog); Keep(); if (!clubV) clubV = ClubView.Create(); clubV.gameObject.SetActive(true); clubV.bang = sfx.Boom; clubV.Paint(prog.decor); hud.ShowDecor(prog, false); hud.ShowBrand(prog.club, false); clubV.Show(prog.club, false, prog.club.Annex(prog)); hud.clubTab = 0; life = new ClubLife(prog.club, prog, System.Environment.TickCount); clubPan = clubSlide = Vector2.zero; clubGo = 0; clubKeep = 0; hud.ClubShut(); hud.ShowClub(prog); if (gift > 0) hud.ClubBox("While you were away", gift);
        }
        void ClubPause(bool pause) { if (adOn || !clubOn || prog == null) return; if (pause) { life?.EndFun(); prog.club.seen = Minute; Keep(); } else { int g = prog.club.Away(Minute, prog); if (g > 0) { hud.ShowClub(prog); hud.ClubBox("While you were away", g); } } }

        void ClubPresent(float dt)
        {
            Time.timeScale = 1; int had = prog.coins; life.Step(dt); clubV.Tick(life, dt); sfx.Festive(life.fun); clubV.beat = sfx.BandBeat; clubV.pupil = prog.club.kid != null; clubV.pupilName = prog.club.kid?.name ?? 0; clubV.pupilBusy = prog.club.KidLeft(Today) > 0; world.Clock(clubV.Sky(life, dt), prog.club.lv[1] / 5f, clubV.World(new Vector2(0, 1.5f))); ClubCam(dt);
            foreach (var e in life.events)
            {
                var at = cam.WorldToViewportPoint(clubV.World(e.pos, 2.1f)); switch (e.kind)
                {
                    case ClubLife.Ev.Pay: hud.ClubPop(at, e.n); break;
                    case ClubLife.Ev.Vip: sfx.Clap(0.4f); hud.ClubPop(at, e.n, true); break;
                    case ClubLife.Ev.Angry: hud.ClubPop(at, 0); break;
                    case ClubLife.Ev.Swing: if (Random.value < 0.35f) sfx.Hit(Shot.Soft, 0.12f); break;
                    case ClubLife.Ev.Fun: sfx.Ovation(); hud.ClubBox(Club.Funs[(int)e.pos.x].name, e.n); Keep(); break;
                    case ClubLife.Ev.NewDay: if (prog.club.DealLapsed(prog)) { clubV.Ad(prog.club); hud.Toast(Lang.T("The sponsor deal ran out of time."), 3); Keep(); } break;
                    case ClubLife.Ev.Cup: sfx.Chime(); hud.ClubBox("Tournament complete!", e.n); Keep(); break;
                }
            }
            life.events.Clear(); if (prog.coins != had) hud.ShowClub(prog); hud.ClubNow(prog.club, life, life.pending != null ? cam.WorldToViewportPoint(clubV.World(new Vector2(6.6f, -9.2f), 1.2f)) : Vector3.zero);
            var vip = life.VipWaiting; hud.ClubVip(vip != null ? cam.WorldToViewportPoint(clubV.World(vip.g[0].pos, 2.4f)) : Vector3.zero);
            var pal = life.Regular; bool hot = false; for (int i = 0; i < 4; i++) hot |= prog.club.TownHot(i, prog, Today); hud.ClubFriends(hot, pal != null ? cam.WorldToViewportPoint(clubV.World(pal.g[0].pos, 2.4f)) : Vector3.zero); if (hud.Towning && (townT += dt) > 0.4f) { townT = 0; Town(); }
            if ((clubKeep += dt) > 15) { clubKeep = 0; prog.club.seen = Minute; Keep(); }
        }

        /// Đặt máy quay sao cho cả khu lọt vào phần màn hình còn trống; màn dọc phóng to hơn và cho kéo ngang.
        void ClubCam(float dt)
        {
            var box = hud.ClubFrame(); bool tall = cam.aspect < 1; const float fov = 24; cam.fieldOfView = fov; var q = Quaternion.Euler(47, tall ? -12 : -8, 0); float tan = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), tanX = tan * cam.aspect;
            // hình chiếu của khu sân lên mặt phẳng máy quay (coi như chiếu song song, đủ gần đúng ở góc hẹp)
            float back = prog.club.Annex(prog) ? 24 : 15; float right = 0.5f + ClubView.EdgeOf(Club.Right(prog.club.land)), left = 0.5f + ClubView.EdgeOf(Club.Left(prog.club.land)); Vector2 lo = Vector2.one * 1e9f, hi = -lo; var inv = Quaternion.Inverse(q); foreach (var p in new[] { new Vector2(-left, -13), new Vector2(right, -13), new Vector2(-left, back), new Vector2(right, back) }) for (int h = 0; h < 2; h++) { var c = inv * (clubV.World(p, h * (p.y > 0 ? 3.4f : 0)) - clubV.World(Vector2.zero)); lo = Vector2.Min(lo, c); hi = Vector2.Max(hi, c); }
            float dw = (hi.x - lo.x) / (2 * tanX * box.width) * 39 / (left + right) * (1 + 0.05f * prog.club.land), dh = (hi.y - lo.y) / (2 * tan * box.height), d = Mathf.Max(dw, dh); if (dw > dh) d = Mathf.Max(dh, dw * (tall ? 0.74f : 0.94f)); d *= 1.03f;
            Vector2 view = new Vector2(2 * d * tanX, 2 * d * tan), mid = (lo + hi) / 2, want = box.center - Vector2.one * 0.5f; var room = new Vector2(Mathf.Max(0, (hi.x - lo.x - view.x * box.width) / 2), Mathf.Max(0, (hi.y - lo.y - view.y * box.height) / 2)) + Vector2.one * 0.35f;
            var drag = hud.ClubDrag(); if (drag != Vector2.zero) clubSlide = -Vector2.Scale(drag, view) / Mathf.Max(dt, 0.004f); else clubSlide *= Mathf.Exp(-6 * dt); clubPan += drag != Vector2.zero ? -Vector2.Scale(drag, view) : clubSlide * dt; clubPan = new Vector2(Mathf.Clamp(clubPan.x, -room.x, room.x), Mathf.Clamp(clubPan.y, -room.y, room.y));
            if (clubGo != 0) { if (drag != Vector2.zero || Mathf.Abs(clubGo) <= dt) clubGo = 0; else { clubGo -= Mathf.Sign(clubGo) * dt; clubPan.x = Mathf.Lerp(clubPan.x, Mathf.Sign(clubGo) * room.x, 1 - Mathf.Exp(-5 * dt)); } }
            var off = mid + clubPan - Vector2.Scale(want, view); cam.transform.SetPositionAndRotation(clubV.World(Vector2.zero) + q * new Vector3(off.x, off.y, -d), q); aspectFit = -1;
            if (hud.ClubTap(out var tap))
            {   // chạm gần đồng xu nào thì nhặt đồng đó
                ClubLife.Coin best = null; float near = 0.055f; foreach (var c in life.coins) { var s = cam.WorldToViewportPoint(clubV.World(c.pos, 0.75f)); float m = new Vector2((s.x - tap.x) * Mathf.Max(1, cam.aspect), (s.y - tap.y) * Mathf.Max(1, 1 / cam.aspect)).magnitude; if (m < near * Mathf.Max(cam.aspect, 1 / cam.aspect) * 0.9f && (best == null || m < near)) { best = c; } }
                if (best != null && life.Collect(best)) { hud.ClubPop(cam.WorldToViewportPoint(clubV.World(best.pos, 1.4f)), 1, true); sfx.Tick(); hud.ShowClub(prog); }
            }
        }
    }
}
