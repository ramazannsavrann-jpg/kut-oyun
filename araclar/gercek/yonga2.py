import bpy
from mathutils import Vector as V
bpy.ops.wm.open_mainfile(filepath='cikti/yonga.blend'); C=bpy.context; o=[x for x in bpy.data.objects if x.type=='MESH'][0]
a=bpy.data.armatures.new('Iskelet'); A=bpy.data.objects.new('Iskelet',a); C.scene.collection.objects.link(A); [x.select_set(False) for x in bpy.data.objects]; A.select_set(True); C.view_layer.objects.active=A; bpy.ops.object.mode_set(mode='EDIT')
def B(n,h,t,p=None): b=a.edit_bones.new(n); b.head=V(h); b.tail=V(t); b.parent=a.edit_bones.get(p) if p else None
B('Hips',(0,0,.86),(0,0,1.02)); B('Spine',(0,0,1.02),(0,.02,1.22),'Hips'); B('Chest',(0,.02,1.22),(0,.02,1.5),'Spine'); B('Neck',(0,-.1,1.5),(0,-.24,1.52),'Chest'); B('Head',(0,-.24,1.52),(0,-.42,1.6),'Neck')
for s,g in((1,'Left'),(-1,'Right')):
    B(g+'Shoulder',(s*.12,.08,1.55),(s*.4,.1,1.55),'Chest'); B(g+'UpperArm',(s*.4,.1,1.55),(s*.68,.09,1.45),g+'Shoulder'); B(g+'LowerArm',(s*.68,.09,1.45),(s*.95,.1,1.37),g+'UpperArm'); B(g+'Hand',(s*.95,.1,1.37),(s*1.12,.1,1.33),g+'LowerArm'); B(g+'UpperLeg',(s*.18,0,.84),(s*.21,-.03,.48),'Hips'); B(g+'LowerLeg',(s*.21,-.03,.48),(s*.23,.02,.12),g+'UpperLeg'); B(g+'Foot',(s*.23,.02,.12),(s*.24,-.18,.03),g+'LowerLeg')
bpy.ops.object.mode_set(mode='OBJECT'); o.select_set(True); C.view_layer.objects.active=A; bpy.ops.object.parent_set(type='ARMATURE_AUTO'); print('AGIRLIK',sum(1 for v in o.data.vertices if not v.groups),len(o.data.vertices))
bpy.ops.export_scene.fbx(filepath='cikti/yonga.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
