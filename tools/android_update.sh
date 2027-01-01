#!/bin/bash
# Đóng bản cập nhật cho một app ĐÃ CÓ trên Google Play, ký bằng khoá tải lên của chính app đó.
# Dùng: bash tools/android_update.sh <mã app> <versionCode mới> <đường dẫn keystore> [tên phiên bản, ví dụ 2.0.0]
# versionCode phải lớn hơn số cao nhất từng tải lên. Tên khoá và mật khẩu gõ khi được hỏi, không lưu ở đâu cả.
cd "$(dirname "$0")/.."; [ $# -ge 3 ] && [ -f "$3" ] || { sed -n 2,4p "$0"; [ -n "$3" ] && echo "Không thấy file: $3"; exit 1; }
JK="/c/Program Files/Unity/Hub/Editor/6000.6.6f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin"; K="$(cygpath -m "$(realpath "$3")")"
for i in 1 2 3 4 5; do
  read -rsp "Mật khẩu keystore: " PICKLE_STOREPASS || exit 1; export PICKLE_STOREPASS; echo "(nhận ${#PICKLE_STOREPASS} ký tự)"
  L="$("$JK/keytool" -list -keystore "$K" -storepass:env PICKLE_STOREPASS 2>/dev/null | grep PrivateKeyEntry | cut -d, -f1)"; [ -n "$L" ] && break; echo "Chưa đúng, gõ lại."
done
[ -n "$L" ] || { echo "Không mở được keystore: sai mật khẩu hoặc file không có khoá ký."; exit 1; }
if [ "$(echo "$L" | wc -l)" = 1 ]; then PICKLE_KEYALIAS="$L"; else echo "Các khoá trong file:"; echo "$L"; read -rp "Gõ tên khoá cần dùng: " PICKLE_KEYALIAS; fi
F="$("$JK/keytool" -list -v -keystore "$K" -alias "$PICKLE_KEYALIAS" -storepass:env PICKLE_STOREPASS 2>/dev/null | grep -E "SHA1:|SHA256:")"; [ -n "$F" ] || { echo "Không có khoá tên $PICKLE_KEYALIAS."; exit 1; }
echo "Khoá: $PICKLE_KEYALIAS. So hai mã này với Play Console > App signing > Upload key certificate:"; echo "$F"
# thử mở khoá bằng luôn mật khẩu keystore (kho .jks mới luôn trùng nhau); không mở được mới hỏi riêng
opens(){ "$JK/keytool" -certreq -keystore "$K" -alias "$PICKLE_KEYALIAS" -storepass:env PICKLE_STOREPASS -keypass:env PICKLE_KEYPASS >/dev/null 2>&1; }
export PICKLE_KEYPASS="$PICKLE_STOREPASS"; until opens; do read -rsp "Khoá này có mật khẩu riêng, gõ mật khẩu khoá: " PICKLE_KEYPASS || exit 1; echo; done
export PICKLE_KEYALIAS PICKLE_KEYSTORE="$K" PICKLE_ID="$1" PICKLE_BUILDNO="$2" PICKLE_VERSION="$4"
bash tools/unity.sh aab && ls -la "Builds/Android/$1.aab"
