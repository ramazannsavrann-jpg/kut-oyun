// Düşmanlar ve hafif kopyalar: kalabalık sahnede çizim sayısını düşürür.
import { T, V, R, TAU, Part, loft, tube, box, cone, ball, cyl, fur, mat, reseed } from './kit.js';

// Bir modeli gövde, iki bacak ve sağ kol olarak birleştirir (metal de mat malzemeye iner)
export function bake(h) {
  h.tick(0); h.g.updateMatrixWorld(true); const inv = h.g.matrixWorld.clone().invert(), { l, r } = h.j.LG, arm = h.j.r, sets = { body: { m: inv }, l: { o: l }, r: { o: r }, arm: { o: arm } };
  for (const k of ['l', 'r', 'arm']) sets[k].m = sets[k].o.matrixWorld.clone().invert();
  const own = n => { for (let o = n; o; o = o.parent) { if (o === l) return 'l'; if (o === r) return 'r'; if (o === arm) return 'arm' } return 'body' }, out = {};
  h.g.traverse(n => { if (!n.isMesh) return; const k = own(n), e = n.material === mat.e ? 'e' : 'd', b = ((out[k] ??= {})[e] ??= { p: [], c: [], n: [] }), g = n.geometry.clone().applyMatrix4(sets[k].m.clone().multiply(n.matrixWorld)); b.p.push(g.attributes.position.array); b.c.push(g.attributes.color.array); b.n.push(g.attributes.normal.array) });
  const cat = a => { const t = new Float32Array(a.reduce((s, x) => s + x.length, 0)); let i = 0; for (const x of a) { t.set(x, i); i += x.length } return t };
  for (const k in out) for (const e in out[k]) { const b = out[k][e], g = new T.BufferGeometry(); g.setAttribute('position', new T.BufferAttribute(cat(b.p), 3)); g.setAttribute('color', new T.BufferAttribute(cat(b.c), 3)); g.setAttribute('normal', new T.BufferAttribute(cat(b.n), 3)); out[k][e] = g }
  // uzaktaki kopyada tüy, pul gibi küçük üçgenler çizilmez
  const thin = g => { const p = g.attributes.position.array, keep = [], A = V(0, 0, 0), B = V(0, 0, 0), C = V(0, 0, 0); for (let i = 0; i < p.length; i += 9) { A.fromArray(p, i); B.fromArray(p, i + 3).sub(A); C.fromArray(p, i + 6).sub(A); if (B.cross(C).length() > .0024) keep.push(i) } const f = new T.BufferGeometry(); for (const k of ['position', 'color', 'normal']) { const s = g.attributes[k].array, d = new Float32Array(keep.length * 9); keep.forEach((i, j) => d.set(s.subarray(i, i + 9), j * 9)); f.setAttribute(k, new T.BufferAttribute(d, 3)) } return f }; for (const k in out) for (const e in out[k]) out[k][e] = [out[k][e], thin(out[k][e])];
  const pos = {}; for (const k of ['l', 'r', 'arm']) pos[k] = sets[k].o.getWorldPosition(V(0, 0, 0)).applyMatrix4(inv);
  return () => { const g = new T.Group(), ms = [], P = { g, far(v) { if (v !== P.f) { P.f = v; ms.forEach(([m, q]) => m.geometry = q[v ? 1 : 0]) } } }; for (const k in out) { const s = new T.Group(); for (const e in out[k]) { const m = new T.Mesh(out[k][e][0], mat[e]); ms.push([m, out[k][e]]); s.add(m) } if (pos[k]) s.position.copy(pos[k]); g.add(s); P[k] = s } return P };
}
const quad = (body, legA, legB, legs) => { const gs = [body, legA, legB].map(p => Object.keys(p.b).map(k => [p.geo(k), k === 'e' ? mat.e : mat.d])); return () => { const g = new T.Group(), P = { g }; gs.forEach((s, i) => { const o = new T.Group(); s.forEach(([a, m]) => o.add(new T.Mesh(a, m))); if (i) { o.position.set(0, legs, 0); o.children.forEach(c => c.position.y = -legs) } g.add(o); P[['body', 'l', 'r'][i]] = o }); return P } };

export function wolf(col = '#6f655f', tip = '#a89a8a') {
  reseed(71); const B = new Part(), A = new Part(), C = new Part();
  B.add(tube([[0, .62, -.62, .1, .12], [0, .66, -.42, .17, .19], [0, .64, -.05, .17, .18], [0, .7, .32, .22, .25], [0, .84, .55, .15, .18], [0, .95, .72, .12, .13]], 8), col, { f: (c, n) => n.y < -.45 ? '#c9bba6' : n.y > .7 ? '#4b4340' : null, j: .1 });
  B.add(tube([[0, .97, .66, .13, .13], [0, .98, .84, .115, .1], [0, .93, .98, .06, .055], [0, .915, 1.12, .045, .04]], 7), col, { f: (c, n) => n.y < -.3 || c.z > 1.02 ? '#d6c8b2' : null }); B.add(ball(.03, 0), '#1c1516', { p: [0, .935, 1.13] });
  for (const s of [-1, 1]) { B.add(tube([[s * .07, 1.05, .7, .045, .02], [s * .09, 1.2, .67, .003]], 4), '#4b4340'); B.add(box(.03, .022, .02), '#ffd34a', { p: [s * .065, 1.0, .9], k: 'e' }); B.add(cone(.012, .05, 4), '#f3ead6', { p: [s * .03, .885, 1.07], r: [Math.PI, 0, 0] }) }
  fur(B, [[0, .72, .12, .2], [0, .82, .5, .16]], 60, .16, col, tip, { r: .035, back: .7, down: .1 }); B.add(tube([[0, .68, -.6, .05], [0, .56, -.8, .08], [0, .42, -.98, .07], [0, .36, -1.08, .003]], 6), col, { top: tip });
  const leg = (P, x, z, b) => { P.add(tube([[x, .62, z, .085, .11], [x, .36, z + (b ? -.07 : .02), .05], [x, .06, z + (b ? .02 : 0), .036], [x, .03, z + .07, .045, .03]], 6), col, { f: c => c.y < .2 ? '#c9bba6' : null }) }; leg(A, .13, .36); leg(A, -.12, -.44, 1); leg(C, -.13, .36); leg(C, .12, -.44, 1);
  return quad(B, A, C, .6);
}
// devin sırtından kopan tek gözlü taş
export function yonga(col = '#736f88', moss = '#7c8a42') {
  reseed(83); const B = new Part(), A = new Part(), C = new Part(), f = (c, n) => n.y > .6 ? moss : null;
  B.add(ball(.46, 1), col, { p: [0, .82, 0], s: [1, 1.08, .9], j: .16, f }); B.add(ball(.2, 0), '#8d86a0', { p: [.3, 1.18, -.08], j: .15, f }); B.add(ball(.16, 0), col, { p: [-.33, 1.12, .02], f });
  B.add(ball(.17, 1), '#4c4048', { p: [0, .9, .32], s: [1.1, 1, .6] }); B.add(ball(.125, 1), '#ffb52e', { p: [0, .9, .375], s: [1, 1, .6], k: 'e' }); B.add(box(.035, .16, .03), '#2a0d05', { p: [0, .9, .45], k: 'e' }); B.add(box(.3, .035, .05), '#3a3038', { p: [0, .62, .4] });
  for (const [x, y, z, r] of [[.24, .62, .3, .5], [-.3, .75, .25, -.6], [.1, 1.2, .25, 1.2]]) B.add(box(.018, .2, .03), '#ff7a22', { p: [x, y, z], r: [0, 0, r], k: 'e' });
  for (const s of [-1, 1]) { B.add(ball(.16, 0), col, { p: [s * .52, .8, .05], j: .15 }); B.add(ball(.19, 0), '#8d86a0', { p: [s * .6, .5, .16], j: .15 }) } A.add(ball(.18, 0), col, { p: [.2, .17, .02], s: [1, .95, 1.25] }); C.add(ball(.18, 0), col, { p: [-.2, .17, .02], s: [1, .95, 1.25] });
  return quad(B, A, C, .4);
}
// dev damarı ve köz yürek
export function vein(big = 1) {
  reseed(97); const B = new Part(), n = big > 1 ? 9 : 7;
  for (let i = 0; i < n; i++) { const a = i / n * TAU + R(-.2, .2), d = R(.45, .8), h = R(.7, 1.5); B.add(loft([[-.4, .3], [h * .5, .24], [h, .03]], 5), '#655f78', { p: [Math.cos(a) * d, 0, Math.sin(a) * d], r: [Math.sin(a) * .35, a, -Math.cos(a) * .35], j: .14, top: '#8d86a0' }) }
  B.add(loft([[-.3, .5], [.5, .42], [1.3, .3], [2.1, .16], [2.6, .02]], 6), '#ff8a26', { k: 'e', j: .22, top: '#ffd76a' }); for (let i = 0; i < 6; i++) { const a = i / 6 * TAU + .4; B.add(loft([[-.2, .16], [.6, .12], [1.1, .01]], 5), '#ff6a14', { k: 'e', p: [Math.cos(a) * .55, 0, Math.sin(a) * .55], r: [Math.sin(a) * .5, 0, -Math.cos(a) * .5], top: '#ffc34a', j: .15 }) }
  const gs = Object.keys(B.b).map(k => [B.geo(k), k === 'e' ? mat.e : mat.d]); return () => { const g = new T.Group(), o = new T.Group(); gs.forEach(([a, m]) => o.add(new T.Mesh(a, m))); o.scale.setScalar(big); g.add(o); return { g, body: o } };
}
