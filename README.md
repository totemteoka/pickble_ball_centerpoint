# Pickleball Center Point

Game pickleball 3D, đánh đôi và 1 vs 1 (ba mức độ khó), chơi offline, làm bằng Unity 6000.6.6f1 (URP). Android, iOS và WebGL.

- 4 sân: Bãi biển, Nhà thi đấu, Center Point (sân thượng thành phố), Làng quê
- Hành trình 20 chặng, mỗi chặng ba sao; quà và nhiệm vụ hằng ngày; cửa hàng có thử đồ trực tiếp: trang phục, vợt, giày, mũ, phụ kiện, điệu ăn mừng, mua bằng xu kiếm trong game
- Thầy dạy: 9 tình huống bóng (đánh cú nào, đánh vào đâu, mặt vợt thế nào), có xem mẫu, đánh thử và bài kiểm tra (`Sim/Coach.cs`); chọn cách xử lý khi bóng dừng giữa chừng, 12 tình huống, mỗi cách đều diễn ra thật (`Sim/Pick.cs`); sau trận xem lại những pha mình để mất và nên đánh thế nào (`Sim/Review.cs`)
- Chơi thử padel (Tập luyện): sân kính 10 × 20 m, bóng bật kính và lưới thép, giao hai quả sau khi nảy, tính 15/30/40, thắng 2 ván. Trang so sánh với pickleball. Mã: `Sim/Padel.cs`, `GamePadel.cs`, `View/PadelCage.cs`, `UI/HudPadel.cs`.
- Chơi online mà một người rớt mạng: máy đánh thay ngay, người đó quay lại thì nhận lại chỗ. Chủ phòng rớt thì máy còn lại tính tiếp trận (`GameNet.cs`). Máy chủ giữ chỗ 10 phút.
- 14 bài tập kiểu dân chuyên: tường tập, bỏ nhỏ chéo sân, thả bóng cú thứ ba, tay nhanh, trận 7–11… (`Sim/Pro.cs`); thêm hai bài nhắm và đập bóng
- Quản lý sân kiểu idle: khách ra vào khu sân 3D, trả vé, ghé quán, xử lý chuyện phát sinh, tổ chức giải, lấy xu nâng cấp (`Sim/Club.cs`, `Sim/ClubLife.cs`, `View/ClubView.cs`)
- Sân mở từ cấp 5: nhân viên, khu mới (phòng gym, góc trẻ em, hồ bơi), khách VIP, mục tiêu theo cấp (`Sim/ClubMore.cs`); đặt tên, tự ghép logo treo trên cổng, mua thêm đất để có tới 14 sân (`Sim/ClubBrand.cs`, `View/ClubLand.cs`)
- Xem trước kĩ năng đặc biệt trước khi mua (`Sim/Showman.cs`, `GameShow.cs`); đổ người cứu bóng: ngã hẳn rồi bò dậy (`View/HumanFall.cs`)
- Nút góp ý trong Cài đặt: điền link form vào `GameConfig.FeedbackUrl` thì nút hiện ra
- Đội câu lạc bộ: mời khách, tập cho họ, đấu hoặc xem đấu với câu lạc bộ khác; trang trí màu sân, cây, biển hiệu, đồng phục (`Sim/Modes.cs`, `UI/HudModes.cs`)
- Mùa giải theo tháng, có lên xuống hạng và bộ đồ thưởng; thử thách mỗi ngày; 24 danh hiệu
- Hai người chung một máy: đối mặt (máy dọc ngồi đối diện, máy ngang ngồi cạnh nhau) hoặc cùng đội; bàn phím A S D và J K L (`GameModes.cs`)
- Chơi với bạn qua mạng, ba kiểu: một chọi một, đánh đôi khác đội (mỗi người một đồng đội AI), đánh đôi cùng đội đấu hai AI; mã phòng 6 số hoặc link mời, app và bản web vào chung được; người mở phòng tính trận, người kia vẽ lại (`GameNet.cs`, `Link.cs`, `Sim/Wire.cs`, `UI/HudNet.cs`)
- Quay chậm cú ăn điểm đẹp từ góc máy khác (`GameReplay.cs`)
- Tự tạo nhân vật (dáng, da, tóc, chiều cao, lối chơi) và 16 kỹ năng mua, nâng bậc bằng xu; đánh hay thì năng lượng đầy, chạm để dùng; 8 kỹ năng phối đồ chỉ chạy khi mặc đúng hai món (`Sim/Supers.cs`, `UI/HudMe.cs`, `GameMe.cs`)
- Kinh nghiệm và 30 cấp cho nhân vật tự tạo: mỗi cấp một điểm cộng, xu tặng, mở dần kỹ năng và đồ hiếm; giày, mũ, áo, phụ kiện đều có chỉ số (`Sim/Growth.cs`)
- Nâng cấp nhân vật bằng xu: di chuyển, sức mạnh, cảm giác bóng, tầm với
- Thời tiết: gió đẩy bóng lệch (có mũi tên), mưa và tuyết làm bóng nảy thấp hơn; tự đổi theo mùa hoặc tự chọn (`Sim/Weather.cs`, `View/Skies.cs`)
- Sự kiện theo lịch: mùa đông, Tết, hè, Giáng sinh, mỗi dịp có đồ trang trí và bộ đồ riêng
- Vợt có chỉ số lực, xoáy, chuẩn; trận đầu có hướng dẫn; chia sẻ ảnh kết quả; mã sao lưu để chuyển máy; lời nhắc tuỳ chọn (`GameMore.cs`, `Phone.cs`, `Assets/Plugins/`)
- 9 ngôn ngữ (mặc định tiếng Anh): chữ nằm ở `Assets/Resources/Lang/<mã>.txt`
- Trận thường, giải đấu ba vòng, và "Tự giao lưu": bốn cao thủ máy tự đấu cho mình xem
- Luật: giao chéo sân, luật hai lần nảy, luật bếp (cả bàn chân và đà sau cú vô-lê), tính điểm theo đội giao
- Hình, âm thanh và sân đều dựng bằng code; tuỳ chọn nằm ở `Assets/Scripts/Sim/GameConfig.cs`

## Điều khiển trên máy tính
WASD / mũi tên để chạy, giữ rồi thả J (Mạnh), K (Nhẹ), L (Bổng). Phím cách để dùng kỹ năng.

## Lệnh
`tools/unity.sh test | webgl | android | aab | ios`; chụp từng màn trên bản web: `tools/web_tour.mjs`

- Hồ sơ đưa lên App Store và Google Play: `docs/STORE_SUBMISSION.md`, ảnh ở `store_screenshots/`
- Project Xcode đã xuất sẵn: nhánh `ios-xcode` (đẩy lại bằng `tools/ios_publish.sh`)
- Máy chủ phòng đấu: `bun server/room.mjs`, kiểm tra `bun test server`, đóng gói cho VPS Windows `tools/vps_pack.sh`; hai cửa sổ tự đấu qua đường truyền giả lập: `tools/duel.mjs`
- Ký bản Google Play: `tools/android_release.sh`; cập nhật đè app đã có: `tools/android_update.sh`; mất khoá thì tạo khoá mới: `tools/android_newkey.sh`

Skill packs page (hidden, nothing is for sale yet): build with `PACKS=1 bash tools/unity.sh webgl` to see it. Normal builds leave it out.
