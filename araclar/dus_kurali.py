# Dus (yapay oyuncu) kurali: hedef nufus sabit, gercek oyuncu geldikce dus cekilir.
# python3 dus_kurali.py -> 2 ve 6 av bolgesi icin 20'ser gunluk benzetim. Oyuncu gelisi ve oturum suresi varsayimdir.
import random,math,statistics as S
def gun(oyuncu,bolge,hedef=20,az=2,cek=90,gel=60,adim=10):
    dus=[hedef]*bolge;ger=[[] for _ in range(bolge)];sir=[0]*bolge;gec=[0]*bolge;nufus=[];yalniz=toplam=0
    for t in range(0,86400,adim):
        s=t/3600;c=.25+1.5*math.exp(-((s-21)/2.2)**2)+.5*math.exp(-((s-13)/3)**2) # aksam 21 zirvesi
        if random.random()<oyuncu*c/(24*.62)*adim/3600: ger[random.choices(range(bolge),[3,2,2,1,1,1][:bolge])[0]].append(t+random.expovariate(1/1500)+120)
        for i in range(bolge):
            ger[i]=[u for u in ger[i] if u>t];n=len(ger[i]);h=max(az if n<hedef else 0,hedef-n)
            if dus[i]>h: sir[i]+=adim;gec[i]=0
            elif dus[i]<h: gec[i]+=adim;sir[i]=0
            if sir[i]>=cek: dus[i]-=1;sir[i]=0
            if gec[i]>=gel: dus[i]+=1;gec[i]=0
            if n: nufus.append(n+dus[i]);toplam+=n;yalniz+=n==1
    return 100*yalniz/toplam,min(nufus),max(nufus)
for b in (2,6):
    for g in (75,220,730):
        L=[]
        for s in range(20): random.seed(s);L.append(gun(g,b))
        print(f'{b} bolge, gunde {g} oyuncu: baska gercek oyuncu olmadan gecen sure %{S.mean(x[0] for x in L):.0f} ({min(x[0] for x in L):.0f}-{max(x[0] for x in L):.0f}), gorunen nufus {min(x[1] for x in L)}-{max(x[2] for x in L)}')
