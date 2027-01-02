using System.Collections.Generic;
using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Chơi với bạn qua mạng: một chọi một, đánh đôi khác đội hoặc cùng đội, chỗ trống do máy đánh. Người mở phòng (host) tính trận, người vào phòng nhận ảnh chụp và vẽ lại; ai cũng thấy mình ở phía gần.
    public partial class Game
    {
        Link link; string room, key, asking; int seat, serial, netGot; bool host, peer, begun, again, theirs, gone; float retryAt, lostAt = -1, pingAt, rtt; NetStart deal; NetCard foe = new NetCard(); Playback film; readonly Queue<(HumanInput, float)> foeQ = new Queue<(HumanInput, float)>(); HumanInput foeIn = HumanInput.None; readonly List<SimEvent> evs = new List<SimEvent>(); float dealtAt; float heardAt, askedAt, frameAt; Pacer pace = new Pacer(); HumanInput lastIn; readonly float[] chatT = new float[4]; readonly string[] chat = new string[4]; float chatNext;
        int epoch; float pongAt, tickAt, foeAt, startAt, savedAt; bool foeSeen; float noteT;   // epoch: lần đổi máy tính trận thứ mấy, số lớn hơn là thật
        bool Online => sp == Sp.Online && !demo; int netKind = -1; int NetKind => netKind >= 0 ? netKind : netKind = Mathf.Clamp(PlayerPrefs.GetInt("netkind", 0), 0, Wire.Kinds - 1);
        /// Bạn ở máy bên kia đứng chỗ nào trên sân của mình.
        int Pal => Wire.GuestSeat(deal.kind); bool Bot(int seat) => Online && deal.kind != Wire.Single && seat != 0 && seat != Pal; bool AutoRun => autoRun || Online;
        /// Đến lượt bạn giao, không phải người ở máy bên kia.
        bool MyServe => sim.HumanServing && (!Online || sim.Server.id == 0);
        static float Clock => Time.realtimeSinceStartup; const float GiveUp = 60;

        bool NetAct(string a)
        {
            if (a.StartsWith("netkind:")) { int n = a[8] - '0'; if (n >= Wire.Kinds) hud.Toast(Lang.T("Four real players on one court. Coming soon!"), 3); else { netKind = n; PlayerPrefs.SetInt("netkind", n); hud.NetKind(n); } return true; }
            if (a.StartsWith("code:")) { NetOpen("join|" + Wire.Version + "|" + a.Substring(5)); hud.RoomNote("Connecting…", false); return true; }
            if (a.StartsWith("say:")) { int n = Mathf.Clamp(a[4] - '0', 0, Hud.Says.Length - 1); if (!Online || Clock < chatNext) return true; chatNext = Clock + 1.5f; Chat(0, n); Tell(Wire.Pack(Wire.Emote, w => w.Write((byte)n))); return true; }
            switch (a)
            {
                case "online": Leave(); if (link != null) NetBye(); hud.ShowOnline(NetKind); Go("online"); return true;
                case "makeroom": NetOpen("new|" + Wire.Version); hud.RoomNote("Connecting…", false); return true;
                case "invite": if (room == null) return true; if (!Phone.Invite(string.Format(Lang.T("Play pickleball with me! Room code: {0}"), room), GameConfig.SiteUrl + "?room=" + room)) hud.Toast(Lang.T("Copied. Send it to your friend."), 2.5f); return true;
                case "netagain": if (gone || again) return true; again = true; Tell(Wire.Pack(Wire.Again)); hud.AgainWait(); if (theirs && host) Deal(); return true;
                case "pause": if (!Online) return false; AskLeave(); return true;
            }
            return false;
        }
        void AskLeave() { if (gone) { Act("menu"); return; } hud.Ask(Lang.T("Leave the match?"), Lang.T("An AI will take your place."), "Keep playing", "Leave", null, () => Act("menu"), "duel"); }

        // ---------- Đường nối ----------
        void NetOpen(string first) { NetBye(); gone = false; asking = first; askedAt = Clock; link = new Link(GameConfig.RoomUrl); }
        /// Rời phòng, báo cho bạn biết rồi đóng đường nối.
        void NetBye() { if (key != null) Forget(); if (link != null) { if (link.Now == Link.State.On) link.Send("bye"); link.Close(); } link = null; room = key = asking = null; begun = peer = again = theirs = false; lostAt = -1; film = null; foeQ.Clear(); foeIn = HumanInput.None; serial = 0; netGot = 0; epoch = 0; }
        void Tell(byte[] b) { if (link != null && link.Now == Link.State.On && key != null) link.Send(b); }
        NetCard MyCard() { var c = new NetCard { who = youAre, wear = (int[])prog.wear.Clone() }; System.Array.Copy(prog.me.v, c.me.v, Persona.Fields); return c; }

        void NetTick()
        {
            if (link == null) return; if (Clock - tickAt > 1) { pongAt = Clock - 3; heardAt = foeAt = Clock; film?.Begin(Clock); } tickAt = Clock;   // vừa mở lại game: tính thời gian im lặng từ bây giờ
            var l = link; while (link == l && l.Next(out var t, out var b)) { if (t != null) NetWord(t); else NetData(b); } if (link != l) return; float now = Clock;
            if (l.Now == Link.State.On) { if (asking != null) { l.Send(asking); asking = null; pongAt = now; } if (now > pingAt) { pingAt = now + 2; l.Send("ping|" + Mathf.RoundToInt(now * 1000) % 10000000); } if (key != null && now - pongAt > 8) l.Close(); if (begun && now - savedAt > 30 && sim.phase != Phase.MatchOver) Keepsake(); }
            if (l.Now == Link.State.Lost || l.Now == Link.State.Opening && now - askedAt > 10)
            {
                l.Close(); if (key == null) { link = null; asking = null; hud.RoomNote("No internet connection, or the server is busy. Please try again.", true); return; }
                if (lostAt < 0) { lostAt = now; retryAt = now + 0.3f; peer = false; } if (now - lostAt > GiveUp) { NetGone(); return; } if (now < retryAt) return; retryAt = now + 2; askedAt = now; asking = $"back|{Wire.Version}|{room}|{seat}|{key}"; link = new Link(GameConfig.RoomUrl);
            }
        }
        void NetWord(string t)
        {
            var a = t.Split('|'); switch (a[0])
            {
                case "pong": { pongAt = Clock; float d = Mathf.RoundToInt(Clock * 1000) % 10000000 - int.Parse(a[1]); if (d >= 0) rtt = Mathf.Lerp(rtt, d, rtt == 0 ? 1 : 0.3f); break; }
                case "room": room = a[1]; key = a[2]; seat = 0; host = true; sfx.Chime(); hud.Room(room, VenueName() + "  ·  " + points + " " + Lang.T("points") + "  ·  " + Lang.T(Hud.KindNames[NetKind])); break;
                case "in": room = a[1]; key = a[2]; seat = 1; host = false; break;
                case "back": lostAt = -1; if (!begun && a[1] != "1") { NetBye(); hud.RoomNote("That match is over.", true); break; } Met(a[1] == "1"); break;
                case "peer": Met(a[1] == "1"); break;
                case "left": NetGone(); break;
                case "no": if (key != null) { NetGone(); break; } link?.Close(); link = null; hud.RoomNote(a[1] == "none" ? "There is no room with this code." : a[1] == "full" ? "This room is already full." : a[1] == "old" ? "Update the game to play with this friend." : a[1] == "ahead" ? "Your friend needs to update the game." : "Too many tries. Please wait a minute.", true); break;
            }
        }
        string VenueName() => Lang.T(BeachWorld.Venues[court]);
        /// Bạn vừa nối vào hoặc vừa nối lại: gửi lại những gì có thể đã rơi mất.
        void Met(bool on) { peer = on; heardAt = Clock; if (on) foeAt = Clock; film?.Begin(Clock); if (!on) return; if (!host && !begun) Tell(Wire.PackHello(MyCard())); if (host && begun) Tell(Wire.PackStart(deal)); if (again) Tell(Wire.Pack(Wire.Again)); }
        void NetData(byte[] b)
        {
            if (b.Length == 0) return; heardAt = Clock;
            try
            {
                switch (b[0])
                {
                    case Wire.Frame: if (!host && begun && film != null) film.Add(Wire.ReadFrame(b), Clock); else if (host && begun && Clock - startAt > 1) { startAt = Clock; Tell(Wire.PackStart(deal)); } break;   // bên kia chưa biết máy này đã nhận trận
                    case Wire.Input: if (host && begun && foeQ.Count < 90) { foeAt = Clock; foeSeen = true; foeQ.Enqueue((Wire.ReadInput(b, out float seen, deal.kind), seen)); pace.Heard(Clock - dealtAt, seen); } break;
                    case Wire.Hello: if (host && !begun) { foe = Wire.ReadHello(b); Deal(); } break;
                    case Wire.Start: { var s = Wire.ReadStart(b); if (s.epoch < epoch || s.epoch == epoch && host) break; bool same = begun && s.serial == netGot; if (same && (s.epoch == epoch || sim.phase == Phase.MatchOver)) break; host = false; epoch = s.epoch; if (same) { Follow(s); break; } netGot = s.serial; deal = s; foe = s.card; NetPlay(); } break;
                    case Wire.Again: if (theirs) break; theirs = true; if (again) { if (host) Deal(); } else if (screen == "result") { sfx.Chime(); hud.Toast(Lang.T("Your friend wants to play again!"), 4); } break;
                    case Wire.Emote: if (b.Length > 1 && Online) Chat(Pal, Mathf.Min(b[1], Hud.Says.Length - 1)); break;
                }
            }
            catch (System.Exception e) { Debug.Log("[NET] gói lạ: " + e.Message); }   // gói hỏng thì bỏ qua, không làm sập trận
        }
        int[] PickBots() { var o = new List<int>(); for (int i = 0; i < GameConfig.Roster.Length; i++) if (!GameConfig.Roster[i].alt && i != youAre && i != foe.who) o.Add(i); var r = new int[2]; for (int k = 0; k < 2; k++) { int n = Random.Range(0, o.Count); r[k] = o[n]; o.RemoveAt(n); } return r; }
        void Deal() { bool first = !begun; deal = new NetStart { epoch = epoch, kind = first ? NetKind : deal.kind, bots = PickBots(), serial = serial = serial % 250 + 1, court = first ? court : deal.court, time = first ? tod : deal.time, target = first ? points : deal.target, card = MyCard() }; netGot = serial; Tell(Wire.PackStart(deal)); NetPlay(); }
        void NetPlay()
        {
            StopAllCoroutines(); begun = true; again = theirs = false; foeQ.Clear(); foeIn = HumanInput.None; evs.Clear(); dealtAt = Clock; frameAt = 0; pace = new Pacer(); heardAt = foeAt = startAt = Clock; foeSeen = false; System.Array.Clear(chat, 0, 4); GameConfig.Rival = foe.me; Fresh(Sp.Online); one = deal.kind == Wire.Single; int them = foe.who == Persona.Id ? Persona.Foe : foe.who, b0 = deal.bots[0], b1 = deal.bots[1]; cast = deal.kind == Wire.Mates ? new[] { youAre, them, b0, b1 } : host ? new[] { youAre, b0, them, b1 } : new[] { youAre, b1, them, b0 }; if (one) for (int k = 1; k < 4; k += 2) cast[k] = Spare(k / 2);
            NewMatch(false); if (!host) { film = new Playback(); film.Begin(Clock); sim.phaseTime = 0; } else sim.onEvent = Lead; Keepsake(); Go("play"); hud.Chats(true); sfx.Whistle(); if (!one && deal.serial == 1) hud.Toast(Lang.T(Hud.KindHelp[deal.kind]), 5); if (tips == 0 || !PlayerPrefs.HasKey("welcome")) Greeted();
        }
        /// Báo chuyện của bạn kia, nhường chỗ cho nó trước mẹo chơi.
        void Note(string s, float t) { noteT = Clock + t; hud.Toast(Lang.T(s), t); }
        void Lead(SimEvent e) { evs.Add(e); OnEvent(e); }
        /// Máy tính trận im lặng quá lâu: máy này tính tiếp, bạn kia quay lại thì vào như khách.
        void TakeOver()
        {
            host = true; epoch++; serial = deal.serial; var b = deal.bots; if (deal.kind == Wire.Rivals) b = new[] { b[1], b[0] }; deal = new NetStart { epoch = epoch, serial = deal.serial, kind = deal.kind, court = deal.court, time = deal.time, target = deal.target, bots = b, card = MyCard() };
            film = null; foeQ.Clear(); foeIn = HumanInput.None; evs.Clear(); dealtAt = startAt = Clock; frameAt = 0; foeAt = -99; foeSeen = true; pace = new Pacer(); acc = 0; sim.Inherit(); sim.onEvent = Lead; hud.HideMessage(); trail.Clear(); Tell(Wire.PackStart(deal));
        }
        /// Vừa quay lại thì bạn kia đã tính trận tiếp rồi: theo hình của bạn, vẫn đứng chỗ cũ.
        void Follow(NetStart s) { deal = s; foe = s.card; film = new Playback(); film.Begin(Clock); foeQ.Clear(); foeIn = HumanInput.None; evs.Clear(); acc = 0; sim.StandIn(false); sim.onEvent = OnEvent; hud.HideMessage(); trail.Clear(); }

        // Nhớ chỗ ngồi để lỡ game bị tắt hẳn thì mở lại vẫn vào tiếp được trận.
        const string Seat = "netback"; static long Unix => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        void Keepsake() { savedAt = Clock; if (key == null) return; PlayerPrefs.SetString(Seat, $"{room}|{seat}|{key}|{Unix}"); PlayerPrefs.Save(); }
        static void Forget() { if (!PlayerPrefs.HasKey(Seat)) return; PlayerPrefs.DeleteKey(Seat); PlayerPrefs.Save(); }
        bool OfferBack()
        {
            var a = PlayerPrefs.GetString(Seat, "").Split('|'); if (a.Length != 4 || !long.TryParse(a[3], out long t) || Unix - t > 600 || Unix < t - 60) { Forget(); return false; }
            void Yes() { Act("online"); gone = false; room = a[0]; seat = a[1] == "1" ? 1 : 0; key = a[2]; host = false; epoch = -1; askedAt = Clock; asking = $"back|{Wire.Version}|{room}|{seat}|{key}"; link = new Link(GameConfig.RoomUrl); hud.RoomNote("Reconnecting…", false); }
            if (Page.Room().ToString() == a[0]) Yes(); else hud.Ask(Lang.T("Go back to your match?"), Lang.T("An AI is playing in your place."), "Go back", "No, thanks", Yes, Forget, "duel"); return true;
        }

        /// Bạn bấm rời phòng hoặc mất mạng quá lâu: đang đánh dở thì máy đánh thay tới hết trận.
        void NetGone()
        {
            bool mine = link == null || link.Now != Link.State.On, inRoom = begun, done = sim != null && Online && sim.phase == Phase.MatchOver; NetBye(); gone = true; if (!inRoom) { if (screen == "online") { hud.ShowOnline(NetKind); hud.RoomNote("The room was closed. Please make a new one.", true); } return; }
            if (!Online) return; if (done) { hud.Toast(Lang.T("Your friend has left"), 3); hud.NoAgain(); return; }
            if (!host) TakeOver(); hud.Chats(false); Note(mine ? "No connection. An AI takes your friend's place." : "Your friend has left. An AI takes their place.", 4);
        }

        // ---------- Trong trận ----------
        void Chat(int who, int n) { chat[who] = Hud.Says[n]; chatT[who] = Clock + 2.6f; if (who != 0) sfx.Tick(); }
        void ChatShow() { for (int i = 0; i < 4; i++) { bool on = Online && chat[i] != null && Clock < chatT[i] && (screen == "play"); hud.Say(i, on ? Lang.T(chat[i]) : null, on ? cam.WorldToViewportPoint(rigs[i].b[HumanBuilder.Head].position + Vector3.up * 0.36f) : default); } }
        bool Offline => !gone && (link == null || link.Now != Link.State.On || lostAt >= 0);   // nối lại rồi nhưng chưa được xếp về chỗ cũ thì vẫn là đang mất mạng
        /// Bạn kia đang thật sự chơi: nút bấm vẫn tới đều.
        bool FoeHere => !gone && Clock - foeAt < (peer ? 1.6f : 0.8f);
        bool NetWaiting => !gone && (Offline || (host ? !foeSeen && peer && Clock - dealtAt < 8 : film == null || film.Silent(Clock) > 1.2f));
        void FriendSeat()
        {
            if (sim.phase == Phase.MatchOver) return; bool here = FoeHere;
            if (!here && !sim.Filled) { sim.StandIn(true); foeQ.Clear(); foeIn = HumanInput.None; if (!gone) Note("Your friend lost connection. An AI fills in until they are back.", 4); }
            else if (here && sim.Filled) { foeQ.Clear(); if (!sim.CanHandBack) return; sim.StandIn(false); sfx.Chime(); Note("Your friend is back!", 2.5f); }
        }
        void NetStep()
        {
            var inp = scripted ?? ReadInput(); var none = HumanInput.None; FilmPads(ref inp, ref none); hud.Swiping(SwipeNow); sim.autoRun = true; bool wait = NetWaiting && sim.phase != Phase.MatchOver; hud.NetState(wait ? (!Offline ? "Waiting for your friend…" : "Reconnecting…") : null, rtt); float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (!host && !gone && !Offline && film != null && sim.phase != Phase.MatchOver && Clock - pongAt < 3.5f && film.Silent(Clock) > (!film.Any ? 8 : peer ? 2.5f : 1.2f)) TakeOver();
            if (host) HostStep(ref inp, dt, wait); else { GuestSend(inp); sim.Press(inp); sim.PressTick(dt); if (film != null && !gone) { film.Run(sim, Clock, dt, OnEvent); acc = 0; Remember(); } }
            Present(); hud.Wind(0, 0); Tips(inp); ChatShow(); Slow(); Time.timeScale = 1;
        }
        void HostStep(ref HumanInput inp, float dt, bool wait)
        {
            if (wait) { acc = 0; Remember(); return; } FriendSeat(); float now = Clock - dealtAt; acc += dt * pace.Next(sim, now, dt);
            while (acc >= MatchSim.Dt)
            {
                acc -= MatchSim.Dt; if (foeQ.Count > 0) { float shown; (foeIn, shown) = foeQ.Dequeue(); pace.Gate(ref foeIn, shown); } pace.Free(ref foeIn); Remember(); sim.Step(inp, foeIn); inp.released = foeIn.released = -1;
                if (evs.Count > 0) Snap(now);
            }
            if (now - frameAt > 0.031f) Snap(now);
        }
        void Snap(float now) { if (sim.Filled && !FoeHere && now - frameAt < 0.5f) { evs.Clear(); return; } frameAt = now; Tell(Wire.PackFrame(sim, now, evs, heldBtn >= 0, foeIn.held >= 0, pace.rate, pace.lag)); evs.Clear(); }
        float inAt;
        /// Gửi ngay khi thả tay; còn lại 20 tới 30 lần một giây, kèm mốc hình đang thấy để máy bên kia biết độ trễ.
        void GuestSend(HumanInput i)
        {
            bool now = i.released >= 0 || i.held != lastIn.held, diff = (i.steer - lastIn.steer).sqrMagnitude > 0.0004f || (i.aim - lastIn.aim).sqrMagnitude > 0.0004f || i.held >= 0 && Mathf.Abs(i.power - lastIn.power) > 0.01f; if (!now && Clock - inAt < (diff ? 0.033f : 0.05f)) return; inAt = Clock; lastIn = i; Tell(Wire.PackInput(i, film != null ? film.at : 0));
        }
        /// Mở game bằng đường link mời thì vào thẳng phòng.
        void RoomLink() { if (OfferBack()) return; int r = Page.Room(); if (r < 100000 || r > 999999) return; Act("online"); Act("code:" + r); }
        void FinishNet(bool win)
        {
            int a = sim.rules.score[0], b = sim.rules.score[1], pay = win ? 20 : 8; if (win) Confetti.Burst(transform, 7); prog.coins += pay; prog.Count(win, smashes, winners, sim.longestRally, Mathf.RoundToInt(fastest * 3.6f), false); prog.Track(Task.Play, 1); if (win) prog.Track(Task.Win, 1); prog.Track(Task.Smash, smashes); prog.Track(Task.Winner, winners); prog.Track(Task.Rally, sim.longestRally); Keep();
            hud.Result(win, a, b, 0, smashes, winners, fastest * 3.6f, sim.longestRally); hud.After(null, "Play again", "netagain"); if (gone) hud.NoAgain(); Forget(); Prize(pay, MatchExp(win)); StartCoroutine(ResultSoon());
        }
    }
}
