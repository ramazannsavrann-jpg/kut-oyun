# Pul zırh (lamellar) dokusu: her pul ayrı yükseklik, delik ve bağla çizilir; döşenebilir renk, normal, metal/pürüz üretir
import numpy as np,cv2,sys
rs=np.random.RandomState(4); A='/tmp/mh/acg/'
def oku(a,k,n,c=True): i=cv2.imread(f'{A}{a}/{a}_1K-JPG_{k}.jpg',1 if c else 0); return cv2.resize(i,(n,n)).astype(np.float32)/255
def blurw(a,s): p=int(s*4)+2; b=np.pad(a,((p,p),(p,p)),'wrap'); return cv2.GaussianBlur(b,(0,0),s)[p:-p,p:-p]
def pul(ad,met='Metal024',ip=(.42,.06,.04),renk=(1,1,1),N=1024,SX=8,SY=4,yuv=1.0,ton=.22):
    # SX pul yan yana, SY sıra; bir pul kare içinde w x h; sıralar üst üste biner, komşu pullar kenardan biner
    w,h=N//SX,N//SY; H=np.zeros((N,N),np.float32); T=np.ones((N,N),np.float32); IP=np.zeros((N,N),np.float32); KN=np.zeros((N,N),np.float32)
    yy,xx=np.mgrid[0:N,0:N].astype(np.float32)
    for r in range(SY):
        for c in range(SX):
            cx=(c+.5)*w; ust=r*h; dx=(xx-cx+N/2)%N-N/2; dy=(yy-ust+N/2+0)%N-N/2  # dy: sıranın üstünden aşağı
            hw=w*.56; alt=h*1.07; ry=dy/alt; 
            # yuvarlak alt uçlu pul
            R=hw*yuv; ic=np.abs(dx)<hw; dip=dy-(alt-R); e=np.where(dip>0,np.sqrt(np.maximum(0,dx**2+dip**2))-R,np.abs(dx)-hw); m=(e<0)&(dy>-h*.04)&ic
            kal=np.clip(-e/(w*.07),0,1); prof=.30*np.sin(kal*np.pi/2)+.20*(1-(dx/hw)**2)+.05*np.exp(-(dx/(w*.05))**2)
            z=prof+.42*ry+.10*(dx/hw)+rs.uniform(-.02,.02); up=m&(z>H); 
            H=np.where(up,z,H); T=np.where(up,1+rs.uniform(-ton,ton),T); KN=np.where(up,np.clip(1-(-e)/(w*.055),0,1),KN); IP=np.where(up,0,IP)
            # perçin ve bağ
            for ox,oy in ((-.26,.12),(.26,.12)):
                d=np.hypot(dx-ox*w,(dy-oy*h)); z2=np.sqrt(np.maximum(0,1-(d/(w*.075))**2))*.13; u2=(d<w*.075)&(dy>0); H=np.where(u2,H+z2,H); T=np.where(u2,1.35,T)
            d=np.abs(dx); u=(d<w*.055)&(dy>h*.30)&(dy<h*.56); z3=.16*np.sqrt(np.maximum(0,1-(d/(w*.055))**2))*(.8+.2*np.abs(np.sin((dy+dx*1.2)*np.pi/(w*.11)))); H=np.where(u,H+z3,H); IP=np.where(u,1,IP)
    det=oku(met,'Displacement',N,False); H2=H+.02*(det-det.mean()); G=H2*w*.62; G=blurw(G,1.0); gx=(np.roll(G,-1,1)-np.roll(G,1,1))/2; gy=(np.roll(G,-1,0)-np.roll(G,1,0))/2; n=np.dstack([-gx,gy,np.ones_like(G)]); n/=np.linalg.norm(n,axis=2,keepdims=True)   # +Y yukarı
    ao=np.clip(1-1.9*np.maximum(0,blurw(H,w*.10)-H)-1.3*np.maximum(0,blurw(H,w*.28)-H),.12,1); 
    base=oku(met,'Color',N); base=base*.75+base.mean()*.25; base=base*np.array(renk[::-1],np.float32); kir=np.clip(blurw(H,w*.12)-H,0,1); kenar=np.clip(KN*1.1-.25,0,1)*(.4+.6*oku(met,'Roughness',N,False))
    col=base*T[...,None]*(.35+.65*ao[...,None]); col=col*(1-.5*np.clip(kir*5,0,1)[...,None])+np.array([.03,.045,.06])*(.5*np.clip(kir*5,0,1)[...,None]); col=col+(np.array([.86,.88,.9])*np.array(renk[::-1])**.5-col)*(kenar*.55)[...,None]
    ipr=np.array(ip[::-1],np.float32)*(.65+.55*ao)[...,None]*(.8+.4*rs.rand(N,N)[...,None]); col=np.where(IP[...,None]>0,ipr,col)
    metal=np.where(IP>0,0,np.clip(1-.75*np.clip(kir*5,0,1),0,1)); ro=oku(met,'Roughness',N,False); ro=np.clip(.30+.45*ro-.18*kenar+.35*np.clip(kir*5,0,1),.18,1); ro=np.where(IP>0,.9,ro)
    P='/tmp/mh/dok/'+ad; cv2.imwrite(P+'_r.png',(np.clip(col,0,1)*255).astype(np.uint8)); cv2.imwrite(P+'_n.png',((n[...,::-1]*.5+.5)*255).astype(np.uint8)); cv2.imwrite(P+'_m.png',(np.dstack([metal,ro,ao])*255).astype(np.uint8)); cv2.imwrite(P+'_h.png',(np.clip(H/H.max(),0,1)*255).astype(np.uint8))
import os; os.makedirs('/tmp/mh/dok',exist_ok=True)
if __name__=='__main__':
    pul('pul_celik'); pul('pul_tunc','Metal017',(.05,.06,.12),(1.25,.86,.52)); pul('pul_deri','Leather033C',(.75,.62,.4),(.9,.8,.7),SX=6,SY=4)
    s=np.hstack([cv2.resize(cv2.imread(f'/tmp/mh/dok/{a}_{k}.png'),(420,420)) for a in('pul_celik','pul_tunc') for k in 'rn']); cv2.imwrite('/tmp/mh/th/pul.jpg',s)
