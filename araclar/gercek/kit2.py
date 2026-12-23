# Devin Omzu'nun düşmanları: ortak iskelet, T duruşu, metre ölçüsü, FBX. kit2.py ad
import bpy,sys,re,os
from mathutils import Vector as V,Matrix
ad=sys.argv[1]; D='/home/claude/gercek/'; C=bpy.context
def tek(l):
    for o in bpy.data.objects: o.select_set(False)
    for o in l: o.select_set(True)
    C.view_layer.objects.active=l[0]
LR={'L':'Left','R':'Right','Left':'Left','Right':'Right'}
def adla(n):
    if ad=='boga':
        m=re.match(r'(Thigh|Shin|Foot|Upperarm|Forearm|Hand)\.(Left|Right)$',n)
        if m: return m[2]+{'Thigh':'UpperLeg','Shin':'LowerLeg','Foot':'Foot','Upperarm':'UpperArm','Forearm':'LowerArm','Hand':'Hand'}[m[1]]
        return {'Hip':'Hips','Back':'Spine','Head':'Head'}.get(n)
    m=re.match(r'(Thigh|Leg|Foot|Shoulder|Arm|Forearm|Hand)_(L|R)$',n)
    if m: return LR[m[2]]+{'Thigh':'UpperLeg','Leg':'LowerLeg','Foot':'Foot','Shoulder':'Shoulder','Arm':'UpperArm','Forearm':'LowerArm','Hand':'Hand'}[m[1]]
    return {'Hips':'Hips','Spine1':'Spine','Spine2':'Chest','Spine3':'UpperChest','Neck':'Neck','Head':'Head','Tree-Root':'Agac'}.get(n)
if ad=='iblis':
    bpy.ops.wm.open_mainfile(filepath=D+'src/iblis/demon.blend',use_scripts=False); o=max((x for x in bpy.data.objects if x.type=='MESH'),key=lambda x:len(x.data.polygons)); o.hide_set(False); o.modifiers.clear(); tek([o]); bpy.ops.object.mode_set(mode='OBJECT') if C.mode!='OBJECT' else 0; bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); o.vertex_groups.clear(); ms=[o]
    vs=[v.co for v in o.data.vertices]
    def ort(c): p=[v for v in vs if c(v)]; return sum(p,V())/max(1,len(p))
    a=bpy.data.armatures.new('Iskelet'); A=bpy.data.objects.new('Iskelet',a); C.scene.collection.objects.link(A); tek([A]); bpy.ops.object.mode_set(mode='EDIT')
    def B(n,h,t,p=None): b=a.edit_bones.new(n); b.head=V(h); b.tail=V(t); b.parent=a.edit_bones.get(p) if p else None
    y=lambda z,w=.2: ort(lambda v:abs(v.z-z)<.05 and abs(v.x)<w).y
    B('Hips',(0,y(1.0),1.0),(0,y(1.12),1.12)); B('Spine',(0,y(1.12),1.12),(0,y(1.32),1.32),'Hips'); B('Chest',(0,y(1.32),1.32),(0,y(1.58),1.58),'Spine'); B('Neck',(0,y(1.6,.08),1.6),(0,y(1.7,.08),1.7),'Chest'); B('Head',(0,y(1.7,.1),1.7),(0,y(1.9,.1),1.93),'Neck')
    for s,g in((1,'Left'),(-1,'Right')):
        k=lambda x:ort(lambda v:abs(v.x*s-x)<.04 and v.z>1.3); b=lambda z:ort(lambda v:v.x*s>.02 and abs(v.z-z)<.04 and abs(v.x)<.5)
        om,di,el=k(.24),k(.64),k(1.02); B(g+'Shoulder',(s*.05,om.y,om.z),om,'Chest'); B(g+'UpperArm',om,di,g+'Shoulder'); B(g+'LowerArm',di,el,g+'UpperArm'); B(g+'Hand',el,k(1.2),g+'LowerArm')
        ka,di,bi=b(.93),b(.52),b(.12); B(g+'UpperLeg',ka,di,'Hips'); B(g+'LowerLeg',di,bi,g+'UpperLeg'); B(g+'Foot',bi,(bi.x,bi.y-.2,.03),g+'LowerLeg')
    bpy.ops.object.mode_set(mode='OBJECT'); tek([A]); o.select_set(True); C.view_layer.objects.active=A; bpy.ops.object.parent_set(type='ARMATURE_AUTO'); print('AGIRLIKSIZ',sum(1 for v in o.data.vertices if not v.groups))
else:
    f,an={'boga':('src/boga/ChargerTaur.blend','MinotaurArm'),'orman':('src/orman/forest-monster-final.blend','Armature')}[ad]; bpy.ops.wm.open_mainfile(filepath=D+f,use_scripts=False); A=bpy.data.objects[an]
    if C.mode!='OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
    al={'boga':['Minotaur','Minotaur.001','Minotaur.002','Minotaur.003','Minotaur.005','WarAxe'],'orman':['Monster','Tree']}[ad]; ms=[bpy.data.objects[n] for n in al]
    yk=bpy.data.collections.new('y'); C.scene.collection.children.link(yk)
    for o in [A,*ms]:
        yk.objects.link(o); o.hide_set(False); o.hide_viewport=False; o.hide_select=False; o.data=o.data.copy() if o.data.users>1 else o.data
    A.data.pose_position='REST'; A.animation_data_clear()
    for b in A.pose.bones:
        for c in list(b.constraints): b.constraints.remove(c)
        b.matrix_basis=Matrix()
    C.view_layer.update()
    # balta sağ elin içine
    for o in ms:
        tek([o]); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        for q in list(o.modifiers):
            if q.type=='EDGE_SPLIT': bpy.ops.object.modifier_apply(modifier=q.name)
            elif q.type!='ARMATURE': o.modifiers.remove(q)
        bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    tek([A]); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    par={b.name:b.parent.name if b.parent else None for b in A.data.bones}
    def hedef(n):
        while n and not adla(n): n=par.get(n)
        return adla(n) if n else 'Hips'
    if ad=='boga':
        w=ms[-1]; vs=[v.co for v in w.data.vertices]; lo=V([min(v[i] for v in vs) for i in range(3)]); hi=V([max(v[i] for v in vs) for i in range(3)]); print('BALTA',lo,hi)
    for o in ms:
        yeni={}
        for v in o.data.vertices:
            d={}
            for g in v.groups:
                n=hedef(o.vertex_groups[g.group].name) if o.vertex_groups[g.group].name in par else None
                if n and g.weight>0: d[n]=d.get(n,0)+g.weight
            yeni[v.index]=d
        o.vertex_groups.clear(); G={}
        for i,d in yeni.items():
            if ad=='boga' and o.name=='WarAxe': d={'RightHand':1}
            t=sum(d.values())
            if not t: d={'Agac' if o.name=='Tree' else 'Hips':1}; t=1
            for n,x in d.items(): G.setdefault(n,o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([i],x/t,'REPLACE')
        o.modifiers.clear()
    tek([A]); bpy.ops.object.mode_set(mode='EDIT'); eb=A.data.edit_bones
    ust={adla(n):hedef(p) if p else None for n,p in par.items() if adla(n)}; bas={}
    for b in list(eb):
        if adla(b.name) is None: eb.remove(b)
    for b in list(eb): b.name='x_'+adla(b.name)
    for b in list(eb): b.name=b.name[2:]
    for b in eb: b.use_connect=False
    [ust.update({s+'Foot':s+'LowerLeg'}) for s in('Left','Right')]
    if ad=='boga':
        ust={'Hips':None,'Spine':'Hips','Head':'Spine'}; [ust.update({s+'UpperLeg':'Hips',s+'LowerLeg':s+'UpperLeg',s+'Foot':s+'LowerLeg',s+'UpperArm':'Spine',s+'LowerArm':s+'UpperArm',s+'Hand':s+'LowerArm'}) for s in('Left','Right')]
    for b in eb:
        p=ust.get(b.name)
        if ad=='orman' and b.name=='Hips': p=None
        b.parent=eb.get(p) if p and p!=b.name else None
    if ad=='boga': eb['Hips'].head=V((0,.01,1.25)); eb['Hips'].tail=V((0,.01,1.6)); eb['Spine'].head=V((0,.01,1.6)); eb['Spine'].tail=V((0,.04,2.05))
    print('KEMIK',[(b.name,b.parent and b.parent.name,[round(x,2) for x in b.head]) for b in eb]); bpy.ops.object.mode_set(mode='OBJECT')
    A.data.pose_position='POSE'
    for o in ms: o.parent=A; q=o.modifiers.new('A','ARMATURE'); q.object=A
    C.view_layer.update()
    def hizala(n,c,h):
        b=A.pose.bones.get(n); e=A.pose.bones.get(c) if c else None
        if not b: return
        a=b.head.copy(); t=(e.head if e else b.tail)-a; q=t.rotation_difference(V(h)); b.matrix=Matrix.Translation(a)@q.to_matrix().to_4x4()@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
    for s,x in(('Left',1),('Right',-1)):
        x=1 if A.data.bones[s+'UpperArm'].head_local.x>0 else -1
        hizala(s+'UpperArm',s+'LowerArm',(x,0,0)); hizala(s+'LowerArm',s+'Hand',(x,0,0)); hizala(s+'Hand',None,(x,0,0)); hizala(s+'UpperLeg',s+'LowerLeg',(x*.06,0,-1)); hizala(s+'LowerLeg',s+'Foot',(x*.03,0,-1))
    for o in ms: tek([o]); bpy.ops.object.modifier_apply(modifier='A')
    if ad=='boga':
        # baltanın sapı avuçtan geçer, ağzı ileri bakar
        w=ms[-1]; h=A.pose.bones['RightHand'].head.copy(); t=A.pose.bones['RightHand'].tail.copy(); vs=[v.co for v in w.data.vertices]; lo=V([min(v[i] for v in vs) for i in range(3)]); hi=V([max(v[i] for v in vs) for i in range(3)]); bo=hi-lo; e=max(range(3),key=lambda i:bo[i]); ge=max((i for i in range(3) if i!=e),key=lambda i:bo[i]); in_=3-e-ge
        ag=sum((v for v in vs if abs(v[ge]-(lo+hi)[ge]/2)>bo[ge]*.25),V())/max(1,sum(1 for v in vs if abs(v[ge]-(lo+hi)[ge]/2)>bo[ge]*.25)); yon=1 if ag[e]>((lo+hi)/2)[e] else -1; print('eksen',e,ge,yon,bo)
        dar=[v for v in vs if (v[e]-lo[e] if yon>0 else hi[e]-v[e])<bo[e]*.4]; sap=sum(dar,V())/len(dar); pv=h.lerp(t,.6)
        for v in w.data.vertices:
            c=v.co; u=(c[e]-(lo[e] if yon>0 else hi[e]))*yon; v.co=V((pv.x+(c[in_]-sap[in_]),pv.y-(u-bo[e]*.33),pv.z+(c[ge]-sap[ge])))
        w.data.update()
        if True:
            import bmesh; bm=bmesh.new(); bm.from_mesh(w.data); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(w.data)
    tek([A]); bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode='OBJECT')
    if 'Neck' not in A.data.bones:
        bpy.ops.object.mode_set(mode='EDIT'); eb=A.data.edit_bones; s=eb['Spine']; e=eb['Head']; c=eb.new('Chest'); c.head=s.head.lerp(e.head,.5); c.tail=e.head; c.parent=s; e.parent=c; [setattr(eb[q+'UpperArm'],'parent',c) for q in('Left','Right')]; bpy.ops.object.mode_set(mode='OBJECT'); zc=A.data.bones['Chest'].head_local.z; o=ms[0]; g=o.vertex_groups['Spine']; h=o.vertex_groups.new(name='Chest')
        for v in o.data.vertices:
            for q in list(v.groups):
                if q.group==g.index and v.co.z>zc: wg=q.weight; h.add([v.index],wg,'REPLACE'); g.add([v.index],0,'REPLACE')
boy={'boga':3.1,'orman':3.0,'iblis':1.92}[ad]; bd=[ms[0]]; pts=[v.co for o in bd for v in o.data.vertices]; lo=min(p.z for p in pts); hi=max(p.z for p in pts); k=boy/(hi-lo); cx=A.data.bones['Hips'].head_local; M=Matrix.Scale(k,4)@Matrix.Translation((-cx.x,-cx.y,-lo))
for o in ms: o.parent=None; o.matrix_world=Matrix(); o.modifiers.clear(); o.data.transform(M)
A.data.transform(M); A.data.pose_position='POSE'
for o in ms:
    o.parent=A; q=o.modifiers.new('a','ARMATURE'); q.object=A
    for p in o.data.polygons: p.use_smooth=True
    while len(o.data.uv_layers)>1: o.data.uv_layers.remove(o.data.uv_layers[-1])
if ad=='boga': tek(ms); bpy.ops.object.join(); ms=[C.view_layer.objects.active]
if ad!='iblis' :
    for o in ms:
        if len(o.data.polygons)<1800 and ad=='boga': tek([o]); s=o.modifiers.new('s','SUBSURF'); s.levels=1; bpy.ops.object.modifier_move_to_index(modifier='s',index=0); bpy.ops.object.modifier_apply(modifier='s')
tek(ms+[A]); bpy.ops.export_scene.fbx(filepath=f'{D}cikti/{ad}.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',use_armature_deform_only=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
print('TAMAM',ad,[(o.name,sum(len(p.vertices)-2 for p in o.data.polygons),len(o.data.uv_layers),[s.material.name for s in o.material_slots if s.material]) for o in ms]); bpy.ops.wm.save_as_mainfile(filepath=f'{D}cikti/{ad}.blend')
