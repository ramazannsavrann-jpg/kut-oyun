# Oba ve savaşın çizim yükünü ölçer: python3 cizim_yuku.py
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from yardim import *
with sync_playwright() as p:
    b,pg=open_(p); basla(pg,'alp')
    print(pg.evaluate("""()=>{const gl=kut.rd.getContext(),px=new Uint8Array(4),o=[];kut.quality(2);const olc=ad=>{let L=0,D=0,n=0,c=0,t=0;for(let i=0;i<24;i++){let a=performance.now();kut.logic(.03);const l=performance.now()-a;a=performance.now();kut.draw(.03);gl.readPixels(0,0,1,1,gl.RGBA,gl.UNSIGNED_BYTE,px);if(i>5){L+=l;D+=performance.now()-a;n++;c+=kut.rd.info.render.calls;t+=kut.rd.info.render.triangles}}o.push([ad,'mantik',(L/n).toFixed(2),'cizim',Math.round(D/n),'cagri',Math.round(c/n),'ucgen',Math.round(t/n/1000)+'b'].join(' '))};for(let i=0;i<30;i++)kut.logic(.03);olc('oba');const t0=performance.now();kut.warStart('A','t');kut.draw(.03);o.push('savas acilisi '+Math.round(performance.now()-t0)+' ms');kut.G.auto=true;for(let i=0;i<30*14;i++){kut.logic(1/30);if(i%6==0)kut.draw(.03)}olc('savas');return o}"""))
    b.close()
