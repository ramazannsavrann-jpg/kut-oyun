using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Takım ve roller: Alp önde durup yaratıkları üstüne çeker, Avcı uzaktan vurur, Kam iyileştirir, Ocaklı taş ve büyük düşman kırar.
    /// Oyuncunun yanında eksik rolleri dolduran üç yapay arkadaş yürür.
    public partial class Oyun
    {
        public readonly List<Bot> takim = new(); [NonSerialized] public bool takimAcik = true;
        float cekT; static bool Tank(Canli c) => c is Kahraman k ? k.cls.ad == "alp" : c is Bot b && b.takim && b.cls.ad == "alp"; bool Bizden(Canli c) => c == P || c is Bot { takim: true };
        /// Kayıtlı karakter: bir kez seçilir, sonra hep onunla oynanır
        public static string Kayitli { get => PlayerPrefs.GetString("kut.karakter", ""); set { PlayerPrefs.SetString("kut.karakter", value); PlayerPrefs.Save(); } }
        void KarakterBul() { if (Kural.Siniflar.ContainsKey(Kayitli)) secili = Kayitli; else secili = Kural.Sira.OrderByDescending(KayitliSeviye).First(); }

        void TakimKur()
        {
            takim.Clear(); if (!takimAcik) return; foreach (var c in Kural.Sira) { if (c == P.cls.ad) continue; var b = bot.First(q => q.cls.ad == c && !takim.Contains(q)); b.takim = true; b.lv = P.lvl; b.max = b.hp = TakimCan(b); b.t = null; takim.Add(b); var (x, z) = Yeri(b); Koy(b, x, z); }
        }
        float TakimCan(Bot b) => Mathf.Round(b.cls.hp * (1 + (P.lvl - 1) * .13f) * 1.5f);
        public void TakimDegis() { takimAcik = !takimAcik; PlayerPrefs.SetInt("kut.takim", takimAcik ? 1 : 0); if (P == null) return; if (takimAcik) TakimKur(); else { foreach (var b in takim) { b.takim = b.olu = false; b.t = null; foreach (var e in dusman) if (e.hedef == b) e.hedef = null; } takim.Clear(); } }
        // yürürken dizilim: Alp önde, Ocaklı yanda, Kam ve Avcı arkada
        (float x, float z) Yeri(Bot b) { var (yan, on) = b.cls.ad switch { "alp" => (-.8f, 2.6f), "ocakli" => (2, .7f), "kam" => (-1.5f, -2.4f), _ => (1.6f, -2.7f) }; float s = Mathf.Sin(P.rot), c = Mathf.Cos(P.rot); return (P.x + s * on + c * yan, P.z + c * on - s * yan); }
        void BotYuru(Bot b, float gx, float gz, float pay, float hiz, float dt)
        {
            float d = Mathf.Sqrt((gx - b.x) * (gx - b.x) + (gz - b.z) * (gz - b.z)); if (d <= pay) { b.takil = 0; return; } float a = Mathf.Atan2(gx - b.x, gz - b.z), h = Mathf.Min(hiz * dt, d); b.rot += Kural.Sar(a - b.rot) * Mathf.Min(1, dt * 10); b.mv = 1; Adim(b, Mathf.Sin(a) * h, Mathf.Cos(a) * h, Zemin.Buyuk, true); b.takil = d > b.ld - .4f * dt * hiz ? b.takil + dt : 0; b.ld = d; if (b.takil > .5f) Adim(b, Mathf.Cos(a) * h * 1.3f * b.yan, -Mathf.Sin(a) * h * 1.3f * b.yan, Zemin.Buyuk, true); if (b.takil > 2) { b.takil = 0; b.yan = -b.yan; }
        }
        void TakimAkli(Bot b, float dt)
        {
            if (Tank(P) && b == takim[0] && (cekT -= dt) < 0) { cekT = 2.5f; foreach (var e in dusman) if (!e.olu && !e.ozel && e.tur.spd > 0 && e.hedef is Bot { takim: true } && U(e, P) < 5.5f && Pesinde < 5) { e.hedef = P; e.kovT = 0; } }
            b.cd -= dt; b.becT -= dt; b.yaraT += dt; b.act = Mathf.Max(0, b.act - dt); b.mv = 0; float mx = TakimCan(b); if (mx != b.max) { b.hp *= mx / b.max; b.max = mx; b.lv = P.lvl; }
            if (b.olu) { if ((b.yatT += dt) > 9) { b.olu = false; b.hp = b.max * .6f; var (x, z) = Yeri(b); Koy(b, x, z); fx.Isik(b.x, b.z, "#8df0a8"); } return; }
            if (b.yaraT > 4) b.hp = Mathf.Min(b.max, b.hp + b.max * .06f * dt); float up = U(b, P); if (up > 24) { var (x, z) = Yeri(b); Koy(b, x, z); up = 3; b.t = null; }
            string c = b.cls.ad; if (b.t != null && (!Gecerli(b.t, 20) || up > 13)) b.t = null; if (P.savas && Gecerli(P.kilit, 14)) { if (c != "alp" || b.t == null) b.t = P.kilit; } else if (b.t != null && b.t.tur.ad == "vein") b.t = null;
            if (b.t == null && up < 11 && !P.olu) b.t = dusman.Where(e => e.tur.ad != "vein" && Gecerli(e, 12) && Bizden(e.hedef)).OrderBy(e => U(e, b)).FirstOrDefault();
            // Alp başkasına saldıranı üstüne çeker
            if (c == "alp") { var k = dusman.Where(e => !e.olu && e.tur.spd > 0 && Bizden(e.hedef) && e.hedef != b && U(e, b) < 9 && Gecerli(e, 14)).OrderBy(e => U(e, b)).FirstOrDefault(); if (k != null) { if (b.t == null || b.t.hedef == b || b.t.tur.ad == "vein") b.t = k; if (b.becT < 0) { b.becT = 7; b.act = .4f; fx.Halka(b.x, b.z, 7, "#ffd76a", .6f); foreach (var e in dusman) if (!e.olu && e.tur.spd > 0 && !e.ozel && U(e, b) < 7 && Bizden(e.hedef)) { e.hedef = b; e.kovT = 0; } } } }
            if (c == "kam" && b.becT < 0)
            {
                Canli z = P.olu || U(P, b) > 14 ? null : P.hp < P.max * .75f ? P : null; foreach (var o in takim) if (!o.olu && o.hp < o.max * .7f && (z == null || o.hp / o.max < z.hp / z.max)) z = o;
                if (z != null) { b.becT = 6; b.act = .4f; b.rot = Mathf.Atan2(z.x - b.x, z.z - b.z); fx.Isik(z.x, z.z, "#8df0a8"); if (z == P) Iyiles(P.max * .13f); else { z.hp = Mathf.Min(z.max, z.hp + z.max * .3f); fx.Sac(z.x, z.y + 1, z.z, 10, "#8df0a8", 1.5f, 4, .8f); } return; }
            }
            if (b.t == null) { var (x, z) = Yeri(b); BotYuru(b, x, z, 1, up > 7 ? 9 : 7, dt); return; }
            var t = b.t; float d = U(t, b) - t.r * t.boy, men = b.cls.yakin > 0 ? 1.5f : 8; if (d > men) { BotYuru(b, t.x, t.z, men, 7, dt); return; }
            // uzaktan vuranlar dibine gelen olursa geri çekilir
            if (b.cls.yakin == 0 && d < 3 && t.hedef != b) { float a = Mathf.Atan2(b.x - t.x, b.z - t.z); BotYuru(b, b.x + Mathf.Sin(a) * 3, b.z + Mathf.Cos(a) * 3, .1f, 4.5f, dt); return; }
            b.rot += Kural.Sar(Mathf.Atan2(t.x - b.x, t.z - b.z) - b.rot) * Mathf.Min(1, dt * 10); if (b.cd > 0) return; b.act = .4f; b.cd = c switch { "ocakli" => 1.5f, "alp" => 1.2f, _ => 1.15f }; float g = Guc() / P.cls.atk * c switch { "alp" => .28f, "ocakli" => .52f, "avci" => .42f, _ => .25f };
            if (c == "ocakli" && b.becT < 0) { b.becT = 9; Sonra(.18f, () => { if (!t.olu) { fx.Halka(t.x, t.z, 2.6f, "#ff9a3a"); Vur(t, g * 1.8f, b, 0, t.tur.bas ? .4f : 1.2f); } }); } else if (b.cls.yakin > 0) Sonra(.16f, () => Vur(t, g, b)); else At(b, t, g, c == "avci");
        }
        void TakimYara(Bot b, float d) { if (b.olu) return; b.hp -= d * R(.85f, 1.1f) * (b.cls.ad == "alp" ? .42f : .8f); b.yaraT = 0; fx.Sac(b.x, b.y + 1.1f, b.z, 4, "#ff8a78", 2, 2, .3f); if (b.hp > 0) return; b.hp = 0; b.olu = true; b.yatT = 0; b.t = null; ui.Haber(Dil.Al("mateDown", "n", b.ad), "#ff9a86"); }
        /// Vurulan yaratığın kime döneceği
        void Kizdir(Mob e, Canli kim)
        {
            if (e.tur.spd <= 0 || !Bizden(kim) && e.hedef != null) return; if (e.hedef == null) { Canli h = kim; if (Bizden(kim) && !Tank(kim)) { var t = takim.FirstOrDefault(b => Tank(b) && !b.olu && U(b, e) < 8); if (t != null && UnityEngine.Random.value < .65f) h = t; } e.hedef = h; e.kovT = 0; } else if (Tank(kim) && !Tank(e.hedef) && !e.ozel && (kim == P || UnityEngine.Random.value < .5f)) { e.hedef = kim; e.kovT = 0; }
        }
        /// Seviye farkı: zayıf yaratık daha çabuk düşer ve daha az acıtır
        float Ustun(Mob e) => e.tur.bas ? 1 : 1 + Mathf.Clamp(P.lvl - e.lv - (e.sefi ? 2 : 0), 0, 12) * .13f;
        /// Yaratığın dayanıklılığı; gücünüz bunu ne kadar geçerse vuruş o kadar işler
        public static float Zirh(Mob e) => e.tur.zirh * (1 + (e.lv - 1) * .15f) * (e.sefi ? 1.4f : 1);
        float Isleme(Mob e) { float g = Guc(); return Mathf.Clamp((g - Zirh(e)) / g, .3f, 1); }
        /// Aşağı yukarı kaç vuruşta düşer
        public float KacVurus(Mob e) => e.max / Mathf.Max(1, Guc() * 1.4f * (1 + P.d.crit / 100 * (P.d.critX - 1)) * Isleme(e) * Ustun(e) * RolGuc(e));
        /// Tek dokunuşla güçlenme: en iyi eşyaları giyer, puanları dağıtır
        public int GuclenFark { get { if (P == null) return 0; float t = Time.unscaledTime; if (Application.isPlaying && t - gucT < 1) return gucF; gucT = t; int a = GucSayisi(P); var eq = (Esya[])P.eq.Clone(); var bag = P.bag; var st = (int[])P.st.Clone(); P.bag = new(bag); Kusam.EnIyi(P); Kusam.PuanDagit(P); gucF = GucSayisi(P) - a; P.eq = eq; P.bag = bag; P.st = st; return gucF; } } float gucT = -9; int gucF;
        public void Guclen() { int f = GuclenFark; Kusam.EnIyi(P); Kusam.PuanDagit(P); Kusam.BeceriDagit(P); Yenile(true); gucT = -9; ui.Ses("seviye"); ui.Titre(40); fx.Isik(P.x, P.z, "#ffd76a"); ui.Bildir(Dil.Al("grown", "n", f), ""); Kaydet(); }
        /// Rolün vuruşa katkısı
        float RolGuc(Mob e) { float d = U(e, P) - e.r; return P.cls.ad switch { "avci" => d > 6 ? 1.3f : d < 2.5f ? .8f : 1, "ocakli" => e.tur.tas || e.tur.bas ? 1.4f : 1, _ => 1 }; }
        void TakimIyi(float oran) { foreach (var b in takim) if (!b.olu && U(b, P) < 12) { b.hp = Mathf.Min(b.max, b.hp + b.max * oran); fx.Sac(b.x, b.y + 1, b.z, 8, "#8df0a8", 1.5f, 4, .8f); } }
    }
}
