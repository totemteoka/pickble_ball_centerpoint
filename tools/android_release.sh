#!/bin/bash
# Đóng bản Google Play có chữ ký thật. Lần đầu tự tạo khoá ở ~/keys (ngoài repo), mật khẩu do bạn đặt và gõ vào đây.
cd "$(dirname "$0")/.."; K="$HOME/keys/pickble-upload.jks"; mkdir -p "$HOME/keys"
JK="/c/Program Files/Unity/Hub/Editor/6000.6.6f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin"
read -rsp "Mật khẩu khoá (ít nhất 6 ký tự): " PICKLE_KEYPASS; echo; export PICKLE_KEYPASS PICKLE_KEYALIAS=upload
if [ ! -f "$K" ]; then
  read -rsp "Gõ lại lần nữa để tạo khoá mới: " B; echo; [ "$B" = "$PICKLE_KEYPASS" ] || { echo "Hai lần không giống nhau, chưa tạo gì."; exit 1; }
  "$JK/keytool" -genkeypair -keystore "$(cygpath -w "$K")" -alias upload -keyalg RSA -keysize 2048 -validity 10000 -storepass:env PICKLE_KEYPASS -keypass:env PICKLE_KEYPASS -dname "CN=Pickble Ball Center Point" || exit 1
  echo "Đã tạo $K. Sao lưu file này và mật khẩu ở nơi an toàn."
fi
"$JK/keytool" -list -keystore "$(cygpath -w "$K")" -alias upload -storepass:env PICKLE_KEYPASS >/dev/null || { echo "Sai mật khẩu."; exit 1; }
export PICKLE_KEYSTORE="$(cygpath -m "$K")"; bash tools/unity.sh aab && ls -la Builds/Android/*.aab
