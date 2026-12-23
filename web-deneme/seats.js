// Every place is always taken: bots keep the seats warm until real players arrive, one bot leaves for each player who joins.
// No drawing and no browser calls here, so the game server can use this same file later.
const SPARE = ['Alaz', 'BoneFlute', 'Ceren', 'Dagger7', 'Elkhan', 'Frostik', 'Gokce', 'Hollow', 'Ilgaz', 'Jackdaw', 'Kestane', 'Lorn', 'Marten', 'Nightjar', 'Oguzhan', 'Pinecone', 'Rook', 'Sungur', 'Toprak', 'Umay', 'Vesper', 'Windle', 'Yagiz', 'Zorlu', 'AshenOak', 'Bozkurt', 'Cricket', 'Demirhan', 'Ember9', 'Flint'];
const same = (a, b) => a.toLowerCase() === b.toLowerCase();

// line: one list of [name, class, look] per team, a full set of bots to begin with
export const seats = (line, rnd = Math.random) => {
  const list = []; line.forEach((l, team) => l.forEach(([name, cls, look]) => list.push({ i: list.length, team, id: null, name, cls, look })));
  const of = team => list.filter(s => s.team === team), people = team => list.filter(s => s.id !== null && (team === undefined || s.team === team)), bots = team => list.filter(s => s.id === null && (team === undefined || s.team === team));
  const newName = () => { const free = SPARE.filter(n => !list.some(s => same(s.name, n))); if (free.length) return free[rnd() * free.length | 0]; let n = 2; while (list.some(s => same(s.name, SPARE[0] + n))) n++; return SPARE[0] + n };
  // the class a team misses most compared with the line it began with
  const missing = team => { const want = {}, have = {}; for (const [, c] of line[team]) want[c] = (want[c] || 0) + 1; for (const s of of(team)) have[s.cls] = (have[s.cls] || 0) + 1; return Object.keys(want).sort((a, b) => (want[b] - (have[b] || 0)) - (want[a] - (have[a] || 0)))[0] };

  // who: { id, name, cls, look }. opt.friend: id of a party member to stand with, opt.team: a fixed side, opt.rank: seat => number, the highest leaves first
  const join = (who, opt = {}) => {
    if (list.some(s => s.id === who.id)) return null; const open = line.map((_, k) => k).filter(k => bots(k).length && (opt.team === undefined || opt.team === k)); if (!open.length) return null;
    const pal = list.find(s => s.id !== null && s.id === opt.friend), team = pal && open.includes(pal.team) ? pal.team : open.sort((a, b) => people(a).length - people(b).length)[0];
    const rank = opt.rank || (s => (s.cls === who.cls ? 2 : 0) - (of(team).filter(o => o.cls === s.cls).length === 1 ? 1 : 0)), seat = bots(team).sort((a, b) => (same(b.name, who.name) - same(a.name, who.name)) * 1e6 + rank(b) - rank(a))[0], out = { ...seat };
    const twin = bots().find(s => s !== seat && same(s.name, who.name)); if (twin) twin.name = newName(); Object.assign(seat, { id: who.id, name: who.name, cls: who.cls, look: who.look }); return { seat, out, twin };
  };
  const leave = id => { const seat = list.find(s => s.id !== null && s.id === id); if (!seat) return null; const out = { ...seat }; seat.cls = null; Object.assign(seat, { id: null, cls: missing(seat.team), look: undefined, name: newName() }); return { seat, out } };
  // how many players a side is short of: its bots fight a little harder to make up for it
  const short = team => Math.max(0, Math.min(3, people(1 - team).length - people(team).length));
  return { list, join, leave, people, bots, short };
};
