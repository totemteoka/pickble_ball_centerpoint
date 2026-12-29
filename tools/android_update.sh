#!/bin/bash
# Đóng bản cập nhật cho một app ĐÃ CÓ trên Google Play, ký bằng khoá tải lên của chính app đó.
# Dùng: bash tools/android_update.sh <mã app> <versionCode mới> <đường dẫn keystore>
# versionCode phải lớn hơn số cao nhất từng tải lên. Tên khoá và mật khẩu gõ khi được hỏi, không lưu ở đâu cả.
cd "$(dirname "$0")/.."; [ $# = 3 ] && [ -f "$3" ] || { sed -n 2,4p "$0"; [ -n "$3" ] && echo "Không thấy file: $3"; exit 1; }
JK="/c/Program Files/Unity/Hub/Editor/6000.6.6f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin"; K="$(cygpath -m "$(realpath "$3")")"
read -rsp "Mật khẩu keystore: " PICKLE_STOREPASS; echo; export PICKLE_STOREPASS
"$JK/keytool" -list -keystore "$K" -storepass:env PICKLE_STOREPASS | grep -i "PrivateKeyEntry\|error\|SHA" || { echo "Không mở được keystore."; exit 1; }
read -rp "Tên khoá (alias, là chữ đầu dòng ở trên): " PICKLE_KEYALIAS; read -rsp "Mật khẩu khoá (Enter nếu giống mật khẩu keystore): " PICKLE_KEYPASS; echo
export PICKLE_KEYALIAS PICKLE_KEYPASS="${PICKLE_KEYPASS:-$PICKLE_STOREPASS}" PICKLE_KEYSTORE="$K" PICKLE_ID="$1" PICKLE_BUILDNO="$2"
"$JK/keytool" -exportcert -keystore "$K" -alias "$PICKLE_KEYALIAS" -storepass:env PICKLE_STOREPASS 2>/dev/null | sha1sum | awk '{print "SHA-1 của khoá này (so với Play Console > App signing > Upload key certificate): " toupper($1)}'
bash tools/unity.sh aab && ls -la "Builds/Android/$1.aab"
