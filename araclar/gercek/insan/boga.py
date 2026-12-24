import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(61)
lr=lambda ad,k:[(ad.replace('#',x),k) for x in 'lr']
I=Insan([(M+'african-male-young',.6),(M+'caucasian-male-young',.4),(M+'universal-male-young-maxmuscle-averageweight',1),(M+'universal-male-young-maxmuscle-maxweight',.25),('torso/torso-vshape-incr',1),('torso/torso-scale-horiz-incr',1),('torso/torso-muscle-pectoral-incr',1),('torso/torso-muscle-dorsi-incr',1),('neck/neck-scale-horiz-incr',1),('neck/neck-trans-forward',.6),('neck/neck-scale-vert-decr',.6)]+lr('armslegs/#-upperarm-fat-incr',.5)+lr('armslegs/#-lowerarm-fat-incr',.7)+lr('armslegs/#-hand-scale-incr',1)+lr('armslegs/#-upperarm-scale-vert-incr',.5))
[yumruk(I,q) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=glob.glob(R+'x/sys/skins/middleage_african_male/*diffuse*.png')[0]; bed=I.beden(deri('ten',S,(.30,.135,.085),(.045,.020,.016),.22,.42)); B=Bas(I,bed); Z=Zirh(I,[bed]); k=lambda n,j=0:I.kem(n)[j]; bz=k('neck01').z; kz=k('upperleg01.L').z+.07; dzz=k('lowerleg01.L').z; ow=abs(k('upperarm01.L').x); oz=k('upperarm01.L').z; print('TEPE',B.tepe,'goz',B.goz,'boyun',bz,'kalca',kz,'diz',dzz,'omuz',ow,oz)
kara=acg('kara','Metal021',(.50,.53,.60),1.5); pas=acg('pas','Metal024',(.62,.55,.50),1.5); tunc=acg('tunc','Metal048C',(.58,.36,.18),2); deri_=acg('deri','Leather033A',(.38,.26,.22),2); pul=dok('pulc','pul_celik',(.62,.62,.70)); serit=dok('seritm','serit'); bez=acg('bez','Fabric045',(.30,.030,.025),3,rough=.97); boynuz=mal_yap('boynuz',renk=(.38,.31,.22),rough=.42); uc=mal_yap('boynuzuc',renk=(.045,.036,.032),rough=.35); siyah=mal_yap('siyah',renk=(.008,.007,.007),rough=.7); kor=mal_yap('asakor',renk=(1,.12,.04),rough=.2); kurk=kurk_doku('kurk_boga',(.040,.020,.014),(.26,.115,.065),tohum=41,kok=.75); yele=kurk_doku('yele_boga',(.020,.014,.012),(.115,.060,.040),tohum=42,kok=.75)
G=Govde(Z,zt=bz-.005,zb=max(.35,kz-.45),enk=lambda z:.30 if z>bz-.2 else .33,yum=(1.8,2.2)); KW={'Hips':.55,'Spine':.45}; Yn=Matrix(((1,0,0),(0,0,-1),(0,1,0))); gov=lambda n:not('Arm' in n or 'Hand' in n or 'Head' in n); et=lambda p:G.etekW(p,kz-.03,.32,.85); yk=lambda p,q=0,i=0:Z.yakin(p,8,gov)
# göğüs zırhı: iki dövme levha, ortada dikiş, tunç kenar
def levha(a0,a1,z0,z1,K,mal,ek,n,ad='levha'):
    T=[a0+(a1-a0)*i/n for i in range(n+1)]; Zs=list(np.linspace(z0,z1,K)); pr=[(Zs[0],-.012)]+[(z,0) for z in Zs]+[(Zs[-1],-.012)]; r=[[G.p(z,t,ek+e+.012*math.exp(-(math.sin((t-(a0+a1)/2))/.10)**2)) for t in T] for z,e in pr]; return Z.ag(ad,r,mal,lambda q,i:(i/n*1.6,min(1,max(0,(q-1)/(K-1)))*1.3),yk,False),T
for c,w in((0,1.12),(pi,1.18)):
    _,T=levha(c-w,c+w,oz+.035,kz+.17,7,kara,.022,20); Z.ag('levhaust',[[G.p(z,c+(t-c)*(.78+.22*j/2),.022) for t in T] for j,z in enumerate((oz+.095,oz+.062,oz+.030))],kara,lambda q,i:(i/20*1.6,q*.15),yk,False)
    for z,f in((oz+.095,.78),(kz+.175,1)): Z.ag('kenar',[[G.p(z+a,c+(t-c)*f,.024+e) for t in T] for a,e in((.012,-.01),(.010,.007),(-.010,.007),(-.012,-.01))],tunc,lambda q,i:(i/20*3,q*.1),yk,False)
    percin(I,'percin',[(G.p(z,c+(t-c)*.93,.030),(math.sin(t),-math.cos(t),0)) for z in(oz+.02,kz+.215) for t in T[1::3]],.0095,tunc,yk)
G.pul(pul,ust=kz+.185,h=.062,sat=3,kesik=9,ek=.004,pl=20); G.etek(pul,ust=kz-.015,h=.085,sat=4,bas=.30,son=2.85,acil=.018,pl=9)
G.kusak(kz+.012,.100,deri_,ek=.032,kal=.012,uv=(9,.8)); [G.kusak(kz+.012+a,.014,pas,ek=.038,kal=.012,uv=(6,.1)) for a in(-.046,.046)]
# toka: demir boğa başı madalyon
q=G.p(kz+.012,0,.046); torna(I,'toka',[(1.0,-.004),(1.0,.010),(.88,.020),(.80,.013),(0,.013)],q,.078,.078,kara,KW,22,uv=(3,1),yon=Yn); kutu(I,'tokabas',q+V((0,-.014,-.006)),(1,0,0),(0,0,1),(0,-1,0),(.022,.034,.016),tunc,KW,.45); [tel(I,'tokaboynuz',[q+V((s*.016,-.020,.022)),q+V((s*.040,-.024,.026)),q+V((s*.056,-.022,.044)),q+V((s*.054,-.020,.060))],[.0095,.0080,.0055,.0012],tunc,KW,6,uv=(.2,.4)) for s in(-1,1)]
n=6; T=[-.27+.54*i/n for i in range(n+1)]; Zs=[kz-.03,kz-.15,kz-.28,kz-.41,kz-.52]
for a in(0,pi):
    r=[[G.p(max(z,G.zb),a+t*(1-.06*j),.030+.014*j)+V((0,0,min(0,z-G.zb)+(random.uniform(0,.06) if j==4 else 0))) for t in T] for j,z in enumerate(Zs)]; cift(Z.ag('onluk',r,bez,lambda q,i:(i/n*.6,q*.4),lambda p,q,i:et(p),False))
# göğüste çapraz zincir ve halka
o=G.p(oz-.10,0,.052); tel(I,'halka',[o+V((math.cos(2*pi*u/18)*.046,-.004,math.sin(2*pi*u/18)*.046)) for u in range(18)],.0105,tunc,yk(o),7,uv=(.3,3),kapali=True)
for s in(-1,1):
    for z1,t1 in((oz+.075,.80),(kz+.10,1.35)): pts=[G.p(oz-.10+(z1-oz+.10)*f,s*(.17+(t1-.17)*f),.050) for f in np.linspace(0,1,9)]; zincir(I,'zincir',pts,pas,yk,b=.024,kal=.0068)
# omuzluk, kolluk
for x,s in(('L','Left'),('R','Right')):
    om,di,bi=k('upperarm01.'+x),k('lowerarm01.'+x),k('wrist.'+x); sg=1 if x=='L' else -1; U=Uzuv(Z,om,di,(sg*.7,0,.7),enk=.17,s0=-.36); wo=lambda t,s=s:(lambda u:{s+'UpperArm':u,s+'Shoulder':1-u})(max(0,min(1,(t+.30)/.42)))
    for kk,(a0,a1,ek,ac) in enumerate(((.26,.62,.026,1.7),(-.02,.38,.044,1.95),(-.38,.14,.062,2.1))):
        n=18; T=[-ac+2*ac*i/n for i in range(n+1)]; pr=[(0,-.004),(0,0),(.25,.022),(.6,.032),(.92,.024),(1.0,.016),(1.0,.004)]; Z.ag('omuz',[[U.p(a0+(a1-a0)*f,t*(.90+.10*f),ek+e) for t in T] for f,e in pr],kara,lambda q,i,pr=pr:(i/n*2,pr[q][0]),lambda p,q,i,a0=a0,a1=a1:wo(a0+(a1-a0)*pr[q][0]),False); U.bant(pas if kk<2 else tunc,a1-.02,.034,wo,T=T,ek=ek+.016,kal=.009)
    for t,b,a in((0,.15,-.14),(.75,.10,-.10),(-.75,.10,-.10),(0,.10,.26)): p=U.p(a,t,.086 if a<0 else .066); d=(U.x*math.cos(t)+U.y*math.sin(t)-U.d*.25).normalized(); tel(I,'diken',[p-d*.012,p+d*b*.12,p+d*b*.55,p+d*b],[.034,.027,.015,.0015],pas,wo(a),8,uv=(1,1)); tel(I,'dikendip',[p-d*.010,p+d*.010],.040,tunc,wo(a),10,uv=(1,.2))
    F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.12,s0=-.05,s1=1.1); wk=lambda t,s=s:{s+'LowerArm':1}; F.boru(kara,.18,1.0,wk,ek=.016,agiz=.016,uv=(2,1.4)); [F.bant(tunc,c,.045,wk,ek=.024,kal=.008) for c in(.20,.98)]; F.bant(pas,.59,.10,wk,ek=.020,kal=.010)
    for c in(.36,.59,.82): p=F.p(c,0,.030); d=F.x; tel(I,'diken',[p-d*.008,p+d*.012,p+d*.045,p+d*.082],[.020,.016,.009,.0012],pas,wk(0),7,uv=(1,.6))
    U.bant(deri_,.80,.10,lambda t,s=s:{s+'UpperArm':1},ek=.006,kal=.008)
    # demir toynak ve baldır kürkü
    ab,tb,te=k('foot.'+x),k('toe1-1.'+x),k('toe1-2.'+x,1); ab=V((ab.x,ab.y,ab.z)); fw=V((tb.x-ab.x,tb.y-ab.y,0)).normalized(); yn=fw.cross(V((0,0,1))); o_=V((ab.x,ab.y,0))+fw*.055; FW={s+'Foot':1}
    for e in(-1,1): c=o_+yn*e*.036; tel(I,'toynak',[c+V((0,0,.155))-fw*.040,c+V((0,0,.105))-fw*.012,c+V((0,0,.050))+fw*.022+yn*e*.006,c+V((0,0,.004))+fw*.045+yn*e*.010],[(.040,.056),(.044,.066),(.050,.082),(.056,.094)],kara,FW,10,uv=(1.5,1),bas=tuple(yn)); tel(I,'toynakkenar',[c+V((0,0,.026))+fw*.034+yn*e*.008,c+V((0,0,.002))+fw*.046+yn*e*.010],[(.056,.092),(.061,.101)],pas,FW,10,uv=(3,.3),bas=tuple(yn))
buda(bed,lambda c:c.z<.115)
ts=Tutam()
for x,s in(('L','Left'),('R','Right')):
    dz,ab=k('lowerleg01.'+x),k('foot.'+x); ka=k('upperleg01.'+x)
    for r in range(15):
        f=r/14; c=ka.lerp(dz,.62+.76*f) if f<.5 else dz.lerp(ab,(f-.5)*2*1.02); nn_=13
        for i in range(nn_):
            t=2*pi*(i+.5*(r%2))/nn_; d=V((math.sin(t),-math.cos(t),0)); h=Z.bvh.ray_cast(c,d,.2)
            if not h[0]: continue
            ts.ek(h[0]+h[1]*.003,V((0,0,-1))+h[1]*.24+V((random.uniform(-.15,.15),random.uniform(-.15,.15),0)),(.085+.055*f)*random.uniform(.8,1.25)*(1 if f<.72 else .55),.054,Z.yakin(h[0],4),asagi=.3,kat=2,dis=h[1])
ts.bitir(I,'kurk',kurk,Z,.8)
# boğa miğferi
hc=B.c+V((0,-.004,.004)); rx,ry=B.rx,B.ry; H=B.W; prof=[(1.20,-.135),(1.24,-.100),(1.22,-.045),(1.24,.0),(1.20,.045),(1.06,.090),(.80,.122),(.45,.142),(0,.150)]; torna(I,'migfer',prof,hc,rx,ry,kara,H,28,uv=(3,2)); torna(I,'migferalt',[(1.20,-.140),(1.28,-.138),(1.30,-.122),(1.24,-.112)],hc,rx,ry,tunc,H,28,uv=(6,.4))
Yb=hc.y-ry; bur=[V((0,Yb+.050,hc.z+.050)),V((0,Yb-.012,hc.z+.022)),V((0,Yb-.066,hc.z-.022)),V((0,Yb-.112,hc.z-.064)),V((0,Yb-.132,hc.z-.084)),V((0,Yb-.140,hc.z-.094))]; tel(I,'burun',bur,[(.088,.072),(.080,.070),(.062,.058),(.058,.052),(.064,.054),(.050,.040)],kara,H,14,uv=(2.4,2),bas=(1,0,0))
tel(I,'burunsirt',[p+V((0,-.030-.006*i,.062-.006*i)) for i,p in enumerate(bur[:5])],[(.016,.007),(.015,.007),(.013,.006),(.013,.006),(.010,.005)],tunc,H,6,uv=(.4,2),bas=(1,0,0)); torna(I,'alin',[(1,-.004),(1,.010),(.82,.016),(.74,.010),(.30,.010),(.22,.018),(0,.020)],V((0,Yb-.036,hc.z+.098)),.036,.036,tunc,H,16,yon=Matrix(((1,0,0),(0,-.45,-.89),(0,.89,-.45))))
for s in(-1,1):
    e=V((s*.052,Yb-.030,hc.z+.036)); 
    tel(I,'gozyuva',[e+V((s*.034,.030,.014)),e+V((s*.018,.002,.000)),e+V((-s*.010,-.022,-.012))],[(.010,.010),(.016,.014),(.007,.007)],siyah,H,8,uv=(.2,.2)); torna(I,'Kor',[(0,-.012),(.9,-.006),(1,0),(.9,.006),(0,.012)],e+V((s*.024,-.007,.000)),.0130,.0130,kor,H,8)
    tel(I,'kas',[e+V((s*.052,.040,.040)),e+V((s*.034,.000,.030)),e+V((s*.004,-.030,.012)),e+V((-s*.022,-.044,-.004))],[(.010,.010),(.015,.013),(.014,.012),(.007,.007)],pas,H,7,uv=(.4,1.2))
    c=V((s*.026,Yb-.138,hc.z-.082)); tel(I,'burundelik',[c+V((math.cos(2*pi*u/10)*.017*1.1,-.006-math.sin(2*pi*u/10)*.004,math.sin(2*pi*u/10)*.014)) for u in range(10)],.0055,tunc,H,5,uv=(.2,1),kapali=True); torna(I,'burunic',[(0,.004),(1,0),(0,-.004)],c+V((0,-.004,0)),.016,.012,siyah,H,8,yon=Yn)
    a0=hc+V((s*rx*1.05,.004,.072)); N=[a0+V((s*x_,y_,z_)) for x_,y_,z_ in((-.02,0,-.004),(.050,.006,.004),(.120,.012,.016),(.190,.010,.046),(.244,-.006,.094),(.272,-.034,.156),(.272,-.070,.218),(.246,-.106,.272))]
    P_=[]; 
    for j in range(22): f=j/21*(len(N)-1); i=min(len(N)-2,int(f)); u=f-i; p0,p1,p2,p3=N[max(0,i-1)],N[i],N[i+1],N[min(len(N)-1,i+2)]; P_.append(.5*((2*p1)+(p2-p0)*u+(2*p0-5*p1+4*p2-p3)*u*u+(3*p1-p0-3*p2+p3)*u**3))
    rr=[.050*(1-.42*(j/21))*(1+.05*(j%2))*(1 if j<14 else max(.03,1-((j-13)/8)**1.6)) for j in range(22)]; tel(I,'boynuz',P_[:15],rr[:15],boynuz,H,10,uv=(1,3)); tel(I,'boynuzuc',P_[14:],rr[14:],uc,H,10,uv=(1,1)); [tel(I,'boynuzhalka',P_[j:j+2],[r_+.007 for r_ in rr[j:j+2]],tunc,H,12,uv=(1,.3)) for j in(1,5,13)]
q=V((0,Yb-.146,hc.z-.112)); tel(I,'burunhalka',[q+V((math.cos(2*pi*u/16)*.034,-.002-.010*math.sin(2*pi*u/16)*0,math.sin(2*pi*u/16)*.034-.010)) for u in range(16)],.0068,tunc,H,7,uv=(.3,2),kapali=True)
# yele: miğferin arkasından sırta
yl=Tutam()
for r in range(13):
    for i in range(7):
        x_=(-3+i)*.021; z=hc.z+.10-r*.052; h=Z.bvh.ray_cast(V((x_,.6,min(z,bz+.02))),V((0,-1,0)),.9); p=hc+V((x_,ry*1.16,.10-r*.030)) if r<5 else (h[0] if h[0] else None)
        if p is None: continue
        w=H if r<5 else Z.yakin(p,5,gov); yl.ek(p,V((x_*3+random.uniform(-.2,.2),.62 if r<6 else .42,-.85)),random.uniform(.17,.26),.046,w,asagi=.6,kat=3,dis=(0,1,.2))
cift(yl.bitir(I,'yele',yele))
A=tpoz(I,3.1); print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'ham' not in sys.argv: bitir(I,'boga',('beden',),{'beden':3600,'zincir':99},['kurk','yele'],{'beden':1.1},ozel=('Kor',))
sahne()
for l in bpy.data.objects:
    if l.type=='LIGHT': l.location*=1.6; l.data.energy*=2.6; l.data.size*=1.6
poz(A,{'LeftUpperArm':(0,52,0),'RightUpperArm':(0,-52,0),'Chest':(8,0,0),'Head':(-4,0,0)}); poz(A,{'LeftLowerArm':(-45,0,-10),'RightLowerArm':(-45,0,0),'LeftUpperLeg':(-18,0,0),'RightUpperLeg':(10,0,0),'LeftLowerLeg':(18,0,0),'RightLowerLeg':(10,0,0)})
cek('/tmp/mh/th/b3a.png',.45,7.6,1.45); cek('/tmp/mh/th/b3b.png',2.6,7.6,1.45); cek('/tmp/mh/th/b3c.png',.35,3.2,2.45)
