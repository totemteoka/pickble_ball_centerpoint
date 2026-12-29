#!/bin/bash
# Tạo khoá tải lên MỚI và chứng chỉ PEM để xin Google đổi khoá (Play Console > App signing > Request upload key reset).
# Dùng: bash tools/android_newkey.sh <tên ngắn>   Kết quả nằm ở ~/keys, ngoài repo. Mật khẩu do bạn đặt và gõ vào đây.
cd "$(dirname "$0")/.."; [ -n "$1" ] || { sed -n 2,3p "$0"; exit 1; }
D="${KEYS_DIR:-$HOME/keys}"; mkdir -p "$D"; K="$D/$1-upload.jks"; C="$D/$1-upload.pem"; JK="/c/Program Files/Unity/Hub/Editor/6000.6.6f1/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin"
[ -e "$K" ] && { echo "Đã có $K, không ghi đè."; exit 1; }
while :; do
  read -rsp "Đặt mật khẩu mới (ít nhất 6 ký tự): " KP || exit 1; echo; read -rsp "Gõ lại lần nữa: " B || exit 1; echo
  [ ${#KP} -ge 6 ] && [ "$KP" = "$B" ] && break; echo "Mật khẩu quá ngắn hoặc hai lần không giống nhau, gõ lại nhé."
done; export KP
"$JK/keytool" -genkeypair -keystore "$(cygpath -w "$K")" -alias upload -keyalg RSA -keysize 2048 -validity 10000 -storepass:env KP -keypass:env KP -dname "CN=Upload" || exit 1
"$JK/keytool" -exportcert -rfc -keystore "$(cygpath -w "$K")" -alias upload -storepass:env KP -file "$(cygpath -w "$C")" || exit 1
echo; echo "XONG."; echo "Khoá, giữ kín và sao lưu ngay: $(cygpath -w "$K")"; echo "Chứng chỉ, gửi cho Google:     $(cygpath -w "$C")"
"$JK/keytool" -printcert -file "$(cygpath -w "$C")" | grep "SHA1:"
