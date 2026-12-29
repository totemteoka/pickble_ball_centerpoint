"""Ghép nhiều ảnh trong Shots/web thành một tấm để xem nhanh: python tools/sheet.py <ra.png> <cột> <rộng mỗi ảnh> <mẫu tên...>"""
import sys,glob; from PIL import Image
out,c,w=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); f=[x for p in sys.argv[4:] for x in sorted(glob.glob('Shots/web/'+p))]
a=[Image.open(x).convert('RGB') for x in f]; h=max(int(i.height*w/i.width) for i in a); S=Image.new('RGB',(c*(w+8),-(-len(a)//c)*(h+8)),(255,0,255))
for k,i in enumerate(a): S.paste(i.resize((w,int(i.height*w/i.width))),(k%c*(w+8),k//c*(h+8)))
S.save(out); print(f)
