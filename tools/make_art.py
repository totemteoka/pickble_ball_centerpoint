"""Sinh font và mọi texture của game. Chạy: python tools/make_art.py  (cần pillow, numpy, fonttools)"""
import os, sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
R='Assets/Resources/'; os.makedirs(R+'Tex',exist_ok=True); os.makedirs(R+'UI',exist_ok=True); os.makedirs(R+'Fonts',exist_ok=True)
F=R+'Fonts/PickleCond.ttf'; FX=R+'Fonts/PickleWide.ttf'
SRC=r'C:/Program Files/Android/Android Studio/plugins/design-tools/resources/layoutlib/data/fonts/RobotoFlex-Regular.ttf'
if not os.path.exists(F) or '--font' in sys.argv:
    from fontTools.ttLib import TTFont
    from fontTools.varLib.instancer import instantiateVariableFont
    from fontTools import subset
    for out,name,loc in ((F,'Pickle Cond',dict(wght=760,wdth=62)),(FX,'Pickle Wide',dict(wght=1000,wdth=151))):
        f=TTFont(SRC); ax={a.axisTag:(a.minValue,a.defaultValue,a.maxValue) for a in f['fvar'].axes}
        l={k:v[1] for k,v in ax.items()}; l.update({k:max(ax[k][0],min(ax[k][2],v)) for k,v in loc.items()})
        f=instantiateVariableFont(f,l)
        o=subset.Options(); o.layout_features=['kern','mark','mkmk','ccmp','liga']; o.name_IDs=['*']; o.notdef_outline=True
        s=subset.Subsetter(o); s.populate(unicodes=[*range(0x20,0x250),*range(0x300,0x330),*range(0x1EA0,0x1EFA),0x2013,0x2014,0x2018,0x2019,0x201C,0x201D,0x2022,0x2026,0x20AB,0xB7]); s.subset(f)
        for n in f['name'].names:
            if n.nameID in (1,4,16): n.string=name
            if n.nameID==6: n.string=name.replace(' ','')
        f.save(out); print(out,os.path.getsize(out)//1024,'KB', 'ộ' and all(ord(c) in f.getBestCmap() for c in 'ĐÀNẴGộểữ'))
font=lambda p,s: ImageFont.truetype(p,s)
def text(d,xy,t,f,fill,anchor='mm',**k): d.text(xy,t,font=f,fill=fill,anchor=anchor,**k)
def fit(path,t,w,h):
    s=h
    while s>8:
        f=font(path,s); b=f.getbbox(t)
        if b[2]-b[0]<=w and b[3]-b[1]<=h: return f
        s-=2
    return font(path,8)

# --- chữ sơn trên sân
im=Image.new('L',(2048,512),0); d=ImageDraw.Draw(im); f=fit(FX,'ĐÀ NẴNG',1960,430); text(d,(1024,256),'ĐÀ NẴNG',f,255); im.save(R+'Tex/court_text.png')

# --- atlas biển hiệu 2048x2048, 8 hàng 256px
A=Image.new('RGB',(2048,2048),(240,236,222)); d=ImageDraw.Draw(A)
def banner(row,bg,fg,t,x0=0,x1=2048,stripe=None,path=FX):
    y=row*256; d.rectangle((x0,y,x1-1,y+255),fill=bg)
    if stripe: d.rectangle((x0,y+10,x1-1,y+18),fill=stripe); d.rectangle((x0,y+236,x1-1,y+244),fill=stripe)
    f=fit(path,t,(x1-x0)*0.92,150); text(d,((x0+x1)//2,y+128),t,f,fg)
banner(0,(196,48,38),(255,224,120),'GIẢI PICKBALL CENTER POINT',stripe=(230,96,70))
banner(1,(24,104,124),(250,246,230),'CHÚC CÁC ĐỘI THI ĐẤU TỐT!',stripe=(60,150,165))
banner(2,(18,92,96),(255,224,120),'SÓNG BIỂN',0,1024); banner(2,(245,240,225),(24,92,130),'NƯỚC MÍA · DỪA TƯƠI',1024,2048,path=F)
banner(3,(24,92,150),(255,255,255),'MỸ KHÊ BEACH OPEN',stripe=(250,200,70))
# hàng 4-5: chữ số bảng điểm 0..19
for i in range(20):
    x=(i%10)*204; y=1024+(i//10)*256
    d.rectangle((x+6,y+6,x+198,y+250),fill=(246,244,236)); d.line((x+6,y+128,x+198,y+128),fill=(190,186,176),width=3)
    text(d,(x+102,y+128),str(i),fit(F,str(i),170,190),(20,24,34))
# hàng 6: bảng thông báo
d.rectangle((0,1536,1023,2047),fill=(238,244,246)); d.rectangle((0,1536,1023,1640),fill=(24,104,150)); text(d,(512,1588),'NỘI QUY BÃI TẮM',font(FX,60),(255,255,255))
for k in range(7): d.rectangle((60,1680+k*48,60+[820,760,880,600,840,700,500][k],1696+k*48),fill=(120,146,160))
banner(6,(120,72,40),(250,236,200),'ĐỘI NHÀ     ĐỘI KHÁCH',1024,2048,path=F)
A.save(R+'Tex/signs.png')

# --- ba sân mới: chữ sơn và atlas biển hiệu thứ hai (cùng lưới 8 hàng)
for n,t in((1,'ARENA'),(2,'CENTER POINT'),(3,'LÀNG QUÊ')):
    im=Image.new('L',(2048,512),0); dd=ImageDraw.Draw(im); text(dd,(1024,256),t,fit(FX,t,1960,430),255); im.save(R+f'Tex/court_text{n}.png')
A=Image.new('RGB',(2048,2048),(20,24,36)); d=ImageDraw.Draw(A)
banner(0,(16,20,44),(120,220,255),'NHÀ THI ĐẤU',stripe=(255,184,44))
banner(1,(26,18,44),(255,150,190),'SÂN CENTER POINT',stripe=(90,220,230))
banner(2,(176,32,28),(255,222,96),'HỘI LÀNG PICKBALL',stripe=(255,200,70))
banner(3,(20,30,60),(255,255,255),'BAN TỔ CHỨC',0,1024); banner(3,(30,16,40),(90,230,240),'SKY BAR',1024,2048)
banner(4,(12,16,40),(255,196,60),'GIẢI CENTER POINT',stripe=(60,120,255)); banner(5,(120,24,20),(255,214,90),'ĐÌNH LÀNG',0,1024); banner(5,(238,226,190),(110,60,30),'TRÀ ĐÁ · CHÈ XANH',1024,2048,path=F)
A.save(R+'Tex/signs2.png')

# --- nhiễu lặp (R mịn, G thô, B mây)
def noise(n,beta,seed):
    g=np.random.default_rng(seed); fx=np.fft.fftfreq(n)[:,None]; fy=np.fft.fftfreq(n)[None]; k=np.sqrt(fx*fx+fy*fy); k[0,0]=1
    a=np.fft.ifft2(np.fft.fft2(g.normal(size=(n,n)))/k**beta).real; a=(a-a.mean())/a.std(); return np.clip(a*0.2+0.5,0,1)
N=np.stack([noise(512,0.5,1),noise(512,1.5,2),noise(512,1.9,3)],-1); Image.fromarray((N*255).astype('uint8')).save(R+'Tex/noise.png')
h=noise(512,1.45,7); gx=(np.roll(h,-1,1)-np.roll(h,1,1))*9; gy=(np.roll(h,-1,0)-np.roll(h,1,0))*9; nz=1/np.sqrt(gx*gx+gy*gy+1)
Image.fromarray((np.stack([-gx*nz*.5+.5,-gy*nz*.5+.5,nz*.5+.5],-1)*255).astype('uint8')).save(R+'Tex/waves.png')

# --- bóng pickleball: vàng, lỗ tròn (trải lat-long)
b=Image.new('RGB',(1024,512),(236,214,40)); d=ImageDraw.Draw(b)
for i in range(40):
    y=1-2*(i+.5)/40; ph=math.pi*(3-math.sqrt(5))*i; lat=math.acos(y); u=(ph/(2*math.pi))%1*1024; v=lat/math.pi*512; r=21; rx=r/max(.25,math.sin(lat))
    for o in(-1024,0,1024): d.ellipse((u-rx+o,v-r,u+rx+o,v+r),fill=(66,58,14))
b.save(R+'Tex/ball.png')

# --- UI (vẽ 4x rồi thu nhỏ)
def ui(n,w,h,fn,ss=4):
    im=Image.new('RGBA',(w*ss,h*ss),(255,255,255,0)); fn(ImageDraw.Draw(im),ss,im); im.resize((w,h),Image.LANCZOS).save(R+'UI/'+n+'.png')
W=(255,255,255,255)
ui('round',64,64,lambda d,s,i:d.rounded_rectangle((0,0,64*s-1,64*s-1),14*s,fill=W))
ui('round_line',64,64,lambda d,s,i:d.rounded_rectangle((s,s,63*s-1,63*s-1),14*s,outline=W,width=int(3.2*s)))
ui('disc',256,256,lambda d,s,i:d.ellipse((2*s,2*s,254*s,254*s),fill=W))
ui('ring',256,256,lambda d,s,i:d.ellipse((3*s,3*s,253*s,253*s),outline=W,width=6*s))
ui('ring_thick',256,256,lambda d,s,i:d.ellipse((3*s,3*s,253*s,253*s),outline=W,width=15*s))
ui('up',96,96,lambda d,s,i:d.line((22*s,60*s,48*s,34*s,74*s,60*s),fill=W,width=10*s,joint='curve'))
ui('pause',96,96,lambda d,s,i:(d.rounded_rectangle((28*s,22*s,42*s,74*s),4*s,fill=W),d.rounded_rectangle((54*s,22*s,68*s,74*s),4*s,fill=W)))
def ball(d,s,i):
    Y,X=np.mgrid[0:128*s,0:128*s]; x=(X/s-64)/60; y=(Y/s-64)/60; r2=x*x+y*y; z=np.sqrt(np.clip(1-r2,0,1)); l=np.clip(-.45*x-.6*y+.66*z,0,1)
    c=np.array([238,190,38])[None,None]*(0.42+0.68*l[...,None])
    for hx,hy in((0,0),(.52,.1),(-.52,-.08),(.2,.55),(-.3,.5),(.28,-.52),(-.24,-.56),(.78,-.36),(-.8,.36),(.72,.52),(-.72,-.5)):
        hz=math.sqrt(max(0,1-hx*hx-hy*hy)); m=(x*hx+y*hy+z*hz)>0.985; c=np.where(m[...,None],np.array([58,46,10]),c)
    a=np.clip((1-np.sqrt(r2))*60*s,0,1)*255
    i.paste(Image.fromarray(np.dstack([np.clip(c,0,255),a]).astype('uint8'),'RGBA'))
ui('ball',128,128,ball)
g=np.linspace(0,1,64)[:,None].repeat(4,1); Image.fromarray(np.dstack([np.full_like(g,255)]*3+[g*255]).astype('uint8'),'RGBA').save(R+'UI/fade.png')
print('art ok')

# --- logo và icon (vẽ gấp đôi rồi thu nhỏ cho mịn)
os.makedirs('Assets/Brand',exist_ok=True)
def emblem(S):
    """Quả bóng pickleball vàng có lỗ, hai vợt bắt chéo phía sau."""
    n=S*2; E=Image.new('RGBA',(n,n),(0,0,0,0)); u=n/1000
    for ang,face in ((34,(38,166,154)),(-34,(232,92,60))):
        P=Image.new('RGBA',(n,n),(0,0,0,0)); d=ImageDraw.Draw(P); w=(255,255,255,255)
        d.rounded_rectangle((455*u,560*u,545*u,960*u),45*u,fill=w); d.rounded_rectangle((285*u,40*u,715*u,640*u),170*u,fill=w)
        d.rounded_rectangle((473*u,600*u,527*u,942*u),27*u,fill=(27,40,58,255)); d.rounded_rectangle((311*u,66*u,689*u,614*u),146*u,fill=face+(255,))
        E.alpha_composite(P.rotate(ang,Image.BICUBIC,center=(500*u,560*u)))
    d=ImageDraw.Draw(E); c=500*u; cy=520*u; r=262*u
    d.ellipse((c-r-26*u,cy-r-26*u,c+r+26*u,cy+r+26*u),fill=(255,255,255,255)); d.ellipse((c-r,cy-r,c+r,cy+r),fill=(247,184,44,255))
    H=Image.new('RGBA',(n,n),(255,214,92,0)); ImageDraw.Draw(H).ellipse((c-r*0.86,cy-r*0.92,c+r*0.72,cy+r*0.62),fill=(255,214,92,255)); E.alpha_composite(H.filter(ImageFilter.GaussianBlur(26*u)))
    d=ImageDraw.Draw(E)
    for k,(R,a0) in ((1,(0,0)),(6,(0.46,0)),(10,(0.80,18))):
        for i in range(k):
            a=math.radians(a0+i*360/k); q=(0.095 if R else 0.105)*r*(1-0.18*(R>0.7)); x=c+math.cos(a)*R*r; y=cy+math.sin(a)*R*r; d.ellipse((x-q,y-q,x+q,y+q),fill=(150,92,10,255))
    return E.resize((S,S),Image.LANCZOS)
def sky(w,h):
    t=np.linspace(0,1,h)[:,None,None]; a=np.array([22,104,150.]); b=np.array([10,36,66.]); return Image.fromarray(np.broadcast_to(a*(1-t)+b*t,(h,w,3)).astype(np.uint8)).convert('RGBA')
L=Image.new('RGBA',(1400,900),(0,0,0,0)); L.alpha_composite(emblem(600),(400,0)); d=ImageDraw.Draw(L)
text(d,(700,690),'PICKBLE BALL',fit(FX,'PICKBLE BALL',1340,120),(255,255,255,255)); text(d,(700,826),'CENTER POINT',fit(FX,'CENTER POINT',1040,86),(247,184,44,255)); L.save('Assets/Brand/logo.png')
I=sky(1024,1024); I.alpha_composite(emblem(860),(82,72)); I.convert('RGB').save('Assets/Brand/icon.png')
sky(1024,1024).convert('RGB').save('Assets/Brand/icon_bg.png')
G=Image.new('RGBA',(1024,1024),(0,0,0,0)); G.alpha_composite(emblem(610),(207,200)); G.save('Assets/Brand/icon_fg.png')   # nằm gọn trong vùng an toàn của icon Android
W='Assets/WebGLTemplates/Full/'; L.resize((700,450),Image.LANCZOS).save(W+'logo.png',optimize=True); I.resize((192,192),Image.LANCZOS).convert('RGB').save(W+'icon.png',optimize=True)
# logo nằm ngang cho màn hình menu
def wide():
    M=Image.new('RGBA',(1440,400),(0,0,0,0)); d=ImageDraw.Draw(M); f1=fit(FX,'PICKBLE BALL',1000,118); f2=fit(FX,'CENTER POINT',1000,104)
    text(d,(428,146),'PICKBLE BALL',f1,(255,255,255,255),'lm'); text(d,(428,272),'CENTER POINT',f2,(247,184,44,255),'lm')
    S=Image.new('RGBA',M.size,(4,20,36,0)); S.putalpha(M.getchannel('A').point(lambda v:v*150//255)); S=S.filter(ImageFilter.GaussianBlur(7)); O=Image.new('RGBA',M.size,(4,20,36,0)); O.alpha_composite(S,(0,6)); O.alpha_composite(M); O.alpha_composite(emblem(400),(10,0)); return O
wide().save(R+'UI/logo_wide.png')
