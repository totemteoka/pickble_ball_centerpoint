#!/bin/bash
# Chạy một lần sau khi kéo về: bung file UnityRuntime (GitHub không nhận file trên 100 MB) và cấp quyền chạy.
set -e; cd "$(dirname "$0")"; F=Frameworks/UnityRuntime.framework/UnityRuntime
gzip -dc UnityRuntime.gz > "$F"; shasum -a 256 -c UnityRuntime.sha256
G=GoogleService-Info.plist   # cấu hình Firebase không để trên GitHub: lấy từ thư mục Tải về
if [ ! -f $G ]; then for d in "$HOME/Downloads" "$HOME/Desktop"; do [ -f "$d/$G" ] && cp "$d/$G" . && break; done; fi
[ -f $G ] || { echo "THIẾU $G: vào Firebase > Cài đặt dự án > app iOS, tải file này về thư mục Tải về (Downloads), rồi chạy lại: bash setup.sh"; exit 1; }
grep -q "com.nicepeople.pickleball.center.point" $G || { echo "$G này là của app khác. Hãy xoá nó ở thư mục Tải về, tải đúng file của app Pickleball rồi chạy lại."; rm -f $G; exit 1; }
chmod +x "$F" *.sh; find Il2CppOutputProject/IL2CPP/build -type f \( ! -name '*.*' -o -name '*.dylib' \) -exec chmod +x {} +
xattr -dr com.apple.quarantine . 2>/dev/null || true
echo "Xong. Mở Unity-iPhone.xcodeproj, chọn Team rồi Archive."
