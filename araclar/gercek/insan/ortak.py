# Kahramanların ortak zırh parçaları (Zirh Z üzerinden)
from zirh import *
import bmesh
class Govde:
    # gövde çevresi ölçüsü ve üzerine sıra sıra pul
    def __init__(g,Z,zt=1.46,zb=.60,N=64,c=lambda z:V((0,.005+.02*max(0,(z-1.1)),z)),enk=lambda z:.21 if z>1.28 else .25 if z>.95 else .30,yum=(1.6,2.2)):
        g.Z=Z; g.N=N; g.c=c; g.zt=zt; g.zb=zb; g.K=60; th=[2*pi*i/N for i in range(N)]; R=[]
        for z in np.linspace(zt,zb,g.K): R.append([Z.dis(c(z),(math.sin(t),-math.cos(t),0),enk(z)) for t in th])
        R=np.array(R); 
        for k in range(g.K):
            iyi=R[k]>.05; R[k]=np.where(iyi,R[k],R[k][iyi].mean() if iyi.any() else .15)
        g.R=yumusat(R,*yum)
    def r(g,z,t): k=np.clip((g.zt-z)/(g.zt-g.zb)*(g.K-1),0,g.K-1); a=int(min(g.K-2,k)); f=k-a; n=(t%(2*pi))/(2*pi)*g.N; j=int(n)%g.N; h=n-int(n); q=lambda k:g.R[k][j]*(1-h)+g.R[k][(j+1)%g.N]*h; return q(a)*(1-f)+q(a+1)*f
    def p(g,z,t,ek=0): c=g.c(z); r=g.r(z,t)+ek; return V((c.x+math.sin(t)*r,c.y-math.cos(t)*r,z))
    def pul(g,mal,ust=1.41,h=.058,sat=8,kesik=1.31,ek=0,pl=32,ac=(1.02,1.05)):
        gov=lambda n:not('Arm' in n or 'Hand' in n or 'Head' in n or 'Leg' in n)
        for k in range(sat):
            z0=ust-k*h; z1=z0-h*1.12; ks=z0>kesik; f=.85 if k==0 else 1
            for a,b in ([(0,2*pi)] if not ks else [(-ac[0]*f,ac[0]*f),(pi-ac[1]*f,pi+ac[1]*f)]):
                n=48 if not ks else 18; T=[a+(b-a)*i/n for i in range(n if not ks else n+1)]; q=round(pl*(b-a)/(2*pi)); rs=[[g.p(z,t,e+ek) for t in T] for z,e in((z0,.012),((z0+z1)/2,.021),(z1,.026),(z1,.012))]; v=[1-(k%4)/4,1-(k%4+.55)/4,1-(k%4+1.0)/4,1-(k%4+1.03)/4]
                g.Z.ag(f'pul{k}',rs,mal,lambda m,i,v=v,n=n,q=q:(i/n*q/8,v[m]),lambda p,m,i:g.Z.yakin(p,8,gov),not ks)
    def etekW(g,p,z0=.93,boy=.36,uc=.8):
        u=max(0,min(1,(z0-p.z)/boy))**.8*uc; s='Left' if p.x>0 else 'Right'; m=min(1,abs(p.x)/.05); return {'Hips':1-u*m,s+'UpperLeg':u*m}
    def etek(g,mal,ust=.965,h=.062,sat=5,bas=.20,son=2.95,acil=.012,pl=13,kenar=None):
        # kalçadan sarkan iki yan pul levhası
        for s in(1,-1):
            for k in range(sat):
                z0=ust-k*h; z1=z0-h*1.12; n=20; T=[s*(bas+(son-bas)*i/n) for i in range(n+1)]; T=T if s>0 else T[::-1]; e0=.018+acil*k; rs=[[g.p(max(z,g.zb),t,e) +V((0,0,min(0,z-g.zb))) for t in T] for z,e in((z0,e0),(z1,e0+.020),(z1,e0+.006))]; v=[1-(k%4)/4,1-(k%4+1.0)/4,1-(k%4+1.03)/4]
                g.Z.ag('etek',rs,mal,lambda m,i,v=v,n=n:(i/n*pl/8,v[m]),lambda p,m,i:g.etekW(p),False) if k<sat-1 else cift(g.Z.ag('etek',rs,mal,lambda m,i,v=v,n=n:(i/n*pl/8,v[m]),lambda p,m,i:g.etekW(p),False))
    def kusak(g,z,yuk,mal,ek=.03,kal=.008,uv=(8,1),n=36,W={'Hips':.6,'Spine':.4},ad='kemer'):
        T=[2*pi*i/n for i in range(n)]; pr=((yuk/2,ek-.01),(yuk*.46,ek+kal),(-yuk*.46,ek+kal),(-yuk/2,ek-.01)); rs=[[g.p(z+a,t,e) for t in T] for a,e in pr]; v=[0,.1,.9,1]; return g.Z.ag(ad,rs,mal,lambda m,i:(i/n*uv[0],v[m]*uv[1]),lambda p,m,i:W,True)
class Uzuv:
    # kol ya da bacak: eksen boyunca ölçü
    def __init__(u,Z,a,b,on,enk=.12,N=32,K=24,s0=-.1,s1=1.05,yum=(1.2,1.2)):
        u.Z=Z; u.a=V(a); u.b=V(b); u.d,u.x,u.y=eksen_kare(a,b,on); u.N=N; u.K=K; u.s0=s0; u.s1=s1; R=[]
        for s in np.linspace(s0,s1,K): c=u.a.lerp(u.b,s); R.append([Z.dis(c,u.x*math.cos(2*pi*i/N)+u.y*math.sin(2*pi*i/N),enk) for i in range(N)])
        R=np.array(R)
        for k in range(K): iyi=R[k]>.01; R[k]=np.where(iyi,R[k],R[k][iyi].mean() if iyi.any() else .04)
        u.R=yumusat(R,*yum)
    def r(u,s,t): k=np.clip((s-u.s0)/(u.s1-u.s0)*(u.K-1),0,u.K-1); a=int(min(u.K-2,k)); f=k-a; n=(t%(2*pi))/(2*pi)*u.N; j=int(n)%u.N; h=n-int(n); q=lambda k:u.R[k][j]*(1-h)+u.R[k][(j+1)%u.N]*h; return q(a)*(1-f)+q(a+1)*f
    def p(u,s,t,ek=0): return u.a.lerp(u.b,s)+(u.x*math.cos(t)+u.y*math.sin(t))*(u.r(s,t)+ek)
    def omuzluk(u,mal,W,sat=4,s0=-.12,s1=.62,ac=1.75,pl=12,kal=.0,ek=.014,acil=.004,kay=0,trim=None):
        h=(s1-s0)/sat
        for k in range(sat):
            a=ac*(.62+.38*min(1,k/1.5)); n=18; T=[kay-a+2*a*i/n for i in range(n+1)]; q0=s0+k*h; q1=q0+h*1.12; e=ek+acil*k; rs=[[u.p(s,t,x) for t in T] for s,x in((q0,e),((q0+q1)/2,e+.010),(q1,e+.017),(q1,e+.003))]; v=[1-(k%4)/4,1-(k%4+.55)/4,1-(k%4+1.0)/4,1-(k%4+1.03)/4]; u.Z.ag('omuz',rs,mal,lambda m,i,v=v:(i/n*pl/8,v[m]),lambda p,m,i:W((q0,(q0+q1)/2,q1,q1)[m]),False)
        if trim: u.bant(trim,s1+h*.06,.05,W,T=T,ek=e+.012)
    def bant(u,mal,s,gen,W,T=None,ek=.01,kal=.006,uv=4,n=18,kapali=None):
        kp=T is None if kapali is None else kapali; T=T or [2*pi*i/n for i in range(n)]; L=(u.b-u.a).length; g=gen/L if gen>.2 else gen; pr=((-g/2,ek-.006),(-g*.42,ek+kal),(g*.42,ek+kal),(g/2,ek-.006)); rs=[[u.p(s+a,t,e) for t in T] for a,e in pr]; v=[0,.1,.9,1]; m=len(T); return u.Z.ag('bant',rs,mal,lambda q,i:(i/m*uv,v[q]),lambda p,q,i:W(s),kp)
    def boru(u,mal,s0,s1,W,ek=.008,agiz=.004,uv=(1,1),n=20,K=4,T=None):
        kp=T is None; T=T or [2*pi*i/n for i in range(n)]; m=len(T); S=[s0]+list(np.linspace(s0,s1,K))+[s1]; E=[ek-.007]+[ek+agiz*(2*abs(i/(K-1)-.5))**2 for i in range(K)]+[ek-.007]; rs=[[u.p(s,t,e) for t in T] for s,e in zip(S,E)]; bol=m if kp else m-1; return u.Z.ag('boru',rs,mal,lambda q,i:(i/bol*uv[0],np.clip((q-.98 if q else 0)/(K-1),0,1)*uv[1] if q<=K else uv[1]),lambda p,q,i:W(S[q]),kp)
def buda(o,f):
    # koşula uyan noktaları siler
    b=bmesh.new(); b.from_mesh(o.data); bmesh.ops.delete(b,geom=[v for v in b.verts if f(v.co)],context='VERTS'); b.to_mesh(o.data); b.free()
def goz(I): 
    k=R+'x/sys/eyes/low-poly'; return I.giy(k,mal_yap('goz',glob.glob(R+'x/sys/eyes/materials/*brown*.png')[0],rough=.15),'goz')
def yumruk(I,x,g=(1.15,1.35,.85),bas=.75):
    # parmakları kabza tutacak biçimde kapatır (giysi ve beden kurulmadan önce, taban noktalarda)
    P=dunya(I.X); k=lambda n:I.kem(n+'.'+x); bl=k('wrist')[0]; u=(k('finger3-1')[0]-bl).normalized(); en=(k('finger2-1')[0]-k('finger5-1')[0]).normalized(); av=u.cross(en); av=av if x=='R' else -av   # avuç dışına bakan yön
    en=(en-u*en.dot(u)).normalized(); test=(k('finger3-3')[1]-k('finger3-1')[0]).normalized(); D={}
    ic=av if (k('finger1-3')[1]-bl).dot(av)>0 else -av
    for f in (2,3,4,5):
        M=Matrix.Identity(4)
        for j,a in zip((1,2,3),g):
            n=f'finger{f}-{j}.{x}'; h=M@I.kem(n)[0]; d=((M@I.kem(n)[1])-h).normalized(); eks=d.cross(ic).normalized(); q=Matrix.Translation(h)@Matrix.Rotation(a,4,eks)@Matrix.Translation(-h); M=q@M; D[n]=M.copy()
    M=Matrix.Identity(4)
    for j,a in zip((1,2,3),(bas*.55,bas,bas)):
        n=f'finger1-{j}.{x}'; h=M@I.kem(n)[0]; d=((M@I.kem(n)[1])-h).normalized(); hed=(k('finger3-1')[0]+ic*.035-h).normalized(); eks=d.cross(hed).normalized(); q=Matrix.Translation(h)@Matrix.Rotation(a*.6,4,eks)@Matrix.Translation(-h); M=q@M; D[n]=M.copy()
    Y=P.copy(); by={}
    for i,w in enumerate(I.Wi):
        l=[(D[b],s) for b,s in w.items() if b in D]
        if l: p=V(P[i]); t=sum(w.values()); s=sum(q for _,q in l); y=sum((m@p*q for m,q in l),V((0,0,0)))+p*(t-s); Y[i]=y/t
    I.X[:]=np.stack([Y[:,0],Y[:,2],-Y[:,1]],1)*10
def tek(l):
    for o in bpy.data.objects: o.select_set(False)
    for o in l: o.select_set(True)
    C.view_layer.objects.active=l[0]
def tpoz(I,boy):
    # iskelet, T duruşu (avuç aşağı), metre ölçüsü
    k=lambda n:I.kem(n)[0]; AV={}
    for x,s in(('L','Left'),('R','Right')): bl=k('wrist.'+x); AV[s]=(k('finger2-1.'+x)-k('finger5-1.'+x)).normalized()
    A=I.iskelet(); C.view_layer.update()
    def dondur(n,q): b=A.pose.bones[n]; a=b.head.copy(); b.matrix=Matrix.Translation(a)@q.to_matrix().to_4x4()@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
    def hz(n,c,h): b=A.pose.bones[n]; t=(A.pose.bones[c].head if c else b.tail)-b.head; dondur(n,t.rotation_difference(V(h)))
    from mathutils import Quaternion as Q
    for s,x in(('Left',1),('Right',-1)):
        r0=A.data.bones[s+'Hand'].matrix_local.to_3x3().inverted()@AV[s]
        hz(s+'UpperArm',s+'LowerArm',(x,0,0)); hz(s+'LowerArm',s+'Hand',(x,0,0)); hz(s+'Hand',None,(x,0,0))
        e=A.pose.bones[s+'Hand'].matrix.to_3x3()@r0; e.x=0; e.normalize(); a=math.atan2(V((x,0,0)).dot(e.cross(V((0,-1,0)))),e.dot(V((0,-1,0)))); print(s,'avuç dönüşü',round(math.degrees(a)))
        dondur(s+'LowerArm',Q((x,0,0),a*.5)); dondur(s+'Hand',Q((x,0,0),a*.5)); hz(s+'UpperLeg',s+'LowerLeg',(x*.05,0,-1)); hz(s+'LowerLeg',s+'Foot',(x*.02,0,-1))
        f=A.pose.bones[s+'Foot']; y=(A.pose.bones[s+'Toes'].head-f.head); y0=V((y.x,y.y,0)).normalized(); dondur(s+'Foot',y0.rotation_difference(V((x*.12,-1,0)).normalized()))
    for o in I.parca:
        tek([o]); bpy.ops.object.modifier_apply(modifier='a')
    tek([A]); bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode='OBJECT')
    P=[v.co for o in I.parca if not o.name.startswith(('tug','migfertepe')) for v in o.data.vertices]; lo=min(p.z for p in P); hi=max(p.z for p in P); kk=boy/(hi-lo); hp=A.data.bones['Hips'].head_local; M=Matrix.Scale(kk,4)@Matrix.Translation((-hp.x,-hp.y,-lo))
    for o in I.parca: o.parent=None; o.data.transform(M)
    A.data.transform(M); I.olcek=kk
    for o in I.parca: o.parent=A; m=o.modifiers.new('a','ARMATURE'); m.object=A
    return A
def poz(A,d):
    # deneme duruşu: {kemik:(x,y,z derece, dünya ekseninde)}
    from mathutils import Euler
    for n,e in d.items(): b=A.pose.bones[n]; a=b.head.copy(); b.matrix=Matrix.Translation(a)@Euler([math.radians(q) for q in e]).to_matrix().to_4x4()@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
def avuc(A,s): h=A.data.bones[s+'Hand']; return h.head_local.lerp(h.tail_local,.86)+V((0,0,-.030))
class Bas:
    def __init__(b,I,bed):
        g=bed.vertex_groups['Head'].index; hp=np.array([v.co for v in bed.data.vertices if v.co.z>I.kem('eye.L')[0].z-.01 and any(q.group==g and q.weight>.9 for q in v.groups)]); lo,hi=hp.min(0),hp.max(0); b.I=I; b.goz=I.kem('eye.L')[0].z; b.goz_x=abs(I.kem('eye.L')[0].x); b.c=V(((lo[0]+hi[0])/2,(lo[1]+hi[1])/2,b.goz+.025)); b.rx=(hi[0]-lo[0])/2; b.ry=(hi[1]-lo[1])/2; b.tepe=hi[2]; b.agiz=(I.kem('oris04.L')[0].z+I.kem('oris04.R')[0].z)/2; b.Z=Zirh(I,[bed]); b.W={'Head':1}
        q=[b.yuz(0,z)[0].y for z in np.linspace(b.agiz-.075,b.agiz-.01,24)]; b.cene=b.agiz-.075+.065*int(np.argmin(q))/23
    def yuz(b,x,z,ek=0): h=b.Z.bvh.ray_cast(V((x,-.45,z)),V((0,1,0)),.6); return (h[0]+h[1]*ek,h[1]) if h[0] else (None,None)
    def kas(b,t,kal=.0056,yuk=.020,n=14,boy=.010,ic=.018):
        for s in(-1,1):
            for i in range(n):
                f=i/(n-1); q,nn=b.yuz(s*(ic+.030*f),b.goz+yuk+.004*math.sin(f*pi)-.005*f,.0005)
                if q: t.ek(q,(s,-.15,.10-.35*f),boy,kal,b.W,asagi=.1,kat=2,dis=nn)
    def biyik(b,t,boy=.018,kal=.0062,n=34,sark=1,yuk=.016):
        for s in(-1,1):
            for i in range(n):
                f=i/(n-1); q,nn=b.yuz(s*(.002+.026*f),b.agiz+yuk-.010*f**2+random.uniform(-.0025,.0025),.0005)
                if q: t.ek(q,(s*(.75+.3*f),-.35,-.45-.5*f*sark),boy*random.uniform(.8,1.2)*(1+.55*f*sark),kal,b.W,asagi=.9*f+.2,kat=3,dis=nn)
    def sakal(b,t,boy=.14,kal=.012,n=150,en=.055,ince=.45,ileri=.5):
        # çene ve yanaktan inen gür sakal; ortada uzun
        for i in range(n):
            x=random.uniform(-1,1); z=b.agiz-.012-random.random()**.8*.040+abs(x)*.045*random.random(); q,nn=b.yuz(x*en,z,.0004)
            if not q: continue
            t.ek(q,(-x*.10+x*(1-ince)*.5,-ileri,-1),boy*(1-.55*abs(x)**1.5)*random.uniform(.7,1.1),kal,b.W,asagi=.55,kat=4,dis=nn+V((x*.6,-.4,0)))
def bosluk(B,ust=.035,alt=.075):
    # açık ağzın üst ve alt kenarı: derinliğin birden değiştiği yerler
    zs=np.linspace(B.agiz+ust,B.agiz-alt,90); ys=[B.yuz(0,z)[0] for z in zs]; ys=[p.y if p else 9 for p in ys]; a=[i for i in range(len(ys)-1) if ys[i+1]-ys[i]>.007]; 
    if not a: return B.agiz+.006,B.agiz-.016,min(ys)
    i=max(a,key=lambda q:ys[q+1]-ys[q]); b=[j for j in range(i+1,min(i+46,len(ys)-1)) if ys[j]-ys[j+1]>.007]; j=b[-1] if b else i+8; print('ağız boşluğu',round(zs[i],3),round(zs[j+1],3)); return zs[i],zs[j+1],ys[i]
def zincir(I,ad,yol,mal,W,b=.022,kal=.0062):
    # yol boyunca halka halka zincir
    yol=[V(p) for p in yol]; L=[0]; [L.append(L[-1]+(q-p).length) for p,q in zip(yol,yol[1:])]; n=max(2,int(L[-1]/(b*1.25)))
    def yer(s): i=max(0,min(len(yol)-2,next((i for i in range(len(L)-1) if L[i+1]>=s),len(yol)-2))); f=(s-L[i])/max(1e-6,L[i+1]-L[i]); return yol[i].lerp(yol[i+1],f),(yol[i+1]-yol[i]).normalized()
    for j in range(n):
        c,d=yer(L[-1]*(j+.5)/n); u=d.orthogonal().normalized(); v=d.cross(u); e=u if j%2 else v; tel(I,ad,[c+d*math.sin(2*pi*q/7)*b*.95+e*math.cos(2*pi*q/7)*b*.58 for q in range(7)],kal,mal,W(c) if callable(W) else W,4,uv=(.1,.5),kapali=True)
