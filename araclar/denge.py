# Her sınıfı arka arkaya birkaç diyar oynatır: python3 denge.py alp,kam 5
import sys,os,time; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from oyna import *
with sync_playwright() as p:
    b,pg=open_(p)
    for c in sys.argv[1].split(','):
        t=time.time(); pg.evaluate("c=>{localStorage.removeItem('kut1-kahraman');localStorage.removeItem('kut1-kese');kut.pickClass(c);kut.begin('T',c,null)}",c); print(c,flush=True)
        for w in range(int(sys.argv[2]) if len(sys.argv)>2 else 4):
            print(' ',pg.evaluate("""async c=>{const G=kut.G;G.auto=true;let dead=0,was=0,by={},hits=0,q=-1,qs=[];for(let i=0;i<30*1500;i++){kut.logic(1/30);const P=kut.P;if(G.talk)kut.answer('black');if(P.dead&&!was){dead++;by[G.phase]=(by[G.phase]||0)+1}was=P.dead;if(G.quest!==q){q=G.quest;qs.push(Math.round(G.t)+':'+P.lvl)}if(G.phase==='bitti')break;if(i%1500===0)await 0}
          const P=kut.P,l=Object.entries(G.dmg),T=l.reduce((s,x)=>s+x[1],0);const o=`diyar ${P.world}: ${Math.round(G.t)}sn sv${P.lvl} +${P.plus} kor${P.kor} guc${P.cp} can${P.max} sav${Math.round(P.d.def)} ölüm${dead}${JSON.stringify(by)} pay%${Math.round((G.dmg.T||0)/T*100)} akçe${P.gold} köz${P.koz} iksir${P.pot} tilsim${kut.purse.s.tal} esya[${P.eq.map(x=>x?x.t+'/'+x.r+'+'+x.p:'-').join(' ')}] gorev ${qs.join(' ')} bot ${kut.bots.map(b=>b.lvl).join(',')}`;const h=kut.heroes()[c];kut.back();kut.pickClass(c);kut.begin(h.name,c,h);return o}""",c),flush=True)
        print(round(time.time()-t),'sn'); pg.evaluate("()=>{kut.G.auto=false;kut.back()}")
    b.close()
