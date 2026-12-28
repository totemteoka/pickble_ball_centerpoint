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

        IEnumerator Motion(Action<string> snap)
        {
            if (Environment.GetEnvironmentVariable("MOTION") == "trace") { yield return Trace(150); yield break; }
            watch = true; court = 2; tod = 1; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; yield return null; paused = true;
            for (int i = 1; i < 4; i++) rigs[i].gameObject.SetActive(false); youRing.gameObject.SetActive(false); ring.gameObject.SetActive(false); aimRing.gameObject.SetActive(false);
            void Dump(string f, float[] d) { var b = new byte[d.Length * 4]; Buffer.BlockCopy(d, 0, b, 0, b.Length); System.IO.File.WriteAllBytes("Logs/" + f, b); }
            var tune = new float[Music.Length * 2]; var sw = System.Diagnostics.Stopwatch.StartNew(); foreach (var _ in Music.Render(tune)) { } Debug.Log($"[SHOT] #M music {sw.ElapsedMilliseconds} ms"); Dump("music.raw", tune); Dump("clap.raw", Sfx.Applause(7, 1.7f)); Dump("ovation.raw", Sfx.Applause(16, 3.6f));
            var r = rigs[0]; int id = 0; string only = Environment.GetEnvironmentVariable("MOTION");
            IEnumerator Play(string name, float secs, int every, float camYaw, Func<float, Vector2> vel, Action<float> each, float skip = 0)
            {
                if (!string.IsNullOrEmpty(only) && Array.IndexOf(only.Split(','), name) < 0) { id++; yield break; }
                r.pos = new Vector2(0, -5); r.vel = Vector2.zero; r.yaw = 0; r.mood = Mood.Ready; r.stride = r.arms = 0; r.holdBall = false; r.inHand = null; r.carry = 0; r.CancelSwing(); r.lookAt = new Vector3(0, 1, 6); r.Teleport(); for (int f = 0; f < 50; f++) yield return null;
                int n = 0, steps = 0, frames = Mathf.RoundToInt(secs * 60); float skid = 0, pop = 0, gap = 0; int[] j = { HB.ThL, HB.ShL, HB.ThR, HB.ShR, HB.UaL, HB.FaL, HB.UaR, HB.FaR, HB.Chest }; var last = new Quaternion[j.Length]; var foot = new Vector3[2]; var down = new bool[2]; int popAt = 0; float popT = 0;
                for (int f = 0; f < frames; f++)
                {
                    float t = f / 60f; r.vel = vel(t); r.pos += r.vel / 60f; each?.Invoke(t); yield return null; r.Tick(0);
                    for (int k = 0; k < j.Length; k++) { float w = Quaternion.Angle(last[k], r.b[j[k]].rotation) * 60; if (f > 1 && w > pop) { pop = w; popAt = j[k]; popT = t; } if (f > 1 && w > 3000) Debug.Log($"[SHOT] #M   FLIP {name} b{j[k]} t={t:0.000} {w:0} hand {r.transform.InverseTransformPoint(r.b[j[k] >= HB.UaR ? HB.HaR : HB.HaL].position) - r.transform.InverseTransformPoint(r.b[j[k] >= HB.UaR ? HB.UaR : HB.UaL].position)}"); last[k] = r.b[j[k]].rotation; }
                    for (int k = 0; k < 2; k++) { var b = r.b[k == 0 ? HB.FtL : HB.FtR]; var ball = b.position + b.rotation * new Vector3(0, -0.085f, 0.12f); bool on = ball.y < 0.012f; if (on && down[k]) { float m = new Vector2(ball.x - foot[k].x, ball.z - foot[k].z).magnitude * 60; if (f > 5) skid = Mathf.Max(skid, m); } if (on && !down[k] && f > 5) steps++; down[k] = on; foot[k] = ball; gap = Mathf.Max(gap, -ball.y); }
                    if (t < skip || (f % every) != 0) continue;
                    var at = new Vector3(r.pos.x, 0.98f, r.pos.y); cam.fieldOfView = 30; cam.transform.position = at + Quaternion.Euler(0, camYaw, 0) * new Vector3(0, 0.25f, name == "smash" ? -6.2f : -4.4f); cam.transform.LookAt(at); snap($"{id:00}{name}_{n++:00}");
                }
                Debug.Log($"[SHOT] #M {name}: steps/s {steps / secs:0.0} skid {skid:0.00} m/s, sink {gap * 100:0.0} cm, pop {pop:0} deg/s @{popAt} t={popT:0.00}"); id++;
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
                float a = t < 1.2f ? 1 : 0; r.stride = Mathf.MoveTowards(r.stride, a, 0.1f); r.arms = Mathf.MoveTowards(r.arms, a, a > 0 ? 0.08f : 0.13f); r.serve = ServeStyle.Classic; r.ritual = 3; r.dribble = -1;
                r.holdBall = true; r.carry = Mathf.MoveTowards(r.carry, t < 1.9f ? 1 : 0, 3.2f / 60); r.inHand = ball; r.lookAt = Vector3.Lerp(ball.position, new Vector3(0, 1.3f, 6), Mathf.Max(r.carry, 0.35f));
            }, 0.4f); r.inHand = null; r.holdBall = false; r.carry = 0; ball.position = Vector3.up * -5;
            IEnumerator Hit(string n, Shot s, bool bh, Vector3 c, float lead, float step, float yawCam)
            {
                bool begun = false, done = false; const float T0 = 0.15f;
                return Play(n, T0 + lead + 0.75f, 5, yawCam, t => t > T0 && t < T0 + lead ? new Vector2(0, step) : Vector2.zero, t =>
                {
                    var at = c + new Vector3(0, 0, -5 + step * lead); r.lookAt = t < T0 + lead ? Vector3.Lerp(new Vector3(0, 1.6f, 6), at, t / (T0 + lead)) : new Vector3(0, 1.2f, 4);
                    if (!begun && t >= T0) { begun = true; r.BeginSwing(s, bh, at, lead); } else if (begun && !done && t < T0 + lead) r.UpdateContact(at, T0 + lead - t); if (!done && t >= T0 + lead) { done = true; r.Struck(at); }
                });
            }
            yield return Hit("fore", Shot.Drive, false, new Vector3(0.62f, 0.85f, 0.42f), 0.42f, 0.7f, 205);
            yield return Hit("back", Shot.Drive, true, new Vector3(-0.58f, 0.85f, 0.42f), 0.42f, 0.7f, 155);
            yield return Hit("dink", Shot.Soft, false, new Vector3(0.45f, 0.40f, 0.60f), 0.40f, 0.4f, 215);
            yield return Hit("volley", Shot.Drive, true, new Vector3(-0.30f, 1.20f, 0.55f), 0.24f, 0, 155);
            yield return Hit("lob", Shot.Lob, false, new Vector3(0.55f, 0.55f, 0.45f), 0.42f, 0.4f, 215);
            yield return Hit("smash", Shot.Smash, false, new Vector3(0.28f, 2.25f, 0.40f), 0.42f, 0.5f, 230);
            foreach (var (m, g) in new[] { (Mood.Happy, 0), (Mood.Happy, 1), (Mood.Happy, 2), (Mood.Sad, 0), (Mood.Sad, 1), (Mood.Idle, 0) }) yield return Play($"{m}{g}", 1.8f, 9, 160, t => Vector2.zero, t => { r.mood = m; r.gesture = g; });
            bool hop = false; yield return Play("split", 0.7f, 3, 160, t => Vector2.zero, t => { r.gesture = 0; if (!hop && t > 0.05f) { hop = true; r.SplitStep(); } });
        }
    }
}
#endif
