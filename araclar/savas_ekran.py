# Savaş ekranlarının görüntüsünü alır: python3 savas_ekran.py 412 860 kam
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from yardim import *
import cv2,numpy as np
W,H,c=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]
with sync_playwright() as p:
    b,pg=open_(p,W,H); basla(pg,c); pg.evaluate("()=>{kut.testLevels(12);kut.tidy()}"); pg.click('#sav'); kare(pg,'w0'); pg.click('#svs'); kare(pg,'w1','',30); 
    pg.evaluate("()=>{kut.G.auto=true;for(let i=0;i<30*16;i++)kut.logic(1/30)}"); kare(pg,'w2','',20); pg.evaluate("()=>{kut.WAR.mark(kut.nearFoe());for(let i=0;i<60;i++)kut.logic(1/30)}"); kare(pg,'w3','',20)
    print(pg.evaluate("()=>{const A=kut.WAR.A;return [A.score,A.t,A.n,kut.P.hp,kut.P.max,A.army.map(f=>[f.name,Math.round(f.x),Math.round(f.z),Math.round(f.hp),f.dead].join(' '))]}"))
    pg.evaluate("()=>{for(let i=0;i<30*260&&kut.WAR.A&&kut.WAR.A.over<100;i++)kut.logic(1/30)}"); kare(pg,'w4','',5); print(pg.evaluate("()=>[kut.WAR.A?.score,kut.WAR.A?.t]")); pg.click('#s0'); kare(pg,'w5','',10); print(pg.evaluate("()=>[kut.G.phase,kut.P.glory,kut.P.won,kut.P.lost,kut.mobs.length,kut.bots.length]"))
    im=[cv2.imread(f'{CIK}/w{i}.png') for i in range(6)]; cv2.imwrite(CIK+'/W1.jpg',np.hstack(im[:3])); cv2.imwrite(CIK+'/W2.jpg',np.hstack(im[3:])); b.close()
