// Kaba yuk olcumu: tek dunyada O gercek oyuncu + B dus (bot) + M canavar, saniyede 10 adim, 40 m gorus.
// Her oyuncuya cevresindeki varliklarin 12 baytlik hareket kaydi gonderilir (konum, yon, can, durum). Ag kutuphanesi, sifreleme, veritabani dahil degil.
import {performance as P} from 'perf_hooks';
function olc(O,B,M,sn=20){const N=O+B+M,W=360,C=40,G=Math.ceil(W/C),x=new Float32Array(N),z=new Float32Array(N),hx=new Float32Array(N),hz=new Float32Array(N),hp=new Float32Array(N).fill(100),tgt=new Int32Array(N).fill(-1);
 const say=O+B;for(let i=0;i<N;i++){const k=i%6,cx=60+(k%3)*120,cz=90+(k/3|0)*180;x[i]=cx+(Math.random()-.5)*70;z[i]=cz+(Math.random()-.5)*70;hx[i]=x[i];hz[i]=z[i]}
 const buf=Buffer.alloc(1<<16);let bayt=0,gon=0,enk=0;const t0=P.now(),A=sn*10;for(let a=0;a<A;a++){const s=P.now();const kova=Array.from({length:G*G},()=>[]);for(let i=0;i<N;i++)kova[(z[i]/C|0)*G+(x[i]/C|0)]?.push(i);
  const cev=(i,f)=>{const gx=x[i]/C|0,gz=z[i]/C|0;for(let b=gz-1;b<=gz+1;b++)for(let c=gx-1;c<=gx+1;c++)if(b>=0&&c>=0&&b<G&&c<G)for(const j of kova[b*G+c])f(j)};
  for(let i=0;i<N;i++){if(hp[i]<=0){hp[i]=100;x[i]=hx[i];z[i]=hz[i]}
   if((i+a)%5===0){let e=-1,d0=400;cev(i,j=>{if((i<say)!==(j<say)&&hp[j]>0){const d=(x[i]-x[j])**2+(z[i]-z[j])**2;if(d<d0){d0=d;e=j}}});tgt[i]=e}
   const e=tgt[i];let dx,dz;if(e>=0){dx=x[e]-x[i];dz=z[e]-z[i]}else{dx=hx[i]+Math.sin(a*.05+i)*20-x[i];dz=hz[i]+Math.cos(a*.04+i)*20-z[i]}const d=Math.hypot(dx,dz)||1;if(d>2){x[i]=Math.min(W-1,Math.max(1,x[i]+dx/d*.45));z[i]=Math.min(W-1,Math.max(1,z[i]+dz/d*.45))}else if(e>=0&&a%8===i%8)hp[e]-=8}
  for(let i=0;i<O;i++){let o=0;cev(i,j=>{if(o<buf.length-12&&(x[i]-x[j])**2+(z[i]-z[j])**2<C*C){buf.writeUInt16LE(j,o);buf.writeInt16LE(x[j]*50,o+2);buf.writeInt16LE(z[j]*50,o+4);buf.writeUInt8(j&255,o+6);buf.writeUInt8(Math.max(0,hp[j])&255,o+7);buf.writeUInt32LE(a,o+8);o+=12}});bayt+=o+28;gon++}
  enk=Math.max(enk,P.now()-s)}
 const ms=(P.now()-t0)/A;return{O,B,M,adim_ms:+ms.toFixed(2),en_uzun_ms:+enk.toFixed(1),cekirdek_yuzde:+(ms/100*100).toFixed(1),kisi_KBsn:+(bayt/gon*10/1024).toFixed(1),aylik_TB_surekli:+(bayt/gon*10*O*86400*30/1e12).toFixed(2)}}
olc(50,50,100,5);for(const [o,b,m] of [[20,100,240],[60,60,240],[120,0,240],[200,0,300],[20,400,240],[20,1000,240]])console.log(JSON.stringify(olc(o,b,m)));
