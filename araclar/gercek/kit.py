# Karakterleri oyuna hazırlar: ortak kemik adları, T duruşu, metre ölçüsü, FBX. kit.py ad
import bpy,sys,re,os,math
from mathutils import Vector,Matrix,Quaternion
ad=sys.argv[1]; D='/home/claude/gercek/'
K={'alp':('src/knight/x/armor.blend',1.86),'ocakli':('src/dwarf/x/fixed.blend',1.42),'kam':('src/mage/mage_final.blend',1.84),'avci':('src/elf/ELF_rig_057_fin.blend',1.76),'konco':('src/troll/troll.blend',3.0),'yonga':('src/lava/x/golem_clean.blend',1.95)}
f,boy=K[ad]; bpy.ops.wm.open_mainfile(filepath=D+f,use_scripts=False); C=bpy.context
def hum(n):
    n=n.lower(); s='Left' if re.search(r'[._]l$|\.l\b',n) else 'Right' if re.search(r'[._]r$|\.r\b',n) else ''; b=re.sub(r'[._]cr\b|_cr|\.cr|[._][lr]$','',n)
    b=re.sub(r'\.cr|_cr','',b); b=re.sub(r'(pinky|ring|middle|index|thumb)_',r'\1.',b)
    T={'pelvis':'Hips','spine.01':'Spine','spine_01':'Spine','spine.02':'Chest','spine_02':'Chest','spine.03':'UpperChest','spine_03':'UpperChest','neck':'Neck','head':'Head','shoulder':'Shoulder','upper_arm':'UpperArm','forearm':'LowerArm','hand':'Hand','thigh':'UpperLeg','shin':'LowerLeg','tarsal':'Foot','foot':'Foot','toe':'Toes'}
    if b in T: return s+T[b]
    m=re.match(r'(finger_)?(pinky|ring|middle|index|thumb)[._]0?(\d)',b)
    if m: return s+{'pinky':'Little','ring':'Ring','middle':'Middle','index':'Index','thumb':'Thumb'}[m[2]]+['Proximal','Intermediate','Distal'][int(m[3])-1]
def tek(l):
    for o in C.scene.objects: o.select_set(False)
    for o in l: o.select_set(True)
    C.view_layer.objects.active=l[0]
for o in list(bpy.data.objects):
    o.hide_set(False) if o.name in C.view_layer.objects else None; o.hide_viewport=False; o.hide_select=False
if C.mode!='OBJECT': bpy.context.view_layer.objects.active=bpy.context.view_layer.objects.active; bpy.ops.object.mode_set(mode='OBJECT')
yk=bpy.data.collections.new('hepsi'); C.scene.collection.children.link(yk)
for o in list(bpy.data.objects):
    if o.name not in yk.objects and o.type in('MESH','ARMATURE') and o.name not in('Plane','Plane.001','low','eye low'): yk.objects.link(o)
for o in yk.objects:
    o.hide_set(False); o.hide_viewport=False; o.hide_select=False; C.view_layer.objects.active=o
    if o.mode!='OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
C.view_layer.update()
if ad=='alp':
    ms=[o for o in bpy.data.objects if o.type=='MESH']; body=max(ms,key=lambda o:len(o.data.polygons)); sword=min(ms,key=lambda o:len(o.data.polygons))
    for o in ms: tek([o]); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    a=bpy.data.armatures.new('Iskelet'); A=bpy.data.objects.new('Iskelet',a); C.scene.collection.objects.link(A); tek([A]); bpy.ops.object.mode_set(mode='EDIT'); vs=[v.co for v in body.data.vertices]
    def ort(c): p=[v for v in vs if c(v)]; return sum(p,Vector())/max(1,len(p))
    J={}
    for s,g in ((1,'Left'),(-1,'Right')):
        J[g+'Kol']=[Vector((s*.82,.12,2.02))]
        for x in (1.42,1.95): q=ort(lambda v:abs(v.x*s-x)<.08 and v.z<2.2 and v.z>.5 and v.y<.45); J[g+'Kol'].append(q)
        J[g+'Bac']=[Vector((s*.36,.02,-.35)),ort(lambda v:v.x*s>.1 and abs(v.z+1.15)<.08),ort(lambda v:v.x*s>.1 and abs(v.z+2.05)<.06)]
    print('EKLEM',{k:[tuple(round(c,2) for c in p) for p in v] for k,v in J.items()})
    def B(n,h,t,p=None):
        b=a.edit_bones.new(n); b.head=h; b.tail=t; b.parent=a.edit_bones.get(p) if p else None
    V=Vector; B('Hips',V((0,.02,-.25)),V((0,.02,.25))); B('Spine',V((0,.02,.25)),V((0,.05,.85)),'Hips'); B('Chest',V((0,.05,.85)),V((0,.08,2.1)),'Spine'); B('Neck',V((0,.08,2.1)),V((0,.03,2.42)),'Chest'); B('Head',V((0,.03,2.42)),V((0,.03,3.15)),'Neck')
    for s,g in ((1,'Left'),(-1,'Right')):
        k=J[g+'Kol']; l=J[g+'Bac']; B(g+'Shoulder',V((s*.2,.1,2.0)),k[0],'Chest'); B(g+'UpperArm',k[0],k[1],g+'Shoulder'); B(g+'LowerArm',k[1],k[2],g+'UpperArm'); B(g+'Hand',k[2],k[2]+(k[2]-k[1]).normalized()*.3,g+'LowerArm'); B(g+'UpperLeg',l[0],l[1],'Hips'); B(g+'LowerLeg',l[1],l[2],g+'UpperLeg'); B(g+'Foot',l[2],V((l[2].x,l[2].y-.45,-2.3)),g+'LowerLeg')
    bpy.ops.object.mode_set(mode='OBJECT')
    # parçalar: miğfer başa, etek kalçaya, kalkan sol kola; gövde kemiğe yakınlığa göre
    seg={b.name:(b.head_local.copy(),b.tail_local.copy()) for b in a.bones}
    def uz(p,n):
        h,t=seg[n]; d=t-h; u=max(0,min(1,(p-h).dot(d)/d.length_squared)); return (p-(h+d*u)).length
    par={}; 
    import bmesh; bm=bmesh.new(); bm.from_mesh(body.data); bm.verts.ensure_lookup_table(); g=set()
    for v in bm.verts:
        if v.index in g: continue
        st=[v];g.add(v.index);p=[]
        while st:
            q=st.pop();p.append(q)
            for e in q.link_edges:
                w=e.other_vert(q)
                if w.index not in g:g.add(w.index);st.append(w)
        lo=min(q.co.z for q in p); hi=max(q.co.z for q in p); xm=min(q.co.x for q in p); k=None
        if len(p)<5000: k='Head' if lo>2.2 else 'LeftLowerArm' if xm>.9 else 'Hips'
        for q in p: par[q.index]=k
    G={n:body.vertex_groups.new(name=n) for n in seg}
    for v in body.data.vertices:
        p=v.co; k=par[v.index]; w={}
        if k: w={k:1}
        else:
            s='Left' if p.x>0 else 'Right'; ax=abs(p.x)
            if p.z<-.5: c=[s+'UpperLeg',s+'LowerLeg',s+'Foot']
            elif ax>1.02 or (ax>.88 and p.z<1.7): c=[s+'UpperArm',s+'LowerArm',s+'Hand']
            elif ax>.72 and p.z>1.5: c=[s+'Shoulder',s+'UpperArm']
            elif p.z>2.2 and ax<.4: c=['Neck','Chest']
            elif p.z<.3: c=['Hips']+([s+'UpperLeg'] if p.z<-.15 else ['Spine'])
            else: c=['Chest','Spine']
            d=sorted((uz(p,n)+.02,n) for n in c)[:2]; w={d[0][1]:1} if len(d)<2 or d[1][0]>d[0][0]*1.6+.06 else {d[0][1]:(1/d[0][0])**4,d[1][1]:(1/d[1][0])**4}
        t=sum(w.values()); [G[n].add([v.index],x/t,'REPLACE') for n,x in w.items()]
    g=sword.vertex_groups.new(name='RightHand'); g.add(range(len(sword.data.vertices)),1,'REPLACE')
    d=body.modifiers.new('d','DECIMATE'); d.ratio=.42; tek([body]); bpy.ops.object.modifier_apply(modifier='d'); ms=[body,sword]
    for o in ms: o.parent=A; q=o.modifiers.new('a','ARMATURE'); q.object=A
else:
    D0={'ocakli':'Deform_armature','kam':'deform_armature','avci':'deform_armature','konco':'Armature'}.get(ad); A=bpy.data.objects.get(D0) if D0 else None; ms=[o for o in bpy.data.objects if o.type=='MESH' and o.name in C.view_layer.objects and o.name not in('Plane','Plane.001','low','eye low')]
    if A:
        for o in ms:
            for q in list(o.modifiers):
                if q.type=='ARMATURE': print('  mod',o.name,q.object and q.object.name,len(o.vertex_groups),[g.name for g in o.vertex_groups][:4])
        for o in bpy.data.objects:
            if o.type=='ARMATURE':
                o.data.pose_position='REST'; o.animation_data_clear()
                for b in o.pose.bones:
                    for c in list(b.constraints): b.constraints.remove(c)
        C.view_layer.update(); mw={o:o.matrix_world.copy() for o in ms}; aw=A.matrix_world.copy()
        for o in [A,*ms]: tek([o]); o.data=o.data.copy() if o.data.users>1 else o.data; bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        for o in ms: tek([o]); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
        tek([A]); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
        for o in ms:
            for q in list(o.modifiers):
                if q.type!='ARMATURE': o.modifiers.remove(q)
                else: q.object=A
            if not any(q.type=='ARMATURE' for q in o.modifiers): q=o.modifiers.new('a','ARMATURE'); q.object=A
        for b in A.data.bones:
            n=hum(b.name) if ad!='konco' else {'Bone':'Spine','Bone.001':'Chest','Bone.002':'Neck','Bone.003':'Head','Bone.004':'Hips','shoulder.L':'LeftShoulder','arm.L':'LeftUpperArm','forearm.L':'LeftLowerArm','hand.L':'LeftHand','thigh.L':'LeftUpperLeg','shin.L':'LeftLowerLeg','foot.L':'LeftFoot','foot_tip.L':'LeftToes','shoulder.R':'RightShoulder','arm.R':'RightUpperArm','forearm.R':'RightLowerArm','hand.R':'RightHand','thigh.R':'RightUpperLeg','shin.R':'RightLowerLeg','foot.R':'RightFoot','foot_tip.R':'RightToes'}.get(b.name)
            if n:
                e=b.name
                for o in ms:
                    g=o.vertex_groups.get(e)
                    if g: g.name=n
                b.name=n
        for o in ms:
            for g in list(o.vertex_groups):
                n=hum(g.name)
                if n and n!=g.name and n in A.data.bones:
                    h=o.vertex_groups.get(n)
                    if not h: g.name=n
                    else:
                        for v in o.data.vertices:
                            for q in v.groups:
                                if q.group==g.index: h.add([v.index],q.weight,'ADD'); break
                        o.vertex_groups.remove(g)
        A.name='Iskelet'
    else:
        for o in ms: tek([o]); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); o.modifiers.clear()
if A:
    print('KEMIK',[(b.name,b.parent and b.parent.name) for b in A.data.bones if hum(b.name) or b.name[0].isupper()][:30]); grp={g.name for o in ms for g in o.vertex_groups}; print('AGIRLIK eksik',[g for g in grp if g not in A.data.bones][:20])
    A.data.pose_position='POSE'; C.view_layer.update()
    # sahipsiz parmaklar ele bağlanır; cücede omuz göğüsten çıktığı için üst göğüs ayrı ad alır
    tek([A]); bpy.ops.object.mode_set(mode='EDIT')
    for b in A.data.edit_bones:
        if b.parent is None and re.match(r'(Left|Right)(Little|Ring|Middle|Index|Thumb)Proximal',b.name): b.parent=A.data.edit_bones[('Left' if b.name[0]=='L' else 'Right')+'Hand']
    bpy.ops.object.mode_set(mode='OBJECT')
    if ad=='ocakli': A.data.bones['UpperChest'].name='Gogus'
    pr=re.compile(r'(Left|Right)(Little|Ring|Middle|Index|Thumb)(Proximal|Intermediate|Distal)')
    for o in ms:
        for g in list(o.vertex_groups):
            m=pr.match(g.name)
            if not m: continue
            h=o.vertex_groups.get(m[1]+'Hand') or o.vertex_groups.new(name=m[1]+'Hand')
            H=A.data.bones[m[1]+'Hand'].head_local; E=A.data.bones[m[1]+'LowerArm'].head_local; sinir=(H-E).length*1.15
            for v in o.data.vertices:
                for q in v.groups:
                    if q.group==g.index:
                        if (o.matrix_world@v.co-H).length<sinir: h.add([v.index],q.weight,'ADD')
                        elif sum(z.weight for z in v.groups)-q.weight<.05: (o.vertex_groups.get('Chest') or h).add([v.index],1,'ADD')
                        break
            o.vertex_groups.remove(g)
    tek([A]); bpy.ops.object.mode_set(mode='EDIT'); [A.data.edit_bones.remove(b) for b in list(A.data.edit_bones) if pr.match(b.name)]; bpy.ops.object.mode_set(mode='OBJECT')
    grp={g.name for o in ms for g in o.vertex_groups}
    C.view_layer.update()
    # T duruşu
    def hizala(n,c,h):
        b=A.pose.bones.get(n); e=A.pose.bones.get(c) if c else None
        if not b: return
        a=b.head.copy(); t=(e.head if e else b.tail)-a; q=t.rotation_difference(Vector(h)); M=Matrix.Translation(a)@q.to_matrix().to_4x4()@Matrix.Translation(-a); b.matrix=M@b.matrix; C.view_layer.update()
    for s,x in (('Left',1),('Right',-1)):
        hizala(s+'UpperArm',s+'LowerArm',(x,0,0)); hizala(s+'LowerArm',s+'Hand',(x,0,0)); hizala(s+'Hand',s+'MiddleProximal' if s+'MiddleProximal' in A.pose.bones else None,(x,0,0)); hizala(s+'UpperLeg',s+'LowerLeg',(x*.04,0,-1)); hizala(s+'LowerLeg',s+'Foot',(x*.02,0,-1))
    for o in ms:
        tek([o]); m=[q for q in o.modifiers if q.type=='ARMATURE'][0]; m.name='A'
        if o.data.shape_keys: bpy.ops.object.shape_key_remove(all=True)
        bpy.ops.object.modifier_apply(modifier='A')
    tek([A]); bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode='OBJECT')
    # gereksiz kemikler
    tek([A]); bpy.ops.object.mode_set(mode='EDIT')
    for b in A.data.edit_bones:
        if b.parent is None and re.match(r'(Left|Right)(Little|Ring|Middle|Index|Thumb)Proximal',b.name): b.parent=A.data.edit_bones[('Left' if b.name[0]=='L' else 'Right')+'Hand']
    for b in list(A.data.edit_bones):
        if not re.match(r'(Left|Right)?(Hips|Spine|Chest|UpperChest|Neck|Head|Shoulder|UpperArm|LowerArm|Hand|UpperLeg|LowerLeg|Foot|Toes|Little|Ring|Middle|Index|Thumb)',b.name): A.data.edit_bones.remove(b) if b.name not in grp else None
    bpy.ops.object.mode_set(mode='OBJECT')
pts=[o.matrix_world@v.co for o in ms if 'bow' not in o.name for v in o.data.vertices]; lo=min(p.z for p in pts); hi=max(p.z for p in pts); k=boy/(hi-lo); cx=(A.data.bones['Hips'].head_local if A and 'Hips' in A.data.bones else sum(pts,Vector())/len(pts)); M=Matrix.Scale(k,4)@Matrix.Translation((-cx.x,-cx.y,-lo))
for o in ms: o.parent=None; o.data.transform(M@o.matrix_world); o.matrix_world=Matrix(); 
if A: A.data.transform(M)
for o in ms:
    if A: o.parent=A; q=o.modifiers.new('a','ARMATURE'); q.object=A
    for p in o.data.polygons: p.use_smooth=True
    # ilk doku eşlemesi kalsın
    while len(o.data.uv_layers)>1: o.data.uv_layers.remove(o.data.uv_layers[-1])
os.makedirs(D+'cikti',exist_ok=True); tek(ms+([A] if A else [])); bpy.ops.export_scene.fbx(filepath=f'{D}cikti/{ad}.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',use_armature_deform_only=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
print('TAMAM',ad,[(o.name,sum(len(p.vertices)-2 for p in o.data.polygons),[s.material.name for s in o.material_slots if s.material]) for o in ms])
bpy.ops.wm.save_as_mainfile(filepath=f'{D}cikti/{ad}.blend')
