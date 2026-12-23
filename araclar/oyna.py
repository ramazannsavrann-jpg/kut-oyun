# Web denemesini tarayıcıda açar. Kurulum: araclar klasöründe `npm install three@0.180.0` ve `pip install playwright`
import sys,time,json,os
from playwright.sync_api import sync_playwright
buras=os.path.dirname(os.path.abspath(__file__)); root=os.path.dirname(buras)
def route(r):
    u=r.request.url
    if 'three@' in u: return r.fulfill(path=f'{buras}/node_modules/three/build/'+u.split('/')[-1],content_type='text/javascript')
    if u.startswith('http://kut.local/'):
        p=u.split('kut.local/')[1].split('#')[0] or 'index.html'
        return r.fulfill(path=f"{os.environ.get('KOK') or root+'/web-deneme'}/{p}",content_type='text/html' if p.endswith('html') else 'text/javascript')
    return r.abort()
def open_(p,w=412,h=860):
    b=p.chromium.launch(executable_path=os.environ.get('CHROME') or None,args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist'])
    c=b.new_context(viewport={'width':w,'height':h},has_touch=True); pg=c.new_page(); pg.set_default_timeout(120000)
    pg.on('console',lambda m:print('LOG',m.text[:500]) if m.type in('error','warning') and 'GPU stall' not in m.text and 'ERR_FAILED' not in m.text else None); pg.on('pageerror',lambda e:print('ERR',str(e)[:600]))
    pg.route('**/*',route); pg.add_init_script('window.__hold=true'); pg.goto('http://kut.local/index.html'); pg.wait_for_function("window.kut&&!document.getElementById('basla').disabled||/could not open|açılamadı/.test(document.getElementById('anlat').textContent)"); return b,pg
