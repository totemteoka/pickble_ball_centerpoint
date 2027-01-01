"""Dựng video quảng cáo dọc từ các đoạn quay bằng tools/film.mjs. python tools/make_promo.py <thư mục đoạn quay> <ffmpeg> [wide]
wide: bản ngang 1920x1080 cho ô Video của Google Play và YouTube."""
import sys, os, subprocess, wave, math   # tiếng: chạy tools/webm_wav.mjs trước
from concurrent.futures import ThreadPoolExecutor
import numpy as np, cv2; from PIL import Image, ImageDraw, ImageFont, ImageFilter
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
SRC, FF, WIDEV = sys.argv[1], sys.argv[2], 'wide' in sys.argv[3:]; TMP = SRC + '/promo'; os.makedirs(TMP, exist_ok=True); OUT = 'store_screenshots/video/'; FPS = 60; W, H = (1920, 1080) if WIDEV else (1080, 1920); SR = 48000
GOLD, WHITE, NAVY = (255, 196, 46), (255, 255, 255), (8, 28, 66)
# đoạn quay, bắt đầu từ giây, dài, chữ 1, chữ 2, khung cắt (x, y, rộng theo tỉ lệ), tiếng game
CUT = [('clip3/smashA', 2.55, 2.5, 'SMASH', 'IT!', None, 1), ('clip3/smashB', 2.9, 2.5, 'FAST 3D', 'PICKLEBALL', None, 1),
 ('clip/thunder2', 4.5, 2.0, '16 SPECIAL', 'SKILLS', None, 1), ('clip/fire1', 4.0, 2.0, '16 SPECIAL', 'SKILLS', None, 1), ('clip3/ice', 4.6, 2.0, '16 SPECIAL', 'SKILLS', None, 1),
 ('clip4/arena', 7.9, 2.5, 'SINGLES', 'OR DOUBLES', None, 1), ('clip4/me', 0.2, 2.5, 'CREATE', 'YOUR PLAYER', 'phone', 0),
 ('clip4/club', 0.5, 2.0, 'BUILD YOUR', 'OWN CLUB', (.21, .145, .58), 0), ('clip4/clubui', 1.2, 1.5, 'BUILD YOUR', 'OWN CLUB', 'phone', 0),
 ('clip3/duo', 3.2, 2.5, '2 PLAYERS', '1 PHONE', 'phone', 1), ('clip4/sunset', 2.6, 1.5, '4 COURTS', 'ANY WEATHER', None, 1), ('clip4/snow', 2.9, 1.5, '4 COURTS', 'ANY WEATHER', None, 1), ('clip4/rain', 2.9, 1.5, '4 COURTS', 'ANY WEATHER', None, 1)]
if WIDEV: CUT = [('smashA', 2.45, 2.5, 'SMASH', 'IT!', None, 1), ('smashB', 2.45, 2.5, 'FAST 3D', 'PICKLEBALL', None, 1),
 ('thunder', 4.0, 2.0, '16 SPECIAL', 'SKILLS', None, 1), ('fire', 3.2, 2.0, '16 SPECIAL', 'SKILLS', None, 1), ('ice', 4.2, 2.0, '16 SPECIAL', 'SKILLS', None, 1),
 ('arena', 7.7, 2.5, 'SINGLES', 'OR DOUBLES', None, 1), ('me', 0.2, 2.5, 'CREATE', 'YOUR PLAYER', 'phone', 0),
 ('club', 0.5, 2.0, 'BUILD YOUR', 'OWN CLUB', (.10, .235, .60), 0), ('clubui', 0.8, 1.5, 'BUILD YOUR', 'OWN CLUB', 'phone', 0),
 ('duo', 3.6, 2.5, '2 PLAYERS', '1 PHONE', 'phone', 1), ('sunset', 2.7, 1.5, '4 COURTS', 'ANY WEATHER', None, 1), ('snow', 2.6, 1.5, '4 COURTS', 'ANY WEATHER', None, 1), ('rain', 2.6, 1.5, '4 COURTS', 'ANY WEATHER', None, 1)]
END = 3.0; TOTAL = sum(c[2] for c in CUT) + END
WIDE, COND = 'Assets/Resources/Fonts/PickleWide.ttf', 'Assets/Resources/Fonts/PickleCond.ttf'
def fit(f, t, w, top):
    s = top
    while ImageFont.truetype(f, s).getlength(t) > w: s -= 2
    return ImageFont.truetype(f, s)
def outlined(im, xy, t, f, col):
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).text((xy[0], xy[1] + 10), t, font=f, fill=(0, 10, 30, 190), anchor='mm', stroke_width=12, stroke_fill=(0, 10, 30, 190)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(9)))
    ImageDraw.Draw(im).text(xy, t, font=f, fill=col + (255,), anchor='mm', stroke_width=9, stroke_fill=NAVY + (255,))
def caption(k, a, b):
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    if WIDEV and CUT[k][0] == 'smashB':   # vợt vung lên đúng chỗ tiêu đề nên chữ nằm bên phải
        f = fit(WIDE, b, 700, 110); outlined(im, (1500, 400), a, f, WHITE); outlined(im, (1500, 525), b, f, GOLD); im.save(f'{TMP}/cap{k}.png'); return
    if WIDEV:
        f = ImageFont.truetype(WIDE, 104); g = 34; x = (W - f.getlength(a) - g - f.getlength(b)) / 2; outlined(im, (x + f.getlength(a) / 2, 112), a, f, WHITE); outlined(im, (W - x - f.getlength(b) / 2, 112), b, f, GOLD); im.save(f'{TMP}/cap{k}.png'); return
    outlined(im, (W // 2, 290), a, fit(WIDE, a, 940, 138), WHITE); outlined(im, (W // 2, 440), b, fit(WIDE, b, 940, 138), GOLD); im.save(f'{TMP}/cap{k}.png')
def shade():
    n = 380 if WIDEV else 760; a = (np.clip(1 - np.linspace(0, 1, n), 0, 1) ** 1.1 * 165).astype('uint8')[:, None].repeat(W, 1); A = np.zeros((H, W), 'uint8'); A[:n] = a; Image.merge('RGBA', [Image.new('L', (W, H), v) for v in NAVY] + [Image.fromarray(A)]).save(f'{TMP}/shade.png')
def endcard():
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); l = Image.open('Assets/Brand/logo.png').convert('RGBA'); l = l.crop(l.getbbox()); w, top = (680, 130) if WIDEV else (900, 560); l = l.resize((w, w * l.height // l.width), Image.LANCZOS); im.alpha_composite(l, ((W - w) // 2, top))
    y = top + l.height + (120 if WIDEV else 150); d = ImageDraw.Draw(im); m = W // 2 - 430; d.rounded_rectangle((m, y - 78, W - m, y + 78), 40, fill=GOLD + (255,)); d.text((W // 2, y), 'PLAY OFFLINE, ANYTIME', font=fit(WIDE, 'PLAY OFFLINE, ANYTIME', 800, 70), fill=(24, 30, 46, 255), anchor='mm')
    im.save(f'{TMP}/end.png')
ENC = ['-c:v', 'h264_nvenc', '-preset', 'p6', '-rc', 'vbr', '-cq', '19', '-b:v', '16M', '-maxrate', '24M', '-pix_fmt', 'yuv420p']
def ff(*a): r = subprocess.run([FF, '-v', 'error', '-y', *map(str, a)], capture_output=True, text=True); assert r.returncode == 0, r.stderr[-900:]
def rgba(p): a = np.asarray(Image.open(p)).astype(np.float32); al = a[..., 3:] / 255; return a[..., 2::-1] * al, 1 - al   # BGR đã nhân sẵn độ mờ
def run(src, at, ln, out, vf, draw):
    """Đọc khung hình thô, vẽ chữ bằng numpy rồi nén lại."""
    n = int(round(ln * FPS)); size = W * H * 3; dec = subprocess.Popen([FF, '-v', 'error', '-i', src, '-vf', f'fps={FPS},trim=start={at}:duration={ln + .1},setpts=PTS-STARTPTS,{vf}', '-an', '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-'], stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
    enc = subprocess.Popen([FF, '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', *ENC, out], stdin=subprocess.PIPE); b = None
    for f in range(n):
        r = dec.stdout.read(size); b = r if len(r) == size else b; assert b, src; enc.stdin.write(draw(np.frombuffer(b, np.uint8).reshape(H, W, 3), f / FPS).tobytes())
    dec.stdout.close(); dec.kill(); enc.stdin.close(); assert enc.wait() == 0
def paint(im, lay, dy, a):
    """Đặt lớp chữ lệch dy điểm ảnh, đậm a, chỉ tính trong vùng có chữ."""
    c, inv, y0, y1 = lay; y0d, y1d = max(0, y0 + dy), min(H, y1 + dy); c = c[y0d - dy - y0:y1d - dy - y0]; inv = inv[y0d - dy - y0:y1d - dy - y0]
    if a < 1: inv = 1 - (1 - inv) * a; c = c * a
    im[y0d:y1d] = cv2.add(cv2.multiply(im[y0d:y1d].astype(np.float32), np.repeat(inv, 3, 2)), c).astype(np.uint8)
def layer(p): c, inv = rgba(p); ys = np.where((inv < 1).any((1, 2)))[0]; y0, y1 = ys[0], ys[-1] + 1; return c[y0:y1], inv[y0:y1], y0, y1
PW, PH, PX, PY = (1500, 844, 210, 208) if WIDEV else (776, 1380, 152, 512)
def rim(w, h, r): a = np.zeros((h * 2, w * 2), np.uint8); cv2.rectangle(a, (r * 2, 0), (w * 2 - r * 2, h * 2), 255, -1); cv2.rectangle(a, (0, r * 2), (w * 2, h * 2 - r * 2), 255, -1); [cv2.circle(a, c, r * 2, 255, -1) for c in ((r * 2, r * 2), (w * 2 - r * 2, r * 2), (r * 2, h * 2 - r * 2), (w * 2 - r * 2, h * 2 - r * 2))]; return (cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA) / 255.0).astype(np.float32)[..., None]
CASE, GLASS = rim(PW + 36, PH + 36, 74), rim(PW, PH, 56)
def phone(f):
    """Màn hình game nằm trong khung điện thoại, nền là chính cảnh đó làm mờ."""
    b = cv2.resize(cv2.GaussianBlur(cv2.resize(f, (W // 8, H // 8), interpolation=cv2.INTER_AREA), (0, 0), 7), (W, H), interpolation=cv2.INTER_CUBIC); b = (b * .62 + np.array([62, 24, 8]) * .5).clip(0, 255).astype(np.uint8)
    for m, x, y, c in ((CASE, PX - 18, PY - 18, np.array([30, 22, 18], np.float32)), (GLASS, PX, PY, cv2.resize(f, (PW, PH), interpolation=cv2.INTER_AREA))): z = b[y:y + m.shape[0], x:x + m.shape[1]]; z[:] = (z * (1 - m) + c * m).astype(np.uint8)
    return b
def seg(k):
    n, at, ln, a, b, box, snd = CUT[k]; same = k > 0 and CUT[k - 1][3:5] == (a, b); caption(k, a, b); cap, sh = layer(f'{TMP}/cap{k}.png'), layer(f'{TMP}/shade.png')
    z = f'crop={box[2]}*iw:{box[2]}*ih:{box[0]}*iw:{box[1]}*ih,' if box and box != 'phone' else ''
    def draw(f, t):
        im = phone(f) if box == 'phone' else f.copy(); paint(im, sh, 0, 1); e = 1 if same else min(1, t / .16); paint(im, cap, int(-70 * (1 - e) ** 2), e); return im
    run(f'{SRC}/{n}.webm', at, ln, f'{TMP}/s{k:02d}.mp4', f'{z}scale={W}:{H}:flags=lanczos,hue=s=1.12', draw)
def last():
    lay = layer(f'{TMP}/end.png')
    def draw(f, t): im = cv2.resize(cv2.GaussianBlur(cv2.resize(f, (W // 4, H // 4), interpolation=cv2.INTER_AREA), (0, 0), 6), (W, H), interpolation=cv2.INTER_CUBIC); im = (im * .6).astype(np.uint8); e = min(1, t / .3); paint(im, lay, int(60 * (1 - e) ** 2), e); return im
    run(f'{SRC}/arena.webm' if WIDEV else f'{SRC}/clip4/arena.webm', 2, END, f'{TMP}/s{len(CUT):02d}.mp4', f'scale={W}:{H}', draw)
def music():
    """Nhạc nền tự tổng hợp, 120 nhịp/phút nên cảnh nào cũng cắt đúng phách."""
    n = int(TOTAL * SR); L = np.zeros(n + SR); R = np.zeros(n + SR); rs = np.random.RandomState(4); duck = np.ones(n + SR)
    def put(t, x, g, pan=0):
        i = int(t * SR); j = min(len(L), i + len(x)); x = x[:j - i] * g; L[i:j] += x * (1 - max(0, pan)); R[i:j] += x * (1 + min(0, pan))
    def T(d): return np.arange(int(d * SR)) / SR
    f = lambda m: 440 * 2 ** ((m - 69) / 12)
    t = T(.28); kick = np.sin(2 * np.pi * (48 * t + 110 * (1 - np.exp(-t * 32)) / 32)) * np.exp(-t * 11)
    t = T(.2); nz = rs.randn(len(t)); clap = (nz - np.convolve(nz, np.ones(9) / 9, 'same')) * np.exp(-t * 24) * .6; t = T(.06); hz = rs.randn(len(t)); hat = (hz - np.convolve(hz, np.ones(4) / 4, 'same')) * np.exp(-t * 75)
    def pluck(m, d=.34): t = T(d); return sum(np.sin(2 * np.pi * f(m) * h * t) / h ** 1.3 * np.exp(-t * (7 + 3 * h)) for h in range(1, 7))
    def saw(m, d): t = T(d); e = np.minimum(1, t / .02) * np.minimum(1, (d - t) / .06); return sum(np.sin(2 * np.pi * f(m) * (1 + c) * h * t + h) / h for h in range(1, 8) for c in (-.0035, .0035)) * e
    def bass(m, d=.22): t = T(d); return (np.sin(2 * np.pi * f(m) * t) + .5 * np.sin(4 * np.pi * f(m) * t) + .2 * np.sin(6 * np.pi * f(m) * t)) * np.exp(-t * 5) * np.minimum(1, t / .004)
    chords = [(45, 57, 60, 64), (41, 57, 60, 65), (48, 55, 60, 64), (43, 55, 59, 62)]; riff = [76, None, 74, 76, None, 72, 74, None, 76, None, 79, 76, None, 74, 72, None]; beats = int(round(TOTAL * 2)); stop = beats - int(END * 2)
    for b in range(beats):
        at = b * .5; c = chords[b // 4 % 4]; end = b >= stop
        if end:
            if b == stop:
                for m in (48, 55, 60, 64, 67, 72): put(at, saw(m, 2.8) * np.exp(-T(2.8) * 1.1), .035, (m % 3 - 1) * .4)
                put(at, kick, .9); put(at, clap, .5)
            continue
        put(at, kick, .85); i = int(at * SR); duck[i:i + int(.22 * SR)] = np.minimum(duck[i:i + int(.22 * SR)], np.linspace(.35, 1, int(.22 * SR)))
        if b % 2: put(at, clap, .42)
        for q in range(4): put(at + q * .125, hat, .13 if q % 2 else .2 if q == 2 else .09, .3)
        put(at + .25, bass(c[0] - 12 if c[0] > 44 else c[0]), .5); put(at + .375, bass(c[0]), .3)
        if b % 4 == 0:
            for m in c[1:]: put(at, saw(m, 2.0), .020, (m % 3 - 1) * .5)
        for q in range(2): put(at + q * .25, pluck(c[1 + (b * 2 + q) % 3] + 12), .10, -.4 if q else .4)
        for q in range(2):
            m = riff[(b * 2 + q) % 16]
            if m and b >= 4: put(at + q * .25, pluck(m, .5), .19, .1)
    x = np.stack([L, R], 1)[:n] * (.55 + .45 * duck[:n, None]); return x
def sound():
    x = music() * .62; at = 0
    for k, c in enumerate(CUT):
        p = f'{SRC}/{c[0]}.wav'
        if c[6] and os.path.exists(p):
            w = wave.open(p); a = np.frombuffer(w.readframes(w.getnframes()), 'int16').reshape(-1, 2) / 32768; a = a[int(c[1] * SR):int((c[1] + c[2]) * SR)]; i = int(at * SR); a = a[:min(len(a), len(x) - i)].copy(); m = 240; a[:m] *= np.linspace(0, 1, m)[:, None]; a[-m:] *= np.linspace(1, 0, m)[:, None]; x[i:i + len(a)] += a * 1.25
        at += c[2]
    x[-int(.5 * SR):] *= np.linspace(1, 0, int(.5 * SR))[:, None]; x = np.tanh(x * 1.15); x *= .89 / np.abs(x).max(); print('rms', round(20 * math.log10(np.sqrt((x ** 2).mean())), 1), 'dB')
    w = wave.open(f'{TMP}/mix.wav', 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((x * 32767).astype('int16').tobytes()); w.close()
shade(); endcard()
with ThreadPoolExecutor(3) as ex: list(ex.map(seg, range(len(CUT))))
last(); sound(); open(f'{TMP}/list.txt', 'w').write(''.join(f"file 's{k:02d}.mp4'\n" for k in range(len(CUT) + 1)))
ff('-f', 'concat', '-safe', 0, '-i', f'{TMP}/list.txt', '-i', f'{TMP}/mix.wav', '-c:v', 'copy', '-c:a', 'aac', '-b:a', '192k', '-movflags', '+faststart', OUT + ('promo_landscape.mp4' if WIDEV else 'promo_vertical.mp4'))
if not WIDEV: ff('-i', OUT + 'promo_vertical.mp4', '-i', f'{TMP}/mix.wav', '-filter_complex', '[0:v]fps=30,split[a][b];[a]scale=222:394,crop=180:390,gblur=sigma=9,scale=886:1920[c];[b]scale=886:1576:flags=lanczos[d];[c][d]overlay=0:172,setsar=1,format=yuv420p[o]', '-map', '[o]', '-map', '1:a', *ENC[:-6], '-b:v', '11M', '-maxrate', '12M', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '256k', '-movflags', '+faststart', OUT + 'app_store_preview_886x1920.mp4')
print(TOTAL, 'giây')
