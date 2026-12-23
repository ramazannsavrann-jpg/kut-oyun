# Yay, çekiç ve asayı ele takar, sırttaki parçaları göğse bağlar: silah.py ad
import bpy,sys,math,bmesh
from mathutils import Vector as V,Matrix
ad=sys.argv[1]; bpy.ops.wm.open_mainfile(filepath=f'cikti/{ad}.blend'); C=bpy.context; A=bpy.data.objects['Iskelet']; B=A.data.bones
def tek(l):
    for o in bpy.data.objects: o.select_set(False)
    for o in l: o.select_set(True)
    C.view_layer.objects.active=l[0]
def bagla(o,k):
    o.vertex_groups.clear(); g=o.vertex_groups.new(name=k); g.add(range(len(o.data.vertices)),1,'REPLACE'); o.parent=A
    if not any(m.type=='ARMATURE' for m in o.modifiers): m=o.modifiers.new('a','ARMATURE'); m.object=A
if ad=='avci':
    o=bpy.data.objects['LOW_bow']; me=o.data; bm=bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); g=set(); sec=[]; ip=[]
    for v in bm.verts:
        if v.index in g: continue
        st=[v];g.add(v.index);p=[]
        while st:
            q=st.pop();p.append(q)
            for e in q.link_edges:
                w=e.other_vert(q)
                if w.index not in g:g.add(w.index);st.append(w)
        z0=min(q.co.z for q in p); z1=max(q.co.z for q in p)
        if z1-z0>1.05: (ip if len(p)<60 else sec).extend(p)
    a=V((0,0,0))+sum((v.co for v in sec),V())/len(sec); u=max(sec,key=lambda v:v.co.z).co-min(sec,key=lambda v:v.co.z).co; z=u.normalized(); s=sum((v.co for v in ip),V())/len(ip)-a; s=(s-z*s.dot(z)); print('YAY',len(sec),len(ip),round(u.length,2),round(s.length,3)); s.normalize(); y=z.cross(s)
    R=Matrix((s,y,z)).transposed().to_4x4(); H=B['LeftHand'].head_local+V((.07,0,-.01)); hz=V((0,0,1)); hs=V((-1,0,0)); T=Matrix((hs,hz.cross(hs),hz)).transposed().to_4x4(); orta=sorted(sec,key=lambda v:abs((v.co-a).dot(z)))[:12]; kab=sum((v.co for v in orta),V())/12; M=Matrix.Translation(H)@T@R.inverted()@Matrix.Translation(-kab); ic={v.index for v in sec+ip}
    for v in sec+ip: v.co=M@v.co
    bm.to_mesh(me); bm.free(); o.vertex_groups.clear(); e=o.vertex_groups.new(name='LeftHand'); e.add(list(ic),1,'REPLACE'); c=o.vertex_groups.new(name='UpperChest'); c.add([i for i in range(len(me.vertices)) if i not in ic],1,'REPLACE')
if ad=='ocakli':
    bpy.ops.import_scene.gltf(filepath='ph/ornate_war_hammer/ornate_war_hammer.gltf'); o=[x for x in C.selected_objects if x.type=='MESH'][0]; tek([o]); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); print('CEKIC',[round(x,2) for x in o.dimensions]); vs=[v.co for v in o.data.vertices]; e=max(range(3),key=lambda i:o.dimensions[i]); lo=min(v[e] for v in vs); hi=max(v[e] for v in vs); gen=lambda t:max((abs(v[(e+1)%3]) + abs(v[(e+2)%3]) for v in vs if abs(v[e]-t)<(hi-lo)*.12),default=0)
    ucu=hi if gen(hi)>gen(lo) else lo; d=V((0,0,0)); d[e]=1 if ucu==hi else -1; b=1.05/(hi-lo); q=d.rotation_difference(V((0,-1,0))).to_matrix().to_4x4(); k=V((0,0,0)); k[e]=lo+(hi-lo)*(.3 if ucu==hi else .7); H=B['RightHand'].head_local+V((-.06,-.01,-.01)); o.data.transform(Matrix.Translation(H)@Matrix.Scale(b,4)@q@Matrix.Translation(-k)); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('cekic')); o.name='Cekic'; bagla(o,'RightHand')
if ad=='kam':
    H=B['RightHand'].head_local+V((-.05,0,-.02)); bm=bmesh.new(); S=8; hal=[]; uv=bm.loops.layers.uv.new(); n=12
    for i in range(n+1):
        t=i/n; x=-.95+1.75*t; r=.021-.006*abs(t-.4)+(.018 if i>=n-1 else 0); eg=V((0,math.sin(t*9)*.012,math.cos(t*7)*.012)); hal.append([bm.verts.new(H+eg+V((x,math.cos(a/S*math.tau)*r,math.sin(a/S*math.tau)*r))) for a in range(S)])
    for i in range(n):
        for a in range(S):
            f=bm.faces.new((hal[i][a],hal[i][(a+1)%S],hal[i+1][(a+1)%S],hal[i+1][a])); f.material_index=0
            for l,(p,q) in zip(f.loops,((a,i),(a+1,i),(a+1,i+1),(a,i+1))): l[uv].uv=(p/S,q/3)
    N=len(bm.faces); bmesh.ops.create_icosphere(bm,subdivisions=2,radius=.065,matrix=Matrix.Translation(H+V((.88,0,0))))
    for k in range(4):
        a=k/4*math.tau; bmesh.ops.create_cone(bm,cap_ends=True,segments=5,radius1=.016,radius2=.003,depth=.26,matrix=Matrix.Translation(H+V((.86,math.cos(a)*.075,math.sin(a)*.075)))@Matrix.Rotation(math.pi/2,4,'Y'))
    bm.faces.ensure_lookup_table(); m=bpy.data.meshes.new('Asa'); 
    for f in bm.faces[N:N+80]: f.material_index=1
    bm.normal_update(); bm.to_mesh(m); o=bpy.data.objects.new('Asa',m); C.scene.collection.objects.link(o); [m.materials.append(bpy.data.materials.new(x)) for x in('asa','asakor')]; [setattr(p,'use_smooth',True) for p in m.polygons]; bagla(o,'RightHand')
ms=[x for x in bpy.data.objects if x.type=='MESH' and x.parent==A]; tek([A,*ms]); bpy.ops.export_scene.fbx(filepath=f'/home/claude/kut-oyun/unity/KUT/Assets/KUT/Gercek/Kisi/{ad}.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('OK',ad,[x.name for x in ms])
bpy.ops.wm.save_as_mainfile(filepath=f'cikti/{ad}_son.blend')
