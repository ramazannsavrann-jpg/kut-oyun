using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Obadaki işler: demirci, iksirci, Karakoncolos'un sorusu ve yerdeki görev izi.
    public partial class Oyun
    {
        [NonSerialized] public bool ors; [NonSerialized] public Mob konusan;
        bool Yakinda(Vector2 v, float r) => P != null && evre == Evre.Oyun && !P.olu && !ors && konusan == null && (P.x - v.x) * (P.x - v.x) + (P.z - v.y) * (P.z - v.y) < r * r;
        public bool DemirciYakin => Yakinda(Kural.Ors, 2.9f); public bool SifaciYakin => Yakinda(Kural.Sifaci, 3.3f);

        // ---- demirci: üç vuruş şansı artırır, yanan silahın közü kalır ----
        public Esya OrsEsya => P.eq[orsYer] ?? P.eq[0]; public (int akce, int koz) OrsBedel { get { var e = OrsEsya; return (Mathf.RoundToInt(13 * Mathf.Pow(e.p + 1, 1.35f) * (e.s > 0 ? .75f : 1) * (1 + e.t * .8f)), Mathf.RoundToInt((1 + (e.p >> 1)) * (1 + e.t * .7f) * (e.p > 5 ? 1.5f : 1))); } }
        public int OrsSans => OrsEsya.p > 8 ? 0 : Mathf.Min(OrsEsya.p < 3 ? 100 : 98, Kural.Sans[OrsEsya.p] + Mathf.Min(10, OrsKoz(OrsEsya.s)) * 4); public bool OrsYeter { get { var b = OrsBedel; return OrsEsya.p < 9 && P.akce >= b.akce && P.koz >= b.koz; } }
        /// Bu yuvada kaç kez yandı: demirci öğrenir, her biri kalıcı %4 şans verir (en çok 10). Silahta ayrıca hasar artar
        public int OrsKoz(int s) => s == 0 ? P.kor : P.kz[s];
        public void OrsAc() { if (!DemirciYakin) return; ors = true; git = P.savas = false; if (P.eq[orsYer] == null) orsYer = 0; kol = Vector2.zero; P.vur = null; Koy(P, Kural.Durak.x, Kural.Durak.y); P.rot = Mathf.Atan2(Kural.Ors.x - P.x, Kural.Ors.y - P.z); ui.Demirci(true); }
        public void OrsKapat() { ors = false; ui.Demirci(false); Kaydet(); }
        public bool OrsOde() { if (!OrsYeter) return false; var b = OrsBedel; P.akce -= b.akce; P.koz -= b.koz; Kaydet(); return true; }
        public void OrsVur(float q) { P.vur = new Model.Vurus { tur = "vur", sure = .4f, an = .3f }; ui.Ses("ors"); fx.Sac(Kural.Ors.x, Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + 1.2f, Kural.Ors.y, 6 + (int)(q * 22), q > .6f ? "#ffd76a" : "#ff8a26", 4, 5, .5f); sars = .06f + q * .1f; }
        /// 1 tuttu, 0 tutmadı, -1 yandı, -2 tılsım korudu (bir seviye düştü)
        public int OrsSonuc(int ek)
        {
            var es = OrsEsya; int o = es.p; if (UnityEngine.Random.value * 100 < Mathf.Min(o < 3 ? 101 : 98, OrsSans + ek)) { es.p++; Yenile(); ui.Ses("seviye"); fx.Isik(Kural.Ors.x, Kural.Ors.y, es.p > 6 ? "#ffd76a" : "#6ff5e2"); fx.Sac(Kural.Ors.x, Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + 1.25f, Kural.Ors.y, 40, "#ffd76a", 5, 8, 1); DemirciSina(); ui.Gorevi(); Kaydet(); return 1; }
            ui.Ses("yer"); if (o < 4) { fx.Sac(Kural.Ors.x, Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + 1.25f, Kural.Ors.y, 14, "#8d86a0", 3, 3); Kaydet(); return 0; }
            if (Kese.Kullan) { Kese.TilsimVer(-1); es.p = o - 1; Yenile(); fx.Isik(Kural.Ors.x, Kural.Ors.y, "#8ff0dc"); fx.Sac(Kural.Ors.x, Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + 1.25f, Kural.Ors.y, 30, "#8ff0dc", 5, 6, .8f); Kaydet(); return -2; }
            es.p = o >> 1; if (es.s == 0) P.kor++; else P.kz[es.s]++; Yenile(); sars = .5f; fx.Sac(Kural.Ors.x, Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + 1.25f, Kural.Ors.y, 50, "#ff5a1f", 7, 7, 1); Kaydet(); return -1;
        }
        public int IksirBedel => (8 + P.lvl * 2) * 5; public void IksirAl() { if (!SifaciYakin || P.akce < IksirBedel) return; P.akce -= IksirBedel; P.pot = Mathf.Min(99, P.pot + 5); ui.Ses("akce"); Kaydet(); }

        // ---- Karakoncolos ----
        void Sor(Mob e) { e.soruldu = true; konusan = e; git = P.savas = false; kol = Vector2.zero; ui.Ses("yer"); sars = .3f; ui.Soru(Dil.Al("ask." + UnityEngine.Random.Range(0, 3))); }
        public void Cevapla(string s)
        {
            var e = konusan; if (e == null) return; konusan = null; ui.Soru(null); e.hedef = P; s = s.ToLowerInvariant(); if (s.Contains("kara") || s.Contains("black")) { ui.Ses("seviye"); Vur(e, e.max * .42f, P); e.stun = 6; ui.Bildir(Dil.Al("right"), Dil.Al("rightSub")); }
            else { P.inv = 0; Yaralan(P.max * .45f, e.ad); P.inv = .5f; e.stun = 1.2f; ui.Bildir(Dil.Al("wrong"), Dil.Al("wrongSub")); }
        }

        // ---- yerdeki iz: kahramandan görev yerine giden ışıklı oklar ----
        Transform[] iz; readonly List<Vector2> yol = new(); float izT;
        void IzCiz(float t)
        {
            if (iz == null) { iz = new Transform[13]; for (int i = 0; i < iz.Length; i++) iz[i] = fx.IzOku(); }
            var y = P != null && evre == Evre.Oyun && !P.olu && !ors && !panel && konusan == null ? GorevYer() : null; if (y == null || (y.Value.x - P.x) * (y.Value.x - P.x) + (y.Value.z - P.z) * (y.Value.z - P.z) < 36) { foreach (var o in iz) o.gameObject.SetActive(false); return; }
            if (Mathf.Abs(t - izT) > .25f || yol.Count == 0) { izT = t; Yol(y.Value.x, y.Value.z); }
            float ak = Mathf.Repeat(t * 1.6f, 1.7f), ara = 1.3f + ak, birik = 0; int n = 0; for (int i = 1; i < yol.Count && n < iz.Length; i++) { var a = yol[i - 1]; var b = yol[i]; float u = Vector2.Distance(a, b); while (birik + u >= ara && n < iz.Length) { var p = Vector2.Lerp(a, b, (ara - birik) / u); float s = Mathf.Clamp01((ara - 1.2f) * 1.5f) * Mathf.Clamp01((22 - ara) * .4f); var o = iz[n++]; o.gameObject.SetActive(s > .02f); o.localPosition = Zemin.Yer(p.x, Zemin.Yuk(p.x, p.y) + .16f, p.y); o.localRotation = Quaternion.Euler(0, -Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg, 0); o.localScale = Vector3.one * (.48f * s); ara += 1.7f; } birik += u; }
            for (; n < iz.Length; n++) iz[n].gameObject.SetActive(false);
        }
        void Yol(float x, float z)
        {
            Izgara(); yol.Clear(); yol.Add(new(P.x, P.z)); if (Acik(x, z, 24)) { yol.Add(new(x, z)); return; } Akis(x, z); int k = Kare(P.z) * NG + Kare(P.x); for (int s = 0; s < 24; s++) { int en = k, v = GD[k], i = k % NG, j = k / NG; for (int dj = -1; dj < 2; dj++) for (int di = -1; di < 2; di++) { int a = i + di, b = j + dj; if (a < 0 || b < 0 || a >= NG || b >= NG) continue; int n = b * NG + a; if (GD[n] < v) { v = GD[n]; en = n; } } if (en == k) break; k = en; yol.Add(new(k % NG - 46, k / NG - 46)); }
            for (int r = 0; r < 2; r++) for (int i = 1; i < yol.Count - 1; i++) yol[i] = (yol[i - 1] + yol[i] * 2 + yol[i + 1]) / 4;
        }
    }
}
