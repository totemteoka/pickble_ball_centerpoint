using System;
using System.Collections.Concurrent;
using System.Text;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using System.Net.WebSockets;
using System.Threading;
using Job = System.Threading.Tasks.Task;   // trong game đã có Task là nhiệm vụ ngày
#endif

namespace Pickle
{
    /// Một đường nối tới máy chủ phòng đấu. Đứt thì bỏ đi, mở đường mới.
    public class Link
    {
        public enum State { Opening, On, Lost }
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int Net_Open(string url);
        [DllImport("__Internal")] static extern int Net_State(int id);
        [DllImport("__Internal")] static extern void Net_Text(int id, string s);
        [DllImport("__Internal")] static extern void Net_Bytes(int id, byte[] p, int n);
        [DllImport("__Internal")] static extern int Net_Next(int id, byte[] p, int max);
        [DllImport("__Internal")] static extern void Net_Close(int id);
        readonly int id; readonly byte[] buf = new byte[20000];
        public Link(string url) => id = Net_Open(url);
        public State Now { get { int s = Net_State(id); return s == 0 ? State.Opening : s == 1 ? State.On : State.Lost; } }
        public void Send(string s) => Net_Text(id, s); public void Send(byte[] b) => Net_Bytes(id, b, b.Length); public void Close() => Net_Close(id);
        /// Byte đầu do trang web thêm vào: 0 là chữ, 1 là gói số.
        public bool Next(out string text, out byte[] data) { text = null; data = null; int n = Net_Next(id, buf, buf.Length); if (n <= 0) return false; if (buf[0] == 0) text = Encoding.UTF8.GetString(buf, 1, n - 1); else { data = new byte[n - 1]; Array.Copy(buf, 1, data, 0, n - 1); } return true; }
#else
        readonly ConcurrentQueue<(string, byte[])> inbox = new ConcurrentQueue<(string, byte[])>(); readonly ConcurrentQueue<(string, byte[])> outbox = new ConcurrentQueue<(string, byte[])>(); readonly SemaphoreSlim more = new SemaphoreSlim(0); readonly CancellationTokenSource stop = new CancellationTokenSource(); volatile int state;
        public Link(string url) { Job.Run(() => Live(url)); }
        public State Now => (State)state;
        public void Send(string s) { outbox.Enqueue((s, null)); more.Release(); } public void Send(byte[] b) { outbox.Enqueue((null, b)); more.Release(); } public void Close() { state = 2; stop.CancelAfter(400); }   // chờ một chút cho lời chào kịp đi
        public bool Next(out string text, out byte[] data) { bool ok = inbox.TryDequeue(out var m); (text, data) = m; return ok; }
        async Job Live(string url)
        {
            using (var ws = new ClientWebSocket()) try
            {
                ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(12); using (var late = CancellationTokenSource.CreateLinkedTokenSource(stop.Token)) { late.CancelAfter(9000); await ws.ConnectAsync(new Uri(url), late.Token).ConfigureAwait(false); }
                if (state == 0) state = 1; var talk = Job.Run(() => Talk(ws)); var buf = new byte[20000];
                while (ws.State == WebSocketState.Open)
                {
                    int n = 0; WebSocketReceiveResult r; do { r = await ws.ReceiveAsync(new ArraySegment<byte>(buf, n, buf.Length - n), stop.Token).ConfigureAwait(false); n += r.Count; } while (!r.EndOfMessage && n < buf.Length);
                    if (r.MessageType == WebSocketMessageType.Close) break; if (r.MessageType == WebSocketMessageType.Text) inbox.Enqueue((Encoding.UTF8.GetString(buf, 0, n), null)); else { var b = new byte[n]; Array.Copy(buf, b, n); inbox.Enqueue((null, b)); }
                }
            }
            catch (Exception e) { if (!stop.IsCancellationRequested) Debug.Log("[NET] " + e.GetBaseException().Message); }
            state = 2; stop.Cancel();
        }
        async Job Talk(ClientWebSocket ws)
        {
            try { while (true) { await more.WaitAsync(stop.Token).ConfigureAwait(false); if (!outbox.TryDequeue(out var m)) continue; bool t = m.Item1 != null; await ws.SendAsync(new ArraySegment<byte>(t ? Encoding.UTF8.GetBytes(m.Item1) : m.Item2), t ? WebSocketMessageType.Text : WebSocketMessageType.Binary, true, stop.Token).ConfigureAwait(false); } }
            catch { state = 2; stop.Cancel(); }
        }
#endif
    }
}
