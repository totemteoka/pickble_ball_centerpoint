using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Nối trận đấu (Sim) với hình ảnh, âm thanh và điều khiển.
    public partial class Game : MonoBehaviour
    {
        MatchSim sim; BeachWorld world; Hud hud; Sfx sfx; Camera cam; readonly HumanRig[] rigs = new HumanRig[4]; readonly bool[] wasSwing = new bool[4];
        Transform ball, ring, aimRing, youRing; Material ringM, aimM; TrailRenderer trail; float acc, hold; int heldBtn = -1; bool demo = true, paused; string screen; float fitFov = 51, camX, camBack, shake, ringPulse; Vector3 spin;
        Level level; int points; bool autoRun, sound; float aspectFit = -1; Vector3 camBase; float camPitch; bool shooting;

        void Start()
        {
            Mats.Clear(); Application.targetFrameRate = Application.platform == RuntimePlatform.WebGLPlayer ? -1 : 60; Screen.sleepTimeout = SleepTimeout.NeverSleep; Input.multiTouchEnabled = true;
            Lang.Load(); level = (Level)PlayerPrefs.GetInt("level", 0); points = PlayerPrefs.GetInt("points", 11); autoRun = PlayerPrefs.GetInt("auto", 1) == 1; sound = PlayerPrefs.GetInt("sound", 1) == 1; tod = PlayerPrefs.GetInt("time", 0); court = PlayerPrefs.GetInt("venue", PlayerPrefs.GetInt("court", 0) is int old && old > 0 ? old : GameConfig.DefaultCourt); cup = Cup.Unpack(PlayerPrefs.GetString("cup", "")); AudioListener.volume = sound ? 1 : 0;
            world = BeachWorld.Create(); world.Speak(Lang.code == "vi"); MakeCamera(); MakeBall(); sfx = Sfx.Create();
            prog = Progress.Unpack(PlayerPrefs.GetString("progress", "")); GameConfig.Mine = prog.me; AdLoad(); prog.Today(Today); tips = PlayerPrefs.GetInt("tips", 0); if (prog.total[0] == 0 && PlayerPrefs.GetInt("games", 0) > 0) { prog.total[0] = PlayerPrefs.GetInt("games", 0); prog.total[1] = PlayerPrefs.GetInt("wins", 0); prog.total[6] = PlayerPrefs.GetInt("cups", 0); } mateOf = Mathf.Clamp(PlayerPrefs.GetInt("mate", 1), 0, 7); youAre = Mathf.Clamp(PlayerPrefs.GetInt("you", 0), 0, prog.me.made ? Persona.Id : 7); if (mateOf == youAre) mateOf = (youAre + 1) % 8;
            hud = Hud.Create(); hud.itemColors = Wardrobe.Colors; hud.tryOn = TryOn; hud.optionValue = Opt; hud.levelOf = () => (int)level; hud.onAction = Act; hud.needFaces = Faces; MakeFaces();
            var args = System.Environment.GetCommandLineArgs(); int si = System.Array.IndexOf(args, "-shots");
            SwipeStart(); MoreStart(); GfxStart(); NewMatch(true); Go(si < 0 && Newcomer ? "welcome" : "menu"); if (si < 0) RoomLink();
            if (si >= 0) StartCoroutine(Shots(args[si + 1]));
        }

        string Opt(string k) => k == "level" ? Lang.T(level.ToString()) : k == "points" ? points.ToString() : k == "time" ? Lang.T(court == 1 ? "Indoor" : BeachWorld.Times[tod]) : k == "court" ? Lang.T(BeachWorld.Venues[court]) : k == "auto" ? Lang.T(ControlName) : k == "sound" ? Lang.T(sound ? "On" : "Off") : k == "weather" ? Lang.T(court == 1 ? "Indoor" : SkyNames[skyOpt]) : k == "gfx" ? Lang.T(GfxNames[gfxOpt]) : k == "remind" ? Lang.T(PlayerPrefs.GetInt("remind", 0) == 1 ? "On" : "Off") : Lang.Name;
        void Act(string a)
        {
            sfx.Tick();
            if (screen == "menu" || a == "watch" || a == "cup" || a == "cupnew" || a == "pick" || a == "menu") { stage = -1; drill = -1; } if (screen == "menu" || a == "menu" || a == "watch" || a.StartsWith("cup") || a.StartsWith("career") || a == "practice") { one = false; sp = Sp.None; } if (Warn(a)) return; if (NetAct(a) || PadelAct(a) || SwipeAct(a) || GfxAct(a) || GuideAct(a) || MoreAct(a) || ModeAct(a) || Extra(a)) return;
            switch (a)
            {
                case "watch": inCup = false; watch = true; NewMatch(true); Faces(); hud.BeginPick(4, true); Go("pick"); break;
                case "play": if (screen == "menu") watch = inCup = false; if (GameConfig.ChoosePlayers && screen == "menu") { Faces(); hud.BeginPick(levels: true); Go("pick"); } else { NewMatch(false); Go("play"); } break;
                case "one": inCup = watch = false; one = true; if (GameConfig.ChoosePlayers) goto case "pick"; NewMatch(false); Go("play"); break;
                case "pick": inCup = false; NewMatch(true); Faces(); hud.BeginPick(one ? 2 : 4, watch, one, !watch); Go("pick"); break;
                case "level0": case "level1": case "level2": level = (Level)(a[5] - '0'); break;
                case "cup": case "cupopen": if (cup == null) goto case "cupnew"; watch = false; inCup = true; NewMatch(true); hud.ShowCup(cup); Go("cup"); break;
                case "cupnew": watch = inCup = false; NewMatch(true); teamFor = "cup"; Faces(); hud.BeginPick(2); Go("pick"); break;
                case "cupplay": cast = cup.Cast; NewMatch(false); Go("play"); break;
                case "time": if (court != 1) tod = (tod + 1) % 3; Place(court, tod); break;
                case "court": court = (court + 1) % 4; Place(court, tod); break;
                case "start": if (hud.picks.Count < hud.need) return; if (one) { cast = new[] { hud.picks[0], 0, hud.picks[1], 0 }; for (int k = 1; k < 4; k += 2) cast[k] = Spare(k / 2); NewMatch(false); Go("play"); break; } if (hud.need == 2 && teamFor == "career") { youAre = hud.picks[0]; mateOf = hud.picks[1]; PlayerPrefs.SetInt("you", youAre); PlayerPrefs.SetInt("mate", mateOf); Act("career"); return; } if (hud.need == 2) { cup = Cup.New(hud.picks[0], hud.picks[1], new System.Random()); PlayerPrefs.SetString("cup", cup.Pack()); goto case "cup"; } cast = hud.picks.ToArray(); NewMatch(false); Go("play"); break;
                case "tick": return;
                case "pause": Go("pause"); break;
                case "resume": Go("play"); break;
                case "menu": watch = inCup = false; NewMatch(true); Go("menu"); break;
                case "level": level = (Level)(((int)level + 1) % 3); break;
                case "points": points = points == 11 ? 15 : points == 15 ? 7 : 11; break;
                case "auto": NextControl(); break;
                case "sound": sound = !sound; AudioListener.volume = sound ? 1 : 0; break;
                case "lang": Go("language"); return;
            }
            PlayerPrefs.SetInt("level", (int)level); PlayerPrefs.SetInt("points", points); PlayerPrefs.SetInt("auto", autoRun ? 1 : 0); PlayerPrefs.SetInt("sound", sound ? 1 : 0); PlayerPrefs.SetInt("time", tod); PlayerPrefs.SetInt("venue", court); PlayerPrefs.SetString("language", Lang.code); PlayerPrefs.Save();
            hud.RefreshOptions();
        }
        bool watch;   // bốn cao thủ máy tự đấu, bạn ngồi xem
        bool one;     // đánh đơn
        /// Người không có trong trận đơn, chỉ để đủ bốn chỗ.
        int Spare(int skip) { for (int i = 0; ; i++) if (i != cast[0] && i != cast[2] && skip-- == 0) return i; }
        string Team(int t) => one ? NameOf(t * 2) : NameOf(t * 2) + " · " + NameOf(t * 2 + 1);
        Cup cup; bool inCup; int court; void Place(int v, int t) { air = Forecast(v); world.sky = air.sky; world.wind = air.wind; world.Set(v, t); sfx.Ambient(v); sfx.Weather(air.sky); if (sim != null) sim.air = air; }
        int tod, smashes, winners, lastHitter = -1; float fastest;
        /// Ảnh chân dung nằm trên card đồ hoạ, Android có thể xoá khi chuyển app: mất thì chụp lại.
        void Faces() { foreach (var t in faces) if (!t || !t.IsCreated()) { MakeFaces(); return; } }
        RenderTexture[] faces;
        void Records() => hud.Record(PlayerPrefs.GetInt("wins", 0), PlayerPrefs.GetInt("games", 0), PlayerPrefs.GetInt("streak", 0), PlayerPrefs.GetInt("cups", 0));
        void Finish(bool win)
        {
            int a = sim.rules.score[0], b = sim.rules.score[1], mode = 0; bigWin = false; Party(win);
            if (sim.coach) { FinishCoach(); return; } if (sim.pro != null) { FinishPro(win); return; } if (drill >= 0) { FinishDrill(); return; } if (Online) { FinishNet(win); return; } if (sp != Sp.None) { FinishMode(win); return; }
            if (watch) { Confetti.Burst(transform, 7); hud.Result(win, a, b, 4, smashes, winners, fastest * 3.6f, sim.longestRally, Team(win ? 0 : 1)); StartCoroutine(ResultSoon()); return; }
            PlayerPrefs.SetInt("games", PlayerPrefs.GetInt("games", 0) + 1); PlayerPrefs.SetInt("wins", PlayerPrefs.GetInt("wins", 0) + (win ? 1 : 0)); PlayerPrefs.SetInt("streak", win ? PlayerPrefs.GetInt("streak", 0) + 1 : 0);
            if (inCup) { mode = 1; if (win) { mode = 2; if (cup.Win(a, b)) { mode = 3; bigWin = true; cup = null; PlayerPrefs.SetInt("cups", PlayerPrefs.GetInt("cups", 0) + 1); } PlayerPrefs.SetString("cup", cup == null ? "" : cup.Pack()); } }
            var st = stage >= 0 ? Career.Get(stage, youAre, mateOf) : null; int mask = st?.Judge(win, a, b, smashes, winners, sim.longestRally) ?? 0, pay = (win ? 20 : 8) + (mode == 3 ? 100 : 0); prog.coins += pay; if (st != null) pay += prog.Finish(stage, mask);
            prog.Count(win, smashes, winners, sim.longestRally, Mathf.RoundToInt(fastest * 3.6f), mode == 3); prog.Track(Task.Play, 1); if (win) prog.Track(Task.Win, 1); prog.Track(Task.Smash, smashes); prog.Track(Task.Winner, winners); prog.Track(Task.Rally, sim.longestRally); Keep();
            PlayerPrefs.Save(); if (win) Confetti.Burst(transform, mode == 3 ? 12 : 7);
            hud.Result(win, a, b, mode, smashes, winners, fastest * 3.6f, sim.longestRally); if (st != null) hud.Goals(st, mask, win); Prize(pay, MatchExp(win)); StartCoroutine(ResultSoon());
        }
        void Go(string s) { if (s != "play" && s != "result" && s != "online") { if (link != null) NetBye(); hud.Chats(false); } if (s == "menu") HeroOn(); else HeroOff(); if (s == "club" != clubOn) ClubScene(s == "club"); if (s == "menu") { SyncFest(); hud.FestButton(fest, prog.FestReady(0) || prog.FestReady(1) || prog.FestReady(2)); Records(); prog.Today(Today); hud.Home(prog, Today); } screen = s; paused = s == "pause"; Time.timeScale = paused ? 0 : 1; hud.Show(s); hud.StickAims(autoRun); aspectFit = -1; if (s == "result") { Tempt(); StartCoroutine(LevelSoon()); } else if (s != "play" && s != "pause") LevelNews(); if (s == "menu") MenuNews(); }
        void OnApplicationPause(bool p) { ClubPause(p); Bells(p); if (!p) PackBack(); if (p && screen == "play" && !shooting && !adOn && !Online) Go("pause"); }

        void NewMatch(bool isDemo, int seed = 0)
        {
            demo = isDemo; if (drill >= 0 && !isDemo) cast = new[] { youAre, mateOf, Coach(), Coach(1) }; int rd = cup != null ? cup.Now : 2; var st = stage >= 0 && !isDemo ? Career.Get(stage, youAre, mateOf) : null; if (st != null) Place(st.venue, st.time); else if (inCup) Place(GameConfig.CupVenues[rd], rd); else if (!isDemo) { var (v, t) = VenueOf(); Place(v, t); } else Place(court, tod); PadelGear(); MakePlayers(); smashes = winners = 0; fastest = 0; lastHitter = -1; bool cm = inCup && !isDemo; var sk = new Skill[4]; for (int i = 0; i < 4; i++) sk[i] = SkillOf(i, isDemo); if (!isDemo && !watch && sp != Sp.Crew && sp != Sp.Duo && sp != Sp.Online) for (int i = 0; i < sk.Length; i++) if (i == 0 || sk[i].alt) { Training.Apply(prog, sk[i]); Paddles.Apply(prog.wear[1], sk[i]); new Kit(prog.wear).Apply(sk[i]); if (cast[0] == Persona.Id) Growth.Apply(prog, sk[i]); } if (!isDemo && cast[0] == Persona.Id && (inCup || sp == Sp.League)) for (int i = 2; i < 4; i++) Growth.Foe(prog.Level, sk[i]); sim = new MatchSim(st != null ? st.target : cm ? cup.Target : isDemo ? points : TargetOf(points), isDemo ? Level.Normal : drill >= 0 ? Level.Normal : st != null ? st.level : watch && sp != Sp.Crew ? Level.Pro : cm ? cup.LevelFor(level) : LevelOf(level), !isDemo && !watch, seed != 0 ? seed : System.Environment.TickCount, sk, watch && !isDemo && sp != Sp.Crew, one && !isDemo, PadelOn) { onEvent = OnEvent, autoRun = autoRun, drama = !isDemo && !PadelOn, air = air }; heldResult = null; BeginMode(isDemo); ArmSuper(isDemo); if (drill == CoachDrill && !isDemo) sim.BeginCoach(lessonAt); else if (drill == ProRun && !isDemo) sim.BeginPro(proAt); else if (drill >= 0 && !isDemo) sim.BeginDrill(drill == 1); if (sim.drill && !sim.coach && sim.pro == null || sim.singles) { rigs[1].gameObject.SetActive(false); rigs[3].gameObject.SetActive(false); } else if (sim.drill && sim.pro != null) { rigs[3].gameObject.SetActive(false); if (sim.Wall) rigs[2].gameObject.SetActive(false); }
            looks.Clear(); myHitAt = -1; sawBeaten = false; acc = 0; hold = 0; heldBtn = -1; Remember(); for (int i = 0; i < 4; i++) { rigs[i].pos = sim.agents[i].pos; rigs[i].vel = Vector2.zero; rigs[i].Teleport(); wasSwing[i] = turned[i] = false; away[i] = 0; rigs[i].CancelSwing(); }
            hud.Watching(watch && !isDemo); AfterMode(isDemo); hud.HideMessage(); trail.Clear(); lastWinner = -1; smashBall = false; world.SetScore(sim.rules.score[0], sim.rules.score[1]); if (drill >= 0 && !isDemo) { opening = false; if (!sim.coach && sim.pro == null) hud.Message(drill == 1 ? "Smash into the ring" : "Aim at the ring", "", Color.white, 2.2f); } if (!isDemo && !watch && air.sky != Sky.Clear) hud.Toast(Lang.T(SkyHint(air.sky)), 4.5f);
        }

        void MakeCamera()
        {
            cam = Camera.main; if (!cam) { cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>(); cam.tag = "MainCamera"; }
            cam.clearFlags = CameraClearFlags.Skybox; cam.nearClipPlane = 0.3f; cam.farClipPlane = 1500; cam.allowHDR = true;
            var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.None; d.renderShadows = true;
            var v = new GameObject("Post").AddComponent<Volume>(); v.isGlobal = true; var p = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = p; post = v.profile;
            var tm = p.Add<Tonemapping>(); tm.mode.Override(TonemappingMode.ACES);
            var bl = p.Add<Bloom>(); bl.threshold.Override(1.05f); bl.intensity.Override(0.30f); bl.scatter.Override(0.62f);
            var ca = p.Add<ColorAdjustments>(); ca.postExposure.Override(0.42f); ca.contrast.Override(4f); ca.saturation.Override(4f);
            var wb = p.Add<WhiteBalance>(); wb.temperature.Override(5f); var vg = p.Add<Vignette>(); vg.intensity.Override(0.17f); vg.smoothness.Override(0.5f);
        }

        bool opening;   // chưa ai phát quả đầu tiên của trận
        int[] cast = (int[])GameConfig.DefaultCast.Clone();
        /// Dựng bốn người theo đội hình đã chọn, thay đồ mỗi trận.
        void MakePlayers()
        {
            var used = new System.Collections.Generic.HashSet<int>(); var rng = Online ? new System.Random((int.TryParse(room, out int rn) ? rn : 0) + deal.serial * 97) : new System.Random();
            for (int n = 0; n < 4; n++)
            {
                int i = Online && !host ? Wire.Seat(deal.kind, n) : n;   // qua mạng: hai máy chọn đồ theo cùng một thứ tự nên ai cũng mặc giống nhau trên cả hai màn hình
                if (rigs[i]) { foreach (var m in rigs[i].GetComponentsInChildren<SkinnedMeshRenderer>(true)) Destroy(m.sharedMesh); foreach (var m in rigs[i].GetComponentsInChildren<MeshFilter>(true)) Destroy(m.sharedMesh); rigs[i].gameObject.SetActive(false); Destroy(rigs[i].gameObject); }
                var look = Wardrobe.ForMatch(cast[i], used, rng, out int face, out int edge); if (air.sky == Sky.Snow) look = Wardrobe.Warm(look, fest.kind); if ((sp == Sp.Crew && i < 2 || sp == Sp.Grad && i == 1) && !demo) look = Wardrobe.Uniform(cast[i], Decor.Paint[3][prog.decor[3]], out face, out edge); else if (i == 0 && !watch && !demo) look = Wardrobe.Wearing(cast[0], look, Worn, ref face, ref edge); else if (Online && i == Pal) look = Wardrobe.Wearing(cast[i], look, foe.wear, ref face, ref edge); rigs[i] = HumanRig.Create("Player" + i, look, transform, face, edge); rigs[i].yaw = i < 2 ? 0 : 180;
            }
            string N(int i) => NameOf(i);
            bool solo = one && !demo; for (int i = 0; i < 4; i++) hud.Tags(i, solo && i % 2 == 1 ? null : Bot(i) ? N(i) + " · AI" : N(i), i == 0 && !watch); opening = true;
            if (solo) hud.Names(N(0), N(2)); else hud.Names(N(0) + " · " + N(1), N(2) + " · " + N(3));
        }

        /// Chụp chân dung 8 nhân vật một lần cho màn chọn.
        void MakeFaces() { faces = Portraits(faces, 0, GameConfig.Roster.Length + 1, 304, 268); hud.SetFaces(faces); }
        RenderTexture[] Portraits(RenderTexture[] was, int first, int count, int w, int h)
        {
            var c = new GameObject("FaceCam").AddComponent<Camera>(); c.enabled = false; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(0.10f, 0.42f, 0.86f); c.fieldOfView = 15.5f; c.nearClipPlane = 0.2f; c.farClipPlane = 6;
            var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.renderShadows = false; var o = new Vector3(0, -200, 0); var t = new RenderTexture[count]; if (was != null) foreach (var old in was) if (old) Destroy(old);
            for (int i = 0; i < t.Length; i++)
            {
                var look = Wardrobe.Own(first + i, out _, out _); var g = new GameObject("face"); g.transform.SetPositionAndRotation(o, Quaternion.Euler(0, 164, 0)); var r = HumanBuilder.Build(look, g.transform, out _); HumanRig.Portrait(r, first + i);
                float y = 1.53f * look.height; c.transform.SetPositionAndRotation(o + new Vector3(0, y + 0.115f, -2.0f), Quaternion.Euler(1.5f, 0, 0));
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; c.targetTexture = rt; c.Render(); t[i] = rt; Destroy(r.sharedMesh); DestroyImmediate(g);
            }
            c.targetTexture = null; Destroy(c.gameObject); return t;
        }

        void MakeBall()
        {
            var k = new MeshKit(); k.Ellipsoid(Vector3.zero, Vector3.one * 0.058f, 22, 14); ball = k.Spawn("Ball", Mats.Surf("ball", 0.35f, 0.10f, 0, 0.55f, tex: "ball").Bare(), transform).transform;
            var tg = new GameObject("trail"); tg.transform.SetParent(ball, false); trail = tg.AddComponent<TrailRenderer>(); trail.time = 0.16f; trail.startWidth = 0.10f; trail.endWidth = 0.01f; trail.minVertexDistance = 0.05f; trail.sharedMaterial = Mats.Fx(2, new Color(1f, 0.95f, 0.55f, 0.55f)); trail.shadowCastingMode = ShadowCastingMode.Off;
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); trail.colorGradient = g;
            Transform Ring(string n, float r, Color c, out Material m) { var q = new MeshKit(); q.Face(new Vector3(-r, 0, -r), new Vector3(-r, 0, r), new Vector3(r, 0, r), new Vector3(r, 0, -r), new Rect(0, 0, 1, 1)); m = Mats.Fx(0, c); var t = q.Spawn(n, m, transform, false).transform; t.gameObject.SetActive(false); return t; }
            ring = Ring("Landing", 0.52f, new Color(1f, 0.86f, 0.30f, 0.95f), out ringM); aimRing = Ring("Aim", 0.60f, new Color(1.9f, 0.95f, 0.25f, 1), out aimM); burst = Ring("Burst", 0.40f, new Color(1f, 0.62f, 0.2f, 1), out burstM); goal = Ring("Goal", 1.35f, new Color(2.0f, 0.25f, 0.75f, 1), out goalM); youRing = Ring("You", 0.40f, new Color(1, 1, 1, 0.30f), out youM); youRing2 = Ring("You2", 0.46f, new Color(0.25f, 0.75f, 1.4f, 0.75f), out _); aimRing2 = Ring("Aim2", 0.60f, new Color(0.3f, 0.95f, 2.0f, 1), out _);
        }

        void OnEvent(SimEvent e)
        {
            switch (e.kind)
            {
                case EvKind.Hit:
                    lastHitter = e.agent; NoteHit(e); FilmHit(e.agent, e.shot); if (e.agent == 0 || Both) { fastest = Mathf.Max(fastest, sim.ballVel.magnitude); if (e.shot == Shot.Smash) smashes++; }
                    rigs[e.agent].Struck(e.pos); wasSwing[e.agent] = false; sfx.Hit(e.shot, e.strength); spin = Random.onUnitSphere * (300 + e.strength * 700); bool sm = e.shot == Shot.Smash; if (sm) { shake = e.agent == 0 ? 1.5f : 1f; Burst(e.pos, true); burstSmall = false; smashBall = true; if (!demo && !sim.Wall) { hud.Smash(e.team == 0, sim.ballVel.magnitude * 3.6f); slowUntil = Time.unscaledTime + 0.13f; } } else smashBall = false; trail.startWidth = sm ? 0.22f : 0.10f; trail.time = sm ? 0.42f : 0.16f; trail.startColor = sm ? new Color(1f, 0.55f, 0.15f, 1) : Color.white; trail.endColor = sm ? new Color(1f, 0.25f, 0.05f, 0) : new Color(1, 1, 1, 0); if (trick) { trick = false; trail.startWidth = 0.26f; trail.time = 0.55f; trail.startColor = SuperCol; trail.endColor = new Color(SuperCol.r, SuperCol.g, SuperCol.b, 0); } Feel(e); break;
                case EvKind.Save: if (!demo) { sfx.Ooh(0.55f); world.Cheer(0.6f); } if (GameConfig.ShowSaves && !demo) hud.Toast(string.Format(Lang.T("{0} saves it!"), NameOf(e.agent))); break;
                case EvKind.Bounce: sfx.Bounce(e.strength); ringPulse = 0; if (smashBall) { smashBall = false; Burst(e.pos, false); shake = Mathf.Max(shake, 0.7f); } break;
                case EvKind.Wall: if (e.agent == 0) sfx.Glass(e.strength); else sfx.Mesh(e.strength); ringPulse = 0; break;
                case EvKind.Net: sfx.Net(); world.ShakeNet(); break;
                case EvKind.Fault:
                    if (demo) break; if (e.fault == Fault.DoubleBounce && (Both || lastHitter == 0 && e.team == 1)) winners++;
                    string f = e.fault == Fault.Out ? "OUT" : e.fault == Fault.Net ? "NET" : e.fault == Fault.KitchenVolley ? "KITCHEN" : e.fault == Fault.TwoBounceRule ? "TWO-BOUNCE RULE" : e.fault == Fault.ServeOut ? "SERVE OUT" : e.fault == Fault.ServeShort ? "SERVE SHORT" : "WINNER";
                    lastFault = f; break;
                case EvKind.Result:
                    lastWinner = e.team; NoteEnd(); KeepLook(); if (sim.disputing) { heldResult = e; hud.Message("IN OR OUT?", "", Color.white, 1.3f, true); break; }   // đợi cãi xong mới công bố
                    Announce(e); break;
                case EvKind.Drill:
                    if (e.strength > 0) { hud.Toast("+" + Mathf.RoundToInt(e.strength)); sfx.Chime(); Burst(e.pos, false); world.Cheer(0.5f); } else hud.Toast(Lang.T("Missed it")); break;
                case EvKind.Super: ShowSuper(e); break;
                case EvKind.Coach: if (sim.pro != null) ProMark(e); else Mark(e); break;
                case EvKind.MatchOver:
                    sfx.Whistle(); sfx.Ovation(); world.Cheer(1.5f); if (demo) NewMatchSoon(); else if (Showing) StartCoroutine(ShowAgain()); else Finish(e.team == 0);
                    break;
            }
        }
        /// Công bố điểm: bảng tỉ số, tiếng vỗ tay, chữ lớn giữa màn hình.
        void Announce(SimEvent e)
        {
            shownScore[0] = sim.rules.score[0]; shownScore[1] = sim.rules.score[1]; shownServe = sim.rules.servingTeam; shownNo = sim.rules.serverNumber;
            world.SetScore(sim.rules.score[0], sim.rules.score[1]); world.Cheer(e.result == RallyResult.Point ? 1 : 0.5f); if (e.result == RallyResult.Point || e.result == RallyResult.Game) { sfx.Clap(0.45f); if (!demo && e.team == 0 && !watch && sim.rules.hitCount > 7) sfx.Roar(0.5f); } if (!demo && (e.result == RallyResult.Point || e.result == RallyResult.Game) && (watch || Versus || e.team == 0)) sfx.Chime();
            if (sim.padel) { PadelFault(e); return; }
            if (!demo) hud.Message(lastFault, e.result == RallyResult.Point ? (watch || Versus ? Lang.T("Point!") + "  " + Team(e.team) : e.team == 0 ? "Point!" : "Point to them") : e.result == RallyResult.SecondServer ? "Second server" : "Side out", e.team == 0 ? Color.white : new Color(1f, 0.72f, 0.62f), sim.pointPause - sim.phaseTime - 0.3f, sim.disputing);
        }
        float closeUp; SimEvent? heldResult; readonly int[] shownScore = new int[2]; int shownServe, shownNo;
        static readonly string[][] InEn = { new[] { "That was IN!", "It hit the line!", "Told you!", "Oh come on…" }, new[] { "In, I swear!", "Look at the mark!", "See?", "Fine, fine…" }, new[] { "Clearly in!", "It caught the line!", "Yes!", "So close!" }, new[] { "In by a mile!", "Hey, ref!", "Ha ha!", "Next time!" } };
        static readonly string[][] OutEn = { new[] { "That was OUT!", "Out by a foot!", "Told you!", "Oh come on…" }, new[] { "Way out!", "Get some glasses!", "Exactly!", "OK, it was in…" }, new[] { "No way, out!", "I was right here!", "Eagle eyes!", "I give up…" }, new[] { "Out!", "Check the replay!", "Spot on!", "So unfair!" } };
        /// Diễn cảnh cãi nhau theo giờ: hai bên nói qua nói lại, trọng tài chốt, rồi mỗi bên một câu.
        void Dispute()
        {
            bool on = sim.disputing && sim.phase == Phase.PointOver && !demo; float t = sim.phaseTime;
            if (heldResult is SimEvent e && (!on || t >= MatchSim.Verdict)) { heldResult = null; lastFault = sim.disputeIn ? "IN" : "OUT"; sfx.Whistle(); Announce(e); }
            Vector3 Over(int i) => cam.WorldToViewportPoint(rigs[i].b[HumanBuilder.Head].position + Vector3.up * 0.36f);
            for (int i = 0; i < 4; i++) { rigs[i].talking = false; if (!on && !(i == 1 && (sim.coach || sim.drill && sim.pro != null))) hud.Say(i, null, default); }
            if (!on) { hud.Say(4, null, default); return; }
            for (int team = 0; team < 2; team++)
            {
                bool saysIn = team == sim.disputeHitter, right = saysIn == sim.disputeIn; var w = (saysIn ? InEn : OutEn)[sim.disputeKind]; float d = saysIn ? 0 : 0.45f; string s = null;
                if (t > 0.7f + d && t < 2.0f + d) s = w[0]; else if (t > 2.2f + d && t < 3.5f + d * 0.8f) s = w[1]; else if (t > MatchSim.Verdict + (right ? 0.45f : 0.75f) && t < 5.8f) s = right ? w[2] : w[3];
                int k = sim.speaker[team]; rigs[k].talking = s != null && t < MatchSim.Verdict; hud.Say(k, s == null ? null : Lang.T(s), s == null ? default : Over(k)); hud.Say(k ^ 1, null, default);
            }
            hud.Say(4, t > MatchSim.Verdict - 0.05f && t < 5.4f ? Lang.T(sim.disputeIn ? "IN!" : "OUT!") : null, cam.WorldToViewportPoint(new Vector3(-4.3f, 2.2f, 0.3f)));
        }

        string lastFault = "";
        void NewMatchSoon() => StartCoroutine(Later());
        IEnumerator Later() { yield return new WaitForSeconds(3); if (demo) NewMatch(true); }
        IEnumerator ResultSoon() { var s = sim; yield return new WaitForSeconds(3.6f); if (sim == s && !demo) { AdBreak(!watch && drill < 0 && sp != Sp.Try && sp != Sp.First && sp != Sp.Online); while (adOn) yield return null; } if (sim == s && !demo) { hud.ReviewReady(looks.Count > 0 && !sim.drill); Go("result"); } StartCoroutine(Perk()); }

        HumanInput ReadInput()
        {
            var i = HumanInput.None; if (demo || watch || screen != "play") return i;
            i.move = hud.stick.value; float kx = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0), ky = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            if (kx != 0 || ky != 0) i.move = new Vector2(kx, ky).normalized;
            if (AutoRun)
            {   // máy lo chạy: cần trái chỉ hướng đánh, gạt nhanh rồi buông vẫn nhớ một nhịp
                var v = i.move * 1.3f; v = new Vector2(Mathf.Clamp(v.x, -1, 1), Mathf.Clamp(v.y, -1, 1)); i.move = Vector2.zero;
                if (v.magnitude > 0.2f) { steer = v; steerAt = Time.unscaledTime; }
                if (Time.unscaledTime - steerAt < 0.6f) i.steer = steer;
            }
            int b = -1; Vector2 aim = Vector2.zero; for (int n = 0; n < 3; n++) if (hud.btn[n].down) { b = n; aim = hud.btn[n].aim; if (aim != Vector2.zero) i.steer = Vector2.zero; }
            KeyCode[] keys = { KeyCode.J, KeyCode.K, KeyCode.L }; for (int n = 0; n < 3; n++) if (Input.GetKey(keys[n])) { b = n; aim = new Vector2(kx, ky) * 0.8f; }
            if (b >= 0) { if (heldBtn != b) hold = 0; heldBtn = b; hold += Time.deltaTime; i.held = b; i.power = Mathf.Clamp01(hold / 0.85f); i.aim = aim; lastAim = aim; }
            else if (heldBtn >= 0) { i.released = heldBtn; i.power = Mathf.Clamp01(hold / 0.85f); i.aim = lastAim; for (int n = 0; n < 3; n++) if (hud.btn[n].released) { i.aim = hud.btn[n].aim; hud.btn[n].released = false; } heldBtn = -1; hold = 0; }
            if (SwipeNow && b < 0 && i.released < 0) ReadSwipe(ref i);
            if (Input.GetKeyDown(KeyCode.Space) && !Online) TrySuper(); hud.Charge(i.held, i.power); return i;
        }
        Vector2 lastAim, steer; float steerAt = -9; public HumanInput? scripted;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && screen != "menu" && screen != "play" && screen != "pause" && screen != "result") Act("menu");
            else if (Input.GetKeyDown(KeyCode.Escape) && Online) { if (screen == "play" && !hud.Asking) AskLeave(); } else if (Input.GetKeyDown(KeyCode.Escape) && !demo) Go(screen == "play" ? "pause" : screen == "pause" ? "play" : screen);
            FitTick(); GfxTick(); PackTick(); AdTick(); NetTick(); if (paused || adOn) return; if (clubOn) { ClubPresent(Mathf.Min(Time.unscaledDeltaTime, 0.1f)); return; }
            if (Online) { NetStep(); return; } if (ReviewStep() || ReplayStep()) return; bool two = sp == Sp.Duo && !demo; var inp = scripted ?? (Showing ? showman.Play(sim, Mathf.Min(Time.deltaTime, 0.1f)) : two ? PadInput(0) : ReadInput()); var inp2 = two ? PadInput(1) : HumanInput.None; FilmPads(ref inp, ref inp2); sim.autoRun = autoRun || two || Showing || SwipeNow; hud.Swiping(SwipeNow); acc += Mathf.Min(Time.deltaTime, 0.1f);
            while (acc >= MatchSim.Dt) { acc -= MatchSim.Dt; var s = sim; Remember(); sim.Step(inp, inp2); if (s != sim) break; Record(); inp.released = inp2.released = -1; }
            Present(); ShowWind(); Tips(inp);
            if (!shooting) Time.timeScale = Slow();   // khựng một nhịp lúc đập
        }
        // Hình vẽ nằm giữa hai nhịp tính gần nhất, nên mượt ở mọi tốc độ màn hình.
        readonly Vector2[] posWas = new Vector2[4], velWas = new Vector2[4]; Vector3 ballWas, ballNow;
        void Remember() { ballWas = sim.ballPos; for (int i = 0; i < 4; i++) { posWas[i] = sim.agents[i].pos; velWas[i] = sim.agents[i].vel; } }
        float slowUntil, burstT = 9; bool smashBall, burstAir; Transform burst; Material burstM;
        /// Vòng xung kích: lúc vợt chạm bóng (air) và lúc bóng cắm xuống sân.
        void Burst(Vector3 at, bool air) { burstT = 0; burstAir = air; burstSmall = false; burst.position = air ? at : new Vector3(at.x, 0.02f, at.z); burst.gameObject.SetActive(true); }

        bool sawBeaten; readonly float[] stabIn = new float[4], stabFor = new float[4]; readonly Vector3[] stabAt = new Vector3[4];
        /// Cú đập không ai đỡ nổi: người gần đường bóng nhất với vợt theo đúng lúc bóng bay qua.
        void Beaten(int team)
        {
            for (int i = 0; i < 4; i++) stabIn[i] = 0; if (sim.Wall || sim.phase != Phase.Rally) return; int who = -1; float near = 9, when = 0; var at = Vector3.zero;
            foreach (var a in sim.squad)
            {
                if (a.team != team || a.swinging || a.down > 0) continue; float best = 9, t = 0; var p = Vector3.zero;
                int now = sim.PathAt; for (int k = now + 4; k < sim.path.Count && k < now + 90; k++) { var s = sim.path[k]; if (s.bounces > 1) break; float d = (new Vector2(s.pos.x, s.pos.z) - a.pos).magnitude + Mathf.Max(0, s.pos.y - 1.6f); if (d < best) { best = d; t = (k - now) * MatchSim.Dt; p = s.pos; } }
                if (best < near) { near = best; who = a.id; when = t; at = p; }
            }
            if (who < 0 || near > 2.6f) return; var me = sim.agents[who].pos; var off = Vector2.ClampMagnitude(new Vector2(at.x, at.z) - me, 1.02f); float fwd = who < 2 ? 1 : -1; off.y = fwd * Mathf.Max(0.12f, off.y * fwd);   // với sang bên và hơi ra trước, không với ra sau lưng
            stabAt[who] = new Vector3(me.x + off.x, Mathf.Clamp(at.y, 0.40f, 1.45f), me.y + off.y); stabFor[who] = Mathf.Clamp(when - 0.03f, 0.15f, 0.26f); stabIn[who] = Mathf.Max(0.02f, when - stabFor[who]);
        }

        int ritual = 3; float lastPrep = 9; Vector3 serveFrom; bool dropped;
        /// Quả bóng trước khi giao: cầm tay, đập nảy khởi động, tung hoặc thả nảy theo kiểu giao.
        bool Fidget(Agent a) => ritual != 3 && a.settled > 0.15f && a.settled % 3.6f > 0.15f && a.settled % 3.6f < (a.human ? 1.75f : 0.95f);
        /// Đi thì thõng tay cầm bóng; chỉ đưa bóng lên lúc nghịch bóng khởi động hoặc sắp giao.
        bool RaiseBall(Agent a) => a.swinging || a.settled > 0 && (Fidget(a) || (a.human ? Holding(a) : sim.phaseTime > 1.25f && a.settled > 0.5f));
        void ServeBall(Agent a, HumanRig r)
        {
            if (sim.phaseTime < lastPrep) { int n; do n = Random.Range(0, 4); while (n == ritual); ritual = n; dropped = false; } lastPrep = sim.phaseTime;
            r.serve = a.serveStyle; r.ritual = ritual; r.ritualT = a.settled % 3.6f; r.dribble = -1; r.inHand = null; const float R = 0.04f;
            if (!a.swinging)
            {
                float k = (r.ritualT - 0.45f) / 0.58f;
                if (ritual == 0 && k > 0 && k < (a.human ? 2 : 1) && (a.human || sim.phaseTime < 1.6f || dribbles >= 0 && a.settled < 1.0f))
                {
                    float p = Mathf.Repeat(k + 0.5f, 1), y = R + 0.80f * (1 - (2 * p - 1) * (2 * p - 1)); r.dribble = y; ball.position = new Vector3(a.pos.x, 0, a.pos.y) + Quaternion.Euler(0, r.yaw, 0) * new Vector3(0.12f, y, 0.44f);
                    int floor = (int)(k + 0.5f); if (floor > 0 && floor != dribbles && !demo) sfx.Bounce(0.35f); dribbles = floor;
                }
                else { ball.position = r.Palm; r.inHand = ball; dribbles = 0; }
                serveFrom = ball.position; return;
            }
            float t = a.swingTime, T = t + a.contactIn, u = t / T; var c = a.contactPos;
            if (a.serveStyle == ServeStyle.Drop)
            {
                float tf = Mathf.Min(Mathf.Sqrt(2 * Mathf.Max(0.02f, serveFrom.y - R) / 9.81f), T * 0.7f), up = T - tf, v = (c.y - R + 4.905f * up * up) / up, y = t < tf ? Mathf.Lerp(serveFrom.y, R, t / tf * (t / tf)) : R + v * (t - tf) - 4.905f * (t - tf) * (t - tf);
                if (t >= tf && !dropped) { dropped = true; if (!demo) sfx.Bounce(0.5f); }
                var g = Vector3.Lerp(serveFrom, c, u); g.y = y; ball.position = g; return;
            }
            if (u < 0.5f) { ball.position = serveFrom = Vector3.Lerp(serveFrom, r.Palm, 0.5f); return; }
            float w = (u - 0.5f) * 2; ball.position = Vector3.Lerp(serveFrom, c, w) + Vector3.up * (0.32f * w * (1 - w));
        }
        int dribbles; readonly bool[] turned = new bool[4]; readonly float[] away = new float[4];
        /// Hướng thân: chạy xa thì xoay theo đường chạy, sắp chạm bóng hoặc gần tới nơi mới quay lại nhìn lưới.
        float Facing(int i, Agent a, HumanRig r, float baseYaw, float off, float dt)
        {
            float sp = a.vel.magnitude, dir = Mathf.Atan2(a.vel.x, a.vel.y) * Mathf.Rad2Deg, d = Mathf.DeltaAngle(baseYaw, dir); bool stick = a.human && sim.phase == Phase.Rally && (scripted.HasValue || !AutoRun) && !Online;
            float left = stick ? 9 : (a.home - a.pos).magnitude, hit = sim.HitIn(a.id); bool can = !a.swinging && a.recover < 0.12f && hit > (turned[i] ? 0.42f : 0.62f) && sim.phase != Phase.MatchOver;
            away[i] = sp > 1.1f && Mathf.Abs(d) > 40 ? away[i] + dt : 0;
            if (turned[i]) turned[i] = can && sp > 0.7f && left > 0.35f && Mathf.Abs(d) > 25; else turned[i] = can && left > 1.25f && away[i] > 0.12f;
            r.stride = Mathf.MoveTowards(r.stride, turned[i] ? Mathf.Clamp01(sp / 2.5f) : 0, dt * 6);
            bool free = !a.swinging && a.recover < 0.15f && hit > 0.40f && (sim.phase == Phase.Rally ? turned[i] && left > 1.7f || r.arms > 0.5f && sp > 1.6f && left > 0.5f : sp > 1.0f && (left > 0.8f || r.arms > 0.5f && sp > 0.6f));   // trong pha bóng chỉ đánh tay khi chạy hẳn, còn lại giữ vợt trước người
            r.arms = Mathf.MoveTowards(r.arms, free ? 1 : 0, dt * (free ? 5 : 8));
            return turned[i] ? baseYaw + d * Mathf.Lerp(0.6f, 1, Mathf.InverseLerp(40, 100, Mathf.Abs(d))) : baseYaw + off;
        }

        readonly Vector2[] walkP = new Vector2[4], walkV = new Vector2[4];
        /// Hết trận: đội thua đứng buồn một lúc rồi cúi đầu lững thững đi ra khỏi sân, người gần biên đi trước.
        bool WalkOff(int i, Agent a, HumanRig r, float dt)
        {
            if (sim.drill || sim.phase != Phase.MatchOver || sim.rules.Winner == a.team) return false;
            var m = sim.agents[sim.singles ? i : i ^ 1]; float side = a.pos.x + m.pos.x >= 0 ? 1 : -1; bool first = a.pos.x * side > m.pos.x * side || a.pos.x == m.pos.x && i < m.id; float t = sim.phaseTime - (first ? 1.0f : 1.6f);
            if (t <= 0) { walkP[i] = r.pos; return false; }
            var d = (sim.padel ? new Vector2(side * (first ? 4.3f : 3.4f), (a.team == 0 ? -1 : 1) * (first ? 1.0f : 1.7f)) : new Vector2(side * (first ? 5.1f : 4.2f), a.team == 0 ? (first ? -4.6f : -4.0f) : (first ? 6.2f : 5.4f))) - walkP[i]; walkV[i] = Vector2.MoveTowards(walkV[i], Vector2.ClampMagnitude(d * 1.5f, first ? 1.15f : 1.05f), dt * 1.8f); walkP[i] += walkV[i] * dt;
            r.pos = walkP[i]; r.vel = walkV[i]; r.lookAt = new Vector3(r.pos.x + d.x, 0.2f, r.pos.y + d.y); r.arms = 0; r.stride = Mathf.MoveTowards(r.stride, walkV[i].magnitude > 0.3f ? 0.6f : 0, dt * 3);
            float want = walkV[i].magnitude > 0.25f ? Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg : r.yaw; r.yaw = Mathf.SmoothDampAngle(r.yaw, want, ref yawV[i], 0.28f, 240, Mathf.Max(dt, 0.0001f)); return true;
        }

        readonly bool[] star = new bool[4];
        /// Điệu ăn mừng: bạn theo món đã chọn, người khác mỗi người một điệu quen.
        int MoveOf(int i) => i == 1 && sp == Sp.Grad && !demo ? 3 : i == 0 && !watch && !demo && prog.wear[5] >= 0 ? prog.wear[5] : Online && i == Pal && foe.wear[5] >= 0 ? foe.wear[5] : (cast[i] * 3 + (cast[i] > 7 ? 2 : 0)) % HumanRig.CheerCount;
        readonly float[] fiveT = new float[2];
        /// Thắng trận: hai đồng đội chạy lại đập tay rồi quay ra khán giả ăn mừng.
        bool Meet(int i, Agent a, HumanRig r, float dt)
        {
            r.five = 0; if (sim.drill || sim.phase != Phase.MatchOver) { fiveT[a.team] = 0; walkP[i] = r.pos; return false; }
            if (sim.rules.Winner != a.team) return false; if (sim.phaseTime < 0.35f) { walkP[i] = r.pos; walkV[i] = r.vel; return false; }
            if (sim.singles)
            {   // đánh đơn: dừng lại, quay ra khán giả ăn mừng một mình
                fiveT[a.team] = 1; walkV[i] = Vector2.MoveTowards(walkV[i], Vector2.zero, dt * 9); walkP[i] += walkV[i] * dt; r.pos = walkP[i]; r.vel = walkV[i]; r.arms = 0; r.stride = Mathf.MoveTowards(r.stride, 0, dt * 5); r.lookAt = new Vector3(r.pos.x * 0.5f, 1.8f, -12);
                r.yaw = Mathf.SmoothDampAngle(r.yaw, 180, ref yawV[i], 0.16f, 540, Mathf.Max(dt, 0.0001f)); return true;
            }
            int k = i ^ 1; float s = a.pos.x < sim.agents[k].pos.x || a.pos.x == sim.agents[k].pos.x && i < k ? -1 : 1, t = fiveT[a.team]; var mid = (a.pos + sim.agents[k].pos) * 0.5f; var c = (walkP[i] + walkP[k]) * 0.5f;
            var d = mid + new Vector2(s * (t > 0.62f ? 0.72f : 0.40f), 0) - walkP[i]; walkV[i] = Vector2.MoveTowards(walkV[i], Vector2.ClampMagnitude(d * 4f, t > 0.62f ? 1.1f : 2.8f), dt * 11); walkP[i] += walkV[i] * dt;
            if (i < k && (t > 0 || (walkP[i] - walkP[k]).magnitude < 1.02f)) fiveT[a.team] += dt;
            r.pos = walkP[i]; r.vel = walkV[i]; r.arms = 0; r.stride = Mathf.MoveTowards(r.stride, walkV[i].magnitude > 0.8f ? 0.7f : 0, dt * 5);
            float H = Mathf.Min(rigs[i].transform.localScale.x, rigs[k].transform.localScale.x); r.fiveAt = new Vector3(c.x + s * 0.02f, 1.62f * H, c.y); r.five = Mathf.Clamp01(t / 0.16f) * (1 - Mathf.Clamp01((t - 0.40f) / 0.2f)); r.lookAt = t > 0.55f ? new Vector3(r.pos.x * 0.5f, 1.8f, -12) : new Vector3(rigs[k].pos.x, 1.5f, rigs[k].pos.y);
            r.yaw = Mathf.SmoothDampAngle(r.yaw, t > 0.55f ? 180 : -s * 90, ref yawV[i], 0.12f, 620, Mathf.Max(dt, 0.0001f)); return true;
        }

        void Present()
        {
            float dt = Time.deltaTime, mix = Mathf.Clamp01(acc / MatchSim.Dt); ballNow = (sim.ballPos - ballWas).sqrMagnitude > 0.25f ? sim.ballPos : Vector3.Lerp(ballWas, sim.ballPos, mix); ball.position = ballNow; ball.Rotate(spin * dt, Space.World); trail.emitting = sim.phase == Phase.Rally && sim.ballVel.magnitude > 6;
            if (sim.beaten != sawBeaten) { sawBeaten = sim.beaten; if (sawBeaten) { Beaten(1 - sim.rules.lastTeam); Glory(); } }
            for (int i = 0; i < 4; i++)
            {
                var a = sim.agents[i]; var r = rigs[i]; r.pos = Vector2.Lerp(posWas[i], a.pos, mix); r.vel = Vector2.Lerp(velWas[i], a.vel, mix); r.lookAt = ballNow;
                bool serverIdle = sim.phase == Phase.ServePrep && a == sim.Server; r.holdBall = serverIdle; if (!serverIdle) r.inHand = null; float baseYaw = a.team == 0 ? 0 : 180;
                r.carry = Mathf.MoveTowards(r.carry, serverIdle && !RaiseBall(a) ? 1 : 0, dt * (serverIdle ? 3.2f : 8f));
                if (serverIdle) { ServeBall(a, r); if (!a.swinging) r.lookAt = Vector3.Lerp(ballNow, new Vector3(r.pos.x * 0.5f, 1.3f, -r.pos.y), r.dribble >= 0 ? 0 : Mathf.Max(r.carry, 0.35f)); } var d = sim.ballPos - new Vector3(a.pos.x, 0, a.pos.y); float to = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; float off = Mathf.Clamp(Mathf.DeltaAngle(baseYaw, to), -34, 34) * 0.7f;
                if (sim.phase == Phase.PointOver) { off = 0; if (sim.disputing && sim.phaseTime < MatchSim.Verdict + 0.4f) { var q = rigs[sim.speaker[1 - a.team]].pos - r.pos; off = Mathf.Clamp(Mathf.DeltaAngle(baseYaw, Mathf.Atan2(q.x, q.y) * Mathf.Rad2Deg), -60, 60); } } bool proud = Proud(a); bool gone = Meet(i, a, r, dt) || !proud && WalkOff(i, a, r, dt); if (proud && !gone) { off = 180; r.lookAt = new Vector3(r.pos.x, 1.6f, -12); } if (!gone) r.yaw = Mathf.SmoothDampAngle(r.yaw, Facing(i, a, r, baseYaw, off, dt), ref yawV[i], turned[i] ? 0.13f : 0.16f, 620, Mathf.Max(dt, 0.0001f));
                var foe = sim.agents[(1 - a.team) * 2].swinging ? sim.agents[(1 - a.team) * 2] : sim.agents[(1 - a.team) * 2 + 1]; if (foe.swinging && foe.contactIn < 0.12f) r.SplitStep();
                r.wary = sim.phase == Phase.Rally && (foe.swinging && foe.shot == Shot.Smash || sim.rules.lastTeam == 1 - a.team && smashBall && !sim.beaten); if (stabIn[i] > 0 && (stabIn[i] -= dt) <= 0 && !a.swinging) r.Stab(stabAt[i], stabFor[i]);
                r.guard = a.volley && a.swinging && a.outFor > 0 || a.momentum > 0 ? Court.SideSign(a.team) : 0; r.glance = sim.phase == Phase.Rally;
                bool won = sim.phase == Phase.MatchOver ? sim.drill || sim.rules.Winner == a.team : lastWinner == a.team;
                r.mood = sim.phase == Phase.PointOver || sim.phase == Phase.MatchOver ? (sim.phaseTime < 0.35f || heldResult != null ? Mood.Ready : won ? (sim.phase == Phase.MatchOver || i % 2 == 0 ? Mood.Happy : Mood.Idle) : (i % 2 == 0 ? Mood.Sad : Mood.Idle)) : Mood.Ready;
                if (r.mood == Mood.Ready) r.gesture = (sim.rules.score[0] + sim.rules.score[1] * 2 + i) % 3; if (sim.phase == Phase.MatchOver) { r.gesture = won ? (fiveT[a.team] > 0.62f ? 0 : 4) : gone ? 0 : i % 2; if (!won && sim.phaseTime >= 0.35f) r.mood = Mood.Sad; } else if (won && i % 2 == 0 && r.gesture == 0) r.gesture = 1;
                if (r.mood == Mood.Ready) star[i] = false; else if (won && !sim.disputing) { bool end = sim.phase == Phase.MatchOver && !sim.drill; if (end ? fiveT[a.team] > 0.62f : lastHitter == i && lastFault == "WINNER" && sim.phase == Phase.PointOver) star[i] = true; if (star[i]) { r.mood = Mood.Happy; r.gesture = HumanRig.Cheers + MoveOf(i); } } if (proud) { r.mood = Mood.Happy; r.gesture = i == 1 ? HumanRig.Cheers + MoveOf(1) : 1; }
                if (sim.disputing && sim.phase == Phase.PointOver && sim.phaseTime > 0.35f && sim.phaseTime < MatchSim.Verdict + 0.4f)
                {   // nhìn đối phương khi cãi, người ở chỗ bóng rơi thì cúi chỉ xuống sân
                    bool rep = sim.speaker[a.team] == i, at = !rep && a.team != sim.disputeHitter; r.mood = Mood.Argue; r.spot = sim.disputeSpot; r.pointing = at; var foeAt = rigs[sim.speaker[1 - a.team]].pos; r.lookAt = at && Mathf.Repeat(sim.phaseTime, 1.6f) < 1f ? sim.disputeSpot : new Vector3(foeAt.x, 1.5f, foeAt.y);
                }
                if (a.swinging && !wasSwing[i]) { r.block = smashBall && a.shot != Shot.Smash; r.Volley = a.volley; r.Diving = a.dive; r.BeginSwing(a.shot, a.backhand, a.contactPos, a.contactIn); wasSwing[i] = true; }
                else if (a.swinging) r.UpdateContact(a.contactPos, a.contactIn + MatchSim.Dt - acc); else if (wasSwing[i]) { if (a.down > 0) StartCoroutine(Fell()); r.rise = a.down > 0 ? MatchSim.GetUp / a.down : 1; r.Struck(a.contactPos); wasSwing[i] = false; }
            }
            if (heldResult == null) { shownScore[0] = sim.rules.score[0]; shownScore[1] = sim.rules.score[1]; shownServe = sim.rules.servingTeam; shownNo = sim.rules.serverNumber; } if (sim.coach) hud.CoachBoard(sim.coachGood, sim.coachTries, sim.coachTest ? Lesson.TestBalls - sim.coachTries : Mathf.Max(0, Lesson.Need - sim.coachGood)); else if (sim.drill) hud.DrillBoard(sim.drillScore, Mathf.CeilToInt(sim.drillLeft), sim.drillCombo); else if (sim.padel) PadelPresent(); else { hud.Score(shownScore[0], shownScore[1], shownServe, shownNo); hud.Shots(sim.phase == Phase.ServePrep ? 0 : sim.rules.hitCount); }
            goal.gameObject.SetActive(sim.drill && sim.phase == Phase.Rally && !(sim.coach && (sim.pick != null ? sim.pickAt != PickAt.Play || sim.way.fate == Fate.Leave : sim.coachTest || sim.lesson.leave))); if (sim.drill) { goal.localScale = Vector3.one * (sim.coach ? Mathf.Min(1.2f, sim.lesson.tol / 1.35f) : 1); goal.position = Vector3.Lerp(goal.position, new Vector3(sim.drillTarget.x, 0.013f, sim.drillTarget.z), 1 - Mathf.Exp(-12 * dt)); goalM.SetFloat("_Pulse", ringPulse); }
            // vòng điểm rơi
            bool mine = sim.hasLanding && (Versus || sim.landing.z < 0 && sim.rules.lastTeam == 1) && sim.phase == Phase.Rally && !demo && !watch; ring.gameObject.SetActive(mine); ringPulse = (ringPulse + dt * 1.6f) % 1;
            if (mine) { ring.position = new Vector3(sim.landing.x, 0.012f, sim.landing.z); ringM.SetFloat("_Pulse", ringPulse); ringM.SetColor("_Color", sim.landingIn ? new Color(1f, 0.86f, 0.30f, 0.95f) : new Color(1f, 0.35f, 0.25f, 0.85f)); }
            bool aim = sim.aimShown && !watch && !demo && (sim.phase == Phase.Rally || MyServe); aimRing.gameObject.SetActive(aim); if (aim) { aimRing.position = Vector3.Lerp(aimRing.position, new Vector3(sim.aimTarget.x, 0.014f, sim.aimTarget.z), 1 - Mathf.Exp(-22 * dt)); aimM.SetFloat("_Pulse", ringPulse); }
            youRing.gameObject.SetActive(!demo && !watch); youRing.position = new Vector3(rigs[0].pos.x, 0.010f, rigs[0].pos.y); SuperTick();
            if (!demo && !sim.padel && sim.pro == null && sim.phase == Phase.ServePrep && sim.phaseTime > 0.05f && sim.phaseTime < 1.05f) { int sv = sim.rules.servingTeam, x = sim.rules.score[sv] + 1; if (x >= sim.rules.target && x - sim.rules.score[1 - sv] >= 2) hud.Message("MATCH POINT", watch || Versus ? Team(sv) : sv == 0 ? "One point to win" : "Save this one", sv == 0 ? Color.white : new Color(1f, 0.72f, 0.62f), 0.2f); }
            if (MyServe && sim.pro == null && sim.phaseTime > 1.1f && !sim.Server.swinging) hud.Message(sp == Sp.Duo ? string.Format(Lang.T("Player {0} serves"), sim.Server.id == 0 ? 1 : 2) : "Your serve", SwipeNow ? "Swipe up" : "Hold, then release", Color.white, 0.15f);
            hud.SmashReady(!demo && sp != Sp.Duo && sim.SmashChance); DuoPresent(dt);
            if (burst.gameObject.activeSelf) { burstT += Time.unscaledDeltaTime; float k = burstT / 0.38f; if (k >= 1) burst.gameObject.SetActive(false); else { burst.localScale = Vector3.one * Mathf.Lerp(0.3f, burstSmall ? 1.3f : burstAir ? 2.4f : 3.2f, 1 - (1 - k) * (1 - k)); burst.rotation = burstAir ? cam.transform.rotation * Quaternion.Euler(-90, 0, 0) : Quaternion.identity; burstM.SetColor("_Color", new Color(1f, 0.62f, 0.20f, 1 - k)); } }
            Cam(dt);
            Dispute(); CoachPresent(dt); ProPresent(dt);
            if (sim.phase != Phase.ServePrep || sim.Server.swinging) opening = false;
            if (hud.TagsVisible((opening || (sim.coach || sim.drill && sim.pro != null) && bubble <= 0 && !sim.coachDemo) && !demo && screen == "play")) for (int i = 0; i < 4; i++) hud.TagAt(i, cam.WorldToViewportPoint(rigs[i].b[HumanBuilder.Head].position + Vector3.up * 0.34f));
        }
        int lastWinner = -1; readonly float[] yawV = new float[4];

        void Cam(float dt)
        {
            if (Mathf.Abs(cam.aspect - aspectFit) > 0.001f) Fit();
            camX = Mathf.Lerp(camX, sim.padel ? Mathf.Clamp((sim.ballPos.x * 0.45f + sim.agents[0].pos.x * 0.55f) * padFollow, -padSide, padSide) : Mathf.Clamp(sim.ballPos.x * 0.12f, -0.45f, 0.45f), 1 - Mathf.Exp(-2.5f * dt)); shake = Mathf.MoveTowards(shake, 0, dt * 2.6f);
            if (VersusCam()) return;
            // người chơi lùi sâu thì camera lùi theo để không bị cắt chân ở mép dưới
            float edge = camBase.z + camBase.y / Mathf.Tan((camPitch + fitFov * 0.5f) * Mathf.Deg2Rad), need = demo ? 0 : Mathf.Clamp(edge - (Mathf.Min(sim.agents[0].pos.y, sim.agents[1].pos.y) - 0.75f), 0, 3.5f);
            camBack = Mathf.Lerp(camBack, need, 1 - Mathf.Exp(-5f * dt));
            var p = camBase + new Vector3(camX, 0, -camBack); float py = camPitch, yw = -camX * (sim.padel ? 0.9f : 1.6f);
            if (screen != "play" && screen != "pause" && screen != "result" && screen != "lesson" && screen != "choose" && screen != "supershow") { float t = Time.unscaledTime * 0.09f; p = new Vector3(Mathf.Sin(t) * 7.5f - 1f, 3.1f + Mathf.Sin(t * 1.7f) * 0.4f, -11.0f); var l = Quaternion.LookRotation(new Vector3(0, 1.7f, 4) - p).eulerAngles; py = l.x; yw = l.y; }
            // cãi nhau: máy quay tiến lại gần lưới, chốt xong thì lùi về chỗ cũ
            bool near = !demo && screen != "menu" && sim.disputing && sim.phaseTime > 0.4f && sim.phaseTime < 5.3f; closeUp = Mathf.MoveTowards(closeUp, near ? 1 : 0, dt / 0.8f);
            if (closeUp > 0)
            {
                float k = Mathf.SmoothStep(0, 1, closeUp), far = cam.aspect < 1 ? 1.35f : 1; var spot = sim.disputeSpot; float x = Mathf.Clamp(spot.x * 0.45f, -1.4f, 1.4f);
                var c = new Vector3(x * 0.8f, 3.1f * far, -6.4f * far); var q = Quaternion.LookRotation(new Vector3(x, 1.25f, 0.2f) - c).eulerAngles; p = Vector3.Lerp(p, c, k); py = Mathf.LerpAngle(py, q.x, k); yw = Mathf.LerpAngle(yw, q.y, k);
            }
            Honor(dt, ref p, ref py, ref yw); if (aspectFit > 0) cam.fieldOfView = fitFov - shake * 1.6f - punch * punch * 1.1f; if (screen == "menu" && HeroCam(ref p, ref py, ref yw)) { cam.transform.SetPositionAndRotation(p, Quaternion.Euler(py, yw, 0)); return; }
            FilmCam(ref p, ref py, ref yw); cam.transform.SetPositionAndRotation(p + (Vector3)Random.insideUnitCircle * shake * 0.075f, Quaternion.Euler(py, yw, 0));
        }

        /// Giữ trọn vạch cuối sân trong khung ở mọi tỉ lệ màn hình.
        float padFollow, padSide;
        void Fit()
        {
            aspectFit = cam.aspect; float fov = 51f, back = 0; float needHalf = 3.42f; camPitch = 21.6f;
            if (aspectFit < 1.0f) { fov = Mathf.Lerp(62, 51, Mathf.InverseLerp(0.46f, 1f, aspectFit)); camPitch = Mathf.Lerp(27, 21.6f, Mathf.InverseLerp(0.46f, 1f, aspectFit)); }
            var pos = new Vector3(0, 4.85f, -12.25f); if (sim != null && sim.padel) { bool up = aspectFit < 1; pos = new Vector3(0, 6.4f, -16.2f); camPitch = up ? 27 : 23; needHalf = up ? 3.3f : 5.2f; padFollow = up ? 0.62f : 0.12f; padSide = up ? 2.1f : 0.5f; }
            for (int i = 0; i < 60; i++)
            {
                var pp = pos + Quaternion.Euler(camPitch, 0, 0) * Vector3.back * back; var c = Quaternion.Inverse(Quaternion.Euler(camPitch, 0, 0)) * (new Vector3(needHalf, 0, -Court.HalfL) - pp);
                if (c.z > 0.5f && c.x / c.z < Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * aspectFit) break; back += 0.2f;
            }
            camBase = pos + Quaternion.Euler(camPitch, 0, 0) * Vector3.back * back; cam.fieldOfView = fitFov = fov;
        }

        // ---------- Tự chụp hình để kiểm tra (chạy bằng tham số -shots <thư mục>) ----------
        IEnumerator Shots(string dir)
        {
            shooting = true; AudioListener.volume = 0; Directory.CreateDirectory(dir); Time.captureDeltaTime = 1 / 60f; Lang.Set("en"); hud.RefreshOptions();
            var uiCam = new GameObject("UICam").AddComponent<Camera>(); uiCam.orthographic = true; uiCam.cullingMask = 1 << 5; uiCam.clearFlags = CameraClearFlags.Depth; uiCam.transform.position = new Vector3(0, 500, 0); var ud = uiCam.GetUniversalAdditionalCameraData(); ud.renderType = CameraRenderType.Overlay; cam.GetUniversalAdditionalCameraData().cameraStack.Add(uiCam); cam.cullingMask &= ~(1 << 5);
            foreach (var t in hud.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5; hud.canvas.renderMode = RenderMode.ScreenSpaceCamera; hud.canvas.worldCamera = uiCam; hud.canvas.planeDistance = 10; Destroy(hud.GetComponentInChildren<SafeArea>());
            RenderTexture rt = null; void Size(int w, int h) { rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; cam.targetTexture = rt; cam.aspect = w / (float)h; aspectFit = -1; }
            void Snap(string n) { cam.Render(); var o = RenderTexture.active; RenderTexture.active = rt; var x = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); x.Apply(); RenderTexture.active = o; File.WriteAllBytes(Path.Combine(dir, n + ".png"), x.EncodeToPNG()); Destroy(x); Debug.Log("[SHOT] " + n); }
            if (dir.TrimEnd('/', '\\').EndsWith("extras"))
            {   // ba buổi trong ngày, bảng giải, kết quả (không đụng dữ liệu người chơi)
                Size(1280, 720); inCup = false; Lang.Set("vi"); hud.RefreshOptions();
                // chuỗi chạy về: mỗi pha 12 khung, cắt quanh người đang xoay
                watch = true; court = 2; tod = 1; NewMatch(false, 5); Go("play"); hud.canvas.enabled = false; int got = 0; float cool = 0;
                for (int f = 0; f < 60 * 150 && got < 4; f++)
                {
                    yield return null; cool -= Time.deltaTime; int w = turned[0] ? 0 : turned[1] ? 1 : got > 1 && sim.agents[0].vel.magnitude > 1.8f ? 0 : -1; if (w < 0 || cool > 0 || sim.phase != Phase.Rally) continue;
                    for (int n = 0; n < 12; n++) { var sp = cam.WorldToViewportPoint(new Vector3(sim.agents[w].pos.x, 0.9f, sim.agents[w].pos.y)); Snap($"run{got}_{n:00}_{Mathf.RoundToInt(sp.x * 1280)}_{Mathf.RoundToInt((1 - sp.y) * 720)}"); for (int q = 0; q < 3; q++) yield return null; }
                    got++; cool = 3;
                }
                hud.canvas.enabled = true; for (int f = 0; f < 30; f++) yield return null; Snap("watch"); hud.Result(true, 11, 8, 4, 14, 9, 30 * 3.6f, 31, Team(0)); Go("result"); for (int f = 0; f < 60; f++) yield return null; Snap("watchres"); hud.BeginPick(4, true); Go("pick"); for (int f = 0; f < 10; f++) yield return null; Snap("watchpick"); watch = false;
                for (int v = 1; v < 3; v++) { tod = v; court = v; NewMatch(true); Go("play"); hud.canvas.enabled = false; for (int f = 0; f < 60; f++) yield return null; Snap("v" + v); hud.canvas.enabled = true; }
                court = 0;
                tod = 0; NewMatch(true); Go("menu"); for (int f = 0; f < 20; f++) yield return null; Snap("menu");
                cup = Cup.New(1, 2, new System.Random(4)); cup.Win(7, 4); inCup = true; NewMatch(true); hud.ShowCup(cup); Go("cup"); for (int f = 0; f < 20; f++) yield return null; Snap("cup");
                Faces(); hud.BeginPick(2); Go("pick"); for (int f = 0; f < 20; f++) yield return null; Snap("pick2");
                for (int m = 0; m < 4; m++) { if (m == 3) Confetti.Burst(transform, 9); hud.Result(m > 1, 11, 7, m, 6, 5, 21.4f * 3.6f, 14); Go("result"); for (int f = 0; f < 90; f++) yield return null; Snap("result" + m); }
#if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
#endif
                yield break;
            }
#if UNITY_EDITOR
            if (dir.TrimEnd('/', '\\').EndsWith("quarrel")) { Size(1400, 640); yield return Quarrel(Snap); UnityEditor.EditorApplication.Exit(0); yield break; }
            if (dir.Contains("ui_"))
            {   // mọi trang menu: -shots .../ui_p (dọc) hoặc ui_l (ngang); PACK là dữ liệu mẫu, UILANG là tiếng
                bool up = dir.Contains("ui_p"); Size(up ? 620 : 1280, up ? 1340 : 600); Lang.Set(System.Environment.GetEnvironmentVariable("UILANG") ?? "en"); hud.RefreshOptions(); var pk = System.Environment.GetEnvironmentVariable("PACK"); if (!string.IsNullOrEmpty(pk)) Demo(pk); when = new System.DateTime(2027, 7, 1); Go("menu"); NewMatch(true); Go("menu"); hud.HideMessage();
                foreach (var a in (System.Environment.GetEnvironmentVariable("PAGES") ?? "menu,career,practice,tasks,medals,league,daily,duo,settings,language,help,me,supers,shop,coach,prolist,play,cup,one,club,skillhelp").Split(',')) { if (a != "menu") Act(a); for (int f = 0; f < 70; f++) yield return null; foreach (var q in hud.GetComponentsInChildren<Transform>(true)) q.gameObject.layer = 5; Canvas.ForceUpdateCanvases(); yield return null; Snap(a); if (screen != "menu") Act("menu"); yield return null; }
                UnityEditor.EditorApplication.Exit(0); yield break;
            }
            if (dir.TrimEnd('/', '\\').EndsWith("faces")) { Size(300, 330); hud.canvas.enabled = false; yield return Expressions(Snap); UnityEditor.EditorApplication.Exit(0); yield break; }
            if (dir.TrimEnd('/', '\\').EndsWith("motion")) { if (System.Environment.GetEnvironmentVariable("MOTION") == "nine") Size(420, 500); else Size(250, 300); hud.canvas.enabled = false; yield return Motion(Snap); UnityEditor.EditorApplication.Exit(0); yield break; }
#endif
            if (dir.TrimEnd('/', '\\').EndsWith("serves"))
            {   // cận cảnh từng kiểu giao và từng trò khởi động
                Size(300, 340); hud.canvas.enabled = false; int sd = 1;
                for (int st = 0; st < 4; st++)
                {
                    do NewMatch(false, sd++); while (!sim.HumanServing); Go("play"); lastPrep = 9; int n = 0; bool rel = false; float k = -1;
                    for (int f = 0; f < 300 && n < 34; f++)
                    {
                        sim.Server.serveStyle = (ServeStyle)st; var inp = HumanInput.None; if (sim.phaseTime > 1.7f && !rel && sim.phase == Phase.ServePrep) { rel = true; inp.released = 0; inp.power = 0.6f; }
                        scripted = inp; yield return null; if (st < 3 && sim.phaseTime < 0.05f) ritual = st;
                        var g = sim.agents[0]; bool pre = st < 3 && sim.phase == Phase.ServePrep && !g.swinging && sim.phaseTime > 0.45f && n < 12; if (g.swinging && k < 0) { k = 0; n = 12; }
                        if (!(pre && f % 6 == 0 || k >= 0 && f % 4 == 0)) continue;
                        var at = new Vector3(g.pos.x, 0.95f, g.pos.y); cam.fieldOfView = 34; cam.transform.position = at + new Vector3(2.9f, 0.5f, 2.6f); cam.transform.LookAt(at); Snap($"s{st}_{n++:00}");
                    }
                }
#if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
#endif
                yield break;
            }
            Size(938, 868); for (int i = 0; i < 200; i++) yield return null; Snap("menu");
            NewMatch(false, 11); Go("play"); autoRun = true; hold = 0; int taken = 0; float lastSnap = 0; int btnSel = 0; bool ringShot = false, swingShot = false, serveShot = false, faultShot = false;
            for (int f = 0; f < 60 * 90 && taken < 9; f++)
            {
                var inp = HumanInput.None; bool inc = sim.phase == Phase.Rally && sim.responder == 0 && sim.rules.lastTeam == 1, sv = sim.HumanServing && sim.phaseTime > 1.6f && sim.phaseTime % 1.2f < 0.6f;
                if (inc || sv) { if (hold == 0) btnSel = (btnSel + 1) % 2; hold += 1 / 60f; inp.held = btnSel; inp.power = Mathf.Clamp01(hold); } else if (hold > 0) { inp.released = btnSel; inp.power = Mathf.Clamp01(hold); hold = 0; }
                scripted = inp; hud.Charge(inp.held, inp.power); yield return null; float now = f / 60f;
                if (!serveShot && sim.HumanServing && inp.held >= 0 && hold > 0.3f) { serveShot = true; taken++; Snap("serve"); }
                else if (!ringShot && ring.gameObject.activeSelf && sim.rules.hitCount >= 4) { ringShot = true; taken++; lastSnap = now; Snap("ring"); }
                else if (!swingShot && sim.agents[0].swinging && sim.agents[0].contactIn < 0.03f && sim.rules.hitCount > 3) { swingShot = true; taken++; Snap("contact"); var k = cam.transform.position; var q = cam.transform.rotation; float fv = cam.fieldOfView; var a = rigs[0].transform.TransformPoint(Vector3.zero); a = new Vector3(sim.agents[0].pos.x, 1, sim.agents[0].pos.y); cam.fieldOfView = 34; cam.transform.position = a + new Vector3(1.6f, 0.7f, -4.0f); cam.transform.LookAt(a); Snap("close_back"); var b = new Vector3(sim.agents[2].pos.x, 1, sim.agents[2].pos.y); cam.transform.position = b + new Vector3(-1.2f, 0.6f, -3.9f); cam.transform.LookAt(b); Snap("close_front"); cam.transform.SetPositionAndRotation(k, q); cam.fieldOfView = fv; }
                else if (!faultShot && sim.phase == Phase.PointOver && sim.phaseTime > 0.8f) { faultShot = true; taken++; Snap("point"); }
                else if (sim.phase == Phase.Rally && sim.rules.hitCount >= 5 && now - lastSnap > 1.7f) { lastSnap = now; taken++; Snap("rally" + taken); }
            }
            Size(1560, 720); yield return null; yield return null; yield return null; Snap("phone_land"); Size(540, 1170); yield return null; yield return null; yield return null; Snap("phone_port");
            Debug.Log("[SHOT] done");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }
    }
}
