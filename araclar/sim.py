# Dört sınıfla oyunu baştan sona kendi kendine oynatır (denge sınaması)
import sys,os,time; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from oyna import *
# her sınıfla baştan sona otomatik oyun, yalnız mantık (çizimsiz)
with sync_playwright() as p:
    b,pg=open_(p)
    for c in (sys.argv[1].split(',') if len(sys.argv)>1 else ['alp','kam','avci','ocakli']):
        t=time.time()
        r=pg.evaluate("""async c=>{const G=kut.G;kut.pickClass(c);kut.begin('Savran',c,null);G.auto=true;let out=[],pq=-1,dead=0,was=0,ph='',n=0;
          for(let i=0;i<30*1100;i++){kut.logic(1/30);const P=kut.P;if(G.talk){n++;kut.answer('from the Black Sea')}
            if(G.quest!==pq){pq=G.quest;out.push(`g${pq}@${Math.round(G.t)}s sv${P.lvl} +${P.plus} k${P.kor}`)} if(P.dead&&!was)dead++;was=P.dead; if(G.phase!==ph){ph=G.phase;out.push(`[${ph}@${Math.round(G.t)}s sv${P.lvl} +${P.plus} kor${P.kor} akçe${P.gold} köz${P.koz}]`)} if(ph==='bitti')break; if(i%3000===0)await 0}
          const l=Object.entries(G.dmg).sort((a,b)=>b[1]-a[1]);const T=l.reduce((s,x)=>s+x[1],0);
          return [c,out.join(' '),'ölüm '+dead,'soru '+n,'sezon puanı '+G.sp,'pay '+l.slice(0,3).map(x=>x[0]+' %'+Math.round(x[1]/T*100)).join(', '),'bot '+kut.bots.map(b=>b.lvl+'/+'+b.plus).join(' ')]}""",c)
        print('\n'.join(map(str,r)),'\n',round(time.time()-t,1),'sn')
        pg.evaluate("()=>{kut.G.auto=false;kut.back()}")
    b.close()
