import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
temiz(); M='macrodetails/'; random.seed(3)
I=Insan([(M+'caucasian-male-young',.55),(M+'asian-male-young',.45),(M+'universal-male-young-maxmuscle-averageweight',.9),(M+'universal-male-young-averagemuscle-averageweight',.1),(M+'proportions/male-young-maxmuscle-averageweight-idealproportions',.9),('chin/chin-jaw-drop-decr',.3),('chin/chin-width-incr',.5),('chin/chin-prominent-incr',.4),('head/head-square',.45),('eyebrows/eyebrows-trans-down',.5),('nose/nose-hump-incr',.5),('nose/nose-scale-horiz-incr',.2),('neck/neck-scale-horiz-incr',.5),('torso/torso-vshape-incr',.4),('torso/torso-scale-horiz-incr',.25)])
[yumruk(I,q) for q in 'LR']; I.X[:,1]-=dunya(I.X[:13380])[:,2].min()*10
S=R+'x/sys/skins/middleage_asian_male/middleage_lightskinned_male_diffuse2.png'
tun=I.giy('rehmanpolanski_viking_tunic'); pan=I.giy('rehmanpolanski_viking_pants'); ciz=I.giy('rehmanpolanski_viking_boots'); goz(I); bed=I.beden(mal_yap('ten',S,rough=.5,renk=(.95,.76,.62))); Z=Zirh(I,[tun,bed,pan]); Zc=Zirh(I,[ciz,pan]); G=Govde(Z)
celik=dok('pul','pul_celik'); tunc=acg('tunc','Metal048C',(.62,.42,.24),2); demir=acg('demir','Metal024',(.8,.82,.88),1.5); deri=acg('deri','Leather033C',(.5,.38,.30),2); kizil=acg('kizil','Fabric045',(.40,.045,.04),3,rough=.95); zincir=acg('zincir','Chainmail004',(.40,.41,.45),1); serit=dok('seritm','serit'); kurk=kurk_doku('kurk_koyu',(.06,.042,.03),(.50,.38,.27)); yele=kurk_doku('yele',(.22,.02,.015),(.62,.07,.05),tohum=5)
G.pul(celik); G.etek(celik,ust=.955,sat=5)
# ön kumaş ve kenar şeridi
n=8; Zs=[.95,.86,.76,.66,.565]; T=[-.21+.42*i/n for i in range(n+1)]
def onW(p): u=max(0,min(1,(.93-p.z)/.4))*.38; return {'Hips':1-u,'LeftUpperLeg':u*(.5+p.x*2.5),'RightUpperLeg':u*(.5-p.x*2.5)}
for a in(0,pi): cift(Z.ag('onluk',[[G.p(max(z,.62),a+t*(1-.05*k),.020+.010*k)+V((0,0,min(0,z-.62))) for t in T] for k,z in enumerate(Zs)],kizil,lambda q,i:(i/n*.6,q*.4),lambda p,q,i:onW(p),False)); Z.ag('onserit',[[G.p(.62,a+t*.8,.057+e)+V((0,0,d)) for t in T] for d,e in((-.030,.0),(-.030,.004),(-.058,.005),(-.058,.0))],tunc,lambda q,i:(i/n,q*.1),lambda p,q,i:onW(p),False)
# kemer
G.kusak(.975,.062,deri,ek=.032,kal=.008); G.kusak(.975+.033,.009,tunc,ek=.036,kal=.010,uv=(6,.1)); G.kusak(.975-.033,.009,tunc,ek=.036,kal=.010,uv=(6,.1)); HW={'Hips':.6,'Spine':.4}
for i in range(18):
    t=2*pi*i/18; 
    if i==0: continue
    q=G.p(.975,t,.044); nn=V((math.sin(t),-math.cos(t),0)); kutu(I,'plaka',q,(math.cos(t),math.sin(t),0),(0,0,1),nn,(.015,.019,.006),tunc,HW,.3)
q=G.p(.975,0,.044); torna(I,'toka',[(1.0,0),(1.0,.008),(.86,.014),(.80,.010),(.55,.010),(.50,.018),(.25,.024),(0,.026)],q,.040,.040,tunc,HW,24,yon=Matrix(((1,0,0),(0,0,-1),(0,1,0))))
# kol, omuz, kolluk
for x,s in(('L','Left'),('R','Right')):
    om,di,bi=I.kem('upperarm01.'+x)[0],I.kem('lowerarm01.'+x)[0],I.kem('wrist.'+x)[0]; sg=1 if x=='L' else -1; U=Uzuv(Z,om,di,(sg*.7,0,.7),enk=.13,s0=-.30)
    wo=lambda t,s=s:(lambda u:{s+'UpperArm':u,s+'Shoulder':1-u})(max(0,min(1,(t+.28)/.42))); U.omuzluk(celik,wo,sat=5,s0=-.30,s1=.66,ac=2.25,pl=18,ek=.020,acil=.0035,trim=tunc)
    F=Uzuv(Z,di,bi,(sg*.7,-.2,.7),enk=.09,s0=-.05,s1=1.1); wk=lambda t,s=s:{s+'LowerArm':1}; F.boru(serit,.16,.93,wk,ek=.010,agiz=.006); F.bant(tunc,.17,.045,wk,ek=.014); F.bant(tunc,.92,.045,wk,ek=.014)
    # dirsek
    kd=I.kem('lowerarm01.'+x)[0]
    # baldırlık
    dz,ab=I.kem('lowerleg01.'+x)[0],I.kem('foot.'+x)[0]; B=Uzuv(Zc,dz,ab,(0,-1,0),enk=.12,s0=-.12,s1=1.0); wb=lambda t,s=s:{s+'LowerLeg':1}; Tq=[-1.9+3.8*i/22 for i in range(23)]; B.boru(serit,.10,.80,wb,ek=.012,agiz=.006,uv=(1,1),T=Tq); B.bant(tunc,.11,.035,wb,T=Tq,ek=.017); B.bant(tunc,.79,.035,wb,T=Tq,ek=.017); B.bant(deri,.28,.05,wb,ek=.010); B.bant(deri,.62,.05,wb,ek=.010)
    qd=B.p(.02,0,-.006); torna(I,'dizlik',[(1,0),(.93,.018),(.72,.034),(.4,.045),(.12,.050),(.10,.060),(0,.062)],qd,.062,.070,demir,{s+'LowerLeg':.55,s+'UpperLeg':.45},20,uv=(2,.6),yon=Matrix(((1,0,0),(0,0,-1),(0,1,0))))
# baş
hp=np.array([v.co for v in bed.data.vertices if v.co.z>1.60 and any(bed.vertex_groups[g.group].name=='Head' and g.weight>.9 for g in v.groups)]); lo,hi=hp.min(0),hp.max(0); print('BAS',lo,hi); hc=V(((lo[0]+hi[0])/2,(lo[1]+hi[1])/2,1.622)); rx,ry=(hi[0]-lo[0])/2,(hi[1]-lo[1])/2; bas={'Head':1}
prof=[(1.02,-.004),(1.13,-.004),(1.15,.004),(1.15,.030),(1.12,.034),(1.10,.040),(1.05,.068),(.94,.098),(.76,.130),(.53,.162),(.32,.190),(.17,.215),(.10,.238),(.085,.262),(.115,.268),(.115,.280),(.05,.290),(.03,.33),(0,.335)]
torna(I,'migfer',prof[5:14],hc,rx,ry,demir,bas,36,uv=(3,2)); torna(I,'migferbant',prof[:6],hc,rx,ry,tunc,bas,36,uv=(8,.6)); torna(I,'migfertepe',prof[13:],hc,rx,ry,tunc,bas,12,uv=(1,.5))
yuz=lambda t,h:(lambda r:V((hc.x+math.sin(t)*r*rx,hc.y-math.cos(t)*r*ry,hc.z+h)))(np.interp(h,[p[1] for p in prof[5:14]],[p[0] for p in prof[5:14]]))
for i in range(8):
    t=2*pi*(i+.5)/8; hs=[.036,.075,.120,.165,.205,.236]; tel(I,'kaburga',[yuz(t,h)+V((math.sin(t),-math.cos(t),.3))*.001 for h in hs],[(.0115*(1-k*.12),.0065) for k in range(6)],tunc,bas,4,uv=(.3,1),bas=(math.cos(t),math.sin(t),0))
percin(I,'percin',[(V((hc.x+math.sin(t)*1.15*rx,hc.y-math.cos(t)*1.15*ry,hc.z+.017)),(math.sin(t),-math.cos(t),0)) for t in [2*pi*(i+.5)/20 for i in range(20)]],.0052,demir,bas)
nz=[V((hc.x,hc.y-1.155*ry-.002,hc.z+.030)),V((hc.x,hc.y-1.17*ry-.004,hc.z-.004)),V((hc.x,hc.y-1.22*ry-.008,hc.z-.030)),V((hc.x,hc.y-1.27*ry-.010,hc.z-.052)),V((hc.x,hc.y-1.27*ry-.010,hc.z-.062))]; tel(I,'burunluk',nz,[(.013,.005),(.011,.0045),(.0105,.0045),(.015,.0045),(.010,.003)],tunc,bas,8,uv=(.4,.5),bas=(1,0,0))
# zincir enselik
ta=.92; m=34; T=[ta+(2*pi-2*ta)*i/m for i in range(m+1)]; rs=[]
omz=lambda t,z,ek:(G.p(z,t,ek))
for k,(z,e) in enumerate(((1.628,0),(1.585,.004),(1.545,.010),(1.505,.022),(1.468,.045),(1.438,.075),(1.415,.10))):
    w=[]
    for t in T:
        q=V((hc.x+math.sin(t)*(1.10*rx+e),hc.y-math.cos(t)*(1.10*ry+e),z)); c=V((0,hc.y+.02,z-.0)); h=Z.bvh.find_nearest(q); 
        if h[0] is not None and (q-h[0]).dot(h[1])<.014: q=h[0]+h[1]*.014
        w.append(q)
    rs.append(w)
def eW(p,q,i): u=q/6; d=Z.yakin(p,8,lambda n:n in('Neck','Chest','Head','LeftShoulder','RightShoulder')); t=sum(d.values()); r={n:w/t*u for n,w in d.items()}; r['Head']=r.get('Head',0)+1-u; return r
zz=cift(Z.ag('enselik',rs,zincir,lambda q,i:(i/m*4.6,q*.42),eW,False))
# at kılı tuğ: tepeden arkaya dökülür
tu=Tutam(); tp=hc+V((0,0,.272))
for i in range(70): a=random.uniform(-1.9,1.9)+pi/2; tu.ek(tp+V((math.cos(a)*.007,math.sin(a)*.007,random.uniform(-.002,.012))),(math.cos(a)*random.uniform(.05,.34),math.sin(a)*.4+.45,random.uniform(.5,.95)),random.uniform(.24,.36),.016,bas,asagi=random.uniform(2.6,3.6),kat=4,dis=(math.cos(a),math.sin(a),.6))
cift(tu.bitir(I,'tug',yele)); torna(I,'tugbag',[(0,.0),(1,.0),(1.15,.008),(1,.018),(0,.02)],hc+V((0,0,.262)),.011,.011,tunc,bas,10,uv=(1,.2))
# bıyık, sakal, kaş
kil=kurk_doku('kil',(.03,.022,.017),(.11,.08,.06),tohum=8); by=Tutam(); yz=Zirh(I,[bed]); 
def yuzde(x,z,ek=.0): h=yz.bvh.ray_cast(V((x,-.4,z)),V((0,1,0)),.5); return (h[0]+h[1]*ek,h[1]) if h[0] else (None,None)
ag=[I.kem('oris0%d'%i) for i in(1,5)]; agz=np.mean([I.kem('oris04.L')[0].z,I.kem('oris04.R')[0].z]) if 'oris04.L' in I.sk['bones'] else 1.57; bz=I.kem('special04')[0]; print('AGIZ',agz)
dz=np.array([tuple(yuzde(0,z)[0]) if yuzde(0,z)[0] else (0,9,z) for z in np.linspace(1.50,1.62,61)]); 
ust=agz+.012
for sg in(-1,1):
    for i in range(34):
        f=i/33; x=sg*(.002+.026*f); q,nn=yuzde(x,ust+.004-.010*f**2+random.uniform(-.0025,.0025),.0005)
        if q: by.ek(q,(sg*(.75+.3*f),-.35,-.45-.5*f),random.uniform(.014,.022)*(1+.55*f),.0062,bas,asagi=.9*f+.2,kat=3,dis=nn)
    for i in range(14):
        f=i/13; x=sg*(.018+.030*f); z=agz+.052+.004*math.sin(f*2.2)+.0
        q,nn=yuzde(x,I.kem('eye.L')[0].z+.020+.004*math.sin(f*pi)-.005*f,.0005)
        if q: by.ek(q,(sg*1,-.15,.10-.35*f),.010,.0056,bas,asagi=.1,kat=2,dis=nn)
for i in range(46):
    x=random.uniform(-.022,.022); z=agz-.022-random.uniform(0,.022)-abs(x)*.2; q,nn=yuzde(x,z,.0004)
    if q: by.ek(q,(x*8,-.35,-1),random.uniform(.012,.030),.0068,bas,asagi=.2,kat=3,dis=nn)
by.bitir(I,'kil',kil)
# kürk yaka: sık, yumuşak
ky=Tutam()
for sira,(e,b) in enumerate(((.030,.062),(.026,.060),(.020,.056),(.012,.050))):
    for i in range(70):
        t=2*pi*i/70+random.uniform(-.03,.03)+sira*.03; d=V((math.sin(t),-math.cos(t),0)); q=V((d.x*(.178-.026*sira),.012+d.y*(.135-.018*sira),1.385+.024*sira)); h=Z.bvh.find_nearest(q)
        if h[0] is None: continue
        nn=h[1]; q=h[0]+nn*(.010+.006*sira); ky.ek(q,d*.8+nn*.45+V((random.uniform(-.25,.25),random.uniform(-.25,.25),-.30)),b*random.uniform(.75,1.3),.027,Z.yakin(q,6,lambda n:n in('Chest','Neck','LeftShoulder','RightShoulder')),asagi=.75,kat=3,dis=nn)
ky.bitir(I,'kurk',kurk,Z,.72)
I_=I
# T duruşu ve silahlar
buda(tun,lambda c:c.z<.93 and abs(c.x)<.30)
A=tpoz(I,1.86); el=avuc(A,'Right'); RW={'RightHand':1}; print('EL',el)
kabz=lambda y:V((el.x,el.y-y,el.z)); Y0=Matrix(((0,1,0),(0,0,-1),(-1,0,0)))   # yerel z -> -y (ileri)
# kılıç: hafif eğri, tek ağız, yukarı kıvrılan uç
bl=[];n=22; F=[];U=[];P=[]; Lb=.86
for k in range(n+1):
    f=k/n; y=.075+f*Lb; eg=.075*f**2.2; gen=.021*(1-.25*f)+.005*math.exp(-((f-.78)/.10)**2); gen*=1 if f<.86 else max(.02,((1-f)/.14)**.6); s0=V((el.x,el.y-y,el.z+eg)); kal=.0056*(1-.45*f)*(1 if f<.9 else max(.1,(1-f)/.1)); P+=[s0+V((0,0,gen)),s0+V((kal,0,gen*.62)),s0+V((kal*.75,0,-.2*gen)),s0+V((0,0,-gen)),s0+V((-kal*.75,0,-.2*gen)),s0+V((-kal,0,gen*.62))]
UT=[]
for k in range(n):
    for i in range(6): a,b=k*6+i,k*6+(i+1)%6; F.append([a,b,b+6,a+6]); q=len(U); U+=[(i/6,k/n*3),((i+1)/6,k/n*3),((i+1)/6,(k+1)/n*3),(i/6,(k+1)/n*3)]; UT.append([q,q+1,q+2,q+3])
cel=acg('namlu','Metal054A',(.86,.88,.93),1.0); sl=[disa(I.ag('Silah_namlu',P,F,U,UT,[RW]*len(P),cel))]
sl.append(tel(I,'Silah_kabza',[kabz(-.085),kabz(-.05),kabz(0),kabz(.05),kabz(.068)],[(.012,.016),(.0115,.0145),(.0125,.016),(.0115,.0145),(.013,.017)],deri,RW,10,uv=(.5,1.2),bas=(1,0,0)))
sl.append(tel(I,'Silah_balcak',[kabz(.072)+V((0,0,z)) for z in(-.066,-.055,-.03,0,.03,.055,.066)],[(.008,.011),(.006,.008),(.0075,.008),(.012,.013),(.0075,.008),(.006,.008),(.008,.011)],tunc,RW,8,uv=(.3,.4),bas=(1,0,0)))
sl.append(torna(I,'Silah_topuz',[(0,-.022),(.7,-.020),(1,-.010),(1,0),(.7,.010),(.5,.013)],kabz(-.092)+V((0,0,.004)),.017,.017,tunc,RW,12,uv=(1,.3),yon=Matrix(((1,0,0),(0,0,-1),(0,1,0)))))
# kalkan: sol ön kolun dışında (T duruşunda üstte), göbekli
h=A.data.bones['LeftHand'].head_local; e=A.data.bones['LeftLowerArm'].head_local; ko=e.lerp(h,.72)+V((0,-.02,.085)); KW={'LeftLowerArm':1}; rk=.36
kal=mal_yap('kalkan',DK+'kalkan_r.png',DK+'kalkan_n.png'); t=kal.node_tree; i=t.nodes.new('ShaderNodeTexImage'); i.image=bpy.data.images.load(DK+'kalkan_m.png'); i.image.colorspace_settings.name='Non-Color'; sp=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(i.outputs[0],sp.inputs[0]); t.links.new(sp.outputs[1],t.nodes['Principled BSDF'].inputs['Roughness']); t.links.new(sp.outputs[2],t.nodes['Principled BSDF'].inputs['Metallic'])
P=[];F=[];U=[];UT=[];m=32; kr=[.0,.30,.55,.80,.955,1.0]
for r in kr[1:]: P+=[ko+V((math.cos(2*pi*j/m)*r*rk,math.sin(2*pi*j/m)*r*rk,.075*(1-r**2)+(.004 if r>.9 else 0))) for j in range(m)]
P.append(ko+V((0,0,.075))); uvk=[(.5+.5*math.cos(2*pi*j/m)*r,.5+.5*math.sin(2*pi*j/m)*r) for r in kr[1:] for j in range(m)]+[(.5,.5)]
for k in range(len(kr)-2):
    for j in range(m): F.append([k*m+j,(k+1)*m+j,(k+1)*m+(j+1)%m,k*m+(j+1)%m])
F+=[[j,(j+1)%m,len(P)-1][::1] for j in range(m)]; ka=I.ag('kalkan',P,F,uvk,F,[KW]*len(P),kal); ka.data.polygons[5].normal.z<0 and cevir(ka)
P2=[p-V((0,0,.014)) for p in P]; tahta=acg('tahta','PaintedWood005',(1.0,.8,.62),1.2); I.ag('kalkanic',P2,F,uvk,F,[KW]*len(P2),tahta); I.son.data.polygons[5].normal.z>0 and cevir(I.son)
tel(I,'kalkancember',[ko+V((math.cos(2*pi*j/32)*rk,math.sin(2*pi*j/32)*rk,-.004)) for j in range(32)],[(.011,.013)]*32,tunc,KW,5,uv=(.3,12),kapali=True,bas=(0,0,1))
torna(I,'gobek',[(1.18,.0),(1.15,.008),(1.0,.012),(.96,.026),(.82,.050),(.58,.068),(.30,.078),(.14,.084),(.12,.108),(0,.116)],ko+V((0,0,.066)),.088,.088,demir,KW,24,uv=(3,1)); percin(I,'gobekp',[(ko+V((math.cos(2*pi*j/8)*.097,math.sin(2*pi*j/8)*.097,.073)),(0,0,1)) for j in range(8)],.007,tunc,KW)
print('TRI',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca),len(I.parca))
if 'esya' in sys.argv:
    from esya2 import ciz; ciz(I,'alp',acg('eldiven','Leather033A',(.42,.33,.28),2)); sys.exit()
bitir(I,'alp',('beden','rehman'),{'beden':3600,'rehmanpolanski_viking_boots':1700,'rehmanpolanski_viking_tunic':1300,'rehmanpolanski_viking_pants':700,'goz':120},['kurk','tug','kil'],{'beden':1.5,'kalkan':1.15,'kalkanic':.5,'rehmanpolanski_viking_pants':.7})
sahne(); 
if 't' in sys.argv: cek('/tmp/mh/th/d4t.png',.3,5.6,.95,w=900)
poz(A,{'LeftUpperArm':(0,62,0),'RightUpperArm':(0,-60,0)}); poz(A,{'LeftLowerArm':(-70,0,-10),'RightLowerArm':(-35,0,0),'Head':(0,0,8),'LeftUpperLeg':(-14,0,0),'RightUpperLeg':(12,0,0),'LeftLowerLeg':(10,0,0)})
cek('/tmp/mh/th/d3a.png',.45,4.4,.95); cek('/tmp/mh/th/d3b.png',2.6,4.4,.95); cek('/tmp/mh/th/d3c.png',.25,1.7,1.6)
