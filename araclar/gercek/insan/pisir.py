# Parçaları tek ağ + tek doku yapar: görünmeyen yüzler silinir, sadeleşir, renk/normal/metal-parlaklık pişer, FBX çıkar
import sys
from ortak import *
import bmesh,cv2,time
RENK=os.environ.get('RENK','')   # kostüm rengi: yalnız renk dokusu yeniden pişer
def deri(ad,r,renk,koyu,damar=.35,rough=.55):
    # canavar teni: insan teninin parlaklığı alınır, yeni renge boyanır; damar ve kir lekesi eklenir
    m=mal_yap(ad,r,rough=rough); t=m.node_tree; b=t.nodes['Principled BSDF']; N=t.nodes.new; L=t.links.new; im=[n for n in t.nodes if n.type=='TEX_IMAGE'][0]; bw=N('ShaderNodeRGBToBW'); L(im.outputs[0],bw.inputs[0]); cr=N('ShaderNodeValToRGB'); cr.color_ramp.elements[0].position=.12; cr.color_ramp.elements[0].color=(*koyu,1); cr.color_ramp.elements[1].position=.62; cr.color_ramp.elements[1].color=(*renk,1); L(bw.outputs[0],cr.inputs[0]); ge=N('ShaderNodeNewGeometry'); no=N('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=7; no.inputs['Detail'].default_value=8; no.inputs['Distortion'].default_value=1.2; L(ge.outputs['Position'],no.inputs['Vector']); vo=N('ShaderNodeTexVoronoi'); vo.feature='DISTANCE_TO_EDGE'; vo.inputs['Scale'].default_value=11; wn=N('ShaderNodeMix'); wn.data_type='VECTOR'; wn.inputs[0].default_value=.12; L(ge.outputs['Position'],wn.inputs[4]); L(no.outputs[1],wn.inputs[5]); L(wn.outputs[1],vo.inputs['Vector']); mr=N('ShaderNodeMapRange'); mr.inputs[1].default_value=0; mr.inputs[2].default_value=.045; mr.inputs[3].default_value=1-damar; mr.inputs[4].default_value=1; L(vo.outputs[0],mr.inputs[0]); m2=N('ShaderNodeMapRange'); m2.inputs[1].default_value=.35; m2.inputs[2].default_value=.62; m2.inputs[3].default_value=.62; m2.inputs[4].default_value=1.12; L(no.outputs[0],m2.inputs[0]); mu=N('ShaderNodeMath'); mu.operation='MULTIPLY'; L(mr.outputs[0],mu.inputs[0]); L(m2.outputs[0],mu.inputs[1]); vm=N('ShaderNodeVectorMath'); vm.operation='SCALE'; L(cr.outputs[0],vm.inputs[0]); L(mu.outputs[0],vm.inputs[3]); L(vm.outputs[0],b.inputs['Base Color']); bu=N('ShaderNodeBump'); bu.inputs['Strength'].default_value=.5; bu.inputs['Distance'].default_value=.004; L(mu.outputs[0],bu.inputs['Height']); L(bu.outputs[0],b.inputs['Normal']); return m
def yon24(): return [V((math.sin(a)*math.sin(b),math.cos(a)*math.sin(b),math.cos(b))) for b in(.25,.8,1.25) for a in [2*pi*i/8+b for i in range(8)]]
def gizli_sil(I,adlar,uz=.9):
    V0=[];F=[]
    for o in I.parca:
        n=len(V0); V0+=[v.co.copy() for v in o.data.vertices]; F+=[[i+n for i in p.vertices] for p in o.data.polygons]
    T=BVHTree.FromPolygons(V0,F); Y=yon24()
    for o in I.parca:
        if not o.name.startswith(adlar): continue
        bm=bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); bm.normal_update(); gor=set()
        for f in bm.faces:
            c=f.calc_center_median()+f.normal*.002; q=V((0,0,1)).rotation_difference(f.normal)
            for y in Y:
                h=T.ray_cast(c,q@y,uz)
                if h[0] is None: gor.add(f.index); break
        for _ in range(2): gor|={g.index for f in bm.faces if f.index in gor for v in f.verts for g in v.link_faces}
        n0=len(bm.faces); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.index not in gor],context='FACES'); bm.to_mesh(o.data); bm.free(); print('  gizli',o.name,n0,'->',len(o.data.polygons))
def sade(o,hedef):
    n=sum(len(p.vertices)-2 for p in o.data.polygons)
    if n<=hedef: return
    tek([o]); m=o.modifiers.new('d','DECIMATE'); m.ratio=hedef/n; m.use_collapse_triangulate=True; bpy.ops.object.modifier_move_to_index(modifier='d',index=0); bpy.ops.object.modifier_apply(modifier='d')
def atlas(I,N,ortakuv,carpan):
    # ortakuv: aynı küçük alanı paylaşan parçalar (tüyler); carpan: doku payı artırılacak parçalar
    top=[o for o in I.parca if not o.name.startswith(tuple(ortakuv))]; k=len(ortakuv); pay=.10 if k else 0; I.pay=pay
    for o in I.parca:
        a=o.data.uv_layers.new(name='atlas'); a.data.foreach_set('uv',np.array([c for d in o.data.uv_layers['uv'].data for c in d.uv],np.float32)); o.data.uv_layers.active=a
    tek(top); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode='OBJECT')
    for o in top:
        s=next((c for a,c in carpan.items() if o.name.startswith(a)),1)
        if s!=1: d=o.data.uv_layers['atlas'].data; u=np.zeros(len(d)*2,np.float32); d.foreach_get('uv',u); d.foreach_set('uv',u*s)
    tek(top); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True,rotate_method='CARDINAL',margin_method='FRACTION',margin=2.2/N,shape_method='AABB',scale=True); bpy.ops.object.mode_set(mode='OBJECT')
    for o in I.parca:
        d=o.data.uv_layers['atlas'].data; u=np.zeros(len(d)*2,np.float32); d.foreach_get('uv',u); u=u.reshape(-1,2)
        if o in top: u*= (1-pay)
        else: j=[i for i,a in enumerate(ortakuv) if o.name.startswith(a)][0]; u=np.clip(u,0,1)*[(1-pay)/k-.012,pay-.012]+[j*(1-pay)/k+.006,1-pay+.006]
        d.foreach_set('uv',u.ravel())
def birles(I,silah='Silah'):
    S=[]
    for n,l in (('Beden',[o for o in I.parca if not o.name.startswith(silah)]),('Silah',[o for o in I.parca if o.name.startswith(silah)])):
        if l: tek(l); bpy.ops.object.join(); o=C.view_layer.objects.active; o.name=n; o.data.name=n; S.append(o)
    I.parca=S
def pisir(I,ad,N=2048,ao=.45,aou=.16,ornek=20):
    birles(I)
    s=C.scene; s.render.engine='CYCLES'; s.cycles.use_denoising=False; s.render.bake.margin=6; s.render.bake.margin_type='EXTEND'; s.render.bake.use_clear=False; 
    if not s.world: s.world=bpy.data.worlds.new('w')
    mats={m for o in I.parca for m in o.data.materials}; R={}; im={}
    for m in mats:
        t=m.node_tree; b=t.nodes['Principled BSDF']; d=t.nodes.new('ShaderNodeTexImage'); d.name='HEDEF'; o=[n for n in t.nodes if n.type=='OUTPUT_MATERIAL'][0]; e=t.nodes.new('ShaderNodeEmission'); al=b.inputs['Alpha']; [t.links.remove(l) for l in list(al.links)]; al.default_value=1; R[m]=(t,b,d,o,e)
    def bak(k,tur,orn,ns):
        i=bpy.data.images.new(ad+k,N,N,alpha=False,float_buffer=False); i.colorspace_settings.name='Non-Color' if ns else 'sRGB'; im[k]=i; s.cycles.samples=orn
        for m,(t,b,d,o,e) in R.items(): d.image=i; t.nodes.active=d; [n.select_set(False) if hasattr(n,'select_set') else setattr(n,'select',False) for n in t.nodes]; d.select=True
        t0=time.time()
        for j,q in enumerate(I.parca): tek([q]); q.data.uv_layers.active=q.data.uv_layers['atlas']; q.data.uv_layers['atlas'].active_render=True; bpy.ops.object.bake(type=tur)
        a=np.zeros(N*N*4,np.float32); i.pixels.foreach_get(a); print('  pişti',k,round(time.time()-t0,1),'sn'); return a.reshape(N,N,4)[::-1,:,:3]
    for m,(t,b,d,o,e) in R.items():
        c=b.inputs['Base Color']
        if c.links: t.links.new(c.links[0].from_socket,e.inputs[0])
        else: e.inputs[0].default_value=c.default_value
        t.links.new(e.outputs[0],o.inputs[0])
    renk=bak('_r','EMIT',4,False)
    for m,(t,b,d,o,e) in R.items():
        [t.links.remove(l) for l in list(e.inputs[0].links)]; cc=t.nodes.new('ShaderNodeCombineColor'); 
        for k,n in ((0,'Metallic'),(1,'Roughness')):
            q=b.inputs[n]
            if q.links: t.links.new(q.links[0].from_socket,cc.inputs[k])
            else: cc.inputs[k].default_value=q.default_value
        t.links.new(cc.outputs[0],e.inputs[0])
    P='/tmp/mh/cik/'; os.makedirs(P,exist_ok=True); y=lambda x:(np.clip(x,0,1)*255+.5).astype(np.uint8); AF=P+ad+'_ao.png'
    if RENK and os.path.exists(AF): a=cv2.imread(AF,0).astype(np.float32)/255; r=renk*(1-ao+ao*np.power(a,1.15))[...,None]; cv2.imwrite(P+f'kos_{ad}_{RENK}_r.png',y(r)[...,::-1]); return P
    mr=bak('_m','EMIT',4,True)
    for m,(t,b,d,o,e) in R.items(): t.links.new(b.outputs[0],o.inputs[0])
    nor=bak('_n','NORMAL',4,True); s.world.light_settings.distance=aou; a=bak('_a','AO',ornek,True)[...,0]; a=cv2.GaussianBlur(a,(0,0),1.2); a=np.clip(a*1.08,0,1); a[:int(N*I.pay)]=.92; cv2.imwrite(AF,y(a))
    r=renk*(1-ao+ao*np.power(a,1.15))[...,None]; cv2.imwrite(P+ad+'_r.png',y(r)[...,::-1]); cv2.imwrite(P+ad+'_n.png',y(nor)[...,::-1]); g=np.dstack([mr[...,0]]*3+[(1-mr[...,1])*(.55+.45*a)]); cv2.imwrite(P+ad+'_m.png',y(g)[...,[2,1,0,3]]); return P
def cift_ac(o):
    # iki yanı görünen ince parçalar: arkaya çevrik kopya (aynı doku yeri)
    g=o.vertex_groups.get('cift')
    if not g: return
    b=bmesh.new(); b.from_mesh(o.data); d=b.verts.layers.deform.active; l=[f for f in b.faces if all(g.index in v[d] for v in f.verts)]; r=bmesh.ops.duplicate(b,geom=l); y=[f for f in r['geom'] if isinstance(f,bmesh.types.BMFace)]; bmesh.ops.reverse_faces(b,faces=y); vs={v for f in y for v in f.verts}; b.normal_update()
    for v in vs: v.co+=v.normal*.0015
    b.to_mesh(o.data); b.free(); o.vertex_groups.remove(o.vertex_groups['cift']); print('  çift yüz',len(l))
def tekle(I,ad,silah='Silah'):
    m=mal_yap('kut_'+ad,*(f'/tmp/mh/cik/{ad}_{k}.png' for k in 'rn')); t=m.node_tree; b=t.nodes['Principled BSDF']; i=t.nodes.new('ShaderNodeTexImage'); i.image=bpy.data.images.load(f'/tmp/mh/cik/{ad}_m.png'); i.image.colorspace_settings.name='Non-Color'; i.image.alpha_mode='CHANNEL_PACKED'; s=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(i.outputs[0],s.inputs[0]); t.links.new(s.outputs[0],b.inputs['Metallic']); q=t.nodes.new('ShaderNodeMath'); q.operation='SUBTRACT'; q.inputs[0].default_value=1; t.links.new(i.outputs[1],q.inputs[1]); t.links.new(q.outputs[0],b.inputs['Roughness'])
    S=[]
    for w in I.parca:
        n=w.name; l=[w]
        for o in l:
            for u in list(o.data.uv_layers):
                if u.name!='atlas': o.data.uv_layers.remove(u)
            o.data.uv_layers[0].name='uv'; o.data.materials.clear(); o.data.materials.append(m)
        o=w; cift_ac(o); o.modifiers.clear(); q=o.modifiers.new('a','ARMATURE'); q.object=I.A; o.parent=I.A; S.append(o)
    I.parca=S; return S
def fbx(I,ad,S=None): S=S or I.parca; tek([I.A,*S]); bpy.ops.export_scene.fbx(filepath=f'/tmp/mh/cik/{ad}.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',use_armature_deform_only=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('FBX',ad,[(o.name,sum(len(p.vertices)-2 for p in o.data.polygons)) for o in S])
def bitir(I,ad,sil,butce,ortakuv,carpan,N=2048,hafif=6500,ozel=()):
    # ozel: pişmeyen, kendi malzemesiyle kalan parçalar (ışıyan kor)
    ay=[o for o in I.parca if o.name.startswith(tuple(ozel))] if ozel else []; I.parca=[o for o in I.parca if o not in ay]
    gizli_sil(I,sil)
    for o in I.parca:
        for a,h in butce.items():
            if o.name.startswith(a): sade(o,h)
    sy={}
    for o in I.parca: a=re.split(r'[.\d]',o.name)[0]; sy[a]=sy.get(a,0)+sum(len(p.vertices)-2 for p in o.data.polygons)
    print('DAGILIM',sorted(sy.items(),key=lambda x:-x[1])); print('TOPLAM',sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in I.parca)); atlas(I,N,ortakuv,carpan); pisir(I,ad,N)
    if RENK: print('RENK TAMAM',ad,RENK); sys.exit()
    S=tekle(I,ad)
    if ay:
        for o in ay: [o.data.uv_layers.remove(u) for u in list(o.data.uv_layers) if u.name!='uv']; o.modifiers.clear()
        an=[o.name for o in S]; w=next(o for o in S if o.name==('Silah' if 'Silah' in an else 'Beden')); tek([w,*ay]); bpy.ops.object.join(); I.parca=S=[next(o for o in bpy.data.objects if o.name==n) for n in an]
    fbx(I,ad)
    bpy.ops.wm.save_as_mainfile(filepath=f'/tmp/mh/{ad}2.blend')
