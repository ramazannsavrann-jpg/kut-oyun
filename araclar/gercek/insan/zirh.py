# Bedene oturan zırh parçaları: halkalardan kabuk, kürk, kayış, miğfer, kalkan, kılıç
from insan import *
from insan import mal_yap as _my
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
import math,random
DK='/tmp/mh/dok/'; AC='/tmp/mh/acg/'
pi=math.pi
def acg(ad,kod,renk=(1,1,1),tile=1,met=None,rough=None,norm=1):
    y=f'{AC}{kod}/{kod}_1K-JPG_'; m=_my(ad,y+'Color.jpg',y+'NormalGL.jpg',.7 if rough is None else rough,1 if (met is None and os.path.exists(y+'Metalness.jpg')) else (met or 0),renk,tile=tile); t=m.node_tree; b=t.nodes['Principled BSDF']
    if rough is None and os.path.exists(y+'Roughness.jpg'):
        i=t.nodes.new('ShaderNodeTexImage'); i.image=bpy.data.images.load(y+'Roughness.jpg',check_existing=True); i.image.colorspace_settings.name='Non-Color'; mp=[n for n in t.nodes if n.type=='MAPPING'][0]; t.links.new(mp.outputs[0],i.inputs[0]); t.links.new(i.outputs[0],b.inputs['Roughness'])
    for n in t.nodes:
        if n.type=='NORMAL_MAP': n.inputs[0].default_value=norm
    return m
def dok(ad,kod,renk=(1,1,1)): 
    m=_my(ad,DK+kod+'_r.png',DK+kod+'_n.png',renk=renk); t=m.node_tree; b=t.nodes['Principled BSDF']; i=t.nodes.new('ShaderNodeTexImage'); i.image=bpy.data.images.load(DK+kod+'_m.png',check_existing=True); i.image.colorspace_settings.name='Non-Color'; mp=[n for n in t.nodes if n.type=='MAPPING'][0]; t.links.new(mp.outputs[0],i.inputs[0]); s=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(i.outputs[0],s.inputs[0]); t.links.new(s.outputs[1],b.inputs['Roughness']); t.links.new(s.outputs[2],b.inputs['Metallic']); return m   # png BGR yazıldı: R=ao G=pürüz B=metal
class Zirh:
    def __init__(z,I,kaynak):
        z.I=I; V0=[];F=[];z.W=[]
        for o in kaynak:
            n=len(V0); V0+=[v.co.copy() for v in o.data.vertices]; F+=[[i+n for i in p.vertices] for p in o.data.polygons]; g={q.index:q.name for q in o.vertex_groups}; z.W+=[{g[q.group]:q.weight for q in v.groups} for v in o.data.vertices]
        z.V=V0; z.bvh=BVHTree.FromPolygons(V0,F); z.kd=KDTree(len(V0)); [z.kd.insert(v,i) for i,v in enumerate(V0)]; z.kd.balance()
    def yakin(z,p,k=6,izin=None):
        d={}
        for co,i,u in z.kd.find_n(p,k):
            for n,w in z.W[i].items():
                if izin is None or izin(n): d[n]=d.get(n,0)+w/(u+.01)
        return d or {'Hips':1}
    def dis(z,c,y,enk):
        # merkezden y yönüne, enk içindeki en dıştaki yüzey
        r=0; o=V(c); u=0
        while True:
            h=z.bvh.ray_cast(o+V(y)*(u+1e-4),V(y),enk-u)
            if h[0] is None: break
            u=(h[0]-o).length; r=u
            if u>=enk: break
        return r
    def ag(z,ad,rings,mal,uv,W,kapali=True,cift=False):
        # rings: K x N nokta; uv(k,n)->(u,v); W(p,k,n)->ağırlık
        K=len(rings); N=len(rings[0]); P=[p for r in rings for p in r]; F=[];UT=[];U=[]; M=N if kapali else N-1
        for k in range(K-1):
            for n in range(M):
                a,b=k*N+n,k*N+(n+1)%N; F.append([a,b,b+N,a+N]); q=len(U); U+=[uv(k,n),uv(k,n+1),uv(k+1,n+1),uv(k+1,n)]; UT.append([q,q+1,q+2,q+3])
        o=z.I.ag(ad,P,F,U,UT,[W(V(P[k*N+n]),k,n) for k in range(K) for n in range(N)],mal); t=0
        for p in o.data.polygons:
            h=z.bvh.find_nearest(p.center); t+=p.normal.dot(p.center-h[0])*p.area if h[0] else 0
        if t<0: cevir(o)
        return o
def yumusat(R,st,sz,kapali=True):
    R=np.array(R,float)
    for ax,s in ((1,st),(0,sz)):
        if s<=0: continue
        k=int(s*3)+1; w=np.exp(-.5*(np.arange(-k,k+1)/s)**2); w/=w.sum(); Q=np.zeros_like(R)
        for i,x in zip(range(-k,k+1),w):
            if ax==1 and kapali: Q+=x*np.roll(R,-i,1)
            else: ix=np.clip(np.arange(R.shape[ax])+i,0,R.shape[ax]-1); Q+=x*np.take(R,ix,ax)
        R=Q
    return R
def eksen_kare(a,b,on=(0,-1,0)):
    d=(V(b)-V(a)).normalized(); x=V(on); x=(x-d*x.dot(d)).normalized(); y=d.cross(x); return d,x,y
# ---- hazır parçalar
def perlin(n,s,rs): a=rs.rand(s,s).astype(np.float32); import cv2; return cv2.resize(np.pad(a,((1,2),(1,2)),'wrap'),(n,n),interpolation=cv2.INTER_CUBIC)
def kurk_doku(ad,dip,uc,n=512,tohum=2,kok=.45):
    import cv2; p=DK+ad+'_r.png'
    rs=np.random.RandomState(tohum); a=np.zeros((n,n),np.float32)
    for f,k in ((256,.45),(128,.3),(48,.25)): a+=k*cv2.resize(rs.rand(6,f).astype(np.float32),(n,n),interpolation=cv2.INTER_CUBIC)
    v=np.linspace(1,0,n)[:,None]; g=np.clip(v*1.15+(a-.5)*.9,0,1)[...,None]; c=np.array(dip[::-1])*(1-g)+np.array(uc[::-1])*g; c=c*(.55+.9*a[...,None])*(kok+(1-kok)*np.clip(v*2,0,1)[...,None]); cv2.imwrite(p,(np.clip(c,0,1)*255).astype(np.uint8)); return _my(ad,p,rough=.95)
class Tutam:
    # tüy / at kılı tutamları tek ağda
    def __init__(t): t.P=[];t.F=[];t.U=[];t.UT=[];t.W=[]
    def ek(t,p,y,boy,en,W,asagi=.25,kat=3,dis=None):
        y=V(y).normalized(); r=V((random.uniform(-1,1),random.uniform(-1,1),random.uniform(-1,1))); yan=y.cross(V(dis)+r*.35 if dis else r).normalized(); q=V(p); b=len(t.P); u0=random.random()*.8; up=yan.cross(y)
        for k in range(kat+1):
            f=k/kat; e=en*(1-f**1.6)*(.75+.5*(f<.5)); 
            if k<kat:
                t.P+=[q-yan*e/2,q+up*e*.28,q+yan*e/2]; t.U+=[(u0,f),(u0+.06,f),(u0+.12,f)]; t.W+=[W]*3
            else: t.P.append(q.copy()); t.U.append((u0+.06,1)); t.W.append(W)
            y=(y+V((0,0,-asagi/kat))).normalized(); yan=(yan-y*yan.dot(y)).normalized(); up=yan.cross(y); q=q+y*boy/kat
        for k in range(kat-1):
            for i in(0,1): a=b+k*3+i; t.F.append([a,a+1,a+4,a+3]); t.UT.append([a,a+1,a+4,a+3])
        a=b+(kat-1)*3
        for i in(0,1): t.F.append([a+i,a+i+1,a+3]); t.UT.append([a+i,a+i+1,a+3])
    def tuy(t,p,y,boy,en,W,asagi=.25,kat=3,dis=None,kivrim=.18):
        # yassı yaprak biçimli kuş tüyü; ortası hafif kabarık
        y=V(y).normalized(); r=V((random.uniform(-1,1),random.uniform(-1,1),random.uniform(-1,1))); yan=y.cross(V(dis)+r*.18 if dis else r).normalized(); q=V(p); b=len(t.P); G=np.interp(np.linspace(0,1,kat+1),[0,.12,.45,.8,1],[.12,.62,1,.86,.10])
        for k in range(kat+1):
            up=yan.cross(y); e=en*G[k]; t.P+=[q-yan*e/2-up*e*kivrim,q.copy(),q+yan*e/2-up*e*kivrim]; f=k/kat; t.U+=[(.5-.5*G[k],f),(.5,f),(.5+.5*G[k],f)]; t.W+=[W]*3; y=(y+V((0,0,-asagi/kat))).normalized(); yan=(yan-y*yan.dot(y)).normalized(); q=q+y*boy/kat
        for k in range(kat):
            for i in(0,1): a=b+k*3+i; t.F.append([a,a+1,a+4,a+3]); t.UT.append([a,a+1,a+4,a+3])
    def bitir(t,I,ad,mal,Z=None,oran=.8):
        # Z verilirse normaller altındaki yüzeyden alınır: kürk yumuşak ışık alır
        o=I.ag(ad,t.P,t.F,t.U,t.UT,t.W,mal)
        if Z:
            N=[]
            for v in o.data.vertices: h=Z.bvh.find_nearest(v.co); n=h[1] if h[0] else v.normal; N.append(tuple((V(n)*oran+v.normal*(1-oran)).normalized()))
            o.data.normals_split_custom_set_from_vertices(N)
        return o
def tel(I,ad,pts,r,mal,W,n=8,uv=(1,6),kapali=False,bas=None):
    # boru: nokta dizisi boyunca, yarıçap sabit ya da liste
    pts=[V(p) for p in pts]; P=[];F=[];U=[];T=[]; K=len(pts); x=None
    for k,p in enumerate(pts):
        d=((pts[(k+1)%K]-pts[k-1]) if kapali else (pts[min(K-1,k+1)]-pts[max(0,k-1)])).normalized()
        if x is None: x=d.orthogonal().normalized() if bas is None else (V(bas)-d*d.dot(V(bas))).normalized()
        x=(x-d*d.dot(x)).normalized(); y=d.cross(x); rr=r[k] if isinstance(r,(list,tuple)) else r; rx,ry=rr if isinstance(rr,(list,tuple)) else (rr,rr)
        P+=[p+x*math.cos(2*pi*i/n)*rx+y*math.sin(2*pi*i/n)*ry for i in range(n)]
    for k in range(K if kapali else K-1):
        for i in range(n):
            a,b=k*n+i,k*n+(i+1)%n; c,e=((k+1)%K)*n+(i+1)%n,((k+1)%K)*n+i; F.append([a,b,c,e]); q=len(U); U+=[(i/n*uv[0],k/K*uv[1]),((i+1)/n*uv[0],k/K*uv[1]),((i+1)/n*uv[0],(k+1)/K*uv[1]),(i/n*uv[0],(k+1)/K*uv[1])]; T.append([q,q+1,q+2,q+3])
    if not kapali:
        for s,k in ((1,0),(-1,K-1)): F.append([k*n+i for i in range(n)][::-s]); q=len(U); U+=[(.5+.1*math.cos(2*pi*i/n),.5+.1*math.sin(2*pi*i/n)) for i in range(n)]; T.append(list(range(q,q+n)))
    return disa(I.ag(ad,P,F,U,T,[W(p) if callable(W) else W for p in P],mal))
def torna(I,ad,prof,o,rx,ry,mal,W,n=32,uv=(6,1),yon=None,kapak=False):
    # profil: (yarıçap çarpanı, yükseklik); yön: 3x3 eksen
    P=[];F=[];U=[];T=[]; K=len(prof); M=yon or Matrix.Identity(3)
    for r,h in prof: P+=[V(o)+M@V((math.sin(2*pi*i/n)*r*rx,-math.cos(2*pi*i/n)*r*ry,h)) for i in range(n)]
    L=[0]
    for k in range(1,K): L.append(L[-1]+math.hypot((prof[k][0]-prof[k-1][0])*rx,prof[k][1]-prof[k-1][1]))
    for k in range(K-1):
        for i in range(n):
            a,b=k*n+i,k*n+(i+1)%n; F.append([a,b,b+n,a+n]); q=len(U); v=lambda j:L[j]/max(L[-1],1e-6)*uv[1]; U+=[(i/n*uv[0],v(k)),((i+1)/n*uv[0],v(k)),((i+1)/n*uv[0],v(k+1)),(i/n*uv[0],v(k+1))]; T.append([q,q+1,q+2,q+3])
    return disa(I.ag(ad,P,F,U,T,[W(p) if callable(W) else W for p in P],mal))
def kutu(I,ad,o,ex,ey,ez,b,mal,W,pah=.25):
    # pahlı küçük levha: merkez, eksenler, yarı ölçü (x,y,z); üst yüz pahlı
    x,y,z=[V(e).normalized() for e in(ex,ey,ez)]; o=V(o); q=1-pah; P=[o+x*b[0]*i+y*b[1]*j for i,j in((-1,-1),(1,-1),(1,1),(-1,1))]+[o+x*b[0]*i*q+y*b[1]*j*q+z*b[2] for i,j in((-1,-1),(1,-1),(1,1),(-1,1))]; F=[[4,5,6,7]]+[[i,(i+1)%4,4+(i+1)%4,4+i] for i in range(4)]; U=[(i/2+.5,j/2+.5) for i,j in((-1,-1),(1,-1),(1,1),(-1,1))]+[(i/2*.6+.5,j/2*.6+.5) for i,j in((-1,-1),(1,-1),(1,1),(-1,1))]; o=disa(I.ag(ad,P,F,U,F,[W]*8,mal))
    for p in o.data.polygons: p.use_smooth=False
    return o
def percin(I,ad,L,r,mal,W,n=6):
    # L: (nokta, normal) listesi -> tek ağ
    P=[];F=[];U=[];T=[];WW=[]
    for j,(p,nn) in enumerate(L):
        p=V(p); nn=V(nn).normalized(); x=nn.orthogonal().normalized(); y=nn.cross(x); b=len(P)
        for rr,h in((1,0),(.72,.55)): P+=[p+(x*math.cos(2*pi*i/n)+y*math.sin(2*pi*i/n))*r*rr+nn*r*h for i in range(n)]
        P.append(p+nn*r*.8); w=W(p) if callable(W) else W; WW+=[w]*(2*n+1); U+=[(.5+.2*math.cos(2*pi*i/n),.5+.2*math.sin(2*pi*i/n)) for i in range(n)]*2+[(.5,.5)]
        for i in range(n): F.append([b+i,b+(i+1)%n,b+n+(i+1)%n,b+n+i]); F.append([b+n+i,b+n+(i+1)%n,b+2*n])
    return I.ag(ad,P,F,U,F,WW,mal)
