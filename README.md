# Pickble Ball Center Point

Game pickleball 3D, đánh đôi và 1 vs 1 (ba mức độ khó), chơi offline, làm bằng Unity 6000.6.6f1 (URP). Android, iOS và WebGL.

- 4 sân: Bãi biển, Nhà thi đấu, Center Point (sân thượng thành phố), Làng quê
- Hành trình 20 chặng, mỗi chặng ba sao; quà và nhiệm vụ hằng ngày; cửa hàng trang phục, vợt, mũ mua bằng xu kiếm trong game
- Hai bài tập: nhắm và đập bóng, 60 giây mỗi lượt
- 9 ngôn ngữ (mặc định tiếng Anh): chữ nằm ở `Assets/Resources/Lang/<mã>.txt`
- Trận thường, giải đấu ba vòng, và "Tự giao lưu": bốn cao thủ máy tự đấu cho mình xem
- Luật: giao chéo sân, luật hai lần nảy, luật bếp (cả bàn chân và đà sau cú vô-lê), tính điểm theo đội giao
- Hình, âm thanh và sân đều dựng bằng code; tuỳ chọn nằm ở `Assets/Scripts/Sim/GameConfig.cs`

## Điều khiển trên máy tính
WASD / mũi tên để chạy, giữ rồi thả J (Mạnh), K (Nhẹ), L (Bổng).

## Lệnh
`tools/unity.sh test | webgl | android | aab | ios`

- Hồ sơ đưa lên App Store và Google Play: `docs/STORE_SUBMISSION.md`, ảnh ở `store_screenshots/`
- Project Xcode đã xuất sẵn: nhánh `ios-xcode` (đẩy lại bằng `tools/ios_publish.sh`)
- Ký bản Google Play: `tools/android_release.sh`; cập nhật đè app đã có: `tools/android_update.sh`; mất khoá thì tạo khoá mới: `tools/android_newkey.sh`
