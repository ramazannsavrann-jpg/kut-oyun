using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Bütün sesler koddan üretilir, hazır ses dosyası yoktur.
    public class Ses : MonoBehaviour
    {
        public bool acik = true; AudioSource[] k; int s; readonly Dictionary<string, AudioClip> C = new(); readonly Dictionary<string, float> son = new(); const int H = 22050;
        public void Ac(bool v) { acik = v; PlayerPrefs.SetInt("kut.ses", v ? 1 : 0); }
        void Kur()
        {
            acik = PlayerPrefs.GetInt("kut.ses", 1) == 1; k = new AudioSource[8]; for (int i = 0; i < 8; i++) { k[i] = gameObject.AddComponent<AudioSource>(); k[i].playOnAwake = false; }
            var r = new System.Random(3); float G() => (float)r.NextDouble() * 2 - 1; float S(float f, float t) => Mathf.Sin(6.2832f * f * t); float E(float t, float d) => Mathf.Exp(-t / d);
            void Y(string ad, float sure, Func<float, float> f) { int n = (int)(H * sure); var d = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)H; d[i] = Mathf.Clamp(f(t), -1, 1) * Mathf.Min(1, (sure - t) * 40); } var c = AudioClip.Create(ad, n, 1, H, false); c.SetData(d, 0); C[ad] = c; }
            float lp = 0; float Yum(float a) { lp += (G() - lp) * a; return lp; }
            Y("vur", .16f, t => Yum(.35f) * E(t, .03f) * 1.4f + S(150 - 380 * t, t) * E(t, .05f) * .6f); Y("tas", .2f, t => Yum(.7f) * E(t, .02f) + (S(620, t) + S(1130, t) * .5f) * E(t, .05f) * .35f); Y("kritik", .3f, t => Yum(.5f) * E(t, .05f) * 1.3f + S(110, t) * E(t, .1f) * .7f + S(1500, t) * E(t, .06f) * .25f); Y("savur", .2f, t => Yum(.12f + t) * Mathf.Sin(Mathf.PI * t / .2f) * 1.1f); Y("ok", .18f, t => Yum(.5f) * E(t, .03f) * .5f + S(420 - 900 * t, t) * E(t, .05f) * .5f);
            Y("davul", .35f, t => S(105 - 70 * t, t) * E(t, .11f) * .9f + Yum(.3f) * E(t, .015f) * .5f); Y("yer", .6f, t => S(62 - 30 * t, t) * E(t, .2f) + Yum(.08f) * E(t, .15f) * 2.2f); Y("ors", .7f, t => (S(880, t) + S(1423, t) * .6f + S(2210, t) * .35f) * E(t, .18f) * .4f); Y("yara", .22f, t => S(190 - 320 * t, t) * E(t, .07f) * .6f + Yum(.2f) * E(t, .05f)); Y("akce", .22f, t => (S(1320, t) * E(t, .05f) + (t > .06f ? S(1980, t) * E(t - .06f, .06f) : 0)) * .3f); Y("tik", .05f, t => S(900, t) * E(t, .012f) * .35f);
            Y("seviye", .9f, t => { float v = 0; float[] n = { 392, 523, 659, 784 }; for (int i = 0; i < 4; i++) { float q = t - i * .1f; if (q > 0) v += (S(n[i], q) + S(n[i] * 2, q) * .3f) * E(q, .22f) * .28f; } return v; });
        }
        public void Cal(string ad) { if (!Application.isPlaying) return; if (k == null) Kur(); if (!acik || !C.TryGetValue(ad, out var c) || son.TryGetValue(ad, out var t) && Time.unscaledTime - t < .05f) return; son[ad] = Time.unscaledTime; var a = k[s = (s + 1) % 8]; a.clip = c; a.pitch = UnityEngine.Random.Range(.92f, 1.08f); a.volume = .55f; a.Play(); }
    }
}
