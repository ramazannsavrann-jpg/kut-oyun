# yeni kahramanın kalabalık kopyası: hafif2.py ad hedefÜçgen
import sys; sys.path.insert(0,'/tmp/mh/is'); from pisir import *
ad,h=sys.argv[1],int(sys.argv[2]); bpy.ops.wm.open_mainfile(filepath=f'/tmp/mh/{ad}2.blend'); A=bpy.data.objects['Iskelet']; ms=[bpy.data.objects[n] for n in('Beden','Silah') if n in bpy.data.objects]; top=sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in ms)
for o in ms: sade(o,int(h*sum(len(p.vertices)-2 for p in o.data.polygons)/top))
class I_: pass
I=I_(); I.A=A; I.parca=ms; fbx(I,ad+'_h')
