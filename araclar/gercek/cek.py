import bpy,sys,os
f,n=sys.argv[1:3]; bpy.ops.wm.open_mainfile(filepath=f,use_scripts=False); os.makedirs('tex/'+n,exist_ok=True)
for i in bpy.data.images:
    if i.packed_file:
        d=bytes(i.packed_file.data); e='png' if d[:4]==b'\x89PNG' else 'jpg' if d[:2]==b'\xff\xd8' else 'tga'; open(f'tex/{n}/{i.name.replace("/","_")}.{e}','wb').write(d)
print('##',n)
for o in bpy.data.objects:
    if o.type=='MESH': print(' M',o.name,len(o.data.polygons),[s.material.name if s.material else None for s in o.material_slots],[(m.type,getattr(m,'levels','')) for m in o.modifiers],tuple(round(x,2) for x in o.dimensions),'gizli' if o.hide_render else '')
    elif o.type=='ARMATURE': print(' A',o.name,len(o.data.bones),[b.name for b in o.data.bones][:60])
for m in bpy.data.materials:
    if m.node_tree: print(' mat',m.name,[(x.type,x.image.name if getattr(x,'image',None) else '') for x in m.node_tree.nodes if x.type in('TEX_IMAGE','BSDF_PRINCIPLED','GROUP')])
print(' img',[(i.name,tuple(i.size),bool(i.packed_file)) for i in bpy.data.images]); print(' act',[(a.name,tuple(a.frame_range)) for a in bpy.data.actions][:30])
