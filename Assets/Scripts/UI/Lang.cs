using System.Collections.Generic;
using UnityEngine;

namespace Pickle.UI
{
    public static class Lang
    {
        public static bool vi;
        static readonly Dictionary<string, string> V = new Dictionary<string, string>
        {
            { "Run", "Chạy" }, { "Lob", "Bổng" }, { "Soft", "Nhẹ" }, { "Drive", "Mạnh" }, { "shots", "cú" }, { "Hold: power. Slide: aim", "Giữ: lực. Trượt: nhắm" }, { "Aim", "Hướng" }, { "Hold: power. Left stick: aim", "Giữ: lực. Cần trái: hướng" },
            { "Play", "Vào trận" }, { "Paused", "Tạm dừng" }, { "Resume", "Chơi tiếp" }, { "Quit match", "Thoát trận" }, { "Play again", "Đấu lại" }, { "Menu", "Về menu" },
            { "Easy", "Dễ" }, { "Normal", "Vừa" }, { "Pro", "Khó" }, { "Difficulty", "Độ khó" }, { "Points to win", "Điểm thắng" }, { "Auto-run", "Tự chạy" }, { "Sound", "Âm thanh" }, { "On", "Bật" }, { "Off", "Tắt" }, { "Language", "Ngôn ngữ" },
            { "You win!", "Thắng rồi!" }, { "You lose", "Thua trận" }, { "Longest rally", "Pha bóng dài nhất" }, { "Watch AI", "Tự giao lưu" }, { "Masters exhibition", "Trận biểu diễn của cao thủ" }, { "Choose team 1", "Chọn đội 1" }, { "Choose team 2", "Chọn đội 2" }, { "Team 1", "Đội 1" }, { "Team 2", "Đội 2" }, { "Smashes", "Số cú smash" }, { "Winners", "Điểm đánh ăn" },
            { "Point!", "Ghi điểm!" }, { "Point to them", "Đối thủ ghi điểm" }, { "Second server", "Đổi người giao" }, { "Side out", "Đổi quyền giao" }, { "Your serve", "Bạn giao bóng" },
            { "SMASH", "ĐẬP!" }, { "Cup", "Giải đấu" }, { "PICKBALL CENTERPOINT CUP", "GIẢI PICKBALL CENTERPOINT" }, { "Quarter-final", "Tứ kết" }, { "Semi-final", "Bán kết" }, { "Final", "Chung kết" },
            { "Time of day", "Buổi" }, { "Court", "Sân" }, { "Beach", "Bãi biển" }, { "Arena", "Nhà thi đấu" }, { "CenterPoint", "CenterPoint" }, { "Village", "Làng quê" }, { "Indoor", "Trong nhà" }, { "Morning", "Ban ngày" }, { "Sunset", "Hoàng hôn" }, { "Night", "Ban đêm" }, { "Play match", "Vào trận" }, { "New cup", "Giải mới" }, { "Next round", "Vòng tiếp theo" }, { "Bracket", "Bảng đấu" }, { "Won", "Thắng" }, { "Next match", "Trận tới" }, { "points", "điểm" }, { "CHAMPIONS!", "VÔ ĐỊCH!" },
            { "Your smashes", "Smash của bạn" }, { "Your winners", "Điểm bạn đánh ăn" }, { "Fastest shot", "Cú nhanh nhất" }, { "Wins", "Thắng" }, { "Streak", "Chuỗi" }, { "Cups", "Cúp" }, { "MATCH POINT", "ĐIỂM QUYẾT ĐỊNH" }, { "One point to win", "Còn một điểm là thắng" }, { "Save this one", "Phải giữ được quả này" }, { "Choose players", "Chọn nhân vật" }, { "Change players", "Đổi người chơi" }, { "Choose your player", "Chọn nhân vật của bạn" }, { "Choose your partner", "Chọn đồng đội" }, { "Choose opponent 1", "Chọn đối thủ 1" }, { "Choose opponent 2", "Chọn đối thủ 2" }, { "Ready to play", "Sẵn sàng" },
            { "You", "Bạn" }, { "Partner", "Đồng đội" }, { "Opponent 1", "Đối thủ 1" }, { "Opponent 2", "Đối thủ 2" }, { "Speed", "Tốc độ" }, { "Power", "Lực" }, { "Control", "Chuẩn" },
            { "Back", "Quay lại" }, { "Random", "Ngẫu nhiên" }, { "Start match", "Bắt đầu" }, { "{0} saves it!", "{0} cứu bóng!" },
            { "Hold, then release", "Giữ nút rồi thả" }, { "OUT", "RA NGOÀI" }, { "IN", "BÓNG TRONG" }, { "IN OR OUT?", "TRONG HAY NGOÀI?" }, { "NET", "RÚC LƯỚI" }, { "WINNER", "ĂN ĐIỂM" }, { "KITCHEN", "LỖI BẾP" }, { "TWO-BOUNCE RULE", "PHẢI CHỜ BÓNG NẢY" }, { "SERVE OUT", "GIAO HỎNG" }, { "SERVE SHORT", "GIAO VÀO BẾP" },
        };
        public static string T(string s) => vi && V.TryGetValue(s, out var o) ? o : s;
        public static void Load() => vi = PlayerPrefs.GetInt("vi", 1) == 1;
    }
}
