# modelden saydam resim: kart.py ad cikti yon(yan|ust) [genislik]
import bpy,sys,glob
from mathutils import Vector
ad,o,yon=sys.argv[1:4]; bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=f'ph/{ad}/{ad}.gltf'); s=bpy.context.scene
ms=[x for x in s.objects if x.type=='MESH']; print([(m.name,len(m.data.polygons),tuple(round(v,2) for v in m.dimensions),tuple(round(v,2) for v in m.location)) for m in ms][:12])
k=int(sys.argv[4]) if len(sys.argv)>4 else 0; m=ms[k]
for x in ms:
    if x!=m: x.hide_render=True
bpy.context.view_layer.update(); P=[m.matrix_world@Vector(c) for c in m.bound_box]; a=Vector([min(p[i] for p in P) for i in range(3)]); b=Vector([max(p[i] for p in P) for i in range(3)]); c=(a+b)/2; d=b-a
cd=bpy.data.cameras.new('c'); cam=bpy.data.objects.new('c',cd); s.collection.objects.link(cam); s.camera=cam; cd.type='ORTHO'; cd.clip_end=100
v=Vector((0,-1,0)) if yon=='yan' else Vector((0,0,1)); cam.location=c+v*(d.length+1); cam.rotation_euler=v.to_track_quat('Z','Y').to_euler(); w,h=(d.x,d.z) if yon=='yan' else (d.x,d.y); cd.ortho_scale=max(w,h)*1.02
s.world=bpy.data.worlds.new('w'); s.world.use_nodes=True
for n in s.world.node_tree.nodes:
    if n.type=='BACKGROUND': n.inputs[0].default_value=(1,1,1,1); n.inputs[1].default_value=1.0
l=bpy.data.lights.new('l','SUN'); l.energy=1.6; q=bpy.data.objects.new('l',l); s.collection.objects.link(q); q.rotation_euler=(.5,.2,0)
s.render.engine='CYCLES'; s.cycles.samples=48; s.cycles.use_denoising=False; s.render.film_transparent=True; s.view_settings.view_transform='Standard'; R=512; s.render.resolution_x=int(R*w/max(w,h)); s.render.resolution_y=int(R*h/max(w,h)); s.render.image_settings.file_format='PNG'; s.render.image_settings.color_mode='RGBA'; s.render.filepath=o; bpy.ops.render.render(write_still=True)
