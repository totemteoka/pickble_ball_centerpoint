"""Ghép tiêu đề và khung máy vào ảnh gốc (tools/shoot_store.sh). python tools/make_store_shots.py <thư mục ảnh gốc> [play: bộ ảnh có online và padel, chỉ Google Play; play ios: chỉ App Store]"""
import os, sys, glob; from concurrent.futures import ThreadPoolExecutor; import numpy as np; from PIL import Image, ImageDraw, ImageFont, ImageFilter
SRC = os.path.abspath(sys.argv[1]); os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); WIDE = 'Assets/Resources/Fonts/PickleWide.ttf'
NAVY, GOLD, WHITE = (8, 28, 66), (255, 196, 46), (255, 255, 255)
# ảnh gốc, chữ trắng, chữ vàng, có đặt trong khung máy không
SHOTS = [('1', 'POWERFUL', 'SMASHES', 0), ('9', '16 SPECIAL', 'SKILLS', 1), ('3', 'BUILD YOUR', 'OWN CLUB', 1), ('6', '2 PLAYERS', '1 DEVICE', 1), ('4', 'SINGLES', 'OR DOUBLES', 0), ('5', 'CREATE', 'YOUR PLAYER', 1), ('7', '4 COURTS', 'ANY WEATHER', 0), ('8', '20 STAGES', 'TO MASTER', 1)]
OUT = [('iphone_6.9_portrait', 'p', 1320, 2868), ('iphone_6.3_portrait', 'p', 1206, 2622), ('iphone_6.9_landscape', 'l', 2868, 1320), ('iphone_6.3_landscape', 'l', 2622, 1206), ('ipad_13', 't', 2752, 2064), ('iphone_duo', 'd', 2853, 2007), ('google_play', 'g', 1920, 1080)]
if 'play' in sys.argv:
    SHOTS = [('1', 'POWERFUL', 'SMASHES', 0), ('duo', 'PLAY ONLINE', 'WITH A FRIEND', 2), ('9', '16 SPECIAL', 'SKILLS', 1), ('3', 'BUILD YOUR', 'OWN CLUB', 1), ('4', 'SINGLES', 'OR DOUBLES', 0), ('5', 'CREATE', 'YOUR PLAYER', 1), ('7', '4 COURTS', 'ANY WEATHER', 0), ('padel', 'TRY A MATCH', 'OF PADEL', 0)]
    if 'ios' in sys.argv: OUT = OUT[:-1]
    else: OUT = OUT[-1:]
def fit(t, w, s):
    while ImageFont.truetype(WIDE, s).getlength(t) > w: s -= 2
    return ImageFont.truetype(WIDE, s)
def text(im, parts, y, f):
    """Một dòng, mỗi phần một màu, canh giữa."""
    W = im.width; gap = f.size * .32; tot = sum(f.getlength(t) for t, _ in parts) + gap * (len(parts) - 1); k = max(3, f.size // 15)
    for layer in (0, 1):
        x = (W - tot) / 2; L = Image.new('RGBA', im.size, (0, 0, 0, 0)) if layer == 0 else im; d = ImageDraw.Draw(L)
        for t, c in parts: d.text((x, y + (f.size * .07 if layer == 0 else 0)), t, font=f, anchor='lm', fill=(0, 8, 26, 200) if layer == 0 else c + (255,), stroke_width=k + (3 if layer == 0 else 0), stroke_fill=(0, 8, 26, 200) if layer == 0 else NAVY + (255,)); x += f.getlength(t) + gap
        if layer == 0: im.alpha_composite(L.filter(ImageFilter.GaussianBlur(f.size * .06)))
def one(job):
    (folder, src, W, H), i = job; n, a, b, frame = SHOTS[i]; raw = Image.open(f'{SRC}/{src}/{n}.png' if frame < 2 else f'{SRC}/{src}/{n}_a.png').convert('RGB'); up = H > W; im = raw.resize((W, H), Image.LANCZOS); head = int(H * (.215 if up else .19))
    if frame == 2:   # hai điện thoại cạnh nhau, đáy tràn khỏi ảnh
        t = np.linspace(0, 1, H)[:, None, None]; im = Image.fromarray((np.array([34, 118, 226.]) * (1 - t) + np.array([10, 34, 92.]) * t).repeat(W, 1).astype('uint8')).convert('RGBA'); pw = int(W * (.56 if up else .24 if W > H * 2 else .30)); e = int(H * .013); r = int(pw * .085)
        for k, w in enumerate('ab'):
            q = Image.open(f'{SRC}/{src}/{n}_{w}.png').convert('RGB'); ph = int(pw * q.height / q.width); q = q.resize((pw, ph), Image.LANCZOS); x = int(W * (.5 + (k - .5) * .36)) - pw // 2; y = head + (0 if k == 0 else int(H * (.20 if up else .05)))
            m = Image.new('L', (pw * 2, ph * 2), 0); ImageDraw.Draw(m).rounded_rectangle((0, 0, pw * 2 - 1, ph * 2 - 1), r * 2, fill=255); m = m.resize((pw, ph), Image.LANCZOS); c = Image.new('L', ((pw + 2 * e) * 2, (ph + 2 * e) * 2), 0); ImageDraw.Draw(c).rounded_rectangle((0, 0, c.width - 1, c.height - 1), (r + e) * 2, fill=255)
            sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rounded_rectangle((x - e, y + e, x + pw + e, y + ph), r + e, fill=(0, 6, 24, 170)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(e * 2))); im.paste((16, 20, 32), (x - e, y - e), c.resize((pw + 2 * e, ph + 2 * e), Image.LANCZOS)); im.paste(q, (x, y), m)
    elif frame:
        bg = raw.resize((W // 12, H // 12), Image.BOX).filter(ImageFilter.GaussianBlur(9)).resize((W, H), Image.BICUBIC); t = np.linspace(0, 1, H)[:, None, None]; g = np.array([34, 118, 226.]) * (1 - t) + np.array([10, 34, 92.]) * t
        im = Image.fromarray((np.asarray(bg) * .22 + g * .78).astype('uint8')).convert('RGBA'); ph = H - head - int(H * .035); pw = int(ph * W / H); x = (W - pw) // 2; r = int(min(pw, ph) * (.085 if up else .06)); e = int(min(W, H) * .013)
        S = 2; m = Image.new('L', (pw * S, ph * S), 0); ImageDraw.Draw(m).rounded_rectangle((0, 0, pw * S - 1, ph * S - 1), r * S, fill=255); m = m.resize((pw, ph), Image.LANCZOS)
        sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rounded_rectangle((x - e, head - e + e * 2, x + pw + e, head + ph + e * 3), r + e, fill=(0, 6, 24, 170)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(e * 2)))
        c = Image.new('L', ((pw + 2 * e) * S, (ph + 2 * e) * S), 0); ImageDraw.Draw(c).rounded_rectangle((0, 0, c.width - 1, c.height - 1), (r + e) * S, fill=255); im.paste((16, 20, 32), (x - e, head - e), c.resize((pw + 2 * e, ph + 2 * e), Image.LANCZOS)); im.paste(raw.resize((pw, ph), Image.LANCZOS), (x, head), m)
    else:
        im = im.convert('RGBA'); z = int(head * 1.9); al = (np.linspace(1, 0, z) ** 1.15 * 190).astype('uint8')[:, None].repeat(W, 1); A = np.zeros((H, W), 'uint8'); A[:z] = al; im.alpha_composite(Image.merge('RGBA', [Image.new('L', (W, H), v) for v in NAVY] + [Image.fromarray(A)]))
    if up: s = int(H * .066); f = fit(max(a, b, key=len), W * .88, s); text(im, [(a, WHITE)], head * .34, f); text(im, [(b, GOLD)], head * .34 + f.size * 1.12, f)
    else: text(im, [(a, WHITE), (b, GOLD)], head * .47, fit(a + '  ' + b, W * .86, int(H * .108)))
    im.convert('RGB').save(f'store_screenshots/{folder}/{i + 1:02d}.jpg', quality=92, subsampling=0)
for o in OUT:
    os.makedirs('store_screenshots/' + o[0], exist_ok=True)
    for f in glob.glob(f'store_screenshots/{o[0]}/[0-9][0-9].jpg'): os.remove(f)
with ThreadPoolExecutor(6) as ex: list(ex.map(one, [(o, i) for o in OUT for i in range(len(SHOTS))]))
print('ảnh store ok')
