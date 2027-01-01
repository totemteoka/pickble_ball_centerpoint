#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using Pickle.View;
using HB = Pickle.View.HumanBuilder;

namespace Pickle
{
    /// Phòng tập: cho một người làm từng động tác riêng, chụp chuỗi hình và đo độ mượt (-shots .../motion).
    public partial class Game
    {
        /// Ghi vị trí, vận tốc, hướng thân của cả bốn người trong một trận thật để đo độ mượt.
        IEnumerator Trace(float secs)
        {
            watch = true; court = 2; tod = 1; Time.captureDeltaTime = 1 / 73f; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; var sb = new System.Text.StringBuilder("t,i,phase,resp,swing,x,y,vx,vy,yaw,stride,bx,by,bz,px,pz\n"); float t = 0; var c = System.Globalization.CultureInfo.InvariantCulture;
            while (t < secs && sim.phase != Phase.MatchOver)
            {
                yield return null; t += Time.deltaTime;
                for (int i = 0; i < 4; i++) { var r = rigs[i]; var h = r.b[0].position; var b = ball.position; sb.Append(string.Format(c, "{0:0.0000},{1},{2},{3},{4},{5:0.0000},{6:0.0000},{7:0.000},{8:0.000},{9:0.00},{10:0.00},{11:0.0000},{12:0.0000},{13:0.0000},{14:0.0000},{15:0.0000}\n", t, i, (int)sim.phase, sim.responder, sim.agents[i].swinging ? 1 : 0, r.pos.x, r.pos.y, r.vel.x, r.vel.y, r.yaw, r.stride, b.x, b.y, b.z, h.x, h.z)); }
            }
            System.IO.File.WriteAllText("Logs/trace.csv", sb.ToString());
        }

        /// Chờ cảnh cãi nhau (một bóng ngoài, một bóng trong) rồi chụp đúng góc máy và giao diện thật.
        IEnumerator Quarrel(Action<string> snap)
        {
            UI.Lang.Set("vi"); hud.RefreshOptions(); Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0;
            for (int row = 0, seed = 1; row < 2 && seed < 40; seed++)
            {
                UnityEngine.Random.InitState(seed); watch = true; court = seed % 3; tod = 1; Time.captureDeltaTime = 1 / 30f; NewMatch(false, seed); Go("play"); hud.canvas.enabled = false; float t = 0;
                while (!sim.disputing && t < 90) { yield return null; t += Time.deltaTime; } if (!sim.disputing || sim.disputeIn != (row == 1)) continue;
                Debug.Log($"[SHOT] #M quarrel seed {seed} t={t:0} in={sim.disputeIn} spot={sim.disputeSpot} edge={MatchSim.Inside(sim.disputeSpot):0.00}"); hud.canvas.enabled = true; int n = 0, f = 0;
                while (sim.disputing || f < 190) { if (f++ % 24 == 12) { foreach (var q in hud.GetComponentsInChildren<Transform>(true)) q.gameObject.layer = 5; Canvas.ForceUpdateCanvases(); snap($"quar{row}_{n++:00}"); } yield return null; } row++;
            }
        }

        /// Chụp chân dung bốn nhân vật nữ và một nam để so vóc dáng, khuôn mặt.
        IEnumerator Looks(Action<string> snap)
        {
            watch = true; court = 2; tod = 1; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; yield return null; paused = true; foreach (var x in rigs) x.gameObject.SetActive(false); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false);
            foreach (int who in new[] { 1, 5, 3, 7, 0, 2, 6, 4 })
            {
                var r = HumanRig.Create("look" + who, Wardrobe.Own(who, out int pf, out int pe), transform, pf, pe); r.pos = new Vector2(0, -5); r.yaw = 0; r.mood = Mood.Ready; r.lookAt = new Vector3(0, 1.5f, 6); r.Teleport(); int n = 0;
                void Shot(float yaw, float y, float dist, float fov) { var at = new Vector3(0, y, -5); cam.fieldOfView = fov; cam.transform.position = at + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0.1f, -dist); cam.transform.LookAt(at); snap($"{who}look_{n++:00}"); }
                for (int f = 0; f < 60; f++) yield return null; Shot(160, 0.9f, 4.4f, 26); yield return null; Shot(20, 0.9f, 4.4f, 26); yield return null; r.mood = Mood.Idle; for (int f = 0; f < 200; f++) yield return null; Shot(165, 0.9f, 4.4f, 26); yield return null; Shot(90, 0.9f, 4.4f, 26); yield return null; Shot(170, 1.52f, 2.0f, 16); yield return null; Shot(125, 1.52f, 2.0f, 16); yield return null; Destroy(r.gameObject);
            }
        }

        /// Chụp cận mặt tám người với từng nét mặt (-shots .../faces).
        IEnumerator Expressions(Action<string> snap)
        {
            watch = true; court = 2; tod = 1; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; yield return null; paused = true; foreach (var x in rigs) x.gameObject.SetActive(false); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false);
            var sets = new (Face, float)[][] { new[] { (Face.Smile, 0f) }, new[] { (Face.Smile, 1f) }, new[] { (Face.Grin, 1f), (Face.Up, 0.35f) }, new[] { (Face.Shout, 1f), (Face.Up, 1f) }, new[] { (Face.Shout, 1f), (Face.Focus, 1f) }, new[] { (Face.Focus, 0.6f), (Face.Smile, 0.3f) }, new[] { (Face.Worry, 1f), (Face.Frown, 1f) }, new[] { (Face.Blink, 1f), (Face.Smile, 0.6f) }, new[] { (Face.LookL, 1f) }, new[] { (Face.LookR, 1f), (Face.Smile, 0.7f) } };
            foreach (int who in new[] { 0, 1, 2, 3, 4, 5, 6, 7 })
            {
                var r = HumanRig.Create("look" + who, Wardrobe.Own(who, out int pf, out int pe), transform, pf, pe); r.pos = new Vector2(0, -5); r.mood = Mood.Idle; r.lookAt = new Vector3(0, 1.55f, 6); r.Teleport(); for (int f = 0; f < 60; f++) yield return null; r.enabled = false;
                for (int k = 0; k < sets.Length; k++) { HumanRig.Pose(r.smr, sets[k]); var at = r.b[HumanBuilder.Head].position + Vector3.up * 0.08f; cam.fieldOfView = 15; cam.transform.position = at + Quaternion.Euler(0, 168, 0) * new Vector3(0, 0.03f, -1.7f); cam.transform.LookAt(at); yield return null; HumanRig.Pose(r.smr, sets[k]); cam.transform.position = at + Quaternion.Euler(0, 168, 0) * new Vector3(0, 0.03f, -1.7f); cam.transform.LookAt(at); cam.fieldOfView = 15; snap($"f{who}_{k}"); }
                Destroy(r.gameObject);
            }
        }

        /// Chụp từng món trong cửa hàng trên một nam và một nữ, đúng khung ảnh người chơi thấy.
        IEnumerator Gears()
        {
            System.IO.Directory.CreateDirectory("Logs/gear"); screen = "shop"; string want = Environment.GetEnvironmentVariable("GEAR") ?? ""; int keep = youAre; var tex = new Texture2D(512, 744, TextureFormat.RGB24, false);
            foreach (int who in new[] { 4, 1 }) foreach (var it in Progress.Shop)
            {
                if (want != "" && !want.Contains(it.kind.ToString())) continue; youAre = who; for (int k = 0; k < prog.wear.Length; k++) prog.wear[k] = -1;
                TryOn(it); for (int f = 0; f < (it.kind == Wear.Move ? 70 : 8); f++) { FitPose(1 / 60f); fitRig.Tick(1 / 60f); } yield return null; fitCam.Render(); RenderTexture.active = fitting; tex.ReadPixels(new Rect(0, 0, 512, 744), 0, 0); RenderTexture.active = null; System.IO.File.WriteAllBytes($"Logs/gear/{(who == 1 ? "F" : "M")}_{(int)it.kind}_{it.id:00}.png", tex.EncodeToPNG());
            }
            youAre = keep; yield return null;
        }

        /// Kết thúc trận ngay để xem đội thua đi ra.
        IEnumerator Leave(Action<string> snap)
        {
            UnityEngine.Random.InitState(5); watch = true; court = 2; tod = 1; Time.captureDeltaTime = 1 / 60f; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; one = Environment.GetEnvironmentVariable("ONE") == "1"; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; sim.rules.score[0] = 10; sim.rules.score[1] = 5;
            float t = 0; while (sim.phase != Phase.MatchOver && t < 200) { yield return null; t += Time.deltaTime; }
            Debug.Log("[SHOT] #M leave winner " + sim.rules.Winner + " after " + t); int lose = (Environment.GetEnvironmentVariable("SIDE") == "win" ? sim.rules.Winner : 1 - sim.rules.Winner) * 2;
            for (int f = 0; f < 432; f++)
            {
                yield return null; if (f % 18 != 0) continue; bool close = f % 36 == 0; var p = one ? rigs[lose].pos : (rigs[lose].pos + rigs[lose + 1].pos) * 0.5f; var at = new Vector3(p.x, 0.8f, p.y);
                cam.fieldOfView = close ? 40 : fitFov; if (close) { cam.transform.position = at + (lose == sim.rules.Winner * 2 ? new Vector3(0.6f, 0.9f, -4.6f) : new Vector3(p.x > 0 ? 4.6f : -4.6f, 0.9f, 3.2f)); cam.transform.LookAt(at); } snap($"leave{(close ? 0 : 1)}_{f / 36:00}");
            }
        }

        /// Quay chính diện những cú với bóng sang bên trong trận thật và ghi độ nghiêng, độ lệch chân, tay có tới bóng không.
        IEnumerator Wide(Action<string> snap, float secs)
        {
            UnityEngine.Random.InitState(5); watch = true; court = 2; tod = 1; Time.captureDeltaTime = 1 / 60f; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false;
            var c = System.Globalization.CultureInfo.InvariantCulture; var sb = new System.Text.StringBuilder("t,i,shot,back,lx,ly,lz,left,pelx,peltilt,chtilt,headx,feetx,feetgap,palm,speed,fl,fr\n"); float t = 0; int who = -1, row = 0, n = 0; float side = 0; var since = new float[4]; for (int i = 0; i < 4; i++) since[i] = 9;
            while (t < secs && sim.phase != Phase.MatchOver)
            {
                yield return null; t += Time.deltaTime;
                for (int i = 0; i < 4; i++)
                {
                    var a = sim.agents[i]; var r = rigs[i]; r.Tick(0); since[i] = a.swinging ? 0 : since[i] + Time.deltaTime; if (since[i] > 0.45f || a.shot == Shot.Serve) continue; float left = a.swinging ? a.contactIn : -since[i]; var root = new Vector3(r.pos.x, 0, r.pos.y); var inv = Quaternion.Inverse(Quaternion.Euler(0, r.yaw, 0)); var lc = inv * (a.contactPos - root); Vector3 L(int k) => inv * (r.b[k].position - root);
                    Vector3 pu = inv * (r.b[0].rotation * Vector3.up), cu = inv * (r.b[HB.Chest].rotation * Vector3.up), fl = L(HB.FtL), fr = L(HB.FtR); float s = Mathf.Sign(lc.x);
                    foreach (var v in new[] { t, i, (int)a.shot, a.backhand ? 1 : 0, lc.x, lc.y, lc.z, left, L(0).x * s, Mathf.Atan2(pu.x, pu.y) * Mathf.Rad2Deg * s, Mathf.Atan2(cu.x, cu.y) * Mathf.Rad2Deg * s, L(HB.Head).x * s, (fl.x + fr.x) * 0.5f * s, fr.x - fl.x, (L(HB.HaR) - lc).magnitude, r.vel.magnitude, fl.x * s, fr.x * s }) sb.Append(v.ToString("0.000", c)).Append(','); sb.Length--; sb.Append('\n');
                    if (who < 0 && row < 10 && r.fem > 0.5f == (Environment.GetEnvironmentVariable("GIRL") == "1") && Mathf.Abs(lc.x) > 0.62f == row < 2 && left > 0.16f && left < 0.45f && (row % 2 == 0) == lc.x > 0) { who = i; n = 0; side = r.yaw; }
                }
                if (who < 0) continue; var p = rigs[who].pos;
                if (n % 3 == 0) { var at = new Vector3(p.x, 0.95f, p.y); cam.fieldOfView = 30; cam.transform.position = at + Quaternion.Euler(0, who < 2 ? 180 : 0, 0) * new Vector3(0, 0.5f, -4.4f); cam.transform.LookAt(at); snap($"wide{row:00}_{n / 3:00}"); }
                if (++n >= 36) { who = -1; row++; }
            }
            System.IO.File.WriteAllText("Logs/wide.csv", sb.ToString());
        }

        /// Quay cận cảnh một người trong trận thật (chỉ những đoạn đang chạy) và ghi dáng của cả bốn người.
        IEnumerator Film(Action<string> snap, float secs)
        {
            UnityEngine.Random.InitState(5); watch = true; court = 2; tod = 1; Time.captureDeltaTime = 1 / 60f; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false;
            var sb = new System.Text.StringBuilder("t,i,phase,swing,speed,lvx,lvz,yaw,stride,lx,lz,ly,rx,rz,ry,px,pz,py,roll,pitch,croll,cpitch,cyaw,hlx,hly,hlz,hrx,hry,hrz,wx,wy,lfx,lfz,rfx,rfz,kl,kr,ml,mr,fem\n"); float t = 0; int row = -1, n = 99, gap = 0; var c = System.Globalization.CultureInfo.InvariantCulture;
            while (t < secs && sim.phase != Phase.MatchOver)
            {
                yield return null; t += Time.deltaTime;
                for (int i = 0; i < 4; i++)
                {
                    var r = rigs[i]; r.Tick(0); var root = new Vector3(r.pos.x, 0, r.pos.y); var inv = Quaternion.Inverse(Quaternion.Euler(0, r.yaw, 0)); Vector3 L(int k) => inv * (r.b[k].position - root); var lv = inv * new Vector3(r.vel.x, 0, r.vel.y);
                    Vector3 l = L(HB.FtL), rr = L(HB.FtR), p = L(0), ch = inv * (r.b[HB.Chest].rotation * Vector3.up), pu = inv * (r.b[0].rotation * Vector3.up), cf = inv * (r.b[HB.Chest].rotation * Vector3.forward), hl = L(HB.HaL), hr = L(HB.HaR), wl = r.b[HB.FtL].position, wr = r.b[HB.FtR].position;
                    float Knee(int k) => Vector3.Angle(r.b[k].position - r.b[k + 1].position, r.b[k + 2].position - r.b[k + 1].position); float D(float x, float y) => Mathf.Atan2(x, y) * Mathf.Rad2Deg;
                    foreach (var v in new[] { t, i, (int)sim.phase, sim.agents[i].swinging ? 1 : 0, r.vel.magnitude, lv.x, lv.z, r.yaw, r.stride, l.x, l.z, l.y, rr.x, rr.z, rr.y, p.x, p.z, p.y, D(pu.x, pu.y), D(pu.z, pu.y), D(ch.x, ch.y), D(ch.z, ch.y), D(cf.x, cf.z), hl.x, hl.y, hl.z, hr.x, hr.y, hr.z, r.pos.x, r.pos.y, wl.x, wl.z, wr.x, wr.z, Knee(HB.ThL), Knee(HB.ThR), r.Lifted(0) ? 1 : 0, r.Lifted(1) ? 1 : 0, r.fem }) sb.Append(v.ToString("0.0000", c)).Append(','); sb.Length--; sb.Append('\n');
                }
                var a = rigs[0]; gap++; if (n >= 48 && gap > 90 && row < 9 && a.vel.magnitude > 1.2f) { row++; n = 0; }
                if (n < 48) { if (n % 4 == 0) { var at = new Vector3(a.pos.x, 0.9f, a.pos.y); cam.fieldOfView = 30; cam.transform.position = at + Quaternion.Euler(0, row % 2 == 0 ? 25 : -60, 0) * new Vector3(0, 1.3f, -4.6f); cam.transform.LookAt(at); snap($"film{row:00}_{n / 4:00}"); } n++; gap = 0; }
            }
            System.IO.File.WriteAllText("Logs/film.csv", sb.ToString());
        }

        /// Quay cảnh trong trận thật: người bị đập (hit = Smash) hoặc người đuổi bóng lốp (hit = Lob), từ lúc đối thủ sắp đánh.
        IEnumerator Scene(Action<string> snap, Shot hit, int rows, bool dead = false)
        {
            UnityEngine.Random.InitState(5); watch = true; court = 2; tod = 1; Time.captureDeltaTime = 1 / 60f; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; string tag = dead ? "beaten" : hit == Shot.Lob ? "lobbed" : "smashed"; int gap = hit == Shot.Lob ? 16 : 7, long_ = gap * 12;
            for (int row = 0, seed = 5; row < rows && seed < 40; seed++)
            {
                NewMatch(dead, seed); Go("play"); hud.canvas.enabled = false; float t = 0; int who = -1, n = 0;
                while (row < rows && t < 100 && sim.phase != Phase.MatchOver)
                {
                    yield return null; t += Time.deltaTime;
                    if (who < 0) { foreach (var a in sim.agents) if (a.swinging && a.shot == hit && a.contactIn < 0.10f && a.team == row % 2 && sim.phase == Phase.Rally && sim.rules.hitCount > 2) who = -2 - a.team; if (who == -1) continue; n = 0; }
                    if (who < -1) { n++; if (sim.rules.lastTeam != -2 - who || sim.responder < 0 || dead && !sim.beaten) { if (n > 20) who = -1; continue; } who = sim.responder; if (dead) for (int k = 0; k < 4; k++) if (stabIn[k] > 0) who = k; n = 0; }
                    var p = rigs[who].pos; if (n % gap == 0) { var at = new Vector3(p.x, 0.85f, p.y); cam.fieldOfView = 36; cam.transform.position = at + Quaternion.Euler(0, who < 2 ? 40 : 145, 0) * new Vector3(0, 1.1f, -5.2f); cam.transform.LookAt(at); snap($"{tag}{row:00}_{n / gap:00}"); }
                    if (++n >= long_) { who = -1; row++; }
                }
            }
        }

        IEnumerator Motion(Action<string> snap)
        {
            if (Environment.GetEnvironmentVariable("MOTION") == "smashed") { yield return Scene(snap, Shot.Smash, 8); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "beaten") { yield return Scene(snap, Shot.Smash, 6, true); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "lobbed") { yield return Scene(snap, Shot.Lob, 6); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "film") { yield return Film(snap, 60); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "gear") { yield return Gears(); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "nine") { yield return Nine(snap); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "look") { yield return Looks(snap); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "leave") { yield return Leave(snap); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "wide") { yield return Wide(snap, 60); yield break; }
            if (Environment.GetEnvironmentVariable("MOTION") == "trace") { yield return Trace(150); yield break; }
            foreach (var g in (Environment.GetEnvironmentVariable("GIRL") ?? "0,1").Split(',')) yield return Acts(snap, g == "1");
        }

        /// Cả chín người: mặt thẳng, mặt nghiêng, cả người, và mặt cười.
        IEnumerator Nine(Action<string> snap)
        {
            watch = true; court = 0; tod = 0; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; yield return null; paused = true; foreach (var x in rigs) x.gameObject.SetActive(false); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false); for (int f = 0; f < 10; f++) yield return null;
            for (int who = 0; who <= GameConfig.Roster.Length; who++)
            {
                var l = Wardrobe.Own(who, out int pf, out int pe); var r = HumanRig.Create("nine" + who, l, transform, pf, pe); r.show = true; r.pos = new Vector2(0, -5); r.yaw = 180; r.mood = Mood.Idle; r.lookAt = new Vector3(0, 1.5f, -14); r.Teleport(); for (int f = 0; f < 30; f++) { r.Tick(1 / 60f); } yield return null;
                float y = 1.60f * l.height; void Shot(string n, float yaw, float h, float dist, float fov) { var at = new Vector3(r.pos.x, h, r.pos.y); cam.fieldOfView = fov; cam.transform.position = at + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0.05f, -dist); cam.transform.LookAt(at); snap(n + who); }
                Shot("a", 6, y, 2.2f, 15); yield return null; Shot("b", 42, y, 2.2f, 15); yield return null; Shot("c", 12, 0.95f * l.height, 5f, 27); yield return null; HumanRig.Portrait(r.smr, who); Shot("d", -10, y, 2.2f, 15); yield return null; Destroy(r.gameObject);
            }
        }

        /// Một người làm lần lượt mọi động tác; tên hình bắt đầu bằng M (nam) hoặc F (nữ).
        IEnumerator Acts(Action<string> snap, bool girl)
        {
            watch = true; court = 2; tod = 1; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; yield return null; paused = true;
            cam.enabled = false; int me = Mathf.Max(0, Array.FindIndex(rigs, x => x.fem > 0.5f == girl)); for (int i = 0; i < 4; i++) rigs[i].gameObject.SetActive(i == me); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false);
            void Dump(string f, float[] d) { var b = new byte[d.Length * 4]; Buffer.BlockCopy(d, 0, b, 0, b.Length); System.IO.File.WriteAllBytes("Logs/" + f, b); }
            if (Environment.GetEnvironmentVariable("MOTION") == "sound") { var tune = new float[Music.Length * 2]; foreach (var _ in Music.Render(tune)) { } Dump("music.raw", tune); for (int s = 0; s < 2; s++) { var band = new float[Bands.Length(s) * 2]; foreach (var _ in Bands.Render(s, band)) { } Dump("band" + s + ".raw", band); } foreach (bool up in new[] { false, true }) { var v = new float[(int)((up ? 1.9f : 1.25f) * 22050)]; foreach (var _ in Sfx.Crowd(v, 22050, up)) { } Dump(up ? "roar.raw" : "ooh.raw", v); } Dump("clap.raw", Sfx.Applause(7, 1.7f)); Dump("ovation.raw", Sfx.Applause(16, 3.6f)); yield break; }
            var r = rigs[me]; int id = 0; string only = Environment.GetEnvironmentVariable("MOTION");
            IEnumerator Play(string name, float secs, int every, float camYaw, Func<float, Vector2> vel, Action<float> each, float skip = 0)
            {
                if (!string.IsNullOrEmpty(only) && Array.IndexOf(only.Split(','), name) < 0) { id++; yield break; }
                if (float.TryParse(Environment.GetEnvironmentVariable("CAMYAW"), out float turnCam)) camYaw = turnCam;
                r.pos = new Vector2(0, -5); r.vel = Vector2.zero; r.yaw = 0; r.mood = Mood.Ready; r.stride = r.arms = 0; r.holdBall = false; r.inHand = null; r.carry = 0; r.CancelSwing(); r.lookAt = new Vector3(0, 1, 6); r.Diving = r.Volley = false; r.Teleport(); for (int f = 0; f < 50; f++) r.Tick(1 / 60f);
                int n = 0, steps = 0, frames = Mathf.RoundToInt(secs * 60); float skid = 0, pop = 0, gap = 0; int[] j = { HB.ThL, HB.ShL, HB.ThR, HB.ShR, HB.UaL, HB.FaL, HB.UaR, HB.FaR, HB.Chest }; var last = new Quaternion[j.Length]; var foot = new Vector3[2]; var down = new bool[2]; int popAt = 0; float popT = 0;
                for (int f = 0; f < frames; f++)
                {
                    float t = f / 60f; r.vel = vel(t); r.pos += r.vel / 60f; each?.Invoke(t); yield return null; r.Tick(0);
                    for (int k = 0; k < j.Length; k++) { float w = Quaternion.Angle(last[k], r.b[j[k]].rotation) * 60; if (f > 1 && w > pop) { pop = w; popAt = j[k]; popT = t; } if (f > 1 && w > 3000) Debug.Log($"[SHOT] #M   FLIP {name} b{j[k]} t={t:0.000} {w:0} hand {r.transform.InverseTransformPoint(r.b[j[k] >= HB.UaR ? HB.HaR : HB.HaL].position) - r.transform.InverseTransformPoint(r.b[j[k] >= HB.UaR ? HB.UaR : HB.UaL].position)}"); last[k] = r.b[j[k]].rotation; }
                    for (int k = 0; k < 2; k++) { var b = r.b[k == 0 ? HB.FtL : HB.FtR]; var ball = b.position + b.rotation * new Vector3(0, -0.085f, 0.12f) * r.transform.localScale.x; bool on = ball.y < 0.012f; if (on && down[k]) { float m = new Vector2(ball.x - foot[k].x, ball.z - foot[k].z).magnitude * 60; if (f > 5) skid = Mathf.Max(skid, m); } if (on && !down[k] && f > 5) steps++; down[k] = on; foot[k] = ball; gap = Mathf.Max(gap, -ball.y); }
                    if (t < skip || (f % every) != 0) continue;
                    var at = new Vector3(r.pos.x, 0.98f, r.pos.y); cam.fieldOfView = 30; cam.transform.position = at + Quaternion.Euler(0, camYaw, 0) * new Vector3(0, 0.25f, name == "smash" || name == "cheer1" ? -6.2f : name.StartsWith("dive") ? -7.5f : -4.4f); cam.transform.LookAt(at); snap($"{(girl ? "F" : "M")}_{name}_{n++:00}");
                }
                Debug.Log($"[SHOT] #M {(girl ? "F" : "M")} {name}: steps/s {steps / secs:0.0} skid {skid:0.00} m/s, sink {gap * 100:0.0} cm, pop {pop:0} deg/s @{popAt} t={popT:0.00}"); id++;
            }
            float Ramp(float t, float v) => Mathf.Min(v, t * 14);
            void Run(float s) { r.stride = Mathf.MoveTowards(r.stride, s, 0.1f); r.arms = Mathf.MoveTowards(r.arms, 1, 0.08f); }
            yield return Play("run", 1.5f, 3, -90, t => new Vector2(0, Ramp(t, 4.6f)), t => Run(1), 0.9f);
            yield return Play("walk", 2.2f, 5, -90, t => new Vector2(0, Ramp(t, 1.5f)), t => Run(0.6f), 1.2f);
            yield return Play("side", 1.6f, 4, 180, t => new Vector2(Ramp(t, 2.6f), 0), null, 0.8f);
            yield return Play("back", 1.6f, 4, -90, t => new Vector2(0, -Ramp(t, 2.6f)), null, 0.8f);
            yield return Play("stop", 1.5f, 5, -90, t => new Vector2(0, t < 0.7f ? Ramp(t, 4.5f) : Mathf.Max(0, 4.5f - (t - 0.7f) * 22)), t => { if (t < 0.6f) Run(1); else { r.stride = Mathf.MoveTowards(r.stride, 0, 0.1f); r.arms = Mathf.MoveTowards(r.arms, 0, 0.12f); } }, 0.5f);
            yield return Play("carry", 2.6f, 9, -115, t => new Vector2(0, t < 1.1f ? Ramp(t, 3.2f) : Mathf.Max(0, 3.2f - (t - 1.1f) * 11)), t =>
            {
                float a = t < 1.2f ? 1 : 0; r.stride = Mathf.MoveTowards(r.stride, a, 0.1f); r.arms = Mathf.MoveTowards(r.arms, a, a > 0 ? 0.08f : 0.13f); r.serve = ServeStyle.Drive; r.ritual = 3; r.dribble = -1;
                r.holdBall = true; r.carry = Mathf.MoveTowards(r.carry, t < 1.9f ? 1 : 0, 3.2f / 60); r.inHand = ball; r.lookAt = Vector3.Lerp(ball.position, new Vector3(0, 1.3f, 6), Mathf.Max(r.carry, 0.35f));
            }, 0.4f); r.inHand = null; r.holdBall = false; r.carry = 0; ball.position = Vector3.up * -5;
            IEnumerator Hit(string n, Shot s, bool bh, Vector3 c, float lead, float step, float yawCam)
            {
                bool begun = false, done = false; const float T0 = 0.15f;
                bool dv = n.StartsWith("dive"); return Play(n, T0 + lead + (dv ? 1.5f : 0.75f), dv ? 4 : 5, yawCam, t => t > T0 && t < T0 + lead ? new Vector2(0, step) : dv && t >= T0 + lead ? new Vector2(c.x, c.z).normalized * 1.9f * Mathf.Exp(-6 * (t - T0 - lead)) : Vector2.zero, t =>
                {
                    var at = c + new Vector3(0, 0, -5 + step * lead); r.lookAt = t < T0 + lead ? Vector3.Lerp(new Vector3(0, 1.6f, 6), at, t / (T0 + lead)) : new Vector3(0, 1.2f, 4);
                    if (!begun && t >= T0) { begun = true; r.Volley = n == "volley"; r.Diving = n.StartsWith("dive"); r.BeginSwing(s, bh, at, lead); } else if (begun && !done && t < T0 + lead) r.UpdateContact(at, T0 + lead - t); if (!done && t >= T0 + lead) { done = true; r.Struck(at); }
                });
            }
            foreach (ServeStyle st in Enum.GetValues(typeof(ServeStyle)))
            {   // giao bóng: ghi đường đi của đầu vợt để soi chỗ giật
                float lead = st == ServeStyle.Drop ? 0.86f : st == ServeStyle.Lob ? 0.82f : st == ServeStyle.Power ? 0.78f : 0.70f; var c = st == ServeStyle.Drop ? new Vector3(0.38f, 0.50f, 0.52f) : st == ServeStyle.Lob ? new Vector3(0.30f, 0.66f, 0.58f) : st == ServeStyle.Power ? new Vector3(0.32f, 0.72f, 0.66f) : new Vector3(0.42f, 0.78f, 0.58f);
                bool begun = false, done = false; var at = c + new Vector3(0, 0, -5); const float T0 = 0.6f; Vector3 p1 = default, v1 = default; float acc = 0, accT = 0, top = 0, miss = 0; int k = 0; Vector3 from = default;
                yield return Play("serve" + st, T0 + lead + 1.0f, 3, st == ServeStyle.Lob ? -60 : -75, t => Vector2.zero, t =>
                {
                    var tip = r.transform.InverseTransformPoint(r.b[HB.HaR].position - r.b[HB.HaR].up * 0.30f); var v = (tip - p1) * 60; if (k > 3 && t > T0) { float a = (v - v1).magnitude * 60; if (a > acc) { acc = a; accT = t - T0 - lead; } top = Mathf.Max(top, v.magnitude); } p1 = tip; v1 = v; k++;
                    r.serve = st; r.ritual = 3; r.holdBall = t < T0 + lead; r.carry = 0;
                    if (!begun) { r.inHand = ball; from = r.Palm; } else if (t < T0 + lead) { float u = (t - T0) / lead; r.inHand = u < 0.5f ? ball : null; if (u < 0.5f) from = r.Palm; else { float w = (u - 0.5f) * 2; ball.position = Vector3.Lerp(from, at, w) + Vector3.up * (0.32f * w * (1 - w)); } } else ball.position += new Vector3(0, 0.03f, 0.2f);
                    r.lookAt = ball.position; if (!begun && t >= T0) { begun = true; r.BeginSwing(Shot.Serve, false, at, lead); } else if (begun && !done && t < T0 + lead) r.UpdateContact(at, T0 + lead - t); if (!done && t >= T0 + lead) { done = true; miss = (r.b[HB.HaR].position - r.b[HB.HaR].up * 0.30f - at).magnitude; r.Struck(at); r.inHand = null; }
                }, 0.5f); Debug.Log($"[SHOT] #M   serve {st}: tip top {top:0.0} m/s, max accel {acc:0} m/s2 at {accT:0.00}, off ball {miss * 100:0} cm");
            }
            r.holdBall = false; r.inHand = null; ball.position = Vector3.up * -5;
            yield return Hit("fore", Shot.Drive, false, new Vector3(0.62f, 0.85f, 0.42f), 0.42f, 0.7f, 205);
            yield return Hit("bhand", Shot.Drive, true, new Vector3(-0.58f, 0.85f, 0.42f), 0.42f, 0.7f, 155);
            yield return Hit("dink", Shot.Soft, false, new Vector3(0.45f, 0.40f, 0.60f), 0.40f, 0.4f, 215);
            yield return Hit("volley", Shot.Drive, true, new Vector3(-0.30f, 1.20f, 0.55f), 0.24f, 0, 155);
            yield return Hit("lob", Shot.Lob, false, new Vector3(0.55f, 0.55f, 0.45f), 0.42f, 0.4f, 215);
            yield return Hit("smash", Shot.Smash, false, new Vector3(0.28f, 2.25f, 0.40f), 0.42f, 0.5f, 230);
            yield return Hit("dive", Shot.Drive, false, new Vector3(1.45f, 0.45f, 0.75f), 0.40f, 0.6f, 25);
            yield return Hit("diveF", Shot.Soft, false, new Vector3(0.35f, 0.35f, 1.5f), 0.40f, 1.2f, -90);
            yield return Hit("diveL", Shot.Drive, true, new Vector3(-1.35f, 0.5f, 0.6f), 0.40f, 0.6f, -20);
            for (int g = 0; g < HumanRig.CheerCount; g++) { int k = g; yield return Play("cheer" + k, 2.7f, 18, 165, t => Vector2.zero, t => { r.mood = Mood.Happy; r.gesture = HumanRig.Cheers + k; }); }
            foreach (var (m, g) in new[] { (Mood.Happy, 0), (Mood.Happy, 1), (Mood.Happy, 2), (Mood.Sad, 0), (Mood.Sad, 1), (Mood.Idle, 0), (Mood.Idle, 1), (Mood.Idle, 2) }) yield return Play($"{m}{g}", 1.8f, 9, 160, t => Vector2.zero, t => { r.mood = m; r.gesture = g; });
            bool hop = false; yield return Play("split", 0.7f, 3, 160, t => Vector2.zero, t => { r.gesture = 0; if (!hop && t > 0.05f) { hop = true; r.SplitStep(); } });
        }
    }
}
#endif
