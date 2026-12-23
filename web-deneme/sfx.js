// Sesler koddan üretilir: davul, kopuz teli, örs, vuruş.
let A, out, nb, plucks = [], on = true, beat = 0, next = 0; export let mood = { v: 0 };
export const audio = {
  init() { if (A) return A.resume?.(); try { A = new (window.AudioContext || window.webkitAudioContext)(); out = A.createGain(); out.gain.value = on ? .55 : 0; out.connect(A.destination); nb = A.createBuffer(1, A.sampleRate, A.sampleRate); const d = nb.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1; for (const f of [110, 130.8, 146.8, 164.8, 196, 220, 261.6]) plucks.push(string(f)) } catch { A = null } },
  toggle() { on = !on; if (A) out.gain.value = on ? .55 : 0; return on }, get on() { return on },
};
const string = f => { const sr = A.sampleRate, n = sr * 1.3 | 0, b = A.createBuffer(1, n, sr), d = b.getChannelData(0), p = Math.round(sr / f), r = Float32Array.from({ length: p }, () => Math.random() * 2 - 1); for (let i = 0; i < n; i++) { const k = i % p, v = r[k]; d[i] = v * Math.min(1, (n - i) / 4000); r[k] = (v + r[(k + 1) % p]) * .4975 } return b };
const env = (g, t, a, v, d) => { g.gain.setValueAtTime(.0001, t); g.gain.exponentialRampToValueAtTime(v, t + a); g.gain.exponentialRampToValueAtTime(.0001, t + a + d) };
const tone = (f, f2, d, v, type = 'sine', at = 0) => { if (!A) return; const t = A.currentTime + at, o = A.createOscillator(), g = A.createGain(); o.type = type; o.frequency.setValueAtTime(f, t); o.frequency.exponentialRampToValueAtTime(f2, t + d); env(g, t, .004, v, d); o.connect(g).connect(out); o.start(t); o.stop(t + d + .05) };
const noise = (f, q, d, v, type = 'bandpass', at = 0) => { if (!A) return; const t = A.currentTime + at, s = A.createBufferSource(), b = A.createBiquadFilter(), g = A.createGain(); s.buffer = nb; b.type = type; b.frequency.value = f; b.Q.value = q; env(g, t, .003, v, d); s.connect(b).connect(g).connect(out); s.start(t, Math.random() * .5, d + .1) };
const pluck = (i, v, at = 0) => { if (!A) return; const s = A.createBufferSource(), g = A.createGain(); s.buffer = plucks[i % plucks.length]; g.gain.value = v; s.connect(g).connect(out); s.start(A.currentTime + at) };
export const sfx = {
  swing: () => noise(1400, .8, .13, .16), hit: (h = 1) => { tone(150 * h, 55, .13, .38, 'triangle'); noise(700, .7, .08, .3) }, crit: () => { tone(210, 50, .2, .5, 'triangle'); noise(2200, .6, .14, .35) }, arrow: () => noise(2600, 2, .1, .16), spirit: () => tone(520, 980, .22, .12), drum: () => { tone(95, 48, .42, .6); noise(300, 1, .06, .3) },
  slam: () => { tone(80, 30, .6, .75); noise(160, .7, .5, .6, 'lowpass') }, hurt: () => tone(190, 80, .2, .35, 'sawtooth'), coin: () => { tone(1250, 1260, .07, .09); tone(1680, 1690, .12, .08, 'sine', .06) }, dash: () => noise(900, .5, .22, .2),
  clang: (v = 1) => { for (const [f, d] of [[1180, .7], [1890, .5], [2730, .35], [3960, .22]]) tone(f * (.97 + Math.random() * .06), f * .985, d, .11 * v); noise(4200, .6, .05, .4 * v) }, break: () => { noise(2600, .4, .45, .6); tone(420, 60, .7, .5, 'sawtooth') }, win: () => [5, 6, 4, 6].forEach((k, i) => pluck(k, .55, i * .11)), level: () => [0, 2, 4, 5, 6].forEach((k, i) => pluck(k, .5, i * .08)),
  roar: () => { tone(70, 34, 2.4, .85, 'sawtooth'); tone(52, 28, 2.8, .7, 'square'); noise(220, .5, 2.4, .8, 'lowpass') }, tick: () => tone(660, 640, .08, .14), go: () => { tone(330, 330, .6, .2, 'triangle'); tone(495, 495, .6, .2, 'triangle'); sfx.drum() },
};
// müzik: sakin gündüz, sıkı son gece
export function music() {
  if (!A || !on) return; const step = mood.v > .9 ? .19 : .3; if (next < A.currentTime) next = A.currentTime + .05;
  while (next < A.currentTime + .25) { const at = next - A.currentTime, b = beat % 16; if (mood.v > .9 ? [0, 3, 6, 8, 11, 12, 14].includes(b) : [0, 6, 10].includes(b)) { tone(b ? 88 : 72, 42, .3, mood.v > .9 ? .3 : .16, 'sine', at) } if (mood.v > .9 && b % 2) noise(1900, 1, .03, .07, 'bandpass', at); if (Math.random() < (b % 4 ? .16 : .42)) pluck([0, 2, 3, 4, 5, 4, 2, 6][(beat * 5 + (Math.random() * 3 | 0)) % 8], .16, at); beat++; next += step }
}
