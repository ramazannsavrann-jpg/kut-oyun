# Kuşam, puan, mağaza, uzmanlık ve otomatik av sınaması
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from oyna import *
def ok(ad,v): print(('TAMAM ' if v else 'HATA  ')+ad)
with sync_playwright() as p:
    b,pg=open_(p,360,700)
    # eski kayıt
    pg.evaluate("()=>localStorage.setItem('kut1-kahraman',JSON.stringify({alp:{name:'Eski',cls:'alp',lvl:12,xp:5,gold:300,koz:9,plus:6,kor:2,best:6,hist:[4],world:2,uy:20,quest:5,q:0}}))"); pg.reload(); pg.wait_for_function("window.kut&&!document.getElementById('basla').disabled")
    pg.click('#basla'); r=pg.evaluate("()=>{for(let i=0;i<40;i++)kut.logic(.033);const P=kut.P;return [P.name,P.lvl,P.plus,P.eq[0].p,P.kor,P.max>0,P.bag.length]}"); ok('eski kayıt taşındı '+str(r), r[:4]==['Eski',12,6,6] and r[5])
    # mermi: puan ver, eşya giy, kaydet, yeniden aç
    pg.click('#cnt'); pg.click('[data-t=stats]'); pg.click('[data-p=m]'); pg.click('[data-p=v]'); pg.click('[data-t=skills]'); pg.click('[data-k=p1]')
    pg.evaluate("()=>{kut.got({i:1,s:1,t:1,r:2,p:3,x:[['hp',20]]});kut.got({i:2,s:7,t:5,r:3,p:0,x:[]});kut.save()}"); pg.click('[data-t=gear]'); pg.click('[data-s=b0]'); pg.click('[data-a=on]'); r=pg.evaluate("()=>[kut.P.eq[1]?.p,kut.P.bag.length]"); ok('miğfer giyildi '+str(r), r==[3,1])
    pg.click('[data-s=b0]'); ok('seviyesi yetmeyen eşya giyilmez', pg.evaluate("()=>document.querySelector('[data-a=on]').disabled"))
    pg.click('[data-a=put]') if pg.query_selector('[data-a=put]') else None; r=pg.evaluate("()=>[kut.purse.s.store.length,kut.P.bag.length]"); ok('depoya kondu '+str(r), r==[1,0]); pg.click('#kk')
    pg.reload(); pg.wait_for_function("window.kut&&!document.getElementById('basla').disabled"); pg.click('#basla'); r=pg.evaluate("()=>{const P=kut.P;return [P.st,P.sk,P.eq[1]?.p,kut.purse.s.store.length,P.plus]}"); ok('yeniden açınca duruyor '+str(r), r[0]=={'m':1,'v':1} and r[1]=={'p1':1} and r[2]==3 and r[3]==1 and r[4]==6)
    # sıfırlama
    pg.evaluate("()=>{for(let i=0;i<20;i++)kut.logic(.033);kut.testLevels(10)}"); pg.click('#cnt'); pg.click('[data-t=skills]'); pg.click('[data-y=blade]'); ok('yol seçildi, üçüncü tuş göründü', pg.evaluate("()=>kut.P.path==='blade'&&!document.getElementById('s3').hidden")); pg.click('[data-a=reset]'); pg.click('[data-a=reset]'); r=pg.evaluate("()=>[kut.P.path,kut.P.st,kut.purse.s.respec,document.getElementById('s3').hidden]"); ok('ücretsiz sıfırlama '+str(r), r==[None,{},1,True]); pg.click('[data-a=reset]'); pg.click('[data-a=reset]'); ok('altınsız ikinci sıfırlama olmaz', pg.evaluate("()=>kut.purse.s.respec===1")); pg.click('#kk')
    # mağaza
    pg.click('#duk'); pg.click('#dukkan [data-t=use]'); pg.click('[data-b=fund]'); pg.click('#oy'); r=pg.evaluate("()=>[kut.purse.s.gold,kut.purse.s.fundN,kut.P.lvl]"); ok('seviye fonu ödedi '+str(r), r==[1400,4,22]); 
    for i in range(6):
        e=pg.query_selector('[data-e=tal]:not([disabled])'); e.click() if e else None
    r=pg.evaluate("()=>[kut.purse.s.tal,kut.purse.s.gold,kut.purse.weekLeft()]"); ok('haftada en çok 5 tılsım '+str(r), r==[6,1100,0]); pg.fill('#yadi','Yeni Ad'); pg.click('#yad button'); r=pg.evaluate("()=>[kut.P.name,kut.purse.s.gold]"); ok('ad değişti '+str(r), r==['Yeni Ad',980]); pg.click('#dk')
    # bütün uzmanlık yetenekleri ve otomatik av
    r=pg.evaluate("""()=>{const o={};for(const [c,l] of Object.entries({alp:['guard','blade'],kam:['beast','storm'],avci:['falcon','sniper'],ocakli:['lava','rune']}))for(const q of l){kut.begin('T',c,null);for(let i=0;i<150;i++)kut.logic(.033);kut.testLevels(21);kut.P.path=q;kut.refresh();kut.P.x=0;kut.P.z=-26;for(let i=0;i<30;i++)kut.logic(.033);const h=()=>kut.mobs.reduce((s,m)=>s+(m.dead?0:m.hp),0);const top=[];let d0=0;const ms=[...kut.mobs],a=ms.map(m=>m.hp);kut.skill(3);for(let i=0;i<120;i++){kut.logic(.033);if(i%30==0)kut.draw(.03)}o[q]=[Math.round(ms.reduce((s,m,i)=>s+Math.max(0,a[i]-Math.max(0,m.hp)),0)),kut.P.cd.s3>0]}return o}"""); print('   uzmanlık hasarı',r); ok('sekiz yetenek de çalıştı', all(v[1] for v in r.values()))
    r=pg.evaluate("()=>{kut.begin('T','avci',null);for(let i=0;i<150;i++)kut.logic(.033);kut.setHunt(true);const x=kut.P.xp+kut.P.lvl*1000;for(let i=0;i<30*60;i++){if(kut.G.talk)kut.answer('black');kut.logic(1/30)}return [kut.G.hunt,kut.P.lvl,Math.round(kut.purse.s.hunt.s),kut.G.quest]}"); ok('otomatik av bir dakika çalıştı '+str(r), r[0] and r[1]>1 and 50<=r[2]<=62)
    pg.evaluate("()=>{kut.G.joy=[0,1];kut.logic(.03);kut.G.joy=[0,0]}"); ok('yürüyünce av durur', not pg.evaluate("()=>kut.G.hunt"))
    b.close()
