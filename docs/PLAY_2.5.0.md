# Google Play 2.5.0 (mã phiên bản 1005): việc cần làm

Làm theo thứ tự. Câu trả lời ghi sẵn bên dưới, nguồn là cách game đang chạy thật.

## Trước khi gửi

- [ ] Cài `Pickleball-thu-online.apk` trên hai điện thoại thật: vào chung phòng, một người tắt mạng khoảng 20 giây rồi bật lại. Máy phải đánh thay, rồi trả lại chỗ đúng tỉ số.
- [ ] Nên làm: cập nhật máy chủ bằng `PickleRoom-capnhat` (giữ chỗ 10 phút thay vì 60 giây). Không làm thì game vẫn chạy.

## Cần thay trên Play Console

| Chỗ | Việc | Lấy ở đâu |
|---|---|---|
| Bản phát hành | Tải AAB 2.5.0 lên, dán phần Có gì mới | `docs/store/whats_new_2.5.0.txt`, dán cả file một lần |
| Mức phân loại nội dung | Làm lại bảng câu hỏi | mục dưới |
| An toàn dữ liệu | Thêm một loại dữ liệu | mục dưới |
| Mô tả ngắn, mô tả đầy đủ | Thay bằng bản mới | `docs/store/next/`, mỗi ngôn ngữ một file |
| Ảnh chụp màn hình | Thay cả 8 ảnh | `store_screenshots/google_play/` |

Giữ nguyên: quảng cáo (Có), mã nhận dạng cho quảng cáo, đối tượng 13 trở lên, chính sách quyền riêng tư (đã có phần chơi qua mạng), các gói mua, biểu tượng, ảnh nền.

## Mức phân loại nội dung

Bản cũ khai là người chơi không tương tác với nhau. Bản này có chơi qua mạng nên phải khai lại.

- Người dùng có tương tác hoặc trao đổi nội dung với nhau: **Có**. Họ đánh chung trận và bấm câu có sẵn.
- Trò chuyện tự do, giọng nói, gửi ảnh, nội dung do người dùng tạo: **Không**.
- Chia sẻ vị trí cho người khác: **Không**.
- Bán hàng kỹ thuật số: **Có**. Vật phẩm ngẫu nhiên phải trả tiền: **Không**.
- Bạo lực, cờ bạc, tình dục, chất kích thích, ngôn từ thô tục: **Không**.

## An toàn dữ liệu

Giữ các mục đã khai từ 2.3.0, thêm:

| Loại | Thu thập | Chia sẻ | Xử lý tạm thời | Bắt buộc | Mục đích |
|---|---|---|---|---|---|
| Hoạt động trong ứng dụng > Hành động khác | Có | Không | Có | Không, người dùng chọn được | Chức năng của ứng dụng |

Lý do: khi chơi qua mạng, nước đánh và câu bấm sẵn đi qua máy chủ, chỉ nằm trong bộ nhớ và không lưu. Theo hướng dẫn của Google thì dữ liệu chỉ xử lý tạm thời có thể không cần khai; khai vào cho chắc. Mã hoá khi truyền: **Có**.

## Gửi

- [ ] Nếu 2.4.0 (1004) còn đang xem xét: cứ gửi 2.5.0, bản mới thay bản cũ. Phần Có gì mới đã gộp điểm chính của 2.4.0.
- [ ] Vào **Tổng quan về việc xuất bản**, kiểm tra đủ các thay đổi, rồi gửi đi xem xét.

## Sau khi lên

- [ ] Người dùng bản cũ và bản mới không vào chung phòng được, game báo cập nhật.
- [ ] Nhìn `https://play.pickleballcenterpoint.online/health` để biết số phòng và số người đang chơi.
- [ ] iOS: chờ 1.1.0 duyệt xong mới làm bản có online và padel.
