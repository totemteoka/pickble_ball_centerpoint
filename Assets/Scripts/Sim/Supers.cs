using System;
using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Tám kỹ năng cơ bản, rồi tám kỹ năng phối đồ; lưu theo số nên chỉ nối thêm vào cuối.
    public enum Super { Thunder, Curve, Drop, Rocket, Wind, Dive, Wall, Sky, Moon, Honey, Ghost, Zigzag, Ice, Fire, Copy, Magnet }

    public static class Supers
    {
        public const int Count = 16, Basic = 8, Max = 3;
        public static readonly (string name, string what, string icon)[] Info =
        {
            ("Thunder hit", "Your next hit is fast and very hard to return.", "s_bolt"), ("Curve ball", "Your next ball swerves away from them.", "s_curve"), ("Dead drop", "Your next hit is a soft drop that barely bounces.", "s_drop"), ("Rocket serve", "Your next two serves fly at top speed.", "s_rocket"),
            ("Wind step", "Run much faster and stay balanced for a while.", "s_wind"), ("Flying save", "Dive for balls that are far away.", "s_dive"), ("Net wall", "Lightning hands: steady shots for a while.", "s_wall"), ("Sky lob", "Your next hit falls deep from high in the sky.", "s_sky"),
            ("Moon bounce", "Your next ball bounces way over their heads.", "s_moon"), ("Sticky honey", "Honey on their court slows them down for a while.", "s_honey"), ("Ghost ball", "Your next ball fades away in the air.", "s_ghost"), ("Zigzag ball", "Your next ball snakes left and right.", "s_zigzag"),
            ("Ice shot", "Whoever returns your next ball freezes for a moment.", "flake"), ("Dragon fire", "Your next hit burns: too hot to control.", "flame"), ("Copycat balls", "Three balls fly over, but only one is real.", "s_copy"), ("Magnet paddle", "The ball is pulled to your paddle for a while.", "s_magnet"),
        };
        /// Cấp cần đạt để học; kỹ năng phối đồ còn phải mặc đúng hai món mới dùng được.
        static readonly int[] Levels = { 1, 3, 5, 2, 4, 7, 11, 9, 5, 6, 8, 10, 12, 15, 18, 22 };
        static readonly (Wear, int, Wear, int)[] Sets =
        {
            (Wear.Hat, 12, Wear.Shoes, 1), (Wear.Paddle, 10, Wear.Hat, 10), (Wear.Outfit, 6, Wear.Hat, 3), (Wear.Outfit, 19, Wear.Shoes, 5),
            (Wear.Paddle, 13, Wear.Outfit, 0), (Wear.Paddle, 15, Wear.Outfit, 3), (Wear.Paddle, 11, Wear.Outfit, 21), (Wear.Paddle, 7, Wear.Extra, 5),
        };
        public static int LevelFor(int k) => Levels[k]; public static bool Combo(int k) => k >= Basic;
        public static Item[] GearFor(int k) { if (!Combo(k)) return new Item[0]; var s = Sets[k - Basic]; Item F(Wear w, int id) => Progress.Shop.First(i => i.kind == w && i.id == id); return new[] { F(s.Item1, s.Item2), F(s.Item3, s.Item4) }; }
        /// Kỹ năng cần món này, -1 là không có.
        public static int UsedBy(Item it) { for (int k = Basic; k < Count; k++) { var s = Sets[k - Basic]; if (s.Item1 == it.kind && s.Item2 == it.id || s.Item3 == it.kind && s.Item4 == it.id) return k; } return -1; }
        static readonly int[] Unlock = { 0, 200, 250, 200, 250, 300, 350, 300, 100, 120, 150, 180, 200, 250, 300, 400 }, Raise = { 0, 180, 360 };
        /// Giá để lên bậc kế tiếp; 0 là đã đủ bậc.
        public static int Cost(int k, int lv) => lv >= Max ? 0 : lv == 0 ? Unlock[k] : Raise[lv];
        /// Năng lượng để đầy (mỗi cú đánh trúng nạp 10), và số giây của loại kéo dài.
        static readonly int[] Full = { 100, 90, 80, 90, 90, 90, 110, 90, 100, 90, 100, 100, 120, 120, 120, 120 };
        public static int Need(int k, int lv) => Full[k] - 10 * lv; public static float Lasts(int lv) => 8 + 2 * lv;
        public static bool Timed(int k) => k == (int)Super.Wind || k == (int)Super.Dive || k == (int)Super.Wall || k == (int)Super.Honey || k == (int)Super.Magnet;
    }

    /// Nhân vật tự tạo: tám lựa chọn có sẵn, không gõ chữ. Tổng chỉ số bằng mọi người.
    public class Persona
    {
        public const int Fields = 8; public const int Id = 8, Foe = 9;   // số của nhân vật này, đứng sau 8 người có sẵn
        public static readonly string[] Parts = { "Body", "Name", "Skin", "Hair style", "Hair color", "Height", "Build", "Play style" };
        public static readonly string[] Names = { "Ace", "Bolt", "Coco", "Comet", "Kiwi", "Leo", "Luna", "Max", "Mochi", "Nova", "Pepper", "Rocky", "Sunny", "Ziggy" };
        public static readonly int[] Skins = { 0xF6D9C0, 0xEBC09C, 0xDDA680, 0xCF9670, 0xB97C56, 0x99623F, 0x7A4C30, 0x573420 }, Hairs = { 0x14100E, 0x3A2418, 0x6A3B22, 0xA8642C, 0xD9B062, 0x9A9690, 0xB8322A, 0x2F62B8, 0xD85A94, 0x2E8A6A };
        public static readonly string[] Bodies = { "Man", "Woman" }, Heights = { "Short", "Medium", "Tall" }, Builds = { "Slim", "Medium", "Strong" }, Styles = { "All-round", "Fast feet", "Big hitter", "Soft hands" };
        static readonly int[][] Cards = { new[] { 6, 6, 7 }, new[] { 9, 5, 5 }, new[] { 5, 9, 5 }, new[] { 5, 5, 9 } };
        public int[] v = { 0, 0, 2, 0, 0, 1, 1, 0 }; public bool made;
        public bool Girl => v[0] == 1;
        public int Options(int part) => part switch { 0 => 2, 1 => Names.Length, 2 => Skins.Length, 3 => Girl ? 6 : 7, 4 => Hairs.Length, 5 => 3, 6 => 3, _ => Styles.Length };
        public void Turn(int part, int by) { int n = Options(part); v[part] = ((v[part] + by) % n + n) % n; v[3] = Math.Min(v[3], Options(3) - 1); }
        public void Shuffle(System.Random r) { for (int i = 0; i < Fields; i++) if (i != 1 && i != 7) v[i] = r.Next(Options(i)); v[3] = Math.Min(v[3], Options(3) - 1); }
        public Character Who { get { var c = Cards[v[7]]; return new Character(Names[v[1]], c[0], c[1], c[2]); } }
        public static Persona Load(int[] a) { var p = new Persona { made = a[0] == 1 }; for (int i = 0; i < Fields; i++) p.v[i] = Math.Max(0, Math.Min(p.Options(i) - 1, a[1 + i])); return p; }
        public int[] Save() => new[] { made ? 1 : 0 }.Concat(v).ToArray();
    }

    public partial class Progress
    {
        /// Kỹ năng: bậc từng cái (0 là chưa mở) và cái đang dùng. Ai cũng có sẵn cái đầu tiên.
        public int[] skill = Enumerable.Range(0, Supers.Count).Select(i => i == 0 ? 1 : 0).ToArray(); public int using_; public Persona me = new Persona();
        public bool Learn(int k) { int c = Supers.Cost(k, skill[k]); if (c == 0 || coins < c || Locked(k)) return false; coins -= c; skill[k]++; using_ = k; return true; }
        public bool Equip(int k) { if (skill[k] == 0) return false; using_ = k; return true; }
        /// Chưa đủ cấp để học; kỹ năng đã có từ trước thì vẫn của bạn.
        public bool Locked(int k) => skill[k] == 0 && Level < Supers.LevelFor(k);
        public bool Wearing(Item it) => wear[(int)it.kind] == it.id;
        /// Có kỹ năng nhưng đang không mặc đủ đồ nên không dùng được.
        public bool Off(int k) => Supers.GearFor(k).Any(i => !Wearing(i));
        string SaveMe() => string.Join(",", me.Save().Concat(skill.Take(Supers.Basic)).Append(using_ < Supers.Basic ? using_ : 0));
        const int MeFields = 1 + Persona.Fields + Supers.Basic + 1;
        void LoadMe(int[] a)
        {
            me = Persona.Load(a); for (int i = 0; i < Supers.Basic; i++) skill[i] = Math.Max(0, Math.Min(Supers.Max, a[1 + Persona.Fields + i])); skill[0] = Math.Max(1, skill[0]); int u = a[MeFields - 1]; using_ = u >= 0 && u < Supers.Basic && skill[u] > 0 ? u : 0;
        }
    }

    /// Kỹ năng trong trận: đánh trúng thì nạp, đầy thì bấm. Chỉ người chơi ở chỗ số 0 mới có.
    public partial class MatchSim
    {
        public int super = -1, superLv; public int charge; public bool primed; public float superFor; int rockets;
        Kit kit; float fill = 1;
        public void GiveSuper(int kind, int lv, Kit gear = null) { super = lv > 0 ? kind : -1; superLv = lv; charge = 0; primed = false; superFor = 0; kit = gear; fill = 1 + 0.04f * (gear?.energy ?? 0); if (super >= 0 && Worn(Trait.Start)) charge = SuperNeed * 3 / 10; }
        bool Worn(Trait t) => kit != null && kit.Has(t); public float SuperLasts => Supers.Lasts(superLv) + (Worn(Trait.Long) ? 3 : 0);
        /// Chơi thử: lúc nào cũng nạp nhanh.
        public void FastCharge() { fill = 5; charge = SuperNeed; }
        public int SuperNeed => super < 0 ? 1 : Supers.Need(super, superLv); public bool SuperReady => super >= 0 && charge >= SuperNeed && !primed && superFor <= 0 && phase != Phase.MatchOver && phase != Phase.PointOver;
        bool On(Super k) => super == (int)k;
        /// Người này đang trong hiệu lực của kỹ năng kéo dài.
        bool Under(Agent a, Super k) => a.id == 0 && superFor > 0 && On(k);
        void Charge(int n) { if (super >= 0 && !primed && superFor <= 0) charge = Mathf.Min(SuperNeed, charge + Mathf.RoundToInt(n * 10 * fill)); }
        public bool UseSuper()
        {
            if (!SuperReady) return false; charge = 0; if (Supers.Timed(super)) { superFor = SuperLasts; if (On(Super.Wind)) agents[0].maxSpeed *= WindRun; if (On(Super.Honey)) Slow(HoneyRun); } else { primed = true; rockets = 2; }
            Emit(new SimEvent { kind = EvKind.Super, agent = 0, strength = 0 }); return true;
        }
        const float WindRun = 1.45f, HoneyRun = 0.62f; void Slow(float k) { agents[2].maxSpeed *= k; agents[3].maxSpeed *= k; }
        /// Đồng hồ chỉ chạy lúc bóng đang trong cuộc.
        void SuperClock() { if (superFor <= 0 || phase != Phase.Rally) return; superFor -= Dt; if (superFor > 0) return; superFor = 0; if (On(Super.Wind)) agents[0].maxSpeed /= WindRun; if (On(Super.Honey)) Slow(1 / HoneyRun); }
        /// Kỹ năng đã sẵn trên tay thì cú kế tiếp thành đúng kiểu của nó, bấm nút nào cũng được.
        Shot Want(Agent a, int b) => a.id == 0 && primed && phase == Phase.Rally ? On(Super.Drop) ? Shot.Soft : On(Super.Sky) ? Shot.Lob : On(Super.Thunder) || On(Super.Fire) || On(Super.Ghost) || On(Super.Copy) || On(Super.Zigzag) ? Shot.Drive : BtnShot(b) : BtnShot(b);
        Vector3 bend; float dead = 1, trick, snake, chill;   // snake: biên độ lượn, chill: số giây người đỡ bị đông cứng; sức cong ngang, độ chết của cú nảy, độ khó thêm cho người đỡ
        /// Pha kỹ năng vào cú đánh sắp bay đi.
        void Infuse(Agent a, ref Vector3 target, ref float speed, ref float margin, ref float e, ref float top)
        {
            if (a.id != 0 || !primed || On(Super.Rocket)) return; primed = false; e *= 0.35f; float s = Mathf.Sign(target.z);
            switch ((Super)super)
            {
                case Super.Thunder: speed *= 1.22f; margin = Mathf.Min(margin, 0.16f); trick = 1.5f; break;
                case Super.Curve: { float side = Mathf.Abs(target.x) > 0.3f ? Mathf.Sign(target.x) : ballPos.x > 0 ? -1 : 1; target.x = side * Mathf.Clamp(Mathf.Abs(target.x), 1.1f, 2.1f); bend = new Vector3(side * 5.5f, 0, 0); trick = 1.1f; break; }
                case Super.Drop: target.z = s * 1.45f; dead = 0.72f; trick = 0.9f; break;
                case Super.Sky: target.z = s * 6.1f; top = 8.5f; speed = 4.2f; margin = 3f; trick = 1.6f; break;
                case Super.Moon: target.z = s * 4.7f; dead = 1.4f; trick = 1.3f; break;
                case Super.Ghost: trick = 2.1f; break;
                case Super.Zigzag: target.x = Mathf.Clamp(target.x, -2f, 2f); snake = 0.65f; trick = 1.9f; break;
                case Super.Ice: chill = 0.30f; trick = 1.4f; break;
                case Super.Fire: speed *= 1.14f; margin = Mathf.Min(margin, 0.2f); trick = 2.1f; break;
                case Super.Copy: trick = 2.2f; break;
            }
            Emit(new SimEvent { kind = EvKind.Super, agent = 0, strength = 1, pos = ballPos });
        }
        /// Bóng lượn hai bên đường bay, về đúng chỗ rơi đã tính.
        void Snake()
        {
            int end = path.FindIndex(p => p.mark == BallMark.Bounce); if (snake > 0 && end > 0) for (int i = 1; i < end; i++) { float u = i / (float)end; var p = path[i]; p.pos.x += snake * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(5 * Mathf.PI * u); path[i] = p; } snake = 0;
        }
    }
}
