using System;
using UnityEngine;

namespace Pickle.View
{
    /// Âm thanh tổng hợp lúc chạy, không cần file.
    public class Sfx : MonoBehaviour
    {
        AudioSource src, waves, crowd; AudioClip chime, pop, soft, smash, bounce, net, clap, ovation, tick, whistle;
        const int SR = 44100; static System.Random r = new System.Random(3);
        static float N => (float)r.NextDouble() * 2 - 1;

        static AudioClip Make(string n, float len, Func<float, float> f)
        { var d = new float[(int)(len * SR)]; for (int i = 0; i < d.Length; i++) d[i] = Mathf.Clamp(f(i / (float)SR), -1, 1); var c = AudioClip.Create(n, d.Length, 1, SR, false); c.SetData(d, 0); return c; }

        public static Sfx Create()
        {
            var s = new GameObject("Sfx").AddComponent<Sfx>(); s.src = s.gameObject.AddComponent<AudioSource>(); s.src.spatialBlend = 0;
            float S(float t, float hz) => Mathf.Sin(t * hz * 6.28318f);
            s.pop = Make("pop", 0.14f, t => (S(t, 1130) * 0.6f + S(t, 1790) * 0.25f + S(t, 640) * 0.3f + N * 0.25f * Mathf.Exp(-t * 420)) * Mathf.Exp(-t * 52));
            s.soft = Make("soft", 0.12f, t => (S(t, 860) * 0.5f + S(t, 1320) * 0.15f) * Mathf.Exp(-t * 60) * 0.7f);
            s.smash = Make("smash", 0.38f, t => (S(t, 1050) * 0.55f + S(t, 2300) * 0.25f + N * 0.9f * Mathf.Exp(-t * 150)) * Mathf.Exp(-t * 38) + S(t, 150 - t * 180) * 0.75f * Mathf.Exp(-t * 13));
            s.bounce = Make("bounce", 0.10f, t => (S(t, 520 - t * 1500) * 0.7f + N * 0.12f * Mathf.Exp(-t * 300)) * Mathf.Exp(-t * 62) * 0.6f);
            s.net = Make("net", 0.25f, t => N * Mathf.Exp(-t * 20) * 0.22f + S(t, 130) * Mathf.Exp(-t * 26) * 0.4f);
            s.tick = Make("tick", 0.05f, t => S(t, 1500) * Mathf.Exp(-t * 110) * 0.4f);
            s.whistle = Make("whistle", 0.42f, t => S(t, 2650 + S(t, 32) * 60) * 0.22f * Mathf.Clamp01(t * 40) * Mathf.Clamp01((0.42f - t) * 14));
            s.clap = Stereo("clap", Applause(7, 1.7f), SR); s.ovation = Stereo("ovation", Applause(16, 3.6f), SR);
            s.chime = Make("chime", 1.1f, t =>
            {   // ba nốt chuông gỗ đi lên
                float v = 0; for (int n = 0; n < 3; n++) { float u = t - n * 0.09f, hz = n == 0 ? 783.99f : n == 1 ? 1046.5f : 1318.5f; if (u > 0) v += Mathf.Clamp01(u * 250) * (S(u, hz) * Mathf.Exp(-u * 6) + 0.22f * S(u, hz * 2) * Mathf.Exp(-u * 11) + 0.08f * S(u, hz * 3.93f) * Mathf.Exp(-u * 26)); }
                return v * 0.26f * Mathf.Clamp01((1.1f - t) / 0.15f);
            });
            s.crowd = s.gameObject.AddComponent<AudioSource>(); s.crowd.spatialBlend = 0;
            float l1 = 0, l2 = 0; const float L = 9f; var w = new float[(int)(L * SR)]; for (int i = 0; i < w.Length; i++) { float t = i / (float)SR; l1 = Mathf.Lerp(l1, N, 0.10f); l2 = Mathf.Lerp(l2, l1, 0.25f); w[i] = l2 * (0.45f + 0.55f * Mathf.Pow(0.5f - 0.5f * Mathf.Cos(t / L * 6.28318f * 2), 1.6f)) * 0.9f; }
            int x = SR / 2; for (int i = 0; i < x; i++) w[i] = Mathf.Lerp(w[w.Length - x + i], w[i], i / (float)x);
            var wc = AudioClip.Create("waves", w.Length - x, 1, SR, false); var ww = new float[w.Length - x]; Array.Copy(w, ww, ww.Length); wc.SetData(ww, 0);
            s.waves = s.gameObject.AddComponent<AudioSource>(); s.waves.clip = wc; s.waves.loop = true; s.waves.volume = 0.10f; s.waves.Play();
            s.StartCoroutine(s.Compose()); s.StartCoroutine(s.Voices()); return s;
        }
        /// Vỗ tay thật là từng tiếng "bốp" rất ngắn của từng người, không phải tiếng xì liên tục: ít người, mỗi người một chất tay, một chỗ ngồi trái phải.
        public static float[] Applause(int people, float len)
        {
            var q = new System.Random(11); float U() => (float)q.NextDouble(); int n = (int)(len * SR); var o = new float[n * 2];
            for (int p = 0; p < people; p++)
            {
                // tiếng của đôi bàn tay này: hõm tay cộng hưởng 700-1500 Hz, tắt trong khoảng 12 ms, kèm tiếng chạm da rất ngắn
                const int M = 1500; var hand = new float[M]; float f = 700 + 800 * U(), f2 = f * (1.7f + 0.5f * U()), dec = 230 + 130 * U(), lp = 0;
                for (int i = 0; i < M; i++) { float t = i / (float)SR; lp += (U() * 2 - 1 - lp) * 0.30f; hand[i] = Mathf.Min(1, i / 22f) * (Mathf.Sin(6.28318f * f * t) * Mathf.Exp(-t * dec) + 0.35f * Mathf.Sin(6.28318f * f2 * t) * Mathf.Exp(-t * dec * 1.6f) + 1.1f * lp * Mathf.Exp(-t * 420)); }
                float pan = 0.15f + 0.7f * U(), g = 0.35f + 0.65f * U(), T = 0.21f + 0.10f * U(), end = len * (0.42f + 0.30f * U()); int late = q.Next(0, 500);
                for (float t = 0.01f + 0.30f * U(); t < end; t += T * (0.90f + 0.20f * U()))
                {
                    int s = (int)(t * SR) + late; float v = g * (0.65f + 0.35f * U()) * Mathf.Clamp01((end - t) / (len * 0.25f) + 0.25f);
                    for (int i = 0; i < M && s + i < n; i++) { o[(s + i) * 2] += hand[i] * v * (1 - pan); o[(s + i) * 2 + 1] += hand[i] * v * pan; }
                }
            }
            // vang của khoảng sân: vài lần dội thưa, tối dần, hai bên khác nhau
            var dry = (float[])o.Clone(); int[] dl = { 1423, 2311, 3467, 4909 }, dr = { 1613, 2141, 3761, 5233 }; for (int j = 0; j < 4; j++) { float g = 0.20f * Mathf.Pow(0.68f, j), l = 0, r2 = 0; for (int i = 0; i < n; i++) { if (i >= dl[j]) { l += (dry[(i - dl[j]) * 2 + 1] - l) * 0.25f; o[i * 2] += l * g; } if (i >= dr[j]) { r2 += (dry[(i - dr[j]) * 2] - r2) * 0.25f; o[i * 2 + 1] += r2 * g; } } }
            float top = 0.001f; foreach (var v in o) top = Mathf.Max(top, Mathf.Abs(v)); for (int i = 0; i < o.Length; i++) o[i] *= 0.55f / top * Mathf.Clamp01((o.Length - i) / 8000f);
            return o;
        }
        static AudioClip Stereo(string n, float[] d, int sr) { var c = AudioClip.Create(n, d.Length / 2, 2, sr, false); c.SetData(d, 0); return c; }
        AudioSource music;
        /// Soạn nhạc dần trong vài giây đầu để không làm chậm lúc vào game, xong thì vang lên từ từ.
        System.Collections.IEnumerator Compose()
        {
            yield return null; yield return null; var d = new float[Music.Length * 2]; var w = System.Diagnostics.Stopwatch.StartNew();
            foreach (var _ in Music.Render(d)) if (w.ElapsedMilliseconds > 3) { yield return null; w.Restart(); }
            music = gameObject.AddComponent<AudioSource>(); music.spatialBlend = 0; music.clip = Stereo("music", d, Music.SR); music.loop = true; music.volume = 0; music.Play();
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 2.5f) { if (festive >= 0) yield break; music.volume = MusicLevel * t; yield return null; } music.volume = MusicLevel;
        }
        const float MusicLevel = 0.7f, TuneLevel = 0.42f; AudioSource tune, grill; readonly AudioClip[] song = new AudioClip[2]; AudioClip boom, sizzle; int festive = -1, playing = -1; float cheer;
        /// Phách của bản nhạc hoạt động đang vang, âm là không có.
        public float BandBeat => tune && tune.isPlaying && playing >= 0 ? tune.time * Bands.Tempo(playing) / 60 : -1;
        /// Âm thanh cho hoạt động của câu lạc bộ (số như Club.Funs, -1 là hết): đêm nhạc có ban nhạc, tiệc nướng có tiếng xèo xèo, pháo hoa thì giữ nhạc nền thật khẽ.
        public void Festive(int fun)
        {
            if (fun >= 0 && (cheer -= Time.unscaledDeltaTime) < 0) { cheer = UnityEngine.Random.Range(7f, 12f); if (fun != 1) Clap(fun == 4 ? 0.35f : 0.18f); } if (fun == festive) return; festive = fun; cheer = 9;
            if (fun == 1) { if (!grill) { grill = gameObject.AddComponent<AudioSource>(); grill.loop = true; grill.volume = 0.20f; grill.clip = sizzle = Sizzle(); } grill.Play(); } else if (grill) grill.Stop();
            StopCoroutine(nameof(Swap)); StartCoroutine(nameof(Swap));
        }
        System.Collections.IEnumerator Swap()
        {
            int want = festive < 0 || festive == 5 ? -1 : festive == 4 ? 0 : 1; if (!tune) { tune = gameObject.AddComponent<AudioSource>(); tune.spatialBlend = 0; tune.loop = true; }
            if (want >= 0 && !song[want])
            {
                var d = new float[Bands.Length(want) * 2]; var w = System.Diagnostics.Stopwatch.StartNew(); foreach (var _ in Bands.Render(want, d)) if (w.ElapsedMilliseconds > 5) { yield return null; w.Restart(); } song[want] = Stereo("song" + want, d, Bands.SR);
            }
            if (want >= 0 && (playing != want || !tune.isPlaying)) { tune.Stop(); tune.clip = song[want]; tune.volume = 0; tune.time = 0; tune.Play(); playing = want; }
            float a = music ? music.volume : 0, b = tune.volume, a1 = want >= 0 ? 0 : festive == 5 ? MusicLevel * 0.35f : MusicLevel, b1 = want >= 0 ? TuneLevel : 0;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.9f) { if (music) music.volume = Mathf.Lerp(a, a1, t); tune.volume = Mathf.Lerp(b, b1, t); yield return null; }
            if (music) music.volume = a1; tune.volume = b1; if (want < 0) { tune.Stop(); playing = -1; }
        }
        static AudioClip Sizzle()
        {
            int n = 3 * SR, x = SR / 4; var q = new System.Random(8); var d = new float[n + x]; float a = 0; for (int i = 0; i < d.Length; i++) { float w = (float)q.NextDouble() * 2 - 1; a += (w - a) * 0.5f; d[i] = (w - a) * 0.16f; }
            for (int k = 0; k < 260; k++) { int o = q.Next(d.Length - 300); float v = 0.1f + (float)q.NextDouble() * 0.35f; for (int i = 0; i < 160; i++) d[o + i] += v * ((float)q.NextDouble() * 2 - 1) * Mathf.Exp(-i / 28f); }
            var o2 = new float[n]; for (int i = 0; i < n; i++) o2[i] = Mathf.Clamp(i < x ? Mathf.Lerp(d[n + i], d[i], i / (float)x) : d[i], -1, 1); var c = AudioClip.Create("sizzle", n, 1, SR, false); c.SetData(o2, 0); return c;
        }
        /// Pháo hoa nổ: một tiếng ùm trầm từ xa rồi lép bép tắt dần.
        public void Boom()
        {
            if (!boom) { var q = new System.Random(6); float a = 0, b = 0; var pops = new float[SR * 2]; for (int k = 0; k < 150; k++) { int o = (int)((0.35f + q.NextDouble() * q.NextDouble() * 1.3f) * SR); float v = 0.10f * (float)q.NextDouble(); for (int i = 0; i < 90 && o + i < pops.Length; i++) pops[o + i] += v * ((float)q.NextDouble() * 2 - 1) * Mathf.Exp(-i / 16f); }
                boom = Make("boom", 1.9f, t => { float n = (float)q.NextDouble() * 2 - 1; a += (n - a) * 0.07f; b += (a - b) * 0.10f; return Mathf.Clamp01(t * 200) * (Mathf.Sin(6.28318f * (58 * t - 9 * t * t)) * Mathf.Exp(-t * 6) * 0.75f + (a + b) * 1.5f * Mathf.Exp(-t * 5)) + pops[Mathf.Min(pops.Length - 1, (int)(t * SR))]; }); }
            crowd.PlayOneShot(boom, UnityEngine.Random.Range(0.35f, 0.55f));
        }
        AudioClip sea, birds;
        /// Tiếng nền theo sân, rất khẽ dưới nhạc: sóng biển, chim và dế.
        public void Ambient(int venue)
        {
            if (!sea) sea = waves.clip;
            if (venue == 3 && !birds)
            {
                var d = new float[8 * SR]; var q = new System.Random(9); for (int n = 0; n < 26; n++) { int o = (int)(q.NextDouble() * 7.4 * SR), c = 2 + q.Next(4); double f = 2300 + q.NextDouble() * 1900, a = 0.05 + q.NextDouble() * 0.10; for (int j = 0; j < c; j++) for (int i = 0; i < 3300; i++) { int at = o + j * 5200 + i; if (at >= d.Length) break; double t = i / (double)SR; d[at] += (float)(Math.Sin(6.28318 * (f * t + 3200 * t * t * (j % 2 == 0 ? 1 : -1))) * Math.Sin(Math.PI * i / 3300) * a); } }
                for (int i = 0; i < d.Length; i++) { double t = i / (double)SR; d[i] += (float)(Math.Sin(6.28318 * 4300 * t) * Math.Max(0, Math.Sin(6.28318 * 14 * t)) * 0.010); }
                birds = AudioClip.Create("birds", d.Length, 1, SR, false); birds.SetData(d, 0);
            }
            var clip = venue == 3 ? birds : sea; if (waves.clip != clip) waves.clip = clip; waves.volume = venue == 0 ? 0.14f : venue == 3 ? 0.30f : 0; waves.pitch = 1;   // hai sân trong phố: chỉ nhạc, bỏ tiếng ù nền
            if (!waves.isPlaying) waves.Play();
        }
        AudioSource air; AudioClip rainC, windC;
        /// Tiếng mưa rơi hoặc gió thổi, chạy vòng dưới nhạc.
        public void Weather(Sky s)
        {
            if (!air) { if (s != Sky.Rain && s != Sky.Wind) return; air = gameObject.AddComponent<AudioSource>(); air.loop = true; } if (s != Sky.Rain && s != Sky.Wind) { air.Stop(); return; }
            AudioClip Make(bool rain)
            {
                int n = 6 * SR, x = SR / 2; var q = new System.Random(rain ? 3 : 4); var d = new float[n + x]; float a = 0, b = 0;
                for (int i = 0; i < d.Length; i++) { float w = (float)q.NextDouble() * 2 - 1, t = i / (float)SR; if (rain) { a += (w - a) * 0.38f; b += (a - b) * 0.05f; d[i] = (a - b) * 0.34f; } else { float g = 0.5f + 0.3f * Mathf.Sin(t * 6.2832f / 6 * 2) + 0.2f * Mathf.Sin(t * 6.2832f / 6 * 5 + 1); a += (w - a) * (0.010f + 0.022f * g); b += (a - b) * 0.004f; d[i] = (a - b) * (0.6f + 2.6f * g); } }
                if (rain) for (int k = 0; k < 900; k++) { int o = q.Next(d.Length - 400); float v = 0.04f + (float)q.NextDouble() * 0.09f, f = 1400 + (float)q.NextDouble() * 2600; for (int i = 0; i < 300; i++) d[o + i] += v * Mathf.Exp(-i / 60f) * Mathf.Sin(6.2832f * f * i / SR); }
                var o2 = new float[n]; for (int i = 0; i < n; i++) o2[i] = i < x ? Mathf.Lerp(d[n + i], d[i], i / (float)x) : d[i]; var c = AudioClip.Create(rain ? "rain" : "wind", n, 1, SR, false); c.SetData(o2, 0); return c;
            }
            var want = s == Sky.Rain ? rainC ? rainC : rainC = Make(true) : windC ? windC : windC = Make(false); if (air.clip != want) air.clip = want; air.volume = s == Sky.Rain ? 0.30f : 0.34f; if (!air.isPlaying) air.Play();
        }
        void P(AudioClip c, float v, float pitch = 1) { src.pitch = pitch; src.PlayOneShot(c, v); }
        public void Hit(Shot s, float k) { if (s == Shot.Smash) P(smash, 1f, 0.96f + 0.08f * (float)r.NextDouble()); else if (s == Shot.Soft || s == Shot.Lob) P(soft, 0.75f, 0.95f + 0.1f * (float)r.NextDouble()); else { P(pop, 0.45f + k * 0.5f, 1.06f - 0.12f * k + (float)r.NextDouble() * 0.05f); if (k > 0.6f) src.PlayOneShot(smash, (k - 0.6f) * 0.7f); } }
        // ---------- Khán giả ----------
        AudioClip ooh, roar; float calm;
        /// Nhiều giọng người ngân cùng lúc, mỗi giọng lệch nhau một chút: "ồ" trầm dần xuống, "yeah" vút lên rồi tan.
        public static System.Collections.IEnumerable Crowd(float[] o, int sr, bool up)
        {
            var q = new System.Random(up ? 21 : 17); float U() => (float)q.NextDouble(); int n = o.Length; float len = n / (float)sr; var sum = new float[n];
            for (int v = 0; v < (up ? 22 : 18); v++)
            {
                bool girl = v % 3 == 0; float f0 = (girl ? 255 : 138) * (0.86f + 0.3f * U()), late = (up ? 0.10f : 0.16f) * U(), g = 0.5f + 0.5f * U(), vib = 4.5f + 2 * U(), ph0 = U() * 6.28f, F1 = (up ? 720 : 470) * (girl ? 1.15f : 1), F2 = (up ? 1230 : 830) * (girl ? 1.15f : 1); int H = Mathf.Min(14, (int)(2600 / f0)); var amp = new float[H + 1]; var ph = new double[H + 1];
                for (int h = 1; h <= H; h++) { float f = f0 * h, a = (f - F1) / 150, b = (f - F2) / 190, c = (f - 2500) / 300; amp[h] = (Mathf.Exp(-a * a) + 0.55f * Mathf.Exp(-b * b) + 0.10f * Mathf.Exp(-c * c) + 0.05f) * g; ph[h] = U() * 6.28; }
                for (int i = (int)(late * sr); i < n; i++)
                {
                    float t = i / (float)sr - late, k = t / (len - late), glide = up ? 0.92f + 0.22f * Mathf.Clamp01(t * 4) - 0.14f * k : 1.10f - 0.24f * k, env = Mathf.Clamp01(t * (up ? 16 : 9)) * Mathf.Pow(1 - Mathf.Clamp01(k), up ? 1.5f : 1.9f), w = 6.28318f * f0 * glide * (1 + 0.012f * Mathf.Sin(t * 6.28f * vib + ph0)) / sr, s = 0;
                    for (int h = 1; h <= H; h++) { ph[h] += w * h; s += amp[h] * (float)Math.Sin(ph[h]); } sum[i] += s * env; if ((i & 255) == 0) yield return null;
                }
                yield return null;
            }
            float l1 = 0, l2 = 0; for (int i = 0; i < n; i++) { float t = i / (float)sr, w = U() * 2 - 1; l1 += (w - l1) * 0.22f; l2 += (l1 - l2) * 0.05f; sum[i] += (l1 - l2) * (up ? 5.5f : 2.2f) * Mathf.Clamp01(t * 8) * Mathf.Pow(1 - t / len, 2); }
            int e1 = (int)(0.031f * sr), e2 = (int)(0.047f * sr); for (int i = n - 1; i >= 0; i--) { if (i >= e1) sum[i] += 0.35f * sum[i - e1]; if (i >= e2) sum[i] += 0.25f * sum[i - e2]; }
            float top = 0.001f; foreach (var x in sum) top = Mathf.Max(top, Mathf.Abs(x)); for (int i = 0; i < n; i++) o[i] = sum[i] / top * 0.8f;
        }
        System.Collections.IEnumerator Voices()
        {
            const int sr = 22050; yield return new WaitForSecondsRealtime(1.5f); for (int k = 0; k < 2; k++) { var d = new float[(int)((k == 0 ? 1.25f : 1.9f) * sr)]; var w = System.Diagnostics.Stopwatch.StartNew(); foreach (var _ in Crowd(d, sr, k == 1)) if (w.ElapsedMilliseconds > 2) { yield return null; w.Restart(); } var c = AudioClip.Create(k == 0 ? "ooh" : "roar", d.Length, 1, sr, false); c.SetData(d, 0); if (k == 0) ooh = c; else roar = c; }
        }
        bool Loud(float gap) { if (Time.unscaledTime < calm) return false; calm = Time.unscaledTime + gap; return true; }
        public void Ooh(float v) { if (ooh && Loud(0.9f)) crowd.PlayOneShot(ooh, v); }
        public void Roar(float v) { if (roar && Loud(1.2f)) crowd.PlayOneShot(roar, v); }
        public void Bounce(float k) => P(bounce, 0.25f + k * 0.5f);
        AudioClip thud;
        /// Người ngã xuống sân: một tiếng bịch trầm rồi tiếng áo quần trượt trên mặt sân.
        public void Thud()
        {
            if (!thud) { var r = new System.Random(5); float lp = 0, hp = 0; thud = Make("thud", 0.55f, t => { float n = (float)r.NextDouble() * 2 - 1; lp += (n - lp) * 0.18f; hp += (lp - hp) * 0.03f; return Mathf.Sin(6.283f * (62 * t - 28 * t * t)) * Mathf.Exp(-t * 22) * 0.9f + (lp - hp) * 1.1f * Mathf.Clamp01(t * 30) * Mathf.Exp(-t * 8); }); }
            P(thud, 0.7f);
        }
        AudioClip pane, wire;
        /// Bóng chạm kính: cộc đanh, hơi ngân; chạm lưới thép: rung loảng xoảng ngắn.
        public void Glass(float k)
        {
            if (!pane) { var r = new System.Random(11); pane = Make("pane", 0.28f, t => (Mathf.Sin(6.28318f * 410 * t) * Mathf.Exp(-t * 34) * 0.7f + Mathf.Sin(6.28318f * 1130 * t) * Mathf.Exp(-t * 48) * 0.35f + Mathf.Sin(6.28318f * 2370 * t) * Mathf.Exp(-t * 70) * 0.15f + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 300) * 0.4f) * 0.8f); }
            P(pane, 0.30f + k * 0.5f, 0.96f + 0.08f * (float)r.NextDouble());
        }
        public void Mesh(float k)
        {
            if (!wire) { var r = new System.Random(12); wire = Make("wire", 0.40f, t => { float s = 0; for (int i = 0; i < 5; i++) s += Mathf.Sin(6.28318f * (620 + i * 437) * t + i) * (0.6f + 0.4f * Mathf.Sin(6.28318f * (31 + i * 7) * t)); return (s * 0.16f + ((float)r.NextDouble() * 2 - 1) * 0.25f) * Mathf.Exp(-t * 13) * Mathf.Clamp01(t * 600); }); }
            P(wire, 0.25f + k * 0.4f);
        }
        public void Net() => P(net, 0.8f);
        public void Clap(float v) => crowd.PlayOneShot(clap, v);   // nguồn riêng để tiếng đánh bóng không làm méo
        public void Ovation() => crowd.PlayOneShot(ovation, 0.9f);
        public void Chime() => crowd.PlayOneShot(chime, 0.8f);
        public void Tick() => P(tick, 0.7f);
        public void Whistle() => P(whistle, 0.8f);
    }
}
