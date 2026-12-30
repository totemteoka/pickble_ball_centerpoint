"""Vẽ biểu tượng trắng cho menu: python tools/make_icons.py"""
import math, os, re, uuid
from PIL import Image, ImageDraw
N = 512; OUT = os.path.join(os.path.dirname(__file__), '..', 'Assets', 'Resources', 'UI'); W = (255, 255, 255, 255); O = (0, 0, 0, 0)
def save(n, f):
    im = Image.new('RGBA', (N, N), (255, 255, 255, 0)); f(ImageDraw.Draw(im)); a = im.split()[3].resize((128, 128), Image.LANCZOS)
    Image.merge('RGBA', [Image.new('L', (128, 128), 255)] * 3 + [a]).save(f'{OUT}/{n}.png')
    m = f'{OUT}/{n}.png.meta'
    if not os.path.exists(m): open(m, 'w', newline='\n').write(re.sub(r'guid: \w+', 'guid: ' + uuid.uuid4().hex, open(f'{OUT}/disc.png.meta').read(), count=1))
def poly(cx, cy, r, n, r2=None, rot=-90):
    k = n * 2 if r2 else n; return [(cx + (r2 if r2 and i % 2 else r) * math.cos(math.radians(rot + 360 * i / k)), cy + (r2 if r2 and i % 2 else r) * math.sin(math.radians(rot + 360 * i / k))) for i in range(k)]
def star(d): d.polygon(poly(256, 276, 236, 5, 104), fill=W); d.line(poly(256, 276, 220, 5, 100) + poly(256, 276, 220, 5, 100)[:2], fill=W, width=34, joint='curve')
def coin(d): d.ellipse((24, 24, 488, 488), fill=W); d.ellipse((72, 72, 440, 440), fill=O); d.ellipse((100, 100, 412, 412), fill=W); d.polygon(poly(256, 268, 112, 5, 50), fill=O)
def lock(d): d.arc((146, 50, 366, 300), 180, 360, fill=W, width=48); d.rectangle((146, 170, 194, 250), fill=W); d.rectangle((318, 170, 366, 250), fill=W); d.rounded_rectangle((90, 226, 422, 470), 44, fill=W); d.ellipse((222, 300, 290, 368), fill=O); d.rectangle((242, 340, 270, 418), fill=O)
def gear(d):
    for i in range(8): a = math.radians(i * 45); d.line((256, 256, 256 + 226 * math.cos(a), 256 + 226 * math.sin(a)), fill=W, width=88)
    d.ellipse((92, 92, 420, 420), fill=W); d.ellipse((178, 178, 334, 334), fill=O)
def gift(d): d.rounded_rectangle((60, 240, 452, 474), 26, fill=W); d.rounded_rectangle((36, 150, 476, 236), 22, fill=W); d.rectangle((234, 150, 278, 474), fill=O); d.ellipse((130, 40, 256, 156), outline=W, width=36); d.ellipse((256, 40, 382, 156), outline=W, width=36)
def bag(d): d.rounded_rectangle((70, 160, 442, 476), 50, fill=W); d.arc((160, 40, 352, 280), 180, 360, fill=W, width=40); d.arc((160, 170, 352, 350), 0, 180, fill=O, width=32)
def target(d):
    for r, c in ((236, W), (182, O), (136, W), (84, O), (44, W)): d.ellipse((256 - r, 256 - r, 256 + r, 256 + r), fill=c)
def cup(d): d.rounded_rectangle((146, 50, 366, 120), 16, fill=W); d.pieslice((146, -60, 366, 330), 0, 180, fill=W); d.arc((60, 70, 220, 250), 60, 300, fill=W, width=34); d.arc((292, 70, 452, 250), 240, 120, fill=W, width=34); d.rectangle((232, 310, 280, 410), fill=W); d.rounded_rectangle((150, 400, 362, 466), 18, fill=W)
def mapp(d): d.ellipse((130, 40, 382, 292), fill=W); d.polygon([(146, 230), (366, 230), (256, 440)], fill=W); d.ellipse((200, 110, 312, 222), fill=O); d.arc((70, 350, 442, 490), 330, 210, fill=W, width=30)
def people(d):
    for x, y, r in ((160, 170, 74), (352, 170, 74)): d.ellipse((x - r, y - r, x + r, y + r), fill=W); d.pieslice((x - 126, 270, x + 126, 610), 180, 360, fill=W)
    d.rectangle((0, 440, 512, 512), fill=O)
def check(d): d.line([(80, 270), (206, 396), (436, 130)], fill=W, width=72, joint='curve')
def duel(d):
    def rod(a, b, w, c): d.line((a, b), fill=c, width=w); [d.ellipse((x - w / 2, y - w / 2, x + w / 2, y + w / 2), fill=c) for x, y in (a, b)]
    for m in (0, 1):   # hai cây vợt bắt chéo, cây trước có viền hở
        X = lambda x: 512 - x if m else x
        for g, c in ((30, O), (0, W)) if m else ((0, W),): rod((X(96), 446), (X(230), 300), 52 + g, c); rod((X(300), 216), (X(358), 150), 176 + g, c)
    d.ellipse((214, 14, 298, 98), fill=O); d.ellipse((222, 22, 290, 90), fill=W)
def paddle(d):   # vợt nhìn ngang, mặt vợt đứng thẳng, bóng ở bên phải
    d.rounded_rectangle((226, 24, 286, 330), 30, fill=W); d.rounded_rectangle((236, 320, 276, 488), 18, fill=W); d.rectangle((226, 336, 286, 350), fill=O)
def arrow(d): d.rounded_rectangle((20, 226, 380, 286), 26, fill=W); d.polygon([(330, 130), (500, 256), (330, 382)], fill=W)
def club(d):   # nhà câu lạc bộ có cờ
    d.polygon([(256, 96), (470, 236), (42, 236)], fill=W); d.rounded_rectangle((86, 222, 426, 440), 18, fill=W); d.rectangle((214, 312, 298, 440), fill=O); d.rounded_rectangle((122, 276, 176, 330), 8, fill=O); d.rounded_rectangle((336, 276, 390, 330), 8, fill=O); d.rectangle((250, 28, 262, 110), fill=W); d.polygon([(262, 28), (346, 54), (262, 80)], fill=W)
for n, f in dict(star=star, coin=coin, lock=lock, gear=gear, gift=gift, bag=bag, target=target, trophy=cup, map=mapp, people=people, check=check, duel=duel, paddle=paddle, arrow=arrow, club=club).items(): save(n, f)
def share(d):   # ba chấm nối nhau
    for a, b in (((130, 256), (380, 116)), ((130, 256), (380, 396))): d.line((a, b), fill=W, width=36)
    for x, y in ((130, 256), (380, 116), (380, 396)): d.ellipse((x - 78, y - 78, x + 78, y + 78), fill=W)
def heart(d): d.ellipse((36, 76, 276, 316), fill=W); d.ellipse((236, 76, 476, 316), fill=W); d.polygon([(66, 270), (446, 270), (256, 470)], fill=W); d.polygon([(60, 260), (256, 180), (452, 260), (256, 470)], fill=W)
def flake(d):
    import math
    for i in range(6):
        a = math.pi / 3 * i + math.pi / 6; X = lambda r, o=0: (256 + math.cos(a + o) * r, 256 + math.sin(a + o) * r); d.line((256, 256, *X(226)), fill=W, width=34)
        for s in (-1, 1): d.line((*X(130), *X(212, s * 0.42)), fill=W, width=30)
def cloud(d): d.ellipse((60, 130, 260, 330), fill=W); d.ellipse((170, 60, 390, 280), fill=W); d.ellipse((300, 150, 470, 320), fill=W); d.rounded_rectangle((90, 220, 440, 330), 50, fill=W); [d.line((x, 370, x - 34, 460), fill=W, width=34) for x in (170, 270, 370)]
for n, f in dict(share=share, flake=flake, cloud=cloud, heart=heart).items(): save(n, f)
