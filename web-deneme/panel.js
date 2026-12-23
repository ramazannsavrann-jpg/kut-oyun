// Sheets of the hero: gear, stats, skills, storage, smith and trader. Rules live in gear.js, texts in lang.js.
import { t, pct, num } from './lang.js';
import * as GR from './gear.js';
import { RESPEC } from './shop.js';

const $ = i => document.getElementById(i), esc = s => String(s).replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
export const IC = {
  vur: 'M5 19l4-4M6 14l4 4M9 14 19 4h1v1L10 15', kac: 'M4 7h8M4 12h11M4 17h8M15 6l6 6-6 6', iks: 'M10 3h4v5l4 8a3.500 3.500 0 0 1-3 5H9a3.500 3.500 0 0 1-3-5l4-8zM7 15h10',
  alp1: 'M12 3l7 3v5c0 5-3 8-7 10-4-2-7-5-7-10V6zM12 7v9', alp2: 'M20 12a8 8 0 1 1-3-6M20 3v5h-5M12 8v4l3 2', kam1: 'M4 13c3-6 6 2 9-3s5-3 7-5M5 19c3-3 6 0 9-3M4 7h2', kam2: 'M12 4a8 8 0 1 0 .01 0M12 8v8M8 12h8', avci1: 'M2 8c4-1 7 1 10 5 3-4 6-6 10-5-3 2-5 5-6 8l-4 4-4-4C7 13 5 10 2 8z', avci2: 'M6 3v12M3.500 12 6 15l2.500-3M13 6v14M10.500 17l2.500 3 2.500-3M20 3v10M17.500 10l2.500 3 2.500-3', ocakli1: 'M4 5h11v6H4zM15 8h3M9.500 11v6M4 21h12', ocakli2: 'M12 3c1 4 5 5 5 10a5 5 0 0 1-10 0c0-2 1-3 2-4 0 2 1 3 2 3 1-3-1-5 1-9z',
  guard: 'M12 2l8 3v6c0 6-4 9-8 11-4-2-8-5-8-11V5zM8 12l3 3 5-6', blade: 'M4 4l14 14M4 4h3l12 12M20 4 6 18M20 4h-3M4 16l4 4M16 20l4-4', beast: 'M12 12c-3 0-6 3-5 6 1 2 3 1 5 1s4 1 5-1c1-3-2-6-5-6zM5 9v2M9 5v3M15 5v3M19 9v2', storm: 'M13 2 5 14h6l-1 8 9-13h-6z', falcon: 'M2 6c3 0 5 1 7 4 2-3 4-4 7-4M8 14c3 0 5 1 7 4 2-3 4-4 7-4', sniper: 'M12 5a7 7 0 1 0 .01 0M12 2v6M12 16v6M2 12h6M16 12h6', lava: 'M3 20h18M6 20l4-9h4l4 9M12 8V3M8 7 6 4M16 7l2-3', rune: 'M6 3v18M18 3v18M6 8l12 8M6 16l12-8',
  helmet: 'M5 19v-6a7 7 0 0 1 14 0v6h-4v-5H9v5zM12 6v5', armor: 'M8 4 4 7l2 4v9h12v-9l2-4-4-3c-1 3-7 3-8 0z', gloves: 'M8 21v-6l-3-5 2-1 2 3V4h2v6V3h2v7V4h2v8l2-3 1 1-3 6v5z', boots: 'M8 3h6v10l6 4v4H8zM8 17h11', belt: 'M3 9h18v6H3zM9 7h6v10H9zM12 11v2', neck: 'M5 4c0 7 4 10 7 10s7-3 7-10M12 14l3 3-3 4-3-4z', ring: 'M12 9a6 6 0 1 0 .01 0M9 4h6l-3 5z',
  w_alp: 'M5 19l4-4M6 14l4 4M9 14 19 4h1v1L10 15', w_kam: 'M12 4a8 8 0 1 0 .01 0M12 7a5 5 0 1 0 .01 0M12 4v3M12 17v3', w_avci: 'M7 3c9 2 12 8 12 18M7 3l12 18M4 20 16 8M12 8h4v4', w_ocakli: 'M4 4h12v7H4zM10 11v10M16 6h3v3h-3',
};
export const svg = (k, w) => `<svg viewBox="0 0 24 24" aria-hidden="true"${w ? ` width="${w}" height="${w}"` : ''}><path d="${IC[k]}"/></svg>`;

export const panels = (game, S) => {
  let tab = 'gear', sel = null, store = false, sure = false;
  const kind = it => it.s ? t('sl.' + GR.SLOTS[it.s]) : t('w.' + game().P.cls), name = it => `${it.r ? t('r.' + it.r) + ' ' : ''}${t('t.' + it.t)} ${kind(it)}${it.p ? ' +' + it.p : ''}`;
  const ico = s => svg(s ? GR.SLOTS[s] : 'w_' + game().P.cls, 26), val = (k, v) => GR.PERCENT.includes(k) ? pct(v) : num(v), camp = P => Math.hypot(P.x, P.z) < 17;
  const tile = (it, at, on) => `<button type="button" class="yer${on ? ' sec' : ''}" data-s="${at}" style="--r:${GR.RAR[it.r].c}" aria-label="${esc(name(it))}">${ico(it.s)}${it.p ? `<i>+${it.p}</i>` : ''}</button>`;
  const done = note => { const g = game(); g.refresh(); g.look(); g.save(); hero(null, note) };
  const close = () => { const g = game(); $('kah').hidden = true; sel = null; store = false; sure = false; g.G.shop = false; g.G.pause = false; $('hud').style.visibility = '' };

  const gear = (P, W) => {
    const list = store ? W.s.store : P.bag, L = store ? 'd' : 'b', size = store ? W.storeSize() : W.bagSize(), it = sel && (sel[0] === 'e' ? P.eq : sel[0] === 'b' ? P.bag : W.s.store)[+sel.slice(1)], weak = GR.weak(P);
    let foot;
    if (it) {
      const d = sel[0] === 'e' ? 0 : game().cpWith(it) - P.cp, low = P.lvl < GR.TIER[it.t];
      foot = `<b class="ad" style="color:${GR.RAR[it.r].c}">${esc(name(it))}</b><p class="kucuk">${GR.lines(it).map(([k, v]) => `${t('st.' + k)} +${val(k, v)}`).join(', ')}${sel[0] === 'e' ? '' : low ? ` <b class="eksi">${t('needLevel', { l: GR.TIER[it.t] })}</b>` : ` <b class="${d < 0 ? 'eksi' : 'arti'}">${t('cpDiff', { d: (d < 0 ? '' : '+') + num(d) })}</b>`}</p><div class="sat">` + (sel[0] === 'e' ? (it.s ? `<button class="btn alt" data-a="off">${t('unequip')}</button>` : '') : sel[0] === 'b' ? `<button class="btn alt" data-a="sal">${t('salvage')}</button>${camp(P) ? `<button class="btn alt" data-a="put">${t('toStore')}</button>` : ''}<button class="btn" data-a="on" ${low ? 'disabled' : ''}>${t('equip')}</button>` : `<button class="btn" data-a="get">${t('toBag')}</button>`) + `</div>`;
    } else foot = `<div class="sat"><button class="btn alt" data-a="weak" ${weak.length ? '' : 'disabled'}>${t('salvageWeak', { n: weak.length })}</button><button class="btn" data-a="best">${t('bestGear')}</button></div>`;
    return `<h3>${t('worn')}</h3><div class="yerler iki">${P.eq.map((x, i) => x ? tile(x, 'e' + i, sel === 'e' + i) : `<span class="yer bos">${ico(i)}</span>`).join('')}</div><div class="bas2"><h3>${t(store ? 'storage' : 'bag', { a: list.length, b: size })}</h3><button class="btn alt" data-a="depo">${store ? t('bag', { a: P.bag.length, b: W.bagSize() }) : t('storageBtn')}</button></div>${list.length ? `<div class="yerler">${list.map((x, i) => tile(x, L + i, sel === L + i)).join('')}</div>` : `<p class="kucuk">${t(store ? 'storageSub' : 'emptyBag')}</p>`}<div class="alt3">${foot}</div>`;
  };
  const reset = W => `<button class="btn alt" data-a="reset">${sure ? t('respecSure') : W.s.respec ? t('respec', { g: RESPEC }) : t('respecFree')}</button>`;
  const stats = (P, W) => {
    const f = GR.free(P).st, d = P.d;
    return `<p class="${f ? 'not' : 'kucuk'}">${f ? t('points', { n: f }) : t('noPoints')}</p>${GR.STATS.map(k => `<div class="puan"><span><b>${t('s.' + k)}</b><small>${t('sd.' + k)}</small></span><em>${P.st[k] || 0}</em><button class="btn" data-p="${k}" aria-label="${t('s.' + k)} +1" ${f ? '' : 'disabled'}>+1</button></div>`).join('')}<div class="oz">${[['st.atk', num(Math.round(game().power(P)))], ['st.hp', num(P.max)], ['st.def', num(Math.round(d.def))], ['st.crit', pct(Math.round(d.crit * 10) / 10)], ['st.skill', pct(Math.round(d.skill * 100))]].map(([k, v]) => `<span>${t(k)} <b>${v}</b></span>`).join('')}</div><div class="alt3"><div class="sat">${reset(W)}<button class="btn" data-a="plan" ${f ? '' : 'disabled'}>${t('recommended')}</button></div></div>`;
  };
  const skills = (P, W) => {
    const f = GR.free(P).sk, c = P.cls, row = (k, i, n, txt) => { const r = P.sk[k] || 0; return `<div class="puan"><span class="ik">${i ? svg(i, 26) : ''}</span><span><b>${n}</b><small>${txt}</small><small>${t('rank', { a: r, b: GR.RANK })}</small></span><button class="btn" data-k="${k}" aria-label="${esc(n)} +1" ${f && r < GR.RANK ? '' : 'disabled'}>+1</button></div>` }, up = k => { const r = P.sk[k] || 0; return t('skillUp', { p: pct(r * 14), c: pct(r * 4) }) }, p = k => P.sk[k] || 0;
    const path = P.path ? `<h3>${t('yourPath', { n: t('pt.' + P.path) })}</h3><p class="kucuk">${t('pd.' + P.path)} ${t('ud.' + P.path)}</p>` + row('s3', P.path, t('u.' + P.path), up('s3')) : `<h3>${t(P.lvl >= GR.PATH_LV ? 'pathPick' : 'pathLater')}</h3><div class="yollar">${GR.PATHS[c].map(q => `<div>${svg(q, 30)}<b>${t('pt.' + q)}</b><small>${t('pd.' + q)}</small><small><b>${t('u.' + q)}</b>. ${t('ud.' + q)}</small>${P.lvl >= GR.PATH_LV ? `<button class="btn" data-y="${q}">${t('choose')}</button>` : ''}</div>`).join('')}</div>`;
    return `<p class="${f ? 'not' : 'kucuk'}">${f ? t('skPoints', { n: f }) : t('noSk')}</p>${P.lvl >= GR.PATH_LV ? path : ''}${row('s1', c + 1, t(c + '.s1'), up('s1'))}${row('s2', c + 2, t(c + '.s2'), up('s2'))}${row('p1', 'armor', t('p1'), t('pd.p1', { a: pct(p('p1') * 5), b: pct(p('p1') * 3) }))}${row('p2', 'iks', t('p2'), t('pd.p2', { a: pct(p('p2')) }))}${row('p3', 'boots', t('p3'), t('pd.p3', { a: pct(p('p3') * 1.5), b: pct(p('p3') * 8) }))}${P.lvl >= GR.PATH_LV ? '' : path}<div class="alt3"><div class="sat">${reset(W)}<button class="btn" data-a="plan2" ${f ? '' : 'disabled'}>${t('recommended')}</button></div></div>`;
  };
  function hero(k, note = '') {
    const g = game(), P = g.P, W = g.purse, d = $('kah'); if (!P) return; if (k) { tab = k; sel = null; sure = false } const top = d.scrollTop, same = !d.hidden && !k; d.hidden = false; g.G.shop = true; g.G.pause = true; g.G.hold = false; $('hud').style.visibility = 'hidden'; const f = GR.free(P), dot = { gear: 0, stats: f.st, skills: f.sk || (P.lvl >= GR.PATH_LV && !P.path) };
    d.innerHTML = `<div class="dbas"><div class="kimlik"><h2>${esc(P.name)}</h2><span>${t('levelN', { l: P.lvl })}, <b>${t('power', { p: num(P.cp) })}</b></span></div><button class="btn alt" id="kk">${t('close')}</button></div><div class="sekme uc" role="group">${['gear', 'stats', 'skills'].map(x => `<button type="button" data-t="${x}" aria-pressed="${tab === x}">${t('h.' + x)}${dot[x] ? ' <u class="nokta"></u>' : ''}</button>`).join('')}</div>${note ? `<p class="not">${esc(note)}</p>` : ''}${{ gear, stats, skills }[tab](P, W)}`; d.scrollTop = same ? top : 0;
    const each = (a, fn) => d.querySelectorAll(`[data-${a}]`).forEach(b => b.onclick = () => fn(b.dataset[a])); $('kk').onclick = close; each('t', x => hero(x)); each('s', x => { sel = sel === x ? null : x; hero() }); each('p', x => { if (GR.free(P).st > 0) P.st[x] = (P.st[x] || 0) + 1; done() }); each('k', x => { if (GR.free(P).sk > 0) P.sk[x] = (P.sk[x] || 0) + 1; done() }); each('y', x => { P.path = x; S().win(); g.ui.path(P); done() });
    each('a', a => {
      const i = sel && +sel.slice(1); if (a !== 'reset') sure = false;
      if (a === 'depo') { if (!store && !camp(P)) return hero(null, t('storageFar')); store = !store; sel = null; return hero() }
      if (a === 'on') { GR.wear(P, P.bag[i]); sel = null; S().clang(.4); return done() } if (a === 'off') { if (P.bag.length >= W.bagSize()) return hero(null, t('full')); P.bag.push(P.eq[i]); P.eq[i] = null; sel = null; return done() }
      if (a === 'put' || a === 'get') { const A = a === 'put' ? P.bag : W.s.store, B = a === 'put' ? W.s.store : P.bag; if (B.length >= (a === 'put' ? W.storeSize() : W.bagSize())) return hero(null, t('full')); B.push(A.splice(i, 1)[0]); W.save(); sel = null; return done() }
      if (a === 'sal' || a === 'weak') { let G = 0, K = 0; for (const x of a === 'sal' ? [P.bag[i]] : GR.weak(P)) { const q = GR.salvage(x); G += q.gold; K += q.koz; P.bag.splice(P.bag.indexOf(x), 1) } P.gold += G; P.koz += K; sel = null; S().coin(); return done(t('salvaged', { g: G, k: K })) }
      if (a === 'best') { const n = GR.bestGear(P); sel = null; if (n) S().clang(.4); return done() } if (a === 'plan') { GR.planStats(P); return done() } if (a === 'plan2') { GR.planSkills(P); return done() }
      if (a === 'reset') { if (!sure) { sure = true; return hero() } sure = false; const c = W.s.respec ? RESPEC : 0; if (!W.pay(c)) return hero(null, t('needGold', { g: c - W.s.gold })); W.s.respec++; W.save(); P.st = {}; P.sk = {}; P.path = null; g.ui.path(P); done(t('respecDone')) }
    });
  }

  // ---- smith ----
  const forge = f => {
    const d = $('dem'), g = game(); d.hidden = !f; $('hud').style.visibility = f ? 'hidden' : ''; if (!f) return; const { P, it, c, ch, tal } = f, ash = it.s ? 0 : Math.min(10, P.kor) * 4, no = P.gold < c.gold || P.koz < c.koz, [k, v] = GR.main(it), n = g.purse.s.tal;
    d.innerHTML = `<div class="yerler sekiz">${P.eq.map((x, i) => x ? tile(x, i, x === it) : `<span class="yer bos">${ico(i)}</span>`).join('')}</div><h2>${!it.s && P.kor ? t('ashen', { w: name(it) }) : name(it)}</h2>` + (it.p > 8 ? `<p>${t(it.s ? 'maxedItem' : 'maxed')}</p><div class="sat"><button class="btn alt" id="kapa">${t('back')}</button></div>`
      : `<div class="oran"><b>${pct(ch)}</b><span>${t('chance', { p: it.p + 1 })}${ash ? t('chanceAsh', { k: pct(ash) }) : ''}. ${t('chanceTip', { m: pct(15) })}</span></div><p>${t('nextVal', { s: t('st.' + k), a: val(k, v), p: it.p + 1, b: val(k, GR.main({ ...it, p: it.p + 1 })[1]) })}</p><p>${tal ? t('talRule', { p: it.p - 1 }) : it.p >= 4 ? it.s ? t('burnRuleItem', { p: it.p >> 1 }) : t('burnRule', { p: it.p >> 1, d: pct(8), c: pct(4) }) : t('safeRule')}</p>${it.p >= 4 ? `<button class="btn ${tal ? 'acik' : 'alt'} tam" id="tls" aria-pressed="${!!tal}" ${n ? '' : 'disabled'}>${t(tal ? 'talOn' : 'talOff', { n })}</button>` : ''}<p>${t('price', { g: c.gold, k: c.koz, G: P.gold, K: P.koz })}</p><div class="sat"><button class="btn alt" id="kapa">${t('cancel')}</button><button class="btn" id="bas1" ${no ? 'disabled' : ''}>${t(no ? 'short' : 'place')}</button></div>`);
    d.querySelectorAll('[data-s]').forEach(b => b.onclick = () => g.forge.pick(+b.dataset.s)); $('kapa').onclick = () => g.forge.close(); if ($('tls')) $('tls').onclick = () => g.forge.talisman(); if ($('bas1')) $('bas1').onclick = () => { if (g.forge.pay()) hits() };
  };
  // three hammer hits: tap when the ring meets the line
  const hits = () => {
    const d = $('dem'), g = game(); d.innerHTML = `<h2>${t('threeHits')}</h2><p>${t('threeSub')}</p><button id="rit" type="button"><u></u><i></i><b>${t('hit')}</b></button>`; const r = $('rit'), o = r.querySelector('i'), b = r.querySelector('b'); let n = 0, t0 = performance.now(), sum = 0, lock = false; const D = 950, sc = e => 2.7 - 2.3 * (e / D);
    const hit = q => { if (lock) return; lock = true; const p = q > .88 ? 5 : q > .6 ? 3 : q > .3 ? 1 : 0; sum += p; g.forge.blow(q); b.textContent = t(p === 5 ? 'perfect' : p === 3 ? 'good' : p ? 'ok' : 'miss'); setTimeout(() => { if (++n > 2) return cool(); lock = false; t0 = performance.now(); b.textContent = t('hit'); tik() }, 420) }, tik = () => { if (lock || !r.isConnected) return; const e = performance.now() - t0; o.style.transform = `scale(${Math.max(.2, sc(e))})`; e > D ? hit(0) : requestAnimationFrame(tik) };
    r.onpointerdown = e => { e.preventDefault(); hit(Math.max(0, 1 - Math.abs(sc(performance.now() - t0) - 1) * 1.5)) }; r.onkeydown = e => { if (!e.repeat && (e.key === ' ' || e.key === 'Enter')) { e.preventDefault(); r.onpointerdown(e) } }; r.focus({ preventScroll: true }); tik();
    const cool = () => { d.innerHTML = `<h2>${t('cooling')}</h2><p>${t('coolingSub', { p: pct(sum) })}</p>`; setTimeout(() => { if (!g.P) return; const P = g.P, it = P.eq[g.G.fs], o = it.p, w = !it.s, r = g.forge.result(sum), p = it.p; const [h, s] = r === 'ok' ? [t('success', { p }), t('successSub')] : r === 'tal' ? [t('talSaved'), t('talSavedSub', { o, p })] : r === 'burn' ? w ? [t('weaponBurned'), t('burnedSub', { o, p, k: P.kor })] : [t('itemBurned'), t('itemBurnedSub', { o, p })] : [t('noLuck'), t('noLuckSub')]; d.innerHTML = `<h2>${h}</h2><p>${s}</p><div class="sat"><button class="btn alt" id="kapa">${t('back')}</button><button class="btn" id="tekrar">${t('again')}</button></div>`; $('kapa').onclick = () => g.forge.close(); $('tekrar').onclick = () => g.forge.show() }, 1500) };
  };

  // ---- trader ----
  const trader = (note = '') => {
    const g = game(), P = g.P, d = $('dem'), c = GR.potCost(P.lvl), shut = () => { d.hidden = true; g.G.pause = false; $('hud').style.visibility = '' }; d.hidden = false; g.G.pause = true; g.G.hold = false; $('hud').style.visibility = 'hidden';
    d.innerHTML = `<h2>${t('trader')}</h2><p>${t('traderSub', { n: P.pot })}</p>${note ? `<p class="not">${note}</p>` : ''}<div class="sat">${[5, 20].map(n => `<button class="btn" data-n="${n}" ${P.gold < c * n ? 'disabled' : ''}>${t('buyPot', { n, g: c * n })}</button>`).join('')}</div><div class="sat"><button class="btn alt" id="kapa">${t('back')}</button><button class="btn alt" id="dpo">${t('openStore')}</button></div>`;
    d.querySelectorAll('[data-n]').forEach(b => b.onclick = () => { const n = +b.dataset.n; if (P.gold < c * n) return; P.gold -= c * n; P.pot = Math.min(99, P.pot + n); S().coin(); g.refresh(); g.save(); trader() }); $('kapa').onclick = shut; $('dpo').onclick = () => { shut(); store = true; hero('gear') };
  };
  return { hero, forge, trader, close, name, kind };
};
