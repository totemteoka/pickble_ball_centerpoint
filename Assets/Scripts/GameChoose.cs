using System.Collections.Generic;
using UnityEngine;
using Pickle.View;

namespace Pickle
{
    /// Hai phần học của thầy: chọn cách xử lý khi bóng dừng giữa chừng, và xem lại những pha vừa để mất.
    public partial class Game
    {
        // ---------- Chọn cách xử lý ----------
        PickAt pickWas; int pickWasNo; bool drewWay;
        bool ChooseAct(string a)
        {
            if (a.StartsWith("way:")) { int i = a[4] - '0'; if (sim.pickAt != PickAt.Ask && sim.pickAt != PickAt.Told) return true; sim.Choose(i); Remember(); drewWay = false; outLine.enabled = false; hud.ChooseRun(i); return true; }
            switch (a)
            {
                case "waynext": if (sim.pickAt != PickAt.Told) return true; sim.PickOn(); Remember(); if (sim.phase != Phase.MatchOver) { hud.ChooseWait(sim); pickWas = PickAt.Feed; } return true;
                case "review": StartReview(); return true;
                case "reviewnext": if (!Reviewing) return true; seeAt = (seeAt + 1) % looks.Count; ShowLook(); return true;
                case "reviewlearn": { if (!Reviewing) return true; int k = looks[seeAt].look.lesson; StopReview(); StartLesson(k, true); return true; }
                case "reviewback": if (!Reviewing) return true; StopReview(); screen = "result"; hud.Show("result"); return true;
            }
            return false;
        }
        void StartChoose() { pickWas = PickAt.Feed; drewWay = false; hud.ChooseWait(sim); Go("choose"); }
        void Lines() { if (!inLine) { inLine = Path3("InPath", new Color(1f, 1f, 1f, 0.75f)); outLine = Path3("OutPath", new Color(2.2f, 1.4f, 0.25f, 0.95f)); } }
        static void Draw(LineRenderer l, List<Vector3> p) { l.enabled = p.Count > 1; l.positionCount = p.Count; l.SetPositions(p.ToArray()); }
        void ChoosePresent()
        {
            Lines(); if (sim.phase == Phase.MatchOver) { inLine.enabled = outLine.enabled = false; return; }
            if (sim.pickAt == PickAt.Ask && pickWas != PickAt.Ask) { inP.Clear(); for (int i = sim.PathAt; i < sim.path.Count && sim.path[i].bounces < (sim.lesson.bounce ? 2 : 1) && (sim.lesson.bounce && sim.path[i].bounces == 0 || sim.path[i].pos.z > sim.agents[0].pos.y - (sim.lesson.leave ? 9 : 0)); i += 3) inP.Add(sim.path[i].pos); Draw(inLine, inP); hud.ChooseAsk(sim); sfx.Tick(); }
            if (sim.pickAt == PickAt.Feed) inLine.enabled = outLine.enabled = false; else if (sim.pickAt == PickAt.Play) inLine.enabled = false;
            if (sim.struck && !drewWay) { drewWay = true; outP.Clear(); for (int i = sim.PathAt; i < sim.path.Count && sim.path[i].bounces == 0; i += 3) outP.Add(sim.path[i].pos); Draw(outLine, outP); }
            if (sim.pickAt == PickAt.Told && pickWas != PickAt.Told) { hud.ChooseTold(sim); if (sim.way.worth == 2) { sfx.Chime(); world.Cheer(0.5f); } }
            pickWas = sim.pickAt;
        }

        // ---------- Xem lại pha để mất ----------
        class Clip { public Look look; public Frame[] f; public int hit; public string score; }
        const int Skip = 2, Before = 110; readonly List<Clip> looks = new List<Clip>(); int myHitAt = -1, seeAt; float seeT, holdT; bool Reviewing => screen == "review" && looks.Count > 0;
        /// Hết điểm mà do mình: cất lại vài giây hình. Chỉ giữ ba pha đáng học nhất, mỗi lỗi một pha.
        void KeepLook()
        {
            var k = sim.look; sim.look = null; if (k == null || demo || watch || Online || Versus || sim.drill || Showing) return; int pivot = k.slip == Slip.Late ? hitAt : myHitAt, oldest = Mathf.Max(0, tapeN - Tape + 2); if (pivot < 0 || pivot - 30 < oldest) return;
            int same = looks.FindIndex(x => x.look.slip == k.slip); if (same < 0 && looks.Count >= 3) { int low = 0; for (int i = 1; i < looks.Count; i++) if (looks[i].look.Worth < looks[low].look.Worth) low = i; if (looks[low].look.Worth >= k.Worth) return; same = low; }
            int from = Mathf.Max(oldest, pivot - Before), n = (tapeN - 1 - from) / Skip + 1; var c = new Clip { look = k, f = new Frame[n], hit = (pivot - from) / Skip, score = sim.rules.score[0] + " – " + sim.rules.score[1] }; for (int i = 0; i < n; i++) c.f[i] = tape[(from + i * Skip) % Tape].Copy(); if (same >= 0) looks[same] = c; else looks.Add(c);
        }
        void StartReview() { if (looks.Count == 0) return; looks.Sort((x, y) => y.look.Worth - x.look.Worth); EndReplay(); seeAt = 0; screen = "review"; hud.Show("review"); foreach (var t in new[] { ring, aimRing, youRing, youRing2, aimRing2, goal, burst }) t.gameObject.SetActive(false); ShowLook(); }
        void ShowLook()
        {
            var c = looks[seeAt]; seeT = 0; holdT = -1; hud.ReviewCard(c.look, seeAt, looks.Count, c.score); Lines(); inLine.enabled = outLine.enabled = false; if (c.look.line) MatchSim.BetterLine(c.look, outP); else outP.Clear(); SetClip(c);
        }
        void SetClip(Clip c) { for (int i = 0; i < 4; i++) { rigs[i].CancelSwing(); inSwing[i] = false; rigs[i].pos = c.f[0].pos[i]; rigs[i].yaw = c.f[0].yaw[i]; rigs[i].mood = Mood.Ready; rigs[i].Teleport(); } trail.Clear(); }
        void StopReview() { Time.timeScale = 1; if (outLine) outLine.enabled = false; trail.emitting = false; trail.Clear(); for (int i = 0; i < 4; i++) { rigs[i].CancelSwing(); wasSwing[i] = inSwing[i] = turned[i] = false; rigs[i].pos = sim.agents[i].pos; rigs[i].yaw = sim.agents[i].team == 0 ? 0 : 180; rigs[i].Teleport(); } }
        /// Chiếu vòng lặp: tới đúng lúc bạn đánh thì dừng một nhịp, vẽ đường bóng nên đánh, rồi chạy tiếp cho thấy chuyện đã xảy ra.
        bool ReviewStep()
        {
            if (!Reviewing) return false; var c = looks[seeAt]; float un = Mathf.Min(Time.unscaledDeltaTime, 0.05f); bool stop = holdT > 0;
            if (stop) { holdT -= un; Time.timeScale = 0; } else { Time.timeScale = 0.6f; seeT += Mathf.Min(Time.deltaTime, 0.05f) * 120 / Skip; if (holdT == -1 && seeT >= c.hit && outP.Count > 1) { seeT = c.hit; holdT = 2.0f; sfx.Hit(c.look.use, 0.4f); Draw(outLine, outP); } }
            if (seeT >= c.f.Length - 1.01f) { holdT = -1; seeT = 0; outLine.enabled = false; SetClip(c); }
            int n = Mathf.Clamp((int)seeT, 0, c.f.Length - 2); PoseFrame(c.f[n], c.f[n + 1], Mathf.Clamp01(seeT - n), MatchSim.Dt * Skip); ReviewCam(c.f[n]); return true;
        }
        void ReviewCam(Frame f) { if (Mathf.Abs(cam.aspect - aspectFit) > 0.001f) Fit(); float edge = camBase.z + camBase.y / Mathf.Tan((camPitch + fitFov * 0.5f) * Mathf.Deg2Rad), need = Mathf.Clamp(edge - (Mathf.Min(f.pos[0].y, sim.singles ? 9 : f.pos[1].y) - 0.75f), 0, 3.5f); camBack = Mathf.Lerp(camBack, need, 1 - Mathf.Exp(-5f * Time.unscaledDeltaTime)); cam.nearClipPlane = 0.3f; cam.fieldOfView = fitFov; cam.transform.SetPositionAndRotation(camBase + new Vector3(0, 0, -camBack), Quaternion.Euler(camPitch, 0, 0)); }
    }
}
