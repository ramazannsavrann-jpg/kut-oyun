import bpy,math,random,os,shutil,glob
from mathutils import Vector,Matrix
U='/home/claude/kut-oyun/unity/KUT/Assets/KUT/Gercek/'
def bos(): bpy.ops.wm.read_factory_settings(use_empty=True)
def yaz(n):
    for o in bpy.context.scene.objects: o.select_set(o.type=='MESH')
    bpy.ops.export_scene.fbx(filepath=U+'Cevre/'+n+'.fbx',use_selection=True,object_types={'MESH'},bake_anim=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP',mesh_smooth_type='FACE'); print('OK',n,sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in bpy.context.scene.objects if o.type=='MESH'))
for ad,hedef in dict(rock_moss_set_01=5000,rock_09=1800,boulder_01=2200,tree_stump_01=2200,shrub_03=6000,fern_02=2500,stone_fire_pit=2500,wine_barrel_01=1800,dead_tree_trunk=2200,antique_estoc=1500,kite_shield=1500,ornate_war_hammer=1500).items():
    bos(); bpy.ops.import_scene.gltf(filepath=f'ph/{ad}/{ad}.gltf'); ms=[o for o in bpy.context.scene.objects if o.type=='MESH']; t=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in ms)
    for o in ms:
        bpy.context.view_layer.objects.active=o
        for x in ms: x.select_set(x==o)
        if hedef<t: d=o.modifiers.new('d','DECIMATE'); d.ratio=hedef/t; bpy.ops.object.modifier_apply(modifier='d')
        for p in o.data.polygons: p.use_smooth=True
    yaz(ad)
    for k in glob.glob(f'ph/{ad}/textures/*'):
        n=os.path.basename(k)
        if any(q in n for q in('diff','nor_gl','arm','rough')): shutil.copy(k,U+'Doku/'+n)
def agac(ad,boy,n,tohum):
    bos(); r=random.Random(tohum); V=[];F=[];UV=[];M=[]
    S=9; K=7
    for k in range(K+1):
        z=boy*k/K; q=.23*(1-k/K)**.8*(boy/9)+.02
        if k==0:q*=1.35
        for i in range(S+1): a=i/S*math.tau; V.append((math.cos(a)*q,math.sin(a)*q,z)); UV.append((i/S*2,z/1.6))
    for k in range(K):
        for i in range(S): a=k*(S+1)+i; F.append((a,a+1,a+S+2,a+S+1)); M.append(0)
    for i in range(n):
        t=i/n; z=boy*(.13+.84*t); L=(.36*boy*(1-t)**.85+.32)*r.uniform(.8,1.15); a=i*2.39996+r.uniform(-.3,.3); eg=math.radians(-8-20*(1-t)+r.uniform(-7,7)+55*max(0,t-.8)*3); w=L*.66
        ile=Vector((math.cos(a)*math.cos(eg),math.sin(a)*math.cos(eg),math.sin(eg))); yan=Vector((-math.sin(a),math.cos(a),0)); up=ile.cross(yan)*-1; o=Vector((0,0,z))
        for s in(1,-1):
            b=len(V); e=yan*s*w*.5+up*(-.22*w); V+= [o,o+ile*L,o+ile*L+e,o+e]; UV+=[(.5,0),(.5,1),(.5+.5*s,1),(.5+.5*s,0)]; F.append((b,b+1,b+2,b+3)); M.append(1)
    m=bpy.data.meshes.new(ad); m.from_pydata([tuple(v) for v in V],[],F); u=m.uv_layers.new()
    for l in m.loops: u.data[l.index].uv=UV[l.vertex_index]
    m.materials.append(bpy.data.materials.new('govde')); m.materials.append(bpy.data.materials.new('dal'))
    for p,k in zip(m.polygons,M): p.material_index=k; p.use_smooth=True
    # dal normalleri dışa ve yukarı: yumuşak ışık
    nr=[]
    for l in m.loops:
        v=m.vertices[l.vertex_index].co
        if l.vertex_index<(K+1)*(S+1): nr.append(Vector((v.x,v.y,.02)).normalized())
        else: nr.append(Vector((v.x,v.y,.9+.25*v.length)).normalized())
    m.normals_split_custom_set([tuple(x) for x in nr]); o=bpy.data.objects.new(ad,m); bpy.context.scene.collection.objects.link(o); yaz(ad)
agac('cam1',9,95,1); agac('cam2',7,80,2); agac('cam3',11,110,3)
for k in glob.glob('kart/*.png'): shutil.copy(k,U+'Doku/')
for t in 'sparse_grass leafy_grass forrest_ground_01 brown_mud_leaves_01 cobblestone_floor_08 rock_face_03 stony_dirt_path pine_bark'.split():
    for k in('Diffuse','nor_gl','arm'):
        if os.path.exists(f'ph/{t}/{k}.jpg'): shutil.copy(f'ph/{t}/{k}.jpg',f'{U}Doku/{t}_{k}.jpg')
