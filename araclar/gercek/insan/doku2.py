# kolluk/baldırlık şerit dokusu, kalkan yüzü, sarma deri
import sys; sys.path.insert(0,'/tmp/mh/is'); from pul import *
def yaz(ad,col,H,metal,ro,ao,guc):
    G=blurw(H*guc,1.0); gx=(np.roll(G,-1,1)-np.roll(G,1,1))/2; gy=(np.roll(G,-1,0)-np.roll(G,1,0))/2; n=np.dstack([-gx,gy,np.ones_like(G)]); n/=np.linalg.norm(n,axis=2,keepdims=True); P='/tmp/mh/dok/'+ad
    cv2.imwrite(P+'_r.png',(np.clip(col,0,1)*255).astype(np.uint8)); cv2.imwrite(P+'_n.png',((n[...,::-1]*.5+.5)*255).astype(np.uint8)); cv2.imwrite(P+'_m.png',(np.dstack([metal,ro,ao])*255).astype(np.uint8))
def serit(ad,met='Metal024',alt='Leather033C',S=8,N=1024,ren=(1,1,1)):
    yy,xx=np.mgrid[0:N,0:N].astype(np.float32); w=N/S; dx=(xx%w)-w/2; hw=w*.36; e=np.abs(dx)-hw; v=yy/N; m=(e<0)&(v>.05)&(v<.95); k=np.clip(-e/(w*.07),0,1); H=np.where(m,.5*np.sin(k*np.pi/2)+.25*(1-(dx/hw)**2)+.12*np.exp(-(dx/(w*.06))**2),0).astype(np.float32); kay=np.zeros_like(H,bool)
    for y0 in (.13,.5,.87):   # kayışlar
        d=np.abs(v-y0)/.055; u=d<1; H=np.where(u,H*.35+.55+.18*np.sqrt(np.maximum(0,1-d**2)),H); kay|=u; r=np.hypot(dx,(v-y0)*N); p=r<w*.12; H=np.where(p,H+.35*np.sqrt(np.maximum(0,1-(r/(w*.12))**2)),H); kay&=~p
    ao=np.clip(1-1.5*np.maximum(0,blurw(H,w*.06)-H)-.9*np.maximum(0,blurw(H,w*.18)-H),.15,1); de=oku(alt,'Color',N)*np.array([.42,.52,.68],np.float32)*.8; me=oku(met,'Color',N)*np.array(ren[::-1],np.float32); pr=np.zeros_like(kay)
    for y0 in(.13,.5,.87): pr|=np.hypot(dx,(v-y0)*N)<w*.12
    mt=(m&~kay)|pr; col=np.where(mt[...,None],me*(.55+.5*k[...,None]),de*(1.25 if True else 1)); col=np.where(pr[...,None],np.array([.30,.55,.78]),col); ke=(m&(k<.5)&~kay)[...,None]; col=np.where(ke,col*.6+.32,col); col*=(.3+.7*ao)[...,None]; ro=np.where(mt,.32+.35*oku(met,'Roughness',N,False),.78); yaz(ad,col,H,mt.astype(np.float32),ro,ao,w*.5)
def kalkan(ad,zem=(.40,.045,.035),cz=(.83,.62,.30),N=1024,tahta=False):
    # yuvarlak kalkan yüzü: deri zemin, tunç kakma güneş ve sarmal, perçin halkası
    yy,xx=np.mgrid[0:N,0:N].astype(np.float32); x=(xx-N/2)/(N/2); y=(yy-N/2)/(N/2); r=np.hypot(x,y); a=np.arctan2(y,x); H=np.zeros((N,N),np.float32); M=np.zeros((N,N),bool)
    def ek(d,g,h=.5):  # d<g : kabartma
        nonlocal H,M; k=np.clip((g-d)/(g*.45),0,1); m=d<g; H=np.where(m,np.maximum(H,h*np.sin(k*np.pi/2)),H); M|=m
    for R,g in((.955,.045),(.70,.014),(.40,.016)): ek(np.abs(r-R),g)
    sk=8; b=(a/(2*np.pi)*sk)%1-.5            # ışınlar: .43-.68 arası kıvrık alev
    kiv=b+.22*np.sin((r-.43)/.25*np.pi); gen=.17*(1-np.clip((r-.43)/.245,0,1))**.8+.004; ek(np.where((r>.42)&(r<.69),np.abs(kiv)/ (gen+1e-3)*.02,9),.02)
    b2=((a+.2)/(2*np.pi)*16)%1-.5; xx2=b2*2*np.pi/16*r; yy2=r-.825; q=np.hypot(xx2,yy2); s=np.arctan2(yy2,xx2); ek(np.abs(q-.062),.0125); ek(np.abs(((q/.062)-(s/(2*np.pi)%1))),.13,.35) if False else ek(q,.022)
    P=np.zeros((N,N),bool)
    for n,R in((24,.955),(8,.40)):
        t=(a/(2*np.pi)*n)%1-.5; d=np.hypot(t*2*np.pi/n*r,r-R); m=d<.022; H=np.where(m,.55+.35*np.sqrt(np.maximum(0,1-(d/.022)**2)),H); P|=m
    M|=P; de=oku('Leather033C','Color',N); g=de.mean(2,keepdims=True); de=g/g.mean()*np.array(zem[::-1],np.float32)*(.8+.4*perl(N)); me=oku('Metal048C','Color',N)*np.array([.75,.86,1],np.float32); H2=H+.05*oku('Leather033C','Displacement',N,False)*~M
    ao=np.clip(1-1.6*np.maximum(0,cv2.GaussianBlur(H,(0,0),9)-H)-1.0*np.maximum(0,cv2.GaussianBlur(H,(0,0),26)-H),.2,1); col=np.where(M[...,None],me*(.6+.55*H[...,None]),de)*(.3+.7*ao[...,None]); yipr=np.clip(perl(N,40)[...,0]*1.7-1.05,0,1)*(~M); yipr3=yipr[...,None]; col=col*(1-yipr3*.55)+np.array([.16,.22,.3])*yipr3*.55
    yaz(ad,col,H2,M.astype(np.float32),np.where(M,.34+.25*oku('Metal048C','Roughness',N,False),.62+.2*yipr),ao,14)
def perl(N,s=9): a=np.random.RandomState(7).rand(s,s).astype(np.float32); return cv2.resize(a,(N,N),interpolation=cv2.INTER_CUBIC)[...,None]
if __name__=='__main__':
    serit('serit'); kalkan('kalkan'); cv2.imwrite('/tmp/mh/th/dk2.jpg',np.hstack([cv2.resize(cv2.imread(f'/tmp/mh/dok/{a}_{k}.png'),(460,460)) for a in('serit','kalkan') for k in 'rn']))
