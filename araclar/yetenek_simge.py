# Renkli yetenek düğmeleri (kendi çizimimiz): python3 araclar/yetenek_simge.py CIKTI
import cairocffi as c, math, sys, os, random
N=192; O=sys.argv[1]; os.makedirs(O,exist_ok=True); pi=math.pi
def h(s): return tuple(int(s[i:i+2],16)/255 for i in(1,3,5))
def zemin(g,ic,dis,isin=0,mx=96,my=96):
    g.arc(96,96,95,0,2*pi); g.clip(); r=c.RadialGradient(mx,my,4,96,96,100); r.add_color_stop_rgb(0,*h(ic)); r.add_color_stop_rgb(1,*h(dis)); g.set_source(r); g.paint()
    rnd=random.Random(3)
    for i in range(isin):
        a=2*pi*i/isin+rnd.uniform(-.1,.1); w=rnd.uniform(.04,.11); g.move_to(mx,my); g.line_to(mx+220*math.cos(a-w),my+220*math.sin(a-w)); g.line_to(mx+220*math.cos(a+w),my+220*math.sin(a+w)); g.close_path(); g.set_source_rgba(1,1,1,.09); g.fill()
def doldur(g,yol,a,b,kon=(.1,.03,.05),kal=7,y0=30,y1=165):
    # koyu dış çizgi, dikey renk geçişi, üstte ışık
    g.new_path(); yol(); g.set_line_join(c.LINE_JOIN_ROUND); g.set_source_rgba(*kon,.9); g.set_line_width(kal*2); g.stroke_preserve(); l=c.LinearGradient(0,y0,0,y1); l.add_color_stop_rgb(0,*h(a)); l.add_color_stop_rgb(1,*h(b)); g.set_source(l); g.fill_preserve(); g.save(); g.clip(); g.new_path(); yol(); g.translate(0,0); g.set_source_rgba(1,1,1,.55); g.set_line_width(4); g.stroke(); g.restore(); g.new_path()
def iz(g,x0,y0,x1,y1,w,r):
    l=c.LinearGradient(x0,y0,x1,y1); l.add_color_stop_rgba(0,*h(r),0); l.add_color_stop_rgba(1,*h(r),.95); a=math.atan2(y1-y0,x1-x0)+pi/2; g.move_to(x0,y0); g.line_to(x1+w*math.cos(a),y1+w*math.sin(a)); g.line_to(x1-w*math.cos(a),y1-w*math.sin(a)); g.close_path(); g.set_source(l); g.fill()
def parla(g,x,y,r,k,a=.9):
    q=c.RadialGradient(x,y,0,x,y,r); q.add_color_stop_rgba(0,1,1,1,a); q.add_color_stop_rgba(.3,*h(k),a*.8); q.add_color_stop_rgba(1,*h(k),0); g.set_source(q); g.arc(x,y,r,0,2*pi); g.fill()
def cokgen(g,p):
    def f():
        g.move_to(*p[0]); [g.line_to(*q) for q in p[1:]]; g.close_path()
    return f
def don(p,a,x,y,s=1): return [(x+s*(u*math.cos(a)-v*math.sin(a)),y+s*(u*math.sin(a)+v*math.cos(a))) for u,v in p]
def kalkan(g,x=96,y=96,s=1):
    def f(): g.move_to(x,y-62*s); g.curve_to(x+20*s,y-48*s,x+38*s,y-44*s,x+52*s,y-44*s); g.curve_to(x+54*s,y+8*s,x+40*s,y+44*s,x,y+66*s); g.curve_to(x-40*s,y+44*s,x-54*s,y+8*s,x-52*s,y-44*s); g.curve_to(x-38*s,y-44*s,x-20*s,y-48*s,x,y-62*s); g.close_path()
    return f
KIL=[(0,-78),(9,-64),(8,18),(24,20),(24,29),(6,30),(5,52),(9,60),(0,68),(-9,60),(-5,52),(-6,30),(-24,29),(-24,20),(-8,18),(-9,-64)]
OKC=[(0,52),(-15,24),(-5,28),(-4,-44),(-13,-58),(-13,-40),(-4,-30),(4,-30),(13,-40),(13,-58),(4,-44),(5,28),(15,24)]
def kus(g,x,y,s,a=0):
    P=[(0,34),(-9,14),(-30,2),(-58,-26),(-70,-52),(-44,-36),(-24,-24),(-10,-20),(0,-30),(10,-20),(24,-24),(44,-36),(70,-52),(58,-26),(30,2),(9,14)]
    return cokgen(g,don(P,a,x,y,s))
def simsek(g,x,y,s): return cokgen(g,don([(14,-74),(-34,8),(-6,8),(-20,74),(36,-16),(6,-16),(30,-74)],0,x,y,s))
def alev(g,x,y,s):
    def f(): g.move_to(x+2*s,y-74*s); g.curve_to(x+10*s,y-40*s,x+50*s,y-20*s,x+44*s,y+24*s); g.curve_to(x+40*s,y+56*s,x+16*s,y+66*s,x,y+66*s); g.curve_to(x-26*s,y+66*s,x-46*s,y+46*s,x-44*s,y+16*s); g.curve_to(x-42*s,y-6*s,x-28*s,y-14*s,x-24*s,y-34*s); g.curve_to(x-14*s,y-24*s,x-12*s,y-16*s,x-10*s,y-8*s); g.curve_to(x+6*s,y-26*s,x+6*s,y-50*s,x+2*s,y-74*s); g.close_path()
    return f
def cekic(g,a,x,y,s): return cokgen(g,don([(-44,-46),(44,-46),(50,-36),(50,-8),(44,2),(8,2),(8,72),(-8,72),(-8,2),(-44,2),(-50,-8),(-50,-36)],a,x,y,s))
def alp1(g):
    zemin(g,'#ffb52e','#7a2408',14,120,90); doldur(g,kalkan(g,88,98,.98),'#ffe9a8','#c47a14'); doldur(g,cokgen(g,[(88,62),(114,96),(88,130),(62,96)]),'#d8452c','#8a1c14',kal=3); doldur(g,cokgen(g,[(88,82),(99,96),(88,110),(77,96)]),'#fff0c0','#e8b040',kal=2); parla(g,146,70,44,'#fff0a0')
def alp2(g):
    zemin(g,'#ff5a3c','#4a0710',0)
    for k,(r,s,w) in enumerate(((76,.2,15),(54,2.3,13),(33,4.3,10))):
        for j in range(26): g.arc(96,96,r,s+j*.13,s+j*.13+.16); g.set_source_rgba(1,.86-.02*j*.4,.6,(j+1)/26); g.set_line_width(w*(j+3)/29); g.stroke()
    doldur(g,cokgen(g,don(KIL,.75,96,96,.72)),'#ffffff','#a9b4c8')
def avci1(g):
    zemin(g,'#2fd0c0','#06363f',12,70,130); iz(g,176,10,104,86,26,'#d8fff6'); doldur(g,kus(g,88,104,1.05,.72),'#ffe3a0','#b8641c'); parla(g,62,132,26,'#ffffff')
def avci2(g):
    zemin(g,'#ff9a2e','#5a1746',0,96,150)
    for x,y,s in((52,84,.86),(140,78,.86),(96,112,1.05)): iz(g,x,y-100,x,y-10,11*s,'#fff2b8'); doldur(g,cokgen(g,don(OKC,0,x,y,s)),'#fff8dc','#e8a030',kal=5)
def kam1(g):
    zemin(g,'#3a5cff','#120b45',0,130,60)
    for x,y,s in((62,132,1),(122,140,.75),(72,72,.7)): iz(g,x+92*s,y-86*s,x,y,17*s,'#7ff5ff'); parla(g,x,y,36*s,'#50e8ff',1)
def kam2(g):
    zemin(g,'#7bf07a','#0a4a2c',12); parla(g,96,96,88,'#d8ffb0',.55); w,l=17,54; doldur(g,cokgen(g,[(96-w,96-l),(96+w,96-l),(96+w,96-w),(96+l,96-w),(96+l,96+w),(96+w,96+w),(96+w,96+l),(96-w,96+l),(96-w,96+w),(96-l,96+w),(96-l,96-w),(96-w,96-w)]),'#ffffff','#a8f0a0',(.02,.25,.12))
def ocakli1(g):
    zemin(g,'#ff8a1c','#4a1206',16,96,150); doldur(g,cekic(g,2.6,104,84,.95),'#e8ecf4','#5c6478'); parla(g,72,140,46,'#ffd040',1); g.set_source_rgb(1,.95,.6); g.set_line_width(5)
    for a in(.2,.9,2.3,3.0): g.move_to(72+24*math.cos(a),142+16*math.sin(a)); g.line_to(72+62*math.cos(a+.1),142+44*math.sin(a+.1)); g.stroke()
def ocakli2(g): zemin(g,'#ff3a1c','#3c0510',10); doldur(g,alev(g,96,98,1.05),'#ffd23c','#ff5210'); doldur(g,alev(g,97,124,.5),'#fffbe0','#ffd860',(1,.6,.1),2)
def blade(g):
    zemin(g,'#e8325a','#32061c',12)
    for a in(.78,-.78): doldur(g,cokgen(g,don(KIL,a,96,96,.98)),'#ffffff','#93a4c4')
def guard(g): zemin(g,'#5ab4ff','#0c2052',12); doldur(g,kalkan(g),'#eaf6ff','#3a78c8'); doldur(g,kalkan(g,96,96,.55),'#ffd873','#c47a14',kal=3)
def falcon(g):
    zemin(g,'#ffc83c','#7a3208',10)
    for x,y,s,a in((62,62,.62,.5),(134,78,.62,.3),(90,130,.82,.4)): doldur(g,kus(g,x,y,s,a),'#fff6d8','#a2541a',kal=5)
def sniper(g):
    zemin(g,'#b8f03c','#1c4210',0); g.set_source_rgba(1,1,1,.9); g.set_line_width(8)
    for r in(66,38): g.arc(96,96,r,0,2*pi); g.stroke()
    for a in range(4): g.move_to(96+50*math.cos(a*pi/2),96+50*math.sin(a*pi/2)); g.line_to(96+84*math.cos(a*pi/2),96+84*math.sin(a*pi/2)); g.stroke()
    parla(g,96,96,34,'#ff5030',1); doldur(g,cokgen(g,don(OKC,.8,122,70,.9)),'#fffbe0','#e8a030',kal=5)
def storm(g): zemin(g,'#8a5cff','#160838',14); doldur(g,simsek(g,96,96,1.1),'#ffffff','#ffd83c',(.15,.03,.3))
def beast(g):
    zemin(g,'#34d8e8','#0a2a4c',10); doldur(g,cokgen(g,[(44,30),(70,60),(96,54),(122,60),(148,30),(152,84),(140,112),(114,132),(104,160),(88,160),(78,132),(52,112),(40,84)]),'#f2fdff','#4a86b0')
    for s in(-1,1): g.move_to(96+s*14,100); g.line_to(96+s*42,84); g.line_to(96+s*34,102); g.close_path(); g.set_source_rgb(.02,.1,.2); g.fill(); parla(g,96+s*31,94,9,'#ffe040',1)
    g.arc(96,148,8,0,2*pi); g.set_source_rgb(.05,.08,.15); g.fill()
def lava(g):
    zemin(g,'#ffa41c','#5a0a08',12,96,70); parla(g,96,66,60,'#ffe060',.9); doldur(g,cokgen(g,[(72,82),(120,82),(166,160),(26,160)]),'#7a4238','#2a1016'); doldur(g,cokgen(g,[(76,82),(116,82),(122,108),(110,126),(108,150),(96,120),(84,138),(74,108)]),'#fff0a0','#ff4a10',(1,.35,.05),2)
    for x,y,r in((62,44,9),(130,38,10),(96,26,8)): parla(g,x,y,r*2,'#ff9020',1)
def rune(g):
    zemin(g,'#ffc02c','#5c2408',14)
    for w,k in((22,(.2,.06,.02)),(11,(1,.97,.8))):
        g.set_line_width(w); g.set_line_cap(c.LINE_CAP_ROUND); g.set_line_join(c.LINE_JOIN_ROUND); g.set_source_rgb(*k); g.move_to(60,42); g.line_to(60,150); g.move_to(132,42); g.line_to(132,150); g.move_to(60,70); g.line_to(132,122); g.move_to(132,70); g.line_to(60,122); g.stroke()
# ---- dördüncü, beşinci, altıncı yetenekler ----
def ok_yukari(g,x,y,s,a,b): doldur(g,cokgen(g,[(x,y-30*s),(x+26*s,y-2*s),(x+11*s,y-2*s),(x+11*s,y+26*s),(x-11*s,y+26*s),(x-11*s,y-2*s),(x-26*s,y-2*s)]),a,b,kal=4)
def alp4(g):
    zemin(g,'#8fc4ff','#0e2a6a',12)
    for x,y,s in((52,84,.62),(140,84,.62)): doldur(g,kalkan(g,x,y,s),'#cfe4ff','#3a6cb8',kal=5)
    doldur(g,kalkan(g,96,108,.9),'#ffffff','#6ca0e0'); ok_yukari(g,96,108,1,'#ffe08a','#e08a18')
def alp5(g):
    zemin(g,'#ffd04a','#6a1a08',0,120,120); doldur(g,kalkan(g,112,112,.86),'#a8b4c8','#4c566c'); g.new_path(); g.move_to(120,58); g.line_to(104,96); g.line_to(122,112); g.line_to(106,160); g.set_source_rgb(1,.93,.5); g.set_line_width(9); g.stroke(); doldur(g,cokgen(g,don(KIL,2.35,78,74,.92)),'#ffffff','#a9b4c8'); parla(g,114,104,36,'#fff0a0')
def alp6(g):
    zemin(g,'#ffa83c','#4a1a0a',0,30,160)
    for k,(x,hh) in enumerate(((44,34),(78,56),(116,84),(152,112))): doldur(g,cokgen(g,[(x-20,164),(x-6,164-hh*.7),(x+6,164-hh),(x+14,164-hh*.55),(x+24,164)]),'#ffe9a8','#b0561a',kal=5)
def kam4(g):
    zemin(g,'#5cf0dc','#0a3a4a',14); parla(g,96,100,86,'#b8fff4',.6)
    for a in(-.9,-.45,0,.45,.9): doldur(g,cokgen(g,don([(0,-74),(9,-58),(7,-14),(-7,-14),(-9,-58)],a,96,122,1)),'#ffffff','#3cc4c0',kal=4)
    ok_yukari(g,96,130,1.05,'#ffe08a','#e08a18')
def kam5(g):
    zemin(g,'#7a5cff','#16083c',0,96,96); P=[(48,136),(96,58),(148,122)]
    g.set_line_cap(c.LINE_CAP_ROUND)
    for w,k in((20,(.1,.02,.25)),(10,(.55,.97,1))):
        g.set_line_width(w); g.set_source_rgb(*k); g.move_to(*P[0]); g.line_to(*P[1]); g.line_to(*P[2]); g.set_dash([14,14]); g.stroke(); g.set_dash([])
    for x,y in P: parla(g,x,y,40,'#50e8ff',1)
def kam6(g):
    zemin(g,'#8df05a','#0c4424',0)
    for r,w in((74,12),(52,6)): g.arc(96,96,r,0,2*pi); g.set_source_rgba(1,1,.85,.9); g.set_line_width(w); g.stroke()
    doldur(g,cokgen(g,[(84,60),(108,60),(108,84),(132,84),(132,108),(108,108),(108,132),(84,132),(84,108),(60,108),(60,84),(84,84)]),'#ffffff','#a8f0a0',(.02,.25,.12),kal=5)
def avci4(g):
    zemin(g,'#c8f25a','#2a4a0c',0,40,96); g.set_line_cap(c.LINE_CAP_ROUND)
    for w,k in((20,(.12,.2,.02)),(10,(1,1,.9))):
        g.set_line_width(w); g.set_source_rgb(*k)
        for y,x1,r in((70,118,20),(100,146,18),(132,104,16)): g.new_sub_path(); g.move_to(30,y); g.line_to(x1,y); g.arc_negative(x1,y-r,r,pi/2,-pi*.9); g.stroke()
def avci5(g):
    zemin(g,'#a6f03c','#123a10',0,130,60); doldur(g,cokgen(g,don(OKC,-2.35,104,96,1.25)),'#f4ffd8','#7ab020',kal=5)
    for x,y,s in((52,120,1),(72,152,.7),(36,84,.6)):
        def f(x=x,y=y,s=s): g.move_to(x,y-24*s); g.curve_to(x+18*s,y,x+16*s,y+20*s,x,y+20*s); g.curve_to(x-16*s,y+20*s,x-18*s,y,x,y-24*s); g.close_path()
        doldur(g,f,'#e8ff8a','#3c9a10',(.05,.2,.02),4)
def avci6(g):
    zemin(g,'#5ae0f0','#0a2a4a',0,150,40)
    for r in(20,36): g.save(); g.translate(82,112); g.rotate(-.78); g.scale(.45,1); g.arc(0,0,r*1.7,0,2*pi); g.restore(); g.set_source_rgba(1,1,1,.75); g.set_line_width(6); g.stroke()
    iz(g,20,172,140,52,20,'#ffffff'); doldur(g,cokgen(g,don(OKC,-2.356,116,76,1.3)),'#ffffff','#e8a030',kal=5)
def ocakli4(g):
    zemin(g,'#ffb03c','#5a1206',12); doldur(g,cokgen(g,[(34,128),(158,128),(144,156),(48,156)]),'#8a94a8','#3c4456'); doldur(g,cokgen(g,don(KIL,1.2,96,92,.95)),'#fff4c0','#ff7a18'); 
    for x,y,r in((60,60,20),(136,58,26),(150,96,14),(98,50,14)): parla(g,x,y,r,'#ffe060',1)
def ocakli5(g): zemin(g,'#ff7a2c','#3a0a10',0,40,150); iz(g,10,176,112,74,34,'#ffe0a0'); doldur(g,cekic(g,.85,112,84,.98),'#f0f4fa','#5c6478')
def ocakli6(g):
    zemin(g,'#ff5a1c','#2a0808',0,96,40); iz(g,96,4,96,96,46,'#ffd060'); doldur(g,cekic(g,3.1416,96,72,.72),'#f0f4fa','#5c6478'); doldur(g,cokgen(g,[(20,164),(46,118),(66,136),(80,112),(96,130),(112,112),(126,136),(146,118),(172,164)]),'#c88a5a','#4a2018',kal=5); parla(g,96,116,46,'#ffe060',1)
for f in(alp1,alp2,avci1,avci2,kam1,kam2,ocakli1,ocakli2,blade,guard,falcon,sniper,storm,beast,lava,rune,alp4,alp5,alp6,kam4,kam5,kam6,avci4,avci5,avci6,ocakli4,ocakli5,ocakli6):
    s=c.ImageSurface(c.FORMAT_ARGB32,N,N); g=c.Context(s); g.save(); f(g); g.restore(); g.reset_clip()
    l=c.LinearGradient(0,0,0,110); l.add_color_stop_rgba(0,1,1,1,.3); l.add_color_stop_rgba(1,1,1,1,0); g.save(); g.arc(96,96,95,0,2*pi); g.clip(); g.scale(1,.6); g.arc(96,40,92,0,2*pi); g.set_source(l); g.fill(); g.restore()
    g.new_path(); g.arc(96,96,90,0,2*pi); g.set_line_width(9); l=c.LinearGradient(0,0,0,192); l.add_color_stop_rgb(0,1,.9,.6); l.add_color_stop_rgb(1,.5,.28,.08); g.set_source(l); g.stroke(); s.write_to_png(f'{O}/{f.__name__}.png')
