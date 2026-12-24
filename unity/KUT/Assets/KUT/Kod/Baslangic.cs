using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// İlk dakikalar. Oyun önce bir düşle açılır: kahraman en güçlü haliyle, sekiz kişilik takımla bir devi devirir. Sonra bıçakla başlar ve o güce doğru yürür.
    /// Düş hiçbir şey kaydetmez, ganimet vermez, istenirse atlanır.
    public partial class Oyun
    {
        [NonSerialized] public bool ruya; float ruyaT, ruyaSon; Mob ruyaDev; const float RuyaSure = 42;
        public static bool RuyaGordu { get => PlayerPrefs.GetInt("kut.ruya", 0) == 1; set { PlayerPrefs.SetInt("kut.ruya", value ? 1 : 0); PlayerPrefs.Save(); } }
        void RuyaBas(string ad)
        {
            Bosalt(); DiyarKur(0); ruya = true; ruyaT = 0; ruyaSon = 0; int t = Kusam.Seviye.Length - 1; P = new Kahraman { cls = Kural.Siniflar[secili], ad = ad, lvl = 40, pot = 9, sakin = 9, m = Tam(secili), yol = Kusam.Yollar[secili][0] };
            for (int s = 0; s < 8; s++) P.eq[s] = Kusam.Yap(s, t, 3, 9); for (int i = 0; i < 9; i++) P.sk[i] = Kusam.Kademe; for (int tur = 0; tur < 3; tur++) Gorunus.Dene[tur] = Gorunus.Liste.Where(g => g.tur == tur && (g.cls == null || g.cls == secili)).OrderByDescending(g => g.fiyat).FirstOrDefault()?.id;
            Kusam.PuanDagit(P); P.d = Kusam.Hesap(P); P.max = CanOf(); P.hp = P.max; orsYer = 0; gorev = 0; adet = 0; uyku = 90; kp = .42f; izle = true; git = false; kol = Vector2.zero; Doldur(); rakipT = 1e6f;
            ruyaDev = dusman.Where(e => e.tur.dev).OrderByDescending(e => e.lv).First(); foreach (var c in Kural.Sira) foreach (var b in bot.Where(q => q.cls.ad == c && !q.takim).ToList()) if (takim.Count < YoldasSay && KacVar(c) < 2) Kat(b);
            float a = Mathf.Atan2(-ruyaDev.x, -ruyaDev.z); Koy(P, ruyaDev.x + Mathf.Sin(a) * 9, ruyaDev.z + Mathf.Cos(a) * 9); P.rot = a + Mathf.PI; ka = a; foreach (var b in takim) { var (x, z) = Yeri(b); Koy(b, x, z); } ruyaDev.max = ruyaDev.hp = Guc() * 170;
            evre = Evre.Oyun; ui.Oyun(); ui.Gorevi(); ui.Perde(); ui.Bildir(Dil.Al("dream"), Dil.Al("dreamSub")); Sec(ruyaDev);
        }
        Gorev ruyaG; Gorev RuyaGorev => ruyaG ??= new() { yazi = "q.dream", tur = new[] { "korata" }, n = 1, yer = () => null };
        /// Düşte dev belli sürede devrilir: canı geçen süreye göre indirilir, oyuncu ne kadar vursa da gösteri yarım kalmaz
        void RuyaIlerle(float dt)
        {
            ruyaT += dt; P.hp = Mathf.Max(P.hp, P.max * .35f); P.kor = 0; if (ruyaSon > 0) { if ((ruyaSon -= dt) <= 0) RuyaBitir(); return; }
            if (ruyaDev == null || ruyaDev.olu) { ruyaSon = 3.4f; return; } if (P.kilit == null || P.kilit.olu) { P.kilit = ruyaDev; P.savas = true; }
            float ust = 1 - Mathf.Clamp01((ruyaT - 4) / (RuyaSure - 4)); if (ruyaT > 4 && ruyaDev.hp > ruyaDev.max * (ust + .06f)) ruyaDev.hp -= Mathf.Min(ruyaDev.hp - 1, ruyaDev.max * dt * .06f); if (ruyaT > RuyaSure) Vur(ruyaDev, ruyaDev.max * 4, P);
            if (ruyaDev is { olu: false } && ruyaDev.hp < ruyaDev.max * Mathf.Clamp01(ust - .3f)) ruyaDev.hp = ruyaDev.max * Mathf.Clamp01(ust - .3f);
        }
        void RuyaDevrildi(Mob e)
        {
            e.olu = true; e.cik = 0; e.zip = 0; fx.Sac(e.x, e.y + 1.4f, e.z, 30, "#ff9a3a", 6, 7, .9f); if (P.kilit == e) { P.kilit = null; P.savas = false; } if (e != ruyaDev) return; foreach (var y in dusman) if (y.sahip == e) { y.olu = true; y.cik = 0; }
            ui.Ses("seviye"); ui.Titre(200); sars = 1; agir = 1.2f; for (int i = 0; i < 3; i++) { int k = i; Sonra(k * .3f, () => fx.Halka(e.x, e.z, 6 + k * 3, "#ffd76a", .9f)); } fx.Isik(e.x, e.z, "#ffd76a"); ui.Bildir(Dil.Al("dreamWon"), Dil.Al("dreamWonSub")); ruyaSon = 3.4f;
        }
        public void RuyaBitir()
        {
            if (!ruya) return; string ad = P.ad; ruya = false; RuyaGordu = true; for (int i = 0; i < 3; i++) Gorunus.Dene[i] = null; ruyaDev = null; P = null; ui.Perde(); Basla(ad);
        }

        // ---- ilk dakikalarda yanınıza gelen savaşçı ----
        Bot teklif; float teklifT; public Bot Teklif => teklif;
        /// Silahını yeni alan oyuncuya bir savaşçı yaklaşıp birlikte avlanmayı önerir; ilk dev damarında bir ikincisi gelir
        void TeklifBak(float dt)
        {
            if (ruya || P.Bicakli || panel || ors || oto) { if (teklif != null && (P.Bicakli || panel || ors)) TeklifKapat(); return; }
            if (teklif != null) { if ((teklifT -= dt) <= 0 || teklif.takim) TeklifKapat(); return; } int hak = gorev >= 3 ? 2 : gorev >= 2 ? 1 : 0; if (hak == 0 || gorev > 6 || takim.Count >= hak || P.savas && P.hp < P.max * .5f) return; string ak = "kut.teklif." + P.cls.ad; if (PlayerPrefs.GetInt(ak, 0) >= hak) return;
            string c = P.cls.ad == "alp" ? hak == 1 ? "kam" : "avci" : hak == 1 ? "alp" : P.cls.ad == "kam" ? "avci" : "kam"; var b = bot.Where(q => q.cls.ad == c && !q.takim && q.devT == null).OrderBy(q => U(q, P)).FirstOrDefault(); if (b == null) return; PlayerPrefs.SetInt(ak, hak); teklif = b; teklifT = 14;
            if (U(b, P) > 9) { float a = P.rot + Mathf.PI * .8f; var (x, z) = (P.x + Mathf.Sin(a) * 7, P.z + Mathf.Cos(a) * 7); if (Mathf.Abs(x) < 44 && Mathf.Abs(z) < 44) Koy(b, x, z); } b.t = null; ui.Teklif(b); ui.Ses("tik");
        }
        public void TeklifKabul() { var b = teklif; TeklifKapat(); if (b == null) return; Davet(b); ui.Bildir(Dil.Al("mateIn", "n", b.ad), Dil.Al("mateInSub")); }
        public void TeklifKapat() { teklif = null; ui.Teklif(null); }
        /// Teklif eden savaşçı yanınıza yürüyüp bekler
        bool TeklifYuru(Bot b, float dt) { if (b != teklif) return false; b.mv = 0; b.act = Mathf.Max(0, b.act - dt); if (U(b, P) > 2.6f) BotYuru(b, P.x, P.z, 2.4f, 6.5f, dt); else b.rot += Kural.Sar(Mathf.Atan2(P.x - b.x, P.z - b.z) - b.rot) * Mathf.Min(1, dt * 8); return true; }

        // ---- ilk güzel eşya: kurt görevinin sonunda, boş ya da en zayıf yere nadir bir parça düşer ----
        Mob sonOlen; void IlkNadir() { if (sonOlen == null) return; int s = Enumerable.Range(1, 7).OrderBy(i => P.eq[i] == null ? -1 : Kusam.Skor(P.eq[i])).First(); Sacil(sonOlen, Kusam.Yap(s, Kural.KademeOf(P.lvl), 2)); }
    }
}
