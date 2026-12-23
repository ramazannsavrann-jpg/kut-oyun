# Simgeleri ve iki dildeki yazıları web denemesinden Unity'ye yazar: python3 ikon.py
import base64
from oyna import *
A=root+'/unity/KUT/Assets/KUT/Resources/'; os.makedirs(A+'Simge',exist_ok=True)
JS="""async()=>{const {IC}=await import('./panel.js'),src=await (await fetch('./lang.js')).text(),o={};
 const m=await import('data:text/javascript;charset=utf-8,'+encodeURIComponent(src.replace('const L = {','export const L = {')));
 const ciz=async(s,w,h)=>{const i=new Image();i.src='data:image/svg+xml,'+encodeURIComponent(s);await i.decode();const c=document.createElement('canvas');c.width=w;c.height=h;c.getContext('2d').drawImage(i,0,0,w,h);return c.toDataURL('image/png').split(',')[1]};
 for(const k in IC)o[k]=await ciz(`<svg xmlns='http://www.w3.org/2000/svg' width='128' height='128' viewBox='-1 -1 26 26' fill='none' stroke='#fff' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'><path d='${IC[k]}'/></svg>`,128,128);
 o.kilim=await ciz("<svg xmlns='http://www.w3.org/2000/svg' width='168' height='48' viewBox='0 0 42 12'><path fill='#b3372b' d='M0 0h42v12H0z'/><path fill='#1f8a86' d='M0 12 10.5 2 21 12z'/><path fill='#e0a63c' d='M31.5 1l5 5-5 5-5-5z'/></svg>",168,48);
 o.ok=await ciz("<svg xmlns='http://www.w3.org/2000/svg' width='128' height='128' viewBox='-14 -10 28 28'><path fill='#e0a63c' stroke='#2a1a24' stroke-width='2.6' stroke-linejoin='round' d='M0 13 11-6 0-1-11-6z'/></svg>",128,128);
 const f=v=>Array.isArray(v)?v.join('|'):typeof v==='string'?v:null,t=[];for(const k in m.L.en){const a=f(m.L.en[k]),b=f(m.L.tr[k]);if(a!==null)t.push(k+'\\t'+a+'\\t'+(b??a))}return [o,t.join('\\n')]}"""
with sync_playwright() as p:
    b,pg=open_(p); o,t=pg.evaluate(JS); b.close()
for k,v in o.items(): open(f'{A}Simge/{k}.png','wb').write(base64.b64decode(v))
open(A+'yazilar.txt','w').write(t); print(list(o),len(t.split('\n')))
