using System;
using System.Linq;

namespace Pickle
{
    /// Gói kỹ năng mua một lần: ghi rõ có gì bên trong, kèm đủ đồ để dùng ngay. Bán trên Android và iPhone (Store.cs, Store.java, Store.swift);
    /// bản web không biên dịch trang gói (xem Builder).
    public static class Packs
    {
        public static readonly (string id, string name, Super[] skills)[] All =
        {
            ("pack.icefire", "Ice and fire", new[] { Super.Ice, Super.Fire }), ("pack.magic", "Magic tricks", new[] { Super.Ghost, Super.Copy }), ("pack.all", "Complete set", new[] { Super.Ice, Super.Fire, Super.Ghost, Super.Copy }),
        };
        /// Gói bỏ quảng cáo tự hiện, không kèm kỹ năng; gói trọn bộ cũng bỏ luôn.
        public const string NoAds = "pack.noads";
        /// Gói lẻ có kỹ năng này, -1 là không gói nào.
        public static int Of(int skill) => Array.FindIndex(All, p => p.skills.Contains((Super)skill));
    }

    public partial class Progress
    {
        public bool HasPart(int skill) => this.skill[skill] > 0 && Supers.GearFor(skill).All(i => owned.Contains(i.Key));
        /// Đã có trọn những thứ trong gói, dù mua gói hay tự chơi mà có: không bán lại nữa.
        public bool HasPack(int k) => Packs.All[k].skills.All(s => HasPart((int)s));
        public bool PartOfPack(int k) => !HasPack(k) && Packs.All[k].skills.Any(s => HasPart((int)s));
        /// Giao hàng sau khi thanh toán xong hoặc khôi phục; gọi lại nhiều lần cũng không sao, bậc đã nâng giữ nguyên.
        public void GivePack(int k) { foreach (var s in Packs.All[k].skills) { skill[(int)s] = Math.Max(1, skill[(int)s]); foreach (var g in Supers.GearFor((int)s)) if (!owned.Contains(g.Key)) owned.Add(g.Key); } }
    }
}
