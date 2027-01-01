#!/bin/bash
# Chụp cảnh gốc cho ảnh store: tools/shoot_store.sh <url> <thư mục ra> ; cần biến PACK (dữ liệu mẫu). Sau đó chạy tools/make_store_shots.py
U=$1; O=$2; cd "$(dirname "$0")/.."
S='^2027-07-01;*0,0,1,-4,0,1,0;~900;?0 Smash;~60;@1;*3,0,1,13,0,1,0;~900;?0 Drive;~90;@2;*0,0,1,0,0,1,0;~900;?0 Drive;~90;@2b;*1,0,1,-1,0,3,0;~900;?2 Serve;?2 ;~250;@4;*2,0,4,-1,0,1,0;~900;?0 ;~120;@7;*0,1,1,-1,0,3,0;~900;?2 Serve;?2 ;~250;@7b;*2,0,1,-5,1,0,0;~5200;@6;*2,0,1,-2,1;menu;club;~3000;@3;menu;me;~1300;@5;menu;career;~1300;@8;menu;~1200;supers;~300;supers;~900;@9'
go(){ node tools/film.mjs $U "$O/$1" $2 $3 $4 "$S"; }
go p 440 956 3 & go l 956 440 3 & wait; go t 1376 1032 2 & go g 960 540 2 & wait; go d 951 669 3
