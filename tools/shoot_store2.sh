#!/bin/bash
# Chụp cảnh gốc cho bộ ảnh có online và padel: tools/shoot_store2.sh <url> <thư mục ra> <p|l|t|d|g>... ; cần biến PACK. Cảnh hai điện thoại (duo_a, duo_b) lấy từ tools/duel.mjs.
U=$1; O=$2; shift 2; cd "$(dirname "$0")/.."
S='^2027-07-01;*0,0,1,-4,0,1,0;~900;?0 Smash;~60;@1;*1,0,1,-1,0,3,0;~900;?2 Serve;?2 ;~250;@4;*2,0,4,-1,0,1,0;~900;?0 ;~120;@7;*2,0,1,-2,1;menu;club;~3000;@3;menu;me;~1300;@5;menu;~1200;supers;~300;supers;~900;@9;padelplay;~1500;*-1,0,0,-4,0,1,0;~1200;?0 Smash;~60;@padel'
declare -A Z=([p]="440 956 3" [l]="956 440 3" [t]="1376 1032 2" [d]="951 669 3" [g]="960 540 2")
for k in "$@"; do node tools/film.mjs $U "$O/$k" ${Z[$k]} "$S" & done; wait
