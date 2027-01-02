"""Nạp vào hai font của game mọi chữ mà Assets/Resources/Lang đang dùng nhưng font chưa có (chủ yếu Nhật, Hàn).
Chạy: python tools/add_letters.py <đường dẫn NotoSansCJK-Regular.ttc>   (cần fonttools; font lấy từ github.com/notofonts/noto-cjk)"""
import glob, os, sys
from fontTools.ttLib import TTCollection, TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.cu2quPen import Cu2QuPen
from fontTools.pens.transformPen import TransformPen
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
text={c for p in glob.glob('Assets/Resources/Lang/*.txt') for c in open(p,encoding='utf-8').read() if ord(c)>32}
src=next(x for x in TTCollection(sys.argv[1]).fonts if 'JP' in x['name'].getDebugName(4) and 'Mono' not in x['name'].getDebugName(4))
cm=src.getBestCmap(); gs=src.getGlyphSet(); K=2.048; D=15   # K: đổi cỡ 1000 sang 2048; D: chồng nét lệch cho đậm
for n in ('Wide','Cond'):
    o=f'Assets/Resources/Fonts/Pickle{n}.ttf'; t=TTFont(o); g=t['glyf']; have=t.getBestCmap(); need=sorted(ord(c) for c in text if ord(c) not in have)
    lost=[chr(c) for c in need if c not in cm]; assert not lost, lost
    for c in need:
        name='cjk%04X'%c; p=TTGlyphPen(None)
        for dx,dy in ((-D,-D),(D,-D),(-D,D),(D,D)): gs[cm[c]].draw(TransformPen(Cu2QuPen(p,2.0,reverse_direction=True),(K,0,0,K,dx*K,dy*K)))
        gl=p.glyph(); g[name]=gl; gl.recalcBounds(g); t['hmtx'][name]=(round(gs[cm[c]].width*K),getattr(gl,'xMin',0) or 0)
        for st in t['cmap'].tables:
            if st.isUnicode() and st.format in (4,12): st.cmap[c]=name
    if need: t['maxp'].numGlyphs=len(t.getGlyphOrder()); t.save(o)
    print(n,'thêm',len(need),'chữ:',''.join(map(chr,need)),os.path.getsize(o)//1024,'KB')
