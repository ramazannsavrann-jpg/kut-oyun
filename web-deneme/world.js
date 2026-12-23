// Dünya: uyuyan devin sırtındaki oba.
import { T, V, R, TAU, U, Part, loft, tube, box, cone, cyl, ball, fur, glow, glowTex, mat, reseed, rnd, lerp, clamp, smooth } from './kit.js';

// ---- gürültü ----
const hs = (x, y, z) => { let h = Math.imul(x, 374761393) ^ Math.imul(y, 668265263) ^ Math.imul(z, 2147483647 - 83); h = Math.imul(h ^ (h >>> 13), 1274126177); return ((h ^ (h >>> 16)) >>> 0) / 4294967295 };
export const noise = (x, y, z = 0) => { const a = Math.floor(x), b = Math.floor(y), c = Math.floor(z), s = t => t * t * (3 - 2 * t), u = s(x - a), v = s(y - b), w = s(z - c), L = lerp; return L(L(L(hs(a, b, c), hs(a + 1, b, c), u), L(hs(a, b + 1, c), hs(a + 1, b + 1, c), u), v), L(L(hs(a, b, c + 1), hs(a + 1, b, c + 1), u), L(hs(a, b + 1, c + 1), hs(a + 1, b + 1, c + 1), u), v), w) };
const g2 = (x, z, cx, cz, rx, rz) => Math.exp(-(((x - cx) / rx) ** 2 + ((z - cz) / rz) ** 2));
export const height = (x, z) => {
  const d = Math.hypot(x, z + 3), out = smooth(13, 30, d);
  return out * (noise(x * .09, z * .09) * 5 - 2.2 + noise(x * .25, z * .25) * 1.1)
    + 15 * g2(x, z, -34, -36, 15, 17) + 7 * g2(x, z, 34, -40, 14, 14) + 5 * g2(x, z, -27, -6, 9, 12) + 4.5 * g2(x, z, 28, 0, 9, 11)
    - 7 * g2(x, z, 2, -34, 17, 9) * out - 4 * g2(x, z, 0, -58, 26, 16) + 9 * smooth(30, 60, z) + noise(x * .6, z * .6) * .18 * smooth(5, 9, d);
};

// ---- yüzey ağı: uzaklık işlevinden dev heykel ----
function nets(f, lo, hi, n) {
  const d = n.map((k, i) => (hi[i] - lo[i]) / (k - 1)), [X, Y, Z] = n, F = new Float32Array(X * Y * Z), id = (i, j, k) => i + X * (j + Y * k);
  for (let k = 0; k < Z; k++) for (let j = 0; j < Y; j++) for (let i = 0; i < X; i++) F[id(i, j, k)] = f(lo[0] + i * d[0], lo[1] + j * d[1], lo[2] + k * d[2]);
  const vi = new Int32Array(X * Y * Z).fill(-1), v = [], q = [], ed = [[0, 1], [0, 2], [0, 4], [1, 3], [1, 5], [2, 3], [2, 6], [3, 7], [4, 5], [4, 6], [5, 7], [6, 7]], c = new Float32Array(8);
  for (let k = 0; k < Z - 1; k++) for (let j = 0; j < Y - 1; j++) for (let i = 0; i < X - 1; i++) {
    let m = 0; for (let t = 0; t < 8; t++) { c[t] = F[id(i + (t & 1), j + (t >> 1 & 1), k + (t >> 2))]; if (c[t] < 0) m |= 1 << t } if (!m || m === 255) continue;
    let x = 0, y = 0, z = 0, s = 0; for (const [a, b] of ed) if ((c[a] < 0) !== (c[b] < 0)) { const t = c[a] / (c[a] - c[b]); x += lerp(a & 1, b & 1, t); y += lerp(a >> 1 & 1, b >> 1 & 1, t); z += lerp(a >> 2, b >> 2, t); s++ }
    vi[id(i, j, k)] = v.length / 3; v.push(lo[0] + (i + x / s) * d[0], lo[1] + (j + y / s) * d[1], lo[2] + (k + z / s) * d[2]);
  }
  for (let k = 1; k < Z - 1; k++) for (let j = 1; j < Y - 1; j++) for (let i = 1; i < X - 1; i++) {
    const a = F[id(i, j, k)] < 0, w = (p, r, s, t, fl) => { const A = vi[p], B = vi[r], C = vi[s], D = vi[t]; if (A < 0 || B < 0 || C < 0 || D < 0) return; fl ? q.push(A, B, C, A, C, D) : q.push(A, C, B, A, D, C) };
    if (a !== F[id(i + 1, j, k)] < 0) w(id(i, j - 1, k - 1), id(i, j, k - 1), id(i, j, k), id(i, j - 1, k), a);
    if (a !== F[id(i, j + 1, k)] < 0) w(id(i - 1, j, k - 1), id(i - 1, j, k), id(i, j, k), id(i, j, k - 1), a);
    if (a !== F[id(i, j, k + 1)] < 0) w(id(i - 1, j - 1, k), id(i, j - 1, k), id(i, j, k), id(i - 1, j, k), a);
  }
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.Float32BufferAttribute(v, 3)); g.setIndex(q); return g.toNonIndexed();
}
const sm = (a, b, k) => { const h = clamp(.5 + .5 * (b - a) / k); return lerp(b, a, h) - k * h * (1 - h) }, sx = (a, b, k) => -sm(-a, -b, k);
const el = (x, y, z, cx, cy, cz, a, b, c) => { const px = (x - cx) / a, py = (y - cy) / b, pz = (z - cz) / c, l = Math.sqrt(px * px + py * py + pz * pz); return (l - 1) * Math.min(a, b, c) };
const cap = (x, y, z, a, b, r, r2 = r) => { const bx = b[0] - a[0], by = b[1] - a[1], bz = b[2] - a[2], t = clamp(((x - a[0]) * bx + (y - a[1]) * by + (z - a[2]) * bz) / (bx * bx + by * by + bz * bz)); return Math.hypot(x - a[0] - bx * t, y - a[1] - by * t, z - a[2] - bz * t) - lerp(r, r2, t) };
const EYE = [0, .27, .7];
function giantF(x, y, z) {
  const X = Math.abs(x);
  let d = el(x, y, z, 0, .3, 0, 1, 1.02, .95);
  d = sm(d, el(x, y, z, 0, -.62, .12, .82, .62, .8), .3);                                   // çene
  d = sm(d, el(X, y, z, .52, -.2, .56, .33, .27, .3), .2);                                  // elmacık
  d = sm(d, cap(X, y, z, [0, .72, .82], [.62, .55, .6], .17, .13), .12);                    // kaş kemeri
  d = sx(d, -el(x, y, z, 0, .27, .98, .47, .34, .42), .1);                                  // göz çukuru
  d = sm(d, cap(x, y, z, [0, .0, .92], [0, -.3, 1.1], .11, .19), .14);                      // burun
  d = sm(d, el(X, y, z, .19, -.34, .98, .13, .11, .15), .08);
  d = sm(d, cap(X, y, z, [0, -.62, .93], [.36, -.68, .74], .1, .05), .07);                  // üst dudak
  d = sm(d, cap(X, y, z, [0, -.83, .92], [.3, -.8, .76], .11, .05), .07);                   // alt dudak
  d = sx(d, -cap(X, y, z, [0, -.725, 1.05], [.42, -.74, .8], .028, .02), .05);
  d = sm(d, el(x, y, z, 0, -1.1, .74, .34, .24, .26), .16);                                 // çene ucu
  d = sm(d, cap(X, y, z, [.95, .2, .05], [1.32, .5, -.12], .15, .03), .1);                  // kulak
  d = sm(d, cap(X, y, z, [.5, -.38, .8], [.34, -.62, .86], .035, .03), .09);
  d += (noise(x * 5 + 9, y * 5, z * 5) - .5) * .09 + (noise(x * 13, y * 13, z * 13) - .5) * .028;
  const cr = Math.abs(noise(x * 3.1 + 4, y * 3.1 + 7, z * 3.1) - .5);                       // çatlaklar
  return d + .035 * smooth(.022, 0, cr);
}
function giant() {
  reseed(5); const g = nets(giantF, [-1.5, -1.5, -.3], [1.5, 1.45, 1.42], [92, 90, 54]), P = new Part();
  P.add(g, '#736f88', { j: .07, f: (c, n) => n.y > .5 + (noise(c.x * 6, c.y * 6, c.z * 6) - .5) * .7 ? (n.y > .8 ? '#8a9142' : '#6f7d43') : c.y < -.85 ? '#6b6a5c' : noise(c.x * 4, c.y * 9, c.z * 4) > .62 ? '#8d86a0' : null });
  const o = new T.Group(), geo = P.geo(), p = geo.attributes.position, gl = new Float32Array(p.count), v = V(0, 0, 0);
  for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const cr = Math.abs(noise(v.x * 3.1 + 4, v.y * 3.1 + 7, v.z * 3.1) - .5), e = Math.hypot(v.x / 1.3, v.y - EYE[1]); gl[i] = smooth(.03, .0, cr) * .95 + smooth(.55, .28, e) * smooth(.5, .8, v.z) * .3 }
  geo.setAttribute('glow', new T.BufferAttribute(gl, 1)); o.add(new T.Mesh(geo, mat.rock));
  // boynuzlar: biri kırık
  const H = new Part(), hc = c => (Math.floor(c.y * 11 + c.x * 5) % 2 ? '#8d7c69' : '#a5937c');
  H.add(tube([[.6, .92, .35, .2], [.98, 1.18, .42, .18], [1.3, 1.5, .4, .13], [1.32, 1.92, .46, .07], [1.12, 2.16, .55, .004]], 9), '#9c8a74', { f: hc, j: .12 }); H.add(tube([[-.6, .92, .35, .2], [-.96, 1.16, .42, .18], [-1.17, 1.36, .4, .16], [-1.22, 1.4, .4, .05]], 9), '#9c8a74', { f: hc, j: .12 });
  o.add(H.mesh(false));
  // göz
  const eye = new T.Group(), A = new Part(); eye.position.set(...EYE);
  A.add(new T.SphereGeometry(.31, 40, 40), '#ff8a1f', { k: 'e', j: .05, r: [Math.PI / 2, 0, 0], f: c => { const a = Math.acos(clamp(c.z / c.length(), -1, 1)); return a < .2 ? '#fff0a0' : a < .42 ? '#ffc933' : a < .58 ? '#ff8a1c' : a < .72 ? '#e2430e' : a < .79 ? '#5a0f08' : '#d79a72' } });
  A.add(tube([-1, -.66, -.33, 0, .33, .66, 1].map(k => { const a = k * .46; return [0, Math.sin(a) * .308, Math.cos(a) * .308, .046 * (1 - k * k) + .001, .012] }), 8), '#1a0503', { k: 'e', j: 0 });
  const ballM = A.mesh(false); eye.add(ballM);
  const lid = up => { const P = new Part(), s = new T.SphereGeometry(.345, 26, 9, 0, TAU, 0, Math.PI / 2 + .02); P.add(s, '#7f7890', { r: [up ? 0 : Math.PI, 0, 0], j: .1, f: (c, n) => up && n.y > .72 ? '#76823f' : Math.abs(c.y) < .035 ? '#4c4048' : null }); if (up) for (let i = -5; i <= 5; i++) { const a = i * .2; P.add(tube([[Math.sin(a) * .345, 0, Math.cos(a) * .345, .016], [Math.sin(a) * .42, -.05, Math.cos(a) * .42, .011], [Math.sin(a * 1.15) * .47, -.02, Math.cos(a) * .47, .001]], 4), '#3d3429') } return P.mesh(false) };
  const lu = lid(true), ld = lid(false); eye.add(lu, ld); const halo = glow('#ff6a14', 2.6, 0); halo.position.set(0, 0, .5); eye.add(halo); o.add(eye);
  return { o, set(w, t, look) { eye.visible = true; lu.rotation.x = lerp(.3, -.5 + Math.sin(t * .7) * .02, w) + (w > .98 && t % 7 < .16 ? .55 : 0); ld.rotation.x = lerp(.3, .66, w); ballM.rotation.set(-look[1] * .16 * w + .06, look[0] * .4 * w, 0); halo.material.opacity = w * (.5 + .06 * Math.sin(t * 2)); ballM.visible = halo.visible = w > .01 } };
}

// ---- oba parçaları ----
function yurt(P, x, z, r, c1, c2, turn) {
  const at = g => ({ p: [x, 0, z], r: [0, turn, 0] }), n = 20, h = r * .78;
  P.add(loft([[0, r], [h * .28, r * 1.01], [h * .4, r * 1.01], [h * .78, r], [h, r * .98]], n), '#e4d5b4', { ...at(), f: (c, _, i) => { const k = (i % (n * 2)) >> 1, row = (i / (n * 2)) | 0; return row === 1 ? (k % 2 ? c1 : c2) : row === 2 ? (((i & 1) + k) % 2 ? null : '#d2bf98') : row === 3 ? ((k + (i & 1)) % 2 ? c1 : null) : null }, j: .06 });
  P.add(loft([[h * .97, r * 1.07], [h * 1.05, r * 1.05], [h * 1.45, r * .7], [h * 1.72, r * .3], [h * 1.78, r * .2]], n), '#d9c7a0', { ...at(), f: (c, _, i) => { const k = (i % (n * 2)) >> 1, row = (i / (n * 2)) | 0; return row === 0 ? c1 : k % 5 === 0 ? c2 : null }, j: .07 });
  P.add(loft([[h * 1.76, r * .23], [h * 1.88, r * .24]], 10), c1, at()); P.add(loft([[h * 1.86, r * .15], [h * 1.9, r * .13]], 8), '#241c1e', at());
  const s = Math.sin(turn), c = Math.cos(turn), q = (dx, y, dz) => [x + dx * c + dz * s, y, z - dx * s + dz * c];
  P.add(box(r * .62, h * .88, .16), '#6b3d26', { p: q(0, h * .44, r * .97), r: [0, turn, 0] }); P.add(box(r * .46, h * .78, .2), c1, { p: q(0, h * .41, r * .975), r: [0, turn, 0] });
  for (let i = 0; i < 4; i++) P.add(box(r * .2, r * .2, .05), i % 2 ? c2 : '#ecd9ae', { p: q(0, h * (.14 + i * .19), r * 1.07), r: [0, turn, Math.PI / 4], s: [1, .8, 1] });
  for (const d of [-1, 1]) P.add(cyl(.05, .06, h * 1.1, 5), '#8a5a34', { p: q(d * r * .36, h * .52, r * 1.0) });
}
function tug(P, x, z, h, col, mark) {
  P.add(cyl(.05, .07, h, 6), '#6b3d26', { p: [x, h / 2, z] }); P.add(ball(.1, 0), '#e0a63c', { p: [x, h + .28, z], k: 'm' }); P.add(cone(.05, .3, 5), '#e0a63c', { p: [x, h + .48, z], k: 'm' });
  P.add(loft([[h + .05, .16], [h + .14, .2], [h + .2, .05]], 9), '#e0a63c', { p: [x, 0, z], k: 'm' });
  for (let i = 0; i < 16; i++) { const a = i / 16 * TAU, l = R(.7, 1); P.add(tube([[x + Math.cos(a) * .1, h + .08, z + Math.sin(a) * .1, .035], [x + Math.cos(a) * .2, h - l * .45, z + Math.sin(a) * .2, .05], [x + Math.cos(a) * .13, h - l, z + Math.sin(a) * .13, .003]], 4), i % 4 ? '#2b2024' : '#7d2a22', { j: .15 }) }
}
const flag = (x, z, h, col, dir) => { const P = new Part(), w = 1.5, H = 2.1; P.add(tube(Array.from({ length: 7 }, (_, i) => [dir * i / 6 * w, 0, Math.sin(i * 1.1) * .1, H / 2 * (1 - (i === 6 ? .12 : 0)), .02]), 4, { ref: [0, 1, 0] }), col, { j: .08, f: c => Math.abs(c.y) > H * .43 ? '#e8c06a' : null }); for (const s of [-1, 1]) { const m = (a, b, ww, hh, r) => P.add(box(ww, hh, .03), '#f0dfb8', { p: [dir * a, b, s * .09 + Math.sin(a / w * 6.6) * .1], r: [0, 0, r] }); m(.72, .0, .12, 1.1, 0); m(.72 - .22, .32, .55, .12, .75); m(.72 + .22, .32, .55, .12, -.75); m(.72, -.35, .62, .11, 0) } const j = P.mesh(); const g = new T.Group(); g.position.set(x, h, z); g.add(j); return g };
function balbal(P, x, z, s, turn) {
  const o = { p: [x, 0, z], r: [R(-.06, .06), turn, R(-.07, .07)], s, j: .09 }, st = '#9b9287';
  P.add(loft([[-.1, .36, .25], [.5, .37, .26], [.95, .33, .24], [1.02, .2, .17], [1.1, .23, .21], [1.38, .25, .23], [1.55, .16, .15]], 8), st, { ...o, f: (c, n) => n.y > .6 ? '#8a9150' : null });
  const b = (dx, y, dz, w, h, d, r = 0, c = '#6f665f') => { const e = new T.Object3D(); e.position.set(x, 0, z); e.rotation.set(...o.r); e.scale.setScalar(s); e.updateMatrix(); const v = V(dx, y, dz).applyMatrix4(e.matrix); P.add(box(w, h, d), c, { p: [v.x, v.y, v.z], r: [o.r[0], o.r[1], o.r[2] + r], s }) };
  b(0, 1.24, .23, .06, .18, .08, 0, '#b0a79a'); for (const d of [-1, 1]) { b(d * .1, 1.3, .215, .1, .035, .03); b(d * .13, .72, .26, .28, .07, .06, d * .5, '#b0a79a') } b(0, 1.13, .22, .12, .025, .03); b(0, .66, .28, .12, .16, .08, 0, '#c2b8a6');
}

export function world() {
  const W = new T.Group(), tick = [], P = new Part(), solids = []; reseed(3);
  // zemin
  const pl = new T.PlaneGeometry(170, 170, 128, 128); pl.rotateX(-Math.PI / 2); pl.translate(0, 0, -14); const ps = pl.attributes.position;
  for (let i = 0; i < ps.count; i++) { const x = ps.getX(i) + R(-.3, .3), z = ps.getZ(i) + R(-.3, .3); ps.setXYZ(i, x, height(x, z) - .02, z) }
  const Gd = new Part(), path = (x, z) => Math.min(Math.hypot(x, z - 1) - 5.4, Math.abs(x - Math.sin(z * .16) * 1.6) - 1.5 + (z > 0 ? 0 : 0), Math.abs(z + 4.6 + x * .12) - .9 + (Math.abs(x) > 11 ? 9 : 0));
  Gd.add(pl, '#8d8a35', { k: 'g', j: .06, f: (c, n) => { const p = path(c.x, c.z) + (noise(c.x * .9, c.z * .9) - .5) * 1.6; if (n.y < .72) return '#8b7b78'; if (p < 0 && c.z > -30) return '#a87a48'; const k = noise(c.x * .13 + 5, c.z * .13); return k > .62 ? '#b98f35' : k > .46 ? '#928c35' : k > .3 ? '#6d7d33' : '#567034' } });
  const gm = Gd.mesh(false); gm.children[0].receiveShadow = true; W.add(gm);
  // taş meydan
  const PV = new Part();
  PV.add(loft([[-.1, 4.6], [.16, 4.55], [.2, 4.4]], 26), '#a8998c', { k: 'g', p: [0, 0, 2], f: (c, n) => n.y > .9 ? '#8a7a6c' : null });
  for (let k = 0; k < 3; k++) { const n = [10, 18, 28][k], r0 = [.75, 1.75, 2.95][k], r1 = [1.65, 2.85, 4.3][k]; for (let i = 0; i < n; i++) { const a = (i + .5) / n * TAU; PV.add(loft([[0, 1, 1], [.05, .95, .95]], 4, { ph: Math.PI / 4 }), k === 1 && i % 3 === 0 ? '#9c4335' : k === 0 && i % 2 ? '#3f8d86' : ['#94836f', '#857563', '#a3917b'][(rnd() * 3) | 0], { k: 'g', p: [Math.cos(a) * (r0 + r1) / 2, .19, 2 + Math.sin(a) * (r0 + r1) / 2], r: [0, -a, 0], s: [(r1 - r0) * .68, 1, TAU * (r0 + r1) / 2 / n * .66], j: .08 }) } }
  W.add(PV.mesh());
  P.add(cyl(.7, .7, .06, 12), '#d8a441', { p: [0, .22, 2], k: 'm' });
  for (let i = 0; i < 8; i++) { const a = -Math.PI * (.06 + i / 7 * .88); if (i === 3 || i === 4 || i === 0) continue; balbal(P, Math.cos(a) * 6, 1.6 + Math.sin(a) * 5.4, R(.95, 1.2), Math.atan2(-Math.cos(a), -Math.sin(a) + .5)) }
  // çadırlar
  yurt(P, -8.6, -5.4, 2.5, '#a93226', '#1f8a86', .62); yurt(P, -5.4, -12.6, 2.9, '#1f7f83', '#d39a36', .25); yurt(P, 7.2, -13, 2.6, '#a93226', '#d39a36', -.3); yurt(P, -14.2, -10.4, 2.3, '#2b4a78', '#b3372b', .8); yurt(P, 14, -9.6, 2.4, '#1f7f83', '#b3372b', -.8);
  // demirhane
  const fx = 8, fz = -4.6; for (const [dx, dz] of [[-2, -1.4], [2, -1.4], [-2, 1.5], [2, 1.5]]) P.add(cyl(.12, .15, 2.7 + (dz < 0 ? .5 : 0), 6), '#6b3d26', { p: [fx + dx, 1.35 + (dz < 0 ? .25 : 0), fz + dz] });
  for (let i = 0; i < 9; i++) P.add(box(.54, .1, 3.9), i % 3 ? '#8b5733' : '#74452a', { p: [fx - 2.2 + i * .55, 2.98 + R(-.02, .03), fz], r: [.16, 0, R(-.02, .02)], j: .1 });
  P.add(loft([[0, .95, .75], [.9, .85, .66], [1.0, .95, .75], [1.05, .6, .45]], 8), '#7d7370', { p: [fx + .5, 0, fz - .7], j: .14 }); P.add(loft([[1.5, .75, .6], [2.3, .36, .32], [4.1, .3, .28], [4.2, .38, .36], [4.35, .36, .34]], 8), '#6d6462', { p: [fx + .5, 0, fz - .8], j: .14 });
  for (let i = 0; i < 12; i++) P.add(ball(R(.09, .17), 0), i % 3 ? '#ff7a1c' : '#ffd061', { p: [fx + .5 + R(-.42, .42), 1.1 + R(0, .1), fz - .6 + R(-.25, .25)], k: 'e' }); P.add(box(.7, .45, .1), '#ff8a26', { p: [fx + .5, .5, fz + .02], k: 'e', j: .2 });
  P.add(cyl(.34, .42, .55, 8), '#6b3d26', { p: [fx - 1.1, .27, fz + 1.1] }); P.add(loft([[.55, .24, .15], [.68, .13, .1], [.8, .17, .13], [.95, .42, .17], [1.0, .42, .17]], 4, { ph: Math.PI / 4 }), '#4d5960', { p: [fx - 1.1, 0, fz + 1.1], k: 'm' }); P.add(box(.62, .035, .09), '#ff9a3a', { p: [fx - 1.1, .985, fz + 1.1], k: 'e', r: [0, .3, 0] });
  for (let i = 0; i < 5; i++) { P.add(box(.05, R(.9, 1.2), .012), '#c9d4d8', { p: [fx + 1.9, 1.3, fz - .9 + i * .42], k: 'm' }); P.add(box(.07, .04, .16), '#d69a35', { p: [fx + 1.9, 1.86, fz - .9 + i * .42], k: 'm' }) }
  const fl = new T.PointLight('#ff8a3a', 40, 13, 1.8); fl.position.set(fx + .2, 1.7, fz + .6); W.add(fl); const fg = glow('#ff7a22', 3.4, .5); fg.position.set(fx + .5, 1.2, fz + .1); W.add(fg);
  // pazar tezgâhı
  const sx0 = -7.4, sz = 1; for (const [dx, dz] of [[-1.3, -.8], [1.3, -.8], [-1.3, .8], [1.3, .8]]) P.add(cyl(.06, .07, 2.2, 5), '#8a5a34', { p: [sx0 + dx, 1.1, sz + dz] }); for (let i = 0; i < 8; i++) P.add(box(.375, .05, 2.2), i % 2 ? '#ecd9ae' : '#b3372b', { p: [sx0 - 1.32 + i * .375, 2.28, sz], r: [.2, 0, 0] }); P.add(box(2.7, .12, 1.2), '#8b5733', { p: [sx0, .85, sz] }); P.add(box(2.72, .7, .05), '#1f7f83', { p: [sx0, .5, sz + .6], f: (c, n, i) => null }); for (let i = 0; i < 5; i++) P.add(box(.26, .26, .06), i % 2 ? '#d39a36' : '#b3372b', { p: [sx0 - 1 + i * .5, .5, sz + .61], r: [0, 0, Math.PI / 4] });
  for (let i = 0; i < 16; i++) { const c = ['#c4532d', '#d9a441', '#7c9a4a', '#8f4f83', '#e6d3ac'][i % 5]; P.add(i % 3 ? ball(R(.08, .13), 1) : loft([[0, .09], [.14, .13], [.24, .07], [.3, .09]], 8), c, { p: [sx0 + R(-1.15, 1.15), .98 - (i % 3 ? 0 : .06), sz + R(-.4, .4)] }) }
  // tuğlar ve sancaklar
  for (const [x, z, h] of [[-3.4, -5.2, 4.6], [3.4, -5.2, 4.6], [-2.8, -11, 4.2], [3.2, -11, 4.2]]) tug(P, x, z, h);
  for (const [x, z, c, d] of [[-3.4, -5.2, '#a82e23', -1], [3.4, -5.2, '#a82e23', 1], [-2.8, -11, '#1f7f83', -1], [3.2, -11, '#1f7f83', 1]]) { const f = flag(x, z, 2.7, c, d); W.add(f); tick.push(t => { f.rotation.y = Math.sin(t * 1.3 + x) * .12; f.children[0].scale.z = 1 + Math.sin(t * 2.3 + z) * .8 }) }
  // ocak başı
  for (let i = 0; i < 9; i++) { const a = i / 9 * TAU; P.add(ball(.2, 0), '#8d837b', { p: [-4.4 + Math.cos(a) * .62, .1, -3.6 + Math.sin(a) * .62], r: [i, i, 0] }) } for (let i = 0; i < 5; i++) P.add(cyl(.06, .07, .9, 5), '#4c2f22', { p: [-4.4, .28, -3.6], r: [1.1, i * 1.25, 0] }); const flames = new Part(); for (let i = 0; i < 6; i++) flames.add(cone(.15, R(.5, .95), 5), i % 2 ? '#ffb53a' : '#ff6a1a', { p: [R(-.18, .18), .42, R(-.18, .18)], k: 'e' }); const fm = flames.mesh(false); fm.position.set(-4.4, .1, -3.6); fm.add(glow('#ff8a2a', 2.6, .5)); W.add(fm); tick.push(t => fm.scale.set(1, 1 + .16 * Math.sin(t * 9) + .1 * Math.sin(t * 14.3), 1)); const cl = new T.PointLight('#ff9a4a', 20, 10, 1.8); cl.position.set(-4.4, 1.2, -3.6); W.add(cl);
  tick.push(t => { const k = .85 + .15 * Math.sin(t * 8.3) * Math.sin(t * 5.1); fl.intensity = 40 * k; cl.intensity = 20 * k; fg.material.opacity = .5 * k });
  // devin eli: köyün kıyısında taşlaşmış parmaklar
  const hx = 17, hz = -21, rk = (c, n) => n.y > .62 + (noise(c.x, c.y, c.z) - .5) * .6 ? '#83903f' : noise(c.x * .8, c.y * 1.6, c.z * .8) > .6 ? '#8d86a0' : null;
  for (let i = 0; i < 4; i++) { const x = hx - 4.2 + i * 3.3, l = [0, 1.2, .8, -1.2][i]; P.add(tube([[x + 1, -2, hz - 9, 2.1], [x + .5, 2.6, hz - 5, 1.9], [x + .2, 4 + l * .3, hz - .5, 1.65], [x, 3 + l * .2, hz + 3.6 + l, 1.45], [x - .1, .6, hz + 5.4 + l, 1.2], [x - .1, -1.4, hz + 5.8 + l, .8]], 9), '#77728a', { f: rk, j: .09 }); P.add(loft([[-.8, .75, .2], [.2, .85, .25], [.9, .5, .2]], 7), '#b9a58c', { p: [x - .1, 1.2, hz + 6.35 + l], r: [-.45, 0, 0], s: [1.1, 1.1, 1.2] }) }
  W.add(P.mesh());
  // dev
  const gi = giant(); gi.o.scale.setScalar(13.6); gi.o.position.set(-.5, 14.2, -62); gi.o.rotation.set(-.1, .1, .17); W.add(gi.o);
  // bitkiler
  const inst = (part, list, shadow = true) => { const g = part.geo(), m = new T.InstancedMesh(g, mat.d, list.length), o = new T.Object3D(), c = new T.Color(); list.forEach(([x, y, z, s, r, l = 1], i) => { o.position.set(x, y, z); o.scale.set(s, s * R(.85, 1.2), s); o.rotation.set(R(-.05, .05), r, R(-.05, .05)); o.updateMatrix(); m.setMatrixAt(i, o.matrix); m.setColorAt(i, c.setScalar(l * R(.85, 1.12))) }); m.castShadow = shadow; m.receiveShadow = true; m.frustumCulled = false; W.add(m) };
  const free = (x, z) => path(x, z) > .9 && Math.hypot(x, z + 3) > 10 && !(Math.abs(x) < 17.5 && z < -2 && z > -16.5 && Math.hypot(x, z + 3) < 16) && !(x > 9 && x < 25 && z < -12 && z > -32), spots = (n, f) => { const o = []; let g = 0; while (o.length < n && g++ < n * 30) { const q = f(); q && o.push(q) } return o };
  const pine = new Part(); pine.add(cyl(.12, .2, 1.2, 5), '#5a3b2a', { p: [0, .5, 0] }); for (let i = 0; i < 4; i++) pine.add(cone(1.25 - i * .27, 1.5, 7), '#2f5a48', { p: [0, 1.4 + i * .8, 0], r: [0, i, 0], top: '#5d8a4e', j: .1 });
  const birch = new Part(); birch.add(tube([[0, -.2, 0, .12], [.05, 1.6, 0, .09], [0, 3.1, .05, .04]], 5), '#e8e0d0', { f: (c, n, i) => i % 5 === 0 ? '#4a4240' : null }); for (const [x, y, z, r] of [[0, 3.2, 0, .85], [.5, 2.6, .2, .6], [-.45, 2.7, -.2, .62], [.1, 3.9, 0, .55]]) birch.add(ball(r, 1), '#d98d2b', { p: [x, y, z], s: [1, .9, 1], top: '#f0bd4a', j: .12 });
  const far = () => { const x = R(-60, 60), z = R(-52, 52); return free(x, z) && !(Math.abs(x) < 14 && z > 0 && z < 26) && [x, height(x, z) - .15, z, R(.8, 1.7), R(0, 6)] };
  // açık av alanları kalsın, ormanlar kümelensin
  const wood = () => { const q = far(); if (!q) return; const [x, , z] = q, rim = Math.max(Math.abs(x) / 47, Math.abs(z) / 47); return !(Math.abs(x) < 15 && z < -16) && (rim > 1 || noise(x * .11 + 3, z * .11) > .56) && q }, tr1 = spots(200, wood), tr2 = spots(80, wood); inst(pine, tr1); inst(birch, tr2); for (const [x, , z, s] of [...tr1, ...tr2]) solids.push([x, z, .4 * s]);
  // devin alnındaki orman
  gi.o.updateMatrixWorld(); const gp = gi.o.children[0].geometry.attributes.position, gn = gi.o.children[0].geometry.attributes.normal, br = spots(70, () => { const i = (rnd() * gp.count) | 0; if (gn.getY(i) < .62 || gp.getY(i) < -.25) return; const v = V(gp.getX(i), gp.getY(i), gp.getZ(i)); if (v.z > .72 && v.y < .5) return; v.applyMatrix4(gi.o.matrixWorld); return [v.x, v.y - .3, v.z, R(.7, 1.5), R(0, 6)] }); inst(pine, br, false);
  const tuft = new Part(); for (let i = 0; i < 5; i++) tuft.add(cone(.035, R(.28, .5), 3), '#8c9440', { p: [R(-.12, .12), .16, R(-.12, .12)], r: [R(-.4, .4), 0, R(-.4, .4)], top: '#e0c768' }); inst(tuft, spots(1000, () => { const a = R(0, TAU), d = R(5.2, 30), x = Math.cos(a) * d, z = Math.sin(a) * d - 2; return path(x, z) > .3 && !(z > 5 && Math.abs(x) < 6) && [x, height(x, z), z, R(.7, 1.6), a] }), false);
  const rock = new Part(); rock.add(ball(.6, 1), '#8f8480', { s: [1, .7, .85], j: .12, f: (c, n) => n.y > .75 ? '#8a9150' : null }); const rk1 = spots(110, () => { const x = R(-50, 50), z = R(-45, 50); return free(x, z) && !(Math.abs(x) < 13 && z < -16) && [x, height(x, z), z, R(.4, 2.2), R(0, 6)] }); inst(rock, rk1); for (const [x, , z, s] of rk1) if (s > .9) solids.push([x, z, .55 * s]);
  // bulutlar, kuşlar, közler
  const cm = new T.MeshBasicMaterial({ color: '#fff', transparent: true, opacity: .85, fog: false }), clouds = new T.Group(); for (let i = 0; i < 9; i++) { const g = new T.Group(); for (let k = 0; k < 6; k++) { const m = new T.Mesh(ball(1, 1), cm); m.position.set(k * 3 - 8 + R(-1, 1), R(-.6, .6), R(-1, 1)); m.scale.set(R(3, 5), R(.9, 1.7), R(2, 3)); g.add(m) } g.position.set(R(-95, 95), R(30, 52), R(-125, -95)); g.scale.setScalar(R(.8, 1.7)); clouds.add(g) } W.add(clouds); tick.push(t => clouds.position.x = Math.sin(t * .02) * 14);
  const bg = new T.BufferGeometry(); bg.setAttribute('position', new T.Float32BufferAttribute([-1, .3, 0, 0, 0, .25, 0, 0, -.2, 1, .3, 0, 0, 0, -.2, 0, 0, .25], 3)); const birds = Array.from({ length: 9 }, (_, i) => { const m = new T.Mesh(bg, new T.MeshBasicMaterial({ color: '#3a3038', side: T.DoubleSide })); W.add(m); return m }); tick.push((t, w) => birds.forEach((m, i) => { const a = t * .12 + i * .13, d = 20 + i * 1.3 + w * 60; m.position.set(Math.cos(a) * d, 17 + Math.sin(i * 5) * 2 + w * 30, -34 + Math.sin(a) * d * .5); m.rotation.y = -a; m.scale.set(.6, .6 + Math.sin(t * 7 + i * 2) * 1.5, .6); m.visible = w < .95 }));
  const N = 260, ep = new Float32Array(N * 3), es = Array.from({ length: N }, () => [R(-26, 26), R(0, 1), R(-46, 9), R(.3, 1)]), eg = new T.BufferGeometry(); eg.setAttribute('position', new T.BufferAttribute(ep, 3)); const em = new T.PointsMaterial({ map: glowTex, color: '#ffc27a', size: .34, transparent: true, depthWrite: false, blending: T.AdditiveBlending, opacity: .5 }), em0 = new T.Color('#ffe2ae'), em1 = new T.Color('#ff7a2a'), pts = new T.Points(eg, em); pts.frustumCulled = false; W.add(pts);
  tick.push((t, w) => { es.forEach(([x, y, z, s], i) => { const k = (y + t * s * lerp(.012, .07, w)) % 1; ep[i * 3] = x + Math.sin(t * .4 * s + i) * 1.4; ep[i * 3 + 1] = .4 + k * lerp(6, 20, w); ep[i * 3 + 2] = z }); eg.attributes.position.needsUpdate = true; em.color.lerpColors(em0, em1, w); em.size = lerp(.16, .42, w); em.opacity = lerp(.55, 1, w) });
  // gök
  const sky = new T.Mesh(new T.SphereGeometry(230, 32, 20), new T.ShaderMaterial({ side: T.BackSide, depthWrite: false, fog: false, uniforms: { w: U.wake, t: U.time }, vertexShader: 'varying vec3 p; void main(){p=normalize(position);gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}', fragmentShader: `varying vec3 p; uniform float w,t;
    float h(vec2 q){return fract(sin(dot(q,vec2(127.1,311.7)))*43758.5453);}
    void main(){float y=clamp(p.y,0.,1.); vec3 n=normalize(p);
      vec3 d=mix(vec3(1.,.78,.5),vec3(.98,.62,.42),smoothstep(0.,.1,y)); d=mix(d,vec3(.42,.7,.72),smoothstep(.06,.3,y)); d=mix(d,vec3(.1,.4,.52),smoothstep(.28,.9,y));
      float s=dot(n,normalize(vec3(-.62,.34,-.75))); d+=vec3(1.,.75,.4)*(smoothstep(.9975,.9985,s)*.9+pow(max(s,0.),24.)*.4);
      vec3 k=mix(vec3(.62,.13,.07),vec3(.2,.05,.13),smoothstep(0.,.22,y)); k=mix(k,vec3(.035,.03,.1),smoothstep(.15,.62,y));
      vec2 q=vec2(atan(n.x,-n.z)*60.,n.y*70.),c=floor(q); float r=h(c); vec2 o=fract(q)-.5; k+=step(.965,r)*smoothstep(.22,.0,length(o))*(.5+.5*sin(t*2.+r*90.))*smoothstep(.12,.4,y);
      float m=dot(n,normalize(vec3(.42,.5,-.76))); float cr=smoothstep(.9968,.9974,m)*(1.-smoothstep(.9966,.9974,dot(n,normalize(vec3(.455,.515,-.74))))); k+=vec3(1.,.72,.5)*cr+vec3(.5,.14,.06)*pow(max(m,0.),50.)*.5;
      gl_FragColor=vec4(mix(d,k,w),1.);
      #include <colorspace_fragment>
    }` })); W.add(sky);
  solids.push([-8.6, -5.4, 2.8], [-5.4, -12.6, 3.2], [7.2, -13, 2.9], [-14.2, -10.4, 2.6], [14, -9.6, 2.7], [8.5, -5.3, 1.15], [6.9, -3.5, .55], [9.9, -4.5, .5], [-7.4, 1, 1.5], [-4.4, -3.6, .8]); for (let i = 0; i < 4; i++) for (const z of [-28, -24, -20, -16.5]) solids.push([12.8 + i * 3.3, z, 1.9]);
  for (let i = 1; i < 7; i++) if (i !== 3 && i !== 4) { const a = -Math.PI * (.06 + i / 7 * .88); solids.push([Math.cos(a) * 6, 1.6 + Math.sin(a) * 5.4, .5]) }
  return { W, gi, solids, clouds: cm, tick: (t, w) => tick.forEach(f => f(t, w)) };
}
