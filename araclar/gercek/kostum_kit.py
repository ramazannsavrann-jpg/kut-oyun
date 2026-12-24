# Kostüm modellerini ortak iskelete oturtur (T duruşu, metre, FBX): kostum_kit.py spartan|rahip
import bpy,sys,re,os
from mathutils import Vector as V,Matrix
from mathutils.kdtree import KDTree
ad=sys.argv[1]; C=bpy.context; D='/home/claude/gercek/'
def tek(l):
    for o in bpy.data.objects: o.select_set(False)
    for o in l: o.select_set(True)
    C.view_layer.objects.active=l[0]
S2=((1,'Left'),(-1,'Right'))
if ad=='spartan':
    boy=1.98; bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.wm.obj_import(filepath='src/spartan/x/Spartan Achilles/mesh.obj'); o=[x for x in bpy.data.objects if x.type=='MESH'][0]; tek([o]); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.remove_doubles(threshold=.001); bpy.ops.mesh.separate(type='LOOSE'); bpy.ops.object.mode_set(mode='OBJECT')
    P=[x for x in bpy.data.objects if x.type=='MESH']; body=max(P,key=lambda x:len(x.data.vertices)); vs=[v.co for v in body.data.vertices]
    def ort(c): p=[v for v in vs if c(v)]; return sum(p,V())/max(1,len(p))
    a=bpy.data.armatures.new('Iskelet'); A=bpy.data.objects.new('Iskelet',a); C.scene.collection.objects.link(A); tek([A]); bpy.ops.object.mode_set(mode='EDIT')
    def B(n,h,t,p=None): b=a.edit_bones.new(n); b.head=V(h); b.tail=V(t); b.parent=a.edit_bones.get(p) if p else None
    y=lambda z,w=9: ort(lambda v:abs(v.z-z)<3 and abs(v.x)<w).y
    B('Hips',(0,y(54),54),(0,y(60),60)); B('Spine',(0,y(60),60),(0,y(68),68),'Hips'); B('Chest',(0,y(68),68),(0,y(80),80),'Spine'); B('Neck',(0,y(83,4),83),(0,y(87,4),87.5),'Chest'); B('Head',(0,y(88,4),87.5),(0,y(95,4),100),'Neck')
    for s,g in S2:
        k=lambda x:ort(lambda v:abs(v.x*s-x)<1.6 and v.z>52); b=lambda z:ort(lambda v:v.x*s>1 and abs(v.z-z)<2 and abs(v.x)<19)
        om=V((s*12.5,k(13).y,79)); di,el=k(22.5),k(32); print(g,om,di,el); B(g+'Shoulder',(s*3,om.y,80),om,'Chest'); B(g+'UpperArm',om,di,g+'Shoulder'); B(g+'LowerArm',di,el,g+'UpperArm'); B(g+'Hand',el,k(37),g+'LowerArm')
        ka,dz,bi=b(50),b(28),b(6); B(g+'UpperLeg',(ka.x,ka.y,51),dz,'Hips'); B(g+'LowerLeg',dz,bi,g+'UpperLeg'); B(g+'Foot',bi,(bi.x,bi.y-8,1),g+'LowerLeg')
    bpy.ops.object.mode_set(mode='OBJECT'); tek([A]); body.select_set(True); C.view_layer.objects.active=A; bpy.ops.object.parent_set(type='ARMATURE_AUTO'); print('AGIRLIKSIZ',sum(1 for v in body.data.vertices if not v.groups))
    kd=KDTree(len(vs)); [kd.insert(v,i) for i,v in enumerate(vs)]; kd.balance(); ga={g.index:g.name for g in body.vertex_groups}; W=[{ga[g.group]:g.weight for g in v.groups} for v in body.data.vertices]
    for q in P:
        if q==body: continue
        c=[v.co for v in q.data.vertices]; lo=min(v.z for v in c); hi=max(v.z for v in c); yo=sum(v.y for v in c)/len(c); xo=abs(sum(v.x for v in c)/len(c)); G={}
        for v in q.data.vertices:
            if lo>86: d={'Head':1}
            elif len(c)==111: u=max(0,min(1,(v.co.z-50)/26)); d={'Chest':u,'Hips':1-u}          # pelerin
            elif hi<58 and lo>32:                                                              # etek ve şeritler
                u=max(0,min(.62,(54-v.co.z)/20)); s='Left' if v.co.x>0 else 'Right'; m=min(1,abs(v.co.x)/6); d={'Hips':1-u*m,s+'UpperLeg':u*m}
            else:
                d={}
                for co,i,di in kd.find_n(v.co,4):
                    for n,w in W[i].items(): d[n]=d.get(n,0)+w/(di+.05)
            t=sum(d.values()) or 1
            for n,w in d.items(): G.setdefault(n,q.vertex_groups.get(n) or q.vertex_groups.new(name=n)).add([v.index],w/t,'REPLACE')
        q.parent=A; m=q.modifiers.new('A','ARMATURE'); m.object=A
    ms=P
else:
    boy=2.02; bpy.ops.wm.open_mainfile(filepath='src/karapriest/p.blend',use_scripts=False); A=bpy.data.objects['metarig']; ms=[bpy.data.objects[n] for n in('body','helmet','mantle','robe','stripes')]; T={'hips':'Hips','spine':'Spine','chest':'Chest','neck':'Neck','head':'Head','shoulder':'Shoulder','upper_arm':'UpperArm','forearm':'LowerArm','hand':'Hand','thigh':'UpperLeg','shin':'LowerLeg','foot':'Foot','toe':'Toes'}
    def hum(n):
        m=re.match(r'^([a-z_]+)(?:\.(L|R))?$',n); return ({'L':'Left','R':'Right',None:''}[m[2]]+T[m[1]]) if m and m[1] in T else None
    if C.mode!='OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
    yk=bpy.data.collections.new('y'); C.scene.collection.children.link(yk)
    for o in [A,*ms]: yk.objects.link(o); o.hide_set(False); o.hide_viewport=False; o.hide_select=False
    A.data.pose_position='REST'; A.animation_data_clear()
    for b in A.pose.bones:
        for c in list(b.constraints): b.constraints.remove(c)
        b.matrix_basis=Matrix()
    C.view_layer.update()
    for o in ms:
        tek([o]); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        for q in list(o.modifiers): o.modifiers.remove(q)
        if o.data.shape_keys: bpy.ops.object.shape_key_remove(all=True)
        bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
        if 'final' in o.data.uv_layers and len(o.data.uv_layers)>1: 
            o.data.uv_layers['final'].active_render=True; [o.data.uv_layers.remove(u) for u in list(o.data.uv_layers) if u.name!='final']
    tek([A]); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); par={b.name:b.parent.name if b.parent else None for b in A.data.bones}; print({b.name:(b.parent and b.parent.name,[round(x,2) for x in b.head_local]) for b in A.data.bones if hum(b.name)})
    def hedef(n):
        while n and not hum(n): n=par.get(n)
        return hum(n) if n else None
    for o in ms:
        Y=[]
        for v in o.data.vertices:
            d={}
            for g in v.groups:
                n=o.vertex_groups[g.group].name; n=hedef(n) if n in par else None
                if n and g.weight>0: d[n]=d.get(n,0)+g.weight
            Y.append(d or {'Head':1} if o.name=='helmet' else d or {'Hips':1})
        o.vertex_groups.clear(); G={}
        for i,d in enumerate(Y):
            t=sum(d.values()); [G.setdefault(n,o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([i],w/t,'REPLACE') for n,w in d.items()]
    tek([A]); bpy.ops.object.mode_set(mode='EDIT'); eb=A.data.edit_bones
    for b in list(eb): b.use_connect=False
    for b in list(eb):
        if not hum(b.name): eb.remove(b)
    for b in list(eb): b.name='x_'+hum(b.name)
    for b in list(eb): b.name=b.name[2:]
    U={'Hips':None,'Spine':'Hips','Chest':'Spine','Neck':'Chest','Head':'Neck'}
    for _,s in S2: U.update({s+'Shoulder':'Chest',s+'UpperArm':s+'Shoulder',s+'LowerArm':s+'UpperArm',s+'Hand':s+'LowerArm',s+'UpperLeg':'Hips',s+'LowerLeg':s+'UpperLeg',s+'Foot':s+'LowerLeg',s+'Toes':s+'Foot'})
    for b in eb: b.parent=eb.get(U[b.name]) if U.get(b.name) else None
    bpy.ops.object.mode_set(mode='OBJECT')
    for o in ms: o.parent=A; m=o.modifiers.new('A','ARMATURE'); m.object=A
A.data.pose_position='POSE'; C.view_layer.update()
def hizala(n,c,h):
    b=A.pose.bones.get(n); e=A.pose.bones.get(c) if c else None; a=b.head.copy(); t=(e.head if e else b.tail)-a; q=t.rotation_difference(V(h)); b.matrix=Matrix.Translation(a)@q.to_matrix().to_4x4()@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
for _,s in S2:
    x=1 if A.data.bones[s+'UpperArm'].head_local.x>0 else -1; hizala(s+'UpperArm',s+'LowerArm',(x,0,0)); hizala(s+'LowerArm',s+'Hand',(x,0,0)); hizala(s+'Hand',None,(x,0,0)); hizala(s+'UpperLeg',s+'LowerLeg',(x*.05,0,-1)); hizala(s+'LowerLeg',s+'Foot',(x*.02,0,-1))
for o in ms: tek([o]); [bpy.ops.object.modifier_apply(modifier=m.name) for m in list(o.modifiers)]
tek([A]); bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode='OBJECT')
pts=[v.co for o in ms for v in o.data.vertices]; lo=min(p.z for p in pts); hi=max(p.z for p in pts); k=boy/(hi-lo); cx=A.data.bones['Hips'].head_local; M=Matrix.Scale(k,4)@Matrix.Translation((-cx.x,-cx.y,-lo))
for o in ms: o.parent=None; o.matrix_world=Matrix(); o.data.transform(M)
A.data.transform(M)
if ad=='spartan': tek(ms); bpy.ops.object.join(); ms=[C.view_layer.objects.active]; ms[0].name='spartan'; ms[0].data.materials.clear(); ms[0].data.materials.append(bpy.data.materials.new('spartan')); tek(ms); s=ms[0].modifiers.new('s','SUBSURF'); s.levels=1; bpy.ops.object.modifier_apply(modifier='s')
for o in ms:
    o.parent=A; q=o.modifiers.new('a','ARMATURE'); q.object=A
    for p in o.data.polygons: p.use_smooth=True
tek([A,*ms]); bpy.ops.export_scene.fbx(filepath=f'{D}cikti/{ad}.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',use_armature_deform_only=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
if ad=='rahip':
    os.makedirs('tex/rahip',exist_ok=True)
    for i in bpy.data.images:
        if i.packed_file: open(f'tex/rahip/{re.sub("[ .]","_",i.name)}.img','wb').write(bytes(i.packed_file.data))
bpy.ops.wm.save_as_mainfile(filepath=f'{D}cikti/{ad}.blend'); print('TAMAM',ad,[(o.name,sum(len(p.vertices)-2 for p in o.data.polygons),[m and m.name for m in o.data.materials],[round(x,2) for x in o.dimensions]) for o in ms])
