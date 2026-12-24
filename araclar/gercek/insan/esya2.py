# Çanta görselleri: kahraman kurulurken parçalar daha birleşmeden seçilir ve tek tek çekilir. Kahraman betiği 'esya' sözüyle çağrılır
import bpy,sys,os,math,bmesh
from mathutils import Vector,Euler,Matrix
import numpy as np
OUT='/tmp/mh/esya'; ES='/home/claude/kut-oyun/araclar/gercek/esya.py'
def ortam():
    k=open(ES).read(); g={'__name__':'x'}; a=sys.argv; sys.argv=['x',OUT]; exec(compile(k,ES,'exec'),g); sys.argv=a; src=k[k.index('def sifir():'):k.index('def cek(')].replace("bpy.ops.wm.read_factory_settings(use_empty=True); ",""); exec(src,g); g['sifir'](); return g['cek']
BASL={'alp':('migfer','kaburga','percin','burunluk','enselik','tug'),'kam':('kulah','alinlik','boynuz','catal','tuy2','sacak','boncuk'),'avci':('kulah','alinlik','tuy2'),'ocakli':('migfer','tepekusak','migp','tepelik','yanaklik','yankenar')}
HAR=('beden','goz','kil','orgu','sadak','ok','tuy4','askı','davul','tuy3','Silah','Kor','kin','bicaksap')
def kes(o,kem,esik=.5,yalniz=None):
    g={q.index for q in o.vertex_groups if q.name in kem}; 
    if not g: return False
    w=[sum(q.weight for q in v.groups if q.group in g)/max(1e-6,sum(q.weight for q in v.groups)) for v in o.data.vertices]; b=bmesh.new(); b.from_mesh(o.data); b.verts.ensure_lookup_table(); s=[f for f in b.faces if sum(w[v.index] for v in f.verts)/len(f.verts)<esik or (yalniz and not yalniz(f.calc_center_median()))]; bmesh.ops.delete(b,geom=s,context='FACES'); bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); b.to_mesh(o.data); n=len(b.faces); b.free(); return n>0
def ciz(I,kim,deri):
    os.makedirs(OUT,exist_ok=True); cek=ortam(); s=bpy.context.scene
    for o in I.parca: o.modifiers.clear(); m=o.matrix_world.copy(); o.parent=None; o.matrix_world=m; o.hide_render=True
    hz=I.A.data.bones['Head'].head_local.z; 
    def kopya(o): k=o.copy(); k.data=o.data.copy(); s.collection.objects.link(k); k.hide_render=False; return k
    def yap(p,sec,kem=None,esik=.5,yalniz=None,**kw):
        l=[]
        for o in I.parca:
            if not sec(o.name): continue
            k=kopya(o)
            if kem and not kes(k,kem,esik,yalniz): bpy.data.objects.remove(k); continue
            if o.name.startswith('beden'): k.data.materials[0]=deri
            l.append(k)
        cek(f'{kim}_{p}',l,**kw); 
        for x in l+[o for o in bpy.data.objects if o.type in('LIGHT','CAMERA')]: bpy.data.objects.remove(x)
    har=lambda n:n.startswith(HAR); bas=lambda n:n.startswith(BASL[kim])
    yap('helmet',lambda n:bas(n) or n.startswith('kurk') and kim in('kam','avci','ocakli'),['Head'],.9)
    AY=('rehmanpolanski_viking_pants','toigo','rehmanpolanski_viking_boots','culturalibre')
    yap('armor',lambda n:not har(n) and not bas(n) and not n.startswith(AY),['Hips','Spine','Chest','LeftShoulder','RightShoulder','LeftUpperArm','RightUpperArm','LeftUpperLeg','RightUpperLeg'],.5,(lambda c:c.z<hz+.02))
    yap('gloves',lambda n:not n.startswith(('Silah','Kor','kalkan','gobek','goz','kil')),['RightHand','RightLowerArm'],.5,don=(0,-90,0),yat=-28)
    yap('boots',lambda n:not n.startswith(('beden','rehmanpolanski_viking_pants','toigo','donitz','kurdele','cingirak','serit','dizlik')) ,['LeftFoot','LeftToes','LeftLowerLeg'],.5,don=(0,0,-50))
    # silah: ana ekseni yatırıp çaprazlar
    l=[kopya(o) for o in I.parca if o.name.startswith(('Silah','Kor'))]; P=np.array([(x.matrix_world@v.co)[:] for x in l for v in x.data.vertices]); c=P.mean(0); lo,hi=P.min(0),P.max(0); e=int(np.argmax(hi-lo)); ek=np.zeros(3); ek[e]=1; uc=1
    if kim!='avci': el=np.array(I.A.data.bones['RightHand'].tail_local[:]); uc=1 if hi[e]-el[e]>el[e]-lo[e] else -1
    ek*=uc; dik=np.array([0,0,1.]) if e!=2 else np.array([1.,0,0])
    if kim=='avci': dik=np.array([1.,0,0])
    A=Matrix([ek,dik,np.cross(ek,dik)]).to_4x4()
    if kim in('kam','ocakli'):
        sn=(hi[e] if uc>0 else lo[e])-uc*.62
        for x in l:
            b=bmesh.new(); b.from_mesh(x.data); bmesh.ops.delete(b,geom=[f for f in b.faces if (f.calc_center_median()[e]-sn)*uc<0],context='FACES'); b.to_mesh(x.data); b.free()
        l=[x for x in l if len(x.data.polygons) or bpy.data.objects.remove(x)]
    for x in l: x.matrix_world=A@Matrix.Translation(-Vector(c))@x.matrix_world
    cek(f'{kim}_weapon',l,don=(90,0,0),bak=(.12,-1,.12),yat=-45 if kim!='avci' else -45); print('ESYA TAMAM',kim)
