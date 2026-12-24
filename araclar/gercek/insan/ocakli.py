import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(31)
I=Insan([(M+'caucasian-male-young',.5),(M+'caucasian-male-old',.25),(M+'asian-male-young',.25),(M+'universal-male-young-maxmuscle-maxweight',.75),(M+'universal-male-young-maxmuscle-averageweight',.25),(M+'height/male-young-maxmuscle-maxweight-minheight',.35),('armslegs/upperlegs-height-decr',.8),('armslegs/lowerlegs-height-decr',.7),('head/head-square',.5),('head/head-scale-horiz-incr',.4),('nose/nose-volume-incr',.8),('nose/nose-scale-horiz-incr',.5),('eyebrows/eyebrows-trans-forward',.6),('eyebrows/eyebrows-trans-down',.6),('torso/torso-scale-horiz-incr',.7),('torso/torso-muscle-pectoral-incr',.6),('neck/neck-scale-vert-decr',.7),('armslegs/l-lowerarm-fat-incr',.5),('armslegs/r-lowerarm-fat-incr',.5)])
[yumruk(I,q) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=[f for f in glob.glob(R+'x/sys/skins/middleage_caucasian_male/*.png')][0]
tun=I.giy('rehmanpolanski_viking_tunic'); pan=I.giy('rehmanpolanski_viking_pants'); ciz=I.giy('rehmanpolanski_viking_boots'); goz(I); bed=I.beden(mal_yap('ten',S,rough=.5,renk=(.90,.72,.60))); B=Bas(I,bed); Z=Zirh(I,[tun,bed,pan]); Zc=Zirh(I,[ciz,pan]); k=lambda n:I.kem(n)[0]; bz=k('neck01').z; kz=k('upperleg01.L').z+.07; dzz=k('lowerleg01.L').z; print('TEPE',B.tepe,'goz',B.goz,'boyun',bz,'kalca',kz,'diz',dzz,'omuz',k('upperarm01.L'))
PAL={'':((.62,.66,.74),(.80,.72,.64),(.60,.40,.22),((.30,.25,.20),(.82,.75,.64)),(1,1,1)),'altin':((1.55,1.02,.42),(.50,.10,.07),(.75,.52,.26),((.30,.05,.03),(.62,.14,.08)),(1.3,.6,.5)),'gumus':((1.25,1.32,1.42),(.40,.62,1.05),(.70,.72,.78),((.45,.46,.50),(.92,.93,.96)),(.4,.8,1.6)),'kan':((.62,.10,.09),(.24,.20,.22),(.42,.30,.24),((.04,.03,.03),(.17,.13,.12)),(.5,.35,.35))}[RENK]; tunc=acg('tunc','Metal048C',PAL[2],2); demir=acg('demir','Metal024',(.66,.68,.74),1.5); kara=acg('kara','Metal021',PAL[0],1.5); deri=acg('deri','Leather033C',(.52,.38,.29),2); koyu=acg('koyu','Leather033A',(.42,.33,.28),2); pul=dok('pult','pul_tunc',PAL[1]); serit=dok('seritm','serit'); isl=dok('isl','isleme_oc',PAL[4]); post=kurk_doku('kurk_koyun',*PAL[3],tohum=14); kil=kurk_doku('kil_kizil',(.10,.035,.015),(.50,.19,.07),tohum=8); ahsap=acg('ahsap','PaintedWood008C',(.50,.34,.24),1.5)
G=Govde(Z,zt=bz-.005,zb=max(.30,dzz+.02),enk=lambda z:.30 if z>bz-.2 else .34 if z>kz else .38,yum=(1.6,2.0)); KW={'Hips':.55,'Spine':.45}; Yn=Matrix(((1,0,0),(0,0,-1),(0,1,0))); gov=lambda n:not('Arm' in n or 'Hand' in n or 'Head' in n)
et=lambda p:G.etekW(p,kz-.03,.30,.85); yk=lambda p,q,i:Z.yakin(p,8,gov)
G.pul(pul,ust=bz-.045,h=(bz-.045-kz-.03)/6,sat=6,kesik=k('upperarm01.L').z-.045,ek=.004,pl=26,ac=(1.0,1.05)); G.etek(pul,ust=kz-.015,h=.066,sat=3,bas=.62,son=2.95,acil=.016,pl=12)
# demirci önlüğü: kalın deri, perçinli kenar
n=10; T=[-.60+1.2*i/n for i in range(n+1)]; zd=dzz+.05; Zs=np.linspace(kz-.01,zd,6); pz=lambda z,t,e:G.p(max(z,G.zb),t,e)+V((0,0,min(0,z-G.zb)))
def onW(p): u=max(0,min(1,(kz-.03-p.z)/.34))*.55; return {'Hips':1-u,'LeftUpperLeg':u*(.5+max(-.5,min(.5,p.x*2))),'RightUpperLeg':u*(.5-max(-.5,min(.5,p.x*2)))}
cift(Z.ag('onluk',[[pz(z,t*(1-.10*kk/5),.030+.011*kk) for t in T] for kk,z in enumerate(Zs)],koyu,lambda q,i:(i/n,q*.2),lambda p,q,i:onW(p),False)); Z.ag('onserit',[[pz(zd+a,t*.90,.088+e) for t in T] for a,e in((.050,-.002),(.050,.004),(-.004,.005),(-.004,-.002))],isl,lambda q,i:(i/n*1.6,[1,.95,.05,0][q]),lambda p,q,i:onW(p),False)
percin(I,'onp',[(pz(z,s*.555*(1-.10*kk/5),.034+.011*kk),(s*.5,-1,0)) for kk,z in enumerate(Zs[:-1]) for s in(-1,1)],.0095,tunc,onW)
# kemer: geniş, iri tokalı
G.kusak(kz+.022,.105,deri,ek=.030,kal=.010,uv=(9,.8)); [G.kusak(kz+.022+a,.014,tunc,ek=.034,kal=.011,uv=(6,.1)) for a in(-.050,.050)]; q=G.p(kz+.022,0,.044); torna(I,'toka',[(1.0,-.004),(1.0,.010),(.90,.018),(.84,.012),(.60,.012),(.55,.022),(.30,.028),(.26,.022),(.12,.022),(0,.030)],q,.070,.070,tunc,KW,26,uv=(3,1),yon=Yn)
for i in range(1,16):
    t=2*pi*i/16; q=G.p(kz+.022,t,.040); nn=V((math.sin(t),-math.cos(t),0)); kutu(I,'plaka',q,(math.cos(t),math.sin(t),0),(0,0,1),nn,(.026,.030,.009),kara if i%2 else tunc,KW,.28)
# omuz, kolluk, dizlik, baldırlık
for x,s in(('L','Left'),('R','Right')):
    om,di,bi=k('upperarm01.'+x),k('lowerarm01.'+x),k('wrist.'+x); sg=1 if x=='L' else -1; U=Uzuv(Z,om,di,(sg*.7,0,.7),enk=.18,s0=-.36); wo=lambda t,s=s:(lambda u:{s+'UpperArm':u,s+'Shoulder':1-u})(max(0,min(1,(t+.30)/.42)))
    # üst üste üç dövme levha
    for kk,(a0,a1,ek,ac) in enumerate(((.30,.72,.022,1.75),(.02,.44,.034,1.95),(-.34,.18,.046,2.05))):
        n=18; T=[-ac+2*ac*i/n for i in range(n+1)]; pr=[(0,-.004),(.0,.0),(.25,.020),(.6,.028),(.92,.022),(1.0,.016),(1.0,.004)]; Z.ag('omuz',[[U.p(a0+(a1-a0)*f,t*(.90+.10*f),ek+e) for t in T] for f,e in pr],kara,lambda q,i,pr=pr:(i/n*2,pr[q][0]),lambda p,q,i,a0=a0,a1=a1:wo(a0+(a1-a0)*pr[q][0]),False); U.bant(tunc,a1-.02,.030,wo,T=T,ek=ek+.016,kal=.008); percin(I,'omuzp',[(U.p(a1-.13,t*.95,ek+.026),(U.x*math.cos(t)+U.y*math.sin(t))) for t in np.linspace(-ac*.85,ac*.85,7)],.010,tunc,wo(a1))
    F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.12,s0=-.05,s1=1.1); wk=lambda t,s=s:{s+'LowerArm':1}; F.boru(serit,.20,.98,wk,ek=.012,agiz=.010); F.bant(tunc,.21,.050,wk,ek=.018); F.bant(tunc,.97,.050,wk,ek=.018); F.bant(kara,.59,.070,wk,ek=.018,kal=.008)
    dz,ab=k('lowerleg01.'+x),k('foot.'+x); Bc=Uzuv(Zc,dz,ab,(0,-1,0),enk=.15,s0=-.15,s1=1.0); wb=lambda t,s=s:{s+'LowerLeg':1}; Tq=[-2.0+4.0*i/20 for i in range(21)]; Bc.boru(serit,.12,.86,wb,ek=.014,agiz=.010,T=Tq); Bc.bant(tunc,.13,.045,wb,T=Tq,ek=.020); Bc.bant(tunc,.85,.045,wb,T=Tq,ek=.020); [Bc.bant(deri,c,.06,wb,ek=.010) for c in(.35,.65)]
    torna(I,'dizlik',[(1.05,-.004),(1.02,.008),(.94,.028),(.72,.046),(.40,.058),(.16,.062),(.14,.074),(0,.078)],Bc.p(.0,0,-.004),.070,.076,demir,{s+'LowerLeg':.55,s+'UpperLeg':.45},20,uv=(2,.8),yon=Yn)
# koyun postu: omuzlarda ve sırtta gür
hc=B.c+V((0,0,.010)); rx,ry=B.rx,B.ry; ky=Tutam(); omz=lambda n:n in('Chest','Spine','Neck','LeftShoulder','RightShoulder'); ow=abs(k('upperarm01.L').x)
for sira,(ex,ey,z,b,n) in enumerate(((ow*1.10,.185,bz-.115,.085,66),(ow*1.02,.175,bz-.080,.085,64),(ow*.90,.160,bz-.050,.085,60),(ow*.72,.140,bz-.020,.080,54),(ow*.54,.120,bz+.004,.070,46))):
    for i in range(n):
        t=2*pi*i/n+sira*.05+random.uniform(-.03,.03); d=V((math.sin(t),-math.cos(t),0)); 
        if d.y<-.55 and sira<2 or abs(d.x)*ex>ow*.66 and d.y<.55: continue
        q=V((d.x*ex,.015+d.y*ey,z)); h=Z.bvh.find_nearest(q)
        if h[0] is None: continue
        nn=h[1]; q=h[0]+nn*(.018+.008*sira); ky.ek(q,d*.7+nn*.55+V((random.uniform(-.35,.35),random.uniform(-.35,.35),-.35)),b*random.uniform(.75,1.3),.040,Z.yakin(q,6,omz),asagi=.9,kat=3,dis=nn)
# sırttan sarkan post
for r in range(8):
    for i in range(15):
        t=pi-.62+1.24*i/14+(r%2)*.04; z=bz-.13-r*.042; q=G.p(z,t,.030); d=V((math.sin(t),-math.cos(t),0)); ky.ek(q,d*.55+V((random.uniform(-.3,.3),0,-1)),random.uniform(.065,.10)*(1.25 if r==7 else 1),.040,Z.yakin(q,6,gov),asagi=.3,kat=2,dis=d)
# miğfer: dövme çelik kubbe, tunç kuşaklar, yanaklık
prof=[(1.03,-.022),(1.13,-.022),(1.15,-.014),(1.15,.014),(1.12,.018),(1.11,.024),(1.07,.054),(.96,.088),(.77,.116),(.50,.136),(.24,.146),(0,.149)]
torna(I,'migfer',prof[5:],hc,rx,ry,kara,B.W,32,uv=(3,1.5)); torna(I,'migferbant',prof[:6],hc,rx,ry,tunc,B.W,32,uv=(8,.6))
yuz=lambda t,h,e=0:(lambda r:V((hc.x+math.sin(t)*r*rx,hc.y-math.cos(t)*r*ry,hc.z+h)))(np.interp(h,[p[1] for p in prof[5:]],[p[0]+e for p in prof[5:]]))
for t0 in(0,pi/2): tel(I,'tepekusak',[yuz(t0,h) for h in(.02,.06,.09,.118,.138)]+[hc+V((0,0,.150))]+[yuz(t0+pi,h) for h in(.138,.118,.09,.06,.02)],[(.017,.007)]*11,tunc,B.W,6,uv=(.4,3),bas=(math.cos(t0),math.sin(t0),0))
percin(I,'migp',[(V((hc.x+math.sin(t)*1.15*rx,hc.y-math.cos(t)*1.15*ry,hc.z)),(math.sin(t),-math.cos(t),0)) for t in [2*pi*(i+.5)/18 for i in range(18)]],.0070,kara,B.W); torna(I,'tepelik',[(1,0),(1,.008),(.7,.014),(.45,.030),(.30,.034),(0,.036)],hc+V((0,0,.146)),.024,.024,tunc,B.W,12,uv=(1,.4))
for s in(-1,1):
    T=[s*a for a in(1.02,1.22,1.42,1.62,1.82)]; rs=[]
    for h,w,e in((-.018,1,.02),(-.045,1,.03),(-.075,.80,.02),(-.100,.50,.0),(-.112,.15,-.02)): m=1.36*s; rs.append([V((hc.x+math.sin(m+(t-m)*w)*(1.12+e)*rx,hc.y-math.cos(m+(t-m)*w)*(1.12+e)*ry,hc.z+h)) for t in T])
    c=cift(I.son if False else B.Z.ag('yanaklik',rs,kara,lambda q,i:(i/4*.5,q/4*.5),lambda p,q,i:B.W,False)); tel(I,'yankenar',[rs[0][0],rs[1][0],rs[2][0],rs[3][0],rs[4][2],rs[3][4],rs[2][4],rs[1][4],rs[0][4]],.0055,tunc,B.W,5,uv=(.2,2))
for i in range(60): t=.95+(2*pi-1.9)*i/59; d=V((math.sin(t),-math.cos(t),0)); ky.ek(hc+V((d.x*rx*1.08,d.y*ry*1.08,-.026)),d*.35+V((random.uniform(-.2,.2),random.uniform(-.2,.2),-.9)),random.uniform(.035,.055),.024,B.W,asagi=.2,kat=2,dis=d)
for x,s in(('L','Left'),('R','Right')):   # çizme ağzı postu
    ab,dz=k('foot.'+x),k('lowerleg01.'+x); c=dz.lerp(ab,.90); 
    for i in range(26): t=2*pi*i/26; d=V((math.sin(t),-math.cos(t),0)); h=Zc.bvh.ray_cast(c,d,.2); p=(h[0] if h[0] else c+d*.07)+d*.006; ky.ek(p,d*.6+V((0,0,-.8)),random.uniform(.05,.07),.030,{s+'LowerLeg':1},asagi=.4,kat=2,dis=d)
ky.bitir(I,'kurk',post,Z,.72)
# gür sakal: iki kalın örgü, tunç halkalar
sk=Tutam(); B.sakal(sk,boy=.20,kal=.019,n=190,en=.066,ince=.30,ileri=.60); B.biyik(sk,boy=.034,kal=.0085,n=32,sark=1.5,yuk=.007); B.kas(sk,kal=.0100,boy=.018,yuk=.017)
mk=mal_yap('orgum',DK+'kil_kizil_r.png',rough=.7)
for s in(-1,1):
    p0=V((s*.030,B.yuz(s*.03,B.cene+.012)[0].y-.030,B.cene-.045)); L=[p0+V((s*.010*j/14,-.030*math.sin(j/14*1.4)-.055*j/14,-.0165*j)) for j in range(15)]; oW=lambda p:(lambda u:{'Head':u,'Chest':1-u})(max(0,min(1,(p.z-(p0.z-.25))/.25))*.8+.1)
    for faz in(0,1,2): tel(I,'orgu',[p+V((math.cos(j*1.0+faz*2*pi/3)*.0125,math.sin(2*(j*1.0+faz*2*pi/3))*.0080,0)) for j,p in enumerate(L)],.0125,mk,oW,6,uv=(.4,3))
    torna(I,'orguhalka',[(1,-.016),(1.18,-.011),(1.18,.011),(1,.016)],L[-3],.024,.024,tunc,oW(L[-3]),12,uv=(1,.3)); [sk.ek(L[-1]+V((0,0,.008)),V((random.uniform(-.25,.25),random.uniform(-.25,.1),-1)),.065,.016,oW(L[-1]),asagi=.1,kat=2,dis=(0,-1,0)) for _ in range(12)]
sk.bitir(I,'kil',kil)
# T duruşu; tunik eteği ve önkol yenleri kesilir
buda(tun,lambda c:c.z<kz-.02 and abs(c.x)<.36); g=tun.vertex_groups; ia=[g[n].index for n in('LeftLowerArm','RightLowerArm') if n in g]; sil=[v.index for v in tun.data.vertices if sum(q.weight for q in v.groups if q.group in ia)>.30]; ss=set(tuple(tun.data.vertices[i].co) for i in sil); buda(tun,lambda c:tuple(c) in ss)
A=tpoz(I,1.62); el=avuc(A,'Right'); RW={'RightHand':1}; pt=lambda y,dx=0,dz=0:V((el.x+dx,el.y-y,el.z+dz)); print('EL',el)
# balyoz: dövme çelik baş, tunç kuşak, deri sarılı sap
tel(I,'Silah_sap',[pt(y) for y in(-.52,-.30,-.10,.10,.35,.60,.80)],[.0165,.0150,.0155,.0155,.0160,.0170,.0180],ahsap,RW,10,uv=(.6,4)); tel(I,'Silah_tutak',[pt(y) for y in np.linspace(-.12,.12,7)],[.0195,.0185,.0190,.0185,.0190,.0185,.0195],deri,RW,10,uv=(.8,1.6)); tel(I,'Silah_tutak2',[pt(y) for y in np.linspace(-.48,-.24,7)],[.0195,.0185,.0190,.0185,.0190,.0185,.0195],deri,RW,10,uv=(.8,1.6))
[torna(I,'Silah_bil',[(1,-g),(1.10,-g*.7),(1.10,g*.7),(1,g)],pt(y),.0200,.0200,tunc,RW,12,uv=(1,.2),yon=Yn) for y,g in((-.135,.010),(.135,.010),(-.225,.010),(-.495,.012),(.52,.012),(.575,.020))]; torna(I,'Silah_dip',[(0,-.030),(.6,-.026),(1,-.012),(1,.006),(.8,.014)],pt(-.515),.024,.024,tunc,RW,12,uv=(1,.4),yon=Yn)
Zk=Matrix(((1,0,0),(0,1,0),(0,0,1))); bm=pt(.70)
def sekiz(ad,pr,mal,uv): o=torna(I,ad,pr,bm,1,1,mal,RW,8,uv=uv,yon=Zk); [setattr(p,'use_smooth',False) for p in o.data.polygons]; return o
dn=Matrix.Rotation(pi/8,3,'Z'); Zk=dn
sekiz('Silah_bas',[(0,-.170),(.066,-.170),(.080,-.156),(.080,-.108),(.066,-.092),(.066,.092),(.080,.108),(.080,.156),(.066,.170),(0,.170)],kara,(3,3)); sekiz('Silah_kusak',[(.066,-.040),(.076,-.036),(.076,.036),(.066,.040)],tunc,(4,.8)); [sekiz('Silah_kenar',[(.079,s*.128-.010),(.086,s*.128-.007),(.086,s*.128+.007),(.079,s*.128+.010)],tunc,(4,.3)) for s in(-1,1)]
torna(I,'Silah_tepe',[(1,.0),(.9,.012),(.5,.022),(.35,.045),(0,.085)],pt(.768),.030,.030,tunc,RW,8,uv=(1,.5),yon=Yn)
kor=mal_yap('asakor',renk=(.9,.25,.05),rough=.3); [torna(I,'Kor',[(1,.0),(.8,.010),(0,.014)],bm+V((s*.0705,0,0)),.017,.017,kor,RW,8,yon=Matrix(((0,0,s),(1,0,0),(0,1,0)))) for s in(-1,1)]
print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'esya' in sys.argv:
    from esya2 import ciz; ciz(I,'ocakli',acg('eldiven','Leather033A',(.42,.33,.28),2)); sys.exit()
if 'ham' not in sys.argv: bitir(I,'ocakli',('beden','rehman'),{'beden':3800,'rehmanpolanski_viking_boots':1300,'rehmanpolanski_viking_tunic':900,'rehmanpolanski_viking_pants':600,'goz':120},['kurk','kil'],{'beden':1.4,'rehman':.8},ozel=('Kor',))
sahne()
poz(A,{'LeftUpperArm':(0,60,0),'RightUpperArm':(0,-55,0)}); poz(A,{'LeftLowerArm':(-60,0,-10),'RightLowerArm':(-55,0,0),'Head':(0,0,8),'LeftUpperLeg':(-14,0,0),'RightUpperLeg':(12,0,0),'LeftLowerLeg':(10,0,0)})
cek('/tmp/mh/th/o3a.png',.45,4.2,.82); cek('/tmp/mh/th/o3b.png',2.6,4.2,.82); cek('/tmp/mh/th/o3c.png',.25,1.7,1.32)
