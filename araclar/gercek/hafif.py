# Kalabalık için sadeleştirilmiş kopya: hafif.py ad oran
import bpy,sys
ad,o=sys.argv[1],float(sys.argv[2]); bpy.ops.wm.open_mainfile(filepath=f'cikti/{ad}{"" if ad=="alp" else "_son"}.blend'); A=bpy.data.objects['Iskelet']; ms=[x for x in bpy.data.objects if x.type=='MESH' and x.parent==A]
for x in bpy.data.objects: x.select_set(False)
for m in ms:
    m.select_set(True); bpy.context.view_layer.objects.active=m; d=m.modifiers.new('d','DECIMATE'); d.ratio=o if len(m.data.polygons)>300 else .7; bpy.ops.object.modifier_move_to_index(modifier='d',index=0); bpy.ops.object.modifier_apply(modifier='d'); m.select_set(False)
for x in (A,*ms): x.select_set(True)
bpy.context.view_layer.objects.active=A; bpy.ops.export_scene.fbx(filepath=f'/home/claude/kut-oyun/unity/KUT/Assets/KUT/Gercek/Kisi/{ad}_h.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('OK',ad,sum(sum(len(p.vertices)-2 for p in m.data.polygons) for m in ms))
