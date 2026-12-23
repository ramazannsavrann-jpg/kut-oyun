// Dört sınıf ve bir yaratık. Ölçü: 1 birim = 1 metre, ön yüz +z.
import { T, V, R, TAU, Part, loft, tube, box, cone, cyl, ball, plate, fur, glow, mat, reseed, lerp } from './kit.js';

const steel = '#7d929c', iron = '#46525a', gold = '#d69a35', bone = '#e9dcc0', leather = '#5b3625', dark = '#2c2326', ember = '#ff7a1c', hot = '#ffd061';

// ---- ortak gövde parçaları ----
// bacak: kalça ve dizden bükülür
function legs({ w = 1, col, boot, lace, spread = .15 }) {
  const make = s => {
    const f = s > 0 ? .07 : -.05, A = new Part(), P = new Part();
    A.add(tube([[s * .1 * w, .99, 0, .115 * w, .125 * w], [s * spread * w, .52, .05 + f, .086 * w]], 7), col);
    P.add(tube([[s * spread * w, .57, .05 + f, .085 * w], [s * (spread + .03) * w, .3, .01 + f, .07 * w]], 7), col);
    P.add(tube([[s * (spread + .03) * w, .47, .03 + f, .098 * w, .105 * w], [s * (spread + .035) * w, .28, f, .083 * w, .092 * w], [s * (spread + .04) * w, .09, f, .07 * w, .08 * w], [s * (spread + .04) * w, 0, f, .08 * w, .1 * w]], 7), boot);
    P.add(tube([[s * (spread + .04) * w, .06, f - .06, .07 * w, .065], [s * (spread + .055) * w, .055, f + .1, .08 * w, .055], [s * (spread + .065) * w, .06, f + .2, .058 * w, .04], [s * (spread + .07) * w, .12, f + .27, .012, .012]], 7), boot);
    P.add(tube([[s * (spread + .03) * w, .44, .03 + f, .108 * w, .115 * w], [s * (spread + .03) * w, .49, .035 + f, .112 * w, .12 * w]], 7), lace);
    const hip = A.joint(s * .1 * w, .97, 0), knee = P.joint(s * spread * w, .53, .05 + f); knee.position.sub(hip.position); hip.add(knee); hip.knee = knee; return hip;
  };
  return { l: make(1), r: make(-1) };
}
const arm = (P, [a, b, c], { w = 1, col, skin, cuff, hand = skin }) => {
  const mid = (p, q, t) => [lerp(p[0], q[0], t), lerp(p[1], q[1], t), lerp(p[2], q[2], t)];
  P.add(tube([[...a, .085 * w], [...mid(a, b, .5), .08 * w], [...b, .062 * w]], 7), col);
  P.add(tube([[...b, .066 * w], [...mid(b, c, .35), .068 * w], [...mid(b, c, .92), .045 * w]], 7), cuff || col);
  P.add(ball(.062 * w, 1), hand, { p: c });
  const d = V(...c).sub(V(...b)).normalize();
  P.add(ball(.026 * w, 0), hand, { p: [c[0] + d.x * .03, c[1] + d.y * .03 + .03, c[2] + .05 * w] });
};
// baş: y = 0 çene altı ile alın arası orta
function head(P, y, { skin, brow = dark, eye = '#2a1a12', s = 1, z = 0, jaw = 1, paint, stern = 1, iris }) {
  const o = (x, yy, zz) => [x * s, y + yy * s, z + zz * s];
  P.add(loft([[-.15, .045 * jaw, .045, 0, .045], [-.125, .078 * jaw, .078, 0, .03], [-.06, .1 * jaw, .105, 0, .01], [.02, .112, .118], [.08, .11, .12, 0, -.004], [.14, .1, .115, 0, -.012], [.18, .06, .075, 0, -.016]], 10), skin, { p: [0, y, z], s, j: .035, f: paint });
  P.add(tube([[0, .055, .112, .014, .012], [0, 0, .138, .02, .02], [0, -.03, .142, .028, .02], [0, -.043, .118, .022, .012]], 5), skin, { p: [0, y, z], s, j: .04 });
  for (const m of [-1, 1]) {
    P.add(box(.048, .022, .012), '#f4ead8', { p: o(m * .046, .028, .112), r: [0, m * .28, 0], s, j: 0 });
    P.add(box(.021, .024, .012), iris || eye, { p: o(m * .044, .027, .1165), r: [0, m * .25, 0], s, j: 0 });
    P.add(box(.066, .015, .022), brow, { p: o(m * .05, .058, .113), r: [0, m * .3, m * .2 * stern], s });
    P.add(tube([[m * .11, .03, -.005, .01, .02], [m * .13, .03, -.02, .012, .03], [m * .118, -.03, -.008, .008, .016]], 5), skin, { p: [0, y, z], s });
  }
  P.add(box(.052, .009, .012), '#7d3b30', { p: o(0, -.077, .108), s, j: 0 });
}
const braid = (P, pts, r, col, ring) => {
  const c = new T.CatmullRomCurve3(pts.map(p => V(...p))), n = Math.max(4, Math.round(c.getLength() / (r * 1.5)));
  for (let i = 0; i <= n; i++) { const p = c.getPoint(i / n), k = r * (1 - .45 * i / n); P.add(ball(k, 0), col, { p: [p.x, p.y, p.z], r: [i, i * 2, 0], s: [1.15, .95, 1.15], j: .12 }) }
  const e = c.getPoint(1); P.add(cyl(r * .62, r * .62, r * 1.3, 6), ring, { p: [e.x, e.y, e.z], k: 'm' }); P.add(cone(r * .6, r * 2.6, 5), col, { p: [e.x, e.y - r * 1.9, e.z], r: [Math.PI, 0, 0] });
};
const collar = (P, y, rx, rz, n, len, a, b, z = 0) => { for (let i = 0; i < n; i++) { const t = i / n * TAU + R(-.1, .1), x = Math.cos(t), zz = Math.sin(t); P.add(cone(.045, len * R(.8, 1.25), 4), i % 3 ? a : b, { p: [x * rx, y + R(-.02, .02), z + zz * rz], r: [zz * 1.9, 0, -x * 1.9], j: .13 }) } };
const disc = (P, x, y, z, r, col, rx = Math.PI / 2, k = 'm') => { P.add(cyl(r, r, .02, 12), col, { p: [x, y, z], r: [rx, 0, 0], k }); P.add(cyl(r * .55, r * .7, .03, 12), col, { p: [x, y, z + .008], r: [rx, 0, 0], k }) };
const G = (...o) => { const g = new T.Group(); g.add(...o); return g };

// ---- ALP: öncü savaşçı ----
export function alp() {
  reseed(11);
  const teal = '#167f80', red = '#b3281f', cream = '#ecd9ae', skin = '#c98a5f';
  const L = new Part(), B = new Part(), H = new Part(), AL = new Part(), AR = new Part(), CP = new Part();
  const LG = legs({ w: 1.12, col: '#3b3336', boot: leather, lace: gold });
  // kaftan eteği: önü açık, kenarı işlemeli
  L.add(loft([[.42, .4, .34], [.5, .385, .325], [.75, .29, .24], [.98, .215, .175]], 16, { caps: false, skip: i => i === 15 }), teal, { f: (c, n, i) => c.y < .48 ? ((i >> 1) % 2 ? gold : red) : null, j: .06 });
  // zırh etekleri
  for (const s of [-1, 1]) for (let r = 0; r < 4; r++) for (let i = -2; i <= 2; i++) {
    const t = i * .2, rr = .25 + r * .035; L.add(box(.055, .1, .016), r % 2 ? steel : '#8fa3ab', { p: [s * Math.cos(t) * rr, .93 - r * .088, Math.sin(t) * rr * .9], r: [0, s > 0 ? Math.PI / 2 - t : -Math.PI / 2 + t, 0], k: 'm' });
  }
  // gövde ve pullu zırh
  const tr = [[.95, .205, .165], [1.06, .215, .165], [1.2, .265, .185], [1.34, .285, .185], [1.44, .21, .15], [1.52, .095, .095]];
  B.add(loft(tr, 12), '#3c2b2a');
  const at = y => { for (let i = 0; i < tr.length - 1; i++) if (y <= tr[i + 1][0]) { const t = (y - tr[i][0]) / (tr[i + 1][0] - tr[i][0]); return [lerp(tr[i][1], tr[i + 1][1], t), lerp(tr[i][2], tr[i + 1][2], t)] } return [.1, .1] };
  for (let r = 0; r < 6; r++) { const y = 1.08 + r * .066, [rx, rz] = at(y); for (let i = 0; i < 20; i++) { const t = (i + (r % 2) * .5) / 20 * TAU; B.add(box(.07, .085, .014), r % 2 ? steel : '#90a4ac', { p: [Math.cos(t) * (rx + .012), y, Math.sin(t) * (rz + .012)], r: [-.16, Math.PI / 2 - t, 0], k: 'm', j: .1 }) } }
  B.add(loft([[.94, .228, .185], [1.0, .235, .19], [1.055, .23, .182]], 12), red);
  B.add(cyl(.062, .062, .03, 8), gold, { p: [0, 1.0, .195], r: [Math.PI / 2, 0, 0], k: 'm' });
  B.add(tube([[.1, .99, .18, .035, .012], [.13, .8, .235, .045, .01], [.12, .62, .27, .055, .008]], 4), red, { top: '#d5463a' });
  for (const s of [-1, 1]) for (let i = 0; i < 3; i++) B.add(loft([[-.07, .125 - i * .008, .13], [-.01, .118 - i * .01, .122], [.05, .07, .075], [.07, .01, .01]], 9), i === 2 ? gold : steel, { p: [s * (.33 + (2 - i) * .035), 1.36 + i * .052, 0], r: [0, 0, -s * (.55 - i * .12)], k: 'm' });
  collar(B, 1.47, .17, .14, 30, .17, '#6d5038', '#a07c52', -.01);
  // pelerin
  // pelerin: pilili kumaş, altın bordür, sırtta koçboynuzu
  const cl = (u, t) => { const w = lerp(.21, .5, t ** .8), e = u * u; return [u * w, 1.47 - 1.27 * t, -.135 - .3 * t - .05 * t * t + e * (.1 + .13 * t) + Math.sin(u * 14) * .032 * t] }, cg = [], cn = 18, cm = 7;
  for (let j = 0; j < cm; j++) for (let i = 0; i < cn; i++) { const A = cl(i / cn * 2 - 1, j / cm), B1 = cl((i + 1) / cn * 2 - 1, j / cm), C = cl(i / cn * 2 - 1, (j + 1) / cm), D = cl((i + 1) / cn * 2 - 1, (j + 1) / cm); cg.push(...A, ...B1, ...C, ...B1, ...D, ...C) } for (let i = 0, n = cg.length; i < n; i += 9) cg.push(...cg.slice(i, i + 3), ...cg.slice(i + 6, i + 9), ...cg.slice(i + 3, i + 6)); // kumaşın iç yüzü
  const cgeo = new T.BufferGeometry(); cgeo.setAttribute('position', new T.Float32BufferAttribute(cg, 3)); CP.add(cgeo, red, { j: .05, f: (c, n, i) => { const x = (i >> 1) % cn, y = ((i >> 1) / cn | 0) % cm; return y === cm - 1 ? gold : x === 0 || x === cn - 1 ? '#7a1f18' : Math.sin((x + .5) / cn * 28 - 14) > .55 ? '#8f261d' : null } });
  const em = (pts, r) => CP.add(tube(pts.map(([u, t]) => { const p = cl(u, t); return [p[0], p[1], p[2] - .02, r, .008] }), 4), gold, { j: .05 }); for (const d of [-1, 1]) { em([[0, .62], [0, .36], [d * .16, .27], [d * .4, .27], [d * .5, .36], [d * .42, .45], [d * .26, .42], [d * .27, .36]], .021); em([[0, .6], [d * .2, .66], [d * .3, .74]], .018) } em([[0, .2], [0, .25]], .035);
  // baş
  head(H, 1.68, { skin, s: 1.1, jaw: 1.12, stern: 1.6, brow: '#231713' });
  for (const s of [-1, 1]) H.add(tube([[s * .008, 1.632, .15, .017, .014], [s * .05, 1.612, .14, .02, .014], [s * .088, 1.565, .11, .012, .01], [s * .098, 1.53, .1, .003]], 5), '#231713');
  H.add(cone(.04, .12, 5), '#231713', { p: [0, 1.51, .09], r: [2.95, 0, 0] });
  const n = 12; H.add(loft([[1.5, .16, .16, 0, -.01], [1.6, .15, .155, 0, -.005], [1.72, .14, .15]], n, { caps: false, skip: i => i >= n - 2 || i <= 0 || i === n - 3 }), iron, { k: 'm', j: .2 });
  H.add(loft([[1.755, .142, .152], [1.79, .145, .155], [1.795, .134, .142], [1.88, .113, .12], [1.95, .062, .066], [2.02, .022, .022], [2.09, .01, .01]], 12), steel, { k: 'm', f: (c, _, i) => c.y < 1.795 ? gold : null });
  H.add(box(.022, .1, .02), gold, { p: [0, 1.72, .165], k: 'm' });
  for (let i = 0; i < 9; i++) { const o = R(-.03, .03); H.add(tube([[0, 2.06, 0, .012], [o, 2.17, -.05, .024], [o * 2, 2.12, -.17, .026], [o * 3, 1.92 + R(-.05, .05), -.25, .018], [o * 3, 1.78 + R(-.08, .08), -.24, .002]], 4), i % 2 ? red : '#8d1d18', { j: .12 }) }
  // kalkan
  arm(AL, [[.33, 1.38, 0], [.47, 1.14, .06], [.4, 1.08, .3]], { w: 1.2, col: teal, skin, cuff: iron });
  const sh = { p: [.44, 1.02, .4], r: [Math.PI / 2 - .05, 0, -.32] };
  AL.add(loft([[-.03, .4], [.0, .41], [.012, .37]], 18), gold, { ...sh, k: 'm' });
  AL.add(loft([[.012, .365], [.05, .24], [.07, .1]], 18), red, { ...sh, f: (c, _, i) => { const k = ((i % 36) >> 1) % 6; return k < 3 ? teal : cream } });
  AL.add(loft([[.06, .11], [.1, .085], [.13, .03]], 10), steel, { ...sh, k: 'm' });
  // kılıç
  arm(AR, [[-.33, 1.38, 0], [-.52, 1.12, .02], [-.56, 1.12, .3]], { w: 1.2, col: teal, skin, cuff: iron });
  const sw = { p: [-.56, 1.12, .3], r: [.12, .35, .3] };
  AR.add(cyl(.02, .022, .2, 6), leather, sw); AR.add(box(.2, .028, .05), gold, { p: [-.585, 1.2, .31], r: sw.r, k: 'm', s: 1 });
  AR.add(plate([[.036, .08], [-.036, .08], [-.05, .4], [-.1, .75], [-.2, 1.08], [-.27, 1.2], [-.11, .99], [-.018, .74], [.024, .4]], .012, .007), '#dfe7ea', { ...sw, k: 'm', j: .04 });
  AR.add(ball(.032, 0), gold, { p: [-.527, 1.0, .285], k: 'm' });
  const cape = CP.joint(0, 1.46, -.12), b = B.joint(0, 1, 0), h = H.joint(0, 1.52, 0), l = AL.joint(.33, 1.38, 0), r = AR.joint(-.33, 1.38, 0);
  return { j: { b, h, l, r, LG, cape }, g: G(L.mesh(), LG.l, LG.r, b, h, l, r, cape), tick: t => { const q = Math.sin(t * 1.5); b.scale.set(1 + q * .006, 1 + q * .006, 1 + q * .012); l.position.y = 1.38 + q * .008; r.position.y = 1.38 + q * .008; l.rotation.x = q * .02; r.rotation.x = -q * .025; h.position.y = 1.52 + q * .008; h.rotation.y = Math.sin(t * .4) * .16; cape.rotation.x = .05 + Math.sin(t * 1.1) * .035; cape.rotation.z = Math.sin(t * .8) * .02 } };
}

// ---- KAM: davulcu şaman ----
export function kam() {
  reseed(23);
  const navy = '#253a66', turq = '#22a79f', red = '#b8332a', cream = '#efe2c2', skin = '#d8a176', hair = '#1d1719', pal = [red, turq, gold, cream, '#6f3f7c'];
  const L = new Part(), B = new Part(), H = new Part(), AL = new Part(), AR = new Part(), ST = [];
  const foot = s => { const F = new Part(); F.add(tube([[s * .11, .1, -.02, .07, .07], [s * .12, .055, .1, .075, .05], [s * .13, .06, .22, .05, .035], [s * .13, .13, .27, .01, .01]], 7), leather); return F.joint(s * .11, .9, 0) }, LG = { l: foot(1), r: foot(-1) };
  L.add(loft([[.07, .4, .36], [.17, .385, .345], [.27, .365, .325], [.6, .27, .23], [.98, .18, .15]], 18), navy, { f: (c, _, i) => c.y < .15 ? pal[(i >> 1) % 2 ? 2 : 0] : c.y < .25 ? ((i % 36) % 4 < 2 ? cream : turq) : null });
  B.add(loft([[.95, .175, .145], [1.05, .165, .135], [1.2, .205, .155], [1.33, .22, .15], [1.43, .15, .11], [1.52, .062, .065]], 12), navy);
  B.add(loft([[.94, .19, .16], [1.03, .185, .155]], 12), red, { f: (_, n, i) => (i >> 1) % 3 === 0 ? gold : null });
  // kuşaktan sarkan şeritler
  for (let i = 0; i < 22; i++) { const t = i / 22 * TAU, P = new Part(), x = Math.cos(t), z = Math.sin(t), l = R(.35, .72), w = R(.022, .036); P.add(tube([[x * .19, .97, z * .16, w, .008], [x * .255, .97 - l * .5, z * .225, w, .008], [x * .33, .97 - l, z * .3, w * 1.1, .006]], 4, { ref: [-z, 0, x] }), pal[i % 5], { j: .12 }); if (i % 2) P.add(cone(.024, .06, 6), gold, { p: [x * .33, .94 - l, z * .3], k: 'm' }); const o = P.joint(x * .19, .97, z * .16); o.userData = [z, -x, R(0, 6)]; ST.push(o) }
  // tunç aynalar
  disc(B, 0, 1.24, .165, .075, gold, Math.PI / 2 - .1); disc(B, -.115, 1.33, .13, .045, '#c47e33', Math.PI / 2 - .2); disc(B, .115, 1.33, .13, .045, '#c47e33', Math.PI / 2 - .2); disc(B, 0, 1.09, .15, .045, steel);
  collar(B, 1.42, .18, .13, 34, .19, '#d9cdb8', '#fbf4e4');
  for (const s of [-1, 1]) for (let i = 0; i < 7; i++) { const a = -.15 + i * .2; B.add(tube([[s * .2, 1.39, -.04, .012, .006], [s * (.25 + Math.cos(a) * .12), 1.4 + Math.sin(a) * .12, -.09, .034, .006], [s * (.25 + Math.cos(a) * .29), 1.4 + Math.sin(a) * .29, -.13, .004, .003]], 4, { ref: [0, 1, 0] }), i % 2 ? '#3a2c2b' : cream, { f: c => Math.hypot(c.x - s * .25, c.y - 1.4) > .2 ? (i % 2 ? turq : red) : null }) }
  // baş, yüz boyası, boynuzlu başlık
  head(H, 1.67, { skin, s: 1.13, jaw: .84, stern: .35, brow: hair, iris: '#1b7d78', paint: c => c.z > .06 && c.y > 1.665 && c.y < 1.72 && false ? turq : null });
  H.add(box(.012, .055, .008), turq, { p: [-.055, 1.64, .126], r: [0, -.3, 0], j: 0 }); H.add(box(.012, .055, .008), turq, { p: [.055, 1.64, .126], r: [0, .3, 0], j: 0 }); H.add(box(.012, .04, .01), red, { p: [0, 1.535, .121], j: 0 });
  H.add(loft([[1.5, .1, .06, 0, -.07], [1.6, .135, .1, 0, -.05], [1.74, .133, .125, 0, -.02], [1.84, .1, .1, 0, -.02]], 10), hair, { skip: 0 });
  H.add(loft([[1.755, .155, .158, 0, -.01], [1.81, .16, .164, 0, -.012], [1.86, .12, .125, 0, -.015], [1.9, .05, .05, 0, -.015]], 12), '#7b5638');
  fur(H, [[0, 1.775, -.01, .155], [0, 1.82, -.01, .155]], 60, .085, '#7b5638', '#b98d5c', { r: .024, down: .2 });
  H.add(loft([[1.745, .155, .16, 0, -.006], [1.772, .16, .165, 0, -.006]], 14), red, { f: (_, n, i) => (i >> 1) % 2 ? gold : null });
  for (let i = -4; i <= 4; i++) { const x = i * .029; for (let k = 0; k < (Math.abs(i) > 2 ? 5 : 1); k++) H.add(ball(.0105, 0), [turq, cream, red][k % 3], { p: [x * 1.12, 1.742 - k * .021, .156 - Math.abs(i) * .007], j: .05 }) }
  for (const s of [-1, 1]) {
    const beam = [[s * .08, 1.84, -.02], [s * .17, 1.96, -.05], [s * .31, 2.06, -.08], [s * .41, 2.22, -.05], [s * .4, 2.42, .02]], r = [.026, .025, .021, .016, .003];
    H.add(tube(beam.map((p, i) => [...p, r[i]]), 6), bone, { top: '#fff6df' });
    for (const [a, d] of [[1, [.02, .17, .1]], [2, [.03, .2, .02]], [2, [.12, .02, .09]], [3, [.13, .1, 0]]]) { const p = beam[a]; H.add(tube([[...p, .018], [p[0] + s * d[0] * .6, p[1] + d[1] * .55, p[2] + d[2] * .7, .013], [p[0] + s * d[0], p[1] + d[1], p[2] + d[2], .002]], 5), bone, { top: '#fff6df' }) }
    for (const [a, c] of [[2, red], [3, turq], [1, gold]]) { const p = beam[a]; H.add(tube([[p[0], p[1], p[2], .012, .005], [p[0] + s * .012, p[1] - .13, p[2] - .012, .015, .005], [p[0] - s * .01, p[1] - .25, p[2], .017, .004]], 4), c) }
    braid(H, [[s * .1, 1.66, .02], [s * .135, 1.5, .09], [s * .125, 1.33, .175], [s * .12, 1.1, .185]], .036, hair, gold);
  }
  // davul
  const drum = [.62, 1.3, .3];
  arm(AL, [[.23, 1.36, 0], [.44, 1.2, .05], [.62, 1.2, .2]], { w: .95, col: navy, skin, cuff: red });
  const dr = { p: drum, r: [Math.PI / 2 - .12, 0, -.42] };
  AL.add(loft([[-.05, .36], [.05, .36]], 18, { caps: false }), '#8a4b2b', dr); AL.add(loft([[.044, .372], [.058, .372]], 18), red, dr);
  AL.add(cyl(.345, .345, .012, 24), '#ead7ae', { ...dr, p: [drum[0] + .025, drum[1] + .005, drum[2] + .058], j: .04 });
  const Dm = new T.Object3D(); Dm.position.set(drum[0] + .029, drum[1] + .007, drum[2] + .068); Dm.rotation.set(-.12, .42, 0, 'YXZ'); Dm.updateMatrix();
  const mark = (x, y, w, h, c, r = 0) => { const v = V(x, y, 0).applyMatrix4(Dm.matrix); AL.add(box(w, h, .006), c, { p: [v.x, v.y, v.z], r: [-.12 * Math.cos(.42), .42, r], j: .05 }) };
  mark(0, 0, .016, .6, '#7c2a22'); mark(0, .02, .6, .016, '#7c2a22'); for (let i = 0; i < 8; i++) { const t = i / 8 * TAU + .39; mark(Math.cos(t) * .125, .02 + Math.sin(t) * .125, .06, .015, red, t) }
  for (const [x, y] of [[-.2, .15], [.2, .15], [-.17, -.17], [.17, -.17]]) { mark(x, y, .015, .1, '#22606a'); mark(x - .022, y + .03, .055, .013, '#22606a', .7); mark(x + .022, y + .03, .055, .013, '#22606a', -.7) }
  for (let i = 0; i < 7; i++) { const t = Math.PI + .3 + i * .42, x = drum[0] + Math.cos(t) * .34, y = drum[1] + Math.sin(t) * .37; AL.add(tube([[x, y, drum[2] - .1 * Math.cos(t), .014, .005], [x + .01, y - R(.12, .24), drum[2] - .1 * Math.cos(t), .02, .004]], 4), pal[i % 5]) }
  // tokmak
  arm(AR, [[-.23, 1.36, 0], [-.42, 1.24, .08], [-.4, 1.46, .25]], { w: .95, col: navy, skin, cuff: red });
  AR.add(tube([[-.42, 1.38, .23, .014], [-.36, 1.62, .32, .012], [-.33, 1.72, .36, .013]], 5), '#8a5a34'); AR.add(ball(.055, 1), cream, { p: [-.325, 1.75, .37], s: [1, 1.2, 1] }); AR.add(tube([[-.42, 1.38, .23, .012, .004], [-.44, 1.26, .23, .018, .004], [-.43, 1.14, .24, .02, .004]], 4), turq);
  for (const [P, s] of [[AL, 1], [AR, -1]]) for (let i = 0; i < 6; i++) { const t = i / 5, x = s * lerp(.27, .42, t), y = lerp(1.32, 1.2, t); P.add(tube([[x, y, .02, .015, .005], [x + s * .015, y - .15, -.02, .02, .005], [x + s * .02, y - R(.24, .4), -.03, .022, .004]], 4), pal[i % 5]) }
  // ruhlar
  const W = []; for (let i = 0; i < 3; i++) { const P = new Part(); P.add(ball(.045, 0), '#b8fff2', { k: 'e', s: [1, 1, 1.6] }); for (const s of [-1, 1]) P.add(plate([[0, 0], [s * .16, .05], [s * .05, -.04]], .004), '#5fe6d4', { k: 'e', r: [-1.3, 0, 0] }); P.add(cone(.03, .22, 4), '#2fb9ad', { k: 'e', p: [0, 0, -.16], r: [-Math.PI / 2, 0, 0] }); const m = P.mesh(false); m.add(glow('#3fe0cf', .7, .55)); W.push(m) }
  const b = B.joint(0, 1, 0), h = H.joint(0, 1.5, 0), l = AL.joint(.23, 1.36, 0), r = AR.joint(-.23, 1.36, 0), root = G(L.mesh(), LG.l, LG.r, b, h, l, r, ...ST, ...W);
  return { j: { b, h, l, r, LG }, g: root, tick: t => {
    const q = Math.sin(t * 1.3), k = (t * .9) % 1, hit = k < .12 ? k / .12 : Math.max(0, 1 - (k - .12) * 2.2);
    h.rotation.set(-.03 + q * .02, .12 + Math.sin(t * .5) * .14, Math.sin(t * .65) * .05); b.rotation.z = Math.sin(t * .65) * .015;
    r.rotation.set(.0, hit * .55, -hit * .12); l.rotation.y = -hit * .04;
    ST.forEach(o => { const [x, z, f] = o.userData, w = Math.sin(t * 1.7 + f) * .06 + .02; o.rotation.set(x * w, 0, z * w) });
    W.forEach((m, i) => { const a = t * .8 + i * TAU / 3, y = 1.5 + Math.sin(t * 1.1 + i * 2) * .45; m.position.set(Math.cos(a) * .95, y, Math.sin(a) * .8); m.rotation.y = -a; m.rotation.z = Math.sin(t * 7 + i) * .3 });
  } };
}

// ---- AVCI: okçu ve doğanı ----
export function avci() {
  reseed(31);
  const oc = '#c4642a', green = '#3f5a44', cream = '#eddcb6', skin = '#dca67d', hair = '#6b3119', fox = '#c8672a';
  const L = new Part(), B = new Part(), H = new Part(), AL = new Part(), AR = new Part(), CL = new Part(), BR = new Part(), F = new Part(), WL = new Part(), WR = new Part();
  const LG = legs({ w: .98, col: '#5a4c3b', boot: '#7a4a2c', lace: cream, spread: .16 });
  L.add(loft([[.58, .27, .24], [.64, .265, .232], [.8, .21, .18], [.96, .165, .14]], 14, { caps: false, skip: i => i === 13 || i === 0 }), oc, { f: c => c.y < .61 ? cream : null });
  B.add(loft([[.94, .165, .14], [1.04, .145, .12], [1.18, .185, .15], [1.27, .195, .155], [1.36, .19, .13], [1.43, .13, .1], [1.52, .056, .06]], 12), oc);
  B.add(loft([[1.03, .154, .128], [1.18, .194, .158], [1.3, .204, .156], [1.38, .19, .13]], 12, { caps: false, skip: i => i === 11 }), leather, { j: .1 });
  for (let i = 0; i < 5; i++) for (const s of [-1, 1]) B.add(box(.03, .008, .008), cream, { p: [s * .012, 1.08 + i * .052, .145 + i * .0035], r: [0, 0, s * .6] });
  B.add(loft([[.93, .176, .15], [.99, .178, .152]], 12), '#3a2620'); B.add(box(.07, .06, .02), gold, { p: [0, .96, .155], k: 'm' });
  B.add(tube([[-.16, 1.41, .08, .02, .01], [0, 1.2, .175, .02, .01], [.17, .98, .11, .02, .01]], 4), '#3a2620');
  // sadak
  B.add(tube([[.2, .98, -.08, .05, .05], [.25, .66, -.18, .06, .06]], 8), '#7a4a2c', { f: (c, _, i) => c.y > .93 ? cream : null }); for (let i = 0; i < 6; i++) { const x = .19 + R(-.03, .03), z = -.07 + R(-.03, .03); B.add(cyl(.005, .005, .24, 4), '#d8c08e', { p: [x - .01, 1.08, z + .02], r: [.25, 0, .12] }); for (let k = 0; k < 3; k++) B.add(box(.034, .075, .004), i % 2 ? '#c43a2c' : cream, { p: [x - .024, 1.17, z + .043], r: [.25, k * 1.05, .12] }) }
  CL.add(tube([[-.05, 1.45, -.1, .2, .03], [-.09, 1.2, -.19, .26, .03], [-.12, .9, -.25, .3, .035], [-.14, .62, -.3, .33, .02]], 8), green, { j: .1, f: c => c.y < .7 ? cream : null });
  collar(B, 1.42, .15, .11, 24, .13, '#8a4b25', '#d99a5c');
  // baş ve tilki börk
  head(H, 1.665, { skin, s: 1.12, jaw: .78, stern: .3, brow: '#4b2212', iris: '#3f6b3a' });
  H.add(loft([[1.5, .1, .06, 0, -.07], [1.62, .142, .105, 0, -.04], [1.76, .142, .135, 0, -.015]], 10), hair); for (const s of [-1, 1]) H.add(tube([[s * .06, 1.775, .125, .035, .02], [s * .115, 1.7, .095, .026, .02], [s * .118, 1.6, .075, .022, .018], [s * .1, 1.5, .08, .003]], 5), hair, { top: '#8f4a24' });
  H.add(loft([[1.79, .152, .157, 0, -.01], [1.88, .15, .155, 0, -.012], [1.97, .125, .13, 0, -.016], [2.02, .06, .065, 0, -.02], [2.035, .015, .015, 0, -.02]], 12), '#8f2b23', { top: '#b9472f', f: (c, n, i) => c.y > 2.02 ? gold : null });
  fur(H, [[0, 1.775, -.01, .152], [0, 1.83, -.01, .155]], 110, .085, fox, '#f0b069', { r: .024, down: .1 });
  H.add(tube([[-.04, 1.76, -.14, .035], [-.09, 1.62, -.23, .055], [-.12, 1.42, -.27, .068], [-.13, 1.24, -.25, .05], [-.13, 1.12, -.22, .004]], 7), fox, { f: c => c.y < 1.25 ? '#fff0d6' : null, j: .14 });
  braid(BR, [[.09, 1.63, .03], [.13, 1.48, .1], [.115, 1.3, .19], [.1, 1.02, .19]], .042, hair, gold);
  // yay
  arm(AL, [[.2, 1.37, 0], [.33, 1.14, -.02], [.4, .95, .16]], { w: .86, col: oc, skin, cuff: leather });
  const by = .95, bw = [[.0, .72, .16], [.05, .66, .1], [.1, .42, .1], [.03, .1, .16], [.0, 0, .17], [.03, -.1, .16], [.1, -.42, .1], [.05, -.66, .1], [.0, -.72, .16]];
  AL.add(tube(bw.map(([o, y, z], i) => [.4 + o * .45 - .0, by + y, z + o * 1.7 - .02, i % 8 ? .017 : .008, i % 8 ? .024 : .01]), 5), '#8c4f28', { f: c => Math.abs(c.y - by) < .1 ? '#2a1c1a' : Math.abs(Math.abs(c.y - by) - .45) < .05 ? gold : null });
  AL.add(tube([[.4, by + .7, .14, .003], [.4, by - .7, .14, .003]], 3), '#f6efdc');
  // doğan kolu
  arm(AR, [[-.2, 1.37, 0], [-.38, 1.2, .08], [-.44, 1.36, .28]], { w: .86, col: oc, skin, cuff: '#6a3b22', hand: '#6a3b22' });
  AR.add(tube([[-.39, 1.23, .12, .064], [-.43, 1.32, .23, .06]], 7), '#6a3b22', { f: (_, n, i) => (i >> 1) % 4 === 0 ? gold : null });
  const fp = [-.43, 1.43, .24];
  F.add(tube([[0, 0, -.05, .028, .03], [0, .07, -.03, .062, .066], [0, .17, .0, .07, .074], [0, .25, .02, .05, .052], [0, .3, .035, .046, .05], [0, .345, .035, .012, .012]], 8), '#5b4334', { p: fp, f: (c, n) => n.z > .35 && c.y < fp[1] + .24 ? (((c.y * 60) | 0) % 2 ? cream : '#c9a87a') : null });
  F.add(tube([[0, .305, .08, .014, .016], [0, .3, .115, .009, .01], [0, .278, .122, .001]], 5), gold, { p: fp });
  for (const s of [-1, 1]) { F.add(ball(.0105, 0), '#ffcf3a', { p: [fp[0] + s * .034, fp[1] + .312, fp[2] + .068], k: 'e', j: 0 }); F.add(cyl(.009, .007, .06, 4), gold, { p: [fp[0] + s * .025, fp[1] - .02, fp[2] - .02] }) }
  for (let i = -2; i <= 2; i++) F.add(tube([[0, .03, -.06, .012, .005], [i * .025, -.1, -.13, .02, .005], [i * .035, -.2, -.17, .012, .004]], 4), i % 2 ? '#3a2a22' : '#6a4d39', { p: fp });
  for (const [W, s] of [[WL, 1], [WR, -1]]) for (let i = 0; i < 6; i++) { const a = 1.0 - i * .27, l = .36 + (i < 3 ? i * .05 : (5 - i) * .045); W.add(tube([[s * .05, .2, -.01, .02, .008], [s * (.05 + Math.cos(a) * l * .55), .2 + Math.sin(a) * l * .55, -.05, .05, .007], [s * (.05 + Math.cos(a) * l), .2 + Math.sin(a) * l, -.09, .008, .004]], 4, { ref: [0, 1, 0] }), i % 2 ? '#4a3529' : '#6f5240', { p: fp, f: c => Math.hypot(c.x - fp[0], c.y - fp[1] - .2) > l * .82 ? '#231a18' : null }) }
  const b = B.joint(0, 1, 0), h = H.joint(0, 1.5, 0), l = AL.joint(.2, 1.37, 0), r = AR.joint(-.2, 1.37, 0), cl = CL.joint(-.05, 1.45, -.1), br = BR.joint(.09, 1.63, .03), f = F.joint(...fp), wl = WL.joint(fp[0] + .05, fp[1] + .2, fp[2]), wr = WR.joint(fp[0] - .05, fp[1] + .2, fp[2]);
  for (const o of [f, wl, wr]) { o.position.sub(r.position); r.add(o) }
  return { j: { b, h, l, r, LG }, g: G(L.mesh(), LG.l, LG.r, b, h, l, r, cl, br), tick: t => { const q = Math.sin(t * 1.6), k = (t % 6), fl = k < 1.3 ? Math.sin(k / 1.3 * Math.PI) * Math.abs(Math.sin(k * 11)) : 0; b.scale.z = 1 + q * .012; h.rotation.set(-.04, -.22 + Math.sin(t * .45) * .2, 0); br.rotation.z = Math.sin(t * 1.1) * .03; cl.rotation.x = .05 + Math.sin(t * 1.2) * .04; r.rotation.x = q * .02; l.rotation.x = -q * .015; f.rotation.y = Math.sin(t * .7) * .3; wl.rotation.z = -.25 + fl * .75; wr.rotation.z = .25 - fl * .75; wl.rotation.y = .35 - fl * .3; wr.rotation.y = -.35 + fl * .3 } };
}

// ---- OCAKLI: savaşan demirci ----
export function ocakli() {
  reseed(47);
  const skin = '#b0704a', apron = '#6d3d25', ash = '#3a3536', beard = '#3a1d14';
  const L = new Part(), B = new Part(), H = new Part(), AL = new Part(), AR = new Part();
  const LG = legs({ w: 1.45, col: ash, boot: '#46302a', lace: iron, spread: .14 });
  L.add(loft([[.6, .35, .29], [.8, .31, .255], [.99, .275, .22]], 12), '#4a4244');
  const tr = [[.95, .27, .22], [1.1, .305, .255], [1.25, .325, .25], [1.4, .345, .22], [1.5, .27, .17], [1.58, .135, .12]];
  B.add(loft(tr, 14), skin, { j: .05 });
  for (const s of [-1, 1]) B.add(ball(.13, 1), skin, { p: [s * .13, 1.39, .13], s: [1.05, .75, .75], j: .05 });
  // önlük
  const ap = new Part(); ap.add(loft([[.42, .36, .335], [.7, .35, .315], [.98, .3, .262], [1.12, .325, .285], [1.32, .26, .255]], 14, { caps: false, skip: i => i > 2 && i < 10 }), apron, { f: (c, _, i) => c.y < .5 ? '#8f5a36' : null, j: .1 });
  for (const s of [-1, 1]) ap.add(tube([[s * .17, 1.31, .235, .028, .012], [s * .2, 1.5, .1, .028, .012], [s * .17, 1.54, -.06, .028, .012]], 4), '#8f5a36');
  ap.add(cyl(.1, .1, .012, 6), '#8f5a36', { p: [0, 1.2, .285], r: [Math.PI / 2 - .12, 0, 0] }); for (const [x, y, w, h, r] of [[0, 1.2, .016, .13, 0], [-.03, 1.23, .07, .014, .7], [.03, 1.23, .07, .014, -.7]]) ap.add(box(w, h, .012), hot, { p: [x, y, .295], r: [-.12, 0, r], k: 'e', j: 0 });
  B.add(loft([[.96, .3, .25], [1.04, .312, .262]], 14), '#2f2220'); B.add(cyl(.075, .075, .03, 6), iron, { p: [0, 1.0, .272], r: [Math.PI / 2, 0, 0], k: 'm' });
  for (const [x, l] of [[-.22, .28], [-.28, .2], [.25, .24]]) { B.add(cyl(.013, .013, l, 5), '#8a5a34', { p: [x, .9, .19], r: [.05, 0, x * .3] }); B.add(box(.075, .045, .045), iron, { p: [x, .9 - l / 2, .2], k: 'm' }) }
  // sırt ocağı
  B.add(loft([[1.0, .2, .15, 0, -.36], [1.12, .235, .18, 0, -.37], [1.42, .235, .18, 0, -.37], [1.58, .15, .12, 0, -.36], [1.66, .075, .075, 0, -.36], [1.98, .065, .065, 0, -.37], [2.0, .085, .085, 0, -.37], [2.05, .085, .085, 0, -.37]], 9), iron, { k: 'm', j: .13, f: c => c.y > 1.38 && c.y < 1.5 ? '#6b4a2b' : null });
  for (const s of [-1, 1]) { for (let i = 0; i < 4; i++) B.add(box(.012, .045, .16), i % 2 ? ember : hot, { p: [s * .226, 1.16 + i * .065, -.37], k: 'e' }); B.add(tube([[s * .2, 1.5, -.2, .03, .015], [s * .24, 1.53, 0, .032, .015], [s * .26, 1.4, .17, .03, .015], [s * .3, 1.1, .1, .03, .015], [s * .22, 1.06, -.22, .03, .015]], 4), '#2f2220') }
  B.add(cyl(.06, .06, .02, 8), hot, { p: [0, 2.055, -.37], k: 'e' });
  // baş
  head(H, 1.72, { skin, s: 1.13, jaw: 1.16, stern: 1.5, brow: beard, z: .03, iris: '#c8561a' });
  H.add(loft([[1.8, .134, .143, 0, .024], [1.84, .134, .143, 0, .024]], 12), '#8c2a20', { s: 1 });
  H.add(tube([[-.1, 1.82, -.1, .03, .012], [-.16, 1.72, -.17, .034, .012], [-.15, 1.6, -.19, .04, .008]], 4), '#8c2a20');
  for (let i = 0; i < 46; i++) { const a = R(-1.25, 1.25), d = R(0, 1), x = Math.sin(a) * .125, y = 1.625 - d * .05 - Math.cos(a) * .02, z = .035 + Math.cos(a) * .105, l = R(.12, .26) * (1.15 - Math.abs(a) * .5), tip = i % 4 === 0; H.add(tube([[x, y, z, .03], [x * .95, y - l * .5, z + .035, .024], [x * .65, y - l, z + .02, .002]], 4), beard, { j: .2, f: c => tip && c.y < y - l * .62 ? ember : null, k: 'd' }); if (tip) H.add(ball(.011, 0), hot, { p: [x * .66, y - l * .97, z + .024], k: 'e' }) }
  for (const s of [-1, 1]) H.add(tube([[s * .01, 1.668, .19, .022, .018], [s * .065, 1.645, .175, .025, .018], [s * .12, 1.6, .13, .014], [s * .135, 1.57, .12, .003]], 5), beard);
  // demir yumruk
  arm(AL, [[.4, 1.42, 0], [.6, 1.17, -.05], [.5, .98, .17]], { w: 1.75, col: skin, skin, cuff: iron, hand: iron });
  AL.add(tube([[.61, 1.22, -.06, .14], [.585, 1.1, .02, .15], [.52, 1.01, .13, .115]], 8), iron, { k: 'm', f: (_, n, i) => (i >> 1) % 5 === 0 ? gold : null }); AL.add(ball(.125, 1), '#5e6c74', { p: [.49, .96, .2], k: 'm' }); for (let i = 0; i < 4; i++) AL.add(box(.045, .06, .05), steel, { p: [.42 + i * .045, .955 - i * .006, .31 - i * .022], r: [.2, .45, 0], k: 'm' });
  AL.add(loft([[-.09, .165, .165], [0, .15, .15], [.075, .07, .07]], 8), iron, { p: [.44, 1.45, 0], r: [0, 0, -.6], k: 'm' });
  // köz kol ve örs çekici
  const sh = [-.4, 1.42, 0], el = [-.6, 1.18, .1], wr = [-.47, 1.34, .32];
  arm(AR, [sh, el, wr], { w: 1.7, col: skin, skin, cuff: '#8b4a30' });
  const vein = pts => AR.add(tube(pts.map((p, i) => [...p, i === pts.length - 1 ? .003 : .014]), 4), ember, { k: 'e', top: hot });
  vein([[-.44, 1.49, .1], [-.5, 1.42, .13], [-.5, 1.35, .155], [-.57, 1.3, .16], [-.57, 1.22, .205]]); vein([[-.52, 1.44, .06], [-.58, 1.37, .09], [-.63, 1.3, .1], [-.66, 1.2, .14]]); vein([[-.66, 1.17, .18], [-.62, 1.23, .25], [-.6, 1.24, .3], [-.53, 1.32, .37]]); vein([[-.5, 1.35, .155], [-.45, 1.29, .15], [-.46, 1.24, .13]]);
  const a0 = V(-.36, 1.18, .5), a1 = V(-.72, 1.86, -.32), dir = a1.clone().sub(a0).normalize(), q = new T.Quaternion().setFromUnitVectors(V(0, 1, 0), dir), e = new T.Euler().setFromQuaternion(q);
  AR.add(tube([[a0.x, a0.y, a0.z, .026], [a1.x, a1.y, a1.z, .03]], 7), '#6b4024', { f: (_, n, i) => 0 }); AR.add(ball(.042, 0), gold, { p: [a0.x, a0.y, a0.z], k: 'm' });
  const hr = { p: [a1.x, a1.y, a1.z], r: [e.x, e.y, e.z] };
  AR.add(loft([[-.14, .24, .15], [-.11, .27, .17], [.11, .27, .17], [.14, .24, .15]], 4, { ph: Math.PI / 4 }), '#56636b', { ...hr, k: 'm', s: [1.15, 1.1, 1.15] });
  for (const s of [-1, 1]) { const v = V(s * .222, 0, 0).applyQuaternion(q).add(a1); AR.add(box(.02, .2, .19), ember, { p: [v.x, v.y, v.z], r: hr.r, k: 'e', f: (c, n, i) => i % 2 ? hot : null }) }
  for (const z of [-1, 1]) for (const [x, y, w, h, r] of [[0, 0, .018, .17, 0], [-.04, .04, .09, .016, .7], [.04, .04, .09, .016, -.7]]) { const o = new T.Object3D(); o.quaternion.copy(q); o.rotateZ(r); const v = V(x, y, z * .143).applyQuaternion(q).add(a1); AR.add(box(w, h, .012), hot, { p: [v.x, v.y, v.z], r: [o.rotation.x, o.rotation.y, o.rotation.z], k: 'e', j: 0 }) }
  const b = B.joint(0, 1, 0), pa = ap.joint(0, 1.1, 0), h = H.joint(0, 1.58, 0), l = AL.joint(.4, 1.42, 0), r = AR.joint(-.4, 1.42, 0), smoke = [];
  const fire = glow('#ff8a2a', .8, .7); fire.position.set(0, 2.15, -.37); const g = G(L.mesh(), LG.l, LG.r, b, pa, h, l, r, fire);
  for (let i = 0; i < 6; i++) { const s = glow('#ffb35c', .07, 1); smoke.push(s); g.add(s) }
  return { j: { b, h, l, r, LG }, g, tick: t => { const q = Math.sin(t * 1.2); b.scale.set(1 + q * .008, 1, 1 + q * .016); h.rotation.set(.04, -.08 + Math.sin(t * .38) * .18, 0); l.position.y = r.position.y = 1.42 + q * .01; r.rotation.x = q * .018; fire.material.opacity = .55 + .2 * Math.sin(t * 9) * Math.sin(t * 5.3); smoke.forEach((s, i) => { const k = (t * .45 + i / 6) % 1; s.position.set(Math.sin(i * 9 + t * 2) * .12 * k, 2.08 + k * .9, -.37 - k * .25); s.material.opacity = 1 - k }) } };
}

// ---- KARAKONCOLOS: yol kesen kış yaratığı ----
export function karakoncolos() {
  reseed(59);
  const f0 = '#2b2632', f1 = '#8697ad', hide = '#5a4b58';
  const B = new Part(), H = new Part(), J = new Part(), AL = new Part(), AR = new Part();
  const leg = s => { const L = new Part();
    const p = [[s * .22, .95, -.15, .2], [s * .33, .58, .08, .15], [s * .34, .3, -.12, .1], [s * .36, .1, -.05, .1]]; L.add(tube(p, 7), f0); fur(L, p, 95, .19, f0, f1, { r: .042 });
    L.add(tube([[s * .36, .09, -.14, .12, .09], [s * .38, .08, .1, .15, .08], [s * .39, .06, .22, .11, .05]], 7), hide); for (let i = -1; i <= 1; i++) L.add(cone(.033, .16, 5), bone, { p: [s * .39 + i * .085, .05, .3], r: [1.75, 0, 0] });
    return L.joint(s * .22, .95, -.15);
  }, LG = { l: leg(1), r: leg(-1) };
  const body = [[0, .85, -.2, .34, .3], [0, 1.2, -.2, .46, .4], [0, 1.6, -.1, .56, .44], [0, 1.95, .08, .44, .38], [0, 2.1, .28, .24, .24]]; B.add(tube(body, 10), f0); fur(B, body, 210, .28, f0, f1, { r: .06, back: .35 });
  // çan dizisi
  for (let i = 0; i < 9; i++) { const a = -1.15 + i * .29, x = Math.sin(a) * .5, y = 1.72 - Math.cos(a) * .3, z = .4 + Math.cos(a) * .16; B.add(cone(.062, .12, 7), i % 2 ? gold : '#a8702d', { p: [x, y, z], k: 'm' }); B.add(ball(.022, 0), iron, { p: [x, y - .07, z], k: 'm' }) } B.add(tube(Array.from({ length: 9 }, (_, i) => { const a = -1.15 + i * .29; return [Math.sin(a) * .5, 1.79 - Math.cos(a) * .3, .4 + Math.cos(a) * .15, .02] }), 5), '#6e2a22');
  // baş
  H.add(tube([[0, 2.02, .2, .24, .22], [0, 2.04, .42, .27, .24], [0, 2.0, .6, .24, .17], [0, 1.96, .74, .15, .1]], 9), hide, { j: .1 }); fur(H, [[0, 2.02, .1, .26], [0, 2.08, .36, .26]], 120, .22, f0, f1, { r: .045, back: .6, down: .1 });
  H.add(tube([[0, 2.08, .66, .05, .05], [0, 2.0, .8, .075, .06], [0, 1.95, .8, .06, .03]], 6), '#7a4a55');
  for (const s of [-1, 1]) {
    H.add(ball(.052, 1), '#ffe27a', { p: [s * .12, 2.1, .62], k: 'e', s: [1, .8, .6], j: .02 }); H.add(box(.014, .06, .02), '#2a1408', { p: [s * .118, 2.1, .655], j: 0 }); H.add(box(.16, .05, .1), f0, { p: [s * .125, 2.17, .6], r: [.2, 0, s * .35] });
    const gl = glow('#ffc23a', .34, .6); gl.position.set(s * .12, 2.1, .67); (H.lights ??= []).push(gl);
    H.add(tube([[s * .17, 2.2, .28, .085], [s * .36, 2.38, .16, .08], [s * .54, 2.32, .02, .066], [s * .58, 2.12, .02, .05], [s * .48, 2.0, .16, .034], [s * .4, 2.06, .28, .004]], 7), '#6b5a48', { top: '#b7a27f', j: .16 });
    H.add(tube([[s * .22, 2.12, .3, .05, .03], [s * .42, 2.12, .22, .07, .02], [s * .56, 2.02, .14, .004]], 5), hide);
    for (let i = 0; i < 4; i++) H.add(cone(.017, i === 1 ? .11 : .06, 4), bone, { p: [s * (.03 + i * .045), 1.9, .76 - i * .05], r: [Math.PI, 0, 0] });
  }
  J.add(tube([[0, 1.86, .3, .2, .08], [0, 1.8, .52, .2, .06], [0, 1.82, .7, .13, .035]], 8), hide); J.add(box(.26, .02, .3), '#5e1f24', { p: [0, 1.87, .52], r: [.05, 0, 0] }); for (const s of [-1, 1]) for (let i = 0; i < 4; i++) J.add(cone(.017, i === 2 ? .12 : .06, 4), bone, { p: [s * (.04 + i * .04), 1.89, .72 - i * .07] }); for (let i = 0; i < 24; i++) J.add(cone(.03, R(.14, .28), 4), i % 3 ? f0 : f1, { p: [R(-.15, .15), 1.72, R(.42, .68)], r: [Math.PI - .2, 0, R(-.2, .2)] });
  // kollar, fener
  for (const [P, s] of [[AL, 1], [AR, -1]]) {
    const p = s > 0 ? [[.5, 1.72, .05, .2], [.78, 1.25, .1, .15], [.82, .85, .35, .12], [.78, .62, .55, .11]] : [[-.5, 1.72, .05, .2], [-.86, 1.38, .12, .15], [-.88, 1.36, .52, .12], [-.78, 1.5, .78, .1]];
    P.add(tube(p, 7), f0); fur(P, p.slice(0, 3), 90, .24, f0, f1, { r: .05 }); const h = p[3]; P.add(ball(.13, 1), hide, { p: h }); for (let i = 0; i < 4; i++) { const x = h[0] + (i - 1.5) * .065; P.add(tube([[x, h[1], h[2] + .08, .032], [x, h[1] - .1, h[2] + .14, .027], [x, h[1] - .2, h[2] + .11, .002]], 5), '#e0d2b4', { f: c => c.y > h[1] - .1 ? hide : null }) }
  }
  const lp = [-.78, 1.0, .84], fe = new Part(); fe.add(tube([[lp[0], 1.4, lp[2], .008], [lp[0], lp[1] + .16, lp[2], .008]], 4), iron); fe.add(loft([[lp[1] - .15, .1], [lp[1] - .12, .1]], 6), iron, { p: [lp[0], 0, lp[2]], k: 'm' }); fe.add(loft([[lp[1] + .1, .11], [lp[1] + .17, .02]], 6), iron, { p: [lp[0], 0, lp[2]], k: 'm' }); fe.add(cyl(.075, .075, .2, 6), hot, { p: [lp[0], lp[1] - .01, lp[2]], k: 'e' }); for (let i = 0; i < 6; i++) fe.add(cyl(.008, .008, .23, 4), iron, { p: [lp[0] + Math.cos(i * TAU / 6) * .092, lp[1] - .01, lp[2] + Math.sin(i * TAU / 6) * .092], k: 'm' });
  const b = B.joint(0, 1, -.15), h = H.joint(0, 2.0, .2), j = J.joint(0, 1.9, .3), l = AL.joint(.5, 1.72, .05), r = AR.joint(-.5, 1.72, .05), fn = fe.joint(lp[0], 1.4, lp[2]); H.lights.forEach(g => h.inner.add(g)); const lg = glow('#ffb84a', 1.1, .7); lg.position.set(...lp); fn.inner.add(lg); fn.position.sub(r.position); r.add(fn); j.position.sub(h.position); h.add(j);
  return { j: { b, h, l, r, LG }, g: G(LG.l, LG.r, b, h, l, r), tick: t => { const q = Math.sin(t * 1.1); b.scale.set(1 + q * .015, 1 + q * .01, 1 + q * .025); h.rotation.set(q * .03, Math.sin(t * .5) * .22, Math.sin(t * .33) * .14); j.rotation.x = .1 + Math.max(0, Math.sin(t * .9)) * .16; l.rotation.x = q * .03; r.rotation.x = -.05 + q * .03; fn.rotation.z = Math.sin(t * 1.6) * .16; lg.material.opacity = .6 + .12 * Math.sin(t * 8) } };
}
