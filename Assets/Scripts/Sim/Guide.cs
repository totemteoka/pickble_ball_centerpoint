using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    /// Dẫn người mới đi qua những phần chính, mỗi bước một phần thưởng; xong hết thì không hiện nữa.
    public static class Guide
    {
        public class Step { public string text, go; public int coins; public int num; public Func<Progress, bool> done; }
        static Step S(string text, string go, int coins, Func<Progress, bool> done, int num = 0) => new Step { text = text, go = go, coins = coins, done = done, num = num };
        public static readonly Step[] Steps =
        {
            S("Create your player", "me", 40, p => p.me.made), S("Win the first stage", "career", 60, p => p.stars.Any(s => (s & 1) != 0)), S("Take a lesson with the coach", "coach", 60, p => p.lesson.Sum() > 0),
            S("Get your first gear", "shop", 60, p => p.owned.Count > 0), S("Reach level {0}", "career", 100, p => p.Level >= Growth.Club, Growth.Club), S("Open your own club", "club", 150, p => p.club.seen > 0),
        };
        public static int Count => Steps.Length;
    }

    public partial class Progress
    {
        public int guide;   // đã nhận thưởng tới bước nào
        public Guide.Step Next => guide < Guide.Count ? Guide.Steps[guide] : null;
        public bool NextReady => Next != null && Next.done(this);
        public int TakeStep() { if (!NextReady) return 0; int c = Next.coins; guide++; coins += c; return c; }
        /// Ai đã chơi nhiều từ bản trước thì không cần dẫn nữa.
        bool Seasoned => ClubOpen || StarSum >= 6 || total[0] >= 10;
    }

    /// Lời nhắc quay lại: nói đúng thứ đang chờ người đó, ba ngày ba câu khác nhau.
    public static class Nudge
    {
        public static readonly int[] Days = { 1, 3, 7 };
        public static string[] Say(Progress p, int today)
        {
            var l = new List<string>(); if (p.club.kid != null) l.Add("Your student is waiting for a lesson."); if (p.club.seen > 0) l.Add("Your club has money waiting for you."); if (p.dailyDay == today && p.dailyRun > 1) l.Insert(0, "Keep your challenge streak going!");
            if (p.Next != null) l.Add("Your next step is waiting, with a prize."); if (p.season.round > 0 && !p.season.Over) l.Add("Your league team needs you."); l.Add("Today's challenge is ready."); l.Add("Your partner is waiting on the court."); l.Add("Fancy a quick match?"); return l.Take(Days.Length).ToArray();
        }

        public const int Most = 7; const int Ahead = 45;   // đặt hẹn cho 45 ngày tới, nhiều nhất bảy lời nhắc
        /// Lịch nhắc sau khi rời game: lời nhắc thường và ngày có sự kiện. Mỗi ngày một lời, sự kiện thay lời nhắc thường. what là tên sự kiện, rỗng nếu không có.
        public static List<(int day, string say, string what)> Plan(Progress p, int today, DateTime now)
        {
            var say = Say(p, today); var d = new SortedDictionary<int, (string, string)>(); for (int i = 0; i < Days.Length; i++) d[Days[i]] = (say[i], "");
            for (int i = 1; i <= Ahead && d.Count < Most; i++)
            {
                var t = now.Date.AddDays(i); Festival f = Festival.At(t), was = Festival.At(t.AddDays(-1)), next = Festival.At(t.AddDays(1));
                if (f.kind != Fest.None && f.id != was.id) d[i] = ("{0} starts today. Win a new outfit!", Festival.Names[(int)f.kind]);
                else if (f.kind != Fest.None && f.id != next.id && p.festId == f.id && p.festPts > 0 && p.festGot != 7) d[i] = ("Last day of {0}. Collect your prizes!", Festival.Names[(int)f.kind]);
                else if (t.Day == 1) d[i] = ("A new league season starts today.", "");
            }
            return d.Select(x => (x.Key, x.Value.Item1, x.Value.Item2)).ToList();
        }
    }

    /// Theo dõi độ mượt lúc đang đánh và hạ dần độ nặng của hình khi máy không theo kịp.
    public class Tuner
    {
        public const int Low = 3; const float Window = 4, Settle = 1.5f, Hitch = 0.25f;
        public int tier; public bool done; public float last; readonly float want; int from, bad; float time, first, rest = 3; int frames; bool slow;
        public Tuner(int tier, float target = 60) { this.tier = from = tier; want = target * 0.82f; done = tier >= Low; }
        /// Mỗi khung hình gọi một lần; trả về true khi vừa đổi mức.
        public bool Frame(float dt)
        {
            if (done || dt <= 0) return false; bool was = slow; slow = dt > Hitch; if (slow && !was) return false;   // khựng một nhịp thì bỏ qua, chậm liền nhau mới là máy yếu
            if (rest > 0) { rest -= dt; return false; }
            time += dt; frames++; if (time < Window) return false; float fps = last = frames / time; time = 0; frames = 0;
            if (fps >= want) { bad = 0; return false; } if (++bad < 2) return false; bad = 0; if (first == 0) first = fps; rest = Settle;
            if (tier < Low) { tier++; return true; }
            done = true; if (fps > first * 1.15f) return false; tier = from; return true;   // giảm hình mà không mượt hơn: máy đang tự ghìm tốc độ, trả hình đẹp lại
        }
    }
}
