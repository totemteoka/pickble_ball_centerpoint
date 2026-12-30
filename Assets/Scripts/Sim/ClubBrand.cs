using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    /// Của riêng bạn: tên sân, logo tự ghép và những lô đất mua thêm hai bên để xây thêm sân.
    public partial class Club
    {
        // ---------- Đất ----------
        public const int BaseCourts = 6, PerLot = 2;
        public static readonly int[] LotLevel = { 7, 11, 15, 20 }; static readonly int[] LotCost = { 300, 800, 1600, 2800 };
        public static int Lots => LotLevel.Length; public static int MostCourts => BaseCourts + PerLot * Lots;
        public int land; public int NextLot => LotLevel[Math.Min(land, Lots - 1)]; public int LandCost => land >= Lots ? 0 : LotCost[land];
        public bool BuyLand(Progress p) => Buy(LandCost, NextLot, ref land, p);
        /// Số lô ở mỗi bên: lô đầu bên phải, lô sau bên trái, cứ thế xen kẽ.
        public static int Right(int land) => (land + 1) / 2;
        public static int Left(int land) => land / 2;

        // ---------- Logo và tên ----------
        public static readonly string[] Shapes = { "disc", "shape_shield", "shape_hex", "shape_seal", "shape_square", "shape_diamond" };
        public static readonly string[] Symbols = { "mark_paddle", "ball", "star", "trophy", "flame", "club", "flake", "target", "s_bolt", "s_rocket", "s_moon", "s_wind" };
        public static readonly int[] Colors = { 0x14746F, 0x24406A, 0x2F9BE0, 0x45B36B, 0xF7B82C, 0xE8743A, 0xD8363C, 0xE77FA0, 0x7A4A8C, 0x1E2026, 0xFFFFFF };
        public readonly int[] logo = { 0, 0, 0, 4 };   // khung, hình, màu nền, màu hình
        static int Choices(int part) => part == 0 ? Shapes.Length : part == 1 ? Symbols.Length : Colors.Length;
        /// Hai màu trùng nhau thì đổi chỗ cho nhau, để hình không bao giờ chìm mất.
        public void Pick(int part, int k) { int was = logo[part]; logo[part] = Math.Max(0, Math.Min(Choices(part) - 1, k)); if (part >= 2 && logo[2] == logo[3]) logo[5 - part] = was; }

        public const int NameMax = 18; public string name = "";
        public void Call(string s) => name = Clean(s);
        /// Bỏ ký tự điều khiển và dấu ngăn của bản lưu, gộp khoảng trắng, cắt bớt cho vừa biển.
        public static string Clean(string s) { s = string.Join(" ", new string((s ?? "").Select(c => char.IsControl(c) || c == '|' || c == '<' || c == '>' ? ' ' : c).ToArray()).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)); return (s.Length > NameMax ? s.Substring(0, NameMax) : s).Trim(); }
        public static readonly string[] Ideas = { "Sunny Court", "Blue Wave", "Golden Paddle", "Happy Dink", "Star Club", "Green Garden", "Night Owls", "Lucky Bounce", "Lime Arena", "Coral Bay", "Sky Smash", "Dream Court" };

        IEnumerable<int> SaveBrand() => new[] { land }.Concat(logo);
        void LoadBrand(int[] a, int k)
        {
            land = Math.Max(0, Math.Min(Lots, a[k])); if (a.Skip(k + 1).Take(4).All(x => x == 0)) return; for (int i = 0; i < 4; i++) logo[i] = Math.Max(0, Math.Min(Choices(i) - 1, a[k + 1 + i])); if (logo[2] == logo[3]) logo[3] = logo[2] == 4 ? 10 : 4;   // bản cũ chưa có logo
        }
    }
}
