using UnityEngine;
using Pickle.View;

namespace Pickle
{
    /// Máy quay cho video quảng cáo, chỉ có ở bản web và trong Unity (tools/film.mjs).
    public partial class Game
    {
        partial void FilmCam(ref Vector3 p, ref float pitch, ref float yaw); partial void FilmHit(int who, Shot shot); partial void FilmPads(ref HumanInput a, ref HumanInput b);
#if UNITY_WEBGL || UNITY_EDITOR
        int filmMode, filmWho; Vector3 filmAt, filmTo; bool filmCut, filmHit, filmBad;
        /// "sân,giờ,trời,kỹ năng,hiện nút,kiểu máy quay,quay ai". Kỹ năng -1: bốn máy đánh đôi; -2: chỉ đổi sân; -3: chỉ đổi máy quay; -4: bài tập đập bóng; -6: chỉ bật máy tự bấm; -7: máy tự bấm nhưng đánh vụng, để mất điểm; -8: cất hai pha mẫu từ cú vừa đánh để soi màn xem lại; -5: hai người một máy (hai kiểu này máy tự bấm).
        /// Kiểu máy quay: 0 như trong trận, 1 bám sau lưng, 2 đón trước mặt, 3 sát mép lưới, 4 bay vòng trên cao.
        [UnityEngine.Scripting.Preserve] void Film(string s)
        {
            var v = System.Array.ConvertAll(s.Split(','), int.Parse); hud.canvas.enabled = v[4] == 1; filmMode = v.Length > 5 ? v[5] : 0; filmWho = v.Length > 6 ? v[6] : 0; filmCut = true; if (v[3] == -3) return; if (v[3] == -8) { if (myHitAt < 0) return; var at = tape[myHitAt % Tape].ball; sim.look = new Look { slip = Slip.DriveAtNet, lesson = 1, from = at, better = new Vector3(-0.8f, Court.BallR, 1.6f), use = Shot.Soft, line = true }; KeepLook(); sim.look = new Look { slip = Slip.ToThem, lesson = 6, from = at, better = new Vector3(2.1f, Court.BallR, 5.2f), use = Shot.Drive, line = true }; KeepLook(); return; } filmHit = v[3] <= -4; filmBad = v[3] == -7; if (v[3] == -6 || filmBad) return;
            skyOpt = v[2]; court = v[0]; tod = v[1]; Place(court, tod);
            if (v[3] == -5) { Leave(); Fresh(Sp.Duo); duoTeam = false; one = true; cast = new[] { 1, 0, 2, 3 }; NewMatch(false); Go("play"); } else if (filmHit) { autoRun = true; Act("drill1"); } else if (v[3] >= 0) Preview(v[3]); else if (v[3] == -1) { Leave(); Fresh(Sp.None); watch = true; NewMatch(true); Go("play"); }
        }
        /// Thử chỗ đứng của nhân vật ở trang chủ: "x,z,hướng máy" tính bằng phần mười mét và độ.
        [UnityEngine.Scripting.Preserve] void Stand(string s) { var v = System.Array.ConvertAll(s.Split(','), int.Parse); HeroAt = new Vector2(v[0] * 0.1f, v[1] * 0.1f); heroTurn = v[2]; Go("menu"); }
        partial void FilmPads(ref HumanInput a, ref HumanInput b) { if (filmHit) { a = FilmPad(0); b = FilmPad(2); } }
        HumanInput FilmPad(int id)
        {
            var i = HumanInput.None; i.power = 0.8f; if (sim.phase == Phase.Rally && sim.responder == id) i.held = !filmBad ? 0 : tapeN / 2200 % 2 == 0 ? 2 : -1; if (filmBad && sim.phase == Phase.Rally) i.power = 0.05f;
            else if (sim.phase == Phase.ServePrep && sim.phaseTime > 1.2f) { if (sim.phaseTime % 1 < 0.6f) i.held = 0; else i.released = 0; } return i;
        }
        partial void FilmHit(int who, Shot shot) { if (filmMode > 0) Debug.Log("[FILM] " + who + " " + shot); }
        partial void FilmCam(ref Vector3 p, ref float pitch, ref float yaw)
        {
            if (filmMode == 0) return; if (goal) goal.gameObject.SetActive(false); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false);
            var r = rigs[filmWho]; float side = filmWho < 2 ? 1 : -1, fov = 50; Vector3 me = new Vector3(r.pos.x, 0, r.pos.y), at, to, ballP = ballNow;
            if (filmMode == 1) { at = me + new Vector3(0.95f * side, 1.95f, -3.1f * side); to = me + new Vector3((ballP.x - me.x) * 0.22f, 1.25f, 4.5f * side); fov = 56; }
            else if (filmMode == 2) { at = me + new Vector3(-0.75f * side, 1.15f, 2.9f * side); to = me + new Vector3(0, 1.22f, 0); fov = 46; }
            else if (filmMode == 3) { at = new Vector3(-4.4f, 1.9f, -8.6f); to = new Vector3(Mathf.Lerp(0.2f, ballP.x, 0.15f), 1.0f, -0.6f); fov = 62; }
            else { float t = Time.unscaledTime * 0.35f; at = new Vector3(Mathf.Sin(t) * 9, 5.2f, -Mathf.Cos(t) * 11); to = new Vector3(0, 0.9f, 0); fov = 64; }
            float k = filmCut ? 1 : 1 - Mathf.Exp(-(filmMode == 2 ? 7.5f : 7f) * Time.deltaTime); filmCut = false; filmAt = Vector3.Lerp(filmAt, at, k); filmTo = Vector3.Lerp(filmTo, to, k);
            p = filmAt; var q = Quaternion.LookRotation(filmTo - filmAt).eulerAngles; pitch = q.x; yaw = q.y; cam.fieldOfView = fov;
        }
#endif
    }
}
