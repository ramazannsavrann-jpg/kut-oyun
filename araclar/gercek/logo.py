# KUT logosu (Kor Taş), harfler bizim: python3 araclar/gercek/logo.py logo|simge ORNEK OLCEK KLASOR/ ; sonra araclar/logo_yerlestir.py
import bpy, math, sys, random
from mathutils import Vector
AD='kor'; TEK=sys.argv[1]=='simge'; S=int(sys.argv[2]) if len(sys.argv)>2 else 64; OL=float(sys.argv[3]) if len(sys.argv)>3 else 1
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.samples=S; sc.cycles.use_denoising=True; sc.cycles.max_bounces=5
sc.render.resolution_x=int(1400*OL); sc.render.resolution_y=int(860*OL); sc.view_settings.view_transform='Filmic'; sc.view_settings.look='High Contrast'
def don(p,a,s=1,x=0,y=0): return [(x+s*(u*math.cos(a)-v*math.sin(a)),y+s*(u*math.sin(a)+v*math.cos(a))) for u,v in p]
# kendi harflerimiz: K iki bıçak, U kor taşıyan çanak, T yere saplanmış balta
K=[[(-.98,1.05),(-.62,1.18),(-.52,1.0),(-.52,.26),(.05,1.12),(.5,1.2),(.3,.92),(-.2,.16),(.38,-.86),(.62,-1.2),(.16,-1.08),(-.52,-.06),(-.52,-.92),(-.7,-1.28),(-.94,-.92),(-.94,.86)]]
U=[[(-1.0,1.2),(-.62,1.06),(-.54,.9),(-.54,-.18),(-.42,-.5),(0,-.74),(.42,-.5),(.54,-.18),(.54,.9),(.62,1.06),(1.0,1.2),(.94,.86),(.94,-.3),(.72,-.8),(0,-1.36),(-.72,-.8),(-.94,-.3),(-.94,.86)]]
T=[[(-1.08,1.28),(-.86,1.02),(-.3,1.06),(0,1.2),(.3,1.06),(.86,1.02),(1.08,1.28),(1.02,.62),(.84,.42),(.66,.62),(.24,.62),(.22,-.7),(0,-1.42),(-.22,-.7),(-.24,.62),(-.66,.62),(-.84,.42),(-1.02,.62)]]
def harf(P,x,mat,ext=.2,bev=.13,s=1,y=0,res=0):
    c=bpy.data.curves.new('h','CURVE'); c.dimensions='2D'; c.fill_mode='BOTH'; c.extrude=ext; c.bevel_depth=bev; c.bevel_resolution=res; c.offset=-bev*.8
    for p in P:
        q=c.splines.new('POLY'); q.points.add(len(p)-1); q.use_cyclic_u=True
        for i,(u,v) in enumerate(p): q.points[i].co=(u*s,v*s,0,1)
    o=bpy.data.objects.new('h',c); sc.collection.objects.link(o); o.rotation_euler=(math.pi/2,0,0); o.location=(x,0,y); c.materials.append(mat); return o
def mesh(o,alt=0,kuv=0,gur=.6):
    bpy.context.view_layer.objects.active=o; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.object.convert(target='MESH')
    if alt:
        m=o.modifiers.new('r','REMESH'); m.mode='VOXEL'; m.voxel_size=alt; t=bpy.data.textures.new('t','CLOUDS'); t.noise_scale=gur; t.noise_depth=4; d=o.modifiers.new('d','DISPLACE'); d.texture=t; d.strength=kuv; d.mid_level=.5; d.texture_coords='GLOBAL'
    return o
def nd(M): M.use_nodes=True; return M.node_tree, M.node_tree.nodes['Principled BSDF']
def lav(renk=(1,.23,.02),guc=14,taban=(.045,.04,.045),olc=1.5,ince=.035):
    M=bpy.data.materials.new('lav'); t,b=nd(M); L=t.links; tc=t.nodes.new('ShaderNodeTexCoord'); g=t.nodes.new('ShaderNodeNewGeometry')
    n=t.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=2.2; n.inputs['Detail'].default_value=6; mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs[0].default_value=.22; L.new(g.outputs['Position'],mx.inputs[6]); L.new(n.outputs['Color'],mx.inputs[7]); L.new(g.outputs['Position'],n.inputs['Vector'])
    v=t.nodes.new('ShaderNodeTexVoronoi'); v.feature='DISTANCE_TO_EDGE'; v.inputs['Scale'].default_value=olc; L.new(mx.outputs[2],v.inputs['Vector']); r=t.nodes.new('ShaderNodeValToRGB'); e=r.color_ramp.elements; e[0].position=0; e[0].color=(1,1,1,1); e[1].position=ince; e[1].color=(0,0,0,1); x=r.color_ramp.elements.new(ince*.35); x.color=(.55,.55,.55,1); L.new(v.outputs['Distance'],r.inputs[0])
    # damarlar korun yakınında parlar
    sep=t.nodes.new('ShaderNodeVectorMath'); sep.operation='DISTANCE'; sep.inputs[1].default_value=(0,0,-.2); L.new(g.outputs['Position'],sep.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=.6; mr.inputs[2].default_value=4.2; mr.inputs[3].default_value=1; mr.inputs[4].default_value=.12; L.new(sep.outputs['Value'],mr.inputs[0]); mu=t.nodes.new('ShaderNodeMath'); mu.operation='MULTIPLY'; L.new(r.outputs[0],mu.inputs[0]); L.new(mr.outputs[0],mu.inputs[1]); m2=t.nodes.new('ShaderNodeMath'); m2.operation='MULTIPLY'; m2.inputs[1].default_value=guc; L.new(mu.outputs[0],m2.inputs[0]); L.new(m2.outputs[0],b.inputs['Emission Strength']); b.inputs['Emission Color'].default_value=(*renk,1)
    n2=t.nodes.new('ShaderNodeTexNoise'); n2.inputs['Scale'].default_value=9; n2.inputs['Detail'].default_value=9; L.new(g.outputs['Position'],n2.inputs['Vector']); r2=t.nodes.new('ShaderNodeValToRGB'); r2.color_ramp.elements[0].color=(*[q*.4 for q in taban],1); r2.color_ramp.elements[1].color=(*[q*3.4 for q in taban],1); r2.color_ramp.elements[0].position=.3; r2.color_ramp.elements[1].position=.72; L.new(n2.outputs['Fac'],r2.inputs[0]); L.new(r2.outputs[0],b.inputs['Base Color']); b.inputs['Roughness'].default_value=.62; bu=t.nodes.new('ShaderNodeBump'); bu.inputs['Strength'].default_value=.55; bu.inputs['Distance'].default_value=.05; L.new(n2.outputs['Fac'],bu.inputs['Height']); L.new(bu.outputs[0],b.inputs['Normal']); return M
def metal(renk,par=.25,yip=.5,pas=None):
    M=bpy.data.materials.new('met'); t,b=nd(M); L=t.links; b.inputs['Metallic'].default_value=1; b.inputs['Base Color'].default_value=(*renk,1); g=t.nodes.new('ShaderNodeNewGeometry'); n=t.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=5; n.inputs['Detail'].default_value=9; n.inputs['Roughness'].default_value=.7; L.new(g.outputs['Position'],n.inputs['Vector']); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[3].default_value=par*.6; mr.inputs[4].default_value=par*1.9; L.new(n.outputs['Fac'],mr.inputs[0]); L.new(mr.outputs[0],b.inputs['Roughness']); bu=t.nodes.new('ShaderNodeBump'); bu.inputs['Strength'].default_value=yip*.35; bu.inputs['Distance'].default_value=.03; L.new(n.outputs['Fac'],bu.inputs['Height']); L.new(bu.outputs[0],b.inputs['Normal'])
    if pas: r=t.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].position=.36; r.color_ramp.elements[1].position=.62; r.color_ramp.elements[0].color=(*pas,1); r.color_ramp.elements[1].color=(*renk,1); L.new(n.outputs['Fac'],r.inputs[0]); L.new(r.outputs[0],b.inputs['Base Color'])
    return M
def isi(renk,guc):
    M=bpy.data.materials.new('isi'); M.use_nodes=True; t=M.node_tree; t.nodes.clear(); e=t.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=(*renk,1); e.inputs[1].default_value=guc; o=t.nodes.new('ShaderNodeOutputMaterial'); t.links.new(e.outputs[0],o.inputs[0]); return M
def alan(yer,hed,guc,boy,renk):
    L=bpy.data.lights.new('l','AREA'); L.energy=guc; L.size=boy; L.color=renk; o=bpy.data.objects.new('l',L); sc.collection.objects.link(o); o.location=yer; o.rotation_euler=(Vector(hed)-Vector(yer)).to_track_quat('-Z','Y').to_euler()
def nokta(yer,guc,renk,r=.2): L=bpy.data.lights.new('p','POINT'); L.energy=guc; L.color=renk; L.shadow_soft_size=r; o=bpy.data.objects.new('p',L); sc.collection.objects.link(o); o.location=yer
def dunya(renk,g=1):
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; t=w.node_tree; b=t.nodes['Background']; tc=t.nodes.new('ShaderNodeTexCoord'); s=t.nodes.new('ShaderNodeSeparateXYZ'); r=t.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].position=.35; r.color_ramp.elements[0].color=(*[q*.12 for q in renk],1); r.color_ramp.elements[1].position=.9; r.color_ramp.elements[1].color=(*renk,1); m=t.nodes.new('ShaderNodeMath'); m.operation='MULTIPLY_ADD'; m.inputs[1].default_value=.5; m.inputs[2].default_value=.5; t.links.new(tc.outputs['Generated'],s.inputs[0]); t.links.new(s.outputs[2],m.inputs[0]); t.links.new(m.outputs[0],r.inputs[0]); t.links.new(r.outputs[0],b.inputs[0]); b.inputs[1].default_value=g
def kam(yer=(0,-13,.35),hed=(0,0,-.02),odak=62):
    k=bpy.data.cameras.new('k'); k.lens=odak; o=bpy.data.objects.new('k',k); sc.collection.objects.link(o); o.location=yer; o.rotation_euler=(Vector(hed)-Vector(yer)).to_track_quat('-Z','Y').to_euler(); sc.camera=o
def kor(x,y,z,r,renk=(1,.3,.03),guc=16,tas=None):
    # çatlamış kor taşı
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=r,location=(x,y,z)); o=bpy.context.object; rnd=random.Random(4)
    for v in o.data.vertices: v.co*=rnd.uniform(.86,1.12)
    o.scale=(.85,.8,1.12); o.data.materials.append(isi(renk,guc)); return o
if AD=='kor':
    M=lav((1,.12,.005),7); 
    for P,x in (((U,-.12),) if TEK else ((K,-2.55),(U,-.12),(T,2.42))): mesh(harf(P,x,M,.26,.14,1.08),.028,.1,.45)
    O=kor(-.12,-.05,.12,.38,(1,.2,.02),1); O.data.materials.clear(); O.data.materials.append(lav((1,.25,.02),16,(.5,.06,.01),5,.12)); nokta((-.12,-.9,.15),70,(1,.3,.05)); nokta((-.12,.6,.2),110,(1,.25,.04))
    rnd=random.Random(8); I=isi((1,.22,.02),9)
    for i in range(46): a=rnd.gauss(0,.5); h=rnd.uniform(.3,2.0); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=rnd.uniform(.008,.024),location=(a*(.5+h*.6),rnd.uniform(-1.2,.3),h)); bpy.context.object.data.materials.append(I)
    dunya((.04,.05,.1),1); alan((-4,-5,6),(0,0,0),620,3,(.75,.85,1)); alan((5,-3,4),(1,0,0),300,2.5,(1,.7,.45)); kam((0,-13.4,.3),(0,0,.1))

sc.render.film_transparent=True; sc.render.image_settings.file_format='PNG'; sc.render.image_settings.color_mode='RGBA'
if TEK: sc.render.resolution_x=sc.render.resolution_y=int(900*OL); k=sc.camera; k.location=(-.12,-13.4,.2); k.rotation_euler=(Vector((-.12,0,-.02))-k.location).to_track_quat('-Z','Y').to_euler(); k.data.lens=124
sc.render.filepath=''+(sys.argv[4] if len(sys.argv)>4 else '/tmp/')+('simge' if TEK else 'logo')+'.png'; bpy.ops.render.render(write_still=True)
