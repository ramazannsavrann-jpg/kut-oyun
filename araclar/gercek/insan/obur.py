import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(41); U='expression/units/caucasian/'
lr=lambda ad,k:[(ad.replace('#',x),k) for x in 'lr']
I=Insan([(M+'caucasian-male-old',.7),(M+'asian-male-old',.3),(M+'universal-male-old-minmuscle-minweight',.8),(M+'universal-male-young-averagemuscle-minweight',.35),(M+'height/male-old-minmuscle-minweight-maxheight',.4),(U+'mouth-open',1.15),(U+'mouth-retraction',.7),('mouth/mouth-scale-horiz-incr',1),('mouth/mouth-upperlip-volume-decr',1),('mouth/mouth-lowerlip-volume-decr',1),('nose/nose-scale-vert-decr',.9),('nose/nose-volume-decr',1),('nose/nose-compression-compress',.8),('head/head-scale-vert-incr',.5),('chin/chin-triangle',.7),('chin/chin-prominent-incr',.5),('neck/neck-trans-forward',.9),('torso/torso-scale-depth-decr',.3),('stomach/stomach-pregnant-incr',.55),('eyebrows/eyebrows-angle-down',1)]+lr('ears/#-ear-scale-incr',.9)+lr('ears/#-ear-shape-pointed',1)+lr('armslegs/#-upperarm-scale-vert-incr',.9)+lr('armslegs/#-lowerarm-scale-vert-incr',1)+lr('armslegs/#-hand-scale-incr',.9)+lr('armslegs/#-hand-fingers-length-incr',1)+lr('cheek/#-cheek-volume-decr',1)+lr('cheek/#-cheek-bones-incr',1)+lr('armslegs/#-foot-scale-incr',.6))
[yumruk(I,q,g=(.30,.45,.40),bas=.2) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=glob.glob(R+'x/sys/skins/old_caucasian_male/*diffuse*.png')[0]; bed=I.beden(deri('ten',S,(.27,.33,.37),(.030,.045,.065),.50)); B=Bas(I,bed); Z=Zirh(I,[bed]); k=lambda n,j=0:I.kem(n)[j]; bz=k('neck01').z; kz=k('upperleg01.L').z+.06; print('TEPE',B.tepe,'agiz',B.agiz,'kalca',kz)
kemik=mal_yap('kemik',renk=(.62,.55,.42),rough=.45); koyuk=mal_yap('pence',renk=(.055,.045,.04),rough=.3); demir=acg('demir','Metal024',(.42,.36,.32),1.5); bez=acg('bez','Fabric045',(.20,.155,.115),3,rough=.97); bez2=acg('bez2','Fabric066',(.34,.30,.24),3,rough=.97); kil=kurk_doku('kil_obur',(.30,.32,.33),(.70,.74,.76),tohum=17,kok=.8); ici=mal_yap('ici',renk=(.10,.012,.014),rough=.35)
G=Govde(Z,zt=bz,zb=max(.45,kz-.46),enk=lambda z:.26,yum=(1.4,1.6)); et=lambda p:G.etekW(p,kz-.04,.30,.85)
# dişler: açık ağızda iki sıra sivri diş; ağız içi koyu
zu,za,on=bosluk(B)
for s in(-1,1):
    for i in range(5):
        x=s*(.004+.0068*i); q,_=B.yuz(x,zu+.004-.0009*i**1.5)
        if q: b=(.017,.013,.026,.015,.012)[i]; tel(I,'dis',[q+V((0,.010,.006)),q+V((0,.003,-b*.45)),q+V((0,.004,-b))],[.0048,.0038,.0007],kemik,B.W,5,uv=(.1,.1))
        q,_=B.yuz(x*.92,za-.004+.0009*i**1.5)
        if q: b=(.012,.015,.022,.012,.010)[i]; tel(I,'dis',[q+V((0,.013,-.006)),q+V((0,.004,b*.45)),q+V((0,.004,b))],[.0046,.0036,.0007],kemik,B.W,5,uv=(.1,.1))
torna(I,'agizici',[(0,-.02),(1,-.012),(1,.012),(0,.02)],V((0,on+.050,(zu+za)/2)),.028,.020,ici,B.W,8)
# göz: buz mavisi ışıltı, derin çukur
kor=mal_yap('asakor',renk=(.4,.8,1),rough=.2)
for x in 'LR': c=k('eye.'+x); torna(I,'Kor',[(0,-.013),(.8,-.008),(1,0),(.8,.008),(0,.013)],c+V((0,-.004,0)),.0125,.0125,kor,B.W,8)
# pençeler
for x,s in(('L','Left'),('R','Right')):
    for f in range(1,6): a,b=I.kem(f'finger{f}-3.{x}'); d=(b-a).normalized(); L_=.052 if f>1 else .038; dn=V((0,0,-1)); tel(I,'pence',[b-d*.010,b+d*L_*.5+dn*.002,b+d*L_+dn*.014],[.0078,.0056,.0008],koyuk,{s+'Hand':1},6,uv=(.2,.3))
    for f in range(1,6): a,b=I.kem(f'toe{f}-{2 if f==1 else 3}.{x}'); d=V((b-a)[:]); d.z*=.3; d.normalize(); tel(I,'pence',[b-d*.006,b+d*.016,b+d*.030+V((0,0,-.008))],[.0065,.0046,.0008],koyuk,{s+'Toes':1},5,uv=(.2,.2))
# sırt dikenleri
for i in range(11):
    z=bz+.02-i*(bz-kz)/10.5; h=Z.bvh.ray_cast(V((0,.6,z)),V((0,-1,0)),.8)
    if h[0]: b=.050+.040*math.sin(pi*i/10); y=(h[1]+V((0,0,.55))).normalized(); w=Z.yakin(h[0],5); tel(I,'diken',[h[0]-y*.012,h[0]+y*b*.5,h[0]+y*b+V((0,0,-.012))],[.0125,.0085,.0010],kemik,w,6,uv=(.2,.4))
# yırtık bez, ip kemer, kemik parçaları
G.kusak(kz-.005,.045,bez2,ek=.012,kal=.012,uv=(9,.5),n=20); 
for i in range(19):
    t=2*pi*i/19; on=abs(math.sin(t)); boy=random.uniform(.20,.42)*(1.15-.45*on); gg=.22; m=(bez,bez2)[i%3==0]; Zs=[kz-.01-boy*q/3 for q in range(4)]; rs=[[G.p(max(z,G.zb),t+d*(1-.18*j),.014+.008*(i%2)+.010*j)+V((0,0,min(0,z-G.zb))) for d in(-gg,0,gg)] for j,z in enumerate(Zs)]; rs[-1][0].z+=random.uniform(.0,.07); rs[-1][2].z+=random.uniform(.0,.07); cift(Z.ag('bez',rs,m,lambda q,i:(i*.2,q*.3),lambda p,q,i:et(p),False))
for t in(-.5,.35,1.2,-1.4): q=G.p(kz-.03,t,.030); d=V((math.sin(t)*.2,-.1,-1)).normalized(); w=et(q); tel(I,'kemik',[q,q+d*.012,q+d*.05,q+d*.088,q+d*.10],[.011,.006,.005,.006,.011],kemik,w,6,uv=(.2,.4))
# bilek sargısı, kopuk zincirli pranga
for x,s in(('L','Left'),('R','Right')):
    di,bi=k('lowerarm01.'+x),k('wrist.'+x); sg=1 if x=='L' else -1; F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.08,s0=-.05,s1=1.1,N=20,K=14); wk=lambda t,s=s:{s+'LowerArm':1}; [F.bant(bez2,c,.034,wk,ek=.004,uv=2,n=12) for c in(.50,.62,.73)]; F.bant(demir,.90,.055,wk,ek=.012,kal=.009,uv=2,n=14)
    q=F.p(.90,pi,.022); d=V((0,0,-1)); w={s+'LowerArm':1}
    for j in range(5 if x=='L' else 3):
        c=q+d*(.016+.026*j); a=j%2; tel(I,'zincir',[c+V(((math.cos(2*pi*u/6)*.010)*(1-a),(math.cos(2*pi*u/6)*.010)*a,math.sin(2*pi*u/6)*.017)) for u in range(6)],.0034,demir,w,4,uv=(.1,.4),kapali=True)
    dz,ab=k('lowerleg01.'+x),k('foot.'+x); Bc=Uzuv(Z,dz,ab,(0,-1,0),enk=.10,s0=-.12,s1=1.05,N=20,K=14); [Bc.bant(bez2,c,.04,lambda t,s=s:{s+'LowerLeg':1},ek=.004,uv=2,n=12) for c in(.62,.74,.86)]
# seyrek uzun ak saç
sk=Tutam(); hc=B.c
for i in range(46): a=random.uniform(.8,2*pi-.8); d=V((math.sin(a),-math.cos(a),0)); p=hc+V((d.x*B.rx*.93,d.y*B.ry*.93,random.uniform(.0,.045))); h=B.Z.bvh.find_nearest(p); sk.ek(h[0],h[1]*.16+V((0,.10,-.6)),random.uniform(.16,.30),.016,{'Head':.75,'Neck':.25},asagi=.7,kat=3,dis=h[1])
cift(sk.bitir(I,'kil',kil))
A=tpoz(I,1.95); print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'ham' not in sys.argv: bitir(I,'obur',('beden',),{'beden':4300},['kil'],{'beden':1.3},N=1024,ozel=('Kor',))
sahne()
poz(A,{'LeftUpperArm':(0,55,0),'RightUpperArm':(0,-55,0),'Chest':(14,0,0),'Head':(-10,0,0)}); poz(A,{'LeftLowerArm':(-40,0,-10),'RightLowerArm':(-55,0,0),'LeftUpperLeg':(-24,0,0),'RightUpperLeg':(10,0,0),'LeftLowerLeg':(26,0,0),'RightLowerLeg':(14,0,0)})
cek('/tmp/mh/th/u3a.png',.45,4.6,.95); cek('/tmp/mh/th/u3b.png',2.6,4.6,.95); cek('/tmp/mh/th/u3c.png',.25,1.7,1.62)
