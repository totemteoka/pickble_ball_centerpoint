using UnityEngine;
using Pickle.View;

namespace Pickle
{
    /// Quay chậm cú đẹp: ghi lại vài giây gần nhất, hết điểm thì chiếu lại từ góc máy khác. Chạm màn hình để bỏ qua.
    public partial class Game
    {
        class Frame { public Vector3 ball; public readonly Vector2[] pos = new Vector2[4], vel = new Vector2[4]; public readonly float[] yaw = new float[4], left = new float[4], stride = new float[4], arms = new float[4]; public readonly bool[] swing = new bool[4], back = new bool[4]; public readonly Shot[] shot = new Shot[4]; public readonly Vector3[] at = new Vector3[4]; public Frame Copy() { var c = new Frame { ball = ball }; for (int i = 0; i < 4; i++) { c.pos[i] = pos[i]; c.vel[i] = vel[i]; c.yaw[i] = yaw[i]; c.left[i] = left[i]; c.stride[i] = stride[i]; c.arms[i] = arms[i]; c.swing[i] = swing[i]; c.back[i] = back[i]; c.shot[i] = shot[i]; c.at[i] = at[i]; } return c; } }
        const int Tape = 840; readonly Frame[] tape = new Frame[Tape]; int tapeN, hitAt = -1, hitBy, rallyHits, playTo; Shot hitShot; float playAt = -1, lastReplay = -99; bool wantReplay, knock; Vector3 shotCam, watchAt; readonly bool[] inSwing = new bool[4];
        bool Replaying => playAt >= 0;

        void Record()
        {
            if (demo || sim.drill) return; var f = tape[tapeN % Tape] ??= new Frame(); tapeN++; f.ball = sim.ballPos;
            for (int i = 0; i < 4; i++) { var a = sim.agents[i]; f.pos[i] = a.pos; f.vel[i] = a.vel; f.yaw[i] = rigs[i].yaw; f.stride[i] = rigs[i].stride; f.arms[i] = rigs[i].arms; f.swing[i] = a.swinging; f.back[i] = a.backhand; f.shot[i] = a.shot; f.at[i] = a.contactPos; f.left[i] = a.contactIn; }
        }
        void NoteHit(SimEvent e) { hitAt = tapeN; if (e.agent == 0) myHitAt = tapeN; hitBy = e.agent; hitShot = e.shot; if (++rallyHits > 400) rallyHits = 400; }
        /// Đáng xem lại: đập ăn điểm, hoặc điểm kết thúc một pha bóng dài.
        void NoteEnd() { wantReplay = GameConfig.Replays && !demo && !Online && !Showing && !sim.drill && !shooting && !sim.disputing && hitAt >= 0 && lastFault == "WINNER" && (hitShot == Shot.Smash || rallyHits >= GameConfig.ReplayRally) && Time.unscaledTime - lastReplay > GameConfig.ReplayGap; rallyHits = 0; }

        /// Dựng lại bóng và bốn người theo hai khung hình đã ghi; step là khoảng cách giữa hai khung.
        void PoseFrame(Frame f, Frame g, float k, float step)
        {
            float dt = Time.deltaTime; ball.position = (g.ball - f.ball).sqrMagnitude > 0.25f ? f.ball : Vector3.Lerp(f.ball, g.ball, k); ball.Rotate(spin * dt, Space.World); trail.emitting = true;
            for (int i = 0; i < 4; i++)
            {
                var r = rigs[i]; r.pos = Vector2.Lerp(f.pos[i], g.pos[i], k); r.vel = f.vel[i]; r.yaw = Mathf.LerpAngle(f.yaw[i], g.yaw[i], k); r.stride = f.stride[i]; r.arms = f.arms[i]; r.lookAt = ball.position; r.mood = Mood.Ready; r.holdBall = false; r.inHand = null; r.guard = 0; r.dribble = -1; r.five = 0;
                if (f.swing[i] && !inSwing[i]) { r.BeginSwing(f.shot[i], f.back[i], f.at[i], f.left[i]); inSwing[i] = true; } else if (f.swing[i]) r.UpdateContact(f.at[i], Mathf.Max(0, f.left[i] - k * step)); else if (inSwing[i]) { r.Struck(f.at[i]); inSwing[i] = false; }
            }
        }
        /// Trả về true khi đang chiếu lại, trận đấu đứng yên chờ.
        bool ReplayStep()
        {
            if (!Replaying) { if (!wantReplay || sim.phase != Phase.PointOver || sim.phaseTime < 0.6f) return false; StartReplay(); }
            float gone = playAt - hitAt; Time.timeScale = gone > -30 && gone < 26 ? 0.28f : 0.6f; playAt += Time.deltaTime * 120; if (playAt >= playTo) { EndReplay(); return false; }
            int n = (int)playAt; float k = playAt - n; Frame f = tape[n % Tape], g = tape[(n + 1) % Tape]; float dt = Time.deltaTime; PoseFrame(f, g, k, MatchSim.Dt);
            if (!knock && playAt >= hitAt) { knock = true; sfx.Hit(hitShot, 0.7f); if (hitShot == Shot.Smash) Burst(ball.position, true); }
            if (burst.gameObject.activeSelf) { burstT += dt; if (burstT > 0.3f) burst.gameObject.SetActive(false); else { burst.localScale = Vector3.one * Mathf.Lerp(0.3f, 2.0f, burstT / 0.3f); burstM.SetColor("_Color", new Color(1f, 0.62f, 0.20f, 1 - burstT / 0.3f)); burst.rotation = cam.transform.rotation * Quaternion.Euler(-90, 0, 0); } }
            foreach (var t in new[] { ring, aimRing, youRing, youRing2, aimRing2 }) t.gameObject.SetActive(false);
            watchAt = Vector3.Lerp(watchAt, Vector3.Lerp(tape[hitAt % Tape].ball, ball.position, 0.45f), 1 - Mathf.Exp(-4 * dt)); cam.nearClipPlane = 0.3f; cam.fieldOfView = cam.aspect < 1 ? 62 : 42; shotCam += new Vector3(0, 0.12f, 0) * dt; cam.transform.SetPositionAndRotation(shotCam, Quaternion.LookRotation(watchAt - shotCam)); return true;
        }
        /// Người đứng cách tia nhìn từ máy quay tới điểm đánh bao xa; càng xa máy thì càng ít che.
        static float Clear(Vector3 eye, Vector2 who, Vector3 at)
        {
            var e = new Vector2(eye.x, eye.z); var d = new Vector2(at.x, at.z) - e; float len = d.magnitude; d /= Mathf.Max(0.01f, len); float along = Vector2.Dot(who - e, d); if (along < -1 || along > len - 0.9f) return 9; float off = (who - e - d * along).magnitude; return off + Mathf.Max(0, along - 3) * 0.3f;
        }
        void StartReplay()
        {
            wantReplay = false; int first = Mathf.Max(0, tapeN - Tape + 4); playAt = Mathf.Max(first, hitAt - 62); playTo = Mathf.Min(tapeN - 2, hitAt + 140); if (hitAt < first || playTo - hitAt < 20) { playAt = -1; return; }
            knock = false; var c = tape[hitAt % Tape].ball; float dir = sim.agents[hitBy].team == 0 ? 1 : -1; 
            // từ bên hông ngang tầm mắt, hoặc thấp phía đối diện để thấy bóng lao tới
            float sideCam = sim.padel ? 4.5f : 5.4f, top = -1; foreach (var p in new[] { new Vector3(sideCam, 1.5f, c.z + dir * 3.2f), new Vector3(sideCam, 1.7f, c.z - dir * 1.5f), new Vector3(-2.9f, 1.35f, c.z + dir * 6.4f), new Vector3(2.9f, 1.35f, c.z + dir * 6.4f), new Vector3(0, 1.9f, c.z + dir * 7.4f) })
            {
                float free = 9; for (int n = (int)playAt; n < playTo; n += 12) for (int i = 0; i < 4; i++) free = Mathf.Min(free, Clear(p, tape[n % Tape].pos[i], c)); free = Mathf.Min(free, 1.6f) + Random.value * 0.3f; if (free > top) { top = free; shotCam = p; }
            }
            watchAt = c; var f = tape[(int)playAt % Tape];
            for (int i = 0; i < 4; i++) { rigs[i].CancelSwing(); inSwing[i] = false; rigs[i].pos = f.pos[i]; rigs[i].yaw = f.yaw[i]; rigs[i].mood = Mood.Ready; rigs[i].Teleport(); } trail.Clear(); hud.Replay(true); hud.HideMessage(); lastReplay = Time.unscaledTime;
        }
        void EndReplay()
        {
            if (!Replaying) return; playAt = -1; Time.timeScale = 1; hud.Replay(false); burst.gameObject.SetActive(false); trail.emitting = false; trail.Clear(); for (int i = 0; i < 4; i++) { rigs[i].CancelSwing(); wasSwing[i] = inSwing[i] = turned[i] = false; rigs[i].pos = sim.agents[i].pos; rigs[i].yaw = sim.agents[i].team == 0 ? 0 : 180; rigs[i].Teleport(); } lastReplay = Time.unscaledTime;
        }
    }
}
