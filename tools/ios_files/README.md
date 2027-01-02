# Pickleball Center Point: project Xcode

Project do Unity 6000.6.6f1 xuất ra trên Windows. Mã app: `com.nicepeople.pickleball.center.point`, bản 1.2.0 (build 5), có 4 gói mua một lần qua StoreKit 2 (`Store.swift`), quảng cáo AdMob (`Ads.mm`) và thông báo đẩy Firebase (`Push.mm`).

```
git clone -b ios-xcode --single-branch --depth 1 https://github.com/totemteoka/pickble_ball_centerpoint.git pickble-ios
cd pickble-ios
bash setup.sh
open Unity-iPhone.xcodeproj
```

Trước tiên tải `GoogleService-Info.plist` từ Firebase (Cài đặt dự án > app iOS) về thư mục Tải về của máy Mac: file này không để trên GitHub, `setup.sh` tự chép vào. Nhớ chạy `setup.sh` trước khi mở Xcode. Trong Xcode: target Unity-iPhone > Signing & Capabilities, chọn Team. Lần đầu mở, đợi Xcode tải xong các Swift Package (Google Mobile Ads, Firebase); cần có mạng. Mục Push Notifications đã bật sẵn, chọn Team xong Xcode tự đăng ký. Chọn Any iOS Device (arm64) > Product > Archive.

Đừng sửa mã trong nhánh này: mỗi lần xuất lại từ Unity sẽ ghi đè.
