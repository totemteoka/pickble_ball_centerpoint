# Bản có quảng cáo: iOS 1.2.0 và Android 2.3.0

Chỉ dùng sau khi iOS 1.1.0 và Android 2.2.0 đã phát hành. Chữ trên store của bản này nằm ở `docs/store/next/`.

## 1. Trong AdMob

- **Privacy & messaging**: tạo và Publish tin nhắn European regulations, US states, và IDFA explainer (cho iPhone). Chưa Publish thì người chơi châu Âu không thấy quảng cáo.
- **Blocking controls**: chặn nhóm cờ bạc, hẹn hò, rượu; mức nội dung tối đa PG.
- Liên kết app với trang store để AdMob duyệt. Chưa duyệt thì quảng cáo ra rất ít.
- Không tự bấm vào quảng cáo thật của mình. Bản cài thử (APK, Xcode, TestFlight) đã dùng quảng cáo thử của Google.

## 2. Gói mua

| Product ID | Tên | Giá | Loại |
|---|---|---|---|
| `pack.noads` | Remove ads | 2.99 USD | App Store: Non-Consumable. Google Play: one-time product, lựa chọn Buy, bấm Activate |
| `pack.all` | Complete set | 2.99 thành **4.99 USD** | sửa giá và mô tả, chỉ khi bản này lên store |

Tên và mô tả 9 tiếng cho App Store: `docs/store/next/app_store_packs.md`. Gói mới phải nộp cùng bản 1.2.0. Mô tả trên Google Play: "No more pop-up ads. Reward videos stay optional. Buy once, keep forever."

## 3. Firebase và Apple

- Apple Developer > Keys: tạo khoá APNs (`.p8`), tải lên Firebase > Project settings > Cloud Messaging, mục app iOS. Khoá chỉ tải về được một lần, cất kỹ, không đưa lên git.
- Gửi tin: Firebase > Messaging > New campaign > Notifications. Ở Target chọn **Topic**: `news` là mọi người, `news_en`, `news_vi`, `news_es`, `news_pt`, `news_fr`, `news_de`, `news_id`, `news_ja`, `news_ko` là từng ngôn ngữ. Chỉ người đã bật Lời nhắc mới nhận.
- Mỗi tuần nên gửi tối đa một tin. Tin quảng bá đồ bán cần người chơi đồng ý riêng theo luật của Apple, nên chỉ báo sự kiện và phần thưởng trong game.

## 4. Google Play Console

- **Ads**: Yes, my app contains ads.
- **Advertising ID**: Yes, dùng cho Advertising or marketing, và Analytics, và Fraud prevention.
- **Data safety**: có thu thập và chia sẻ dữ liệu: **Yes**. Mã hoá khi truyền: **Yes**. Không có tài khoản.

| Loại dữ liệu | Thu thập | Chia sẻ | Mục đích |
|---|---|---|---|
| Location > Approximate location | có | có | Advertising, Analytics, Fraud prevention |
| App activity > App interactions | có | có | Advertising, Analytics, Fraud prevention |
| App info and performance > Crash logs, Diagnostics | có | có | Advertising, Analytics, Fraud prevention |
| Device or other IDs | có | có | Advertising, Analytics, Fraud prevention, App functionality (gửi thông báo) |

- **Target audience**: 13 trở lên, không chọn nhóm trẻ em.

## 5. App Store Connect, App Privacy

Đổi từ Data Not Collected sang các mục sau. Cột Tracking là câu "used for tracking".

| Loại | Mục đích | Gắn với danh tính | Tracking |
|---|---|---|---|
| Location > Coarse Location | Third-Party Advertising, Analytics | có | có |
| Identifiers > Device ID | Third-Party Advertising, Analytics, App Functionality | có | có |
| Usage Data > Product Interaction | Third-Party Advertising, Analytics | có | có |
| Usage Data > Advertising Data | Third-Party Advertising, Analytics | có | có |
| Diagnostics > Crash Data, Performance Data | Third-Party Advertising, Analytics | không | không |

**Age Ratings**: câu Advertising trả lời **Yes**.

**Ghi chú cho người duyệt** (thêm vào đoạn ở `STORE_SUBMISSION.md` mục 5, thay câu "There are no ads."):

```
The app shows Google AdMob ads. A full-screen ad can appear between matches only after the player has finished at least 5 matches, with at least 3 matches and 4 minutes between ads. Reward videos are optional.
The consent form and the App Tracking Transparency request appear on the Home screen after the first finished match.
The Remove ads pack (pack.noads) and the Complete set (pack.all) turn off full-screen ads. Both are on the Skill packs page.
Push notifications are sent only to players who turn on Reminders in Settings.
```

## 6. Trước khi phát hành

0. Chỉ chạy `tools/ios_publish.sh` khi 1.1.0 đã duyệt xong.
1. Đăng chính sách riêng tư mới (`support.html`) lên web.
2. Cài bản thử trên máy thật: xem một video nhận thưởng, mua `pack.noads` bằng tài khoản thử, xoá game, cài lại, bấm Khôi phục giao dịch.
3. Gửi một tin thử tới chủ đề `news`.
