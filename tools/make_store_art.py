"""Icon và ảnh ngang 1024x500 cho Google Play. python tools/make_store_art.py <ảnh sân không có nút>"""
import sys; from PIL import Image, ImageDraw
O='store_screenshots/'; i=Image.open('Assets/Brand/icon.png').convert('RGB'); i.resize((1024,1024)).save(O+'icon_1024.png'); i.resize((512,512),Image.LANCZOS).save(O+'icon_512.png')
b=Image.open(sys.argv[1]).convert('RGB'); w,h=b.size; cw=int(w*.62); ch=int(cw*500/1024); x=int(w*.19)-int(cw*.19); y=int(h*.22); b=b.crop((x,y,x+cw,y+ch)).resize((1024,500),Image.LANCZOS)
g=Image.new('L',(1024,1),0); g.putdata([int(235*max(0,1-x/640)**.75) for x in range(1024)]); b.paste((8,34,60),(0,0),g.resize((1024,500)))
l=Image.open('Assets/Resources/UI/logo_wide.png').convert('RGBA'); l=l.crop(l.getbbox()); l=l.resize((470,int(470*l.height/l.width)),Image.LANCZOS); b.paste(l,(40,250-l.height//2),l); b.save(O+'feature_1024x500.png')
