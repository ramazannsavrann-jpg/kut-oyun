# Solucan: halkalı gövde, kalkık baş, dişli ağız. python3 solucan.py
import bpy,math,os,numpy as np,cv2
from mathutils import Vector as V
G=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/KUT/Assets/KUT/Gercek/'); bpy.ops.wm.read_factory_settings(use_empty=True)
N,S=46,14; P=[]
for i in range(N+1):
    t=i/N; y=.75-1.35*t; x=.2*math.sin(t*5.2)*(1-t*.55); z=.15+max(0,t-.58)**1.55*2.5; y+=max(0,t-.8)*.35; P.append(V((x,y,z)))
vs=[];uv=[];f=[]
for i,p in enumerate(P):
    t=i/N; d=(P[min(N,i+1)]-P[max(0,i-1)]).normalized(); a=d.cross(V((0,0,1))).normalized(); b=a.cross(d); r=.165*min(1,(t*5)**.6+.12)*(1+.075*abs(math.sin(i*math.pi/2.5)))*(1.12 if t>.86 else 1)
    if i==N: r*=.9
    for k in range(S+1): q=k/S*math.tau; vs.append(p+a*math.cos(q)*r+b*math.sin(q)*r); uv.append((k/S,t*.9))
W=S+1
for i in range(N):
    for k in range(S): a=i*W+k; f.append((a,a+1,a+W+1,a+W))
d=(P[-1]-P[-2]).normalized(); a=d.cross(V((0,0,1))).normalized(); b=a.cross(d); n0=len(vs)
for k in range(W): q=k/S*math.tau; vs.append(P[-1]+a*math.cos(q)*.085+b*math.sin(q)*.085-d*.07); uv.append((k/S,.97))
c=len(vs); vs.append(P[-1]-d*.16); uv.append((.5,.995))
for k in range(S): f.append((N*W+k,N*W+k+1,n0+k+1,n0+k)); f.append((n0+k,n0+k+1,c))
mi=[0]*len(f)
for k in range(9):
    q=k/9*math.tau; o=P[-1]+a*math.cos(q)*.125+b*math.sin(q)*.125; u=(a*math.cos(q)+b*math.sin(q)); w=(-a*math.sin(q)+b*math.cos(q))*.022; m=len(vs); vs+=[o+w,o-w,o-u*.05+d*.085,o+u*.03]; uv+=[(0,0)]*4; f+=[(m,m+1,m+2),(m+1,m+3,m+2),(m+3,m,m+2)]; mi+=[1]*3
m=bpy.data.meshes.new('solucan'); m.from_pydata([tuple(v) for v in vs],[],f); l=m.uv_layers.new()
for z in m.loops: l.data[z.index].uv=uv[z.vertex_index]
m.materials.append(bpy.data.materials.new('govde')); m.materials.append(bpy.data.materials.new('dis'))
for p,k in zip(m.polygons,mi): p.material_index=k; p.use_smooth=k==0
o=bpy.data.objects.new('solucan',m); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.objects.active=o; o.select_set(True); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT')
bpy.ops.export_scene.fbx(filepath=G+'Cevre/solucan.fbx',use_selection=True,object_types={'MESH'},bake_anim=False,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP',mesh_smooth_type='FACE')
B=512; y,x=np.mgrid[0:B,0:B]/B; rs=np.random.RandomState(2); g=lambda n:cv2.resize(rs.rand(n,n).astype(np.float32),(B,B),interpolation=cv2.INTER_CUBIC); T=1-y; h=np.abs(np.sin(T/.9*N*math.pi/2.5+g(9)*.5)); n=g(14)*.5+g(60)*.3+g(200)*.2; sirt=np.clip(np.sin(x*2*math.pi)*.5+.5,0,1)
r=np.stack([.60-.2*sirt+.05*h,.33-.13*sirt+.05*h,.27-.1*sirt+.04*h],-1)*(.8+.2*h[...,None]**.5)*(.72+.56*n[...,None]); ag=np.clip((T-.92)/.05,0,1)[...,None]; r=r*(1-ag)+np.array([.32,.03,.03])*ag; cv2.imwrite(G+'Doku/solucan_r.png',(np.clip(r,0,1)*255).astype(np.uint8)[...,::-1])
hh=(h*.8+n*.35).astype(np.float32); gx=cv2.Sobel(hh,cv2.CV_32F,1,0)*1.6; gy=cv2.Sobel(hh,cv2.CV_32F,0,1)*1.6; nn=np.stack([-gx,gy,np.ones_like(gx)],-1); nn/=np.linalg.norm(nn,axis=-1,keepdims=True); cv2.imwrite(G+'Doku/solucan_n.png',((nn*.5+.5)*255).astype(np.uint8)[...,::-1])
