# Oyuncu gelince bir botun ayrılmasını oyunun içinde sınar: python3 yerler.py
from yardim import *
def ok(ad,v): print(('TAMAM ' if v else 'HATA  ')+ad)
with sync_playwright() as p:
    b,pg=open_(p,390,844); basla(pg,'kam'); pg.wait_for_function("kut.G.phase!=='bekle'"); pg.evaluate("()=>{kut.story(9);for(let i=0;i<200;i++)kut.logic(.033)}")
    c=lambda:pg.evaluate("()=>{const c=kut.census();return [c.all,c.people,c.bots,kut.bots.length,new Set(kut.bots.map(b=>b.name.toLowerCase()).concat(kut.P.name.toLowerCase())).size,kut.bots.filter(b=>b.id).length]}")
    ok('oba 13 yer: 1 oyuncu 12 bot '+str(c()), c()==[13,1,12,12,13,0])
    pg.evaluate("()=>{for(let k=0;k<3;k++){kut.guestIn();for(let i=0;i<60;i++)kut.logic(.033)}}"); ok('üç oyuncu geldi '+str(c()), c()==[13,4,9,12,13,3]); kare(pg,'y1')
    pg.click('#menu'); ok('menüde sayı yazıyor '+pg.inner_text('#mn p:nth-of-type(2)'), '13' in pg.inner_text('#mn')); pg.screenshot(path=CIK+'/y2.png'); pg.click('#mc'); pg.click('#m4'); ok('tuşla biri çıktı '+str(c()), c()==[13,3,10,12,13,2])
    pg.evaluate("()=>{for(let i=0;i<20;i++)kut.guestIn()}"); ok('dolunca fazlası girmez '+str(c()), c()==[13,13,0,12,13,12]); pg.evaluate("()=>{for(let i=0;i<30;i++)kut.guestOut();for(let i=0;i<10;i++)kut.guestIn();for(let i=0;i<8;i++)kut.guestOut()}"); ok('hepsi çıkınca botlar döndü '+str(c()), c()==[13,3,10,12,13,2])
    pg.evaluate("()=>{kut.testLevels(12);kut.tidy();kut.warStart('Deneme','t');kut.G.auto=true;for(let i=0;i<30*20;i++)kut.logic(1/30)}")
    w=lambda:pg.evaluate("()=>{const c=kut.census(),A=kut.WAR.A;return [c.all,c.people,c.bots,A.army.length,A.army.filter(f=>f.team).length,kut.mobs.filter(m=>m.er).length,new Set(A.army.map(f=>f.name.toLowerCase())).size,A.army.filter(f=>f.id).length]}")
    ok('savaş 16 yer '+str(w()), w()==[16,1,15,15,8,8,15,0])
    r=pg.evaluate("()=>{const o=[];for(let k=0;k<5;k++){const r=kut.guestIn(),f=kut.WAR.A.army.find(q=>q.seat===r.seat);o.push([r.seat.team,Math.abs(f.x)>20]);for(let i=0;i<90;i++)kut.logic(1/30)}return o}"); ok('gelenler dengeli dağıldı ve üssünden başladı '+str(r), [q[0] for q in r[:2]]!=[0,0] and all(q[1] for q in r)); ok('savaşta 6 oyuncu '+str(w()), w()==[16,6,10,15,8,8,15,5]); kare(pg,'y3')
    pg.evaluate("()=>{for(let k=0;k<3;k++){kut.guestOut();for(let i=0;i<60;i++)kut.logic(1/30)}}"); ok('üçü çıktı '+str(w()), w()==[16,3,13,15,8,8,15,2])
    pg.evaluate("()=>{for(let i=0;i<30*300&&kut.WAR.A.over<100;i++)kut.logic(1/30)}"); ok('savaş sonuna geldi', pg.evaluate("()=>kut.WAR.A.over>100")); pg.click('#s0'); ok('obaya dönünce oyuncular yerinde '+str(c()), c()==[13,3,10,12,13,2])
    n=pg.evaluate("()=>[kut.P.won+kut.P.lost,kut.P.glory]"); pg.evaluate("()=>{for(let i=0;i<90;i++)kut.logic(.033);kut.warStart('Deneme','t');for(let i=0;i<300;i++)kut.logic(.033)}"); pg.click('#menu'); pg.screenshot(path=CIK+'/y4.png'); pg.click('#m2'); r=pg.evaluate("()=>[kut.WAR.A,kut.G.phase,kut.G.cam.d,[kut.P.won+kut.P.lost,kut.P.glory]]"); ok('savaştan çıkıldı, ödül yok '+str(r), r==[None,'oyun',7.6,n]); b.close()
