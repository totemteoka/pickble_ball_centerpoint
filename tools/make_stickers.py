"""Vẽ biểu tượng nhiều màu, nút nổi và nền trang: python tools/make_stickers.py"""
import math, os, re, uuid
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops
N = 512; OUT = os.path.join(os.path.dirname(__file__), '..', 'Assets', 'Resources', 'UI'); LINE = (16, 34, 74)
def meta(n):
    m = f'{OUT}/{n}.png.meta'
    if not os.path.exists(m): open(m, 'w', newline='\n').write(re.sub(r'guid: \w+', 'guid: ' + uuid.uuid4().hex, open(f'{OUT}/disc.png.meta').read(), count=1))
def H(h, a=255): return (h >> 16 & 255, h >> 8 & 255, h & 255, a)
Y, YD, R, RD, B, BD, G, GD, P, PD, W, GR, OR, SK, BK, TE = map(H, (0xFFC93C, 0xE89A12, 0xF2553D, 0xC43522, 0x3B9CF0, 0x1F6FC4, 0x4CCB6A, 0x2A9A4B, 0x9B6BF0, 0x6E42C4, 0xFFFFFF, 0xC9D6E6, 0xFF8A2A, 0xFFC79A, 0x27334A, 0x1FC4B6))
class D:
    """Vẽ trong khung 0..512 đã thu vào 6% để chừa viền."""
    def __init__(s): s.im = Image.new('RGBA', (N, N), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im)
    def q(s, v): return v * 0.86 + 36
    def pts(s, a): return [(s.q(x), s.q(y)) for x, y in a]
    def rr(s, x0, y0, x1, y1, r, c): s.d.rounded_rectangle([s.q(x0), s.q(y0), s.q(x1), s.q(y1)], r * 0.86, fill=c)
    def el(s, x, y, rx, c, ry=None): ry = ry or rx; s.d.ellipse([s.q(x - rx), s.q(y - ry), s.q(x + rx), s.q(y + ry)], fill=c)
    def pg(s, a, c): s.d.polygon(s.pts(a), fill=c)
    def ln(s, a, w, c): a = s.pts(a); s.d.line(a, fill=c, width=int(w * .86), joint='curve'); [s.d.ellipse((x - w * .43, y - w * .43, x + w * .43, y + w * .43), fill=c) for x, y in (a[0], a[-1])]
    def arc(s, x, y, r, a, b, w, c): s.d.arc([s.q(x - r), s.q(y - r), s.q(x + r), s.q(y + r)], a, b, fill=c, width=int(w * .86))
    def pie(s, x, y, r, a, b, c): s.d.pieslice([s.q(x - r), s.q(y - r), s.q(x + r), s.q(y + r)], a, b, fill=c)
def star(cx, cy, r, r2, n=5): return [(cx + (r2 if i % 2 else r) * math.sin(math.pi * i / n), cy - (r2 if i % 2 else r) * math.cos(math.pi * i / n)) for i in range(n * 2)]
def bat(d, cx, cy, ang, face, edge, k=1):
    """Vợt: mặt vuông bo, cán; ang tính theo độ, 0 = đứng."""
    L = Image.new('RGBA', (N, N), (0, 0, 0, 0)); q = ImageDraw.Draw(L); m = N / 2; z = 0.86 * k
    q.rounded_rectangle([m - 20 * z, m + 60 * z, m + 20 * z, m + 200 * z], 14 * z, fill=BK); q.rounded_rectangle([m - 92 * z, m - 170 * z, m + 92 * z, m + 90 * z], 62 * z, fill=edge); q.rounded_rectangle([m - 74 * z, m - 152 * z, m + 74 * z, m + 70 * z], 48 * z, fill=face)
    L = L.rotate(-ang, resample=Image.BICUBIC, center=(m, m), translate=(d.q(cx) - m, d.q(cy) - m)); d.im.alpha_composite(L); d.d = ImageDraw.Draw(d.im)
def ballx(d, x, y, r):
    d.el(x, y, r, Y)
    for a, b in ((0, 0), (.55, 0), (-.55, 0), (.28, .5), (-.28, .5), (.28, -.5), (-.28, -.5)): d.el(x + a * r, y + b * r, r * .13, YD)
def ball(d): ballx(d, 256, 256, 236)
def target(d): [d.el(256, 256, r, c) for r, c in ((240, R), (186, W), (132, R), (74, Y))]; d.ln([(256, 256), (430, 82)], 26, BK); d.pg([(400, 30), (420, 92), (482, 112), (440, 154), (370, 142), (358, 72)], B)
def club(d): d.rr(84, 220, 428, 460, 16, SK); d.pg([(256, 60), (492, 250), (20, 250)], R); d.rr(208, 320, 304, 460, 12, BD); d.rr(112, 290, 178, 360, 10, B); d.rr(334, 290, 400, 360, 10, B); d.el(256, 180, 38, W); d.ln([(400, 150), (400, 30)], 16, BK); d.pg([(400, 30), (486, 58), (400, 90)], Y)
def league(d): d.rr(20, 300, 180, 476, 14, GR); d.rr(332, 340, 492, 476, 14, OR); d.rr(168, 220, 344, 476, 14, Y); d.pg(star(256, 110, 104, 46), Y); d.ln([(246, 300), (266, 288), (266, 410)], 26, W)
def flame(d): d.pg([(256, 6), (330, 110), (372, 160), (440, 280), (430, 390), (350, 484), (256, 504), (160, 484), (82, 390), (76, 290), (130, 190), (160, 230), (210, 130)], R); d.pg([(264, 150), (330, 260), (372, 340), (350, 430), (256, 490), (164, 430), (146, 340), (190, 290), (220, 320)], OR); d.pg([(258, 300), (306, 380), (300, 440), (256, 476), (210, 440), (208, 380)], Y)
def gift(d): d.rr(58, 210, 454, 490, 24, R); d.rr(28, 142, 484, 246, 22, RD); d.rr(216, 142, 296, 490, 4, Y); d.arc(176, 92, 74, 0, 360, 38, Y); d.arc(336, 92, 74, 0, 360, 38, Y); d.el(256, 138, 42, YD)
def bag(d): d.arc(256, 170, 118, 180, 360, 38, BK); d.pg([(66, 160), (446, 160), (484, 490), (28, 490)], TE); d.rr(28, 430, 484, 498, 20, H(0x139488)); d.pg(star(256, 320, 92, 42), Y)
def trophy(d): d.arc(128, 160, 92, 60, 300, 40, YD); d.arc(384, 160, 92, 240, 120, 40, YD); d.pie(256, 130, 196, 0, 180, Y); d.rr(60 + 30, 40, 512 - 90, 140, 16, Y); d.rr(226, 310, 286, 420, 4, YD); d.rr(136, 404, 376, 490, 18, BD); d.pg(star(256, 180, 78, 36), W)
def duel(d): bat(d, 190, 270, -36, B, BD, 1.1); bat(d, 322, 270, 36, R, RD, 1.1); ballx(d, 256, 62, 58)
def person(d, x, y, k, shirt, hair, skin=SK): d.pie(x, y + 236 * k, 150 * k, 180, 360, shirt); d.el(x, y, 92 * k, hair); d.el(x, y + 20 * k, 78 * k, skin); d.el(x - 28 * k, y + 20 * k, 11 * k, BK); d.el(x + 28 * k, y + 20 * k, 11 * k, BK); d.pie(x, y + 46 * k, 26 * k, 0, 180, W)
def duo(d): person(d, 360, 150, 1.0, R, H(0x6A3A1E)); person(d, 158, 210, 1.1, B, BK, H(0xD9985F)); d.rr(0, 470, 512, 512, 0, (0, 0, 0, 0))
def user(d): person(d, 256, 190, 1.45, TE, BK); d.rr(160, 76, 352, 122, 20, Y)
def people(d): duo(d)
def mapp(d): d.pg([(24, 120), (180, 70), (332, 124), (488, 74), (488, 420), (332, 474), (180, 420), (24, 470)], G); d.pg([(180, 70), (332, 124), (332, 474), (180, 420)], GD); d.ln([(80, 400), (170, 340), (250, 380), (330, 300)], 20, W); d.pg([(296, 170), (424, 170), (360, 320)], R); d.el(360, 130, 82, R); d.el(360, 130, 34, W)
def gear(d):
    for i in range(8): a = math.radians(i * 45); d.ln([(256, 256), (256 + 200 * math.cos(a), 256 + 200 * math.sin(a))], 88, GR)
    d.el(256, 256, 172, GR); d.el(256, 256, 84, BD)
def medal(d): d.pg([(110, 10), (220, 10), (300, 220), (200, 240)], B); d.pg([(402, 10), (292, 10), (212, 220), (312, 240)], R); d.el(256, 336, 160, YD); d.el(256, 336, 126, Y); d.pg(star(256, 332, 86, 40), W)
def calendar(d): d.rr(40, 70, 472, 480, 40, W); d.rr(40, 70, 472, 190, 40, R); d.rr(40, 150, 472, 196, 0, R); d.rr(126, 24, 166, 120, 16, BK); d.rr(346, 24, 386, 120, 16, BK); d.ln([(160, 334), (232, 406), (360, 262)], 46, G)
def starc(d): d.pg(star(256, 280, 262, 128), Y)
def coin(d): d.el(256, 256, 244, YD); d.el(256, 256, 204, Y); d.pg(star(256, 256, 130, 60), W)
def tv(d): d.ln([(180, 30), (256, 110), (332, 30)], 22, BK); d.rr(24, 104, 488, 450, 46, PD); d.rr(64, 144, 448, 410, 26, H(0xBFE6FF)); d.pg([(200, 196), (200, 358), (340, 277)], R)
def heart(d): d.el(146, 180, 128, R); d.el(366, 180, 128, R); d.pg([(34, 236), (478, 236), (256, 492)], R)
def lock(d): d.arc(256, 170, 118, 180, 360, 46, GR); d.rr(138, 160, 184, 260, 0, GR); d.rr(328, 160, 374, 260, 0, GR); d.rr(72, 222, 440, 484, 44, Y); d.el(256, 330, 38, BK); d.rr(238, 340, 274, 420, 14, BK)
def coach(d): d.el(200, 320, 168, R); d.rr(190, 152, 500, 262, 24, R); d.el(200, 320, 84, RD); d.el(200, 320, 46, BK); d.rr(290, 90, 340, 160, 10, GR); d.ln([(420, 90), (440, 40)], 22, Y); d.ln([(360, 80), (350, 24)], 22, Y); d.ln([(474, 110), (506, 76)], 22, Y)
def dumb(d): d.rr(120, 226, 392, 286, 10, GR); [d.rr(x, y, x + 62, 512 - y, 22, c) for x, y, c in ((20, 170, BD), (84, 110, B), (366, 110, B), (430, 170, BD))]
def smash(d): d.pg(star(330, 330, 176, 96, 9), OR); ballx(d, 330, 330, 92); bat(d, 176, 176, -44, P, PD, 1.0)
def bolt(d): d.pg([(300, 6), (96, 290), (236, 290), (196, 506), (420, 200), (276, 200)], Y)
def clock(d): d.el(256, 256, 240, B); d.el(256, 256, 190, W); d.ln([(256, 256), (256, 130)], 30, BK); d.ln([(256, 256), (350, 300)], 30, R)
def sound(d): d.pg([(40, 180), (140, 180), (270, 70), (270, 442), (140, 332), (40, 332)], P); d.arc(270, 256, 110, -55, 55, 36, TE); d.arc(270, 256, 200, -55, 55, 36, TE)
def globe(d): d.el(256, 256, 240, B); d.pg([(110, 110), (230, 70), (270, 160), (190, 250), (90, 230)], G); d.pg([(290, 220), (430, 200), (440, 330), (330, 430), (270, 320)], G); d.pg([(140, 330), (220, 340), (210, 440), (150, 410)], G)
def sun(d): d.pg(star(226, 210, 206, 130, 10), OR); d.el(226, 210, 112, Y); d.el(250, 390, 92, W); d.el(360, 350, 112, W); d.rr(180, 380, 480, 484, 50, W)
def court(d): d.rr(20, 60, 492, 452, 24, G); d.rr(60, 100, 452, 412, 6, B); d.rr(170, 100, 342, 412, 0, OR); [d.ln(a, 12, W) for a in (((60, 256), (170, 256)), ((342, 256), (452, 256)), ((170, 100), (170, 412)), ((342, 100), (342, 412)))]; d.ln([(256, 70), (256, 442)], 20, BK)
def run(d): d.el(330, 76, 60, SK); d.ln([(300, 160), (236, 300)], 86, R); d.ln([(300, 170), (400, 220), (460, 170)], 40, SK); d.ln([(280, 170), (170, 190), (130, 270)], 40, SK); d.ln([(240, 310), (330, 370), (310, 484)], 50, BD); d.ln([(226, 310), (170, 410), (50, 420)], 50, BD)
def brush(d): d.ln([(470, 40), (270, 250)], 50, YD); d.pg([(210, 220), (300, 300), (210, 420), (40, 480), (110, 330)], P); d.el(120, 110, 60, R); d.el(400, 390, 60, B); d.el(250, 80, 46, G)
def bell(d): d.el(256, 440, 54, YD); d.pie(256, 230, 170, 180, 360, Y); d.pg([(86, 226), (426, 226), (474, 410), (38, 410)], Y); d.rr(28, 380, 484, 430, 24, YD); d.el(256, 50, 34, YD)
def level(d): d.rr(40, 330, 160, 480, 18, G); d.rr(196, 210, 316, 480, 18, Y); d.rr(352, 60, 472, 480, 18, R)
def flake(d):
    for i in range(6):
        a = math.pi / 3 * i + math.pi / 6; X = lambda r, o=0: (256 + math.cos(a + o) * r, 256 + math.sin(a + o) * r); d.ln([(256, 256), X(222)], 40, H(0x9BE4FF)); [d.ln([X(126), X(206, t * .44)], 32, W) for t in (-1, 1)]
def hand(d): d.ln([(150, 330), (100, 262)], 78, SK); d.rr(140, 250, 424, 452, 76, SK); d.ln([(196, 300), (196, 62)], 76, SK); [d.ln([(x, 290), (x, y)], 74, SK) for x, y in ((268, 232), (334, 244), (394, 262))]; [d.ln([(x, 300), (x, y)], 8, H(0xE39A68)) for x, y in ((232, 214), (302, 236), (365, 248))]; d.rr(168, 432, 404, 512, 20, R)
def sticker(n, f):
    d = D(); f(d); im = d.im; a = im.split()[3]
    arr = np.asarray(im).astype(float); yy = np.linspace(1.10, 0.90, N)[:, None, None]; arr[..., :3] = np.clip(arr[..., :3] * yy + (yy > 1.02) * 6, 0, 255)   # sáng trên, đậm dưới
    hi = np.asarray(ImageChops.subtract(a, ImageChops.offset(a, 0, 14)).filter(ImageFilter.GaussianBlur(3))).astype(float)[..., None] / 255; arr[..., :3] = arr[..., :3] * (1 - hi * .45) + 255 * hi * .45
    im = Image.fromarray(arr.astype('uint8'), 'RGBA'); ol = a.filter(ImageFilter.GaussianBlur(9)).point(lambda v: min(255, int(max(0, v - 10) * 3.2))); base = Image.new('RGBA', (N, N), LINE + (0,)); base.putalpha(ImageChops.lighter(ol, ImageChops.offset(ol, 0, 10))); base.alpha_composite(im)
    base.resize((176, 176), Image.LANCZOS).save(f'{OUT}/c_{n}.png'); meta('c_' + n)
ALL = dict(ball=ball, target=target, club=club, league=league, flame=flame, gift=gift, bag=bag, trophy=trophy, duel=duel, duo=duo, user=user, people=people, map=mapp, gear=gear, medal=medal, calendar=calendar, star=starc, coin=coin, tv=tv, heart=heart, lock=lock, coach=coach, dumb=dumb, smash=smash, bolt=bolt, clock=clock, sound=sound, globe=globe, sun=sun, court=court, run=run, brush=brush, bell=bell, level=level, flake=flake, hand=hand)
def button():
    """Nút nổi: mặt sáng dần lên trên, gờ đậm phía dưới. Chia 9 mảnh: viền 20 quanh, riêng đáy 26."""
    s = 4; w, h = 64, 72; im = Image.new('RGBA', (w * s, h * s), (255, 255, 255, 0)); d = ImageDraw.Draw(im); d.rounded_rectangle((0, 0, w * s - 1, h * s - 1), 15 * s, fill=(150, 150, 168, 255)); top = Image.new('L', im.size, 0); ImageDraw.Draw(top).rounded_rectangle((0, 0, w * s - 1, (h - 8) * s), 15 * s, fill=255)
    g = np.linspace(255, 226, h * s)[:, None]; face = Image.fromarray(np.repeat(g, w * s, 1).astype('uint8')); im.paste(Image.merge('RGBA', [face] * 3 + [top]), (0, 0), top); im.resize((w, h), Image.LANCZOS).save(f'{OUT}/round_btn.png'); meta('round_btn')
def backdrop():
    """Nền trang: xanh sáng, tia nan quạt và hoạ tiết bóng vợt mờ."""
    n = 1024; y, x = np.mgrid[0:n, 0:n] / n; t = y[..., None]; c = np.array([26, 62, 118.]) * (1 - t) + np.array([10, 26, 62.]) * t; ang = np.arctan2(y - 0.28, x - .5); c *= 1 + .05 * np.sign(np.sin(ang * 14))[..., None] * np.clip(1.1 - np.hypot(x - .5, y - .28) * 1.1, 0, 1)[..., None]; im = Image.fromarray(np.clip(c, 0, 255).astype('uint8')).convert('RGBA')
    m = Image.new('RGBA', (n, n), (255, 255, 255, 0)); k = 0
    for j in range(5):
        for i in range(5):
            s = D(); (ball if k % 2 else lambda q: bat(q, 256, 256, 30, W, W, 1.1))(s); a = s.im.split()[3] if not k % 2 else ImageChops.subtract(s.im.split()[3], Image.fromarray(((np.asarray(s.im)[..., 1] < 170) * 255).astype('uint8'))); z = 92; a = a.resize((z, z)).point(lambda v: v * 7 // 255); m.paste((255, 255, 255, 255), (int((i + .5 * (j % 2)) * 205 + 20), j * 205 + 50), a); k += 1
    im.alpha_composite(m); im.convert('RGB').save(f'{OUT}/backdrop.png'); meta('backdrop')
def popup():
    """Khung hộp thoại (có bóng đổ sẵn), dải ruy băng đổi màu được và chùm tia sáng."""
    s = 4; w, h, m = 160, 176, 16; A = lambda r, x0, y0, x1, y1: (lambda q: (ImageDraw.Draw(q).rounded_rectangle((x0 * s, y0 * s, x1 * s - 1, y1 * s - 1), r * s, fill=255), q)[1])(Image.new('L', (w * s, h * s), 0))
    def grad(a, b, mask, im): t = np.clip((np.linspace(0, h, h * s) - m) / (h - 32), 0, 1)[:, None, None]; c = np.repeat(np.array(a, float) * (1 - t) + np.array(b, float) * t, w * s, 1).astype('uint8'); im.paste(Image.fromarray(c, 'RGB'), (0, 0), mask)
    im = Image.new('RGBA', (w * s, h * s), (6, 18, 46, 0)); sh = A(34, m, m + 8, w - m, h - m + 6).filter(ImageFilter.GaussianBlur(7 * s)); im.putalpha(sh.point(lambda v: v * 150 // 255))
    for r, k, a, b in ((34, 0, (14, 38, 92), (10, 26, 66)), (31, 3, (132, 206, 255), (40, 118, 216)), (24, 10, (34, 104, 204), (18, 66, 148))):
        q = A(r, m + k, m + k, w - m - k, h - m - k - (4 if k == 3 else 2 if k > 3 else 0)); o = Image.new('RGBA', im.size, (0, 0, 0, 0)); grad(a, b, q, o); o.putalpha(q); im.alpha_composite(o)
    im.resize((w, h), Image.LANCZOS).save(f'{OUT}/pop_card.png'); meta('pop_card')
    w, h = 320, 112; im = Image.new('RGBA', (w * s, h * s), (255, 255, 255, 0)); d = ImageDraw.Draw(im); P = lambda a, v: d.polygon([(x * s, y * s) for x, y in a], fill=(v, v, v, 255))
    for f in (lambda x: x, lambda x: w - x): P([(f(2), 26), (f(74), 26), (f(74), 110), (f(2), 110), (f(24), 68)], 168); P([(f(44), 88), (f(74), 88), (f(74), 110)], 96)
    d.rounded_rectangle((44 * s, 2 * s, (w - 44) * s, 90 * s), 12 * s, fill=(206, 206, 206, 255)); top = Image.new('L', im.size, 0); ImageDraw.Draw(top).rounded_rectangle((44 * s, 2 * s, (w - 44) * s, 84 * s), 12 * s, fill=255); g = Image.fromarray(np.repeat(np.linspace(255, 226, h * s)[:, None], w * s, 1).astype('uint8')); im.paste(Image.merge('RGBA', [g] * 3 + [top]), (0, 0), top)
    im.resize((w, h), Image.LANCZOS).save(f'{OUT}/pop_ribbon.png'); meta('pop_ribbon')
    n = 512; y, x = np.mgrid[0:n, 0:n] / (n / 2) - 1; r = np.hypot(x, y); v = np.clip(np.sin(np.arctan2(y, x) * 12) * 9 + .5, 0, 1) * np.clip(1 - r, 0, 1) ** 1.1; a = Image.fromarray((v * 255).astype('uint8')).resize((256, 256), Image.LANCZOS); Image.merge('RGBA', [Image.new('L', (256, 256), 255)] * 3 + [a]).save(f'{OUT}/pop_rays.png'); meta('pop_rays')
def shade():
    a = (np.cos(np.linspace(0, 1, 128) * np.pi / 2) ** 1.3 * 255)[:, None].repeat(16, 1).astype('uint8'); Image.merge('RGBA', [Image.new('L', (16, 128), 255)] * 3 + [Image.fromarray(a)]).save(f'{OUT}/shade.png'); meta('shade')
if __name__ == '__main__':
    import sys; pick = sys.argv[1:]   # kèm tên thì chỉ vẽ những hình đó
    for n, f in ALL.items():
        if not pick or n in pick: sticker(n, f)
    for f in (button, backdrop, shade, popup):
        if not pick or f.__name__ in pick: f()
