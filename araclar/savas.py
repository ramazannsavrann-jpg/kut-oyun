# Klan savaşını çok kez kendi kendine oynatır: python3 savas.py alp,kam 12 auto|bos
import sys,os,time; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from oyna import *
N=int(sys.argv[2]) if len(sys.argv)>2 else 10; oto=(sys.argv[3] if len(sys.argv)>3 else 'auto')=='auto'; sv=int(sys.argv[4]) if len(sys.argv)>4 else 12
with sync_playwright() as p:
    b,pg=open_(p)
    for c in sys.argv[1].split(','):
        r=pg.evaluate("""async ([c,N,oto,sv])=>{const o={win:0,t:[],s0:[],s1:[],kd:[],dmg:[],val:[],lead:0,cls:{}};localStorage.removeItem('kut1-kahraman');for(let n=0;n<N;n++){kut.begin('T',c,null);for(let i=0;i<150;i++)kut.logic(1/30);kut.testLevels(sv);kut.tidy();kut.warStart('A','t');const A=kut.WAR.A;kut.G.auto=oto;let sg=0,lead=0;for(let i=0;i<30*270&&!(A.over>100);i++){kut.logic(1/30);const q=Math.sign(A.score[0]-A.score[1]);if(q&&sg&&q!==sg)lead++;if(q)sg=q}
          o.lead+=lead;o.win+=A.win?1:0;o.t.push(240-A.t);o.s0.push(A.score[0]);o.s1.push(A.score[1]);for(const [f,s] of A.stat){const k=f.er?f.cls+f.team:'BEN',q=o.cls[k]??=[0,0,0,0,0];q[0]++;q[1]+=s.k;q[2]+=s.d;q[3]+=s.dmg/A.M;q[4]+=s.heal/A.M}kut.back();if(n%3==0)await 0}kut.G.auto=false;const av=a=>(a.reduce((s,x)=>s+x,0)/a.length).toFixed(0);return `${c}: kazanma ${o.win}/${N}, süre ${av(o.t)} sn, skor ${av(o.s0)}-${av(o.s1)}, önderlik değişimi ${(o.lead/N).toFixed(1)} | `+Object.entries(o.cls).sort().map(([k,q])=>`${k} ${(q[1]/q[0]).toFixed(1)}/${(q[2]/q[0]).toFixed(1)} h${(q[3]/q[0]).toFixed(1)} ş${(q[4]/q[0]).toFixed(1)}`).join('  ')}""",[c,N,oto,sv]); print(r,flush=True)
    b.close()
