import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(21)
I=Insan([(M+'asian-female-young',.5),(M+'caucasian-female-young',.5),(M+'universal-female-young-averagemuscle-averageweight',.55),(M+'universal-female-young-maxmuscle-averageweight',.45),(M+'proportions/female-young-averagemuscle-averageweight-idealproportions',.7),(M+'height/female-young-averagemuscle-averageweight-maxheight',.18),('eyebrows/eyebrows-angle-up',.3),('cheek/l-cheek-bones-incr',.4),('cheek/r-cheek-bones-incr',.4),('eyes/l-eye-scale-incr',.7),('eyes/r-eye-scale-incr',.7),('mouth/mouth-lowerlip-volume-incr',.6),('mouth/mouth-upperlip-volume-incr',.5),('chin/chin-width-decr',.6),('nose/nose-scale-horiz-decr',.5),('head/head-oval',.6),('chin/chin-triangle',.4)])
[yumruk(I,q,g=(1.0,1.2,.8)) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
PAL={'':((.135,.19,.085),(.60,.44,.34),((.09,.05,.032),(.44,.28,.16)),(.62,.56,.44),(.30,.24,.19),(1,1,1)),'kizil':((.42,.035,.028),(.26,.20,.20),((.03,.022,.02),(.20,.13,.10)),(.70,.62,.48),(.14,.11,.10),(1.0,.9,.7)),'beyaz':((.66,.67,.68),(.62,.66,.74),((.42,.42,.44),(.88,.88,.90)),(.40,.46,.56),(.36,.38,.42),(.35,.75,1.5)),'gece':((.045,.050,.120),(.22,.20,.30),((.02,.02,.03),(.16,.15,.22)),(.24,.22,.34),(.08,.08,.12),(.9,.55,1.5))}[RENK]; ZEY=PAL[0]
S=sorted(glob.glob(R+'x/skins01/skins/toigo_light_skin_with_natural_makeup/*.png'),key=os.path.getsize)[-1]; print(S)
tun=I.giy('rehmanpolanski_viking_tunic'); pan=I.giy('toigo_harem_pants'); ciz=I.giy('culturalibre_male_boots'); ct=max(v.co.z for v in ciz.data.vertices); print('cizme ustu',ct); buda(pan,lambda c:c.z<ct-.035); goz(I); bed=I.beden(mal_yap('ten',S,rough=.5,renk=(.92,.80,.72))); B=Bas(I,bed); Z=Zirh(I,[tun,bed,pan]); Zc=Zirh(I,[ciz,pan]); print('TEPE',B.tepe,'goz',B.goz,'omuz',I.kem('upperarm01.L')[0],'kalca',I.kem('upperleg01.L')[0],'boyun',I.kem('neck01')[0]); bz=I.kem('neck01')[0].z; kz=I.kem('upperleg01.L')[0].z+.07
yun=acg('yun','Fabric045',ZEY,3,rough=.95); pan.data.materials[0]=acg('salvar','Fabric066',PAL[4],3,rough=.95); ciz.data.materials[0]=acg('cizme','Leather033C',(.55,.42,.34),2); tun.data.materials[0]=acg('ic','Fabric066',PAL[3],4,rough=.95)
tunc=acg('tunc','Metal048C',(.62,.42,.24),2); deri=acg('deri','Leather033C',(.62,.46,.36),2); koyu=acg('koyu','Leather033A',(.55,.42,.36),2); pul=dok('pulderi','pul_deri',PAL[1]); isl=dok('isl','isleme_av',PAL[5]); kurk=kurk_doku('kurk_tilki',*PAL[2],tohum=12); kil=kurk_doku('kil_kiz',(.02,.013,.010),(.10,.060,.040),tohum=8); tuy=dok('tuy','tuy_koyu'); sac=acg('orgu','Leather026',(1,1,1),1); 
G=Govde(Z,zt=bz,zb=.52,enk=lambda z:.19 if z>bz-.18 else .22 if z>kz else .28,yum=(1.6,2.0)); KW={'Hips':.55,'Spine':.45}
# kısa kaftan: yün gövde, etek, önü çapraz kapanan işlemeli kenar
gov=lambda n:not('Arm' in n or 'Hand' in n or 'Head' in n)
def kab(z0,z1,K,mal,ek,uv,W,agiz=0,T=None,kp=True,n=44):
    T=T or [2*pi*i/n for i in range(n)]; Zs=np.linspace(z0,z1,K); m=len(T); return Z.ag('kaftan',[[G.p(max(z,G.zb),t,ek+agiz*k/(K-1))+V((0,0,min(0,z-G.zb))) for t in T] for k,z in enumerate(Zs)],mal,lambda q,i:(i/n*uv[0],q/(K-1)*uv[1]),W,kp)
yk=lambda p,q,i:Z.yakin(p,8,gov); et=lambda p,q=0,i=0:G.etekW(p,kz-.03,.34,.85)
kab(bz-.165,kz+.01,6,yun,.012,(3,1.2),yk)
for s in(1,-1): T=[s*(.10+(pi-.16)*i/20) for i in range(21)]; T=T if s>0 else T[::-1]; cift(kab(kz+.02,kz-.30,6,yun,.016,(3,1.0),et,.05,T,False,20)); kab(kz-.255,kz-.305,2,isl,.070,(1.4,1),et,.004,T,False,20)
# deri göğüslük: pul sıraları göğüs altından bele
G.pul(pul,ust=bz-.105,h=.056,sat=5,kesik=bz-.17,ek=.004,pl=26,ac=(.92,.95))
# çapraz işlemeli yaka
for a in(0,pi):
    pts=[G.p(bz-.035-.30*f,a+(-.62+1.05*f),.030) for f in np.linspace(0,1,9)]; rs=[]
    for d in(-.022,.022): rs.append([G.p(bz-.035-.30*f+d*.55,a+(-.62+1.05*f)+d*3.4,.031) for f in np.linspace(0,1,9)])
    Z.ag('yaka',rs,isl,lambda q,i:(i/8*1.3,q*.5+.25),yk,False)
# kemer, kese, bıçak
G.kusak(kz+.025,.075,isl,ek=.024,kal=.005,uv=(4,.5),ad='kusak'); G.kusak(kz+.022,.036,deri,ek=.030,kal=.006,uv=(8,.4)); q=G.p(kz+.022,0,.038); Yn=Matrix(((1,0,0),(0,0,-1),(0,1,0))); torna(I,'toka',[(1.0,0),(1.0,.006),(.84,.012),(.78,.007),(.5,.007),(.44,.013),(0,.016)],q,.032,.032,tunc,KW,18,yon=Yn)
percin(I,'kemerp',[(G.p(kz+.022,2*pi*i/22,.037),(math.sin(2*pi*i/22),-math.cos(2*pi*i/22),0)) for i in range(1,22)],.0085,tunc,KW)
for t,b in((1.05,(.036,.044,.020)),(-2.2,(.034,.040,.020))): q=G.p(kz-.035,t,.040); nn=V((math.sin(t),-math.cos(t),0)); kutu(I,'kese',q,(math.cos(t),math.sin(t),0),(0,0,1),nn,b,koyu,{'Hips':.8,('Left' if t>0 else 'Right')+'UpperLeg':.2},.2); percin(I,'kesep',[(q+nn*b[2],nn)],.007,tunc,{'Hips':.8,('Left' if t>0 else 'Right')+'UpperLeg':.2})
q=G.p(kz-.005,-.75,.045); d=V((-.18,-.05,-1)).normalized(); LW={'Hips':.6,'RightUpperLeg':.4}; tel(I,'kin',[q,q+d*.10,q+d*.20,q+d*.215],[(.006,.017),(.006,.016),(.005,.010),(.002,.003)],koyu,LW,8,uv=(.5,1),bas=(.7,-.7,0)); tel(I,'bicaksap',[q-d*.004,q-d*.05,q-d*.095,q-d*.105],[(.008,.010),(.007,.009),(.009,.012),(.004,.006)],tunc,LW,8,uv=(.3,.4),bas=(.7,-.7,0))
# omuz, kol, eldiven
for x,s in(('L','Left'),('R','Right')):
    om,di,bi=I.kem('upperarm01.'+x)[0],I.kem('lowerarm01.'+x)[0],I.kem('wrist.'+x)[0]; sg=1 if x=='L' else -1; U=Uzuv(Z,om,di,(sg*.7,0,.7),enk=.12,s0=-.30)
    wo=lambda t,s=s:(lambda u:{s+'UpperArm':u,s+'Shoulder':1-u})(max(0,min(1,(t+.28)/.42)))
    if x=='L': U.omuzluk(pul,wo,sat=4,s0=-.28,s1=.42,ac=1.9,pl=12,ek=.018,acil=.003,trim=tunc)
    else: U.boru(yun,-.05,.52,wo,ek=.012,agiz=.004,uv=(2,1))
    U.boru(yun,.05,.56,wo,ek=.010,agiz=.003,uv=(2,1)) if x=='L' else None; U.bant(isl,.52,.045,wo,ek=.013,uv=1.5)
    F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.085,s0=-.05,s1=1.1); wk=lambda t,s=s:{s+'LowerArm':1}; F.boru(deri,.22,.98,wk,ek=.008,agiz=.004,uv=(1,1)); [F.bant(koyu,c,.020,wk,ek=.012,uv=2) for c in(.30,.50,.70,.90)]
    dz,ab=I.kem('lowerleg01.'+x)[0],I.kem('foot.'+x)[0]; Bc=Uzuv(Zc,dz,ab,(0,-1,0),enk=.12,s0=-.12,s1=1.0); wb=lambda t,s=s:{s+'LowerLeg':1}; [Bc.bant(koyu,c,.026,wb,ek=.008,uv=2) for c in(.42,.60,.78)]
# tilki kürkü yaka ve şapka
hc=B.c+V((0,0,.026)); rx,ry=B.rx,B.ry; ky=Tutam()
for sira,(ex,ey,z,b) in enumerate(((.165,.115,bz-.055,.060),(.135,.100,bz-.030,.060),(.105,.082,bz-.004,.055))):
    for i in range(60):
        t=2*pi*i/60+sira*.05; d=V((math.sin(t),-math.cos(t),0)); q=V((d.x*ex,.010+d.y*ey,z)); h=Z.bvh.find_nearest(q)
        if h[0] is None: continue
        nn=h[1]; q=h[0]+nn*(.014+.008*sira); ky.ek(q,d*.8+nn*.45+V((random.uniform(-.25,.25),random.uniform(-.25,.25),-.25)),b*random.uniform(.75,1.3),.027,Z.yakin(q,6,lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder')),asagi=.75,kat=3,dis=nn)
torna(I,'kulah',[(1.10,-.010),(1.12,.0),(1.10,.030),(1.00,.064),(.80,.100),(.54,.132),(.28,.156),(.10,.170),(0,.174)],hc,rx,ry,yun,B.W,24,uv=(3,1)); torna(I,'kulahserit',[(1.125,.022),(1.13,.026),(1.09,.050),(1.075,.052)],hc,rx,ry,isl,B.W,28,uv=(3,.6))
for i in range(80):
    for s in(0,1): t=2*pi*(i+s*.5)/80; d=V((math.sin(t),-math.cos(t),0)); ky.ek(hc+V((d.x*rx*1.12,d.y*ry*1.12,-.004+.024*s)),d*.6+V((random.uniform(-.3,.3),random.uniform(-.3,.3),.5-1.0*(1-s))),random.uniform(.030,.046),.020,B.W,asagi=.35,kat=3,dis=d)
ky.bitir(I,'kurk',kurk,Z,.72); q=hc+V((0,-ry*1.02-.012,.060)); torna(I,'alinlik',[(1,-.004),(1,.005),(.84,.009),(.78,.005),(.4,.005),(.34,.010),(0,.013)],q,.020,.020,tunc,B.W,14,yon=Yn)
yt=Tutam(); [yt.tuy(hc+V((-rx*.85,.02+.012*i,.045)),(-.35-.15*i,.55,1.0),.20-.02*i,.034,B.W,asagi=.25,kat=3,dis=(-1,-.3,.2)) for i in range(3)]; cift(yt.bitir(I,'tuy2',tuy))
# saç: iki örgü önde, ense saçı; kaş, kirpik
sk=Tutam(); B.kas(sk,kal=.0042,boy=.010,yuk=.019,ic=.014,n=12)
for s in(-1,1):
    for i in range(34): a=random.uniform(.9,3.14); d=V((s*math.sin(a),-math.cos(a),0)); sk.ek(hc+V((d.x*rx*1.0,d.y*ry*1.0,-.010-random.random()*.02)),V((d.x*.12,d.y*.10,-1)),random.uniform(.10,.16),.022,{'Head':.8,'Neck':.2},asagi=.3,kat=3,dis=d)
    p0=hc+V((s*rx*.98,-.012,-.035)); yol=[p0,V((s*.082,-.035,B.agiz-.03)),V((s*.088,-.070,bz+.005)),V((s*.085,-.115,bz-.06)),None,None,None,None]
    for j,z in enumerate((bz-.13,bz-.20,bz-.27,bz-.33)): yol[4+j]=G.p(z,s*.55,.042)
    L=[yol[0]]; 
    for a,b in zip(yol,yol[1:]): m=max(1,int((b-a).length/.017)); L+=[a.lerp(b,(k+1)/m) for k in range(m)]
    N=len(L); 
    def oW(p): u=max(0,min(1,(p.z-(bz-.02))/(hc.z-.05-bz))); return {'Head':u,'Chest':1-u}
    for faz in(0,1,2):
        c=[]; 
        for k,p in enumerate(L): f=k*.95+faz*2*pi/3; c.append(p+V((math.cos(f)*.0085,-.4*math.cos(f)*.004+math.sin(2*f)*.0055,0)))
        tel(I,'orgu',c,[.0092*(1 if k<N-4 else .7) for k in range(N)],mal_yap('orgum',DK+'kil_kiz_r.png',rough=.6) if 'orgum' not in bpy.data.materials else bpy.data.materials['orgum'],oW,5,uv=(.4,6))
    torna(I,'orguhalka',[(1,-.012),(1.15,-.008),(1.15,.008),(1,.012)],L[-3],.017,.017,tunc,{'Chest':1},10,uv=(1,.3)); [sk.ek(L[-1],V((random.uniform(-.2,.2),random.uniform(-.2,.2),-1)),.055,.010,{'Chest':1},asagi=.1,kat=2,dis=(0,-1,0)) for _ in range(12)]
sk.bitir(I,'kil',kil)
# sadak: sağ omuz arkasında, oklar
bas_=V((-.105,.150,bz-.02)); son_=V((.070,.165,bz-.44)); ek_=(bas_-son_).normalized(); xe=ek_.orthogonal().normalized(); xe=V((1,0,0))-ek_*ek_.x; xe.normalize(); ye=ek_.cross(xe); yon=Matrix((xe,ye,ek_)).transposed(); SW={'Chest':.85,'Spine':.15}; Ls=(bas_-son_).length
torna(I,'sadak',[(0,0),(.72,.0),(.80,.012),(.92,Ls*.5),(1.0,Ls-.02),(1.06,Ls-.02),(1.06,Ls),(.90,Ls),(.86,Ls-.05)],son_,.056,.046,deri,SW,16,uv=(2,2),yon=yon); [torna(I,'sadakb',[(1.0,-g),(1.08,-g*.8),(1.08,g*.8),(1.0,g)],son_+ek_*h,.056*o_,.046*o_,m,SW,16,uv=(3,.4),yon=yon) for h,g,o_,m in((Ls-.075,.030,.99,isl),(Ls*.30,.014,.90,tunc),(.03,.014,.84,tunc))]
ok=Tutam()
for i in range(9):
    a=2*pi*i/9*2.4; r=.012+.026*(i/9); p=son_+ek_*(Ls-.03)+xe*math.cos(a)*r+ye*math.sin(a)*r*.8; d=(ek_+xe*random.uniform(-.05,.05)+ye*random.uniform(-.05,.05)).normalized(); b=random.uniform(.13,.18); tel(I,'ok',[p,p+d*b],.0032,koyu,SW,4,uv=(.1,1)); [ok.tuy(p+d*(b-.075),d+(xe*math.cos(q)+ye*math.sin(q))*.10,.075,.026,SW,asagi=0,kat=2,dis=ek_.cross(xe*math.cos(q)+ye*math.sin(q))) for q in(a,a+2.09,a+4.18)]
cift(ok.bitir(I,'tuy4',tuy))
tel(I,'askı',[G.p(bz-.02,2.45,.03),G.p(bz+.002,-2.2+2*pi,.03)][:0] or [G.p(bz-.05-.34*f,(-2.35+2.6*0)+(-.25+2.75*f) if False else -1.05+1.75*f,.036) for f in np.linspace(0,1,10)],[(.004,.013)]*10,koyu,lambda p:Z.yakin(p,6,gov),6,uv=(.3,3),bas=(0,0,1))
# T duruşu ve yay (sol elde)
buda(tun,lambda c:c.z<kz-.02 and abs(c.x)<.30)
A=tpoz(I,1.76); el=avuc(A,'Left'); LW={'LeftHand':1}; print('EL',el); kab_=lambda y,x=0,z=0:V((el.x+x,el.y-y,el.z+z))
# bileşik yay: kabza elde, kollar öne-arkaya; sırtı dışa (+x) bakar, uçlar geri kıvrık
yol=[];kal=[]
for s in np.linspace(-1,1,33):
    a=abs(s); y=.58*math.sin(a*1.32)/math.sin(1.32)*(1 if s>0 else -1); x=.030-.215*a**1.7+.17*max(0,(a-.70)/.30)**1.6; yol.append(kab_(y,x)); kal.append((.0125*(1-.45*a)+.004*math.exp(-(a/.09)**2),.0185*(1-.35*a)-.004*math.exp(-(a/.09)**2)))
boy=mal_yap('yaymal',DK+'isleme_av_r.png',DK+'isleme_av_n.png',rough=.5); agac=acg('agac','PaintedWood008C',(.50,.28,.17),1.2,rough=.45)
tel(I,'Silah_yay',yol,kal,agac,LW,8,uv=(.5,6),bas=(1,0,0)); tel(I,'Silah_kabza',[kab_(y,.030) for y in(-.062,-.03,0,.03,.062)],[(.0165,.0195),(.0150,.0180),(.0155,.0185),(.0150,.0180),(.0165,.0195)],deri,LW,10,uv=(.6,.8),bas=(1,0,0))
for i0,i1 in((5,8),(24,27)): tel(I,'Silah_sar',yol[i0:i1+1],[(k[0]+.0022,k[1]+.0022) for k in kal[i0:i1+1]],isl,LW,8,uv=(.4,.5),bas=(1,0,0))
for i0 in(1,30): tel(I,'Silah_uc',yol[i0:i0+2],[(k[0]+.0025,k[1]+.0025) for k in kal[i0:i0+2]],tunc,LW,8,uv=(.4,.1),bas=(1,0,0))
tel(I,'Silah_kiris',[yol[0].lerp(yol[-1],f)+V((-.004,0,0)) for f in(0,.5,1)],.0024,acg('kiris','Fabric066',(.85,.80,.68),1),LW,4,uv=(.1,2))
print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'esya' in sys.argv:
    from esya2 import ciz; ciz(I,'avci',acg('eldiven','Leather033A',(.42,.33,.28),2)); sys.exit()
if 'ham' not in sys.argv: bitir(I,'avci',('beden','rehman','toigo','cultura'),{'beden':3600,'culturalibre_male_boots':1400,'rehmanpolanski_viking_tunic':900,'toigo_harem_pants':1200,'goz':120},['kurk','tuy','kil'],{'beden':1.5,'toigo':.7,'orgu':.8})
sahne()
poz(A,{'LeftUpperArm':(0,62,0),'RightUpperArm':(0,-60,0)}); poz(A,{'LeftLowerArm':(-60,0,-10),'RightLowerArm':(-35,0,0),'Head':(0,0,8),'LeftUpperLeg':(-14,0,0),'RightUpperLeg':(12,0,0),'LeftLowerLeg':(10,0,0)})
cek('/tmp/mh/th/a3a.png',.45,4.3,.90); cek('/tmp/mh/th/a3b.png',2.6,4.3,.90); cek('/tmp/mh/th/a3c.png',.25,1.7,1.45)
