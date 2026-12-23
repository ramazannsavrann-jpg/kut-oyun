// Shop rules without any drawing: catalog, wallet, season pass. The same data moves to Unity later.
// Nothing sold here changes damage, health, forge chance or embers.
import { T } from './kit.js';

export const PACKS = [{ id: 'gold_100', usd: .99, gold: 100 }, { id: 'gold_550', usd: 4.99, gold: 550, more: 10 }, { id: 'gold_1200', usd: 9.99, gold: 1200, more: 20 }, { id: 'gold_2600', usd: 19.99, gold: 2600, more: 30 }, { id: 'gold_7000', usd: 49.99, gold: 7000, more: 40 }];
export const STARTER = { id: 'starter', usd: 2.99, gold: 300, items: ['raider', 'ngold'], once: 1 }, PASS = { id: 'season_pass', usd: 5.99, once: 1 };
export const ITEMS = [
  { id: 'raven', k: 'outfit', gold: 450, a: '#262433', b: '#46557a', t: '#c3ccd6' }, { id: 'sea', k: 'outfit', gold: 450, a: '#1c5688', b: '#d9ceb2', t: '#e2b24a' }, { id: 'rose', k: 'outfit', gold: 450, a: '#b04a70', b: '#5d3a72', t: '#f3cda6' }, { id: 'khan', k: 'outfit', gold: 900, a: '#ece2ca', b: '#8d1f2b', t: '#ffc62e' }, { id: 'raider', k: 'outfit', starter: 1, a: '#2f6240', b: '#8a5228', t: '#e09a3e' },
  { id: 'gfire', k: 'glow', gold: 250, a: '#ff7a1c' }, { id: 'gfrost', k: 'glow', gold: 250, a: '#8fd8ff' }, { id: 'gspirit', k: 'glow', gold: 250, a: '#b06bff' },
  { id: 'pup', k: 'pet', gold: 700, a: '#e8742a', b: '#ffd061' }, { id: 'frostpup', k: 'pet', gold: 700, a: '#9fc6e0', b: '#ffffff' }, { id: 'shard', k: 'pet', pass: 10, a: '#736f88', b: '#ffb52e' },
  { id: 'nturq', k: 'name', gold: 100, a: '#6ff5e2' }, { id: 'ngold', k: 'name', gold: 100, a: '#ffcf4a' },
];
export const item = id => ITEMS.find(i => i.id === id), KINDS = ['outfit', 'glow', 'pet', 'name'];
// season pass: 10 levels, number = gold, text = item
export const STEP = 250, FREE = [10, 0, 10, 0, 20, 0, 20, 0, 20, 'nturq'], PAID = [50, 'gfrost', 50, 'nturq', 50, 'sea', 50, 50, 50, 'shard'];
const SP = { wolf: 3, boz: 5, yonga: 5, vein: 8, konco: 80, yurek: 20, quest: 20, forge: 4, night: 150 };

const KEY = 'kut1-kese', empty = () => ({ gold: 0, own: [], wear: {}, sp: 0, pass: false, starter: false, free: 0, paid: 0, log: [] });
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
    buy(id) { const p = [...PACKS, STARTER, PASS].find(x => x.id === id); if (!p || (p.id === 'starter' && w.starter) || (p.id === 'season_pass' && w.pass)) return false; w.log.push({ id, usd: p.usd }); if (p.gold) w.gold += p.gold; p.items?.forEach(give); if (id === 'starter') { w.starter = true; w.wear.outfit = 'raider'; w.wear.name = 'ngold' } if (id === 'season_pass') w.pass = true; save(); return { got: claim() } },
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
export const dyeOf = (cls, id) => { const i = item(id); if (!i) return null; const m = { '#d69a35': i.t }, c = new T.Color(); for (const s of ['a', 'b', 't']) for (const [from, k] of SLOT[cls][s] || []) { c.set(i[s]).multiplyScalar(k); m[from] = '#' + c.getHexString() } return m };
