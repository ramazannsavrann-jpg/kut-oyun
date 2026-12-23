// Shop rules without any drawing: catalog, wallet, season pass. The same data moves to Unity later.
// Weapons, + levels and forge chance are never sold. Premium speeds up progress; the talisman only softens a failed forge and also drops in play.
import { T } from './kit.js';

export const PACKS = [{ id: 'gold_100', usd: .99, gold: 100 }, { id: 'gold_550', usd: 4.99, gold: 550, more: 10 }, { id: 'gold_1200', usd: 9.99, gold: 1200, more: 20 }, { id: 'gold_2600', usd: 19.99, gold: 2600, more: 30 }, { id: 'gold_7000', usd: 49.99, gold: 7000, more: 40 }];
export const STARTER = { id: 'starter', usd: 2.99, gold: 300, items: ['raider', 'ngold'], once: 1 }, PASS = { id: 'season_pass', usd: 5.99, once: 1 };
export const PREMIUM = { id: 'premium', usd: 4.99, days: 30 }, FUND = { id: 'fund', usd: 9.99, once: 1, at: [[5, 200], [10, 300], [15, 400], [20, 500], [30, 700], [40, 900]] };
export const PERKS = [{ id: 'tal', gold: 60, week: 5 }, { id: 'bag', gold: 150, max: 3 }, { id: 'depo', gold: 150, max: 3 }];
export const RESPEC = 80, RENAME = 120, HUNT = [3600, 14400]; // automatic hunt seconds a day: free, premium
export const ITEMS = [
  { id: 'raven', k: 'outfit', gold: 450, a: '#262433', b: '#46557a', t: '#c3ccd6' }, { id: 'sea', k: 'outfit', gold: 450, a: '#1c5688', b: '#d9ceb2', t: '#e2b24a' }, { id: 'rose', k: 'outfit', gold: 450, a: '#b04a70', b: '#5d3a72', t: '#f3cda6' }, { id: 'khan', k: 'outfit', gold: 900, a: '#ece2ca', b: '#8d1f2b', t: '#ffc62e' }, { id: 'raider', k: 'outfit', starter: 1, a: '#2f6240', b: '#8a5228', t: '#e09a3e' },
  { id: 'gfire', k: 'glow', gold: 250, a: '#ff7a1c' }, { id: 'gfrost', k: 'glow', gold: 250, a: '#8fd8ff' }, { id: 'gspirit', k: 'glow', gold: 250, a: '#b06bff' },
  { id: 'pup', k: 'pet', gold: 700, a: '#e8742a', b: '#ffd061' }, { id: 'frostpup', k: 'pet', gold: 700, a: '#9fc6e0', b: '#ffffff' }, { id: 'shard', k: 'pet', pass: 10, a: '#736f88', b: '#ffb52e' },
  { id: 'war_t', k: 'war', a: '#1c9a93', b: '#124a55', t: '#ffd061' }, { id: 'war_b', k: 'war', a: '#2f6fd0', b: '#1b2f5c', t: '#e8eef6' }, { id: 'war_y', k: 'war', a: '#e0a51c', b: '#5c3b14', t: '#fff0c8' }, { id: 'war_g', k: 'war', a: '#469a3c', b: '#1f4526', t: '#ffe08a' }, { id: 'war_r', k: 'war', a: '#c92f22', b: '#3a1420', t: '#2b2026' },
  { id: 'nturq', k: 'name', gold: 100, a: '#6ff5e2' }, { id: 'ngold', k: 'name', gold: 100, a: '#ffcf4a' },
];
export const item = id => ITEMS.find(i => i.id === id), KINDS = ['outfit', 'glow', 'pet', 'name'];
// season pass: 10 levels, number = gold, text = item
export const STEP = 250, FREE = [10, 0, 10, 0, 20, 0, 20, 0, 20, 'nturq'], PAID = [50, 'gfrost', 50, 'nturq', 50, 'sea', 50, 50, 50, 'shard'];
const SP = { wolf: 3, boz: 5, yonga: 5, vein: 8, konco: 80, yurek: 20, quest: 20, forge: 4, night: 150, warWin: 80, warLoss: 35 };

const KEY = 'kut1-kese', empty = () => ({ gold: 0, own: [], wear: {}, sp: 0, pass: false, starter: false, free: 0, paid: 0, log: [], tal: 1, talW: null, bag: 0, depo: 0, store: [], prem: 0, fund: false, fundN: 0, respec: 0, hunt: null, clan: { name: '', color: 't' } });
export const wallet = () => {
  let w = empty(); try { w = { ...w, ...JSON.parse(localStorage.getItem(KEY)) } } catch { }
  const save = () => { try { localStorage.setItem(KEY, JSON.stringify(w)) } catch { } };
  const give = r => { if (typeof r === 'number') w.gold += r; else if (r && !w.own.includes(r)) w.own.push(r) };
  const level = () => Math.min(10, Math.floor(w.sp / STEP));
  // hands out every reward that is due; returns what was new
  const claim = () => { const out = [], n = level(); while (w.free < n) { const r = FREE[w.free++]; if (r) { if (typeof r === 'string' && w.own.includes(r)) continue; give(r); out.push(r) } } while (w.pass && w.paid < n) { const r = PAID[w.paid++]; if (typeof r === 'string' && w.own.includes(r)) { w.gold += 50; out.push(50) } else { give(r); out.push(r) } } save(); return out };
  return {
    get s() { return w }, level, claim, save,
    owns: id => w.own.includes(id),
    points(why) { const a = level(); w.sp = Math.min(STEP * 10, w.sp + (SP[why] || 0)); const got = claim(); return { add: SP[why] || 0, up: level() > a ? level() : 0, got } },
    unlock(id) { const i = item(id); if (!i?.gold || w.own.includes(id) || w.gold < i.gold) return false; w.gold -= i.gold; w.own.push(id); w.wear[i.k] = id; save(); return true },
    wear(id) { const i = item(id); if (!w.own.includes(id)) return; w.wear[i.k] = w.wear[i.k] === id ? null : id; save() },
    // stands in for the App Store payment; the real game grants only after the server checks Apple's receipt
    buy(id) { const p = [...PACKS, STARTER, PASS, PREMIUM, FUND].find(x => x.id === id); if (!p || (p.id === 'fund' && w.fund) || (p.id === 'starter' && w.starter) || (p.id === 'season_pass' && w.pass)) return false; w.log.push({ id, usd: p.usd }); if (p.gold) w.gold += p.gold; p.items?.forEach(give); if (id === 'starter') { w.starter = true; w.wear.outfit = 'raider'; w.wear.name = 'ngold' } if (id === 'season_pass') w.pass = true; if (id === 'premium') w.prem = Math.max(Date.now(), w.prem) + PREMIUM.days * 864e5; if (id === 'fund') w.fund = true; save(); return { got: claim() } },
    get premium() { return w.prem > Date.now() }, bagSize() { return 24 + w.bag * 10 + (this.premium ? 12 : 0) }, storeSize: () => 30 + w.depo * 10,
    // talismans left to buy this week
    weekLeft() { const k = Math.floor(Date.now() / 6048e5); if (w.talW?.k !== k) w.talW = { k, n: 0 }; return PERKS[0].week - w.talW.n },
    perk(id) { const p = PERKS.find(x => x.id === id); if (w.gold < p.gold || (p.max && w[id] >= p.max) || (p.week && this.weekLeft() < 1)) return false; w.gold -= p.gold; w[id]++; if (p.week) w.talW.n++; save(); return true },
    pay(n) { if (w.gold < n) return false; w.gold -= n; save(); return true },
    fund(lv) { let n = 0; if (w.fund) while (w.fundN < FUND.at.length && lv >= FUND.at[w.fundN][0]) n += FUND.at[w.fundN++][1]; if (n) { w.gold += n; save() } return n },
    // automatic hunt time, refreshed every day
    huntLeft() { const d = new Date().toDateString(); if (w.hunt?.d !== d) w.hunt = { d, s: 0 }; return Math.max(0, HUNT[this.premium ? 1 : 0] - w.hunt.s) }, huntUse(dt) { this.huntLeft(); w.hunt.s += dt },
    restore() { const had = w.starter || w.pass; if (w.starter) STARTER.items.forEach(give); save(); return had },
    reset() { w = empty(); save() }, total: () => w.log.reduce((s, x) => s + x.usd, 0),
  };
};

// ---- outfit colours: each class says which of its cloth colours follow the outfit ----
const SLOT = {
  alp: { a: [['#b3281f', 1], ['#7a1f18', .5], ['#8f261d', .64], ['#8d1d18', .6], ['#d5463a', 1.4]], b: [['#167f80', 1]] },
  kam: { a: [['#253a66', 1]], b: [['#b8332a', 1], ['#7c2a22', .5], ['#22606a', .8]], t: [['#22a79f', 1]] },
  avci: { a: [['#3f5a44', 1], ['#c43a2c', 1.2]], b: [['#c4642a', 1], ['#b9472f', .85]] },
  ocakli: { a: [['#6d3d25', 1], ['#8b4a30', 1.25]], b: [['#3a3536', .8], ['#8c2a20', 1], ['#4a4244', .9]] },
};
export const dyeOf = (cls, id, metal = {}) => { const i = item(id); if (!i) return metal; const m = { ...metal, '#d69a35': i.t }, c = new T.Color(); for (const s of ['a', 'b', 't']) for (const [from, k] of SLOT[cls][s] || []) { c.set(i[s]).multiplyScalar(k); m[from] = '#' + c.getHexString() } return m };
