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
            // áo in hoạ tiết, theo thứ tự ShirtArt
            new Kit(0x0F4C5C, 0x2E9E6B, 0xF3EBD8, 0xFF6F91, 0xF3EBD8, 0x0F4C5C, 0xFF6F91), new Kit(0x6F7F4A, 0x3E4A2A, 0x2E3324, 0x9AA66A, 0x3E4A2A, 0x3E4A2A, 0xD8CFA0), new Kit(0x2A6F7F, 0xC8442E, 0x2A3E4A, 0xF29A3A, 0xFBF1DC, 0x2A6F7F, 0xF6D27A), new Kit(0x1C1E24, 0xF6F6F2, 0x1C1E24, 0xE03A3A, 0xE03A3A, 0x1C1E24, 0xF6F6F2),
            new Kit(0x20307A, 0xF8D33A, 0x141C44, 0xF8D33A, 0xF8D33A, 0x20307A, 0xF8D33A), new Kit(0x141040, 0x2E9ED8, 0x141030, 0xB06AF0, 0xB06AF0, 0x141040, 0xB06AF0), new Kit(0xF9DCE6, 0xE8769C, 0xFFFFFF, 0xE8769C, 0xFFFFFF, 0xE8769C, 0xFFFFFF), new Kit(0x4A1E6A, 0xF8B43C, 0x2A1240, 0xF2643C, 0xF8B43C, 0x4A1E6A, 0xF8B43C),
        };
        static readonly int[] SoldStyle = { 2, 3, 2, 2, 3, 3, 2, 1, 3, 2, 3, 2, 3, 2, 2, 3, 0, 0, 0, 0, 0, 0, 0, 0 };
        static readonly (int, int)[] SoldPaddle = { (0xF6C22E, 0xFFFFFF), (0xD8264A, 0xFFD8E0), (0x5CD0A8, 0xF4FFFA), (0x3C9CE8, 0xFFFFFF), (0xE8501C, 0x241410), (0x7A3CC8, 0xE8D8FF), (0x1C1E22, 0x9AA2AC), (0xE0B030, 0x3A2A0C), (0xF0506A, 0x1F6A34), (0x5E9E3A, 0xE8F2B0), (0xF2A81E, 0x3A240A), (0x10163E, 0xFFE9A8), (0xF2F6FA, 0x3C8CF0), (0x1E4E86, 0x3C86B8), (0xF08A24, 0x16171B), (0xE83A7E, 0xF6E6EE) };
        // giày: kiểu, thân, viền, tất
        static readonly (int m, int up, int trim, int sock)[] SoldShoe = { (0, 0xFAFAF7, 0x2F7ED8, 0xFFFFFF), (1, 0xF2EDE2, 0xE8743A, 0xFFFFFF), (2, 0xC8282C, 0xF6F6F2, 0xF6F6F2), (3, 0x7A6AE0, 0xC8C0FF, 0x7A6AE0), (4, 0x1E2028, 0xB8FF2E, 0x1E2028), (5, 0xF4EAD2, 0x2E6B46, 0xF4EAD2), (6, 0xFAFAF7, 0x17181C, 0xFFFFFF), (7, 0xE8B93A, 0xFFF2B8, 0x2A2118) };
        static readonly (int, int)[] SoldExtra = { (0x15161A, 0x3C5878), (0x2A2420, 0xD8E8F0), (0xF08A24, 0xF8C050), (0x24262C, 0xFFFFFF), (0x24262C, 0x3C8CF0), (0xF0BE3C, 0xFFF0B0), (0x26282E, 0xE8505A), (0xFFFFFF, 0xBFE0F8) }, MoveCol = { (0xE8505A, 0xFFFFFF), (0x3C8CF0, 0xF6CF3A), (0x8FD0F4, 0xFFFFFF), (0xF06A90, 0xFFD8E4), (0x6E54B0, 0xE8D8FF), (0xF29A3A, 0xE05AC0), (0xD8432E, 0xF6CF3A), (0x24262C, 0xF29A3A) };
        static readonly (Hat, int)[] SoldHat = { (Hat.Band, 0xF6F6F2), (Hat.Band, 0xD0282C), (Hat.Band, 0xE0B040), (Hat.Cap, 0x1E2026), (Hat.Cap, 0xC8282C), (Hat.Cap, 0x2A5CB0), (Hat.Cap, 0xE884A8), (Hat.Conical, 0xE6D3A4),
            (Hat.Visor, 0xF6F6F2), (Hat.Back, 0x2E6B46), (Hat.Bucket, 0xE8D9B0), (Hat.Cat, 0x2A2A30), (Hat.Bunny, 0xFFFFFF), (Hat.Flower, 0xF78FB0), (Hat.Pickle, 0x6FA83A), (Hat.Crown, 0xF0BE3C) };
        public static (int, int) Colors(Item it) => it.kind == Wear.Outfit ? (Sold[it.id].shirt, Sold[it.id].shirt2) : it.kind == Wear.Paddle ? SoldPaddle[it.id] : it.kind == Wear.Shoes ? (SoldShoe[it.id].up, SoldShoe[it.id].trim) : it.kind == Wear.Extra ? SoldExtra[it.id] : it.kind == Wear.Move ? MoveCol[it.id] : (SoldHat[it.id].Item2, SoldHat[it.id].Item2);
        /// Mặc đồ đã mua lên người chơi; ô nào -1 thì giữ đồ cũ.
        public static Look Wearing(int who, Look l, int[] wear, ref int face, ref int edge)
        {
            var was = (l.hat, l.hatCol); if (wear[0] >= 0) { l = Dress(who, Sold[wear[0]], out face, out edge); l.style = l.skirt && SoldStyle[wear[0]] == 1 ? 3 : SoldStyle[wear[0]]; (l.hat, l.hatCol) = was; if (wear[0] == 15) { l.hat = Hat.Santa; l.hatCol = 0xC4161E; l.longSleeve = true; l.longPants = !l.skirt; } if (wear[0] >= 16) l.print = wear[0] - 16; }
            if (wear[1] >= 0) { (face, edge) = SoldPaddle[wear[1]]; l.art = wear[1]; } if (wear[3] >= 0) { var s = SoldShoe[wear[3]]; l.shoeModel = s.m; l.shoe = s.up; l.shoe2 = s.trim; l.sock = s.sock; } if (wear[4] >= 0) l.extra = wear[4]; if (wear[2] >= 0) (l.hat, l.hatCol) = SoldHat[wear[2]]; return l;
        }
        /// Trời tuyết: áo dài tay và mũ len, dịp Giáng sinh thì mũ ông già Noel.
        public static Look Warm(Look l, Fest f) { l.longSleeve = true; l.longPants = !l.skirt; l.hat = f == Fest.Christmas ? Hat.Santa : Hat.Beanie; l.hatCol = f == Fest.Christmas ? 0xC4161E : l.shirt2; return l; }
        // bộ riêng của từng người, theo thứ tự GameConfig.Roster
        static readonly int[] Signature = { 9, 1, 0, 3, 4, 5, 6, 7 };

        public const int Pupil = 120;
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
            if (who >= 100) { var g = GuestBody(who - 100); if (who > Pupil) { g.height *= 0.90f; g.bulk *= 0.93f; } return g; }   // học trò nhỏ người hơn
            switch (who)
            {
                case 0: return new Look { skin = 0xD29A72, hair = 0x17110E, hat = Hat.Band, beard = 3, height = 1.03f, bulk = 1.05f, jaw = 0.45f, brow = 1.1f, eyes = 0.06f };
                case 1: return new Look { skin = 0xDDA47C, hair = 0x2A1A12, skirt = true, hat = Hat.Band, hairStyle = Hair.Pony, eye = 0x6A4422, height = 0.955f, eyes = 0.16f, cheek = 0.3f };
                case 2: return new Look { skin = 0xB57A52, hair = 0x17110F, height = 1.0f, bulk = 1.10f, cut = 2, beard = 2, jaw = 0.9f, nose = 1.15f, brow = 1.3f, chin = 0.3f };
                case 3: return new Look { skin = 0xE9B592, hair = 0x8A3A20, skirt = true, hairStyle = Hair.Bun, eye = 0x3F8A5A, freckles = 1, height = 0.95f, eyes = 0.20f, nose = 0.85f, cheek = 0.8f };
                case 4: return new Look { skin = 0x8A5838, hair = 0x140F0D, hairStyle = Hair.Curls, height = 0.99f, bulk = 0.97f, eyes = 0.10f, nose = 1.12f, cheek = 0.4f };
                case 5: return new Look { skin = 0xE2B08A, hair = 0x120E10, skirt = true, hat = Hat.Cap, hairStyle = Hair.Bob, height = 0.965f, eyes = 0.14f, nose = 0.9f, jaw = 0.1f };
                case 6: return new Look { skin = 0xE5AF88, hair = 0x7A5230, height = 1.05f, bulk = 1.04f, cut = 1, eye = 0x3C78B0, jaw = 0.15f, chin = 0.5f, nose = 1.05f, brow = 0.9f, eyes = 0.05f };
                case Persona.Id: return Mine(GameConfig.Mine); case Persona.Foe: return Mine(GameConfig.Rival);
                default: return new Look { skin = 0xEBBB92, hair = 0xD9A24E, skirt = true, hairStyle = Hair.Pony, eye = 0x3E8FB0, freckles = 1, height = 0.94f, eyes = 0.18f, cheek = 0.5f, jaw = 0.2f };
            }
        }

        static Look Mine(Persona p)
        {
            bool g = p.Girl; int h = p.v[3]; Hair[] girl = { Hair.Pony, Hair.Bun, Hair.Bob, Hair.Twin, Hair.Afro, Hair.Short }, man = { Hair.Short, Hair.Short, Hair.Short, Hair.Bun, Hair.Afro, Hair.Mohawk, Hair.Bald };
            return new Look { skin = Persona.Skins[p.v[2]], hair = Persona.Hairs[p.v[4]], skirt = g, hairStyle = (g ? girl : man)[h], cut = g ? 0 : h % 3, height = (g ? 0.955f : 1.005f) + (p.v[5] - 1) * 0.04f, bulk = g ? 0.98f + (p.v[6] - 1) * 0.045f : 1.02f + (p.v[6] - 1) * 0.08f };
        }

        static Look Dress(int who, Kit k, out int face, out int edge)
        {
            var l = Body(who); l.shirt = k.shirt; l.shirt2 = k.shirt2; l.pants = k.pants; l.shoe = 0xF2F2EE; l.shoe2 = k.shoe2; l.hatCol = k.hat;
            l.style = l.skirt ? new[] { 0, 3, 2 }[System.Math.Max(0, System.Array.IndexOf(Kits, k)) % 3] : new[] { 1, 2, 3, 0 }[System.Math.Max(0, System.Array.IndexOf(Kits, k)) % 4]; face = k.face; edge = k.edge;
            int n = System.Math.Max(0, System.Array.IndexOf(Kits, k)); l.art = 100 + n % 4; l.shoeModel = new[] { 0, 5, 1, 0, 2, 6 }[n % 6]; if (l.shoeModel == 6) l.shoe2 = 0x1C1E24; if (who == 2) l.extra = (int)Extra.Sleeve; else if (who == 6) l.extra = (int)Extra.Glasses; else if (who == 7) l.extra = (int)Extra.Knee; return l;
        }
        public static Look Own(int who, out int face, out int edge) => Dress(who, Kits[KitOf(who)], out face, out edge);

        /// Bốn người trong một trận không ai trùng đồ.
        public static Look ForMatch(int who, HashSet<int> used, System.Random rng, out int face, out int edge)
        {
            bool own = who == Persona.Id || who == Persona.Foe; int k = KitOf(own ? Persona.Id : who);   // nhân vật tự tạo giữ bộ của mình, trừ khi người kia cũng đang mặc
            if (GameConfig.Outfits == OutfitMode.Random && (!own || used.Contains(k))) do k = rng.Next(Kits.Length); while (used.Contains(k));
            used.Add(k); var l = Dress(who, Kits[k], out face, out edge);
            if (GameConfig.Outfits == OutfitMode.Random && !own) { int h = rng.Next(3); l.hat = h == 0 ? Hat.None : h == 1 ? Hat.Band : Hat.Cap; }
            return l;
        }
    }
}
