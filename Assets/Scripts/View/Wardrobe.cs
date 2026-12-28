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
        // bộ riêng của từng người, theo thứ tự GameConfig.Roster
        static readonly int[] Signature = { 9, 1, 0, 3, 4, 5, 6, 7 };

        static Look Body(int who)
        {
            switch (who)
            {
                case 0: return new Look { skin = 0xCF9670, hair = 0x14100E, hat = Hat.Band, height = 1.03f, bulk = 1.05f };
                case 1: return new Look { skin = 0xE0AC88, hair = 0x20140F, skirt = true, hat = Hat.Band, hairStyle = Hair.Pony, height = 0.955f };
                case 2: return new Look { skin = 0xB97C56, hair = 0x17110F, height = 1.0f, bulk = 1.13f };
                case 3: return new Look { skin = 0xE6B897, hair = 0x4A2C1C, skirt = true, hairStyle = Hair.Bun, height = 0.95f };
                case 4: return new Look { skin = 0xC48A62, hair = 0x1A1512, hat = Hat.Cap, height = 0.99f, bulk = 0.97f };
                case 5: return new Look { skin = 0xD8A17C, hair = 0x120E0D, skirt = true, hat = Hat.Cap, hairStyle = Hair.Pony, height = 0.965f };
                case 6: return new Look { skin = 0xD3A07C, hair = 0x3A2A20, height = 1.05f, bulk = 1.06f };
                default: return new Look { skin = 0xCB946E, hair = 0x6A3B22, skirt = true, hairStyle = Hair.Pony, height = 0.94f };
            }
        }

        static Look Dress(int who, Kit k, out int face, out int edge)
        {
            var l = Body(who); l.shirt = k.shirt; l.shirt2 = k.shirt2; l.pants = k.pants; l.shoe = 0xF2F2EE; l.shoe2 = k.shoe2; l.hatCol = k.hat;
            face = k.face; edge = k.edge; return l;
        }
        public static Look Own(int who, out int face, out int edge) => Dress(who, Kits[Signature[who]], out face, out edge);

        /// Bốn người trong một trận không ai trùng đồ.
        public static Look ForMatch(int who, HashSet<int> used, System.Random rng, out int face, out int edge)
        {
            int k = Signature[who];
            if (GameConfig.Outfits == OutfitMode.Random) do k = rng.Next(Kits.Length); while (used.Contains(k));
            used.Add(k); var l = Dress(who, Kits[k], out face, out edge);
            if (GameConfig.Outfits == OutfitMode.Random) { int h = rng.Next(3); l.hat = h == 0 ? Hat.None : h == 1 ? Hat.Band : Hat.Cap; }
            return l;
        }
    }
}
