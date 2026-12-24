using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Dükkân: herkes bıçakla başlar, silahını ve kuşamını akçeyle alır. Dükkân yalnız düz eşya satar; iyileri yaratıklardan düşer.
    public partial class Oyun
    {
        /// Bıçakla dövüş: her sınıf dibine girip vurur, yetenek kullanamaz
        static readonly Sinif BicakEl = new() { ad = "alp", hp = 1, atk = .74f, menzil = 2.3f, hiz = .56f, yakin = 3 };
        public Sinif El => P.Bicakli ? BicakEl : P.cls;
        /// Silahını alma görevi: sıradaki görevlerin yerini tutar, numaraları değiştirmez
        Gorev silahG; Gorev SilahGorev => silahG ??= new() { yazi = "s.silah", tur = Array.Empty<string>(), n = 1, yer = () => new Vector3(Kural.D.dukkan[0].x, 0, Kural.D.dukkan[0].z) };
        // 0 silahçı, 1 zırhçı: dükkânın önü
        public int DukkanYakin { get { for (int i = 0; i < Kural.D.dukkan.Length; i++) { var d = Kural.D.dukkan[i]; if (Yakinda(new(d.x, d.z), 2.6f)) return i; } return -1; } }
        static readonly int[] SilahFiyat = { 60, 1100, 4500, 14000, 36000, 80000 }; static readonly float[] YerOran = { 1, .5f, .8f, .4f, .4f, .45f, .6f, .6f };
        public static int Fiyat(int s, int t) => Mathf.RoundToInt(SilahFiyat[t] * YerOran[s] / 5f) * 5;
        /// 0 aldı ve giydi, 1 aldı çantaya koydu, 2 akçe yetmiyor, 3 seviye yetmiyor, 4 çanta dolu
        public int SatinAl(int s, int t)
        {
            if (P.lvl < Kusam.Seviye[t]) return 3; int f = Fiyat(s, t); if (P.akce < f) return 2; var e = Kusam.Yap(s, t); bool ilk = P.Bicakli && s == 0, giy = ilk || Kusam.Skor(e) > Kusam.Skor(P.eq[s]); if (!ilk && P.bag.Count >= Kusam.CantaBoy && !(giy && P.eq[s] == null)) return 4;
            P.akce -= f; if (ilk) P.eq[0] = e; else { P.bag.Add(e); if (giy) Kusam.Giy(P, e); } Yenile(); ui.Ses("ors"); ui.Ses("akce"); fx.Isik(P.x, P.z, "#ffd76a"); if (ilk) { git = false; ui.Bildir(Dil.Al("gotWeapon"), Dil.Al("gotWeaponSub")); ui.Ses("seviye"); } ui.Gorevi(); Kaydet(); return giy ? 0 : 1;
        }
        public int IksirFiyat(int n) => (8 + P.lvl * 2) * n; public bool IksirSatinAl(int n) { int f = IksirFiyat(n); if (P.akce < f || P.pot >= 99) return false; P.akce -= f; P.pot = Mathf.Min(99, P.pot + n); ui.Ses("akce"); Kaydet(); return true; }
        public void DukkanAc(int i) { if (P == null || evre != Evre.Oyun || P.olu) return; git = P.savas = farm = false; P.vur = null; kol = Vector2.zero; if (DukkanYakin >= 0) { var d = Kural.D.dukkan[DukkanYakin]; Koy(P, d.x - .4f * -Mathf.Sin(d.rot), d.z); P.rot = d.rot; } panel = dukkanda = true; ui.Dukkan(i); } public void DukkanKapat() { panel = dukkanda = false; ui.Dukkan(-1); Kaydet(); } [NonSerialized] public bool dukkanda;
        /// Görünüş penceresi: kamera kahramana bakar, sürükleyince etrafında döner
        [NonSerialized] public float gorAci; public void GorAc() { if (P == null || evre != Evre.Oyun || P.olu || ors || konusan != null) return; git = P.savas = farm = false; P.vur = null; kol = Vector2.zero; gorAci = 0; var gn = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.type == LightType.Directional && l.enabled).OrderByDescending(l => l.intensity).FirstOrDefault(); if (gn) { var y = -gn.transform.forward; P.rot = -Mathf.Atan2(y.x, y.z) + .45f; } panel = true; ui.Gor(true); }
        public void GorKapat() { panel = false; gorAci = 0; for (int i = 0; i < 3; i++) Gorunus.Dene[i] = null; ui.Gor(false); }
        void SaticiKoy()
        {
            string[] c = { "alp", "avci" }, ad = { "shopWeapon", "shopArmor" }; for (int i = 0; i < Kural.D.dukkan.Length; i++) { var d = Kural.D.dukkan[i]; var b = new Bot { ad = Dil.Al(ad[i]), cls = Kural.Siniflar[c[i]], rot = d.rot, m = new Model(hafif[c[i]], canlilar) }; fx.Golge(.5f, b.m.kok); Koy(b, d.x - Mathf.Sin(d.rot) * 2.75f, d.z - Mathf.Cos(d.rot) * 2.75f); satici.Add(b); }
        }
    }
}
