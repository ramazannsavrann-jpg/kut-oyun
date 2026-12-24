# Altı kademe rengi: python3 esya_renk.py GIRDI CIKTI
import sys,glob,os,numpy as np
from PIL import Image
K=[(None,.0,.92),(((30,14,8),(150,84,38),(255,206,140)),.62,1.12),(((10,18,34),(70,112,165),(214,236,255)),.6,1.08),(((44,22,4),(206,146,40),(255,244,178)),.66,1.12),(((8,6,9),(66,56,64),(232,150,120)),.7,.95),(((14,40,66),(110,190,226),(246,255,255)),.62,1.15)]
os.makedirs(sys.argv[2],exist_ok=True)
for f in sorted(glob.glob(sys.argv[1]+'/*.png')):
    a=np.asarray(Image.open(f).convert('RGBA')).astype(np.float32); al=a[...,3]; c=a[...,:3]; m=al>40; L=c@np.array([.3,.59,.11],np.float32); hi=np.percentile(L[m],98); 
    # koyu parçalar da çantada görünsün
    g=np.clip(L/max(hi,60),0,1); mm=g[m].mean(); y=np.log(.42)/np.log(max(mm,.05)) if mm<.42 else 1; g=g**max(y,.5); k=(g*255/np.maximum(L,3))[...,None]; c=np.clip(c*np.minimum(k,5),0,255)
    doy=(c.max(2)-c.min(2))/np.maximum(c.max(2),1); L=c@np.array([.3,.59,.11],np.float32)
    for t,(r,w,p) in enumerate(K):
        if r is None: o=c*(1-.35)+L[...,None]*np.array([1.03,.96,.86])*.35
        else:
            r=np.array(r,np.float32); q=np.clip(L/255,0,1)[...,None]; rr=np.where(q<.5,r[0]+(r[1]-r[0])*q*2,r[1]+(r[2]-r[1])*(q*2-1)); ww=(w*(1-.45*np.clip((doy-.55)/.35,0,1)))[...,None]; o=c*(1-ww)+rr*ww
        o=np.clip(o*p,0,255); Image.fromarray(np.dstack([o,al]).astype(np.uint8)).resize((128,128),Image.LANCZOS).save(f"{sys.argv[2]}/{os.path.basename(f)[:-4]}_{t}.png")
