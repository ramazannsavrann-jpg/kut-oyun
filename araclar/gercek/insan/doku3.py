# kam: kuş tüyü, işlemeli şerit, davul yüzü, tunç ayna
import sys; sys.path.insert(0,'/tmp/mh/is'); from doku2 import *
def tuy(ad,dip,uc,serit=True,n=512):
    # tek tüy: u eninde, v boyunda (v=0 dip). Orta damar ve eğik teller, uçta açık renk bant
    yy,xx=np.mgrid[0:n,0:n].astype(np.float32); v=1-yy/n; u=xx/n*2-1; a=np.abs(u); q=np.random.RandomState(3); tel=np.sin((v*60-a*26+perl(n,30)[...,0]*3)*2*np.pi/1.0)*.5+.5; H=.35*(1-a)+.10*tel+np.exp(-(a/.05)**2)*.5; g=np.clip((v-.55)/.2,0,1)[...,None]; c=np.array(dip[::-1],np.float32)*(1-g)+np.array(uc[::-1],np.float32)*g
    if serit: b=np.clip(1-np.abs(v-.86)/.07,0,1)[...,None]; c=c*(1-b)+np.array(dip[::-1],np.float32)*.7*b
    c=c*(.65+.5*tel[...,None])*(.75+.35*(1-a[...,None])); c=np.where((a<.05)[...,None],np.array([.25,.32,.38],np.float32),c); yaz(ad,c,H,np.zeros((n,n),np.float32),np.full((n,n),.75,np.float32),np.ones((n,n),np.float32),8)
def isleme(ad,zem=(.045,.17,.18),ip=(.80,.62,.30),ip2=(.62,.10,.06),N=512):
    # döşenebilir işleme: koçboynuzu sarmalı ve zikzak kenar
    yy,xx=np.mgrid[0:N,0:N].astype(np.float32); x=xx/N; y=yy/N; H=np.zeros((N,N),np.float32); C=np.zeros((N,N,3),np.float32)+np.array(zem[::-1],np.float32); k=oku('Fabric045','Color',N); k=k/k.mean(); C*=k
    M=np.zeros((N,N),np.float32)
    def ciz(m,c):
        nonlocal C,H; m=np.clip(m,0,1)[...,None]; C=C*(1-m)+np.array(c[::-1],np.float32)*(.75+.35*np.sin((xx+yy)*2*np.pi/5)[...,None]*.6)*m; H=np.maximum(H,m[...,0])
    kes=lambda d,g:np.clip((g-d)/.006+.5,0,1)
    for y0 in(.05,.95): ciz(kes(np.abs(y-y0),.012),ip); 
    for y0,s in((.13,1),(.87,-1)): t=np.abs(((x*8)%1)-.5)*2; ciz(kes(np.abs(y-y0-s*(t-.5)*.07)*.75,.010),ip2)
    for cx in(.25,.75):
        for s in(-1,1):
            px=(x-cx)*s; ox,oy=.105,.0; dx=px-ox; dy=y-.52; r=np.hypot(dx,dy); a=np.arctan2(dy,dx); 
            for w in range(3): rr=.012+.0145*((a+np.pi)/(2*np.pi)+w)*1.6; m=kes(np.abs(r-rr),.0085)*(r<.085); ciz(m,ip)
        ciz(kes(np.hypot((x-cx)*1.2,(y-.52)*.55),.030),ip2); ciz(kes(np.abs(np.hypot((x-cx)*1.2,(y-.52)*.55)-.045),.007),ip)
    ao=np.clip(1-.8*np.maximum(0,blurw(H,6)-H),.4,1); yaz(ad,C*ao[...,None],H*.6+.1*oku('Fabric045','Displacement',N,False),np.zeros((N,N),np.float32),np.full((N,N),.85,np.float32),ao,7)
def davul(ad,N=1024):
    yy,xx=np.mgrid[0:N,0:N].astype(np.float32); x=(xx-N/2)/(N/2); y=(yy-N/2)/(N/2); r=np.hypot(x,y); a=np.arctan2(y,x); de=oku('Leather033C','Color',N); g=de.mean(2,keepdims=True); C=np.array([.42,.60,.74],np.float32)*(.72+.5*g/g.mean()*.6)*(1-.35*np.clip(r-.4,0,1))[...,None]*(.85+.3*perl(N,14)); 
    def ciz(d,w,c=(.40,.07,.04)):
        nonlocal C; m=np.clip((w-d)*N/4+.5,0,1)*(.75+.35*perl(N,90)[...,0]); m=np.clip(m,0,1)[...,None]*.92; C=C*(1-m)+np.array(c[::-1],np.float32)*m
    def cz(p,q,w,c=(.40,.07,.04)): p=np.array(p);q=np.array(q); d=q-p; t=np.clip(((x-p[0])*d[0]+(y-p[1])*d[1])/(d@d),0,1); ciz(np.hypot(x-p[0]-t*d[0],y-p[1]-t*d[1]),w,c)
    ciz(np.abs(r-.88),.012); t=np.abs(((a/(2*np.pi)*36)%1)-.5)*2; ciz(np.abs(r-.80-.035*(t-.5)),.012); ciz(np.abs(r-.72),.010)
    cz((-.70,.0),(.70,.0),.012); cz((0,-.70),(0,.70),.012)                 # dört yön
    ciz(np.abs(np.hypot(x+.33,y+.34)-.11),.014); [cz((-.33+.14*np.cos(k*np.pi/4),-.34+.14*np.sin(k*np.pi/4)),(-.33+.20*np.cos(k*np.pi/4),-.34+.20*np.sin(k*np.pi/4)),.011) for k in range(8)]   # güneş
    m=(np.hypot(x-.35,y+.36)<.13)&(np.hypot(x-.41,y+.38)>.115); C[m]=np.array([.05,.08,.42])*1.0        # ay
    # geyik
    k=(.24,.05,.03); cz((.17,.33),(.47,.31),.035,k); [cz((q,.33),(q+.01,.52),.013,k) for q in(.19,.26,.39,.46)]; cz((.47,.31),(.54,.19),.018,k); cz((.54,.19),(.61,.21),.017,k); [cz((.53,.17),(.53+dx,.17-dy),.009,k) for dx,dy in((-.08,.13),(.04,.14))]; cz((.49,.10),(.45,.02),.008,k); cz((.55,.08),(.61,.05),.008,k)
    # atlı
    cz((-.52,.36),(-.24,.36),.034,k); [cz((q,.36),(q-.02,.54),.012,k) for q in(-.50,-.44,-.30,-.25)]; cz((-.24,.35),(-.15,.23),.020,k); cz((-.15,.23),(-.09,.27),.015,k); cz((-.38,.34),(-.38,.20),.020,k); ciz(np.hypot(x+.38,y-.15),.032,k); cz((-.38,.24),(-.22,.20),.011,k)
    H=.06*oku('Leather033C','Displacement',N,False); yaz(ad,C,H,np.zeros((N,N),np.float32),np.full((N,N),.72,np.float32),np.ones((N,N),np.float32),10)
if __name__=='__main__':
    tuy('tuy_koyu',(.055,.045,.045),(.72,.68,.60)); isleme('isleme_kam'); davul('davul'); cv2.imwrite('/tmp/mh/th/dk3.jpg',np.hstack([cv2.resize(cv2.imread(f'/tmp/mh/dok/{a}_r.png'),(460,460)) for a in('tuy_koyu','isleme_kam','davul')]))
