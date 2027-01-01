#!/bin/bash
# Đóng gói máy chủ phòng đấu cho VPS Windows: tools/vps_pack.sh  ->  Builds/VPS/PickleRoom (chép cả thư mục lên VPS)
# Dùng bun.exe chính hãng có chữ ký chứ không tự gộp thành một file chạy: file không chữ ký bị Windows chặn.
set -e; cd "$(dirname "$0")/.."; bun test server; O=Builds/VPS/PickleRoom; mkdir -p $O; V=$(bun --version); B="$HOME/.bun/install/cache/bun-windows-x64-baseline-v$V"
[ -f "$B" ] || { echo "Chưa có Bun bản cho CPU đời cũ: $B"; exit 1; }
cp "$B" $O/bun.exe; cp server/room.mjs server/vps/* $O/; ls -la $O
