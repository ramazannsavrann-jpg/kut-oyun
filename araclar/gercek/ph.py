import json,urllib.request,os,sys
from concurrent.futures import ThreadPoolExecutor as E
def j(u): return json.load(urllib.request.urlopen(urllib.request.Request(u,headers={'User-Agent':'kut'}),timeout=60))
def al(u,p):
    os.makedirs(os.path.dirname(p),exist_ok=True)
    if not os.path.exists(p): open(p,'wb').write(urllib.request.urlopen(urllib.request.Request(u,headers={'User-Agent':'kut'}),timeout=200).read())
def doku(i):
    f=j('https://api.polyhaven.com/files/'+i)
    for k in ('Diffuse','nor_gl','arm'):
        if k in f: al(f[k]['1k']['jpg']['url'],f'ph/{i}/{k}.jpg')
def model(i):
    f=j('https://api.polyhaven.com/files/'+i)['gltf']['1k']['gltf']; al(f['url'],f'ph/{i}/{i}.gltf')
    for k,v in f['include'].items(): al(v['url'],f'ph/{i}/{k}')
T='sparse_grass leafy_grass forrest_ground_01 brown_mud_leaves_01 cobblestone_floor_08 rock_face_03 stony_dirt_path'.split(); M='antique_estoc kite_shield ornate_war_hammer rock_moss_set_01 rock_09 boulder_01 tree_stump_01 shrub_03 fern_02 stone_fire_pit wine_barrel_01 dead_tree_trunk'.split()
with E(6) as e:
    for r in [*map(lambda t:e.submit(doku,t),T),*map(lambda m:e.submit(model,m),M)]:
        try:r.result()
        except Exception as x:print(x)
