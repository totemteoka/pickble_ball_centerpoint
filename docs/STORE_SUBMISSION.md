# Pickleball Center Point: thông tin nộp App Store và Google Play

- Mã app (cả hai store): `com.nicepeople.pickleball.center.point`. Sau lần nộp đầu không đổi được.
- Bản iOS đang chuẩn bị: **1.2.0**, build **5**, xem `docs/IOS_1.2.0.md`. Bản đang có trên App Store là 1.0. Các câu trả lời về quảng cáo ở dưới là của bản cũ.
- **App Store:** không có quảng cáo. Từ 1.1 **có** 3 gói kĩ năng mua một lần, xem mục 9.
- **Google Play:** từ 2.3.0 có quảng cáo, từ 2.5.0 có chơi qua mạng. Câu trả lời mới nhất ở `docs/PLAY_2.5.0.md` và `docs/ADS_RELEASE.md`, không dùng các câu trả lời Google Play bên dưới.
- Chơi dọc và ngang, iPhone, iPad, Android 8.0 trở lên. 9 thứ tiếng, mặc định tiếng Anh.

> Phần trong khung là chữ dán vào store. Chữ ngoài khung là hướng dẫn cho bạn.

## 1. Bạn cần tự làm

- [ ] Đăng ký mã app trên developer.apple.com, rồi tạo app mới trong App Store Connect và Play Console. Tên chỉ chắc chắn giữ được khi tạo xong.
- [ ] Chọn email hỗ trợ cho Google Play (bắt buộc) và phần liên hệ App Review.
- [ ] Trên Mac: kéo nhánh `ios-xcode`, chạy `setup.sh`, chọn Team, Archive. Xem mục 6.
- [ ] Trên Windows: chạy một lệnh để tạo khoá và đóng file AAB. Xem mục 7.
- [ ] Chơi thử trên ít nhất một iPhone và một máy Android thật.
- [ ] Nhờ người bản xứ đọc lại các bản dịch nếu có điều kiện.

## 2. Chữ trên trang store

Mỗi tiếng một file trong `docs/store/`, đủ tên, phụ đề, từ khoá, mô tả ngắn và mô tả dài. Cả 9 file đã kiểm giới hạn ký tự.

`en` · `vi` · `es` · `pt` · `fr` · `de` · `id` · `ja` · `ko`

Muốn sửa thì sửa `tools/make_listing.py` rồi chạy lại, chương trình báo ngay nếu có dòng quá dài.

What's New / Release notes của bản 1.1: lấy ở cuối mỗi file trong `docs/store/`, đủ 9 tiếng, dưới 500 ký tự nên dùng được cho cả hai store.

Bản 1.0 đã được duyệt. Tạo phiên bản 1.1.0 trong App Store Connect rồi dán chữ và ảnh mới. Nhớ thay cả mô tả: mô tả cũ ghi "no in-app purchases", không còn đúng.

## 3. Các ô chung

| Ô | App Store | Google Play |
|---|---|---|
| Ngôn ngữ chính | English (U.S.) | English (United States) |
| Loại | Game | Game |
| Danh mục | Games: Sports, phụ: Casual | Sports |
| Giá | Free | Free (đã để Free thì không đổi sang trả phí được) |
| Quảng cáo | không | No, my app does not contain ads |
| Mua trong app | có, 3 gói mua một lần (Non-Consumable) | có, 3 gói mua một lần |
| SKU | `pickleball-center-point` | |
| Copyright | `2026` + tên trên tài khoản developer | |
| Privacy Policy | `https://totemteoka.github.io/pickble_ball_centerpoint/support.html#privacy` | như bên |
| Support / Website | `https://totemteoka.github.io/pickble_ball_centerpoint/support.html` | như bên |
| Trang xoá dữ liệu (nếu được hỏi) | | `https://totemteoka.github.io/pickble_ball_centerpoint/support.html#delete` |

## 4. Các bảng câu hỏi

**App Store, App Privacy:** Data Not Collected. Có gói mua vẫn giữ nguyên: Apple xử lý thanh toán, game không gửi gì về cho bạn.

**App Store, Age Rating:** trả lời No hoặc None ở mọi câu. Trong game không có bạo lực, cờ bạc, hộp quà ngẫu nhiên, chat hay nội dung người dùng đăng. Quà mỗi ngày là số xu cố định, hiện trước.

**App Store, Export Compliance:** không dùng mã hoá riêng. File Info.plist đã ghi sẵn nên thường sẽ không bị hỏi.

**App Store, Content Rights:** không chứa nội dung của bên thứ ba cần xin phép.

**Google Play, Data safety:** app có thu thập hay chia sẻ dữ liệu người dùng không: **No**. Lời nhắc hẹn ngay trên máy và mã sao lưu do người chơi tự gửi, nên câu trả lời này vẫn đúng. Nút Góp ý chỉ mở một Google Form trong trình duyệt, không bắt buộc và không hỏi tên hay email; trang chính sách đã ghi rõ.

**Google Play, Content rating (IARC):** nhóm Game, trả lời No ở mọi câu, **trừ** câu có bán hàng kỹ thuật số không: **Yes**. Không có vật phẩm ngẫu nhiên phải trả tiền.

**Google Play, Target audience:** nên chọn 13 trở lên. Chọn cả trẻ dưới 13 tuổi thì phải theo thêm chính sách Families, phiền hơn khi sau này thêm quảng cáo.

**Google Play, các mục khác:** App access: mọi tính năng dùng được không cần đăng nhập. Advertising ID: No. Government, Financial, Health: No. News: No.

## 5. Ghi chú cho người duyệt (App Review Notes)

```
Pickleball Center Point is a fully offline pickleball game with doubles and 1 vs 1 singles modes.
No account or login is needed. There are no ads.
Three optional one-time packs (non-consumable) are sold with StoreKit 2: pack.icefire, pack.magic, pack.all.
Where to find them: Home > My player > Skills (tap Back on the short help page the first time) > Skill packs. Restore purchases is on the same page.
The Skill packs button appears once the App Store returns the prices, so please test with an internet connection.
Every skill in the packs can also be unlocked for free by playing. There are no random items.
Coins are earned only by playing and can be spent only on in-game items and upgrades.
Reminders are optional local notifications. They are off until the player turns them on.
To start quickly: tap Quick match, tap Random, then tap Start match.
Hold the Drive button and let go to serve. Your player runs to the ball automatically.
The game supports both portrait and landscape.
The rating request uses the system rating dialog and never blocks play.
```

Tài khoản demo: không cần, bỏ chọn Sign-in required.

## 6. iOS: build trên Mac

```
git clone -b ios-xcode --single-branch --depth 1 https://github.com/totemteoka/pickble_ball_centerpoint.git pickble-ios
cd pickble-ios
bash setup.sh
open Unity-iPhone.xcodeproj
```

1. `setup.sh` phải chạy trước khi mở Xcode: nó bung một file lớn mà GitHub không nhận nguyên bản và cấp quyền chạy.
2. Target Unity-iPhone, tab Signing & Capabilities, chọn Team.
3. Chọn Any iOS Device (arm64), rồi Product > Archive.
4. Distribute App > App Store Connect > Upload.

Lần sau muốn cập nhật thì trên máy Windows chạy `bash tools/unity.sh ios` rồi `bash tools/ios_publish.sh`, và trên Mac kéo lại từ đầu.

Project này được xuất trên Windows, nên lỗi biên dịch (nếu có) chỉ hiện ra khi Archive trên Mac.

## 7. Android: đóng file cho Google Play

Bản nộp phải ký bằng khoá riêng của bạn. Mở PowerShell trong thư mục `pickle_beach`:

```
& "C:\Program Files\Git\bin\bash.exe" tools/android_release.sh
```

Lần đầu chương trình hỏi mật khẩu bạn tự đặt rồi tạo khoá ở `keys\pickble-upload.jks` trong thư mục người dùng. **Sao lưu file này và mật khẩu, đừng đưa lên git.** Xong thì tải `Builds\Android\PickbleBallCenterPoint.aab` lên Play Console, giữ Play App Signing ở chế độ mặc định.

File AAB có sẵn trước khi chạy lệnh này chỉ ký bằng khoá thử, Google sẽ không nhận.

Muốn đăng đè lên một app đã có sẵn trên Google Play thì dùng `tools/android_update.sh <mã app> <versionCode mới> <keystore cũ>`: phải có đúng khoá tải lên của app đó, và versionCode phải lớn hơn số cao nhất từng tải lên.

Tài khoản Play cá nhân mở sau tháng 11/2023 phải chạy closed testing với ít nhất 12 người trong 14 ngày liên tục rồi mới được lên production. Tài khoản tổ chức thì không cần.

## 8. Ảnh

Trong `store_screenshots/`, mỗi cỡ 8 ảnh có tiêu đề tiếng Anh, chụp từ chính game. Thứ tự: cú đập, 16 kĩ năng, câu lạc bộ, hai người một máy, đánh đơn hoặc đôi, tạo nhân vật, sân và thời tiết, hành trình. Làm lại: `tools/shoot_store.sh` rồi `tools/make_store_shots.py`.

Video nằm ở `store_screenshots/video/` (không đưa lên git vì nặng): `promo_landscape.mp4` (đăng YouTube rồi dán link vào ô Video của Google Play), `promo_vertical.mp4` để chạy quảng cáo và đăng Shorts, `app_store_preview_886x1920.mp4` cho ô App Preview. Làm lại: `tools/film.mjs`, `tools/webm_wav.mjs` rồi `tools/make_promo.py` (thêm `wide` cho bản ngang).

| Thư mục | Cỡ | Dùng cho |
|---|---|---|
| `iphone_6.9_landscape` | 2868 x 1320 | App Store, iPhone 6.9" |
| `iphone_6.9_portrait` | 1320 x 2868 | App Store, iPhone 6.9", ảnh dọc thêm |
| `iphone_6.3_landscape` | 2622 x 1206 | App Store, iPhone 6.1"/6.3" (ô medium display) |
| `iphone_6.3_portrait` | 1206 x 2622 | như trên, ảnh dọc |
| `iphone_duo` | 2853 x 2007 | App Store, iPhone Duo |
| `ipad_13` | 2752 x 2064 | App Store, iPad 13" |
| `google_play` | 1920 x 1080 | Google Play, điện thoại và máy tính bảng |
| `icon_1024.png` | 1024 x 1024, không trong suốt | App Store (đã nằm sẵn trong app) |
| `icon_512.png` | 512 x 512 | Google Play |
| `feature_1024x500.png` | 1024 x 500 | Google Play, Feature graphic |

## 9. App Store: ba gói kĩ năng

1. App Store Connect > **Business**: Paid Apps Agreement phải ở trạng thái **Active** (cần tài khoản ngân hàng và thuế). Chưa Active thì App Store không trả giá, và nút Gói kĩ năng không hiện.
2. Vào app > **In-App Purchases** > dấu +, chọn **Non-Consumable**. Tạo 3 gói, Product ID gõ đúng từng chữ và không sửa được sau khi lưu:

| Product ID | Reference Name | Giá gợi ý |
|---|---|---|
| `pack.icefire` | Ice and fire | 1.99 USD |
| `pack.magic` | Magic tricks | 1.99 USD |
| `pack.all` | Complete set | 2.99 USD |

3. Mỗi gói điền: Availability (mọi nước), giá, Display Name và Description trong `docs/store/app_store_packs.md`, ảnh duyệt `store_screenshots/iap_review.png`. Không bật Family Sharing. Đủ thì gói chuyển sang **Ready to Submit**.
4. Lần đầu bán gói thì phải nộp gói **cùng** phiên bản mới: thêm cả 3 gói và bản 1.1.0 vào một lần nộp, rồi mới bấm Submit for Review.
5. Thử trước khi nộp: Users and Access > Sandbox, tạo tài khoản thử; cài bản TestFlight, mua một gói, xoá game, cài lại, bấm Khôi phục giao dịch.
