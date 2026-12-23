import bpy
bpy.ops.wm.open_mainfile(filepath='src/kurt/x/Wolf.blend',use_scripts=False); C=bpy.context
A=bpy.data.objects['skeleton']; o=bpy.data.objects['Wolf.001']; yk=bpy.data.collections.new('y'); C.scene.collection.children.link(yk)
for x in (A,o):
    yk.objects.link(x); x.hide_set(False); x.hide_viewport=False; C.view_layer.objects.active=x
    if x.mode!='OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
A.data.pose_position='REST'; C.view_layer.update()
for x in bpy.data.objects: x.select_set(False)
o.select_set(True); C.view_layer.objects.active=o; s=o.modifiers.new('s','SUBSURF'); s.levels=1; bpy.ops.object.modifier_move_to_index(modifier='s',index=0); bpy.ops.object.modifier_apply(modifier='s')
for p in o.data.polygons: p.use_smooth=True
A.data.pose_position='POSE'; C.scene.frame_start=1; C.scene.frame_end=42; C.scene.render.fps=30
A.select_set(True); bpy.ops.export_scene.fbx(filepath='/home/claude/kut-oyun/unity/KUT/Assets/KUT/Gercek/Kisi/kurt.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('OK',len(o.data.polygons),[q.name for q in o.modifiers],o.parent)
