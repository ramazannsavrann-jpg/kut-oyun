"""Kor Taş arayüz parçaları: Resources/Kor/*.png. Chrome ile 3 kat çözünürlükte çizilir, oyunda 9 parçaya bölünür (Kod/KorTas.cs).
tas.png: araclar/kor_tas_doku.png, Poly Haven rock_face_03 (CC0), kenarları birleşen gri doku."""
import os,sys
from playwright.sync_api import sync_playwright
B=os.path.dirname(os.path.abspath(__file__)); C=os.path.join(B,'../unity/KUT/Assets/KUT/Resources/Kor/')
TAS='file://'+os.path.join(B,'kor_tas_doku.png'); K=512/3
# ad: (en, boy, dolgu, css, tas)
KOYU='background:linear-gradient(#5a4b4e,#3a2f34 55%,#2a2126);box-shadow:inset 0 1.5px 0 #ffffff33,inset 0 -2px 3px #0009,0 2px 4px #0008;border:1px solid #140d10'
def dug(a,b,c,k,p,h): return f'border-radius:11px;background:linear-gradient({a},{b} 50%,{c});border:1px solid {k};box-shadow:inset 0 1.5px 0 {p},inset 0 -3px 6px #0005,0 0 9px {h},0 2px 4px #0009'
def pano(r,g,s): return f'border-radius:{r}px;background:#2b2226;border:1.5px solid #0d080a;box-shadow:inset 0 2px 1px #ffffff2b,inset 0 -3px 5px #000a,inset 0 0 0 3px #5548491f,0 0 0 1.4px #c4602ccc,0 0 {g}px #ff6a1a66,0 3px {s}px #000a'
def yuv(a,b,c,k): return f'border-radius:50%;background:radial-gradient(circle at 40% 28%,{a},{b} 70%,{c});box-shadow:inset 0 2px 1px #ffffff55,inset 0 -5px 8px #0008,0 0 0 2px #1a1114,0 0 0 3.2px {k},0 3px 6px #000a'
P={
'pano':(K+52,K+52,16,pano(18,13,12),1),'panoO':(K+64,K+64,10,pano(27,7,7),1),'panoK':(K+32,K+32,8,pano(13,5,5),1),
'kart':(44,44,2,'border-radius:12px;background:linear-gradient(#120c0f,#1b1317);border:1px solid #453639;box-shadow:inset 0 2px 5px #000a',0),
'd_koyu':(40,44,10,'border-radius:11px;'+KOYU,0),'d_sonuk':(40,44,10,'border-radius:11px;background:#1d1519;border:1px solid #3a2e33',0),
'd_on':(40,44,10,dug('#ffc05a','#f07a1c','#b83c0c','#ffd98a','#fff3c0aa','#ff7a1caa'),0),'d_ana':(40,44,10,dug('#ff8a3a','#d9421a','#96200c','#ffb068','#ffe0a8aa','#ff5a1488'),0),
'd_yesil':(40,44,10,dug('#48a884','#1f7a5a','#0f4635','#7fd8b4','#d0ffe8aa','#1f9c7244'),0),'d_bakir':(40,44,10,dug('#b87440','#874a20','#532a10','#d8a070','#ffe0c0aa','#c0703033'),0),
'y_koyu':(64,64,8,yuv('#64555a','#3a2f34','#1f171b','#e07a36aa'),0),'y_ana':(64,64,8,yuv('#ff9a48','#dc461c','#8e1e0a','#ffb068'),0),'y_kizil':(64,64,8,yuv('#ee6652','#a82a22','#5e1110','#e07a36aa'),0),'y_yesil':(64,64,8,yuv('#5cc8b0','#1f8a7a','#0c4a42','#8ff0dc'),0),
'y_cember':(96,96,8,'border-radius:50%;border:2px solid #1a1114;box-shadow:0 0 0 1.4px #ff8a3a,0 0 6px #ff6a1a88,inset 0 0 7px #000a',0),
'goz_z':(40,40,1,'border-radius:9px;background:linear-gradient(#150e12,#241a1f);box-shadow:inset 0 2px 5px #000c',0),
'goz_i':(60,60,0,'border-radius:12px;background:radial-gradient(120% 90% at 50% 108%,#fff,#fff0 68%)',0),
'goz_c':(40,40,1,'border-radius:9px;border:1.6px solid #fff',0),'goz_s':(40,40,5,'border-radius:9px;border:2.6px solid #fff;box-shadow:0 0 5px #ffffffcc',0),
'maske':(40,40,0,'border-radius:11px;background:#fff',0),'hap':(30,22,1,'border-radius:11px;background:#150e12e8;box-shadow:0 0 0 .8px #5a474d',0),
'bar_z':(30,18,2,'border-radius:9px;background:#0c070a;box-shadow:inset 0 1px 3px #000,0 0 0 1px #8a5030',0),
'bar_d':(30,16,0,'border-radius:8px;background:linear-gradient(#fff,#d8d8d8 30%,#b0b0b0 55%,#787878)',0),
'akce':(16,16,1,'border-radius:50%;background:radial-gradient(circle at 35% 30%,#ffffff,#b9c2cc 55%,#5d6672)',0),'koz':(16,16,1,'border-radius:50%;background:radial-gradient(circle at 40% 60%,#fff0a0,#ff7a1c 50%,#a32408)',0)}
G='<defs><linearGradient id="g" x2="0" y2="1"><stop stop-color="#fff0a8"/><stop offset=".5" stop-color="#f0ac2c"/><stop offset="1" stop-color="#9a5a10"/></linearGradient><linearGradient id="t" x2="0" y2="1"><stop stop-color="#9ff5e2"/><stop offset=".5" stop-color="#27a08e"/><stop offset="1" stop-color="#0c4a46"/></linearGradient><linearGradient id="d" x2="0" y2="1"><stop stop-color="#c07a44"/><stop offset="1" stop-color="#5a2f16"/></linearGradient></defs>'
# renkli simgeler, 64 birimlik karede
R={'altin':'<circle cx="32" cy="32" r="27" fill="url(#g)" stroke="#6a3a08" stroke-width="3"/><circle cx="32" cy="32" r="20" fill="none" stroke="#a8660f" stroke-width="2.5"/><path d="M32 17l4.6 10.4L47 32l-10.4 4.6L32 47l-4.6-10.4L17 32l10.4-4.6z" fill="#fff3c0" stroke="#a8660f" stroke-width="1.5"/>',
'tilsim':'<path d="M18 16Q32-4 46 16" fill="none" stroke="#c98a3a" stroke-width="3.5"/><path d="M32 11L52 19V34Q51 51 32 60Q13 51 12 34V19Z" fill="url(#g)" stroke="#5a2f08" stroke-width="2.5"/><path d="M32 18L45 23.500V34Q44 46 32 52.500Q20 46 19 34V23.500Z" fill="url(#t)" stroke="#0b3a37" stroke-width="2"/><path d="M32 25C39 33 38 36 38 38A6 6 0 0 1 26 38C26 35 29 33 32 25Z" fill="#fff3c0"/>',
'tac':'<path d="M8 20L20 32L32 11L44 32L56 20L51 50H13Z" fill="url(#g)" stroke="#6a3a08" stroke-width="3" stroke-linejoin="round"/><path d="M14 44H50" stroke="#a8660f" stroke-width="3"/><circle cx="32" cy="35" r="4.500" fill="#e2402c" stroke="#6a1208" stroke-width="1.500"/><circle cx="8" cy="18" r="4" fill="#ffe08a" stroke="#6a3a08" stroke-width="2"/><circle cx="56" cy="18" r="4" fill="#ffe08a" stroke="#6a3a08" stroke-width="2"/><circle cx="32" cy="9" r="4.500" fill="#ffe08a" stroke="#6a3a08" stroke-width="2"/>',
'kese':'<path d="M24 21Q8 32 9 46Q10 59 32 59Q54 59 55 46Q56 32 40 21Z" fill="url(#d)" stroke="#2e1406" stroke-width="3"/><path d="M21 7Q26 11 32 7Q38 11 43 7L40 20H24Z" fill="url(#d)" stroke="#2e1406" stroke-width="3" stroke-linejoin="round"/><path d="M22 21H42" stroke="#ffcf6a" stroke-width="4.500" stroke-linecap="round"/><circle cx="32" cy="41" r="10.500" fill="url(#g)" stroke="#6a3a08" stroke-width="2.500"/>'}
S={'x':'M7 7L25 25M25 7L7 25','menu':'M6 9H26M6 16H26M6 23H26'}
if __name__=='__main__':
    with sync_playwright() as p:
        b=p.chromium.launch(executable_path=os.environ.get('CHROME','/usr/bin/google-chrome'),args=['--no-sandbox','--allow-file-access-from-files']); s=b.new_page(viewport=dict(width=400,height=400),device_scale_factor=3)
        g=lambda q:'%.4fpx'%q
        open('/tmp/kor.html','w').write('')
        for ad,(w,h,d,css,tas) in P.items():
            ic=''
            if tas: o=(w-K)/2; ic=f'<div style="position:absolute;inset:0;border-radius:inherit;background:url({TAS}) {g(o-1.5)} {g(o-1.5)}/{g(K)} {g(K)};mix-blend-mode:overlay;opacity:.7"></div>'
            open('/tmp/kor.html','w').write(f'<body style="margin:0;background:transparent"><div style="position:absolute;left:{d}px;top:{d}px;width:{g(w)};height:{g(h)};box-sizing:border-box;isolation:isolate;{css}">{ic}</div>'); s.goto('file:///tmp/kor.html'); s.wait_for_timeout(60)
            s.screenshot(path=C+ad+'.png',omit_background=True,clip=dict(x=0,y=0,width=w+2*d,height=h+2*d))
        for ad,y in S.items():
            open('/tmp/kor.html','w').write(f'<body style="margin:0;background:transparent"><svg width="32" height="32" style="display:block"><path d="{y}" stroke="#fff" stroke-width="3.4" stroke-linecap="round"/></svg>'); s.goto('file:///tmp/kor.html'); s.screenshot(path=C+ad+'.png',omit_background=True,clip=dict(x=0,y=0,width=32,height=32))
        for ad,y in R.items():
            open('/tmp/kor.html','w').write(f'<body style="margin:0;background:transparent"><svg width="64" height="64" style="display:block">{G}{y}</svg>'); s.goto('file:///tmp/kor.html'); s.screenshot(path=C+ad+'.png',omit_background=True,clip=dict(x=0,y=0,width=64,height=64))
        b.close()
