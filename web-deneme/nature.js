// Doğa: zemin örtüsü, rüzgârla yatan çimen, dere, uzak dağlar, bulut malzemesi.
import { T, V, R, TAU, U, clamp, lerp, smooth, rnd } from './kit.js';

// ---- gölgeyi telefona göre hafiflet: 17 örnek yerine yumuşatılmış 4 örnek ----
const C = T.ShaderChunk;
C.shadowmap_pars_fragment = C.shadowmap_pars_fragment.replace(/(#if defined\( SHADOWMAP_TYPE_PCF \))[\s\S]*?(#elif defined\( SHADOWMAP_TYPE_PCF_SOFT \))/, `$1
      vec2 tx = 1. / shadowMapSize, uv = shadowCoord.xy * shadowMapSize - .5, f = fract( uv ); uv = ( floor( uv ) + .5 ) * tx;
      shadow = mix( mix( texture2DCompare( shadowMap, uv, shadowCoord.z ), texture2DCompare( shadowMap, uv + vec2( tx.x, 0. ), shadowCoord.z ), f.x ),
        mix( texture2DCompare( shadowMap, uv + vec2( 0., tx.y ), shadowCoord.z ), texture2DCompare( shadowMap, uv + tx, shadowCoord.z ), f.x ), f.y );
      vec2 kn = smoothstep( vec2( 0. ), vec2( .08 ), min( shadowCoord.xy, 1. - shadowCoord.xy ) ); shadow = mix( 1., shadow, kn.x * kn.y ); // gölge alanı kenarda sönsün
    $2`);
// renk dengesi: tek satırda doygunluk ve kontrast, ek çizim geçişi istemez
C.tonemapping_fragment = C.tonemapping_fragment.replace('gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );', `gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );
  { vec3 q = gl_FragColor.rgb; float l = dot( q, vec3( .24, .68, .08 ) ); q = max( mix( vec3( l ), q, 1.04 ), 0. ); q = mix( q, q * q * ( 3. - 2. * q ), .12 ); gl_FragColor.rgb = q * mix( vec3( .95, .97, 1.07 ), vec3( 1.03, 1., .95 ), smoothstep( 0., .5, l ) ); }`);

const col = c => new T.Color(c);
const PAL = { value: ['#44702f', '#6f933a', '#aaa445', '#c79a52', '#b98f63', '#7d5a3d', '#8b817d', '#6f6a78'].map(col) };
const meadow = `uniform sampler2D uNoise; uniform vec3 uG[8];
vec4 gN; vec3 meadow(vec2 p){ vec4 a=texture2D(uNoise,p*.0115),b=texture2D(uNoise,p*.043+.37); float m=a.r*.65+b.g*.35; gN=b;
  vec3 c=mix(uG[0],uG[1],smoothstep(.36,.5,m)); c=mix(c,uG[2],smoothstep(.49,.66,m)); return mix(c,uG[3],smoothstep(.55,.72,b.r*.6+a.g*.4)*.6); }\n`;

// ---- zemin ----
export function ground(GRID, height, path, toStream, bare) {
  const { n, c, h: H } = GRID, N = n * n, pos = new Float32Array(N * 3), nor = new Float32Array(N * 3), mk = new Float32Array(N * 4), half = new Uint16Array(N * 4), idx = new Uint32Array((n - 1) * (n - 1) * 6), v = V(0, 0, 0), at = (i, j) => H[clamp(j, 0, n - 1) * n + clamp(i, 0, n - 1)];
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) {
    const k = j * n + i, x = GRID.x + i * c, z = GRID.z + j * c; pos.set([x, H[k], z], k * 3);
    v.set(at(i - 1, j) - at(i + 1, j), 2 * c, at(i, j - 1) - at(i, j + 1)).normalize(); nor.set([v.x, v.y, v.z], k * 3);
    const b = bare(x, z), s = toStream(x, z), steep = 1 - v.y, dens = smooth(.1, 1.5, b) * smooth(.3, .16, steep) * smooth(-.15, .1, H[k]);
    mk.set([clamp(path(x, z), -2, 3), s, steep, clamp(b, -1.5, 3)], k * 4);
    half.set([H[k], v.x / v.y, v.z / v.y, dens].map(T.DataUtils.toHalfFloat), k * 4);
  }
  let q = 0; for (let j = 0; j < n - 1; j++) for (let i = 0; i < n - 1; i++) { const a = j * n + i, b = a + n; idx.set([a, b, a + 1, b, b + 1, a + 1], q); q += 6 }
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.BufferAttribute(pos, 3)); g.setAttribute('normal', new T.BufferAttribute(nor, 3)); g.setAttribute('aM', new T.BufferAttribute(mk, 4)); g.setIndex(new T.BufferAttribute(idx, 1));
  const m = new T.MeshLambertMaterial();
  m.onBeforeCompile = s => {
    Object.assign(s.uniforms, { uNoise: U.noise, uG: PAL });
    s.vertexShader = 'attribute vec4 aM; varying vec4 vM; varying vec3 vW;\n' + s.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\nvM=aM; vW=position;');
    s.fragmentShader = meadow + 'varying vec4 vM; varying vec3 vW;\n' + s.fragmentShader.replace('#include <color_fragment>', `
      { vec2 p=vW.xz; vec4 a=texture2D(uNoise,p*.13),b=texture2D(uNoise,p*.47+.2); float n=a.g-.5, f=b.b-.5; vec3 c=meadow(p); vec4 d=gN;
        c*=(.86+.3*a.r+f*.34);                                                 // çayır
        float dirt=smoothstep(.5,-.05,vM.x+n*2.2+f*.35); vec3 e=mix(uG[4],uG[5],smoothstep(.38,.66,a.r*.6+d.g*.4)); e*=.88+.5*f+.16*b.g;
        e=mix(e,uG[6]*1.12,smoothstep(.66,.74,b.g)*.7);                                       // yoldaki çakıllar
        c=mix(c,e,dirt); c=mix(c,uG[5]*.8,smoothstep(3.1,1.9,vM.y+n*1.4)*.75);                 // dere kıyısı ıslak toprak
        float r=smoothstep(.17,.27,vM.z+n*.12); c=mix(c,mix(uG[7],uG[6],a.r)*(.8+.5*b.g),r);  // dik yamaçta taş
        c*=1.-.5*smoothstep(.55,-.5,vM.w)*(1.-dirt*.75);                                     // çadır ve taş diplerinde koyulma
        diffuseColor.rgb=c; }`);
  };
  const mesh = new T.Mesh(g, m); mesh.receiveShadow = true; mesh.renderOrder = 5; // önce yakındakiler, sonra zemin, en son gök: boşa boyama azalır
  const map = new T.DataTexture(half, n, n, T.RGBAFormat, T.HalfFloatType); map.minFilter = map.magFilter = T.LinearFilter; map.needsUpdate = true;
  return { mesh, map };
}

// ---- oyuncunun çevresinde dolaşan ot halısı ----
const fogUp = `float fg=1.-exp(-uFd*uFd*vD*vD); gl_FragColor.rgb=mix(gl_FragColor.rgb,uFog,fg);`;
const mid = { value: new T.Vector2(0, 0) }, v3 = () => ({ value: new T.Vector3() }), LIT = { uSh: { value: null }, uShM: { value: new T.Matrix4() }, uShOn: { value: 0 }, uSunD: v3(), uSunC: v3(), uBackD: v3(), uBackC: v3(), uHs: v3(), uHg: v3(), uFire: { value: new T.Vector3(8.2, 1.2, -4) } };
// sahnenin ışıklarını otların anlayacağı sayılara çevirir
export const light = (sun, back, hemi) => { const c = (u, l, k = l.color) => u.value.set(k.r, k.g, k.b).multiplyScalar(l.intensity); c(LIT.uSunC, sun); c(LIT.uBackC, back); c(LIT.uHs, hemi); c(LIT.uHg, hemi, hemi.groundColor); LIT.uSunD.value.copy(sun.position).sub(sun.target.position).normalize(); LIT.uBackD.value.copy(back.position).normalize(); const m = sun.shadow.map; LIT.uShOn.value = m ? 1 : 0; if (m) { LIT.uSh.value = m.texture; LIT.uShM.value.copy(sun.shadow.matrix) } };
function carpet(GRID, map, parts, count, S, { thin, tall }) {
  const g = new T.InstancedBufferGeometry(), o = new Float32Array(count * 4); for (let i = 0; i < count; i++) o.set([rnd() * S, rnd() * S, rnd(), rnd() * TAU], i * 4);
  g.setAttribute('position', new T.Float32BufferAttribute(parts.p, 3)); g.setAttribute('color', new T.Float32BufferAttribute(parts.c, 4)); g.setAttribute('normal', new T.Float32BufferAttribute(parts.p.map((_, i) => i % 3 === 1 ? 1 : 0), 3)); g.setAttribute('aO', new T.InstancedBufferAttribute(o, 4)); g.instanceCount = count;
  // ışık ve gölge yaprağın köşesinde hesaplanır; piksel başına neredeyse iş kalmaz
  const m = new T.ShaderMaterial({ side: T.DoubleSide, uniforms: { uNoise: U.noise, uG: PAL, uMap: { value: map }, uGrid: { value: new T.Vector4(GRID.x, GRID.z, GRID.c, GRID.n) }, uMid: mid, uS: { value: S }, uTime: U.time, uMe: U.me, uWind: U.wind, uFog: U.fogCol, uFd: U.fogD, ...LIT },
    vertexShader: meadow + `#include <common>
      #include <packing>
      attribute vec4 aO; attribute vec4 color; uniform sampler2D uMap,uSh; uniform mat4 uShM; uniform vec4 uGrid; uniform vec2 uMid; uniform float uS,uTime,uWind,uShOn; uniform vec3 uMe,uSunD,uSunC,uBackD,uBackC,uHs,uHg,uFire; varying vec3 vC; varying float vD;
      void main(){ vec2 o=aO.xy+uS*floor((uMid-aO.xy)/uS+.5); vec4 gm=texture2D(uMap,((o-uGrid.xy)/uGrid.z+.5)/uGrid.w); float pt=texture2D(uNoise,o*.021+.13).g;
        float k=(1.-smoothstep(uS*.32,uS*.49,distance(o,uMid)))*${thin}; k*=(.62+.75*pt)*(.72+.56*aO.z)*smoothstep(0.,.5,gm.a)*smoothstep(1.2,3.6,distance(cameraPosition,vec3(o.x,gm.x,o.y)));
        if(k<.04){ gl_Position=vec4(2.,2.,2.,1.); return; }
        vec3 n=normalize(vec3(gm.y,1.,gm.z)), q=position; float cs=cos(aO.w),sn=sin(aO.w); q.xz=mat2(cs,sn,-sn,cs)*q.xz; q.xz*=min(1.,k*1.6); float up=q.y; q.y*=k;
        vec2 wv=texture2D(uNoise,o*.02-vec2(uTime*.05,uTime*.022)).rg-.48; q.xz+=uWind*(vec2(.24,.1)+wv*1.5+.05*sin(uTime*4.+aO.w*3.+o.x))*up*up*k*${tall};
        vec2 d=o-uMe.xz; float l=max(length(d),.05), pr=smoothstep(1.05,.15,l)*step(abs(gm.x-uMe.y),.8); q.xz+=d/l*pr*.5*up; q.y*=1.-.6*pr;
        vec3 w=vec3(o.x,gm.x-.02,o.y)+q, c=color.rgb; if(color.a<.5){ c=meadow(o); float y=clamp(up/${tall},0.,1.); c=mix(c*.66,mix(c,vec3(.62,.6,.16),.34)*1.42,y*y*.75+y*.25); }
        float sh=1.; if(uShOn>.5){ vec4 sc=uShM*vec4(o.x,gm.x+.12,o.y,1.); sc.xyz/=sc.w; vec2 kn=smoothstep(vec2(0.),vec2(.08),min(sc.xy,1.-sc.xy)); float t=1.5/1536.; vec4 z=vec4(unpackRGBAToDepth(texture2D(uSh,sc.xy+vec2(t,t))),unpackRGBAToDepth(texture2D(uSh,sc.xy+vec2(-t,t))),unpackRGBAToDepth(texture2D(uSh,sc.xy+vec2(t,-t))),unpackRGBAToDepth(texture2D(uSh,sc.xy-vec2(t,t)))); sh=mix(1.,dot(step(vec4(sc.z-.002),z),vec4(.25)),kn.x*kn.y); }
        float fd=distance(w,uFire); vec3 li=mix(uHg,uHs,.5+.5*n.y)+uSunC*max(dot(n,uSunD),0.)*sh+uBackC*max(dot(n,uBackD),0.)+vec3(1.,.25,.045)*uHg.r*9.*smoothstep(8.,0.,fd);
        vC=c*li*RECIPROCAL_PI; vec4 mv=viewMatrix*vec4(w,1.); vD=-mv.z; gl_Position=projectionMatrix*mv; }`,
    fragmentShader: `varying vec3 vC; varying float vD; uniform vec3 uFog; uniform float uFd; void main(){ gl_FragColor=vec4(vC,1.);
      #include <tonemapping_fragment>
      #include <colorspace_fragment>
      ${fogUp} }` });
  const mesh = new T.Mesh(g, m); mesh.frustumCulled = false; mesh.renderOrder = 4; return mesh;
}
export function grass(GRID, map) {
  const A = { p: [], c: [] }, B = { p: [], c: [] };
  // tutam: tek üçgenli, dışa yatan yapraklar
  for (let i = 0; i < 8; i++) { const a = i / 8 * TAU + R(-.3, .3), d = R(.04, .36), x = Math.cos(a) * d, z = Math.sin(a) * d, h = R(.26, .52), w = R(.032, .05), t = R(0, TAU), lx = Math.cos(a) * h * R(.1, .5), lz = Math.sin(a) * h * R(.1, .5), dx = Math.cos(t) * w, dz = Math.sin(t) * w; A.p.push(x - dx, 0, z - dz, x + dx, 0, z + dz, x + lx, h, z + lz); for (let k = 0; k < 3; k++) A.c.push(0, 0, 0, 0) }
  // lale öbekleri
  const head = ['#e2382b', '#e2382b', '#f6c53d', '#f3ead6', '#9a5fb8'].map(col), out = new T.Group();
  const f1 = c => { const P = { p: [], c: [] }; for (let i = 0; i < 4; i++) { const a = i / 4 * TAU + R(-.5, .5), d = R(.08, .42), x = Math.cos(a) * d, z = Math.sin(a) * d, h = R(.46, .72), tri = (t, k, o) => { P.p.push(...t); for (let j = 0; j < 3; j++) P.c.push(k.r * o[j], k.g * o[j], k.b * o[j], 1) }, st = col('#5c8a35'); tri([x - .014, 0, z, x + .014, 0, z, x, h, z], st, [.7, .7, 1]); for (let q = 0; q < 3; q++) { const b = q / 3 * Math.PI + a, dx = Math.cos(b) * .068, dz = Math.sin(b) * .068; tri([x, h - .035, z, x - dx, h + .05, z - dz, x + dx, h + .05, z + dz], c, [.55, .9, .9]); tri([x - dx, h + .05, z - dz, x - dx * .7, h + .125, z - dz * .7, x, h + .06, z], c, [.9, 1.25, .8]); tri([x + dx, h + .05, z + dz, x, h + .06, z, x + dx * .7, h + .125, z + dz * .7], c, [.9, .8, 1.25]) } } return P };
  const G = carpet(GRID, map, A, 4000, 30, { thin: '1.25', tall: '.52' }), F = head.map((c, i) => carpet(GRID, map, f1(c), 150, 30, { thin: `(smoothstep(.5,.6,texture2D(uNoise,o*.045+${(i * .23).toFixed(2)}).r)*.86)`, tall: '.55' }));
  out.add(G, ...F);
  return { mesh: out, mid: mid.value, set(k) { G.geometry.instanceCount = 4000 * k | 0; F.forEach(f => f.geometry.instanceCount = 150 * Math.min(1, k * 1.3) | 0) } };
}

// ---- dere ----
export function water(stream) {
  const n = 150, p = [], e = [], ix = []; for (let i = 0; i <= n; i++) { const x = -84 + i / n * 168; for (const s of [-1, 1]) { p.push(x, -.24, stream(x) + s * 2.5); e.push(s) } if (i < n) { const a = i * 2; ix.push(a, a + 1, a + 2, a + 1, a + 3, a + 2) } }
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.Float32BufferAttribute(p, 3)); g.setAttribute('e', new T.Float32BufferAttribute(e, 1)); g.setIndex(ix);
  const m = new T.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: { uNoise: U.noise, uTime: U.time, uWake: U.wake, uFog: U.fogCol, uFd: U.fogD, uSky: U.skyCol, uSun: U.sunCol, uMe: U.me },
    vertexShader: 'attribute float e; varying float vE,vD; varying vec3 vW; void main(){vE=e;vW=position;vec4 q=modelViewMatrix*vec4(position,1.);vD=-q.z;gl_Position=projectionMatrix*q;}',
    fragmentShader: `varying float vE,vD; varying vec3 vW; uniform sampler2D uNoise; uniform float uTime,uWake,uFd; uniform vec3 uFog,uSky,uSun,uMe;
      void main(){ vec2 p=vW.xz; vec4 a=texture2D(uNoise,vec2(p.x*.09-uTime*.055,p.y*.16)),b=texture2D(uNoise,vec2(p.x*.21-uTime*.09,p.y*.33+.4)); float r=a.g*.6+b.g*.4, d=abs(vE);
        vec3 v=normalize(cameraPosition-vW); float fr=pow(1.-clamp(v.y+(r-.5)*.5,0.,1.),2.2);
        vec3 c=mix(vec3(.02,.17,.2),vec3(.1,.42,.38),smoothstep(.15,.85,d+(r-.5)*.5)); c=mix(c,uSky,clamp(.18+fr*.85,0.,.9)); c+=uSun*smoothstep(.66,.74,r)*.32;
        float w=distance(p,uMe.xz), wade=smoothstep(.3,.0,abs(fract(w*1.1-uTime*1.4)-.5)-.12)*smoothstep(1.9,.5,w)*step(uMe.y,-.3);
        float f=smoothstep(.74,.86,d+(b.b-.5)*.3+(a.g-.5)*.22); c=mix(c,vec3(.95,.93,.86)*(1.-uWake*.55),max(f*.8,wade*.6)); c=mix(c,c*vec3(.75,.4,.42),uWake*.7);
        gl_FragColor=vec4(c,mix(.86,.97,fr)*smoothstep(1.,.9,d)); ${''}
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        ${fogUp} }` });
  const w = new T.Mesh(g, m); w.renderOrder = 1; w.frustumCulled = false; return w;
}

// ---- uzak dağlar ve sis denizi ----
export function mountains() {
  const o = new T.Group(), n = 180, nz = (a, s, f) => { let v = 0, w = .5, q = f; for (let i = 0; i < 4; i++) { const x = a / TAU * q + s, k = Math.floor(x), t = x - k, h = i => { const r = Math.sin((((i % q) + q) % q) * 127.1 + s * 311.7) * 43758.5453; return r - Math.floor(r) }; v += w * lerp(h(k), h(k + 1), i < 1 ? t * t * (3 - 2 * t) : t); q *= 2; w *= .5 } return v };
  [[118, 6, 17, 9, '#6f7f72', '#4b1f2c', 0], [150, 8, 40, 7, '#8a8a93', '#3b1a30', 1], [190, 10, 74, 6, '#b79a9c', '#2e1630', 2]].forEach(([r, lo, hi, f, c, k, i]) => {
    const p = [], y = [], ix = []; for (let j = 0; j <= n; j++) { const a = j / n * TAU, h = lo + hi * nz(a, i * 7 + 3, f) ** 1.7; for (const u of [0, 1]) { p.push(Math.cos(a) * r, u ? h : -14, Math.sin(a) * r - 10); y.push(u ? h / (lo + hi) : 0) } if (j < n) { const q = j * 2; ix.push(q, q + 1, q + 2, q + 1, q + 3, q + 2) } }
    const g = new T.BufferGeometry(); g.setAttribute('position', new T.Float32BufferAttribute(p, 3)); g.setAttribute('y', new T.Float32BufferAttribute(y, 1)); g.setIndex(ix);
    const m = new T.Mesh(g, new T.ShaderMaterial({ side: T.DoubleSide, uniforms: { a: { value: col(c) }, b: { value: col(k) }, uWake: U.wake, uFog: U.fogCol, uNoise: U.noise }, vertexShader: 'attribute float y; varying float vY; varying vec3 vP; void main(){vY=position.y;vP=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',
      fragmentShader: `varying float vY; varying vec3 vP; uniform vec3 a,b,uFog; uniform float uWake; uniform sampler2D uNoise; void main(){ float t=atan(vP.z,vP.x), n=texture2D(uNoise,vec2(t*2.2,vY*.013)).g; vec3 c=mix(a,b,uWake)*(.82+.36*smoothstep(.42,.58,n+.1*sin(t*3.)));
        gl_FragColor=vec4(c,1.);
        #include <colorspace_fragment>
        gl_FragColor.rgb=mix(uFog,gl_FragColor.rgb,smoothstep(${(-4).toFixed(1)},${(lo + hi * .62).toFixed(1)},vY)*${(.86 - i * .1).toFixed(2)}); }` })); m.frustumCulled = false; m.renderOrder = 8; o.add(m);
  });
  const d = new T.Mesh(new T.RingGeometry(52, 200, 48, 1).rotateX(-Math.PI / 2).translate(0, -1.6, -12), new T.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: { uFog: U.fogCol, uNoise: U.noise, uTime: U.time }, vertexShader: 'varying vec3 vP; void main(){vP=position;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}', fragmentShader: 'varying vec3 vP; uniform vec3 uFog; uniform sampler2D uNoise; uniform float uTime; void main(){ float r=length(vP.xz-vec2(0.,-12.)), n=texture2D(uNoise,vP.xz*.008+uTime*.002).r; gl_FragColor=vec4(uFog,smoothstep(62.,96.,r+(n-.5)*34.)); }' })); d.renderOrder = -1; o.add(d);
  return o;
}

// ---- bulut ----
export function cloudMat() {
  const c = { value: col('#ffe3c4') }, m = new T.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: { c, s: U.sunDir, w: U.wake }, vertexShader: 'varying vec3 n,v; void main(){vec4 p=modelMatrix*vec4(position,1.);n=normalize(mat3(modelMatrix)*(normal/vec3(dot(modelMatrix[0],modelMatrix[0]),dot(modelMatrix[1],modelMatrix[1]),dot(modelMatrix[2],modelMatrix[2]))));v=normalize(cameraPosition-p.xyz);gl_Position=projectionMatrix*viewMatrix*p;}',
    fragmentShader: `varying vec3 n,v; uniform vec3 c,s; uniform float w; void main(){ vec3 q=normalize(n); float f=abs(dot(q,normalize(v))), l=smoothstep(-.55,.85,q.y*.7+dot(q,s)*.6); gl_FragColor=vec4(mix(c*mix(vec3(.74,.6,.68),vec3(.5,.35,.5),w),c*1.12,l),smoothstep(.08,.72,f)*.82);
      #include <colorspace_fragment>
    }` });
  m.color = c.value; return m;
}
