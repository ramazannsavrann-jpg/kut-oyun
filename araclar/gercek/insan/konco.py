import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(51); U='expression/units/caucasian/'
lr=lambda ad,k:[(ad.replace('#',x),k) for x in 'lr']
I=Insan([(M+'caucasian-male-old',.5),(M+'african-male-old',.5),(M+'universal-male-young-maxmuscle-maxweight',.8),(M+'universal-male-old-maxmuscle-averageweight',.3),('armslegs/upperlegs-height-decr',1),('armslegs/lowerlegs-height-decr',.9),(U+'mouth-open',.55),(U+'mouth-retraction',.8),('mouth/mouth-scale-horiz-incr',1),('nose/nose-scale-horiz-incr',1),('nose/nose-flaring-incr',1),('nose/nose-compression-compress',.9),('nose/nose-point-up',1),('head/head-square',.6),('head/head-back-scale-depth-incr',.6),('head/head-scale-horiz-incr',.6),('chin/chin-prognathism-incr',1),('chin/chin-width-incr',1),('neck/neck-trans-forward',1),('neck/neck-scale-vert-decr',1),('neck/neck-scale-horiz-incr',1),('torso/torso-scale-horiz-incr',1),('torso/torso-vshape-incr',.6),('torso/torso-muscle-pectoral-incr',.8),('eyebrows/eyebrows-trans-forward',1),('eyebrows/eyebrows-trans-down',1),('eyebrows/eyebrows-angle-down',1)]+lr('armslegs/#-upperarm-scale-vert-incr',1)+lr('armslegs/#-lowerarm-scale-vert-incr',1)+lr('armslegs/#-hand-scale-incr',1)+lr('armslegs/#-foot-scale-incr',1)+lr('ears/#-ear-scale-incr',1)+lr('ears/#-ear-shape-pointed',1)+lr('armslegs/#-lowerarm-fat-incr',.6))
[yumruk(I,q,g=(.55,.6,.45),bas=.35) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=glob.glob(R+'x/sys/skins/old_african_male/*diffuse*.png')[0]; bed=I.beden(deri('ten',S,(.24,.17,.135),(.035,.026,.024),.25)); B=Bas(I,bed); Z=Zirh(I,[bed]); k=lambda n,j=0:I.kem(n)[j]; bz=k('neck01').z; kz=k('upperleg01.L').z+.07; print('TEPE',B.tepe,'agiz',B.agiz,'goz',B.goz,'boyun',bz,'kalca',kz)
koyu=kurk_doku('konco_koyu',(.040,.032,.028),(.26,.21,.175),tohum=31,kok=.75); kir=kurk_doku('konco_kir',(.10,.085,.075),(.66,.66,.68),tohum=32,kok=.75); boynuz=acg('boynuz','Leather026',(1,1,1),1,rough=.5,norm=.8); bb=boynuz.node_tree.nodes['Principled BSDF']; [boynuz.node_tree.links.remove(l) for l in list(bb.inputs['Base Color'].links)]; bb.inputs['Base Color'].default_value=(.115,.092,.072,1)
dis=mal_yap('dis',renk=(.70,.60,.40),rough=.35); pence=mal_yap('pence',renk=(.050,.042,.038),rough=.3); tunc=acg('tunc','Metal017',(1.2,.86,.52),1.5); deri_=acg('deri','Leather033A',(.45,.33,.27),2); ip=acg('ip','Fabric045',(.42,.33,.21),4,rough=.95); post=acg('post','Leather033C',(.42,.30,.23),1.5); kemik=mal_yap('kemik',renk=(.66,.58,.44),rough=.45); kor=mal_yap('asakor',renk=(1,.3,.05),rough=.2)
G=Govde(Z,zt=bz-.01,zb=max(.35,kz-.42),enk=lambda z:.32 if z>bz-.2 else .36,yum=(1.6,2.0)); et=lambda p:G.etekW(p,kz-.04,.30,.85)
# kürk: bütün gövde; yüz, avuç, taban ve göğüs ortası açık
ts=Tutam(); tk=Tutam(); m=bed.data; m.calc_loop_triangles(); L=m.loop_triangles; hz=k('head').z
def olc(p,n,w):
    b=max(w,key=w.get)
    if b=='Head':
        if p.y<B.c.y+.015 and p.z<B.goz+.045: return (0,0,0) if p.z>B.agiz-.035 or abs(p.x)<.035 else (.10,.040,1.6)
        return .085,.042,1.7
    if b.endswith('Hand') or b.endswith('Toes'): return 0,0,0
    if b.endswith('Foot'): return (.075,.045,1.2) if p.z>.075 else (0,0,0)
    if b in('Chest','Spine') and n.y<-.55 and abs(p.x)<.115 and p.z>kz+.10: return 0,0,0
    if b.endswith('LowerArm'): return .125,.055,1.5
    if b.endswith('UpperArm') or b.endswith('Shoulder'): return .120,.060,1.35
    if b.endswith('LowerLeg'): return .115,.056,1.35
    if b=='Chest' or b=='Neck': return .125,.062,1.45
    return .100,.062,1.0
ag=np.zeros(len(L)); W_=[None]*len(L); gi={g.index:g.name for g in bed.vertex_groups}
for i,t in enumerate(L):
    p=sum((m.vertices[j].co for j in t.vertices),V())/3; w={}
    for j in t.vertices:
        for q in m.vertices[j].groups: w[gi[q.group]]=w.get(gi[q.group],0)+q.weight/3
    W_[i]=w; ag[i]=t.area*olc(p,t.normal,w)[2]
rs=np.random.RandomState(9); 
for i in rs.choice(len(L),1450,p=ag/ag.sum()):
    t=L[i]; u=rs.dirichlet((1,1,1)); p=sum((m.vertices[j].co*float(q) for j,q in zip(t.vertices,u)),V()); nn=t.normal.copy(); w=W_[i]; b,en,_=olc(p,nn,w)
    if b==0: continue
    bk=max(w,key=w.get); s=1 if p.x>0 else -1; y=V((0,.10,-1)); 
    if 'Arm' in bk: x='L' if s>0 else 'R'; a_=k(('upperarm01.' if 'Upper' in bk else 'lowerarm01.')+x); c_=k(('lowerarm01.' if 'Upper' in bk else 'wrist.')+x); y=(c_-a_).normalized()+V((0,.25,-.55))
    if bk=='Head': y=V((s*.25*(abs(p.x)>.03),.75 if p.z>B.goz+.03 else .25,-.35 if p.z<B.goz+.08 else .15))
    y+=V((random.uniform(-.22,.22),random.uniform(-.18,.18),random.uniform(-.15,.15))); y=(y-nn*y.dot(nn)).normalized()+nn*(.30 if bk in('Head','Chest','Neck') else .22); kr=random.random()<(.55 if nn.z>.25 or bk in('LeftLowerArm','RightLowerArm','Head') else .20)
    (tk if kr else ts).ek(p+nn*.002,y,b*random.uniform(.75,1.4),en*random.uniform(.8,1.2),w,asagi=.45,kat=2,dis=nn)
ts.bitir(I,'kurk',koyu,Z,.85); tk.bitir(I,'kirkurk',kir,Z,.85)
# boynuzlar: kalın, geriye sonra öne kıvrılır, boğumlu
hc=B.c
for s in(-1,1):
    a0=hc+V((s*B.rx*.70,.010,.040)); N=[]; 
    for j in range(19): f=j/18; q=f*3.9; r=.155*(1-.30*f); N.append(a0+V((s*(.030+.150*f**.9+.02*math.sin(q)),.085*math.sin(q)*1.25+.02*f-.015,.105*(1-math.cos(q))*(1-.35*f)+.015)))
    tel(I,'boynuz',N,[.034*(1-f/18*.90)*(1+.09*(f%2)) for f in range(19)],boynuz,B.W,9,uv=(1,6))
# dişler: alt çeneden iki iri azı, aralarda küçük
zu,za,on=bosluk(B)
for s in(-1,1):
    for x,b,r in((.030,.060,.0100),(.020,.020,.0058),(.0105,.017,.0055),(.003,.014,.0050)):
        q,_=B.yuz(s*x,za-.003); 
        if q: tel(I,'dis',[q+V((0,.012,-.010)),q+V((s*b*.06,-.004,b*.5)),q+V((s*b*.10,.004,b))],[r,r*.8,.0010],dis,B.W,6,uv=(.1,.2))
    for x,b,r in((.024,.030,.0070),(.014,.016,.0055),(.005,.014,.0055)):
        q,_=B.yuz(s*x,zu+.003)
        if q: tel(I,'dis',[q+V((0,.012,.006)),q+V((0,.002,-b*.5)),q+V((0,.004,-b))],[r,r*.8,.0010],dis,B.W,6,uv=(.1,.2))
for x in 'LR': c=k('eye.'+x); torna(I,'Kor',[(0,-.013),(.8,-.008),(1,0),(.8,.008),(0,.013)],c+V((0,-.003,0)),.0125,.0125,kor,B.W,8)
# burun halkası, pençeler
q,_=B.yuz(0,B.agiz+.030); tel(I,'burunhalka',[q+V((math.cos(2*pi*u/12)*.019,-.006,math.sin(2*pi*u/12)*.019-.012)) for u in range(12)],.0036,tunc,B.W,6,uv=(.2,1),kapali=True)
for x,s in(('L','Left'),('R','Right')):
    for f in range(1,6): a,b=I.kem(f'finger{f}-3.{x}'); d=(b-a).normalized(); L_=.062; tel(I,'pence',[b-d*.012,b+d*L_*.45+V((0,0,-.002)),b+d*L_+V((0,0,-.022))],[.0125,.0090,.0010],pence,{s+'Hand':1},6,uv=(.2,.3))
    for f in range(1,6): a,b=I.kem(f'toe{f}-{2 if f==1 else 3}.{x}'); d=V((b-a)[:]); d.z*=.3; d.normalize(); tel(I,'pence',[b-d*.010,b+d*.024,b+d*.046+V((0,0,-.014))],[.0115,.0080,.0010],pence,{s+'Toes':1},6,uv=(.2,.2))
# post peştamal, halat kuşak, iri çanlar, kurt kafatasları yerine kemik ve çan dizisi
G.kusak(kz+.005,.085,deri_,ek=.030,kal=.014,uv=(9,.7),n=28)
for j in range(3): tel(I,'halat',[G.p(kz+.030-.026*j+.006*math.sin(3*2*pi*u/36+j),2*pi*u/36,.052) for u in range(36)],.0105,ip,{'Hips':.6,'Spine':.4},6,uv=(.5,26),kapali=True)
for i in range(15):
    t=2*pi*i/15; on_=abs(math.sin(t)); boy=random.uniform(.26,.40)*(1.1-.25*on_); gg=.28; Zs=[kz-.01-boy*q/3 for q in range(4)]; rs_=[[G.p(max(z,G.zb),t+d*(1-.12*j),.040+.010*(i%2)+.012*j)+V((0,0,min(0,z-G.zb))) for d in(-gg,0,gg)] for j,z in enumerate(Zs)]; rs_[-1][0].z+=random.uniform(0,.07); rs_[-1][2].z+=random.uniform(0,.07); cift(Z.ag('bez',rs_,(post,deri_)[i%2],lambda q,i:(i*.25,q*.3),lambda p,q,i:et(p),False))
for i,t in enumerate((-.95,-.48,0,.48,.95,2.4,-2.4)):
    b=(.050,.060,.072,.060,.050,.055,.055)[i]; q=G.p(kz-.045,t,.075+b*.35); torna(I,'can',[(0,.62*b/.06*.06),(.35,.058*b/.06),(.62,.045*b/.06),(.80,.0),(.98,-.050*b/.06),(1.10,-.062*b/.06),(1.0,-.060*b/.06),(.80,-.030*b/.06)],q,b*.62,b*.52,tunc,et(q),12,uv=(2,1)); tel(I,'canbag',[q+V((0,0,.055*b/.06)),G.p(kz+.0,t,.060)],.006,ip,et(q),5,uv=(.2,.5)); torna(I,'candil',[(0,.012),(1,0),(0,-.012)],q+V((0,0,-.066*b/.06)),.011,.011,tunc,et(q),6)
# boyunda kemik gerdanlık
for i in range(13):
    t=-1.15+2.3*i/12; z=bz-.075-.085*math.cos(t/1.15*pi/2); q=G.p(z,t,.030); b=.055+.035*math.cos(t/1.15*pi/2); d=V((math.sin(t)*.12,-.10,-1)).normalized(); gW=Z.yakin(q,6,lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder')); tel(I,'kemik',[q,q+d*b*.35,q+d*b*.75,q+d*b],[.0110,.0085,.0070,.0012],(kemik,dis)[i%2],gW,6,uv=(.2,.4))
tel(I,'ipl',[G.p(bz-.070-.085*math.cos(t/1.15*pi/2),t,.032) for t in np.linspace(-1.35,1.35,15)],.007,ip,{'Chest':1},5,uv=(.2,6))
A=tpoz(I,3.05); print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'ham' not in sys.argv: bitir(I,'konco',('beden',),{'beden':5200},['kurk','kirkurk'],{'beden':1.3},ozel=('Kor',))
sahne(); z=bpy.data.objects['zemin']
for l in bpy.data.objects:
    if l.type=='LIGHT': l.location*=1.6; l.data.energy*=2.6; l.data.size*=1.6
poz(A,{'LeftUpperArm':(0,50,0),'RightUpperArm':(0,-50,0),'Chest':(12,0,0),'Head':(-10,0,0)}); poz(A,{'LeftLowerArm':(-35,0,-10),'RightLowerArm':(-45,0,0),'LeftUpperLeg':(-20,0,0),'RightUpperLeg':(10,0,0),'LeftLowerLeg':(22,0,0),'RightLowerLeg':(10,0,0)})
cek('/tmp/mh/th/n3a.png',.45,7.6,1.45); cek('/tmp/mh/th/n3b.png',2.6,7.6,1.45); cek('/tmp/mh/th/n3c.png',.25,3.0,2.45)
