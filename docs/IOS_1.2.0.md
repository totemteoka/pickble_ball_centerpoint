# iOS 1.2.0 (build 5): việc cần làm

Trên App Store đang là 1.0. Bỏ qua 1.1.0, nộp thẳng 1.2.0: gộp phần mới của 1.1, quảng cáo AdMob, chơi qua mạng, padel và 4 gói mua.

## 1. AdMob cho iOS (làm trước được, không cần chờ bản mới)

- [ ] **Ứng dụng** > app iOS > **Cài đặt ứng dụng** > thêm cửa hàng ứng dụng: tìm bằng mã `6853532531`. Liên kết xong AdMob tự xem xét, thường 2 tới 3 ngày. Trong lúc đó quảng cáo bị hạn chế.
- [ ] **Quyền riêng tư và thông báo**: tin nhắn giải thích IDFA phải được xuất bản cho app iOS. Bảng xin phép theo dõi của Apple chỉ hiện khi có tin này; thiếu thì Apple có thể từ chối.
- [ ] Cũng ở đó: tin nhắn quy định châu Âu và tiểu bang Hoa Kỳ phải chọn cả app iOS.

## 2. Sửa lỗi app-ads.txt

Trang App Store đang ghi trang web là địa chỉ GitHub, còn `app-ads.txt` nằm ở trang Firebase nên AdMob không tìm thấy.

- [ ] App Store Connect > phiên bản 1.2.0 > ô **Marketing URL**, điền cho **mọi ngôn ngữ** giống hệt nhau:

```
https://pickble-ball-center-point.web.app
```

- [ ] Ô Support URL giữ nguyên địa chỉ GitHub.
- [ ] Sau khi 1.2.0 lên store: AdMob > **Ứng dụng** > tab **app-ads.txt** > kiểm tra lại. Có thể mất tới 7 ngày.

## 3. Trên máy Mac

- [ ] Tải `GoogleService-Info.plist` từ Firebase (Cài đặt dự án > app iOS) về thư mục Tải về.

```
git clone -b ios-xcode --single-branch --depth 1 https://github.com/totemteoka/pickble_ball_centerpoint.git pickble-ios-120
cd pickble-ios-120
bash setup.sh
open Unity-iPhone.xcodeproj
```

- [ ] Đợi Xcode tải xong các gói Google Mobile Ads và Firebase, chọn Team, Any iOS Device (arm64), Product > Archive, Distribute App.
- [ ] Bản này chưa từng được biên dịch trên Mac. Có lỗi đỏ thì chụp lại.
- [ ] Cài từ TestFlight và thử: bảng xin phép theo dõi hiện ra, xem một video nhận thưởng (TestFlight dùng quảng cáo thử của Google, bấm được), mua một gói, chơi qua mạng giữa iPhone và một máy khác.

## 4. App Store Connect

- [ ] Nếu 1.1.0 chưa nộp: đổi số phiên bản thành 1.2.0. Nếu đang chờ duyệt: gỡ khỏi hàng duyệt rồi đổi.
- [ ] What's New: `docs/store/whats_new_ios_1.2.0.txt`. Mô tả, từ khoá: `docs/store/next/`.
- [ ] Ảnh: các thư mục `iphone_*` và `ipad_13` trong `store_screenshots/`.
- [ ] Gói mua: chưa có gói nào, tạo cả 4 theo mục 6, rồi chọn cả 4 vào lần nộp này.
- [ ] App Privacy: theo bảng ở mục 5 của `docs/ADS_RELEASE.md`. Chơi qua mạng không thêm mục nào: dữ liệu chỉ chuyển qua trong lúc đấu, không lưu.
- [ ] Age Ratings: Advertising **Yes**. Messaging and Chat **Yes** (người chơi bấm câu có sẵn cho nhau). User-Generated Content **No**.
- [ ] Ghi chú cho người duyệt, dán cả đoạn:

```
Pickleball Center Point is a pickleball game that can be played fully offline. No account or login is needed.
Play with a friend (Home > 2 players > Online) is optional and connects two devices with a 6-digit room code. To test it, create a room on one device and type the code on another. The web version can be the second device: https://totemteoka.github.io/pickble_ball_centerpoint/ . There is no free chat, only ready-made phrases. If a player loses connection, the computer plays for them until they return.
The app shows Google AdMob ads. A full-screen ad can appear between matches only after the player has finished at least 5 matches, with at least 3 matches and 4 minutes between ads. Reward videos are optional.
The consent form and the App Tracking Transparency request appear on the Home screen after the first finished match.
Four optional one-time packs (non-consumable) are sold with StoreKit 2: pack.icefire, pack.magic, pack.all, pack.noads.
Where to find them: Home > My player > Skills (tap Back on the short help page the first time) > Skill packs. Restore purchases is on the same page.
The Skill packs button appears once the App Store returns the prices, so please test with an internet connection.
Remove ads (pack.noads) and the Complete set (pack.all) turn off full-screen ads. Every skill in the packs can also be unlocked for free by playing. There are no random items.
Push notifications are sent only to players who turn on Reminders in Settings.
```

## 5. Làm sau được

- [ ] Khoá APNs (`.p8`) cho thông báo sự kiện: Apple Developer > Keys, rồi tải lên Firebase. Thiếu thì game vẫn chạy, chỉ chưa nhận được tin.

## 6. Tạo 4 gói mua

Trước hết: App Store Connect > Business > Agreements, hợp đồng **Paid Apps** phải là **Active** (kèm tài khoản ngân hàng và thuế). Chưa Active thì game không lấy được giá và nút mua không hiện.

App > Monetization > In-App Purchases > dấu +, loại **Non-Consumable**:

| Product ID | Reference Name | Giá (USD) | Display Name | Description |
|---|---|---|---|---|
| `pack.icefire` | Ice and fire | 1.99 | Ice and fire | Ice shot and Dragon fire, gear included |
| `pack.magic` | Magic tricks | 1.99 | Magic tricks | Ghost ball and Copycat balls, gear included |
| `pack.all` | Complete set | 4.99 | Complete set | 4 special skills and gear, no pop-up ads |
| `pack.noads` | Remove ads | 2.99 | Remove ads | No pop-up ads. Reward videos stay optional |

Mỗi gói: Availability mọi nước, giá gốc United States, thêm English (U.S.), ảnh duyệt `store_screenshots/iap_review.png`, không bật Family Sharing. Đủ thì gói ghi **Ready to Submit**. Product ID gõ sai là không sửa được, phải tạo mã khác và sửa game.

Trên trang phiên bản 1.2.0: mục **In-App Purchases and Subscriptions**, chọn cả 4 gói trước khi bấm nộp.
