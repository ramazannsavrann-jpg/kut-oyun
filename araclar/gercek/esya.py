# Çanta görselleri: kahraman modellerinden kesilen gerçek zırh parçaları, silahlar ve modellenmiş takılar
# python3 araclar/gercek/esya.py CIKTI [ad süzgeci]
import bpy, sys, math, os, bmesh
from mathutils import Vector, Matrix, Euler
K='unity/KUT/Assets/KUT/Gercek/'; OUT=sys.argv[1]; SUZ=sys.argv[2] if len(sys.argv)>2 else ''; N=192
def img(f,renk=True):
    p=os.path.abspath(K+'Doku/'+f)
    i=bpy.data.images.load(p,check_existing=True); i.colorspace_settings.name='sRGB' if renk else 'Non-Color'; return i
def mat(r=None,n=None,m=None,par=.3,met=0,ren=(1,1,1),alfa=False,isi=None,tile=1):
    M=bpy.data.materials.new('m'); M.use_nodes=True; t=M.node_tree; b=t.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=1-par; b.inputs['Metallic'].default_value=met
    def T(f,c):
        x=t.nodes.new('ShaderNodeTexImage'); x.image=img(f,c)
        if tile!=1:
            u=t.nodes.new('ShaderNodeTexCoord'); s=t.nodes.new('ShaderNodeMapping'); s.inputs['Scale'].default_value=(tile,)*3; t.links.new(u.outputs['UV'],s.inputs[0]); t.links.new(s.outputs[0],x.inputs[0])
        return x
    if r:
        x=T(r,True); k=t.nodes.new('ShaderNodeMix'); k.data_type='RGBA'; k.blend_type='MULTIPLY'; k.inputs[0].default_value=1; k.inputs[7].default_value=(*ren,1); t.links.new(x.outputs[0],k.inputs[6]); t.links.new(k.outputs[2],b.inputs['Base Color'])
        if alfa: t.links.new(x.outputs[1],b.inputs['Alpha'])
    else: b.inputs['Base Color'].default_value=(*ren,1)
    if n:
        x=T(n,False); q=t.nodes.new('ShaderNodeNormalMap'); t.links.new(x.outputs[0],q.inputs['Color']); t.links.new(q.outputs[0],b.inputs['Normal'])
    if m:
        x=T(m,False); s=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(x.outputs[0],s.inputs[0]); t.links.new(s.outputs[0],b.inputs['Metallic'])
        q=t.nodes.new('ShaderNodeMath'); q.operation='MULTIPLY_ADD'; q.inputs[1].default_value=-par; q.inputs[2].default_value=1; t.links.new(x.outputs[1],q.inputs[0]); t.links.new(q.outputs[0],b.inputs['Roughness'])
    if isi: b.inputs['Emission Color'].default_value=(*isi,1); b.inputs['Emission Strength'].default_value=2.5
    return M
def malz(kim):
    if kim=='alp': a=mat('alp_r.png','alp_n.png','alp_m.png',.85); return lambda n:a
    if kim=='ocakli':
        z=mat('ocakli_zirh_r.png','ocakli_zirh_n.png','ocakli_zirh_m.png',.9,ren=(.8,.8,.86)); b=mat('ocakli_beden_r.png','ocakli_beden_n.png','ocakli_beden_m.png',.8); c=mat('ocakli_bez_r.png','ocakli_bez_n.png','ocakli_bez_m.png',.5,ren=(1.6,1.6,1.7)); d=mat('ocakli_deri_r.png','ocakli_deri_n.png','ocakli_deri_m.png',.7,ren=(1.3,)*3); h=mat('ornate_war_hammer_diff_1k.jpg','ornate_war_hammer_nor_gl_1k.jpg',None,.55,.7)
        return lambda n: h if n.startswith('cekic') else z if n.startswith('armor') else b if n.startswith('body') else c if n.startswith('cloth') else d
    if kim=='kam': a=mat('kam_r.png','kam_n.png','kam_m.png',.7,ren=(1.6,)*3); d=mat('pine_bark_Diffuse.jpg','pine_bark_nor_gl.jpg',None,.3,ren=(.9,.75,.6)); z=mat(par=.8,ren=(.1,.5,.46),isi=(.1,.95,.8)); return lambda n: z if n.startswith('asakor') else d if n.startswith('asa') else a
    z=mat('avci_r.png','avci_n.png',None,.35,ren=(1.7,)*3); b=mat('avci_bas_r.png','avci_bas_n.png','avci_bas_m.png',.7); y=mat('avci_yay_r.png','avci_yay_n.png','avci_yay_m.png',.7,ren=(1.6,)*3); return lambda n: y if 'bow' in n else b if 'head' in n else z
def sifir():
    bpy.ops.wm.read_factory_settings(use_empty=True); s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.samples=40; s.cycles.use_denoising=True; s.cycles.max_bounces=4; s.render.film_transparent=True; s.render.resolution_x=s.render.resolution_y=N; s.view_settings.view_transform='Standard'; s.render.image_settings.color_mode='RGBA'; s.render.threads_mode='AUTO'
    w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; t=w.node_tree; g=t.nodes.new('ShaderNodeTexGradient'); c=t.nodes.new('ShaderNodeTexCoord'); m=t.nodes.new('ShaderNodeMapping'); m.inputs['Rotation'].default_value=(0,math.radians(90),0); r=t.nodes.new('ShaderNodeValToRGB'); e=r.color_ramp.elements; e[0].position=.0; e[0].color=(.05,.04,.06,1); e[1].position=.9; e[1].color=(.9,.95,1.1,1); x=r.color_ramp.elements.new(.48); x.color=(.1,.09,.12,1); x=r.color_ramp.elements.new(.6); x.color=(.55,.5,.46,1)
    a=t.nodes.new('ShaderNodeSeparateXYZ'); q=t.nodes.new('ShaderNodeMath'); q.operation='MULTIPLY_ADD'; q.inputs[1].default_value=.5; q.inputs[2].default_value=.5; t.links.new(c.outputs['Generated'],a.inputs[0]); t.links.new(a.outputs[2],q.inputs[0]); t.links.new(q.outputs[0],r.inputs[0]); t.links.new(r.outputs[0],t.nodes['Background'].inputs[0]); t.nodes['Background'].inputs[1].default_value=.75
def cek(ad,obs,don=(0,0,0),bak=(.45,-1,.42),pay=1.06,kuv=1,yat=0):
    if SUZ and SUZ not in ad: return
    dg=bpy.context.evaluated_depsgraph_get(); R=Euler([math.radians(a) for a in don]).to_matrix().to_4x4()
    for o in obs: o.matrix_world=R@o.matrix_world
    bpy.context.view_layer.update(); P=[o.matrix_world@v.co for o in obs for v in o.data.vertices]
    f=-Vector(bak).normalized(); q=f.to_track_quat('-Z','Y')@Euler((0,0,math.radians(yat))).to_quaternion(); X=q@Vector((1,0,0)); Y=q@Vector((0,1,0)); xs=[p.dot(X) for p in P]; ys=[p.dot(Y) for p in P]; zs=[p.dot(f) for p in P]; B=max(max(xs)-min(xs),max(ys)-min(ys)); C=X*(max(xs)+min(xs))/2+Y*(max(ys)+min(ys))/2+f*(max(zs)+min(zs))/2
    s=bpy.context.scene; k=bpy.data.objects.new('k',bpy.data.cameras.new('k')); k.data.type='ORTHO'; k.data.ortho_scale=B*pay; k.location=C-f*B*4; k.rotation_mode='QUATERNION'; k.rotation_quaternion=q; k.data.clip_end=B*20; k.data.clip_start=B*.01; s.collection.objects.link(k); s.camera=k
    for (yx,yy,yz),g,b,r in (((-1.6,1.9,-2.2),75,1.6,(1,.94,.85)),((2.2,.6,-.8),40,1.4,(.75,.85,1)),((.6,1.2,2.6),110,1.6,(1,.85,.65))):
        L=bpy.data.lights.new('l','AREA'); L.energy=g*B*B*kuv; L.size=B*b; L.color=r; o=bpy.data.objects.new('l',L); o.location=C+(X*yx+Y*yy+f*yz)*B; o.rotation_mode='QUATERNION'; o.rotation_quaternion=(C-o.location).to_track_quat('-Z','Y'); s.collection.objects.link(o)
    s.render.filepath=os.path.abspath(f'{OUT}/{ad}.png'); bpy.ops.render.render(write_still=True); print('CIZ',ad,flush=True)
def yukle(kim):
    sifir(); bpy.ops.import_scene.fbx(filepath=K+f'Kisi/{kim}.fbx'); M=malz(kim); r=[]
    for o in list(bpy.data.objects):
        if o.type!='MESH': continue
        mw=o.matrix_world.copy(); o.parent=None; o.modifiers.clear(); o.matrix_world=mw
        for i,x in enumerate(o.data.materials): o.data.materials[i]=M(x.name)
        r.append(o)
    for o in list(bpy.data.objects):
        if o.type!='MESH': bpy.data.objects.remove(o)
    return r
def kes(obs,kem,esik=.5,cik=None,ust=None):
    # verilen kemiklere bağlı yüzleri bırakır
    r=[]
    for o in obs:
        idx={g.index for g in o.vertex_groups if g.name in kem}
        if not idx: bpy.data.objects.remove(o); continue
        w=[sum(g.weight for g in v.groups if g.group in idx)/max(1e-6,sum(g.weight for g in v.groups)) for v in o.data.vertices]; b=bmesh.new(); b.from_mesh(o.data); b.verts.ensure_lookup_table()
        s=[f for f in b.faces if sum(w[v.index] for v in f.verts)/len(f.verts)<esik or cik and cik(o,o.matrix_world@f.calc_center_median())]; bmesh.ops.delete(b,geom=s,context='FACES'); bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); b.to_mesh(o.data); b.free()
        if len(o.data.polygons)<8: bpy.data.objects.remove(o)
        else: r.append(o)
    return r
BAS=['Head','Neck']; GOV=['Hips','Spine','Chest','UpperChest','Gogus','LeftShoulder','RightShoulder','LeftUpperArm','RightUpperArm','a_1.L','a_1.R']; EL=['RightHand','RightLowerArm']; AY=['LeftFoot','LeftToes','LeftLowerLeg']
def renkler(o,f):
    # her yüzün ortasındaki doku rengi
    import numpy as np
    i=img(f); W,H=i.size; px=np.array(i.pixels[:],dtype=np.float32).reshape(H,W,-1)[...,:3]; uv=o.data.uv_layers.active.data; r=[]
    for p in o.data.polygons:
        u=sum(uv[l].uv.x for l in p.loop_indices)/len(p.loop_indices)%1; v=sum(uv[l].uv.y for l in p.loop_indices)/len(p.loop_indices)%1; r.append(px[min(H-1,int(v*H)),min(W-1,int(u*W))])
    return np.array(r)
def yuzsil(o,sil):
    b=bmesh.new(); b.from_mesh(o.data); b.faces.ensure_lookup_table(); bmesh.ops.delete(b,geom=[b.faces[i] for i in sil],context='FACES'); bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); b.to_mesh(o.data); b.free()
def parca(o):
    # bağlı parçalar: yüz listeleri
    b=bmesh.new(); b.from_mesh(o.data); bmesh.ops.remove_doubles(b,verts=b.verts,dist=1e-5); b.faces.ensure_lookup_table(); g=set(); r=[]
    for f in b.faces:
        if f.index in g: continue
        y=[f]; l=[]; g.add(f.index)
        while y:
            q=y.pop(); l.append(q.index)
            for e in q.edges:
                for w in e.link_faces:
                    if w.index not in g: g.add(w.index); y.append(w)
        r.append(l)
    b.free(); return r
def dunya(): return [o for o in bpy.data.objects if o.type=='MESH']
def ayikla(kim,p):
    deri=mat('avci_r.png','avci_n.png',None,.35,ren=(.55,.42,.32)) if kim=='avci' else mat(None,'ocakli_deri_n.png',None,.45,ren=(.1,.06,.04))
    for o in dunya():
        if kim=='avci':
            if p in('helmet','armor') and ('hair' in o.name or 'head' in o.name): bpy.data.objects.remove(o); continue
            if len(o.data.materials)>1:
                if p=='armor': yuzsil(o,[f.index for f in o.data.polygons if f.material_index==1])
                else: o.data.materials[1]=mat(None,'ocakli_deri_n.png',None,.45,ren=(.12,.07,.045),tile=2)
        elif kim=='ocakli' and o.name.startswith('body'):
            if p in('armor','helmet'): bpy.data.objects.remove(o); continue
            if p=='gloves': o.data.materials[0]=deri
            else:
                z=[(o.matrix_world@v.co).z for v in o.data.vertices]; k=min(z)+(max(z)-min(z))*.62; yuzsil(o,[f.index for f in o.data.polygons if (o.matrix_world@f.center).z>k])
        elif kim=='kam':
            c=renkler(o,'kam_r.png'); lum=c.mean(1); sol=(lum>.2)&((c.max(1)-c.min(1))<.45*c.max(1)+.03)
            if p=='helmet':
                s=[]
                for l in parca(o):
                    if sum(sol[i] for i in l)>len(l)*.5: s+=l
                print('yuz',len(s),len(o.data.polygons),[len(l) for l in parca(o)]); yuzsil(o,s)
            if p=='gloves':
                o.data.materials.append(deri)
                for i,f in enumerate(o.data.polygons):
                    if sol[i]: f.material_index=1
def duz(o):
    for f in o.data.polygons: f.use_smooth=True
    return o
def cisim(ad,m,**k):
    getattr(bpy.ops.mesh,'primitive_'+ad+'_add')(**k); o=bpy.context.object; o.data.materials.append(m); return duz(o)
def takilar():
    if not SUZ or SUZ in 'ortak_ring':
        sifir(); al=mat(None,'ornate_war_hammer_nor_gl_1k.jpg',None,.78,1,(.82,.78,.72)); tas=mat(par=.95,ren=(.02,.3,.28)); r=[cisim('torus',al,major_radius=1,minor_radius=.15,major_segments=96,minor_segments=24,rotation=(math.pi/2,0,0))]
        r+=[cisim('torus',al,major_radius=1,minor_radius=.05,major_segments=96,rotation=(math.pi/2,0,0),location=(0,y,0)) for y in(-.17,.17)]
        for x in r: x.scale.z=1
        r.append(cisim('cylinder',al,radius=.46,depth=.34,vertices=48,location=(0,0,1.2))); r.append(cisim('torus',al,major_radius=.44,minor_radius=.07,major_segments=64,location=(0,0,1.38)))
        t=cisim('uv_sphere',tas,radius=.42,segments=8,ring_count=6,location=(0,0,1.42)); t.scale.z=.75
        for f in t.data.polygons: f.use_smooth=False
        r.append(t)
        for i in range(10): a=i*math.pi/5; r.append(cisim('uv_sphere',al,radius=.075,segments=16,ring_count=8,location=(.52*math.cos(a),.52*math.sin(a),1.36)))
        bpy.context.view_layer.update(); cek('ortak_ring',r,(0,0,0),(.55,-1,.5))
    if not SUZ or SUZ in 'ortak_neck':
        sifir(); al=mat(None,'ornate_war_hammer_nor_gl_1k.jpg',None,.78,1,(.82,.78,.72)); tas=mat(par=.95,ren=(.02,.3,.28)); r=[]; n=46
        for i in range(n):
            a=math.pi*2*i/n-math.pi/2; x=1.0*math.cos(a); z=1.25*math.sin(a)+(.0 if math.sin(a)>0 else -.25*abs(math.sin(a))**6); a2=a+math.pi/2
            o=cisim('torus',al,major_radius=.085,minor_radius=.028,major_segments=24,minor_segments=10,location=(x,0,z)); o.rotation_euler=(math.pi/2 if i%2 else 0,-a2,0); o.scale.x=1.45; r.append(o)
        for ra,mi,y in((.36,.07,0),(.25,.03,-.05)): r.append(cisim('torus',al,major_radius=ra,minor_radius=mi,major_segments=64,location=(0,y,-1.95),rotation=(math.pi/2,0,0)))
        d=cisim('cylinder',al,radius=.35,depth=.08,vertices=64,location=(0,.03,-1.95),rotation=(math.pi/2,0,0)); r.append(d); t=cisim('uv_sphere',tas,radius=.23,segments=10,ring_count=8,location=(0,-.05,-1.95)); t.scale.y=.6
        for f in t.data.polygons: f.use_smooth=False
        r.append(t)
        for i in range(8): a=i*math.pi/4; o=cisim('cone',al,radius1=.07,depth=.22,location=(.48*math.cos(a),0,-1.95+.48*math.sin(a))); o.rotation_euler=(0,math.pi/2-a,0); r.append(o)
        bpy.context.view_layer.update(); cek('ortak_neck',r,(0,0,0),(.25,-1,.18))
    if not SUZ or SUZ in 'ortak_belt':
        sifir(); de=mat(None,'ocakli_deri_n.png',None,.42,0,(.16,.075,.035),tile=1); al=mat(None,'ornate_war_hammer_nor_gl_1k.jpg',None,.78,1,(.82,.78,.72)); r=[]
        v=[];f=[];n=96
        for i in range(n):
            a=2*math.pi*i/n
            for (dr,z) in((0,-.2),(.0,.2),(.07,.2),(.07,-.2)): v.append(((1.25+dr)*math.cos(a),(.85+dr)*math.sin(a),z))
        for i in range(n):
            for k in range(4): j=(i+1)%n; f.append((i*4+k,i*4+(k+1)%4,j*4+(k+1)%4,j*4+k))
        me=bpy.data.meshes.new('k'); me.from_pydata(v,[],f); me.update(); uv=me.uv_layers.new()
        for p in me.polygons:
            for l,(a,b) in zip(p.loop_indices,((0,0),(0,1),(1,1),(1,0))): uv.data[l].uv=((p.index//4+a)/n*6%1.0001,b*.3)
        o=bpy.data.objects.new('k',me); bpy.context.collection.objects.link(o); me.materials.append(de); q=o.modifiers.new('b','BEVEL'); q.width=.02; q.segments=2; r.append(o)
        def yer(a,z=0,e=.09): return ((1.25+e)*math.cos(a),(.85+e)*math.sin(a),z)
        for i in range(26):
            a=2*math.pi*i/26
            if abs(math.atan2(math.sin(a+math.pi/2),math.cos(a+math.pi/2)))<.42: continue
            for z in(-.13,.13): r.append(cisim('uv_sphere',al,radius=.035,segments=12,ring_count=8,location=yer(a,z,.07)))
            if i%3==0: o=cisim('cylinder',al,radius=.12,depth=.05,vertices=32,location=yer(a)); o.rotation_euler=(math.pi/2,0,a+math.pi/2); r.append(o)
        o=cisim('cylinder',al,radius=.36,depth=.1,vertices=64,location=(0,-.98,0),rotation=(math.pi/2,0,0)); r.append(o)
        for ra,mi in((.36,.06),(.24,.03)): r.append(cisim('torus',al,major_radius=ra,minor_radius=mi,major_segments=64,location=(0,-1.03,0),rotation=(math.pi/2,0,0)))
        t=cisim('uv_sphere',mat(par=.95,ren=(.02,.3,.28)),radius=.15,segments=10,ring_count=8,location=(0,-1.04,0)); r.append(t); bpy.context.view_layer.update(); cek('ortak_belt',r,(0,0,0),(.35,-1,.62))
if __name__=='__main__':
    if not SUZ or 'ortak' in SUZ: takilar()
    for kim in ('alp','avci','kam','ocakli'):
        sil=dict(alp='Group61487.001',avci='LOW_bow',kam='Asa',ocakli='Cekic')[kim]
        if SUZ and not any(SUZ in f'{kim}_{p}' for p in ('weapon','helmet','armor','gloves','boots')): continue
        for p in ('weapon','helmet','armor','gloves','boots'):
            if SUZ and SUZ not in f'{kim}_{p}': continue
            o=yukle(kim)
            if p=='weapon':
                for x in o:
                    if x.name!=sil: bpy.data.objects.remove(x)
                if kim=='avci': kes(dunya(),['LeftHand','LeftLowerArm','RightHand'])
                if kim in('kam','ocakli'):
                    import numpy as np
                    for x in dunya():
                        c=np.array([(x.matrix_world@f.center)[:] for f in x.data.polygons]); e=c.ptp(0).argmax() if hasattr(c,'ptp') else np.ptp(c,axis=0).argmax(); t=c[:,e]; m=(t.min()+t.max())/2; bas=max(t,key=lambda q:0) if 0 else None
                        gen=lambda a:np.ptp(np.delete(c[a],e,1),axis=0).max(); L=t<t.min()+.15*np.ptp(t); H=t>t.max()-.15*np.ptp(t); ust=gen(H)>gen(L) if kim=='ocakli' else [x.data.materials[f.material_index].name for f in x.data.polygons] and None
                        if ust is None: em=[i for i,f in enumerate(x.data.polygons) if x.data.materials[f.material_index].node_tree.nodes['Principled BSDF'].inputs['Emission Strength'].default_value>1]; ust=t[em].mean()>m
                        k=.5; yuzsil(x,[i for i in range(len(t)) if ((t[i]<t.max()-k*np.ptp(t)) if ust else (t[i]>t.min()+k*np.ptp(t)))])
                o=[x for x in bpy.data.objects if x.type=='MESH']
                import numpy as np
                P=np.array([(x.matrix_world@v.co)[:] for x in o for v in x.data.vertices]); c=P.mean(0); u,s,vt=np.linalg.svd(P-c,full_matrices=False); A=Matrix([vt[0],vt[1],np.cross(vt[0],vt[1])]).to_4x4()
                for x in o: x.matrix_world=A@Matrix.Translation(-Vector(c))@x.matrix_world
                cek(f'{kim}_{p}',o,(90,0,0),(.12,-1,.12),yat=dict(alp=135-90,avci=-135,kam=-135,ocakli=-135)[kim])
            else:
                o=[x for x in o if x.name!=sil or bpy.data.objects.remove(x)]
                o=kes(o,dict(helmet=BAS,armor=GOV,gloves=EL,boots=AY)[p]); ayikla(kim,p); o=dunya()
                if p=='boots' and kim!='ocakli':
                    z=[(x.matrix_world@v.co).z for x in o for v in x.data.vertices]; k=min(z)+(max(z)-min(z))*dict(alp=1,avci=.8,kam=.42)[kim]
                    for x in o: yuzsil(x,[f.index for f in x.data.polygons if (x.matrix_world@f.center).z>k])
                cek(f'{kim}_{p}',o,(0,-90,0) if p=='gloves' else (0,0,-50) if p=='boots' else (0,0,0),yat=-28 if p=='gloves' else 0)
