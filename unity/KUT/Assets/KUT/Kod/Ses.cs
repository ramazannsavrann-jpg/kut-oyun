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
        // ---- müzik: Resources/Muzik (araclar/gercek/muzik.py), iki kaynak arasında yumuşak geçer ----
        AudioSource[] mz; int mk; string mAd = "", mIst = ""; float mBek; public bool muzik = true; const float MuzikGuc = .34f;
        public void MuzikAc(bool v) { muzik = v; PlayerPrefs.SetInt("kut.muzik", v ? 1 : 0); }
        public void Muzik(string ad)
        {
            if (!Application.isPlaying) { mIst = ad; return; } if (mz == null) { muzik = PlayerPrefs.GetInt("kut.muzik", 1) == 1; mz = new AudioSource[2]; for (int i = 0; i < 2; i++) { mz[i] = gameObject.AddComponent<AudioSource>(); mz[i].playOnAwake = false; mz[i].loop = true; mz[i].volume = 0; mz[i].priority = 0; } }
            // dövüş müziği hemen girer, bitince dört saniye bekler: kısa duraklarda gidip gelmez
            float dt = Time.unscaledDeltaTime; if (ad != mIst) { mIst = ad; mBek = mAd == "dev" ? 4 : 0; } if ((mBek -= dt) <= 0 && mIst != mAd) { mAd = mIst; mk = 1 - mk; mz[mk].clip = Resources.Load<AudioClip>("Muzik/" + mAd); mz[mk].volume = 0; if (mz[mk].clip) mz[mk].Play(); }
            for (int i = 0; i < 2; i++) { float h = i == mk && muzik ? MuzikGuc : 0; mz[i].volume = Mathf.MoveTowards(mz[i].volume, h, dt * (mAd == "dev" ? .5f : .16f)); if (i != mk && mz[i].volume <= 0 && mz[i].isPlaying) { mz[i].Stop(); mz[i].clip = null; } }
        }
        public string CalanMuzik => mIst;
        public void Cal(string ad) { if (!Application.isPlaying) return; if (k == null) Kur(); AudioClip c = K2.TryGetValue(ad, out var l) ? l[UnityEngine.Random.Range(0, l.Count)] : C.GetValueOrDefault(ad); if (!acik || c == null || son.TryGetValue(ad, out var t) && Time.unscaledTime - t < .05f) return; son[ad] = Time.unscaledTime; var a = k[s = (s + 1) % 8]; a.clip = c; a.pitch = UnityEngine.Random.Range(.95f, 1.05f); a.volume = .55f; a.Play(); }
    }
}
