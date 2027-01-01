namespace Pickle
{
    public enum ScreenMode { Landscape, Portrait, Both }
    public enum OutfitMode { Signature, Random }

    /// Một nhân vật. Chỉ số 1..10.
    public class Character
    {
        public string name; public int speed, power, control;
        public int[] card;   // số vẽ trên thẻ chọn
        public bool alt;     // dùng bộ hệ số thứ hai
        public Character(string n, int sp, int po, int co, bool al = false, int[] cd = null) { card = cd ?? new[] { sp, po, co }; name = n; speed = sp; power = po; control = co; alt = al; }
    }

    /// MỌI TUỲ CHỌN CỦA GAME NẰM Ở ĐÂY. Sửa xong build lại là áp dụng.
    public static class GameConfig
    {
        /// Trang chính sách riêng tư, cùng chỗ với bản web.
        public const string SiteUrl = "https://totemteoka.github.io/pickble_ball_centerpoint/";
        /// Máy chủ nối hai người chơi qua mạng (server/).
#if PICKLE_POPS
        public const string RoomUrl = "ws://127.0.0.1:8790/ws";   // bản chụp thử: máy chủ chạy trên máy tính đang cắm
#else
        public const string RoomUrl = "wss://play.pickleballcenterpoint.online/ws";
#endif
        /// Link form góp ý; để trống thì nút "Góp ý" trong Cài đặt không hiện.
        public static readonly string FeedbackUrl = "https://docs.google.com/forms/d/e/1FAIpQLSexzOzrwOf2IL5VG16GFDMXZxWua03FPeGMa2LVaD3nk1RIvA/viewform";
        public const string PrivacyUrl = "https://totemteoka.github.io/pickble_ball_centerpoint/privacy.html";
        /// Hướng màn hình: Landscape (khoá ngang), Portrait (khoá dọc), Both (tự xoay).
        public static ScreenMode Orientation = ScreenMode.Both;
        /// Hiện màn chọn nhân vật trước trận. false = vào thẳng với DefaultCast.
        public static bool ChoosePlayers = true;
        /// Random = mỗi trận một bộ đồ, Signature = luôn mặc bộ riêng của từng người.
        public static OutfitMode Outfits = OutfitMode.Random;
        /// Hiện dòng chữ khi có pha cứu bóng khó.
        public static bool ShowSaves = false;
        /// Hệ số phản xạ của bộ thứ hai (0..1); AltSolo: phần còn giữ lại khi đánh đơn.
        public static float AltGain = 0.11f, AltTrim = 0.07f, AltSolo = 0.1f;
        /// Chỉ hướng hết cỡ thì bóng nhắm cách giữa sân bao xa (mép sân là 3.05 m).
        public static float AimWide = 2.5f;
        /// Bạn nhắm hướng thì bóng lệch ngang ít lại còn chừng này phần, và cánh tự chọn cách giữa sân bao xa.
        /// Lốp qua đầu: phải lùi quá chừng này mét thì không đập được. Tỉ lệ máy lốp khi hai đối thủ đứng sát lưới. Trễ quá bao nhiêu giây thì coi như bị đập chết.
        public const float LobOver = 1.6f, LobOften = 0.14f, Beaten = 0.30f;
        public static float AimSteady = 0.5f, WingWide = 1.9f;
        /// Đối thủ phải chạy ngang xa để đỡ cú của bạn thì đánh trả kém đi bao nhiêu (0 = không ảnh hưởng).
        public static float PullGain = 3f;
        /// Đánh đơn, theo mức Dễ, Vừa, Khó (mức Khó máy đã nhanh và chuẩn sẵn nên được nới tay hơn): tỉ lệ đối thủ đỡ bổng cho bạn đập, độ hỏng thêm khi phải chạy xa, tỉ lệ nhắm chỗ trống, hệ số run tay.
        public static float[] SoloPop = { 0.30f, 0.20f, 0.35f }, SoloPull = { 1.0f, 0.6f, 1.3f }, SoloOpen = { 0.50f, 0.60f, 0.45f }, SoloShake = { 0.90f, 0.90f, 1.05f };
        /// Quay chậm: bật tắt, pha bóng dài từ bao nhiêu cú thì chiếu lại, và cách nhau ít nhất bao nhiêu giây.
        public static bool Replays = true; public static int ReplayRally = 14; public static float ReplayGap = 18;
        /// Hai người chung một máy đấu nhau: độ run tay và phần hỏng thêm khi bị kéo chạy xa.
        public static float DuelShake = 2.0f, DuelPull = 2.4f;
        /// Sân khi mở game lần đầu (số như dưới).
        public static int DefaultCourt = 2;
        /// Sân của tứ kết, bán kết, chung kết: 0 bãi biển, 1 nhà thi đấu, 2 sân Center Point (sân thượng thành phố), 3 làng quê.
        public static int[] CupVenues = { 3, 2, 1 };
        /// Trận bốn cao thủ: tài cứu bóng (0..1) và độ hỏng tay (cao = pha bóng ngắn hơn).
        public static float MasterEdge = 0.5f, MasterSloppy = 1.4f;
        /// Trận bốn cao thủ: tỉ lệ cú đỡ trên lưới bị bổng, độ rung tay ở lưới, tốc độ tối đa khi đẩy bóng là là qua lưới (0 = không ép thấp).
        public static float NetPop = 0.07f, NetShake = 0.4f, NetPush = 9f;
        /// Đồng đội tự đỡ thay khi bạn không với tới hoặc không bấm.
        public static bool PartnerCovers = true;
        /// Thứ tự: bạn, đồng đội, đối thủ 1, đối thủ 2 (vị trí trong Roster).
        public static int[] DefaultCast = { 0, 1, 2, 3 };

        /// Tên ở đây là tiếng Anh, tiếng khác lấy trong Resources/Lang như mọi dòng chữ. Chỉ dùng tên gọi thông thường.
        /// Nhân vật tự tạo đứng sau 8 người dưới đây, mang số Persona.Id.
        public static Persona Mine = new Persona(), Rival = new Persona();
        public static Character Of(int i) => i == Persona.Id ? Mine.Who : i == Persona.Foe ? Rival.Who : Roster[i];
        public static readonly Character[] Roster =
        {
            //            tên       nhanh lực chuẩn
            new Character("Ethan", 8, 7, 8, true, new[] { 7, 6, 6 }),
            new Character("Emma",      6, 5, 8),
            new Character("Jake",      5, 9, 5),
            new Character("Chloe",     7, 5, 7),
            new Character("Owen",     8, 6, 5),
            new Character("Grace",      5, 6, 8),
            new Character("Lucas",      6, 8, 6),
            new Character("Hannah",     8, 5, 6),
        };
    }

    /// Hệ số thi đấu suy ra từ nhân vật; mặc định là người trung bình.
    public class Skill
    {
        public float sloppy = 1, speed = 1, pace = 1, react = 1, reach = 0, edge = 0, spin = 0; public bool alt;
        /// Trận biểu diễn: ai cũng là cao thủ, chỉ khác nhau chút tính cách.
        public static Skill Master(Character c)
        {
            float N(int v) => (v - 6.5f) / 3.5f;
            return new Skill { alt = true, edge = GameConfig.MasterEdge, speed = 1.06f + N(c.speed) * 0.05f, pace = 1.03f + N(c.power) * 0.05f, sloppy = GameConfig.MasterSloppy * (1 - N(c.control) * 0.08f) * (c.alt ? 1 - GameConfig.AltTrim : 1), react = 0.6f, reach = 0.18f };
        }
        /// solo: đánh đơn, một người quyết định cả trận nên chênh lệch chỉ số được thu hẹp lại.
        public static Skill Of(Character c, bool solo = false)
        {
            float N(int v) => (v - 6.5f) / 3.5f * (solo ? 0.7f : 1);
            float g = c.alt ? GameConfig.AltGain * (solo ? GameConfig.AltSolo : 1) : 0;
            return new Skill { alt = c.alt, edge = g, speed = 1 + N(c.speed) * 0.09f, pace = 1 + N(c.power) * 0.07f, sloppy = 1 - N(c.control) * 0.16f, react = 1 - 0.6f * g, reach = 0.22f * g };
        }
    }
}
