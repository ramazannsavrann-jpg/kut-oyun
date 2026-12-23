# Devin Omzu haritası: yükseklik, engeller, boyama (küçük harita) ve dizilim. Konumlar web yönünde (x, z).
import numpy as np,cv2,json,math,random,os
R=random.Random(11); N,C,X0,Z0=137,1.25,-85.,-99.; K=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/'); rs=np.random.RandomState(4)
OBA=(0,33,8); GOL=(0,4,11,8); BOGA=(17,-33,10.5)
ALAN=[(-24,21,10),(23,23,9.5),(-28,-6,10.5),(27,-3,10.5),(-15,-28,10)]
YOL=[((0,33),(0,14)),((0,29),(-24,21)),((0,29),(23,23)),((-24,21),(-28,-6)),((23,23),(27,-3)),((-9,4),(-28,-6)),((9,4),(27,-3)),((0,14),(0,-10)),((-28,-6),(-15,-28)),((0,-10),(-15,-28)),((0,-10),(17,-33)),((27,-3),(17,-33)),((0,33),(0,42))]
DAMAR=[(-10,17),(34,12),(-38,7),(-34,-20),(32,-15),(1,-17),(-27,-34)]
def seg(x,z,a,b):
    ax,az=a; bx,bz=b; dx,dz=bx-ax,bz-az; t=np.clip(((x-ax)*dx+(z-az)*dz)/(dx*dx+dz*dz),0,1); s=np.sin(t*math.pi*2+ax)*1.6*np.sin(t*math.pi); L=math.hypot(dx,dz); return np.hypot(x-ax-dx*t+dz/L*s,z-az-dz*t-dx/L*s)
def acik(x,z):
    d=np.minimum(np.hypot(x-OBA[0],z-OBA[1])-OBA[2],np.hypot(x-BOGA[0],z-BOGA[1])-BOGA[2])
    for a in ALAN: d=np.minimum(d,np.hypot(x-a[0],z-a[1])-a[2])
    for a,b in YOL: d=np.minimum(d,seg(x,z,a,b)-2.6)
    for a in DAMAR: d=np.minimum(d,np.hypot(x-a[0],z-a[1])-3)
    return np.minimum(d,(np.hypot((x-GOL[0])/GOL[2],(z-GOL[1])/GOL[3])-1)*9)
def gur(boy,sec,sh):
    g=rs.rand(sec+3,sec+3).astype(np.float32); return cv2.resize(g,(sh,sh),interpolation=cv2.INTER_CUBIC)-.5
xs=X0+np.arange(N)*C; zs=Z0+np.arange(N)*C; x,z=np.meshgrid(xs,zs); d=acik(x,z); sm=lambda a,b,v:(lambda t:t*t*(3-2*t))(np.clip((v-a)/(b-a),0,1))
H=(34-z)*.055*sm(-60,0,34-z)+gur(0,16,N)*1.5+gur(0,40,N)*.5; dis=np.maximum(np.abs(x),np.abs(z)); H+=sm(.5,7,d)*(3+gur(0,24,N)*4); H+=sm(44,75,np.hypot(x,z*.95))*(20+gur(0,18,N)*22)+sm(46,60,dis)*4
g=np.hypot((x-GOL[0])/GOL[2],(z-GOL[1])/GOL[3]); gy=1.35; H=gy+(H-gy)*sm(.95,1.75,g); H=np.where(g<1.05,gy,H)
o=np.hypot(x-OBA[0],z-OBA[1]); H=.4+(H-.4)*sm(5,12,o); b=np.hypot(x-BOGA[0],z-BOGA[1]); H=4.4+(H-4.4)*sm(7.5,14,b)
def yuk(X,Z):
    u,v=(X-X0)/C,(Z-Z0)/C; i,j=int(u),int(v); a,b=u-i,v-j; return float((H[j,i]*(1-a)+H[j,i+1]*a)*(1-b)+(H[j+1,i]*(1-a)+H[j+1,i+1]*a)*b)
CAM=[];KAYA=[];ENG=[]
def bos(X,Z,r,l): return all(math.hypot(X-e[0],Z-e[1])>e[2]+r for e in l)
# boğa meydanındaki direk taşlar: boğa bunlara çarpınca sersemler
for i in range(5): a=i*math.tau/5+.3; X,Z=BOGA[0]+math.cos(a)*7.2,BOGA[1]+math.sin(a)*7.2; KAYA.append((X,Z,1.15,1.5,R.uniform(0,6))); ENG.append((X,Z,1.25))
for t in range(9000):
    X,Z=R.uniform(-60,60),R.uniform(-62,56); q=float(acik(np.float64(X),np.float64(Z))); ic=max(abs(X),abs(Z))<47
    if len(KAYA)<95 and q>1.6 and q<9 and t%2:
        r=R.uniform(.9,2.4); 
        if bos(X,Z,r*.9,ENG): KAYA.append((X,Z,r,R.uniform(.75,1.7),R.uniform(0,6.28))); ENG.append((X,Z,r*.95)) if ic else 0
    elif len(CAM)<250 and q>1.1:
        if bos(X,Z,1.5,ENG): CAM.append((X,Z,R.uniform(.62,1.15))); ENG.append((X,Z,.42)) if ic else 0
for X,Z,r in((-3,34.4,.75),(-4.4,29,.5),(3.3,29.5,.55),(-4.2,41.6,.9),(4.2,41.6,.9)): ENG.append((X,Z,r))
np.concatenate([np.array([N,C,X0,Z0,len(ENG)],np.float32),H.astype(np.float32).ravel(),np.array(ENG,np.float32).ravel()]).astype('<f4').tofile(K+'KUT/Assets/KUT/Resources/zemin2.bytes')
# boyama: açık = kar, kahve = toprak yol; aynı resim küçük haritadır
B=1024; L=(N-1)*C; px=X0+(np.arange(B)+.5)/B*L; pz=Z0+(np.arange(B)+.5)/B*L; X,Z=np.meshgrid(px,pz); D=np.full_like(X,99)
for a,b in YOL: D=np.minimum(D,seg(X,Z,a,b)-1.1)
D=np.minimum(D,np.hypot(X-OBA[0],Z-OBA[1])-4.6); D=np.minimum(D,np.hypot(X-BOGA[0],Z-BOGA[1])-6.2)
for a in DAMAR: D=np.minimum(D,np.hypot(X-a[0],Z-a[1])-1.7)
n=gur(0,300,B)*2.2+gur(0,120,B)*2+gur(0,60,B)*1.6; yo=1-sm(-.6,.7,D+n); hh=cv2.resize(H.astype(np.float32),(B,B),interpolation=cv2.INTER_CUBIC); gx=cv2.Sobel(hh,cv2.CV_32F,1,0,ksize=5); gz=cv2.Sobel(hh,cv2.CV_32F,0,1,ksize=5); s=np.clip(gx*.022+gz*.022,-.2,.14)
kar=np.stack([.80+s,.87+s,.94+s*.8],-1); top=np.stack([.47+s*.5,.38+s*.5,.31+s*.4],-1); im=kar*(1-yo[...,None])+top*yo[...,None]; q=np.hypot((X-GOL[0])/GOL[2],(Z-GOL[1])/GOL[3]); m=(1-sm(.96,1.03,q+gur(0,60,B)*.12))[...,None]; im=im*(1-m)+np.array([.56,.77,.86])*m
cv2.imwrite(K+'KUT/Assets/KUT/Malzeme/zemin2.png',cv2.flip((np.clip(im,0,1)*255).astype(np.uint8)[...,::-1],0))
yz=lambda l:[dict(x=round(a[0],2),z=round(a[1],2),y=round(yuk(a[0],a[1]),2),b=round(a[2],2),h=round(a[3],2) if len(a)>3 else 1,a=round(a[4],2) if len(a)>4 else 0) for a in l]
json.dump(dict(cam=yz(CAM),kaya=yz(KAYA),gol=[GOL[0],GOL[1],GOL[2],GOL[3],gy]),open(K+'aktarim/omuz.json','w')); print('çam',len(CAM),'kaya',len(KAYA),'engel',len(ENG),'yükseklik',H.min(),H.max())
for a,b in YOL: 
    p=[yuk(a[0]+(b[0]-a[0])*t/30,a[1]+(b[1]-a[1])*t/30) for t in range(31)]; print([round(v,1) for v in p[::6]],end=' ')
