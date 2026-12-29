using System.Collections.Generic;

namespace Pickle.View
{
    /// Ngoại hình 8 nhân vật và kho trang phục phối sẵn.
    public static class Wardrobe
    {
        class Kit { public int shirt, shirt2, pants, shoe2, hat, face, edge; public Kit(int a, int b, int c, int d, int e, int f, int g) { shirt = a; shirt2 = b; pants = c; shoe2 = d; hat = e; face = f; edge = g; } }
        static readonly Kit[] Kits =
        {
            new Kit(0xC0282C, 0x8C1A1E, 0x202226, 0xD0342C, 0xF2EEE4, 0x2A2C34, 0xD0342C), // đỏ đen
            new Kit(0x2FA594, 0x1F7F73, 0xF3F0E8, 0x9ADBD0, 0x35B0A0, 0xF0A8B4, 0xF7F4EE), // ngọc trắng
            new Kit(0xEFEDE6, 0xC9D3DC, 0x24406A, 0x2F5C96, 0x24406A, 0x2F6FB5, 0xF1EFE8), // trắng xanh than
            new Kit(0xE77FA0, 0xC95A80, 0xF6F1EC, 0xF0A8B4, 0xFBF4F0, 0xF6E3E8, 0xD9507C), // hồng trắng
            new Kit(0xE98A24, 0xB9661A, 0x2B2E38, 0xE98A24, 0x2B2E38, 0xF0A030, 0x2B2E38), // cam đen
            new Kit(0x7E5BB5, 0x5B3E8C, 0xEDE8F2, 0xA98AD6, 0xEDE8F2, 0x5B3E8C, 0xEDE8F2), // tím trắng
            new Kit(0x2C5FB0, 0x1F4788, 0xE7E1D2, 0x2C5FB0, 0xF4F2EC, 0xF2EEE4, 0x2C5FB0), // xanh dương be
            new Kit(0xF0C83A, 0xC79E22, 0x2D5B4A, 0xF0C83A, 0x2D5B4A, 0x2D5B4A, 0xF0C83A), // vàng xanh lá
            new Kit(0x23262E, 0xE0B040, 0x23262E, 0xE0B040, 0xE0B040, 0x17181C, 0xE0B040), // đen vàng kim
            new Kit(0x8FC9E8, 0x5CA3CB, 0x31435C, 0x5CA3CB, 0xF6F6F2, 0x8FC9E8, 0x31435C), // xanh trời
            new Kit(0x6FAE4A, 0x4E8530, 0xF1EEE2, 0x6FAE4A, 0xF1EEE2, 0xF1EEE2, 0x4E8530), // lá non
            new Kit(0xE5604E, 0xB8432F, 0x29507A, 0xE5604E, 0x29507A, 0x29507A, 0xF2EEE4), // san hô xanh
        };
        // đồ bán trong cửa hàng, theo id của Progress.Shop
        static readonly Kit[] Sold =
        {
            new Kit(0x1478A8, 0x0C4E74, 0xF2F4F2, 0x35B6D8, 0xF2F4F2, 0x1478A8, 0xF2F4F2), new Kit(0xF4B8CC, 0xD8608C, 0x5A8A5E, 0xD8608C, 0xFBF2F4, 0xD8608C, 0xFBF2F4), new Kit(0x2E6B46, 0xC8D8A0, 0xD8CBA8, 0x2E6B46, 0xD8CBA8, 0x2E6B46, 0xC8D8A0), new Kit(0xD0202A, 0xF6CF3A, 0xD0202A, 0xF6CF3A, 0xF6CF3A, 0xD0202A, 0xF6CF3A),
            new Kit(0xC6F036, 0x20242C, 0x20242C, 0xC6F036, 0x20242C, 0x20242C, 0xC6F036), new Kit(0xB9A4E8, 0x6E54B0, 0xF4F0FA, 0xB9A4E8, 0xF4F0FA, 0x6E54B0, 0xF4F0FA), new Kit(0x1C2550, 0x5C78E0, 0x141830, 0x5C78E0, 0x5C78E0, 0x141830, 0x5C78E0), new Kit(0xF2EBDC, 0xD9A52A, 0x2A2420, 0xD9A52A, 0xD9A52A, 0xD9A52A, 0x2A2420),
            // phần thưởng mùa giải: xuân, hạ, thu, đông
            new Kit(0xF7C1D6, 0x6DB56A, 0xF8F4EE, 0x6DB56A, 0x6DB56A, 0xF7C1D6, 0x6DB56A), new Kit(0x18B5C8, 0xFFE04A, 0x0D4F78, 0xFFE04A, 0xFFE04A, 0x18B5C8, 0xFFE04A), new Kit(0xB4481E, 0xF2B233, 0x3A241A, 0xF2B233, 0xF2B233, 0xB4481E, 0xF2B233), new Kit(0xDDF1FA, 0x3E74C4, 0x1E3560, 0x8CC8F0, 0x3E74C4, 0xDDF1FA, 0x3E74C4),
            // quà sự kiện: năm mới, Tết, hè, Giáng sinh
            new Kit(0x161A3A, 0xE8C050, 0x101226, 0xE8C050, 0xE8C050, 0x161A3A, 0xE8C050), new Kit(0xC8141E, 0xF6C840, 0xF3E6C8, 0xF6C840, 0xF6C840, 0xC8141E, 0xF6C840), new Kit(0xFF8A3C, 0x20C4C0, 0x187A9A, 0x20C4C0, 0x20C4C0, 0xFF8A3C, 0x20C4C0), new Kit(0xC4161E, 0xF8F6F0, 0xC4161E, 0xF8F6F0, 0xC4161E, 0x1E7A3C, 0xF8F6F0),
        };
        static readonly int[] SoldStyle = { 2, 3, 2, 2, 3, 3, 2, 1, 3, 2, 3, 2, 3, 2, 2, 3 };
        static readonly (int, int)[] SoldPaddle = { (0xF6C22E, 0xFFFFFF), (0xD8264A, 0xFFD8E0), (0x5CD0A8, 0xF4FFFA), (0x3C9CE8, 0xFFFFFF), (0xE8501C, 0x241410), (0x7A3CC8, 0xE8D8FF), (0x1C1E22, 0x9AA2AC), (0xE0B030, 0x3A2A0C) };
        static readonly (Hat, int)[] SoldHat = { (Hat.Band, 0xF6F6F2), (Hat.Band, 0xD0282C), (Hat.Band, 0xE0B040), (Hat.Cap, 0x1E2026), (Hat.Cap, 0xC8282C), (Hat.Cap, 0x2A5CB0), (Hat.Cap, 0xE884A8), (Hat.Conical, 0xE6D3A4) };
        public static (int, int) Colors(Item it) => it.kind == Wear.Outfit ? (Sold[it.id].shirt, Sold[it.id].shirt2) : it.kind == Wear.Paddle ? SoldPaddle[it.id] : (SoldHat[it.id].Item2, SoldHat[it.id].Item2);
        /// Mặc đồ đã mua lên người chơi; ô nào -1 thì giữ đồ cũ.
        public static Look Wearing(int who, Look l, int[] wear, ref int face, ref int edge)
        {
            var was = (l.hat, l.hatCol); if (wear[0] >= 0) { l = Dress(who, Sold[wear[0]], out face, out edge); l.style = l.skirt && SoldStyle[wear[0]] == 1 ? 3 : SoldStyle[wear[0]]; (l.hat, l.hatCol) = was; if (wear[0] == 15) { l.hat = Hat.Santa; l.hatCol = 0xC4161E; l.longSleeve = true; l.longPants = !l.skirt; } }
            if (wear[1] >= 0) (face, edge) = SoldPaddle[wear[1]]; if (wear[2] >= 0) (l.hat, l.hatCol) = SoldHat[wear[2]]; return l;
        }
        /// Trời tuyết: áo dài tay và mũ len, dịp Giáng sinh thì mũ ông già Noel.
        public static Look Warm(Look l, Fest f) { l.longSleeve = true; l.longPants = !l.skirt; l.hat = f == Fest.Christmas ? Hat.Santa : Hat.Beanie; l.hatCol = f == Fest.Christmas ? 0xC4161E : l.shirt2; return l; }
        // bộ riêng của từng người, theo thứ tự GameConfig.Roster
        static readonly int[] Signature = { 9, 1, 0, 3, 4, 5, 6, 7 };

        /// Khách của câu lạc bộ: số lẻ là nữ, vóc dáng và tóc khác nhau.
        static Look GuestBody(int i)
        {
            int[] skin = { 0xE3AE85, 0xF0C49E, 0x9A6440, 0xF5D2B3, 0xC98A5E, 0x7A4C30 }, hair = { 0x5A3820, 0x15120F, 0x2A1C16, 0xB98A4A, 0x8A3C1E }; bool girl = i % 2 == 1;
            return new Look { skin = skin[i * 5 % 6], hair = hair[i * 3 % 5], skirt = girl, hat = (Hat)(i % 3), hairStyle = girl ? (i % 4 == 1 ? Hair.Pony : Hair.Bun) : default, height = girl ? 0.94f + i % 3 * 0.012f : 0.99f + i % 5 * 0.013f, bulk = girl ? 1 : 0.97f + i % 4 * 0.045f, cut = i / 2 % 3 };
        }
        /// Đồng phục câu lạc bộ theo hai màu đã chọn.
        public static Look Uniform(int who, (int, int) c, out int face, out int edge) { var l = Dress(who, new Kit(c.Item1, c.Item2, 0x23262E, c.Item1, c.Item2, c.Item1, c.Item2), out face, out edge); l.style = 3; return l; }
        static int KitOf(int who) => who < Signature.Length ? Signature[who] : who * 7 % Kits.Length;

        static Look Body(int who)
        {
            if (who >= 100) return GuestBody(who - 100);
            switch (who)
            {
                case 0: return new Look { skin = 0xCF9670, hair = 0x14100E, hat = Hat.Band, height = 1.03f, bulk = 1.05f };
                case 1: return new Look { skin = 0xE0AC88, hair = 0x20140F, skirt = true, hat = Hat.Band, hairStyle = Hair.Pony, height = 0.955f };
                case 2: return new Look { skin = 0xB97C56, hair = 0x17110F, height = 1.0f, bulk = 1.10f, cut = 2 };
                case 3: return new Look { skin = 0xE6B897, hair = 0x4A2C1C, skirt = true, hairStyle = Hair.Bun, height = 0.95f };
                case 4: return new Look { skin = 0xC48A62, hair = 0x1A1512, hat = Hat.Cap, height = 0.99f, bulk = 0.97f };
                case 5: return new Look { skin = 0xD8A17C, hair = 0x120E0D, skirt = true, hat = Hat.Cap, hairStyle = Hair.Pony, height = 0.965f };
                case 6: return new Look { skin = 0xD3A07C, hair = 0x3A2A20, height = 1.05f, bulk = 1.04f, cut = 1 };
                default: return new Look { skin = 0xCB946E, hair = 0x6A3B22, skirt = true, hairStyle = Hair.Pony, height = 0.94f };
            }
        }

        static Look Dress(int who, Kit k, out int face, out int edge)
        {
            var l = Body(who); l.shirt = k.shirt; l.shirt2 = k.shirt2; l.pants = k.pants; l.shoe = 0xF2F2EE; l.shoe2 = k.shoe2; l.hatCol = k.hat;
            l.style = l.skirt ? new[] { 0, 3, 2 }[System.Math.Max(0, System.Array.IndexOf(Kits, k)) % 3] : new[] { 1, 2, 3, 0 }[System.Math.Max(0, System.Array.IndexOf(Kits, k)) % 4]; face = k.face; edge = k.edge; return l;
        }
        public static Look Own(int who, out int face, out int edge) => Dress(who, Kits[KitOf(who)], out face, out edge);

        /// Bốn người trong một trận không ai trùng đồ.
        public static Look ForMatch(int who, HashSet<int> used, System.Random rng, out int face, out int edge)
        {
            int k = KitOf(who);
            if (GameConfig.Outfits == OutfitMode.Random) do k = rng.Next(Kits.Length); while (used.Contains(k));
            used.Add(k); var l = Dress(who, Kits[k], out face, out edge);
            if (GameConfig.Outfits == OutfitMode.Random) { int h = rng.Next(3); l.hat = h == 0 ? Hat.None : h == 1 ? Hat.Band : Hat.Cap; }
            return l;
        }
    }
}
