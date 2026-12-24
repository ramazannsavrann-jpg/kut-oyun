import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(11)
I=Insan([(M+'asian-male-old',.35),(M+'asian-male-young',.35),(M+'caucasian-male-old',.3),(M+'universal-male-young-averagemuscle-averageweight',.55),(M+'universal-male-old-averagemuscle-averageweight',.45),(M+'height/male-young-averagemuscle-averageweight-maxheight',.25),(M+'proportions/male-young-averagemuscle-averageweight-idealproportions',.7),('nose/nose-hump-incr',.7),('nose/nose-scale-vert-incr',.3),('cheek/l-cheek-bones-incr',.6),('cheek/r-cheek-bones-incr',.6),('cheek/l-cheek-volume-decr',.7),('cheek/r-cheek-volume-decr',.7),('eyebrows/eyebrows-trans-down',.5)])
[yumruk(I,q) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=glob.glob(R+'x/sys/skins/old_asian_male/*diffuse*.png')[0]
rob=I.giy('donitz_monk_robe'); 
for n in rob.data.materials[0].node_tree.nodes:
    if n.type=='MIX': n.inputs[7].default_value=(.80,1.18,1.62,1)
ciz=I.giy('rehmanpolanski_viking_boots'); goz(I); bed=I.beden(mal_yap('ten',S,rough=.55,renk=(1.0,.90,.82))); B=Bas(I,bed); Z=Zirh(I,[rob,bed]); print('agiz',B.agiz,'cene',B.cene,'goz',B.goz,'tepe',B.tepe)
G=Govde(Z,zb=.12,enk=lambda z:.22 if z>1.28 else .28 if z>.95 else .42,yum=(1.2,1.4))
tunc=acg('tunc','Metal048C',(.62,.42,.24),2); deri=acg('deri','Leather033C',(.5,.38,.30),2); kemik=acg('kemik','Leather026',(1,1,1),1,rough=.45,norm=.4); kemik.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.72,.64,.50,1); [kemik.node_tree.links.remove(l) for l in list(kemik.node_tree.nodes['Principled BSDF'].inputs['Base Color'].links)]
isl=dok('isl','isleme_kam'); tuy=dok('tuy','tuy_koyu'); kurk=kurk_doku('kurk_gri',(.10,.085,.075),(.58,.52,.45),tohum=9); kil=kurk_doku('kil_ak',(.42,.40,.38),(.86,.84,.80),tohum=8); davul=dok('davulm','davul'); ahsap=acg('ahsap','PaintedWood008C',(.62,.45,.32),1.5); kizil=acg('kizil','Fabric045',(.45,.05,.04),3,rough=.95); firuz=acg('firuz','Fabric045',(.04,.36,.36),3,rough=.95); fildis=acg('fildis','Fabric045',(.72,.64,.48),3,rough=.95)
et=lambda p:G.etekW(p,.90,.85,.62)
# etek ucu ve göğüsten inen işlemeli şerit
def halka(z0,z1,mal,ek,uv,n=40):
    T=[2*pi*i/n for i in range(n)]; Z.ag('serit',[[G.p(z,t,e) for t in T] for z,e in((z0,ek-.006),(z0,ek),(z1,ek),(z1,ek-.006))],mal,lambda q,i:(i/n*uv,[1,.97,.03,0][q]),lambda p,q,i:Z.yakin(p,5),True)
zu=min(v.co.z for v in rob.data.vertices); print('etek ucu',zu); zu=max(zu+.012,.13); halka(zu+.125,zu,isl,.007,5)
# kuşak: işlemeli geniş kumaş, üstüne deri kemer ve tunç toka
G.kusak(1.0,.115,isl,ek=.022,kal=.006,uv=(4,1),ad='kusak'); G.kusak(1.0,.034,deri,ek=.032,kal=.006,uv=(8,.4)); q=G.p(1.0,0,.040); KW={'Hips':.55,'Spine':.45}; Yn=Matrix(((1,0,0),(0,0,-1),(0,1,0)))
torna(I,'toka',[(1.0,0),(1.0,.007),(.84,.013),(.78,.008),(.5,.008),(.44,.015),(.2,.020),(0,.021)],q,.044,.044,tunc,KW,20,yon=Yn)
# kuşaktan sarkan kurdeleler, uçlarında tunç çıngırak
for i in range(17):
    t=.50+(2*pi-1.0)*i/16+random.uniform(-.05,.05); boy=random.uniform(.30,.52); g=.020; m=(kizil,firuz,fildis)[i%3]; Zs=[.965-boy*k/4 for k in range(5)]; rs=[[G.p(z,t+d,.030+.006*(k%2)+.010*k) for d in(-g/.17,0,g/.17)] for k,z in enumerate(Zs)]
    cift(Z.ag('kurdele',rs,m,lambda q,i:(i*.06,q*.25),lambda p,q,i:et(p),False)); p=rs[-1][1]; torna(I,'cingirak',[(.35,.012),(.8,.004),(1,-.012),(1.1,-.030),(.9,-.032)],p,.013,.013,tunc,et(p),8,uv=(1,.4))
# önde işlemeli bez
n=6; T=[-.40+.80*i/n for i in range(n+1)]; Zs=[.955,.84,.72,.60,.48,.40]; cift(Z.ag('onluk',[[G.p(z,t*(1-.05*k),.026+.010*k) for t in T] for k,z in enumerate(Zs)],isl,lambda q,i:(q*.42,i/n*.5+.25),lambda p,q,i:et(p),False))
# göğüs: tunç aynalar, zincirleri; kemik gerdanlık
gW=lambda p:Z.yakin(p,8,lambda n:n in('Chest','Spine','Neck','Hips'))
for t,z,r in((0,1.19,.062),(-.52,1.27,.040),(.52,1.27,.040),(-.34,1.10,.034),(.34,1.10,.034)):
    q=G.p(z,t,.016); nn=V((math.sin(t),-math.cos(t),0)); xe=V((math.cos(t),math.sin(t),0)); yon=Matrix((xe,V((0,0,1)).cross(xe)*0+V((0,0,1)),nn)).transposed(); torna(I,'ayna',[(1,-.004),(1,.006),(.90,.010),(.84,.005),(.62,.005),(.58,.009),(.52,.005),(.20,.007),(.17,.012),(0,.014)],q,r,r,tunc,gW(q),22,uv=(2,.6),yon=yon); tel(I,'kay',[q+V((0,0,r*.9)),G.p(z+r+.02,t*.95,.014),G.p(min(1.38,z+r+.07),t*.85,.014)],.0035,deri,gW(q),5,uv=(.2,1))
for s,(zz,ge,nn_) in enumerate(((1.335,1.05,15),(1.285,.92,13))):
    for i in range(nn_):
        t=-ge+2*ge*i/(nn_-1); z=zz-.045*(1-(t/ge)**2)+.02; q=G.p(z,t,.020); b=.040+.022*(1-(t/ge)**2); d=V((math.sin(t)*.15,-.05,-1)).normalized(); tel(I,'kemik',[q,q+d*b*.4,q+d*b*.8,q+d*b],[.0065,.0052,.0045,.0012],kemik,gW(q),6,uv=(.2,.3))
    tel(I,'ipl',[G.p(zz-.045*(1-(t/ge)**2)+.022,t,.020) for t in np.linspace(-ge,ge,13)],.0036,kizil,gW(G.p(zz,0)),5,uv=(.2,2))
# omuz mantosu: üst üste tüyler
ty=Tutam(); omz=lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder','LeftUpperArm','RightUpperArm')
for sira,(rx,ry,z,boy,n) in enumerate(((.315,.150,1.315,.225,38),(.275,.145,1.36,.21,36),(.215,.125,1.40,.185,32),(.145,.100,1.44,.145,26))):
    for i in range(n):
        t=2*pi*(i+.5*(sira%2))/n+random.uniform(-.04,.04); d=V((math.sin(t),-math.cos(t),0)); q=V((d.x*rx,.018+d.y*ry,z)); h=Z.bvh.find_nearest(q)
        if h[0] is None: continue
        nn=h[1]; q=h[0]+nn*(.012+.007*sira); ty.tuy(q,d*.75+nn*.22+V((0,0,-.62)),boy*random.uniform(.88,1.12),.062,Z.yakin(q+d*boy*.4,8,omz),asagi=.55,kat=3,dis=nn)
cift(ty.bitir(I,'tuy',tuy)); ky=Tutam()
for sira,(e,b) in enumerate(((.115,.055),(.095,.055))):
    for i in range(52):
        t=2*pi*i/52+sira*.06; d=V((math.sin(t),-math.cos(t),0)); q=V((d.x*e,.012+d.y*e*.85,1.455+.018*sira)); h=Z.bvh.find_nearest(q)
        if h[0] is None: continue
        nn=h[1]; q=h[0]+nn*(.016+.006*sira); ky.ek(q,d*.8+nn*.5+V((random.uniform(-.25,.25),random.uniform(-.25,.25),-.2)),b*random.uniform(.8,1.3),.026,Z.yakin(q,6,lambda n:n in('Chest','Neck')),asagi=.7,kat=3,dis=nn)
# başlık: kürk bant, tunç alınlık, geyik boynuzu, tüy yelpazesi, gözün üstüne inen saçak
hc=B.c+V((0,0,.012)); rx,ry=B.rx,B.ry; torna(I,'kulah',[(1.10,-.012),(1.12,.0),(1.10,.030),(1.02,.062),(.86,.090),(.60,.110),(.30,.120),(0,.123)],hc,rx,ry,deri,B.W,24,uv=(3,1))
for i in range(74):
    for s in(0,1): t=2*pi*(i+s*.5)/74; d=V((math.sin(t),-math.cos(t),0)); ky.ek(hc+V((d.x*rx*1.12,d.y*ry*1.12,-.006+.026*s)),d*.55+V((random.uniform(-.3,.3),random.uniform(-.3,.3),.55-.9*(1-s))),random.uniform(.030,.046),.020,B.W,asagi=.35,kat=3,dis=d)
ky.bitir(I,'kurk',kurk,Z,.72); q=hc+V((0,-ry*1.17-.012,.030)); torna(I,'alinlik',[(1,-.004),(1,.006),(.86,.010),(.80,.006),(.4,.006),(.34,.012),(0,.016)],q,.030,.030,tunc,B.W,18,yon=Yn)
for s in(-1,1):
    a=hc+V((s*rx*.62,.012,.088)); N=[a,a+V((s*.045,.020,.060)),a+V((s*.115,.045,.110)),a+V((s*.170,.050,.185)),a+V((s*.180,.030,.270)),a+V((s*.150,.0,.345))]; tel(I,'boynuz',N,[.0135,.0125,.0110,.0092,.0066,.0018],kemik,B.W,8,uv=(.6,3))
    for k,d,b in((1,(s*.15,-.75,.65),.085),(2,(s*.35,-.45,.95),.115),(3,(s*.95,-.10,.55),.105),(4,(s*.85,.10,.75),.080)): p=N[k]; d=V(d).normalized(); tel(I,'catal',[p,p+d*b*.5+V((0,0,.008)),p+d*b+V((0,0,.030))],[.0085,.0062,.0014],kemik,B.W,6,uv=(.5,1))
yt=Tutam()
for i in range(9): a=-1.05+2.1*i/8; yt.tuy(hc+V((math.sin(a)*.045,.055,.082)),(math.sin(a)*.95,.38,math.cos(a)*1.0),.21*(1-.14*abs(a)),.050,B.W,asagi=-.05,kat=3,dis=(0,-1,.2))
cift(yt.bitir(I,'tuy2',tuy))
for i in range(13):
    t=-.62+1.24*i/12; p=hc+V((math.sin(t)*rx*1.13,-math.cos(t)*ry*1.13-.006,-.010)); b=.040+.016*abs(math.sin(i*2.1)); tel(I,'sacak',[p,p+V((0,-.004,-b*.5)),p+V((0,-.002,-b))],.0028,kizil,B.W,4,uv=(.1,1)); torna(I,'boncuk',[(0,.008),(.8,.005),(1,0),(.8,-.005),(0,-.008)],p+V((0,-.002,-b-.004)),.0055,.0055,(tunc,kemik)[i%2],B.W,6)
# saç ve sakal
sk=Tutam(); B.sakal(sk,boy=.20,kal=.013,n=120,en=.052,ince=.75,ileri=.35); B.biyik(sk,boy=.034,kal=.0075,n=26,sark=1.4); B.kas(sk,kal=.0075,boy=.015)
for s in(-1,1):
    for i in range(52): a=random.uniform(.55,3.14); d=V((s*math.sin(a),-math.cos(a),0)); p=hc+V((d.x*rx*1.02,d.y*ry*1.02,-.020-random.random()*.03)); sk.ek(p,V((d.x*.25,d.y*.25-.05,-1)),random.uniform(.20,.32),.017,{'Head':.7,'Neck':.15,'Chest':.15},asagi=.4,kat=4,dis=d)
sk.bitir(I,'kil',kil)
# çizmeler dışında gövde altı görünmez; davul sırtta
o=G.p(1.12,pi,.075); no=V((.22,1,.10)).normalized(); xe=no.cross(V((0,0,1))).normalized(); ze=xe.cross(no); yon=Matrix((-xe,ze,no)).transposed(); DW={'Chest':.6,'Spine':.4}; dr=.225
P=[];F=[];U=[];m=32; kr=(.0,.5,1.0)
for r in kr[1:]: P+=[o+yon@V((math.cos(2*pi*j/m)*r*dr,math.sin(2*pi*j/m)*r*dr,.030-.004*(1-r))) for j in range(m)]; U+=[(.5+.5*math.cos(2*pi*j/m)*r*.985,.5+.5*math.sin(2*pi*j/m)*r*.985) for j in range(m)]
P.append(o+yon@V((0,0,.026))); U.append((.5,.5)); F=[[j,m+j,m+(j+1)%m,(j+1)%m] for j in range(m)]+[[(j+1)%m,2*m,j] for j in range(m)]; k=I.ag('davul',P,F,U,F,[DW]*len(P),davul); k.data.polygons[3].normal.dot(no)<0 and cevir(k)
torna(I,'davulkasnak',[(.97,-.035),(1.03,-.030),(1.05,.0),(1.04,.026),(1.0,.032),(.985,.030)],o,dr,dr,ahsap,DW,32,uv=(8,.6),yon=yon); tel(I,'davulcember',[o+yon@V((math.cos(2*pi*j/32)*dr*1.045,math.sin(2*pi*j/32)*dr*1.045,.020)) for j in range(32)],[(.004,.009)]*32,deri,DW,5,uv=(.2,8),kapali=True,bas=tuple(no))
dt=Tutam()
for i in range(7): a=-pi/2-1.0+2.0*i/6; dt.tuy(o+yon@V((math.cos(a)*dr*1.03,math.sin(a)*dr*1.03,.0)),yon@V((math.cos(a)*.4,math.sin(a),.05)),.13,.036,DW,asagi=.5,kat=2,dis=no)
cift(dt.bitir(I,'tuy3',tuy))
# T duruşu ve asa
buda(ciz,lambda c:c.z>.20)
A=tpoz(I,1.96); el=avuc(A,'Right'); RW={'RightHand':1}; pt=lambda y,dx=0,dz=0:V((el.x+y,el.y+dx,el.z+dz)); Ya=Matrix(((0,0,1),(1,0,0),(0,1,0))); print('EL',el)
govd=[pt(-.92,.004,.006),pt(-.70,-.006,.002),pt(-.45,.008,-.004),pt(-.2,.0,.003),pt(0,0,0),pt(.22,.004,-.003),pt(.42,-.008,.006),pt(.58,.006,-.004),pt(.70,0,0)]; tel(I,'Silah_asa',govd,[.011,.0145,.0135,.0150,.0140,.0155,.0165,.0200,.0240],ahsap,RW,9,uv=(.6,5))
for k in range(4):
    a=2*pi*k/4+.4; u=V((0,math.cos(a),math.sin(a))); b0=pt(.68); q=[b0+u*.014,b0+u*.052+V((.050,0,0)),b0+u*.070+V((.110,0,0)),b0+u*.052+V((.175,0,0)),b0+u*.020+V((.225-.02*(k%2),0,0))]; tel(I,'Silah_dal',q,[.0125,.0110,.0095,.0070,.0016],ahsap,RW,7,uv=(.5,1.5))
tel(I,'Silah_sarma',[pt(y) for y in(.52,.60,.66,.69)],[.0215,.0245,.0265,.0270],deri,RW,10,uv=(.8,.8)); tel(I,'Silah_tutak',[pt(y) for y in(-.075,-.03,.03,.075)],.0175,deri,RW,10,uv=(.8,.8)); [torna(I,'Silah_bil',[(1,-.008),(1.12,-.004),(1.12,.004),(1,.008)],pt(y),.0185*o_,.0185*o_,tunc,RW,12,uv=(1,.2),yon=Ya) for y,o_ in((.505,1.12),(.095,1),(-.095,1))]
st=Tutam()
for i in range(5): a=2*pi*i/5; st.tuy(pt(.60,math.cos(a)*.022,math.sin(a)*.022),(-.95,math.cos(a)*.35,math.sin(a)*.35),.17,.040,RW,asagi=.0,kat=2,dis=(0,math.cos(a),math.sin(a)))
cift(st.bitir(I,'Silah_tuy',tuy))
kor=mal_yap('asakor',renk=(.1,.5,.46),rough=.2); kr_=torna(I,'Kor',[(0,-.052),(.55,-.030),(1,-.004),(.85,.022),(.40,.046),(0,.060)],pt(.795),.034,.034,kor,RW,7,yon=Ya); [setattr(p,'use_smooth',False) for p in kr_.data.polygons]
print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'esya' in sys.argv:
    from esya2 import ciz; ciz(I,'kam',acg('eldiven','Leather033A',(.42,.33,.28),2)); sys.exit()
if 'ham' not in sys.argv: bitir(I,'kam',('beden','rehman'),{'beden':3000,'rehmanpolanski_viking_boots':700,'donitz_monk_robe':3600,'goz':120},['kurk','tuy','kil','Silah_tuy'],{'beden':1.5,'davul':1.0,'kulah':.6},ozel=('Kor',))
sahne()
poz(A,{'LeftUpperArm':(0,62,0),'RightUpperArm':(0,-50,0)}); poz(A,{'LeftLowerArm':(-20,0,-10),'RightLowerArm':(-75,0,0),'Head':(0,0,8),'LeftUpperLeg':(-10,0,0),'RightUpperLeg':(8,0,0)})
cek('/tmp/mh/th/d3a.png',.45,4.9,1.05); cek('/tmp/mh/th/d3b.png',2.6,4.9,1.05); cek('/tmp/mh/th/d3c.png',.25,2.0,1.62)
