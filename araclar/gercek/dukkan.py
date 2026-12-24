# Başlangıç bıçağı ve pazar tezgâhı (kendi modelimiz): python3 araclar/gercek/dukkan.py CIKTI  -> fbx'ler Gercek/Cevre'ye, bıçak resmi CIKTI'ya
import bpy,sys,os,math,bmesh; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
CIK=sys.argv[1]; sys.argv=[sys.argv[0],CIK]
import esya as E
from mathutils import Vector as V, Matrix
K='unity/KUT/Assets/KUT/Gercek/'
def nes(ad,vs,fs,m,uv=None,yum=False):
    me=bpy.data.meshes.new(ad); me.from_pydata(vs,[],fs); me.materials.append(m); u=me.uv_layers.new()
    for p in me.polygons:
        p.use_smooth=yum; n=p.normal; a=max(range(3),key=lambda i:abs(n[i])); ks=[i for i in range(3) if i!=a]
        for l in p.loop_indices: c=me.vertices[me.loops[l].vertex_index].co; u.data[l].uv=(c[ks[0]]*(uv or 1),c[ks[1]]*(uv or 1))
    me.update(); o=bpy.data.objects.new(ad,me); bpy.context.scene.collection.objects.link(o); return o
def kutu(ad,p,b,m,don=0,uv=1.2):
    x,y,z=[q/2 for q in b]; e=.012; o=nes(ad,[(-x,-y,-z),(x,-y,-z),(x,y,-z),(-x,y,-z),(-x,-y,z),(x,-y,z),(x,y,z),(-x,y,z)],[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],m,uv); o.location=p; o.rotation_euler=(0,0,don); w=o.modifiers.new('b','BEVEL'); w.width=e; w.segments=1; return o
def birlesik(l,ad):
    bpy.ops.object.select_all(action='DESELECT')
    for o in l: o.select_set(True)
    bpy.context.view_layer.objects.active=l[0]; bpy.ops.object.convert(target='MESH'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); bpy.ops.object.join(); o=bpy.context.object; o.name=ad; return o
def yaz(o,f): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o; bpy.ops.export_scene.fbx(filepath=os.path.abspath(K+'Cevre/'+f),use_selection=True,object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',path_mode='STRIP'); print('OK',f,len(o.data.polygons))
# ---- bıçak: uç -Y yönünde, tutuş yeri sıfırda ----
def bicak():
    ce=E.mat(par=.5,met=.85,ren=(.86,.88,.93)); ce.name='celik'; sa=E.mat('pine_bark_Diffuse.jpg','pine_bark_nor_gl.jpg',None,.3,ren=(.62,.36,.2),tile=1); sa.name='sap'; pi=E.mat(par=.7,met=1,ren=(.8,.52,.2)); pi.name='pirinc'
    # namlu: tek ağızlı, sırtı kalın, ucu kavisli
    pr=[(0,.0,.022,-.024),(.05,.0,.024,-.028),(.12,.0,.025,-.031),(.19,.0,.023,-.03),(.24,.0,.017,-.024),(.275,.0,.009,-.012),(.297,0,.0,-.001)]; vs=[]; fs=[]
    for u,_,ust,alt in pr: kal=.0052*(1-u/.36); vs+=[(0,-u-.045,alt),(kal,-u-.045,alt*.35+ust*.1),(kal*.8,-u-.045,ust),(-kal*.8,-u-.045,ust),(-kal,-u-.045,alt*.35+ust*.1)]
    for i in range(len(pr)-1):
        for j in range(5): a=i*5+j; b=i*5+(j+1)%5; fs.append((a,b,b+5,a+5))
    fs+=[(4,3,2,1,0)]; r=[nes('namlu',vs,fs,ce,6)]
    n=14; hal=[]; vs=[]; fs=[]; m=16
    for i in range(n+1):
        t=i/n; y=-.04+.125*t; g=.0135+.003*math.sin(t*math.pi*3+.4)+.003*(t>.9); vs+=[(math.cos(a/m*math.tau)*g*.72,y,math.sin(a/m*math.tau)*g*1.12) for a in range(m)]
    for i in range(n):
        for a in range(m): b=(a+1)%m; fs.append((i*m+a,i*m+b,(i+1)*m+b,(i+1)*m+a))
    r.append(nes('sap',vs,fs,sa,5,True))
    for y,h,g in((-.044,.012,1.55),(.088,.014,1.2)):
        bpy.ops.mesh.primitive_cylinder_add(vertices=20,radius=.0155*g,depth=h,location=(0,y,0),rotation=(math.pi/2,0,0)); o=bpy.context.object; o.scale=(.62,1.2,1); o.data.materials.append(pi); w=o.modifiers.new('b','BEVEL'); w.width=.003; w.segments=2; r.append(o)
    for y in(.0,.045):
        for s in(-1,1): bpy.ops.mesh.primitive_uv_sphere_add(segments=8,ring_count=6,radius=.0035,location=(s*.0105,y,0)); o=bpy.context.object; o.data.materials.append(pi); r.append(o)
    return birlesik(r,'Bicak')
E.sifir(); o=bicak(); yaz(o,'bicak.fbx'); E.cek('ortak_weapon_bicak',[o],(0,0,0),(1,-.05,.12),yat=-45+180)
# ---- tezgâh: önü -Y yönünde, 2.6 x 1.1 m ----
E.sifir(); ah=bpy.data.materials.new('ahsap'); b1=bpy.data.materials.new('bez1'); b2=bpy.data.materials.new('bez2'); r=[]
for x in(-1.25,1.25): r+=[kutu('d',(x,-.62,1.12),(.11,.11,2.24),ah),kutu('d',(x,.55,1.3),(.11,.11,2.6),ah),kutu('k',(x,-.03,.8),(.07,1.15,.08),ah),kutu('k',(x,-.03,2.28),(.07,1.35,.07),ah)]
for z,y in((2.2,-.62),(2.55,.55),(.78,-.5),(.78,.42)): r.append(kutu('e',(0,y,z),(2.6,.08,.08),ah))
for i in range(5): r.append(kutu('t',(0,-.52+i*.235,.87+.004*(i%2)),(2.72,.225,.05),ah,0,1.1))
for i in range(9): r.append(kutu('on',(-1.13+i*.2825,-.6,.44),(.262,.035,.74),ah,0,1.3))
for i in range(4): r.append(kutu('r',(0,.5,1.25+i*.32),(2.4,.03,.09),ah))
n,m=28,10
def ter(i,j): u=i/n; v=j/m; x=-1.62+3.24*u; y=-1.18+2.0*v; z=2.12+.56*v-.055*math.sin(math.pi*v)-.04*math.sin(math.pi*min(1,max(0,(x+1.25)/2.5))); return (x,y,z)
for k,mt in((0,b1),(1,b2)):
    vs=[];fs=[]
    for i in range(n):
        if (i//4)%2!=k: continue
        for j in range(m): q=len(vs); vs+=[ter(i,j),ter(i+1,j),ter(i+1,j+1),ter(i,j+1)]; fs.append((q,q+1,q+2,q+3))
        # saçak
        (x0,y0,z0),(x1,y1,z1)=ter(i,0),ter(i+1,0); f=lambda i:.2+.09*abs(math.sin((i%4)/4*math.pi)); q=len(vs); vs+=[(x0,y0,z0),(x1,y1,z1),(x1,y1-.02,z1-f(i+1)),(x0,y0-.02,z0-f(i))]; fs.append((q,q+3,q+2,q+1))
    r.append(nes('bez',vs,fs,mt,1.4,True))
yaz(birlesik(r,'Tezgah'),'tezgah.fbx')
