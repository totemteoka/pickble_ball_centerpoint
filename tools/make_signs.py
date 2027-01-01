"""Biển hiệu và chữ sân tiếng Anh cho mọi tiếng trừ tiếng Việt, vẽ đè lên bản gốc: python tools/make_signs.py (chạy sau make_art.py)"""
import os, re, uuid
from PIL import Image, ImageDraw, ImageFont
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources')); F = 'Fonts/PickleCond.ttf'; FX = 'Fonts/PickleWide.ttf'
def fit(p, t, w, h):
    s = h
    while s > 8:
        f = ImageFont.truetype(p, s); b = f.getbbox(t)
        if b[2] - b[0] <= w and b[3] - b[1] <= h: return f
        s -= 2
def save(im, src, n):
    im.save(f'Tex/{n}.png'); m = f'Tex/{n}.png.meta'
    if not os.path.exists(m): open(m, 'w', newline='\n').write(re.sub(r'guid: \w+', 'guid: ' + uuid.uuid4().hex, open(f'Tex/{src}.png.meta').read(), count=1))
def atlas(src, rows):
    im = Image.open(f'Tex/{src}.png').convert('RGB'); d = ImageDraw.Draw(im)
    for row, bg, fg, t, x0, x1, st, p in rows:
        y = row * 256; d.rectangle((x0, y, x1 - 1, y + 255), fill=bg)
        if st: d.rectangle((x0, y + 10, x1 - 1, y + 18), fill=st); d.rectangle((x0, y + 236, x1 - 1, y + 244), fill=st)
        d.text(((x0 + x1) // 2, y + 128), t, font=fit(p, t, (x1 - x0) * .90, 150), fill=fg, anchor='mm')
    return im
a = atlas('signs', [(0, (196, 48, 38), (255, 224, 120), 'CENTER POINT PICKLEBALL', 0, 2048, (230, 96, 70), FX), (1, (24, 104, 124), (250, 246, 230), 'PLAY HARD. HAVE FUN!', 0, 2048, (60, 150, 165), FX), (2, (18, 92, 96), (255, 224, 120), 'SEA BREEZE', 0, 1024, None, FX), (2, (245, 240, 225), (24, 92, 130), 'FRESH COCONUT · JUICE', 1024, 2048, None, F), (3, (24, 92, 150), (255, 255, 255), 'SUNNY BEACH OPEN', 0, 2048, (250, 200, 70), FX), (6, (120, 72, 40), (250, 236, 200), 'HOME          AWAY', 1024, 2048, None, F)])
d = ImageDraw.Draw(a); d.rectangle((0, 1536, 1023, 1640), fill=(24, 104, 150)); d.text((512, 1588), 'BEACH RULES', font=ImageFont.truetype(FX, 60), fill=(255, 255, 255), anchor='mm'); save(a, 'signs', 'signs_en')
save(atlas('signs2', [(0, (16, 20, 44), (120, 220, 255), 'PICKLEBALL ARENA', 0, 2048, (255, 184, 44), FX), (1, (26, 18, 44), (255, 150, 190), 'CENTER POINT COURT', 0, 2048, (90, 220, 230), FX), (2, (176, 32, 28), (255, 222, 96), 'VILLAGE PICKLEBALL FAIR', 0, 2048, (255, 200, 70), FX), (3, (20, 30, 60), (255, 255, 255), 'OFFICIALS', 0, 1024, None, FX), (4, (12, 16, 40), (255, 196, 60), 'CENTER POINT TOUR', 0, 2048, (60, 120, 255), FX), (5, (120, 24, 20), (255, 214, 90), 'TOWN HALL', 0, 1024, None, FX), (5, (238, 226, 190), (110, 60, 30), 'ICED TEA · SWEETS', 1024, 2048, None, F)]), 'signs2', 'signs2_en')
for n, t in (('court_text', 'SUNNY BEACH'), ('court_text3', 'VILLAGE')):
    im = Image.new('L', (2048, 512), 0); ImageDraw.Draw(im).text((1024, 256), t, font=fit(FX, t, 1960, 430), fill=255, anchor='mm'); save(im, n, n + '_en')
