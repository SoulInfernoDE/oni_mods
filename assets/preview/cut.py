# Cuts the filmed pictures src/s_NNNN.jpg (960x960) into the loop: frozen background, moving worker, hatches and windows.
# Usage: cut.py <size> <step> <output folder> <infinity sign png> [tolerance]
import sys,os,numpy as np
TOL=float(sys.argv[5]) if len(sys.argv)>5 else 9
from PIL import Image,ImageFilter,ImageDraw
SIZE=int(sys.argv[1]); STEP=float(sys.argv[2]); OUT=sys.argv[3]; LOGO=sys.argv[4]
X0,Y0,S=0,0,960
box=(X0,Y0,X0+S,Y0+S)
def im(i): return Image.open(f'src/s_{i:04d}.jpg').convert('RGB').crop(box).resize((SIZE,SIZE),Image.LANCZOS)
A=lambda i: np.asarray(im(i)).astype(np.float32)
# (first, last, frames that show the empty stage right before)
SEG=[(360,414,(336,350)),(460,512,(440,454)),(572,640,(552,566)),(50,110,(34,46)),(162,220,(144,156)),(274,332,(256,268)),(354,358,(336,350))]
def med(a,b): return np.median(np.stack([A(i) for i in range(a,b,2)]),0)
plate=np.median(np.stack([A(i) for i in list(range(0,46,6))+list(range(116,156,6))+list(range(224,270,6))+list(range(418,456,6))+list(range(516,566,6))]),0)
P=SIZE/4.7
def rect(x0,x1,y1,y0): return [int(round(v)) for v in ((x0-9.55)*P,(6.2-y1)*P,(x1-9.55)*P,(6.2-y0)*P)]
LIVE=[rect(12.09,12.97,2.92,2.09),rect(13.06,13.95,3.89,2.09),rect(12.03,13.03,4.24,3.72),rect(13.03,14.04,5.24,4.72)]   # windows, hatches
live=np.zeros((SIZE,SIZE),bool)
for x0,y0,x1,y1 in LIVE: live[y0:y1,x0:x1]=True
os.makedirs(OUT,exist_ok=True); [os.remove(OUT+'/'+f) for f in os.listdir(OUT)]
logo=Image.open(LOGO).convert('RGBA'); w=int(SIZE*0.47); logo=logo.resize((w,int(w*logo.height/logo.width)),Image.LANCZOS)
seq=[]; pos=0.0
for a,b,p in SEG:
    base=med(*p); i=float(a)
    while i<=b: seq.append((int(round(i)),base)); i+=STEP
n=0; prev=None; still=None
for idx,base in seq:
    f=A(idx); d=np.abs(f-base).max(2); m=Image.fromarray((d>26).astype(np.uint8)*255)
    r=max(3,int(SIZE/480*3)|1)
    m=m.filter(ImageFilter.MedianFilter(3)).filter(ImageFilter.MaxFilter(2*r+1)).filter(ImageFilter.MinFilter(2*r-1))
    a0=np.asarray(m.resize((SIZE//4,SIZE//4),Image.BOX))>60; keep=np.zeros_like(a0); seen=np.zeros_like(a0); H,W=a0.shape
    for sy,sx in zip(*np.nonzero(a0)):
        if seen[sy,sx]: continue
        st=[(sy,sx)]; seen[sy,sx]=True; comp=[]
        while st:
            y,x=st.pop(); comp.append((y,x))
            for yy,xx in((y+1,x),(y-1,x),(y,x+1),(y,x-1)):
                if 0<=yy<H and 0<=xx<W and a0[yy,xx] and not seen[yy,xx]: seen[yy,xx]=True; st.append((yy,xx))
        if len(comp)>=14:
            for y,x in comp: keep[y,x]=True
    big=np.asarray(Image.fromarray(keep.astype(np.uint8)*255).resize((SIZE,SIZE)).filter(ImageFilter.MaxFilter(9)))>0
    m=Image.fromarray((np.asarray(m)*(big)).astype(np.uint8))
    # close holes inside the worker
    flood=Image.new('L',(SIZE+2,SIZE+2),0); flood.paste(m,(1,1)); ImageDraw.floodfill(flood,(0,0),128); fl=np.asarray(flood)[1:-1,1:-1]
    mask=(fl!=128)
    mask|=live
    soft=np.asarray(Image.fromarray(mask.astype(np.uint8)*255).filter(ImageFilter.GaussianBlur(0.8*SIZE/480))).astype(np.float32)[...,None]/255
    out=plate*(1-soft)+f*soft
    if still is not None:
        same=np.abs(out-still).max(2)<TOL; out[same]=still[same]
    still=out.copy()
    g=Image.fromarray(np.clip(out,0,255).astype(np.uint8)); g.paste(logo,(int(SIZE*0.03),int(SIZE*0.045)),logo); g.save(f'{OUT}/{n:03d}.png'); n+=1
print(n,'pictures')
