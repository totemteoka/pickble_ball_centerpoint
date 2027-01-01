using System.Linq;
using NUnit.Framework;

namespace Pickle.Tests
{
    public class GuideTests
    {
        [Test] public void StepsPayOnceInOrder()
        {
            var p = new Progress(); Assert.AreEqual(0, p.TakeStep()); p.owned.Add("2.0"); Assert.IsFalse(p.NextReady);   // làm trước bước sau thì chưa được nhận
            p.me.made = true; Assert.AreEqual(Guide.Steps[0].coins, p.TakeStep()); Assert.AreEqual(0, p.TakeStep()); p.stars[0] = 1; Assert.Greater(p.TakeStep(), 0); p.lesson[0] = 1; Assert.Greater(p.TakeStep(), 0); Assert.Greater(p.TakeStep(), 0);
            p.exp = Growth.Total(Growth.Club); Assert.Greater(p.TakeStep(), 0); Assert.IsFalse(p.NextReady); p.club.seen = 5; Assert.Greater(p.TakeStep(), 0); Assert.IsNull(p.Next); Assert.AreEqual(Guide.Steps.Sum(s => s.coins), p.coins);
        }
        [Test] public void GuideIsSavedAndOldPlayersSkipIt()
        {
            var p = new Progress { guide = 3 }; Assert.AreEqual(3, Progress.Unpack(p.Pack()).guide);
            string Old(Progress q) { var s = q.Pack(); return s.Substring(0, s.LastIndexOf('|')); }
            Assert.AreEqual(0, Progress.Unpack(Old(new Progress())).guide); var o = new Progress(); o.total[0] = 30; o.coins = 77; var r = Progress.Unpack(Old(o)); Assert.AreEqual(Guide.Count, r.guide); Assert.AreEqual(77, r.coins);
        }
        [Test] public void RemindersFitThePlayer()
        {
            var p = new Progress { guide = Guide.Count }; var a = Nudge.Say(p, 50); Assert.AreEqual(3, a.Distinct().Count()); Assert.AreEqual("Today's challenge is ready.", a[0]);
            p.club.seen = 5; Assert.AreEqual("Your club has money waiting for you.", Nudge.Say(p, 50)[0]); p.dailyDay = 50; p.dailyRun = 4; Assert.AreEqual("Keep your challenge streak going!", Nudge.Say(p, 50)[0]); Assert.AreEqual(3, Nudge.Say(p, 50).Distinct().Count());
        }
        [Test] public void EventsReplaceThePlainReminder()
        {
            var p = new Progress { guide = Guide.Count }; for (int k = 0; k < 800; k++) { var now = new System.DateTime(2027, 1, 1, 21, 0, 0).AddDays(k); var l = Nudge.Plan(p, 50, now); Assert.AreEqual(l.Count, l.Select(x => x.day).Distinct().Count()); Assert.LessOrEqual(l.Count, Nudge.Most); Assert.IsTrue(l.All(x => x.day > 0)); CollectionAssert.IsOrdered(l.Select(x => x.day)); }
            var m = Nudge.Plan(p, 50, new System.DateTime(2027, 5, 29)); Assert.AreEqual("Summer splash", m.Single(x => x.day == 3).what); Assert.IsFalse(m.Any(x => x.say.StartsWith("Last day")));
            var s = Nudge.Plan(p, 50, new System.DateTime(2027, 4, 20)); Assert.AreEqual("A new league season starts today.", s.Single(x => x.day == 11).say); var f = Festival.At(new System.DateTime(2027, 8, 20)); p.Join(f); p.festPts = 1; Assert.AreEqual("Last day of {0}. Collect your prizes!", Nudge.Plan(p, 50, new System.DateTime(2027, 8, 20)).Single(x => x.day == 11).say);
        }
        [Test] public void AdsKeepTheirDistance()
        {
            var a = new AdPlan(0); for (int i = 0; i < AdPlan.First; i++) { a.Match(); Assert.IsFalse(a.Pop(9999, false, false), "người mới không thấy quảng cáo"); }
            a.Match(); Assert.IsTrue(a.Pop(9999, false, false)); Assert.IsFalse(a.Pop(9999, true, false), "đã mua gói bỏ quảng cáo"); Assert.IsFalse(a.Pop(9999, false, true), "vừa vô địch");
            a.Seen(9999); a.Match(); a.Match(); Assert.IsFalse(a.Pop(99999, false, false), "chưa đủ số trận"); a.Match(); Assert.IsFalse(a.Pop(9999 + AdPlan.Rest - 1, false, false), "chưa đủ thời gian"); Assert.IsTrue(a.Pop(9999 + AdPlan.Rest, false, false));
        }
        [Test] public void DoubleClubCoinsPayTwice()
        {
            int Earn(float bonus) { var p = new Progress(); var c = new ClubLife(p.club, p, 7) { bonus = bonus }; int had = p.coins; for (int i = 0; i < 5400; i++) { c.Step(1 / 30f); c.events.Clear(); } return p.coins - had; }
            int one = Earn(1), two = Earn(2); Assert.Greater(one, 0); Assert.AreEqual(2f, two / (float)one, 0.25f);
        }
        /// fps theo từng mức hình; trả về mức cuối cùng.
        static int Run(int from, params float[] fps) { var t = new Tuner(from); for (float s = 0; s < 120;) { float dt = 1 / fps[t.tier]; t.Frame(dt); s += dt; } return t.tier; }
        [Test] public void PictureGetsLighterOnlyWhenItHelps()
        {
            Assert.AreEqual(0, Run(0, 60, 60, 60, 60)); Assert.AreEqual(0, Run(0, 52, 60, 60, 60)); Assert.AreEqual(2, Run(0, 25, 38, 58, 60)); Assert.AreEqual(3, Run(0, 15, 18, 24, 33)); Assert.AreEqual(3, Run(0, 3.3f, 3.9f, 13, 17), "máy quá yếu vẫn phải được giảm hình");
            Assert.AreEqual(0, Run(0, 30, 30, 30, 30), "máy ghìm ở 30 hình một giây"); Assert.AreEqual(1, Run(1, 60, 60, 60, 60)); var t = new Tuner(0); for (int i = 0; i < 2000; i++) t.Frame(i % 100 == 0 ? 0.9f : 1 / 60f); Assert.AreEqual(0, t.tier, "khựng lẻ tẻ không tính");
        }
    }
}
