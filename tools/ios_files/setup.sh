#!/bin/bash
# Chạy một lần sau khi kéo về: bung file UnityRuntime (GitHub không nhận file trên 100 MB) và cấp quyền chạy.
set -e; cd "$(dirname "$0")"; F=Frameworks/UnityRuntime.framework/UnityRuntime
gzip -dc UnityRuntime.gz > "$F"; shasum -a 256 -c UnityRuntime.sha256
chmod +x "$F" *.sh; find Il2CppOutputProject/IL2CPP/build -type f \( ! -name '*.*' -o -name '*.dylib' \) -exec chmod +x {} +
xattr -dr com.apple.quarantine . 2>/dev/null || true
echo "Xong. Mở Unity-iPhone.xcodeproj, chọn Team rồi Archive."
