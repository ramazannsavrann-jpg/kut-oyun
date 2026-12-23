// Yer kuralını rastgele giriş çıkışla sınar: node koltuk.mjs
import { seats } from '../web-deneme/seats.js';
const C=['alp','avci','ocakli','kam']; const L=(p,n)=>Array.from({length:n},(_,i)=>[p+i,C[i%4]]); let hata=0,islem=0; const ok=(k,m)=>{if(!k){hata++;hata<6&&console.log('HATA',m)}};
for(let tur=0;tur<400;tur++){const war=tur%2,s=seats(war?[L('A',8),L('B',8)]:[L('A',13)]),ic=new Set();let id=1;
 for(let n=0;n<200;n++){islem++;const giris=Math.random()<(n<100?.65:.35);const o=s.bots().length;
  if(giris){const w={id:id++,name:Math.random()<.1?s.list[Math.random()*s.list.length|0].name+'':'P'+(id-1),cls:C[Math.random()*4|0]};if(s.people().some(q=>q.name.toLowerCase()===w.name.toLowerCase()))w.name='Q'+w.id;const r=s.join(w);if(o===0)ok(!r,'dolu oda aldı');else{ok(r&&s.bots().length===o-1,'bot bir azalmadı');ok(r.out.id===null,'oyuncu atıldı');ic.add(w.id);ok(s.join(w)===null,'iki kez girdi')}}
  else if(ic.size){const k=[...ic][Math.random()*ic.size|0],r=s.leave(k);ok(r&&s.bots().length===o+1,'bot dönmedi');ok(r.seat.cls,'sınıfsız bot');ic.delete(k)}
  ok(s.list.length===(war?16:13),'yer sayısı');ok(s.people().length===ic.size,'oyuncu sayısı');ok(new Set(s.list.map(q=>q.name.toLowerCase())).size===s.list.length,'aynı ad '+s.list.map(q=>q.name));
  if(war&&giris){const d=Math.abs(s.people(0).length-s.people(1).length);globalThis.mx=Math.max(globalThis.mx||0,d)}}}
// yalnız girişte fark en çok 1
for(let t=0;t<200;t++){const s=seats([L('A',8),L('B',8)]);for(let i=1;i<=16;i++){s.join({id:i,name:'P'+i,cls:C[Math.random()*4|0]});ok(Math.abs(s.people(0).length-s.people(1).length)<=1,'dengesiz')}ok(s.bots().length===0,'bot kaldı');ok(s.join({id:99,name:'x',cls:'alp'})===null,'fazla aldı')}
{const s=seats([L('A',8),L('B',8)]);s.join({id:1,name:'a',cls:'alp'},{team:0});const r=s.join({id:2,name:'b',cls:'kam'},{friend:1});ok(r.seat.team===0,'arkadaş yanında değil');ok(s.short(1)===2,'eksik sayısı')}
console.log(islem+' giriş çıkış, hata '+hata);
