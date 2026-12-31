# Pickble Ball Center Point: project Xcode

Project do Unity 6000.6.6f1 xuất ra trên Windows. Mã app: `com.nicepeople.pickleball.center.point`, bản 1.1.0 (build 3), có 3 gói mua một lần qua StoreKit 2 (`Store.swift`).

```
git clone -b ios-xcode --single-branch --depth 1 https://github.com/totemteoka/pickble_ball_centerpoint.git pickble-ios
cd pickble-ios
bash setup.sh
open Unity-iPhone.xcodeproj
```

Nhớ chạy `setup.sh` trước khi mở Xcode. Trong Xcode: target Unity-iPhone > Signing & Capabilities, chọn Team. Chọn Any iOS Device (arm64) > Product > Archive.

Đừng sửa mã trong nhánh này: mỗi lần xuất lại từ Unity sẽ ghi đè.
