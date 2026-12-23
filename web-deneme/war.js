// Vein War: two clans of eight fight over the vein in the middle of the camp. Everyone fights with equal power.
// Rules live here; drawing, sound and the hero's own skills come from game.js through X.
import { seats } from './seats.js';
export const GOAL = 100, TIME = 240, RING = 6.6, MID = [0, 2], BASE = [[-27, 5], [27, 5]], WAVE = 8;
export const COLOR = { t: '#25b3ab', b: '#4a86e8', y: '#e8b429', g: '#5fb548', r: '#e04a38' };
const FOES = ['Iron Crows', 'Night Caravan', 'Salt Riders', 'Black Pines', 'Ash Banner', 'Red Hollow'];
const NAMES = [['Borte', 'Tomris07', 'IronFist', 'Moonveil', 'Kursad34', 'Mistral', 'Asena'], ['Vexx', 'Karga', 'DoomBell', 'Ylva', 'Reyhan', 'Ghost41', 'Orkun', 'Nyx']];
// everyone gets two healers at most and a balanced front line
const LINE = [['alp', 'avci', 'ocakli', 'kam', 'alp', 'avci', 'kam'], ['alp', 'avci', 'ocakli', 'kam', 'alp', 'avci', 'kam', 'ocakli']];
export const TITLES = [0, 60, 180, 400, 800, 1500];
export const titleOf = glory => { let n = 0; TITLES.forEach((g, i) => { if (glory >= g) n = i }); return n };

export const war = X => {
  const { G, T, sc, CLS, big, R, wrap, clamp, gy, ring, beam, burst, warn, num, say, sfx, place, step, shoot, strike, heal, power, blob, later, ui, t } = X;
  let A = null, flags = null, S = null;
  // az oyunculu tarafın botları biraz daha sıkı vurur
  const force = f => f.skill * (f.id ? 1 : 1 + .06 * S.short(f.team));
  // düşmanın gücü: unvanla ve kahramanın seviyesiyle artar
  const EDGE = P => 1.05 + .035 * titleOf(P.glory || 0) + .004 * Math.min(12, P.lvl - 1) + .012 * clamp(P.lvl - 13, 0, 18);
  const D = (a, b) => Math.hypot(a.x - b.x, a.z - b.z), me = () => X.P, inRing = f => Math.hypot(f.x - MID[0], f.z - MID[1]) < RING, all = () => [me(), ...A.army], side = k => all().filter(f => (f.er ? f.team : 0) === k && !f.dead), foes = f => side(1 - (f.er ? f.team : 0));
  const size = f => f.max || 1;

  // ---- setup ----
  const start = (clan, color) => {
    const P = me(), M = P.max; A = { M, clan, color, foe: FOES[Math.random() * FOES.length | 0], score: [0, 0], t: TIME, army: [], own: 0, stat: new Map(), over: 0, mark: null, rally: 0, tick: 0 }; 
    A.path = [X.field(...MID), X.field(...BASE[0]), X.field(...BASE[1])]; A.stat.set(P, { k: 0, d: 0, dmg: 0, heal: 0 });
    S = seats([0, 1].map(k => [...NAMES[k].map((n, i) => [n, LINE[k][i]]), ...(k ? [] : [['Demirhan', P.cls]])])); S.join({ id: P.id, name: P.name, cls: P.cls }, { team: 0, rank: s => s.i === 7 ? 9 : 0 }); for (const s of S.list) if (s.id !== P.id) fighter(s);
    home(P); P.rot = Math.PI / 2; P.hp = P.max; P.wpot = 3; props(true); return A;
  };
  const fighter = s => { const P = me(), team = s.team, cls = s.cls, max = Math.round(A.M * Math.sqrt(CLS[cls].hp / 130)), m = X.light(cls, 'war_' + (team ? 'r' : A.color)), f = { er: 1, k: 'er', seat: s, id: s.id, team, cls, i: s.i % 8, name: s.name, m, D: { spd: 5.4, h: 1.95 }, r: .45, hp: max, max, lv: P.lvl, x: 0, z: 0, y: 0, rot: 0, ph: R(0, 6), act: 0, mv: 0, cd: R(0, 1), sk: R(3, 9), th: 0, kc: 0, stun: 0, mark: 0, born: 1, by: new Set(), hitT: 0, skill: R(.88, 1.12) * (team ? EDGE(P) : 1), pos: [R(-3.8, 3.8), R(-3.4, 3.4)], ld: 99, side: s.i % 2 ? 1 : -1 }; Object.defineProperty(f, 'ad', { get: () => f.name }); m.g.add(f.bl = blob(.55)); sc.add(m.g); A.army.push(f); A.stat.set(f, { k: 0, d: 0, dmg: 0, heal: 0 }); home(f); return f };
  // savaş sürerken gelen oyuncu bir botun yerini alır, kendi üssünden başlar; çıkınca yerine bot döner
  const swap = r => { const o = A.army.find(f => f.seat === r.seat); if (o) { if (!o.dead) { beam(o.x, o.z, '#6ff5e2'); burst(o.x, o.y + 1, o.z, 18, '#6ff5e2', 2, 5, .8) } o.dead = 1; sc.remove(o.m.g); A.army.splice(A.army.indexOf(o), 1); A.stat.delete(o); if (A.mark === o) A.mark = null; for (const f of A.army) { if (f.t === o) f.t = null; f.by.delete(o) } } const f = fighter(r.seat); if (r.twin) { const q = A.army.find(g => g.seat === r.twin); if (q) q.name = r.twin.name } beam(f.x, f.z, '#ffd76a'); X.foes(); ui.warOn(A, me()); return f };
  const join = who => { if (!A || A.over) return null; const r = S.join(who, { rank: s => { const f = A.army.find(q => q.seat === s); return (f?.dead ? 3 : 0) + (s.cls === who.cls ? 2 : 0) } }); if (!r) return null; swap(r); say('', t('joined', { n: who.name, b: r.out.name }), 'k' + r.seat.team); return r };
  const leave = id => { if (!A || A.over || id === me().id) return null; const r = S.leave(id); if (!r) return null; swap(r); say('', t('leftTown', { n: r.out.name, b: r.seat.name }), 'k' + r.seat.team); return r };
  const home = f => { const k = f.er ? f.team : 0, [bx, bz] = BASE[k]; place(f, bx + R(-2.2, 2.2), bz + R(-3, 3)); f.rot = k ? -Math.PI / 2 : Math.PI / 2; f.kx = f.kz = 0 };
  // banners at both bases and the circle in the middle
  const props = on => {
    if (!flags) { flags = new T.Group(); const pole = new T.CylinderGeometry(.07, .09, 5, 6).translate(0, 2.5, 0), cloth = new T.PlaneGeometry(1.5, 2.6, 4, 1).translate(.8, 3.6, 0), wood = new T.MeshLambertMaterial({ color: '#5b3625' }); flags.cloth = [0, 1].map(k => { const g = new T.Group(), mat = new T.MeshLambertMaterial({ side: T.DoubleSide, emissiveIntensity: .25 }); for (const dz of [-3.6, 3.6]) { const p = new T.Mesh(pole, wood), c = new T.Mesh(cloth, mat); p.position.set(0, 0, dz); c.position.copy(p.position); c.rotation.y = -Math.PI / 2; g.add(p, c) } g.position.set(BASE[k][0] + (k ? 2.6 : -2.6), gy(...BASE[k]), BASE[k][1]); flags.add(g); return mat }); const rg = new T.RingGeometry(RING - .28, RING, 64).rotateX(-Math.PI / 2), dg = new T.CircleGeometry(RING - .28, 48).rotateX(-Math.PI / 2); flags.ring = new T.Mesh(rg, new T.MeshBasicMaterial({ transparent: true, opacity: .9, depthWrite: false, side: T.DoubleSide })); flags.disc = new T.Mesh(dg, new T.MeshBasicMaterial({ transparent: true, opacity: .1, depthWrite: false })); flags.ring.position.set(MID[0], .34, MID[1]); flags.disc.position.set(MID[0], .32, MID[1]); flags.add(flags.ring, flags.disc); flags.vein = X.vein(); flags.vein.scale.setScalar(.8); flags.vein.position.set(MID[0], .24, MID[1]); flags.add(flags.vein); sc.add(flags) }
    flags.visible = on; if (on) [A.color, 'r'].forEach((c, k) => { flags.cloth[k].color.set(COLOR[c]); flags.cloth[k].emissive.set(COLOR[c]) });
  };
  const stop = () => { if (!A) return; for (const f of A.army) sc.remove(f.m.g); A = null; props(false) };

  // ---- damage between fighters ----
  const stat = f => A.stat.get(f) || {};
  const hit = (v, d, src, o = {}) => {
    if (!A || A.over || !v || v.dead) return;
    if (v === me()) { if (o.stun && !(v.inv > 0)) v.slow = Math.max(v.slow || 0, o.stun); stat(src).dmg += d; strike(d, src.name, src); return }
    d = Math.max(1, Math.round(d * R(.9, 1.1))); v.hp -= d; v.hitT = .12; v.by.add(src); stat(src).dmg += d; if (o.stun) v.stun = Math.max(v.stun, o.stun); if (o.kb) { const a = Math.atan2(v.x - src.x, v.z - src.z); v.kx = Math.sin(a) * o.kb; v.kz = Math.cos(a) * o.kb } if (Math.random() < .5) burst(v.x, v.y + 1, v.z, 3, '#ffe9c0', 3, 2, .3); if (v.hp <= 0) kill(v, src);
  };
  // waves: the clan that is behind returns faster, so a lead is never safe
  const back = w => { const gap = A.score[1 - w] - A.score[w], p = gap > 12 ? 5 : gap < -12 ? 11 : WAVE; return p - (TIME - A.t) % p + 2.5 };
  const kill = (v, src) => {
    if (!A || v.dead) return; const w = v.er ? v.team : 0; v.hp = 0; v.rt = back(w); v.dead = v.er ? 1 : v.rt; v.out = 0; v.t = null; stat(v).d++; stat(src).k++; for (const h of v.by || []) if (h !== src && A.stat.has(h)) stat(h).a = (stat(h).a || 0) + 1; v.by?.clear?.(); if (!A.over) A.score[1 - w] = Math.min(GOAL, A.score[1 - w] + 2);
    say('', t('took', { a: src.name, b: v.name }), 'k' + (1 - w)); burst(v.x, v.y + .8, v.z, 18, COLOR[w ? 'r' : A.color], 4, 5, .7); if (src === me()) { sfx.coin(); num(v.x, v.y + 2.4, v.z, t('tookPt'), '#ffd76a', 20) } if (A.mark === v) A.mark = null;
  };
  const revive = f => { f.dead = 0; f.hp = f.max; f.stun = 0; f.fled = 0; home(f); beam(f.x, f.z, COLOR[f.team ? 'r' : A.color]) };

  // ---- fighters ----
  const mend = f => { let b = null, v = .72; for (const a of side(f.team)) { const k = a.hp / size(a); if (k < v && D(a, f) < 10) { v = k; b = a } } if (!b) return false; const q = A.M * .3; f.act = .4; beam(b.x, b.z, '#6ff5e2'); if (b === me()) heal(q); else { const h = Math.min(q, b.max - b.hp); b.hp += h } stat(f).heal += q; if (b === me() && Math.random() < .4) say(f.name, t('healed')); return true };
  const special = (f, v, d) => {
    const M = A.M * force(f), col = COLOR[f.team ? 'r' : A.color];
    if (f.cls === 'alp') { if (d > 3) return; f.sk = R(9, 12); f.act = .4; ring(f.x, f.z, 3, col, .4); hit(v, M * .1, f, { stun: .9, kb: 6 }) }
    else if (f.cls === 'ocakli') { if (d > 3.6) return; f.sk = R(10, 13); const x = v.x, z = v.z; f.act = .4; warn(x, z, 3.2, .55, f.team ? '#ff3a1a' : '#ffd76a', () => { if (!A || f.dead) return; ring(x, z, 3.4, '#ff9a3a', .4); if (Math.hypot(me().x - x, me().z - z) < 14) sfx.slam(); for (const q of foes(f)) if (Math.hypot(q.x - x, q.z - z) < 3.3) hit(q, M * .14, f, { kb: 6, stun: .4 }) }) }
    else if (f.cls === 'avci') { f.sk = R(12, 15); const x = v.x, z = v.z; f.act = .4; warn(x, z, 3, .9, f.team ? '#ff3a1a' : '#ffd76a', () => { if (!A) return; for (let n = 0; n < 3; n++) later(n * .3, () => { if (!A) return; for (let i = 0; i < 3; i++) burst(x + R(-2, 2), gy(x, z) + .3, z + R(-2, 2), 3, '#ffe9c0', 2, 2, .3); for (const q of foes(f)) if (Math.hypot(q.x - x, q.z - z) < 3.1) hit(q, M * .055, f) }) }) }
    else f.sk = mend(f) ? R(7, 9) : 1.5;
  };
  const choose = f => {
    let b = null, s = 1e9; const chasers = A.army.filter(o => o.team === 1 && o.t === me()).length; for (const e of foes(f)) { let v = D(e, f) + e.hp / size(e) * 5 + (inRing(e) ? -2 : 1.5) + (e === f.t ? -2 : 0) + (e.cls === 'kam' ? -1 : 0); if (!f.team && A.mark === e) v -= 14; if (e === me() && f.t !== e && chasers > 2) v += 9; if (v < s) { s = v; b = e } } return b;
  };
  const think = (f, dt) => {
    f.cd -= dt; f.sk -= dt; f.kc -= dt; f.mark -= dt; f.act = Math.max(0, f.act - dt); f.hitT = Math.max(0, f.hitT - dt); if (f.dead) { f.out += dt; f.mv = 0; if ((f.rt -= dt) <= 0) revive(f); return }
    if (f.kx || f.kz) { step(f, f.kx * dt, f.kz * dt, big, 1); f.kx *= 1 - Math.min(1, dt * 7); f.kz *= 1 - Math.min(1, dt * 7) } f.mv = 0; if (f.stun > 0) { f.stun -= dt; return }
    if ((f.th -= dt) < 0 || !f.t || f.t.dead) { f.th = R(.4, .9); f.t = choose(f) }
    const C = CLS[f.cls], P = me(), v = f.t, d = v ? D(v, f) - .45 : 99, home1 = BASE[f.team], rallied = !f.team && A.rally > 0 && !P.dead; let gx, gz, face = null, spd = f.D.spd;
    // hurt fighters fall back towards their side for a moment, then return
    if (f.hp / f.max < .28 && !f.fled) { f.fled = 1; f.run = R(1.8, 3) } if (f.hp / f.max > .6) f.fled = 0;
    if (f.run > 0) { f.run -= dt; gx = home1[0]; gz = home1[1]; spd *= 1.12 }
    else if (rallied && D(P, f) > 5 + f.i * .3) { gx = P.x; gz = P.z }
    else if (v && d < (rallied ? 9 : 13)) {
      const reach = C.melee ? 1.5 : 7.6 + f.i % 3 * .5; face = v;
      if (!C.melee && f.kc < 0 && foes(f).some(e => CLS[e.cls || P.cls].melee && D(e, f) < 3.2)) { f.kc = R(3.5, 5); f.kite = .9 }
      if (f.kite > 0) { f.kite -= dt; gx = f.x * 2 - v.x; gz = f.z * 2 - v.z; face = null }
      else if (d > reach) { gx = v.x; gz = v.z }
      else { if (f.sk < 0) special(f, v, d); if (f.cd < 0) { f.cd = C.rate * 1.55; f.act = .4; const p = A.M * .067 * Math.pow(C.atk, .7) * force(f); C.melee ? later(.16, () => { if (A && !f.dead && D(v, f) < 3.4) hit(v, p, f, { kb: 1 }) }) : shoot(f, v, p * .92, f.cls === 'avci' ? 'ok' : 'ruh') } if (C.melee && Math.random() < dt * .5) { f.str = R(-1, 1) } if (f.str) { const a = Math.atan2(v.x - f.x, v.z - f.z) + Math.PI / 2; step(f, Math.sin(a) * f.str * dt, Math.cos(a) * f.str * dt, big, 1) } }
    } else if (!inRing(f) || Math.hypot(f.x - MID[0] - f.pos[0], f.z - MID[1] - f.pos[1]) > 1.2) { gx = MID[0] + f.pos[0]; gz = MID[1] + f.pos[1] }
    if (gx !== undefined) {
      let ax = gx, az = gz; const far = Math.hypot(gx - f.x, gz - f.z); if (far > 9) { const w = X.down(A.path[f.run > 0 ? 1 + f.team : 0], f.x, f.z); if (w && !(rallied && far < 16)) [ax, az] = w }
      const a = Math.atan2(ax - f.x, az - f.z); f.rot += wrap(a - f.rot) * Math.min(1, dt * 10); f.mv = 1; const ox = f.x, oz = f.z; step(f, Math.sin(f.rot) * spd * dt, Math.cos(f.rot) * spd * dt, X.solids, 1); f.stuck = Math.hypot(f.x - ox, f.z - oz) < spd * dt * .4 ? (f.stuck || 0) + dt : 0; if (f.stuck > .3) step(f, Math.cos(f.rot) * spd * dt * 1.4 * f.side, -Math.sin(f.rot) * spd * dt * 1.4 * f.side, X.solids, 1); if (f.stuck > 1.2) { f.side = -f.side; f.stuck = .31 }
    }
    if (face) f.rot += wrap(Math.atan2(face.x - f.x, face.z - f.z) - f.rot) * Math.min(1, dt * 12);
    for (const o of A.army) if (o !== f && !o.dead) { const dx = f.x - o.x, dz = f.z - o.z, q = Math.hypot(dx, dz); if (q < .85 && q > .01) { f.x += dx / q * dt * 2.4; f.z += dz / q * dt * 2.4 } }
  };

  // ---- the war itself ----
  const tick = dt => {
    if (!A) return; for (const f of A.army) think(f, dt); if (A.over) { if ((A.over -= dt) <= 0) { A.over = 1e9; ui.warEnd(result()) } return }
    A.t -= dt; A.rally -= dt; const n = [side(0).filter(inRing).length, side(1).filter(inRing).length], k = n[0] > n[1] ? 0 : n[1] > n[0] ? 1 : -1; if (k >= 0) { A.score[k] = Math.min(GOAL, A.score[k] + dt * (.35 + .06 * Math.min(4, n[k] - n[1 - k]))); if (A.own !== k + 1) { A.own = k + 1; say('', t(k ? 'ringFoe' : 'ringOurs'), 'k' + k); if (!k) sfx.level() } } else A.own = n[0] ? A.own : 0;
    A.n = n; if (A.score[0] >= GOAL || A.score[1] >= GOAL || A.t <= 0) end(); if ((A.tick -= dt) < 0) { A.tick = .15; ui.war(A, me()) } if (Math.random() < dt * .05) { const l = side(0).filter(f => f.er); if (l.length) say(l[Math.random() * l.length | 0].name, t('warTalk')[Math.random() * t('warTalk').length | 0]) }
  };
  const end = () => { A.win = A.score[0] > A.score[1] || (A.score[0] === A.score[1] && side(0).length >= side(1).length); A.over = 2.6; G.hold = false; ui.big(t(A.win ? 'won' : 'lost'), t('scoreLine', { a: Math.floor(A.score[0]), b: Math.floor(A.score[1]) })); A.win ? (sfx.win(), sfx.level()) : sfx.break(); const c = COLOR[A.win ? A.color : 'r']; for (let i = 0; i < 6; i++) later(i * .2, () => beam(MID[0] + Math.sin(i * 1.047) * RING, MID[1] + Math.cos(i * 1.047) * RING, c)); ui.war(A, me()) };
  const result = () => { const row = f => ({ me: f === me(), name: f.name, cls: f.cls, team: f.er ? f.team : 0, ...stat(f) }), l = all().map(row), val = r => r.k * 3 + (r.a || 0) + r.dmg / A.M * 2 + r.heal / A.M * 2; l.forEach(r => r.val = val(r)); l.sort((a, b) => b.val - a.val); return { win: A.win, score: A.score.map(Math.floor), clan: A.clan, foe: A.foe, color: A.color, rows: l, mvp: l.find(r => r.team === (A.win ? 0 : 1)) } };
  const setMark = v => { if (!A || A.over) return; if (!v || v.dead || !v.er) return ui.toast(t('noTarget'), ''); A.mark = A.mark === v ? null : v; if (A.mark) { sfx.tick(); say(me().name, t('focus', { n: v.name }), 'k0'); const l = side(0).filter(f => f.er); if (l.length) later(.7, () => say(l[Math.random() * l.length | 0].name, t('onIt'))) } };
  const rally = () => { if (!A || A.over || A.t > (A.next ?? 1e9)) return; A.rally = 7; A.next = A.t - 18; sfx.drum(); ring(me().x, me().z, 9, COLOR[A.color], .8); say(me().name, t('toMe'), 'k0') };
  // the hero as the test player: average skill, used only for balancing
  const pilot = dt => { const P = me(); if (P.dead) return; const l = foes(P), v = l.sort((a, b) => D(a, P) + a.hp / a.max * 4 - D(b, P) - b.hp / b.max * 4)[0]; if (v && D(v, P) < 13) { P.lock = v; X.fight(dt, v); if (P.hp < P.max * .5) X.drink(); if (Math.random() < dt * .25) X.dash() } else if (!inRing(P)) X.walk(dt, MID[0] + 2, MID[1] + 1.5, 1) };
  const paint = tt => { if (!A || !flags) return; const c = A.own ? COLOR[A.own === 1 ? A.color : 'r'] : '#fff0d0'; flags.ring.material.color.set(c); flags.disc.material.color.set(c); flags.disc.material.opacity = .1 + Math.sin(tt * 3) * .04; flags.cloth && flags.children.forEach((g, i) => { if (i < 2) g.children.forEach((m, j) => { if (j % 2) m.rotation.y = -Math.PI / 2 + Math.sin(tt * 2 + i + j) * .16 }) }) };
  return { join, leave, get seats() { return S }, start, stop, tick, hit, kill, back, home, mark: setMark, rally, pilot, paint, end, side, get A() { return A } };
};
