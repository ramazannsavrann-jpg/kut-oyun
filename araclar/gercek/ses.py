# Vuruş sesleri: Kenney Impact Sounds (CC0) kayıtları + ok ve savurma için üretilmiş katmanlar
# python3 ses.py KENNEY_AUDIO_KLASORU CIKTI
import sys,os,subprocess,numpy as np,wave
from scipy.signal import butter,sosfilt,resample
A,C=sys.argv[1:3]; H=32000; os.makedirs(C,exist_ok=True); rg=np.random.default_rng(7)
def al(ad,i,hiz=1):
    b=subprocess.run(['ffmpeg','-v','error','-i',f'{A}/{ad}_{i%5:03d}.ogg','-ac','1','-ar',str(H),'-f','f32le','-'],capture_output=True,check=True).stdout; x=np.frombuffer(b,np.float32).copy(); x/=abs(x).max()+1e-9; bas=np.argmax(abs(x)>.02); x=x[bas:]
    return x if hiz==1 else resample(x,int(len(x)/hiz)).astype(np.float32)
def sz(x,lo=None,hi=None,o=2):
    if lo: x=sosfilt(butter(o,lo,'highpass',fs=H,output='sos'),x)
    if hi: x=sosfilt(butter(o,hi,'lowpass',fs=H,output='sos'),x)
    return x
def t(s): return np.arange(int(H*s))/H
def kar(s,*k):
    y=np.zeros(int(H*s))
    for x,g,b in k: i=int(b*H); n=min(len(x),len(y)-i); y[i:i+n]+=x[:n]*g
    return y
def esinti(s,lo,hi,tepe,gen):
    # süpürülen bant: ses geçip gider
    n=rg.standard_normal(int(H*s)); T=t(s); y=np.zeros_like(n); fs=np.geomspace(lo,hi,7); c=np.exp(-((T-tepe)/gen)**2)
    for j,f in enumerate(fs): m=np.exp(-((T-tepe-(j-3)*gen*.18)/(gen*.8))**2); q=sz(sz(n,f*.8),None,f*1.25); y+=q*m/(f**.35)
    y*=c; return y/abs(y).max()
def yaz(ad,x,g=.8):
    # telefon hoparlörü kalını veremez: gövde sesini orta banda taşır
    if ad.split('_')[0] in('okvur','vur','kritik','yara','yer'): x=sz(x,150)*.4+sz(x,420,None,2)*3.2+sz(x,1100,None,1)*2.2
    n=int(H*.012); x=x-np.mean(x); x[-n*4:]*=np.linspace(1,0,n*4); x=np.tanh(x/abs(x).max()*1.25); x=x/abs(x).max()*g; w=wave.open(f'{C}/{ad}.wav','wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(H); w.writeframes((x*32767).astype(np.int16).tobytes()); w.close()
for i in range(4):
    r=rg.uniform(.94,1.06); T=t(.5)
    # kiriş: kalın, çabuk sönen telin tok sesi; perde düşer
    f0=92*r; ph=np.cumsum(f0*(1+.5*np.exp(-T/.02)))/H*2*np.pi; tel=sum(np.sin(ph*k*(1+.004*k*k))*np.exp(-T/(.075/k**.7))/k**1.15 for k in range(1,7)); tel*=1-np.exp(-T/.0012)
    sak=sz(rg.standard_normal(len(T)),500,2600)*np.exp(-T/.006)
    yaz(f'ok_{i}',sz(kar(.5,(tel,.5,.004),(sak,.35,0),(sz(al('impactWood_light',i,.7*r),None,1500),.45,.002),(sz(al('impactSoft_medium',i,r),None,900),.5,.004),(esinti(.32,700,2600,.09,.06),.55,.012)),45,5200),.75)
    yaz(f'okvur_{i}',sz(kar(.4,(al('impactPunch_medium',i,1.12*r),.9,0),(sz(al('impactWood_medium',i,.9*r),None,2200),.45,.003),(sz(rg.standard_normal(3000),900,3500)*np.exp(-np.arange(3000)/H/.008),.12,0)),50,5000))
    yaz(f'vur_{i}',sz(kar(.45,(al('impactPunch_heavy',i,1.05*r),.9,0),(sz(al('impactPlate_medium',i,.85*r),300,3200),.22,.002),(esinti(.2,1200,4200,.03,.02),.2,0)),45,6500))
    yaz(f'kritik_{i}',sz(kar(.6,(al('impactPunch_heavy',i,.8*r),1,0),(al('impactSoft_heavy',i,.75*r),.7,.004),(sz(al('impactPlate_heavy',i,.8*r),200,3600),.35,.006)),38,7000),.92)
    yaz(f'tas_{i}',sz(sz(kar(.5,(al('impactMining',i,.92*r),.9,0),(al('impactPunch_medium',i,.8*r),.6,0)),180),None,3200),.75)
    yaz(f'savur_{i}',kar(.32,(esinti(.32,350*r,1900*r,.13,.065),1,0)),.5)
    yaz(f'yara_{i}',sz(kar(.4,(al('impactPunch_medium',i,.78*r),.9,0),(al('impactSoft_medium',i,.8*r),.5,0)),45,2600),.75)
    T=t(.7); yaz(f'davul_{i}',sz(kar(.7,(al('impactSoft_heavy',i,.8*r),.9,0),(esinti(.6,500,3200,.12,.12),.45,.01),(sum(np.sin(2*np.pi*f*r*T+j)*np.exp(-T/.16) for j,f in enumerate((196,294,392.5)))*(1-np.exp(-T/.02)),.07,.01)),40,5000),.75)
for i in range(2):
    T=t(1.1); gum=sz(rg.standard_normal(len(T)),25,140)*np.exp(-T/.28); yaz(f'yer_{i}',kar(1.1,(al('impactSoft_heavy',i,.5),.9,0),(al('impactMining',i+2,.5),.4,.01),(gum/abs(gum).max(),.7,.01)),.95); yaz(f'ors_{i}',al('impactMetal_heavy',i,.95),.6)
def olc(x): S=abs(np.fft.rfft(x*np.hanning(len(x))))**2; f=np.fft.rfftfreq(len(x),1/H); return (S*f).sum()/S.sum(), np.exp(np.log(S+1e-12)[(f>300)&(f<6000)].mean())/S[(f>300)&(f<6000)].mean()
for a in ('ok_0','okvur_0','vur_0','kritik_0','tas_0','davul_0','savur_0','yer_0'):
    w=wave.open(f'{C}/{a}.wav'); x=np.frombuffer(w.readframes(1<<20),np.int16)/32768; print(a,'süre %.2f ağırlık merkezi %d Hz, gürültü benzerliği %.3f'%(len(x)/H,*olc(x)))
T=t(.18); print('ESKI ok',olc(rg.standard_normal(len(T))*np.exp(-T/.03)*.25+np.sin(2*np.pi*(420-900*T)*T)*np.exp(-T/.05)*.5)); T=t(.3); print('ESKI kritik',olc(rg.standard_normal(len(T))*np.exp(-T/.05)*.5+np.sin(2*np.pi*110*T)*np.exp(-T/.1)*.7+np.sin(2*np.pi*1500*T)*np.exp(-T/.06)*.25))
