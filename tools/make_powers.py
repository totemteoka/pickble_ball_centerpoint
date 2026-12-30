"""Vẽ biểu tượng kỹ năng và nhân vật tự tạo. Chạy: python tools/make_powers.py"""
import os, math
from PIL import Image, ImageDraw
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
W=(255,255,255,255); O=(255,255,255,0); S=6; N=96
def ui(n,fn):
    im=Image.new('RGBA',(N*S,N*S),O); d=ImageDraw.Draw(im); fn(d); im.resize((N,N),Image.LANCZOS).save('Assets/Resources/UI/'+n+'.png')
p=lambda *a:[v*S for v in a]
def line(d,pts,w=8):
    d.line([(x*S,y*S) for x,y in pts],fill=W,width=int(w*S),joint='curve')
    for x,y in (pts[0],pts[-1]): disc(d,x,y,w/2)
def disc(d,x,y,r,f=W): d.ellipse(p(x-r,y-r,x+r,y+r),fill=f)
def poly(d,pts,f=W): d.polygon([(x*S,y*S) for x,y in pts],fill=f)
def arc(cx,cy,r,a,b,n=40): return [(cx+r*math.cos(math.radians(a+(b-a)*i/n)),cy+r*math.sin(math.radians(a+(b-a)*i/n))) for i in range(n+1)]
def head(d,x,y,deg,s=13):
    a=math.radians(deg); poly(d,[(x+s*math.cos(a+t),y+s*math.sin(a+t)) for t in (0,2.35,-2.35)])
ui('s_bolt',lambda d:poly(d,[(56,8),(24,54),(44,54),(36,88),(74,38),(52,38),(64,8)]))
def curve(d):
    a=arc(74,72,52,180,275); line(d,a,7); disc(d,a[0][0],a[0][1]+4,12); head(d,82,20,5,15)
ui('s_curve',curve)
def drop(d):
    line(d,arc(34,52,26,180,350),7); line(d,arc(68,72,8,190,350),6); disc(d,60,62,11); line(d,[(12,84),(84,84)],6)
ui('s_drop',drop)
def rocket(d):
    poly(d,[(80,14),(52,20),(30,46),(48,64),(74,42)]); poly(d,[(34,38),(16,46),(12,60),(28,54)]); poly(d,[(56,62),(48,80),(34,84),(40,68)]); disc(d,60,34,7,O); line(d,[(26,70),(12,84)],6)
ui('s_rocket',rocket)
def wind(d):
    line(d,[(10,36),(56,36)]+arc(56,24,12,90,-130),7); line(d,[(10,52),(74,52)]+arc(74,40,12,90,-120),7); line(d,[(20,68),(54,68)]+arc(54,78,10,-90,110),7)
ui('s_wind',wind)
def dive(d):
    disc(d,64,34,10); line(d,[(54,44),(30,54),(12,50)],11); line(d,[(34,54),(16,66)],9); line(d,[(58,44),(78,56)],8); disc(d,85,60,6); line(d,[(10,84),(86,84)],6)
ui('s_dive',dive)
def wall(d):
    for r in range(4):
        y=16+r*17; o=0 if r%2 else -15
        for c in range(4):
            x0=max(10,10+o+c*30); x1=min(86,10+o+c*30+26)
            if x1-x0>6: d.rounded_rectangle(p(x0,y,x1,y+13),2*S,fill=W)
ui('s_wall',wall)
def sky(d):
    line(d,arc(46,86,34,195,330),0.1); line(d,[(14,84)]+arc(46,46,32,190,350)+[(80,60)],7); head(d,81,70,90,15); disc(d,46,14,9)
ui('s_sky',sky)
def user(d):
    disc(d,42,30,17); d.pieslice(p(12,50,72,110),180,360,fill=W); d.rectangle(p(0,82,96,96),fill=O); d.rectangle(p(74,18,81,44),fill=W); d.rectangle(p(64,28,91,35),fill=W)
ui('user',user)
def moon(d):
    disc(d,62,26,18); disc(d,70,20,16,O); line(d,[(10,84)]+arc(30,84,16,180,360)[1:]+arc(62,84,16,180,280)[1:],0.1); line(d,arc(24,86,14,180,360),6); line(d,[(38,86),(50,50)],6); head(d,53,42,-72,14); disc(d,24,60,8)
ui('s_moon',moon)
def honey(d):
    def hexa(x,y,r,f=W): poly(d,[(x+r*math.cos(math.radians(60*i+30)),y+r*math.sin(math.radians(60*i+30))) for i in range(6)],f)
    for x,y in ((32,30),(64,30),(48,57)): hexa(x,y,17)
    hexa(64,30,9,O); line(d,[(48,70),(48,84)],7); disc(d,48,86,6)
ui('s_honey',honey)
def ghost(d):
    d.pieslice(p(20,10,76,66),180,360,fill=W); d.rectangle(p(20,38,76,74),fill=W)
    for x in (29,48,67): disc(d,x,74,9.4)
    disc(d,38,40,6,O); disc(d,58,40,6,O)
ui('s_ghost',ghost)
def zig(d):
    line(d,[(14,80),(36,58),(28,42),(56,34),(50,20)],7); disc(d,70,20,13); line(d,[(50,20),(62,20)],7)
ui('s_zigzag',zig)
def copy(d):
    disc(d,48,30,19); disc(d,24,66,16); disc(d,24,66,10,O); disc(d,72,66,16); disc(d,72,66,10,O)
ui('s_copy',copy)
def magnet(d):
    line(d,[(24,20),(24,48)]+arc(48,48,24,180,0)+[(72,20)],16); d.rectangle(p(12,26,84,31),fill=O)
    line(d,[(48,14),(48,34)],5)
ui('s_magnet',magnet)
im=Image.new('RGB',(15*N,N),(20,60,100))
for i,n in enumerate('s_bolt s_curve s_drop s_rocket s_wind s_dive s_wall s_sky user s_moon s_honey s_ghost s_zigzag s_copy s_magnet'.split()): q=Image.open('Assets/Resources/UI/'+n+'.png'); im.paste(q,(i*N,0),q)
import sys
if len(sys.argv)>1: im.save(sys.argv[1])
