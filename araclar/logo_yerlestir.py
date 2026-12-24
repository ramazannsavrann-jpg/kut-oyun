# logo.png ve simge.png -> oyundaki logo ve Android simgeleri: python3 araclar/logo_yerlestir.py KLASOR
import sys, numpy as np, cv2; D=sys.argv[1]; K='unity/KUT/Assets/KUT/'
import os; os.makedirs(K+'Simge',exist_ok=True)
def isilti(m,s,g):  # korun ışığını saydam zemine yayar
    m=m.astype(np.float32)/255; a=m[...,3:]; e=np.clip(m[...,:3]*a-.32,0,1)*np.array([.25,.62,1.25],np.float32); e*=(m[...,2:3]>m[...,:1]*1.5); b=cv2.GaussianBlur(e,(0,0),s)*g; ga=np.clip(b.max(-1,keepdims=True),0,.85); al=a+ga*(1-a); c=(m[...,:3]*a+np.clip(b,0,1)*(1-a*.6))/np.maximum(al,1e-4); return (np.clip(np.concatenate([c,al],-1),0,1)*255).astype(np.uint8)
def kirp(m,p): y,x=np.where(m[...,3]>60); n=cv2.connectedComponentsWithStats((m[...,3]>60).astype(np.uint8))[2]; b=[q for q in n[1:] if q[4]>3000]; x0=min(q[0] for q in b)-p; y0=min(q[1] for q in b)-p; x1=max(q[0]+q[2] for q in b)+p; y1=max(q[1]+q[3] for q in b)+p; h,w=m.shape[:2]; return m[max(0,y0):min(h,y1),max(0,x0):min(w,x1)]
l=kirp(isilti(cv2.imread(D+'/logo.png',-1),22,1.5),46); h,w=l.shape[:2]; l=cv2.resize(l,(1024,round(h*1024/w)),interpolation=cv2.INTER_AREA); cv2.imwrite(K+'Resources/Simge/logo.png',l); print('logo',l.shape)
s=kirp(isilti(cv2.imread(D+'/simge.png',-1),20,1.5),44); h,w=s.shape[:2]
def zemin(n):
    y,x=np.mgrid[0:n,0:n].astype(np.float32)/n; r=np.hypot(x-.5,y-.5)/.72; t=np.clip(1-r,0,1)[...,None]**1.4; return ((np.array([18,10,20])*(1-t)+np.array([14,40,150])*t)).astype(np.uint8)
def koy(z,m,oran):
    n=z.shape[0]; q=oran*n/max(m.shape[:2]); m=cv2.resize(m,None,fx=q,fy=q,interpolation=cv2.INTER_AREA); hh,ww=m.shape[:2]; o=np.zeros((n,n,4),np.uint8); y0,x0=(n-hh)//2,(n-ww)//2; o[y0:y0+hh,x0:x0+ww]=m; return o
def ust(z,o): a=o[...,3:].astype(np.float32)/255; return (z*(1-a)+o[...,:3]*a).astype(np.uint8)
cv2.imwrite(K+'Simge/on.png',koy(zemin(432),s,.56)); cv2.imwrite(K+'Simge/arka.png',zemin(432)); d=ust(zemin(512),koy(zemin(512),s,.94)); cv2.imwrite(K+'Simge/duz.png',d)
