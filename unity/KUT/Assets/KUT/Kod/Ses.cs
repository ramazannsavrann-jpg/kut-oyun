using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Vuruş sesleri Resources/Ses klasöründeki kayıtlardan (araclar/gercek/ses.py), küçük arayüz sesleri koddan gelir.
    public class Ses : MonoBehaviour
    {
        public bool acik = true; AudioSource[] k; int s; readonly Dictionary<string, AudioClip> C = new(); readonly Dictionary<string, List<AudioClip>> K2 = new(); readonly Dictionary<string, float> son = new(); const int H = 22050;
        public void Ac(bool v) { acik = v; PlayerPrefs.SetInt("kut.ses", v ? 1 : 0); }
        void Kur()
        {
            acik = PlayerPrefs.GetInt("kut.ses", 1) == 1; k = new AudioSource[8]; for (int i = 0; i < 8; i++) { k[i] = gameObject.AddComponent<AudioSource>(); k[i].playOnAwake = false; }
            var r = new System.Random(3); float G() => (float)r.NextDouble() * 2 - 1; float S(float f, float t) => Mathf.Sin(6.2832f * f * t); float E(float t, float d) => Mathf.Exp(-t / d);
            void Y(string ad, float sure, Func<float, float> f) { int n = (int)(H * sure); var d = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)H; d[i] = Mathf.Clamp(f(t), -1, 1) * Mathf.Min(1, (sure - t) * 40); } var c = AudioClip.Create(ad, n, 1, H, false); c.SetData(d, 0); C[ad] = c; }
            foreach (var c in Resources.LoadAll<AudioClip>("Ses")) { var ad = c.name[..c.name.LastIndexOf('_')]; if (!K2.TryGetValue(ad, out var l)) K2[ad] = l = new(); l.Add(c); }
            float lp = 0; float Yum(float a) { lp += (G() - lp) * a; return lp; }
            
            Y("akce", .22f, t => (S(1320, t) * E(t, .05f) + (t > .06f ? S(1980, t) * E(t - .06f, .06f) : 0)) * .3f); Y("tik", .05f, t => S(900, t) * E(t, .012f) * .35f);
            Y("seviye", .9f, t => { float v = 0; float[] n = { 392, 523, 659, 784 }; for (int i = 0; i < 4; i++) { float q = t - i * .1f; if (q > 0) v += (S(n[i], q) + S(n[i] * 2, q) * .3f) * E(q, .22f) * .28f; } return v; });
        }
        public void Cal(string ad) { if (!Application.isPlaying) return; if (k == null) Kur(); AudioClip c = K2.TryGetValue(ad, out var l) ? l[UnityEngine.Random.Range(0, l.Count)] : C.GetValueOrDefault(ad); if (!acik || c == null || son.TryGetValue(ad, out var t) && Time.unscaledTime - t < .05f) return; son[ad] = Time.unscaledTime; var a = k[s = (s + 1) % 8]; a.clip = c; a.pitch = UnityEngine.Random.Range(.95f, 1.05f); a.volume = .55f; a.Play(); }
    }
}
