using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Quản lý sân: nối phần luật (ClubLife), khu sân 3D (ClubView) và màn hình; cùng trang nâng cấp bản thân.
    public partial class Game
    {
        bool clubOn; ClubLife life; ClubView clubV; float clubKeep, seatA; Vector2 clubPan, clubSlide;
        static int Minute => (int)(System.DateTime.UtcNow - new System.DateTime(2020, 1, 1)).TotalMinutes;

        bool ClubAct(string a)
        {
            var c = prog.club; if (a.StartsWith("up:")) { if (c.Upgrade(int.Parse(a.Substring(3)), prog)) { sfx.Chime(); clubV.Show(c, true); Keep(); } hud.ShowClub(prog); return true; }
            if (a.StartsWith("train:")) { if (Training.Train(prog, int.Parse(a.Substring(6)))) { sfx.Chime(); Keep(); } hud.ShowSelf(prog); return true; }
            if (a.StartsWith("point:")) { if (prog.Raise(int.Parse(a.Substring(6)))) { sfx.Chime(); Keep(); } hud.ShowSelf(prog); return true; }
            switch (a)
            {
                case "club": hud.ShowClub(prog); Go("club"); return true;
                case "self": hud.ShowSelf(prog); Go("self"); return true;
                case "clubprice": c.price = (c.price + 1) % 3; Keep(); hud.ShowClub(prog); return true;
                case "clubevent": if (life?.pending != null) hud.ClubAsk(life.pending, c.Scale); return true;
                case "cluba": case "clubb": hud.ClubShut(); if (life == null) return true; hud.ClubPop(new Vector3(0.5f, 0.6f, 1), life.Answer(a == "cluba"), true); sfx.Clap(0.4f); Keep(); hud.ShowClub(prog); return true;
            }
            return false;
        }

        void ClubScene(bool on)
        {
            clubOn = on; foreach (var r in rigs) if (r) r.gameObject.SetActive(!on); if (!on) { prog.club.seen = Minute; Keep(); life = null; if (clubV) clubV.gameObject.SetActive(false); world.Restore(court, tod); return; }
            int gift = prog.club.Away(Minute, prog); Keep(); if (!clubV) clubV = ClubView.Create(); clubV.gameObject.SetActive(true); clubV.Paint(prog.decor); hud.ShowDecor(prog, false); clubV.Show(prog.club, false); life = new ClubLife(prog.club, prog, System.Environment.TickCount); clubPan = clubSlide = Vector2.zero; clubKeep = 0; hud.ClubShut(); hud.ShowClub(prog); if (gift > 0) hud.ClubBox("While you were away", gift);
        }
        void ClubPause(bool pause) { if (!clubOn || prog == null) return; if (pause) { prog.club.seen = Minute; Keep(); } else { int g = prog.club.Away(Minute, prog); if (g > 0) { hud.ShowClub(prog); hud.ClubBox("While you were away", g); } } }

        void ClubPresent(float dt)
        {
            Time.timeScale = 1; int had = prog.coins; life.Step(dt); clubV.Tick(life, dt); world.Clock(life.hour, prog.club.lv[1] / 5f, clubV.World(new Vector2(0, 1.5f))); ClubCam(dt);
            foreach (var e in life.events)
            {
                var at = cam.WorldToViewportPoint(clubV.World(e.pos, 2.1f)); switch (e.kind)
                {
                    case ClubLife.Ev.Pay: hud.ClubPop(at, e.n); break;
                    case ClubLife.Ev.Angry: hud.ClubPop(at, 0); break;
                    case ClubLife.Ev.Swing: if (Random.value < 0.35f) sfx.Hit(Shot.Soft, 0.12f); break;
                    case ClubLife.Ev.Cup: sfx.Chime(); hud.ClubBox("Tournament complete!", e.n); Keep(); break;
                }
            }
            life.events.Clear(); if (prog.coins != had) hud.ShowClub(prog); hud.ClubNow(prog.club, life, life.pending != null ? cam.WorldToViewportPoint(clubV.World(new Vector2(6.6f, -9.2f), 1.2f)) : Vector3.zero);
            if ((clubKeep += dt) > 15) { clubKeep = 0; prog.club.seen = Minute; Keep(); }
        }

        /// Đặt máy quay sao cho cả khu lọt vào phần màn hình còn trống; màn dọc phóng to hơn và cho kéo ngang.
        void ClubCam(float dt)
        {
            var box = hud.ClubFrame(); bool tall = cam.aspect < 1; const float fov = 24; cam.fieldOfView = fov; var q = Quaternion.Euler(47, tall ? -12 : -8, 0); float tan = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), tanX = tan * cam.aspect;
            // hình chiếu của khu sân lên mặt phẳng máy quay (coi như chiếu song song, đủ gần đúng ở góc hẹp)
            Vector2 lo = Vector2.one * 1e9f, hi = -lo; var inv = Quaternion.Inverse(q); foreach (var p in new[] { new Vector2(-19.5f, -13), new Vector2(19.5f, -13), new Vector2(-19.5f, 15), new Vector2(19.5f, 15) }) for (int h = 0; h < 2; h++) { var c = inv * (clubV.World(p, h * (p.y > 0 ? 3.4f : 0)) - clubV.World(Vector2.zero)); lo = Vector2.Min(lo, c); hi = Vector2.Max(hi, c); }
            float dw = (hi.x - lo.x) / (2 * tanX * box.width), dh = (hi.y - lo.y) / (2 * tan * box.height), d = Mathf.Max(dw, dh); if (dw > dh) d = Mathf.Max(dh, dw * (tall ? 0.74f : 0.94f)); d *= 1.03f;
            Vector2 view = new Vector2(2 * d * tanX, 2 * d * tan), mid = (lo + hi) / 2, want = box.center - Vector2.one * 0.5f; var room = new Vector2(Mathf.Max(0, (hi.x - lo.x - view.x * box.width) / 2), Mathf.Max(0, (hi.y - lo.y - view.y * box.height) / 2)) + Vector2.one * 0.35f;
            var drag = hud.ClubDrag(); if (drag != Vector2.zero) clubSlide = -Vector2.Scale(drag, view) / Mathf.Max(dt, 0.004f); else clubSlide *= Mathf.Exp(-6 * dt); clubPan += drag != Vector2.zero ? -Vector2.Scale(drag, view) : clubSlide * dt; clubPan = new Vector2(Mathf.Clamp(clubPan.x, -room.x, room.x), Mathf.Clamp(clubPan.y, -room.y, room.y));
            var off = mid + clubPan - Vector2.Scale(want, view); cam.transform.SetPositionAndRotation(clubV.World(Vector2.zero) + q * new Vector3(off.x, off.y, -d), q); aspectFit = -1;
            if (hud.ClubTap(out var tap))
            {   // chạm gần đồng xu nào thì nhặt đồng đó
                ClubLife.Coin best = null; float near = 0.055f; foreach (var c in life.coins) { var s = cam.WorldToViewportPoint(clubV.World(c.pos, 0.75f)); float m = new Vector2((s.x - tap.x) * Mathf.Max(1, cam.aspect), (s.y - tap.y) * Mathf.Max(1, 1 / cam.aspect)).magnitude; if (m < near * Mathf.Max(cam.aspect, 1 / cam.aspect) * 0.9f && (best == null || m < near)) { best = c; } }
                if (best != null && life.Collect(best)) { hud.ClubPop(cam.WorldToViewportPoint(clubV.World(best.pos, 1.4f)), 1, true); sfx.Tick(); hud.ShowClub(prog); }
            }
        }
    }
}
