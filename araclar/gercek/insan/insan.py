# MakeHuman (CC0 veri) bedeni ve ona oturan giysiler: ortak iskelet, ağırlık, metre ölçüsü
import bpy,json,os,re,glob
import numpy as np
from mathutils import Vector as V,Matrix
R='/tmp/mh/'; H=R+'mh/makehuman/data/'; C=bpy.context
def temiz(): bpy.ops.wm.read_factory_settings(use_empty=True)
def obj_oku(p):
    v=[];vt=[];f=[];ft=[];g=[];gg=''
    for l in open(p,encoding='utf-8',errors='ignore'):
        s=l.split()
        if not s: continue
        if s[0]=='v': v.append([float(x) for x in s[1:4]])
        elif s[0]=='vt': vt.append([float(x) for x in s[1:3]])
        elif s[0]=='g': gg=s[1] if len(s)>1 else ''
        elif s[0]=='f': q=[x.split('/') for x in s[1:]]; f.append([int(x[0])-1 for x in q]); ft.append([int(x[1])-1 if len(x)>1 and x[1] else 0 for x in q]); g.append(gg)
    return np.array(v,float),np.array(vt,float) if vt else np.zeros((1,2)),f,ft,g
def hedef(X,ad,k):
    p=H+'targets/'+ad+'.target'
    for l in open(p):
        if l[0]=='#' or not l.strip(): continue
        s=l.split(); X[int(s[0])]+=k*np.array([float(s[1]),float(s[2]),float(s[3])])
def dunya(X): return np.stack([X[:,0],-X[:,2],X[:,1]],1)*.1
def kemik_adi(n):
    s={'L':'Left','R':'Right'}.get(n[-1],'') if n[-2:-1]=='.' else ''; b=n.split('.')[0]
    if b in('root','pelvis','spine05'): return 'Hips'
    if b in('spine04','spine03'): return 'Spine'
    if b in('spine02','spine01','breast'): return 'Chest'
    if b.startswith('neck'): return 'Neck'
    for k,t in (('clavicle','Shoulder'),('shoulder01','Shoulder'),('upperarm','UpperArm'),('lowerarm','LowerArm'),('wrist','Hand'),('metacarpal','Hand'),('finger','Hand'),('upperleg','UpperLeg'),('lowerleg','LowerLeg'),('foot','Foot'),('toe','Toes')):
        if b.startswith(k): return s+t
    return 'Head'
class Insan:
    def __init__(s,hedefler):
        s.v0,s.vt,s.f,s.ft,s.g=obj_oku(H+'3dobjs/base.obj'); s.X=s.v0.copy()
        for ad,k in hedefler: hedef(s.X,ad,k)
        s.sk=json.load(open(H+'rigs/default.mhskel')); w=json.load(open(H+'rigs/default_weights.mhw'))['weights']; s.ince={}; s.W=[{} for _ in s.X]; s.Wi=[{} for _ in s.X]
        for b,l in w.items():
            n=kemik_adi(b)
            for i,x in l:
                if i<len(s.W): s.W[i][n]=s.W[i].get(n,0)+x; s.Wi[i][b]=x
        s.parca=[]
    def ek(s,j): return dunya(s.X)[s.sk['joints'][j]].mean(0)
    def kem(s,b): d=s.sk['bones'][b]; return V(s.ek(d['head'])),V(s.ek(d['tail']))
    def ag(s,ad,P,f,vt,ft,W,mal):
        m=bpy.data.meshes.new(ad); m.from_pydata([tuple(p) for p in P],[],f); o=bpy.data.objects.new(ad,m); C.scene.collection.objects.link(o)
        if vt is not None:
            u=m.uv_layers.new(name='uv'); k=0
            for q in ft:
                for t in q: u.data[k].uv=vt[t]; k+=1
        G={}
        for i,d in enumerate(W):
            t=sum(d.values()) or 1
            for n,x in d.items():
                if x/t>.004: G.setdefault(n,o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([i],x/t,'REPLACE')
        for p in m.polygons: p.use_smooth=True
        if mal: m.materials.append(mal)
        s.parca.append(o); s.son=o
        if getattr(s,'A',None): o.parent=s.A; q=o.modifiers.new('a','ARMATURE'); q.object=s.A
        return o
    def beden(s,mal,sil=(),grup=lambda g:g=='body'):
        sil=set(sil); F=[(f,t) for f,t,g in zip(s.f,s.ft,s.g) if grup(g) and not any(i in sil for i in f)]; kul=sorted({i for f,_ in F for i in f}); y={i:k for k,i in enumerate(kul)}; P=dunya(s.X); o=s.ag('beden',P[kul],[[y[i] for i in f] for f,_ in F],s.vt,[t for _,t in F],[s.W[i] for i in kul],mal); s.kul=kul; return o
    def giy(s,kl,mal=None,ad=None):
        kl=kl if os.path.isdir(kl) else glob.glob(R+'x/*/*/'+kl)[0]; mh=glob.glob(kl+'/*.mhclo')[0]; ob=None; sc={}; B=[]; du=False; sil=set(); dl=False; mm=None
        for l in open(mh,encoding='utf-8',errors='ignore'):
            q=l.split()
            if not q or q[0][0]=='#': continue
            if q[0]=='obj_file': ob=q[1]
            elif q[0]=='material': mm=q[1]
            elif q[0] in('x_scale','y_scale','z_scale'): sc[q[0][0]]=(int(q[1]),int(q[2]),float(q[3]))
            elif q[0]=='verts': du=True; dl=False
            elif q[0]=='delete_verts': dl=True; du=False
            elif dl:
                k=0
                while k<len(q):
                    if not q[k].isdigit(): break
                    if k+2<len(q) and q[k+1]=='-': sil|=set(range(int(q[k]),int(q[k+2])+1)); k+=3
                    else: sil.add(int(q[k])); k+=1
            elif du and re.match(r'^\d+$',q[0]): B.append((int(q[0]),)*3+(1,0,0,0,0,0) if len(q)<9 else (int(q[0]),int(q[1]),int(q[2]),*map(float,q[3:9])))
        v,vt,f,ft,g=obj_oku(kl+'/'+ob); X=s.X; o=[abs(X[sc[a][0]][i]-X[sc[a][1]][i])/sc[a][2] if a in sc else 1 for i,a in enumerate('xyz')]
        B=B[:len(v)]; P=np.array([b[3]*X[b[0]]+b[4]*X[b[1]]+b[5]*X[b[2]]+np.array([b[6]*o[0],b[7]*o[1],b[8]*o[2]]) for b in B]); W=[]
        for b in B:
            d={}
            for i,w in zip(b[:3],b[3:6]):
                for n,x in s.W[i].items(): d[n]=d.get(n,0)+max(w,0)*x
            W.append(d or {'Head':1})
        if mal is None: mal=mh_mal(kl,mm)
        oo=s.ag(ad or os.path.basename(kl),dunya(P),f,vt,ft,W,mal); oo['sil']=len(sil); oo['silv']=list(sil); return oo
    def iskelet(s):
        a=bpy.data.armatures.new('Iskelet'); A=bpy.data.objects.new('Iskelet',a); C.scene.collection.objects.link(A); C.view_layer.objects.active=A; bpy.ops.object.mode_set(mode='EDIT'); k=s.kem
        def B(n,h,t,p=None): b=a.edit_bones.new(n); b.head=h; b.tail=t; b.parent=a.edit_bones.get(p) if p else None
        sp=[k('spine0%d'%i) for i in (5,4,3,2,1)]; B('Hips',sp[0][0],sp[1][0]); B('Spine',sp[1][0],sp[3][0],'Hips'); B('Chest',sp[3][0],k('neck01')[0],'Spine'); B('Neck',k('neck01')[0],k('head')[0],'Chest'); B('Head',*k('head'),'Neck')
        for x,g in (('L','Left'),('R','Right')):
            q=lambda n:k(n+'.'+x); om,di,bi=q('upperarm01')[0],q('lowerarm01')[0],q('wrist')[0]; B(g+'Shoulder',q('clavicle')[0],om,'Chest'); B(g+'UpperArm',om,di,g+'Shoulder'); B(g+'LowerArm',di,bi,g+'UpperArm'); B(g+'Hand',bi,q('finger3-1')[0],g+'LowerArm')
            ka,dz,ab=q('upperleg01')[0],q('lowerleg01')[0],q('foot')[0]; tb=q('toe1-1')[0]; B(g+'UpperLeg',ka,dz,'Hips'); B(g+'LowerLeg',dz,ab,g+'UpperLeg'); B(g+'Foot',ab,tb,g+'LowerLeg'); B(g+'Toes',tb,q('toe1-2')[1],g+'Foot')
        bpy.ops.object.mode_set(mode='OBJECT'); s.A=A
        for o in s.parca: o.parent=A; m=o.modifiers.new('a','ARMATURE'); m.object=A
        return A
def disa(o):
    # kapalı ya da kubbe parçada yüzler dışarı baksın
    import bmesh; b=bmesh.new(); b.from_mesh(o.data); bmesh.ops.recalc_face_normals(b,faces=b.faces); b.to_mesh(o.data); b.free(); return o
def cevir(o):
    import bmesh; b=bmesh.new(); b.from_mesh(o.data); bmesh.ops.reverse_faces(b,faces=b.faces); b.to_mesh(o.data); b.free(); return o
def cift(o): g=o.vertex_groups.new(name='cift'); g.add(range(len(o.data.vertices)),1,'REPLACE'); return o
def mal_yap(ad,r=None,n=None,rough=.7,met=0,renk=(1,1,1),dis=None,alfa=False,tile=1,mr=None):
    m=bpy.data.materials.new(ad); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=met; b.inputs['Base Color'].default_value=(*renk,1)
    def im(p,ns): i=t.nodes.new('ShaderNodeTexImage'); i.image=bpy.data.images.load(p,check_existing=True); i.image.colorspace_settings.name='Non-Color' if ns else 'sRGB'; mp=t.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(tile,tile,tile); uv=t.nodes.new('ShaderNodeUVMap'); uv.uv_map='uv'; t.links.new(uv.outputs[0],mp.inputs[0]); t.links.new(mp.outputs[0],i.inputs[0]); return i
    if r:
        i=im(r,False); mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1; mx.inputs[7].default_value=(*renk,1); t.links.new(i.outputs[0],mx.inputs[6]); t.links.new(mx.outputs[2],b.inputs['Base Color'])
        if alfa: t.links.new(i.outputs[1],b.inputs['Alpha'])
    if n: i=im(n,True); nm=t.nodes.new('ShaderNodeNormalMap'); nm.uv_map='uv'; t.links.new(i.outputs[0],nm.inputs[1]); t.links.new(nm.outputs[0],b.inputs['Normal'])
    if mr:
        i=im(mr,True); sp=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(i.outputs[0],sp.inputs[0]); t.links.new(sp.outputs[1],b.inputs['Roughness']); t.links.new(sp.outputs[2],b.inputs['Metallic'])
    return m
def mh_mal(kl,mm):
    d={}; 
    for l in open(kl+'/'+mm,encoding='utf-8',errors='ignore'):
        q=l.split(None,1)
        if len(q)==2: d[q[0]]=q[1].strip()
    p=lambda k:kl+'/'+d[k] if k in d and os.path.exists(kl+'/'+d[k]) else None
    return mal_yap(mm,p('diffuseTexture'),p('normalmapTexture'),.75,alfa='transparent' in d and d['transparent'].lower()=='true')
def sahne(boy=1.85,ark=(.05,.055,.065)):
    s=C.scene; s.render.engine='CYCLES'; s.cycles.samples=24; s.cycles.use_denoising=True; s.view_settings.view_transform='AgX'; s.view_settings.look='AgX - Medium High Contrast'; w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(*ark,1); w.node_tree.nodes['Background'].inputs[1].default_value=1
    def L(p,g,r,b): d=bpy.data.lights.new('l','AREA'); d.energy=g; d.color=r; d.size=b; o=bpy.data.objects.new('l',d); s.collection.objects.link(o); o.location=p; o.rotation_euler=(V((0,0,1.1))-V(p)).to_track_quat('-Z','Y').to_euler()
    L((-2.2,-2.6,3.2),230,(1,.93,.84),1.2); L((2.8,-1.4,1.8),70,(.7,.82,1),2); L((1.2,2.8,2.6),260,(.75,.86,1),1); L((-1.8,2.6,1.4),110,(1,.8,.6),1)
    bpy.ops.mesh.primitive_plane_add(size=30); z=C.object; z.name='zemin'; z.data.materials.append(mal_yap('z',renk=(.09,.09,.1),rough=.8))
def cek(p,yon=0,uz=4.6,z=.95,lens=60,w=520,h=900,bak=None):
    import math; s=C.scene; c=bpy.data.objects.get('kam')
    if not c: c=bpy.data.objects.new('kam',bpy.data.cameras.new('kam')); s.collection.objects.link(c); s.camera=c
    c.data.lens=lens; b=V(bak or (0,0,z)); c.location=b+V((math.sin(yon)*uz,-math.cos(yon)*uz,uz*.06)); c.rotation_euler=(b-c.location).to_track_quat('-Z','Y').to_euler(); s.render.resolution_x=w; s.render.resolution_y=h; s.render.filepath=p; bpy.ops.render.render(write_still=True)
