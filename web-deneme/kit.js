// Geometri takımı: her şey koddan üretilir, hazır model yoktur.
import * as T from 'https://cdn.jsdelivr.net/npm/three@0.180.0/build/three.module.min.js';
export { T };
export const TAU = Math.PI * 2;
let seed = 7;
export const reseed = s => { seed = s };
export const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
export const R = (a, b) => a + (b - a) * rnd();
export const V = (x, y, z) => new T.Vector3(x, y, z);
export const lerp = (a, b, t) => a + (b - a) * t;
export const clamp = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x));
export const smooth = (a, b, x) => { const t = clamp((x - a) / (b - a)); return t * t * (3 - 2 * t) };

// ---- biçimler ----
function skin(rings, caps, skip) {
  const p = [], n = rings[0].length, t = (a, b, c) => p.push(a.x, a.y, a.z, b.x, b.y, b.z, c.x, c.y, c.z);
  for (let j = 0; j < rings.length - 1; j++) for (let i = 0; i < n; i++) {
    if (skip && skip(i, j)) continue;
    const k = (i + 1) % n, a = rings[j][i], b = rings[j][k], c = rings[j + 1][i], d = rings[j + 1][k];
    t(a, c, b); t(b, c, d);
  }
  if (caps) for (const [r, up] of [[rings[0], 0], [rings.at(-1), 1]]) {
    const c = r.reduce((s, v) => s.add(v), V(0, 0, 0)).multiplyScalar(1 / n);
    for (let i = 0; i < n; i++) { const k = (i + 1) % n; up ? t(c, r[k], r[i]) : t(c, r[i], r[k]) }
  }
  const g = new T.BufferGeometry();
  g.setAttribute('position', new T.Float32BufferAttribute(p, 3));
  return g;
}
// halkalar: [y, rx, rz, cx, cz]; ön yüz +z
export const loft = (rings, n = 8, { ph = 0, caps = true, skip } = {}) => skin(rings.map(([y, rx, rz = rx, cx = 0, cz = 0]) =>
  Array.from({ length: n }, (_, i) => { const a = (i + .5) / n * TAU + ph + Math.PI / 2; return V(cx + Math.cos(a) * rx, y, cz + Math.sin(a) * rz) })), caps, skip);
// yol: [x, y, z, r, r2]; r yaklaşık x yönünde, r2 z yönünde
export const tube = (pts, n = 6, { ref = [1, 0, 0], caps = true, skip } = {}) => {
  const P = pts.map(p => V(p[0], p[1], p[2])), rf = V(...ref);
  return skin(P.map((c, i) => {
    const d = P[Math.min(i + 1, P.length - 1)].clone().sub(P[Math.max(i - 1, 0)]).normalize();
    let u = rf.clone().addScaledVector(d, -rf.dot(d));
    if (u.lengthSq() < .02) u = V(0, 0, 1).addScaledVector(d, -d.z);
    u.normalize(); const w = u.clone().cross(d), r = pts[i][3], r2 = pts[i][4] ?? r;
    return Array.from({ length: n }, (_, k) => { const a = (k + .5) / n * TAU + Math.PI / 2; return c.clone().addScaledVector(u, Math.cos(a) * r).addScaledVector(w, Math.sin(a) * r2) });
  }), caps, skip);
};
export const box = (x, y, z) => new T.BoxGeometry(x, y, z);
export const cone = (r, h, n = 5) => new T.ConeGeometry(r, h, n);
export const cyl = (a, b, h, n = 8) => new T.CylinderGeometry(a, b, h, n);
export const ball = (r, d = 1) => new T.IcosahedronGeometry(r, d);
export const plate = (pts, depth, bevel = 0) => {
  const s = new T.Shape(pts.map(p => new T.Vector2(p[0], p[1])));
  const g = new T.ExtrudeGeometry(s, { depth, bevelEnabled: bevel > 0, bevelSize: bevel, bevelThickness: bevel, bevelSegments: 1 });
  return g.translate(0, 0, -depth / 2);
};

// ---- malzemeler: köşe renkli, kenar ışıklı ----
export const U = { rim: { value: new T.Color('#ffd9a8') }, rimK: { value: .5 }, wake: { value: 0 }, time: { value: 0 }, cut: { value: 0 } };
const rimmed = (m, glow) => {
  m.onBeforeCompile = s => {
    Object.assign(s.uniforms, { uRim: U.rim, uRimK: U.rimK, uWake: U.wake, uTime: U.time, uCut: U.cut });
    s.fragmentShader = s.fragmentShader
      .replace('void main() {', `uniform vec3 uRim; uniform float uRimK,uWake,uTime,uCut; ${glow ? 'varying float vGlow;' : ''}\nvoid main() {
        if(uCut>0.&&vViewPosition.z<uCut-1.9&&length(vViewPosition.xy/vViewPosition.z)<.2&&(mod(gl_FragCoord.x,3.)>=1.||mod(gl_FragCoord.y,3.)>=1.)) discard; // kamera ile oyuncu arasındakini seyrelt`)
      .replace('#include <opaque_fragment>', `float rm=pow(1.-clamp(dot(normal,normalize(vViewPosition)),0.,1.),3.);
        outgoingLight+=uRim*rm*uRimK*(.35+.65*clamp(normal.y+.35,0.,1.));
        ${glow ? 'outgoingLight+=vec3(2.6,.55,.08)*vGlow*uWake*(.75+.25*sin(uTime*2.));' : ''}
        #include <opaque_fragment>`);
    if (glow) s.vertexShader = s.vertexShader.replace('void main() {', 'attribute float glow; varying float vGlow;\nvoid main() { vGlow=glow;');
  };
  return m;
};
export const mat = {
  d: rimmed(new T.MeshLambertMaterial({ vertexColors: true, side: T.DoubleSide })),
  m: rimmed(new T.MeshPhongMaterial({ vertexColors: true, side: T.DoubleSide, shininess: 30, specular: '#5d5a55' })),
  g: new T.MeshLambertMaterial({ vertexColors: true, side: T.DoubleSide }), // zemin: kenar ışığı yok
  e: new T.MeshBasicMaterial({ vertexColors: true, side: T.DoubleSide }),
  rock: rimmed(new T.MeshLambertMaterial({ vertexColors: true, side: T.DoubleSide }), true),
};

// ---- parça: üçgenleri malzemeye göre toplar ----
const M = new T.Matrix4(), Q = new T.Quaternion(), E = new T.Euler(), S = V(1, 1, 1), a = V(0, 0, 0), b = V(0, 0, 0), c = V(0, 0, 0), nr = V(0, 0, 0), ce = V(0, 0, 0);
export class Part {
  constructor() { this.b = {} }
  // k: d mat, m metal, e ışıyan · j: yüz başına ton oynaması · top: üst renk · f: yüz rengi işlevi
  add(g, col, { p = [0, 0, 0], r = [0, 0, 0], s = 1, k = 'd', j = .07, top, f } = {}) {
    if (g.index) g = g.toNonIndexed();
    s = Array.isArray(s) ? s : [s, s, s];
    M.compose(V(...p), Q.setFromEuler(E.set(...r)), S.set(...s));
    const o = this.b[k] ??= { p: [], c: [] }, q = g.attributes.position, A = new T.Color(col), B = top && new T.Color(top), out = new T.Color(), flip = s[0] * s[1] * s[2] < 0;
    let lo = 1e9, hi = -1e9;
    if (B) for (let i = 0; i < q.count; i++) { const y = a.fromBufferAttribute(q, i).applyMatrix4(M).y; lo = Math.min(lo, y); hi = Math.max(hi, y) }
    for (let i = 0; i < q.count; i += 3) {
      a.fromBufferAttribute(q, i).applyMatrix4(M); b.fromBufferAttribute(q, i + 1).applyMatrix4(M); c.fromBufferAttribute(q, i + 2).applyMatrix4(M);
      if (flip) { ce.copy(b); b.copy(c); c.copy(ce) }
      ce.copy(a).add(b).add(c).multiplyScalar(1 / 3);
      nr.copy(b).sub(a).cross(c.clone().sub(a)); if (nr.lengthSq() < 1e-14) continue; nr.normalize();
      const got = f && f(ce, nr, i / 3); got ? out.set(got) : out.copy(A);
      if (B && !got) out.lerp(B, clamp((ce.y - lo) / (hi - lo || 1)));
      out.multiplyScalar(1 + (rnd() - .5) * 2 * j);
      o.p.push(a.x, a.y, a.z, b.x, b.y, b.z, c.x, c.y, c.z);
      for (let v = 0; v < 3; v++) o.c.push(out.r, out.g, out.b);
    }
    return this;
  }
  geo(k = 'd') {
    const o = this.b[k], g = new T.BufferGeometry();
    g.setAttribute('position', new T.Float32BufferAttribute(o.p, 3)); g.setAttribute('color', new T.Float32BufferAttribute(o.c, 3)); g.computeVertexNormals();
    return g;
  }
  mesh(shadow = true) {
    const G = new T.Group();
    for (const k in this.b) { const m = new T.Mesh(this.geo(k), mat[k]); m.castShadow = shadow && k !== 'e'; m.receiveShadow = k !== 'e'; G.add(m) }
    return G;
  }
  // eklem: parça modelin kendi yerinde kalır, bu noktadan döner
  joint(x, y, z) { const o = new T.Group(), i = this.mesh(); o.position.set(x, y, z); i.position.set(-x, -y, -z); o.add(i); o.inner = i; return o }
}
// tüyler: boru yüzeyine dikilen koniler
export function fur(part, pts, count, len, col, top, { down = .6, r = .03, back = 0 } = {}) {
  const P = pts.map(p => V(p[0], p[1], p[2])), up = V(0, 1, 0), q = new T.Quaternion(), e = new T.Euler();
  for (let i = 0; i < count; i++) {
    const t = rnd() * (P.length - 1), k = Math.min(P.length - 2, t | 0), f = t - k, c = P[k].clone().lerp(P[k + 1], f), rr = lerp(pts[k][3], pts[k + 1][3], f), d = P[k + 1].clone().sub(P[k]).normalize();
    const n = V(R(-1, 1), R(-1, 1), R(-1, 1)); n.addScaledVector(d, -n.dot(d)).normalize();
    const L = len * R(.7, 1.3), dir = n.clone().multiplyScalar(.8).add(V(0, -down, -back)).normalize();
    c.addScaledVector(n, rr * .92).addScaledVector(dir, L * .4); e.setFromQuaternion(q.setFromUnitVectors(up, dir));
    part.add(cone(r * R(.8, 1.3), L, 4), col, { p: [c.x, c.y, c.z], r: [e.x, e.y, e.z], f: rnd() < .35 ? () => top : null, j: .14 });
  }
}
// yumuşak ışık lekesi
export const glowTex = (() => {
  const c = document.createElement('canvas'); c.width = c.height = 128; const x = c.getContext('2d'), g = x.createRadialGradient(64, 64, 0, 64, 64, 64);
  g.addColorStop(0, 'rgba(255,255,255,1)'); g.addColorStop(.25, 'rgba(255,255,255,.45)'); g.addColorStop(1, 'rgba(255,255,255,0)'); x.fillStyle = g; x.fillRect(0, 0, 128, 128);
  return new T.CanvasTexture(c);
})();
export const glow = (col, size, o = 1) => { const s = new T.Sprite(new T.SpriteMaterial({ map: glowTex, color: col, blending: T.AdditiveBlending, depthWrite: false, transparent: true, opacity: o, fog: false })); s.scale.setScalar(size); return s };
