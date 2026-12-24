# Kurt: CC0 gövde ve iskelet (Micket) üstüne kürk tutamları, göz, diş; duruş-koşu-ısırık-ölüm hareketleri elle yazılır
import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
from mathutils import Euler
random.seed(5); K=.27
bpy.ops.wm.open_mainfile(filepath='/tmp/model/ham/wolf-1/x/wolf.blend',use_scripts=False); A=bpy.data.objects['Armature']; o=bpy.data.objects['Wolf']
for x in list(bpy.data.objects):
    if x not in(A,o): bpy.data.objects.remove(x)
yk=bpy.data.collections.new('y'); C.scene.collection.children.link(yk)
for x in(A,o): x.name not in yk.objects and yk.objects.link(x); x.hide_set(False); x.hide_viewport=False
[(tek([x]),x.mode!='OBJECT' and bpy.ops.object.mode_set(mode='OBJECT')) for x in(A,o)]
tek([o]); bpy.ops.object.modifier_apply(modifier=[m.name for m in o.modifiers if m.type=='MIRROR'][0]); s=o.modifiers.new('s','SUBSURF'); s.levels=1; bpy.ops.object.modifier_move_to_index(modifier='s',index=0); bpy.ops.object.modifier_apply(modifier='s'); o.modifiers.clear(); o.parent=None
M=Matrix.Scale(K,4); o.data.transform(M@o.matrix_world); o.matrix_world=Matrix(); A.data.transform(M@A.matrix_world); A.matrix_world=Matrix(); A.name='Iskelet'; tek([A]); bpy.ops.object.mode_set(mode='EDIT'); e=A.data.edit_bones; e['Tail1'].parent=e['Bone']
for b in e: b.use_connect=False
bpy.ops.object.mode_set(mode='OBJECT')
PAL={'':(((.10,.080,.062),(.34,.28,.22)),((.25,.205,.16),(.52,.45,.36)),(.060,.046,.035),(.42,.345,.265)),'boz':(((.080,.090,.108),(.32,.35,.40)),((.25,.27,.30),(.56,.59,.63)),(.048,.056,.070),(.42,.455,.50)),'ak':(((.56,.58,.62),(.92,.94,.97)),((.60,.62,.66),(.95,.96,.98)),(.52,.54,.58),(.84,.86,.89))}[RENK]
class Hayvan(Insan):
    def __init__(s): s.parca=[]; s.A=None
I=Hayvan(); g={q.index:q.name for q in o.vertex_groups}; W=[{g[q.group]:q.weight for q in v.groups} or {'Bone.005':1} for v in o.data.vertices]
def post():
    # sırt koyu, karın ve bacak içi açık; ince tel dokusu
    m=mal_yap('post',rough=.92); t=m.node_tree; b=t.nodes['Principled BSDF']; N=t.nodes.new; L=t.links.new; ge=N('ShaderNodeNewGeometry'); sx=N('ShaderNodeSeparateXYZ'); L(ge.outputs['Position'],sx.inputs[0]); sn=N('ShaderNodeSeparateXYZ'); L(ge.outputs['Normal'],sn.inputs[0]); no=N('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=9; mp=N('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(9,1.6,9); L(ge.outputs['Position'],mp.inputs[0]); te=N('ShaderNodeTexNoise'); te.inputs['Scale'].default_value=16; te.inputs['Detail'].default_value=6; L(mp.outputs[0],te.inputs[0])
    a=N('ShaderNodeMath'); a.operation='MULTIPLY_ADD'; a.inputs[1].default_value=-.55; a.inputs[2].default_value=.62; L(sn.outputs[2],a.inputs[0]); a2=N('ShaderNodeMath'); a2.operation='MULTIPLY_ADD'; a2.inputs[1].default_value=.7; L(no.outputs[0],a2.inputs[0]); a3=N('ShaderNodeMath'); a3.operation='SUBTRACT'; a3.inputs[1].default_value=.60; L(a.outputs[0],a3.inputs[0]); L(a3.outputs[0],a2.inputs[2])
    r=N('ShaderNodeMix'); r.data_type='RGBA'; r.inputs[6].default_value=(*PAL[2],1); r.inputs[7].default_value=(*PAL[3],1); L(a2.outputs[0],r.inputs[0]); k=N('ShaderNodeMix'); k.data_type='RGBA'; k.blend_type='MULTIPLY'; k.inputs[0].default_value=1; cr=N('ShaderNodeValToRGB'); cr.color_ramp.elements[0].position=.30; cr.color_ramp.elements[0].color=(.35,.35,.35,1); cr.color_ramp.elements[1].position=.70; cr.color_ramp.elements[1].color=(1.35,1.35,1.35,1); L(te.outputs[0],cr.inputs[0]); L(r.outputs[2],k.inputs[6]); L(cr.outputs[0],k.inputs[7]); son=k.outputs[2]
    for q,r0,r1,c in [((s*.056,-.547,.872),.026,.070,.16) for s in(-1,1)]+[((s*.075,-.42,1.02),.03,.085,.30) for s in(-1,1)]+[((0,-.50,.95),.03,.13,.50)]+[((s*.035,-.62,.735),.03,.10,1.55) for s in(-1,1)]:
        vm=N('ShaderNodeVectorMath'); vm.operation='DISTANCE'; vm.inputs[1].default_value=q; L(ge.outputs['Position'],vm.inputs[0]); mr=N('ShaderNodeMapRange'); mr.inputs[1].default_value=r0; mr.inputs[2].default_value=r1; mr.inputs[3].default_value=c; mr.inputs[4].default_value=1; L(vm.outputs[1],mr.inputs[0]); kk=N('ShaderNodeMix'); kk.data_type='RGBA'; kk.blend_type='MULTIPLY'; kk.inputs[0].default_value=1; cc=N('ShaderNodeCombineColor'); [L(mr.outputs[0],cc.inputs[i]) for i in range(3)]; L(son,kk.inputs[6]); L(cc.outputs[0],kk.inputs[7]); son=kk.outputs[2]
    L(son,b.inputs['Base Color']); bu=N('ShaderNodeBump'); bu.inputs['Strength'].default_value=.55; bu.inputs['Distance'].default_value=.012; L(te.outputs[0],bu.inputs['Height']); L(bu.outputs[0],b.inputs['Normal']); return m
F=[list(p.vertices) for p in o.data.polygons]; P=[tuple(v.co) for v in o.data.vertices]; gv=I.ag('govde',P,F,[(0,0)],[[0]*len(f) for f in F],W,post()); tek([gv]); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=1.15,island_margin=.01); bpy.ops.object.mode_set(mode='OBJECT'); bpy.data.objects.remove(o)
Z=Zirh(I,[gv]); B=A.data.bones; bs=lambda n:B[n].head_local; kafa=(bs('Head')+B['Head'].tail_local)/2; print('KAFA',bs('Head'),B['Head'].tail_local,bs('Jaw2'),B['Jaw2'].tail_local)
koyu=kurk_doku('kurt_sirt'+RENK,*PAL[0],tohum=21,kok=.8); acik=kurk_doku('kurt_karin'+RENK,*PAL[1],tohum=22,kok=.8); siyah=mal_yap('siyah',renk=(.012,.010,.010),rough=.35); dis=mal_yap('dis',renk=(.80,.74,.60),rough=.3); goz_=mal_yap('gozk',renk=(.85,.48,.05) if RENK!='ak' else (.25,.62,.95),rough=.15)
# tutamlar: yüzeyden alan ağırlıklı örnek; yön gövde boyunca geriye ve aşağı
ts=Tutam(); ta_=Tutam(); al=[]; m=gv.data; m.calc_loop_triangles(); L=m.loop_triangles; ar=np.array([t.area for t in L]); yb=bs('Neck1').y; 
def boyu(p,w):
    b=max(w,key=w.get)
    if b.startswith('Tail'): return .115,.050,1.5
    if b.startswith('Head') or b.startswith('Jaw'): return (.055,.030,1.2) if p.y>bs('Head').y-.012 else (0,0,0)
    if b.startswith('Neck') or b=='Bone.001': return .115,.054,2.0
    if b.startswith('FrontShoulder') or b=='FrontLeg1_L' or b=='FrontLeg1_R': return .070,.040,1.0
    if b.startswith('BackLeg1'): return .075,.042,1.1
    if 'Leg' in b or 'Toe' in b: return (.05,.034,.5) if p.z>.42 else (0,0,0)
    return .085,.050,1.0
ag=[]; 
for t in L: p=sum((m.vertices[i].co for i in t.vertices),V())/3; w=Z.yakin(p,2); ag.append(t.area*boyu(p,w)[2]*(1.25 if t.normal.z>.2 else 1))
ag=np.array(ag)/sum(ag); rs=np.random.RandomState(4); al=rs.choice(len(L),600,p=ag)
for k in al:
    t=L[k]; u=rs.dirichlet((1,1,1)); p=sum((m.vertices[i].co*float(q) for i,q in zip(t.vertices,u)),V()); nn=t.normal.copy(); w=Z.yakin(p,3); b,en,_=boyu(p,w)
    if b==0: continue
    bk=max(w,key=w.get); y=V((0,1,-.25)) if not('Leg' in bk and 'Shoulder' not in bk) and not bk.startswith('Tail') else V((0,.25,-1)); y=y+V((random.uniform(-.25,.25),random.uniform(-.15,.15),random.uniform(-.2,.2))); y=y-nn*y.dot(nn); y=y.normalized()+nn*(.40 if nn.z>.3 and p.y<yb+.35 or bk.startswith('Tail') else .20 if nn.z<-.3 or nn.z>.75 else .09)
    (ts if nn.z>.34+random.uniform(-.22,.22) and not (bk.startswith('Neck') and nn.z<.1 and abs(p.x)<.09) else ta_).ek(p+nn*.001,y,b*random.uniform(.75,1.35),en*random.uniform(.8,1.2),w,asagi=.35,kat=2,dis=nn)
ts.bitir(I,'kurk',koyu,Z,.88); ta_.bitir(I,'karin',acik,Z,.88)
# göz, burun, diş
H={'Head':1}; bu=B['Head'].tail_local
def yuzey(p,y): h=Z.bvh.ray_cast(V(p),V(y),1); return h[0],h[1]
for s in(-1,1):
    q,nn=yuzey((s*.30,bs('Head').y-.078,bs('Head').z-.050),(-s,0,0)); print('goz',q)
    if q: torna(I,'goz',[(0,-.012),(.8,-.007),(1,0),(.8,.007),(0,.012)],q-V((s*.0045,0,0)),.0095,.0095,goz_,H,8); torna(I,'gozbebek',[(0,-.006),(1,0),(0,.006)],q+V((s*.0040,-.002,.0005)),.0046,.0046,siyah,H,6)
q,nn=yuzey((0,-1.2,bu.z+.012),(0,1,0)); print('burun',q,bu); 
if q: torna(I,'burun',[(0,-.017),(.75,-.012),(1,0),(.8,.011),(0,.016)],q+V((0,.004,.004)),.020,.018,siyah,H,8)
ag_=q or bu
for s in(-1,1):
    for dy,dx,b in((.018,.016,.030),(.034,.021,.016),(.050,.025,.014),(.066,.029,.014)): p=V((s*dx,ag_.y+dy,ag_.z-.020)); tel(I,'dis',[p+V((0,0,.012)),p-V((0,0,b*.4)),p-V((0,-.002,b))],[.0055,.0042,.0008],dis,H,5,uv=(.1,.1))
sade(gv,2300); I.A=A
for x in I.parca: x.parent=A; q_=x.modifiers.new('a','ARMATURE'); q_.object=A
print('TRI',sum(sum(len(p.vertices)-2 for p in x.data.polygons) for x in I.parca))
if 'ham' not in sys.argv:
    # hayvanda silah yok; ışık ve doku kahramanlarla aynı yoldan
    atlas(I,1024,['kurk','karin'],{'goz':3,'burun':2,'dis':1.5}); pisir(I,'kurt',1024,ao=.30,aou=.12,ornek=32)
    if RENK: sys.exit()
    tekle(I,'kurt')
# hareketler
D0=[b.name for b in B]; sira=[]; 
def ek_(n): sira.append(n); [ek_(c.name) for c in B[n].children]
[ek_(b.name) for b in B if b.parent is None]
def kare(f,d,kok=(0,0,0),kd=(0,0,0)):
    for b in A.pose.bones: b.matrix_basis=Matrix()
    C.view_layer.update()
    for n in sira:
        e=d.get(n)
        if n=='Bone': 
            b=A.pose.bones[n]; a=b.head.copy(); R=Euler([math.radians(q) for q in kd]).to_matrix().to_4x4(); b.matrix=Matrix.Translation(a+V(kok))@R@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
        if e is None: continue
        e=e if isinstance(e,tuple) else (e,0,0); b=A.pose.bones[n]; a=b.head.copy(); b.matrix=Matrix.Translation(a)@Euler([math.radians(q) for q in e]).to_matrix().to_4x4()@Matrix.Translation(-a)@b.matrix; C.view_layer.update()
    for b in A.pose.bones: b.rotation_mode='QUATERNION'; b.keyframe_insert('rotation_quaternion',frame=f); b.keyframe_insert('location',frame=f)
A.animation_data_clear()
dur={'Neck1':6,'Neck2':6,'Neck3':4,'Head':-14,'FrontLeg1_L':-5,'FrontLeg2_L':6,'BackLeg1_L':-8,'BackLeg2_L':10,'BackLeg3_L':-8,'BackLeg1_R':5,'BackLeg2_R':0,'Tail1':10}
def kar(a,b,f=1): r=dict(a); [r.__setitem__(k,(r.get(k,0) if not isinstance(r.get(k,0),tuple) else r[k][0])+v*f if not isinstance(v,tuple) else (r.get(k,0)+v[0]*f,v[1]*f,v[2]*f)) for k,v in b.items()]; return r
for k in range(4): f=k/3; kare(1+k,kar(dur,{'Bone.001':2.0,'Neck1':3,'Neck2':4,'Head':(-5,0,10),'Tail1':(4,0,9),'Tail2':(3,0,12),'Tail3':(0,0,8)},f),kok=(0,0,-.012*f))
for k in range(8):
    ph=2*pi*k/8; d={}; 
    for x,dl in(('L',.30),('R',-.30)):
        a=math.cos(ph+dl); l=max(0,-math.sin(ph+dl)); d['FrontShoulder_'+x]=-16*a; d['FrontLeg1_'+x]=-30*a+10; d['FrontLeg2_'+x]=62*l+8*(a<0)*-a; d['FrontLeg3_'+x]=48*l; d['FrontToe_'+x]=20*l-10*max(0,-a)
        b=math.cos(ph+pi*.92+dl); h=max(0,-math.sin(ph+pi*.92+dl)); d['BackLeg1_'+x]=-36*b-6; d['BackLeg2_'+x]=44*h-10*max(0,-b); d['BackLeg3_'+x]=-52*h+16*max(0,-b); d['BackToe_'+x]=25*h
    c=math.cos(ph); d.update({'Bone.005':7*c,'Bone.001':6*c,'Neck1':14-4*c,'Neck2':10-3*c,'Neck3':6,'Head':-26-3*c,'Tail1':44+8*c,'Tail2':14+8*math.sin(ph),'Tail3':10+8*math.sin(ph-.6),'Tail4':6+8*math.sin(ph-1.2)}); kare(5+k,d,kok=(0,0,.045*math.sin(ph+.5)-.02),kd=(-9*c,0,0))
geri=kar(dur,{'Neck1':-10,'Neck2':-8,'Head':10,'Jaw1':12,'FrontLeg1_L':14,'FrontLeg1_R':14,'FrontLeg2_L':-12,'FrontLeg2_R':-12,'BackLeg1_L':-16,'BackLeg1_R':-20,'BackLeg2_L':26,'BackLeg2_R':28,'BackLeg3_L':-22,'BackLeg3_R':-22,'Tail1':18}); kare(13,geri,kok=(0,.07,-.07),kd=(4,0,0)); kare(14,kar(geri,{'Neck1':-8,'Head':6,'Jaw1':10}),kok=(0,.10,-.09),kd=(6,0,0))
ati=kar(dur,{'Bone.005':-4,'Neck1':8,'Neck2':8,'Neck3':6,'Head':-26,'Jaw1':34,'FrontShoulder_L':-22,'FrontShoulder_R':-14,'FrontLeg1_L':-30,'FrontLeg1_R':-20,'FrontLeg2_L':26,'FrontLeg2_R':36,'BackLeg1_L':26,'BackLeg1_R':22,'BackLeg2_L':-12,'BackLeg2_R':-6,'BackLeg3_L':14,'BackLeg3_R':10,'Tail1':36}); kare(15,ati,kok=(0,-.20,.0),kd=(-7,0,0)); kare(16,kar(ati,{'Jaw1':-34,'Neck1':10,'Head':(6,0,12)}),kok=(0,-.22,-.02),kd=(-2,0,0)); kare(17,dur)
yat={'Neck1':4,'Neck2':8,'Neck3':6,'Head':(-8,0,0),'Jaw1':16,'FrontShoulder_L':-10,'FrontShoulder_R':6,'FrontLeg1_L':-24,'FrontLeg1_R':6,'FrontLeg2_L':20,'FrontLeg2_R':26,'BackLeg1_L':12,'BackLeg1_R':-10,'BackLeg2_L':10,'BackLeg2_R':22,'Tail1':30,'Tail2':10}
for k in range(11): f=k/10; s=min(1,f/.72)**1.7; z=-.585*s+.02*math.sin(max(0,(f-.72)/.28)*pi); kare(18+k,kar(dur,yat,s),kok=(0,.02,z),kd=(-10*math.sin(min(1,f*2)*pi)*(1-s),86*s,0))
sc=C.scene; sc.frame_start=1; sc.frame_end=28; sc.render.fps=30
for fc in ([fc for l in A.animation_data.action.layers for st in l.strips for cb in st.channelbags for fc in cb.fcurves] if hasattr(A.animation_data.action,'layers') else A.animation_data.action.fcurves):
    for kp in fc.keyframe_points: kp.interpolation='LINEAR'
if 'ham' not in sys.argv:
    tek([A,*I.parca]); bpy.ops.export_scene.fbx(filepath='/tmp/mh/cik/kurt.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,mesh_smooth_type='FACE',apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('FBX kurt',[(x.name,sum(len(p.vertices)-2 for p in x.data.polygons)) for x in I.parca]); bpy.ops.wm.save_as_mainfile(filepath='/tmp/mh/kurt2.blend')
sahne(); sc.render.resolution_percentage=100
for f,ad in((1,'a'),(5,'b'),(9,'c'),(15,'d'),(28,'e')): sc.frame_set(f); cek(f'/tmp/mh/th/w{ad}.png',1.15 if f!=28 else .6,3.0,.48,w=520,h=430)
sc.frame_set(1); cek('/tmp/mh/th/wf.png',.45,2.0,.66,w=520,h=430)
