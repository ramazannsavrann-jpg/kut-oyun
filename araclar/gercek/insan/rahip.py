import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
# Ay Rahibi: Kam kostümü. Yüzü ay maskeli, omuzunda hilal levhalar
temiz(); M='macrodetails/'; random.seed(71)
PAL={'':'duman','duman':'duman'}.get(RENK,RENK)
RB,IS,KM,GM,CV={'duman':((.95,1.22,1.72),(.55,.60,.85),(.16,.15,.19),(.80,.82,.88),(.40,.42,.50)),'turkuaz':((.34,1.75,2.25),(1,1,1),(.02,.17,.19),(.86,.66,.36),(.86,.66,.36)),'fildisi':((3.6,4.4,5.6),(1.5,1.1,.7),(.52,.44,.30),(.90,.66,.34),(.90,.66,.34))}[PAL]
I=Insan([(M+'caucasian-male-young',1),(M+'universal-male-young-averagemuscle-averageweight',1),(M+'height/male-young-averagemuscle-averageweight-maxheight',.25),(M+'proportions/male-young-averagemuscle-averageweight-idealproportions',.8)])
[yumruk(I,q) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
rob=I.giy('donitz_monk_robe'); kap=I.giy('donitz_monk_robe_hood')
for o in(rob,kap):
    for n in o.data.materials[0].node_tree.nodes:
        if n.type=='MIX': n.inputs[7].default_value=(*RB,1)
ciz=I.giy('rehmanpolanski_viking_boots'); buda(ciz,lambda c:c.z>.20); S=glob.glob(R+'x/sys/skins/middleage_asian_male/*diffuse*.png')[0]; bed=I.beden(mal_yap('ten',S,rough=.6,renk=(.10,.09,.10))); B=Bas(I,bed); Z=Zirh(I,[rob,bed]); Zk=Zirh(I,[rob,kap,bed]); k=lambda n,j=0:I.kem(n)[j]
O=k('neck01').z/1.457; print('ORAN',O,'kalca',k('upperleg01.L').z); G=Govde(Z,zt=1.46*O,zb=.12,enk=lambda z:.22 if z>1.28*O else .28 if z>.95*O else .42,yum=(1.2,1.4)); isl=dok('isl','isleme_kam',IS); gum=acg('gum','Metal048C' if PAL!='duman' else 'Metal054A',GM,2); koyu=acg('koyu','Metal021',CV,1.5); kum=acg('kum','Fabric045',KM,3,rough=.95); deri_=acg('deri','Leather033A',(.40,.33,.34),2); siyah=mal_yap('siyah',renk=(.006,.006,.009),rough=.8); et=lambda p:G.etekW(p,.90*O,.85,.62); KW={'Hips':.55,'Spine':.45}; Yn=Matrix(((1,0,0),(0,0,-1),(0,1,0))); gW=lambda p,q=0,i=0:Z.yakin(p,8,lambda n:n in('Chest','Spine','Neck','Hips','LeftShoulder','RightShoulder'))
def halka(z0,z1,mal,ek,uv,n=40): T=[2*pi*i/n for i in range(n)]; Z.ag('serit',[[G.p(z,t,e) for t in T] for z,e in((z0,ek-.006),(z0,ek),(z1,ek),(z1,ek-.006))],mal,lambda q,i:(i/n*uv,[1,.97,.03,0][q]),lambda p,q,i:Z.yakin(p,5),True)
zu=max(min(v.co.z for v in rob.data.vertices)+.012,.13); halka(zu+.14,zu,isl,.007,5)
# boyundan inen işlemeli iki uçlu atkı
for s in(-1,1):
    Zs=[O*q for q in(1.385,1.30,1.20,1.08,.98,.84,.70,.57,.46)]; r=[]
    for j,z in enumerate(Zs): t0=s*(.34-.012*j); g=.155+.006*j; r.append([G.p(z,t0+d,.018+.0045*j+(.012 if .9*O<z<1.10*O else 0)) for d in(-g,0,g)])
    cift(Z.ag('atki',r,isl,lambda q,i:(q*.42,.12+i*.38),lambda p,q,i:(et(p) if p.z<.93*O else gW(p)),False)); kj=r[-1]; torna(I,'atkiuc',[(0,.0),(1,0),(1.1,-.010),(.5,-.034),(0,-.044)],kj[1],.016,.016,gum,et(kj[1]),8)
# kemer: gümüş halkalar, ortada hilal; kuşak
G.kusak(1.03*O,.095,kum,ek=.026,kal=.008,uv=(6,.7),ad='kusak'); G.kusak(1.03*O,.030,deri_,ek=.036,kal=.006,uv=(8,.4))
def hilal(ad,o,yon,R_,r_,kal,mal,W,ac=2.35,n=22,ic=.62):
    # hilal levha: uçları sivri, ortası kalın; yon sütunları x,y,normal
    P=[];F=[];U=[]; rs=[]
    for i in range(n+1):
        a=-ac+2*ac*i/n-pi/2; f=math.cos((i/n-.5)*pi)**.75; ro=R_; ri=R_-r_*2*f*ic-.0015; rs.append((a,ro,ri))
    for a,ro,ri in rs: rm=(ro+ri)/2; P+=[V(o)+yon@V((math.cos(a)*q,math.sin(a)*q,h)) for q,h in((ro,0),(rm,kal),(ri,0),(rm,-kal*.4))]; U+=[(.5+math.cos(a)*q/R_*.5,.5+math.sin(a)*q/R_*.5) for q in(ro,rm,ri,rm)]
    for i in range(n):
        for j in range(4): F.append([i*4+j,i*4+(j+1)%4,(i+1)*4+(j+1)%4,(i+1)*4+j])
    return disa(I.ag(ad,P,F,U,F,[W(p) if callable(W) else W for p in P],mal))
q=G.p(1.03*O,0,.046); hilal('toka',q,Yn,.052,.030,.010,gum,KW); torna(I,'tokatas',[(1,-.004),(.95,.006),(.6,.012),(0,.014)],q+V((0,-.002,.012)),.017,.017,koyu,KW,12,yon=Yn)
for i in range(1,12):
    t=2*pi*i/12; q=G.p(1.03*O,t,.042); nn=V((math.sin(t),-math.cos(t),0)); xe=V((math.cos(t),math.sin(t),0)); yo=Matrix((xe,V((0,0,1)),nn)).transposed(); f=abs((i%6)/3-1); torna(I,'evre',[(1,-.003),(1,.005),(.8,.009),(0,.010)],q,.020,.020,gum if i%2 else koyu,KW,12,uv=(1,.4),yon=yo)
# omuzda üst üste hilal levhalı gümüş yaka
for sira,(ex,ey,z,h,n) in enumerate(((.215,.150,1.372*O,.090,30),(.165,.125,1.412*O,.085,30),(.118,.100,1.450*O,.075,28))):
    r=[]
    for a,e in((.0,.018),(.5,.030),(1.0,.034),(1.0,.024)):
        w=[]
        for i in range(n):
            t=2*pi*i/n; f=1+a*h/ex*.95; q=V((math.sin(t)*ex*f,.016-math.cos(t)*ey*f,z-a*h*.62)); hh=Z.bvh.find_nearest(q); 
            if hh[0] is not None and (q-hh[0]).dot(hh[1])<e: q=hh[0]+hh[1]*e
            w.append(q)
        r.append(w)
    Z.ag('yaka',r,koyu if sira%2==0 else gum,lambda q,i:(i/n*6,[0,.5,1,1.05][q]*.9),lambda p,q,i:Z.yakin(p,8,lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder')),True)
    m2=[r[2][i] for i in range(n)]; tel(I,'yakakenar',m2,.0055,gum if sira%2==0 else koyu,lambda p:Z.yakin(p,8,lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder')),5,uv=(.2,20),kapali=True)
q=G.p(1.265*O,0,.050); hilal('gogus',q,Yn,.070,.036,.012,gum,gW); torna(I,'gogustas',[(1,-.004),(.95,.008),(.6,.015),(0,.018)],q+V((0,-.004,.016)),.022,.022,koyu,gW(q),14,yon=Yn)
# maske: pürüzsüz gümüş yüz, ince göz yarıkları; alnında boynuz gibi yükselen büyük hilal
hc=B.c; rx,ry=B.rx,B.ry; r=[]; nm=16; Zs=np.linspace(B.goz+.062,B.agiz-.066,13); cy=hc.y
for z in Zs:
    f=(z-Zs[-1])/(Zs[0]-Zs[-1]); gen=1.02*math.sin(min(1,(f*1.02+.13)**.62)*pi/2*1.0)*(1 if f<.8 else 1-.10*((f-.8)/.2)**2); w=[]
    for i in range(nm+1): t=-1.18+2.36*i/nm; w.append(V((math.sin(t)*rx*1.12*gen,cy-math.cos(t)*(ry*1.10*(.62+.38*gen)+.012+.020*math.exp(-(t/.16)**2)*math.exp(-((z-(B.goz-.030))/.026)**2)),z)))
    r.append(w)
o=B.Z.ag('maske',r,gum,lambda q,i:(i/nm*1.2,q/12*1.5),lambda p,q,i:B.W,False)
for s in(-1,1):
    c=V((s*B.goz_x*.98,0,B.goz-.002)); 
    def ym(x,z): h=max((V((x,-.5,z))+V((0,1,0))*u for u in [0]),key=lambda v:0); hh=BVHTree.FromPolygons([v.co for v in o.data.vertices],[list(p.vertices) for p in o.data.polygons]).ray_cast(V((x,-.5,z)),V((0,1,0)),1); return hh[0]
    L_=[ym(c.x+s*d,c.z+e) for d,e in((-.020,-.004),(-.008,.001),(.006,.003),(.020,.008))]; tel(I,'goz_yarik',[p+V((0,-.0012,0)) for p in L_ if p],[(.0030,.0018),(.0058,.0022),(.0055,.0022),(.0022,.0016)],siyah,B.W,6,uv=(.1,.2),bas=(0,0,1)); tel(I,'goz_cizgi',[p+V((0,-.003,.0125-.002*j)) for j,p in enumerate(L_) if p],.0022,koyu,B.W,5,uv=(.1,.3))
    p=ym(s*.022,B.goz-.048); tel(I,'gozyasi',[ym(s*.030,B.goz-.016-.012*j)+V((0,-.002,0)) for j in range(5)],[.0026,.0024,.0020,.0016,.0006],koyu,B.W,5,uv=(.1,.3))
tel(I,'maskekenar',[r[0][i] for i in range(nm+1)]+[r[j][nm] for j in range(1,13)]+[r[12][i] for i in range(nm,-1,-1)]+[r[j][0] for j in range(11,0,-1)],.0048,koyu,B.W,5,uv=(.2,8),kapali=True)
hilal('alinhilal',V((0,cy-ry*1.16-.030,B.goz+.150)),Yn,.118,.050,.012,gum,B.W,ac=2.45,n=30,ic=.55); torna(I,'alintas',[(1,-.006),(.95,.008),(.6,.016),(0,.019)],V((0,cy-ry*1.16-.034,B.goz+.086)),.020,.020,koyu,B.W,14,yon=Yn)
for j in range(9): t=-1.15+2.3*j/8; p=V((math.sin(t)*rx*1.16,cy-math.cos(t)*ry*1.20-.004,B.agiz-.052+.030*abs(t))); tel(I,'sallanti',[p,p-V((0,.002,.022+.016*math.cos(t)))],.0020,koyu,B.W,4); torna(I,'inci',[(0,.007),(1,0),(0,-.010)],p-V((0,.002,.030+.016*math.cos(t))),.0062,.0062,gum,B.W,6)
# kolçak: gümüş bilezikler
for x,s in(('L','Left'),('R','Right')):
    di,bi=k('lowerarm01.'+x),k('wrist.'+x); sg=1 if x=='L' else -1; F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.11,s0=-.05,s1=1.0,N=24,K=16); wk=lambda t,s=s:{s+'LowerArm':1}; F.bant(isl,.90,.075,wk,ek=.006,kal=.004,uv=2,n=20); [F.bant(gum,c,.016,wk,ek=.008,kal=.005,uv=3,n=20) for c in(.80,.995)]
A=tpoz(I,2.05); print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'ham' not in sys.argv: bitir(I,'rahip',('beden','rehman'),{'beden':900,'rehmanpolanski_viking_boots':600,'donitz_monk_robe_hood':1500,'donitz_monk_robe':3600},[],{'maske':1.6,'donitz_monk_robe_hood':.9})
sahne()
poz(A,{'LeftUpperArm':(0,62,0),'RightUpperArm':(0,-50,0)}); poz(A,{'LeftLowerArm':(-20,0,-10),'RightLowerArm':(-75,0,0),'Head':(0,0,8),'LeftUpperLeg':(-10,0,0),'RightUpperLeg':(8,0,0)})
cek('/tmp/mh/th/r3a.png',.45,4.9,1.05); cek('/tmp/mh/th/r3b.png',2.6,4.9,1.05); cek('/tmp/mh/th/r3c.png',.25,1.9,1.62)
