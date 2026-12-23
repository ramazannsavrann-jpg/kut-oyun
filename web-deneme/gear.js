// Character rules without drawing: items, stats, skills, paths. The same tables move to Unity and to the server later.
export const SLOTS = ['weapon', 'helmet', 'armor', 'gloves', 'boots', 'belt', 'neck', 'ring'];
export const RAR = [{ c: '#a89a92', m: 1, n: 0 }, { c: '#69b556', m: 1.12, n: 1 }, { c: '#4a9fe0', m: 1.26, n: 2 }, { c: '#b272f5', m: 1.42, n: 3 }];
export const TIER = [1, 5, 10, 16, 23, 31]; // level each tier needs
// main value of each slot: [stat, first tier, added per tier]
const MAIN = { weapon: ['atk', 2, 5.5], helmet: ['def', 3, 3], armor: ['def', 5, 5], gloves: ['atk', 1, 1.6], boots: ['def', 2, 2.2], belt: ['hp', 14, 17], neck: ['skill', 3, 1.6], ring: ['crit', 1.5, .8] };
const EXTRA = { atk: [1, 1.2], def: [1.5, 1.6], hp: [8, 10], crit: [1, .4], skill: [1.5, .8], speed: [1, .4], leech: [.5, .2], xp: [2, .8], silver: [3, 1.2] };
export const PERCENT = ['crit', 'skill', 'speed', 'leech', 'xp', 'silver'];
const rnd = Math.random, r1 = x => Math.round(x * 10) / 10;
let uid = Date.now() % 1e9;
export const tierOf = lv => { let t = 0; TIER.forEach((l, i) => { if (lv >= l) t = i }); return t };
export const make = (s, t, r = 0, p = 0) => { const x = [], ks = Object.keys(EXTRA); while (x.length < RAR[r].n) { const k = ks[rnd() * ks.length | 0]; if (!x.some(e => e[0] === k)) x.push([k, r1((EXTRA[k][0] + EXTRA[k][1] * t) * (.8 + rnd() * .45))]) } return { i: ++uid, s, t, r, p, x } };
export const drop = (lv, luck = 0) => { let t = tierOf(lv); if (t && rnd() < .25) t--; const q = rnd() * 100 - luck; return make(rnd() * 8 | 0, t, q < 1.2 ? 3 : q < 8 ? 2 : q < 36 ? 1 : 0) };
export const main = it => { const [k, a, b] = MAIN[SLOTS[it.s]]; return [k, r1((a + b * it.t) * RAR[it.r].m * (1 + it.p * .1))] };
export const lines = it => [main(it), ...it.x];
const WORTH = { atk: 6, def: 3.2, hp: .55, crit: 9, skill: 5, speed: 5, leech: 14, xp: 2, silver: 1 };
export const score = it => it ? Math.round(lines(it).reduce((s, [k, v]) => s + v * WORTH[k], 0) + (it.s ? 0 : it.p * 14)) : 0;
export const salvage = it => ({ gold: Math.round((5 + it.t * 7) * (1 + it.r * .8) + it.p * 6), koz: it.r > 1 ? it.r - 1 : 0 });

export const potCost = lvl => 8 + lvl * 2;

// ---- stats: 3 points each level ----
export const STATS = ['m', 'v', 'a', 's'], PASSIVE = ['p1', 'p2', 'p3'], RANK = 5, PATH_LV = 20;
export const PATHS = { alp: ['guard', 'blade'], kam: ['beast', 'storm'], avci: ['falcon', 'sniper'], ocakli: ['lava', 'rune'] };
const PATH = { guard: { hpP: 20, defP: 20 }, blade: { dmg: 12, crit: 6 }, beast: { skill: 15 }, storm: { dmg: 12 }, falcon: { speed: 8, skill: 10 }, sniper: { crit: 10, cd: .25 }, lava: { dmg: 10, skill: 8 }, rune: { defP: 15, hpP: 10 } };
export const free = P => ({ st: (P.lvl - 1) * 3 - STATS.reduce((s, k) => s + (P.st[k] || 0), 0), sk: P.lvl - 1 - Object.values(P.sk).reduce((s, v) => s + v, 0) });
export const total = P => {
  const g = { atk: 0, def: 0, hp: 0, crit: 0, skill: 0, speed: 0, leech: 0, xp: 0, silver: 0 }; for (const it of P.eq) if (it) for (const [k, v] of lines(it)) g[k] += v;
  const { m = 0, v = 0, a = 0, s = 0 } = P.st, k = P.sk, q = PATH[P.path] || {}, r = x => k[x] || 0;
  return { atk: g.atk, dmg: (1 + m * .009) * (1 + (q.dmg || 0) / 100), def: g.def * (1 + r('p1') * .05 + (q.defP || 0) / 100), hp: g.hp, hpP: 1 + v * .016 + r('p1') * .03 + (q.hpP || 0) / 100, crit: 13 + a * .3 + g.crit + (q.crit || 0), critX: 1.8 + (q.cd || 0), skill: 1 + s * .015 + (g.skill + (q.skill || 0)) / 100, speed: 1 + Math.min(.35, a * .0015 + (g.speed + (q.speed || 0)) / 100 + r('p3') * .015), rate: 1 - Math.min(.3, a * .0025), cool: 1 - Math.min(.25, s * .002), leech: g.leech + r('p2'), dash: 1 - r('p3') * .08, xp: 1 + g.xp / 100, silver: 1 + g.silver / 100 };
};
export const rankK = (P, k) => 1 + (P.sk[k] || 0) * .14, rankCd = (P, k) => 1 - (P.sk[k] || 0) * .04;
export const strength = (P, atkClass, hp) => { const d = total(P); return Math.round(((8 + P.lvl * 2.3 + d.atk) * (1 + P.eq[0].p * .17) * (1 + Math.min(10, P.kor) * .08) * atkClass * d.dmg * (1 + d.crit / 100 * (d.critX - 1))) * 7 + hp * .7 + d.def * 6 + (d.skill - 1) * 300) };

// ---- fresh hero and old saves ----
export const equipNew = plus => [make(0, 0, 0, plus || 0), null, make(2, 0, 0), null, make(4, 0, 0), null, null, null];
export const heal = P => { P.eq ??= equipNew(P.plus); P.bag ??= []; P.st ??= {}; P.sk ??= {}; P.path ??= null; P.pot ??= 5; P.glory ??= 0; P.won ??= 0; P.lost ??= 0; for (const it of [...P.eq, ...P.bag]) if (it && it.i > uid) uid = it.i; return P };

// ---- helpers behind the "recommended" buttons ----
const PLAN = { alp: ['m', 'v', 'm', 'v', 'a'], kam: ['s', 'm', 's', 'v'], avci: ['m', 'a', 'm', 'a', 'v'], ocakli: ['m', 'v', 'm', 's'] };
export const bestGear = P => { let n = 0; for (let s = 0; s < 8; s++) { const l = P.bag.filter(b => b.s === s && P.lvl >= TIER[b.t]).sort((a, b) => score(b) - score(a))[0]; if (l && score(l) > score(P.eq[s])) { wear(P, l); n++ } } return n };
export const wear = (P, it) => { const o = P.eq[it.s]; P.bag.splice(P.bag.indexOf(it), 1); P.eq[it.s] = it; if (o) P.bag.push(o) };
export const planStats = P => { const l = PLAN[P.cls]; let n = STATS.reduce((s, k) => s + (P.st[k] || 0), 0); while (free(P).st > 0) { const k = l[n++ % l.length]; P.st[k] = (P.st[k] || 0) + 1 } };
export const planSkills = P => { const l = ['s1', 's2', ...(P.path ? ['s3'] : []), 'p1', 'p2', 'p3']; while (free(P).sk > 0) { const k = l.filter(x => (P.sk[x] || 0) < RANK).sort((a, b) => (P.sk[a] || 0) - (P.sk[b] || 0))[0]; if (!k) break; P.sk[k] = (P.sk[k] || 0) + 1 } };
export const weak = P => P.bag.filter(b => b.r < 2 && score(b) <= score(P.eq[b.s]) && b.p < 4);

// armour tier changes the metal and leather of the model
export const METAL = [null, ['#b27d49', '#6b4a31', '#6a4326'], ['#6d93c0', '#324a6c', '#2b3753'], ['#dccb96', '#8d7038', '#7a5c30'], ['#73404f', '#33202b', '#3a1c24'], ['#dfeaf0', '#7fb2c6', '#48656f']];
export const metalDye = t => { const m = METAL[t]; if (!m) return {}; return { '#7d929c': m[0], '#90a4ac': m[0], '#8fa3ab': m[0], '#46525a': m[1], '#5e6c74': m[0], '#56636b': m[1], '#5b3625': m[2] } };
