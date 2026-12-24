using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Takım ve roller: Alp önde durup yaratıkları üstüne çeker, Avcı uzaktan vurur, Kam iyileştirir, Ocaklı taş ve büyük düşman kırar.
    /// Oyuncunun yanında eksik rolleri dolduran üç yapay arkadaş yürür.
    public partial class Oyun
    {
        public readonly List<Bot> takim = new(); public bool takimAcik => takim.Count > 0;
        float cekT; static bool Tank(Canli c) => c is Kahraman k ? k.cls.ad == "alp" : c is Bot b && b.takim && b.cls.ad == "alp"; bool Bizden(Canli c) => c == P || c is Bot { takim: true };
        /// Kayıtlı karakter: bir kez seçilir, sonra hep onunla oynanır
        public static string Kayitli { get => PlayerPrefs.GetString("kut.karakter", ""); set { PlayerPrefs.SetString("kut.karakter", value); PlayerPrefs.Save(); } }
        void KarakterBul() { if (Kural.Siniflar.ContainsKey(Kayitli)) secili = Kayitli; else secili = Kural.Sira.OrderByDescending(KayitliSeviye).First(); }

        // ---- takım: oyuncu kendisi kurar, en çok sekiz kişi ----
        public const int TakimBoy = 8, YoldasSay = TakimBoy - 1; static readonly float[] TakimPay = { 1, 1.2f, 1.3f, 1.4f, 1.45f, 1.5f, 1.55f, 1.6f };
        /// Takım kalabalıklaştıkça yaratıktan gelen deneyim artar: 2 kişi 1.2, 3 kişi 1.3 … 8 kişi 1.6; en az dört kişi ve hepsi aynı klandansa .05 fazla
        public bool KlanTakimi => Klan != "" && YakinTakim >= 3 && takim.All(b => KlanUye.Contains(b.ad)); public float TakimDeneyim => TakimPay[Mathf.Min(YakinTakim, YoldasSay)] + (KlanTakimi ? .05f : 0);
        /// Yan yana olmayan takım sayılmaz: uzaktaki ya da yatan arkadaş bonus vermez, obada duran da savaşandan deneyim alamaz
        public const float Yan = 15; public int YakinTakim => takim.Count(Yanimda); public bool Yanimda(Bot b) => !b.olu && U(b, P) < Yan;
        /// Hasar payı: deneyim ve ganimet indirilen cana göre bölünür. Takım tek kişi sayılır, kendi içinde bölünmez; oyuncu uzaktaysa yalnız kendi vurduğunu alır.
        public float Pay(Mob e) { float t = 0, b = 0; bool yan = U(e, P) < Yan; foreach (var (k, v) in e.hasar) { t += v; if (k == P || yan && Bizden(k)) b += v; } return t > 0 ? b / t : 1; }
        void TakimKur() { var ad = PlayerPrefs.GetString("kut.takimAd", "").Split(',', StringSplitOptions.RemoveEmptyEntries); foreach (var b in bot) if (ad.Contains(b.ad) && takim.Count < YoldasSay) Kat(b); }
        void Kat(Bot b) { b.takim = true; b.devT = null; b.olu = false; b.lv = P.lvl; b.max = b.hp = TakimCan(b); b.t = null; takim.Add(b); var (x, z) = Yeri(b); Koy(b, x, z); }
        void TakimYaz() { if (ruya) return; PlayerPrefs.SetString("kut.takimAd", string.Join(",", takim.Select(b => b.ad))); PlayerPrefs.Save(); }
        public bool Davet(Bot b) { if (P == null || b.takim || takim.Count >= YoldasSay) return false; Kat(b); if (Klan != "") KlanEkle(b.ad); TakimYaz(); ui.Haber(Dil.Al("joined", "n", b.ad), "#9ff0a8"); ui.Ses("seviye"); return true; }
        public void Cikar(Bot b) { if (!b.takim) return; b.takim = b.olu = false; b.t = null; takim.Remove(b); foreach (var e in dusman) if (e.hedef == b) e.hedef = null; TakimYaz(); }
        /// Önerilen kadro: her sınıftan iki kişi (oyuncu dahil)
        public int KacVar(string c) => takim.Count(b => b.cls.ad == c) + (P.cls.ad == c ? 1 : 0);
        public void TakimDoldur() { while (takim.Count < YoldasSay) { var c = Kural.Sira.OrderBy(KacVar).FirstOrDefault(q => KacVar(q) < 2); var b = c == null ? null : bot.FirstOrDefault(q => q.cls.ad == c && !q.takim); if (b == null) break; Davet(b); } }
        /// Takımdan çıkar: herkes kendi avına döner
        public void TakimBirak() { if (takim.Count == 0) return; foreach (var b in takim.ToList()) Cikar(b); ui.Bildir("", Dil.Al("teamLeft")); ui.Ses("tik"); }
        // sınama için: takımı üç farklı rolle doldurur ya da dağıtır
        public void TakimDegis() { if (takim.Count > 0) { foreach (var b in takim.ToList()) Cikar(b); return; } foreach (var c in Kural.Sira) if (c != P.cls.ad) Davet(bot.First(q => q.cls.ad == c && !q.takim)); }

        // ---- klan: gerçek oyuncular sunucuyla gelecek, şimdilik üyeler yapaydır ----
        public const int KlanBedel = 1000, KlanSv = 5; public static string Klan { get => PlayerPrefs.GetString("kut.klan", ""); private set => PlayerPrefs.SetString("kut.klan", value); }
        public static string[] KlanUye => PlayerPrefs.GetString("kut.klanUye", "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        static void KlanEkle(string ad) { var l = KlanUye; if (!l.Contains(ad)) PlayerPrefs.SetString("kut.klanUye", string.Join(",", l.Append(ad))); }
        public bool KlanKur(string ad) { ad = ad.Trim().Replace(",", ""); if (P == null || Klan != "" || ad.Length < 2 || P.akce < KlanBedel || P.lvl < KlanSv) return false; P.akce -= KlanBedel; Klan = ad; foreach (var b in takim) KlanEkle(b.ad); Kaydet(); ui.Bildir(ad, Dil.Al("clanMade")); ui.Ses("seviye"); fx.Isik(P.x, P.z, "#ffd76a"); return true; }

        // ---- otomatik av ----
        [NonSerialized] public bool farm; float farmX, farmZ, farmT, farmBos;
        public void FarmDegis() { if (P == null || P.olu || evre != Evre.Oyun || panel || ors || konusan != null) return; farm = !farm; farmX = P.x; farmZ = P.z; farmBos = 0; git = false; if (!farm) P.savas = false; ui.Bildir("", Dil.Al(farm ? "farmOn" : "farmOff")); ui.Ses("tik"); ui.Gorevi(); }
        void FarmAkli(float dt)
        {
            farmT -= dt; if (P.hp < P.max * .45f) Ic(); if (!(P.savas && Gecerli(P.kilit, 22)))
            {
                float Puan(Mob q) => U(q, P) - (Simdiki.diyar == Zemin.No && Simdiki.tur.Contains(q.tur.ad) ? 9 : 0); bool Uygun(Mob q) => Gecerli(q, 40) && !q.tur.bas && q.tur.ad != "vein" && (q.x - farmX) * (q.x - farmX) + (q.z - farmZ) * (q.z - farmZ) < 18 * 18 && q.lv <= P.lvl + 3 && KacVurus(q) < 12 && (q.hedef == null || Bizden(q.hedef));
                // canı azsa ve iksiri yoksa biraz dinlenir
                var m = Saldiran(8) ?? (P.hp < P.max * .35f && P.pot < 1 ? null : dusman.Where(Uygun).OrderBy(Puan).FirstOrDefault()); if (m != null) { farmBos = 0; P.kilit = m; P.savas = true; P.bekleyen = 0; } else { if (P.hp > P.max * .6f) farmBos += dt; if (farmBos > 20) { farm = false; ui.Bildir("", Dil.Al("farmNone")); return; } Yuru(dt, farmX, farmZ, 2.5f); return; }
            }
            if (farmT > 0 || P.kilit == null || U(P.kilit, P) - P.kilit.r > Mathf.Max(3, El.menzil) || P.Bicakli) return; farmT = .9f; bool can = P.hp < P.max * .6f; if (P.cls.ad is "kam" or "ocakli" && !can && P.cd1 <= 0) Yetenek(1); else if (P.cd1 <= 0) Yetenek(P.cls.ad == "kam" && can && P.cd2 <= 0 ? 2 : 1); else if (P.cd2 <= 0 && (P.cls.ad != "kam" || can)) Yetenek(2); else if (P.cd3 <= 0 && !string.IsNullOrEmpty(P.yol) && dusman.Count(q => !q.olu && q.tur.ad != "vein" && Bizden(q.hedef) && U(q, P) < 14) > 1) Yetenek(3); else if (YetAcik(4) && P.cdE[0] <= 0) Yetenek(4); else if (YetAcik(5) && P.cdE[1] <= 0) Yetenek(5); else if (YetAcik(6) && P.cdE[2] <= 0 && (P.cls.ad != "kam" || can)) Yetenek(6);
        }
        float TakimCan(Bot b) => Mathf.Round(b.cls.hp * (1 + (P.lvl - 1) * .13f) * 1.5f);
        // yürürken dizilim: Alp önde, Ocaklı yanda, Kam ve Avcı arkada
        (float x, float z) Yeri(Bot b) { var (yan, on) = b.cls.ad switch { "alp" => (-.8f, 2.6f), "ocakli" => (2, .7f), "kam" => (-1.5f, -2.4f), _ => (1.6f, -2.7f) }; int si = 0; foreach (var q in takim) { if (q == b) break; if (q.cls == b.cls) si++; } if (si > 0) { yan = -yan * 1.9f; on -= .9f * si; } float s = Mathf.Sin(P.rot), c = Mathf.Cos(P.rot); return (P.x + s * on + c * yan, P.z + c * on - s * yan); }
        void BotYuru(Bot b, float gx, float gz, float pay, float hiz, float dt)
        {
            float d = Mathf.Sqrt((gx - b.x) * (gx - b.x) + (gz - b.z) * (gz - b.z)); if (d <= pay) { b.takil = 0; return; } float a = Mathf.Atan2(gx - b.x, gz - b.z), h = Mathf.Min(hiz * dt, d); b.rot += Kural.Sar(a - b.rot) * Mathf.Min(1, dt * 10); b.mv = 1; Adim(b, Mathf.Sin(a) * h, Mathf.Cos(a) * h, Zemin.Buyuk, true); b.takil = d > b.ld - .4f * dt * hiz ? b.takil + dt : 0; b.ld = d; if (b.takil > .5f) Adim(b, Mathf.Cos(a) * h * 1.3f * b.yan, -Mathf.Sin(a) * h * 1.3f * b.yan, Zemin.Buyuk, true); if (b.takil > 2) { b.takil = 0; b.yan = -b.yan; }
        }
        void TakimAkli(Bot b, float dt)
        {
            if (Tank(P) && b == takim[0] && (cekT -= dt) < 0) { cekT = 2.5f; foreach (var e in dusman) if (!e.olu && !e.ozel && e.tur.spd > 0 && e.hedef is Bot { takim: true } && U(e, P) < 5.5f && Pesinde < 5) { e.hedef = P; e.kovT = 0; } }
            b.cd -= dt; b.becT -= dt; b.yaraT += dt; b.act = Mathf.Max(0, b.act - dt); b.mv = 0; float mx = TakimCan(b); if (mx != b.max) { b.hp *= mx / b.max; b.max = mx; b.lv = P.lvl; }
            if (b.olu) { if ((b.yatT += dt) > 9) { b.olu = false; b.hp = b.max * .6f; var (x, z) = Yeri(b); /* takım hâlâ dev kesiyorsa onların yanında kalkar */ var es = takim.FirstOrDefault(q => q != b && !q.olu && q.t is { olu: false } && q.t.tur.dev && Bizden(q.t.hedef)); if (es != null) { b.t = es.t; float ka2 = Mathf.Atan2(es.x - es.t.x, es.z - es.t.z); x = es.t.x + Mathf.Sin(ka2) * 8; z = es.t.z + Mathf.Cos(ka2) * 8; } Koy(b, x, z); fx.Isik(b.x, b.z, "#8df0a8"); } return; }
            if (b.yaraT > 4) b.hp = Mathf.Min(b.max, b.hp + b.max * .06f * dt); float up = U(b, P); bool devde = b.t is { olu: false } && b.t.tur.dev && Bizden(b.t.hedef) && U(b, b.t) < 18; if (up > 24 && !devde) { var (x, z) = Yeri(b); Koy(b, x, z); up = 3; b.t = null; }
            string c = b.cls.ad; if (b.t != null && !devde && (!Gecerli(b.t, 20) || up > 13)) b.t = null; if (P.savas && Gecerli(P.kilit, 14)) { if (!(devde && P.kilit.tur.dev == false && up > 13) && (c != "alp" || b.t == null)) b.t = P.kilit; } else if (b.t != null && b.t.tur.ad == "vein") b.t = null;
            if (b.t == null && up < 11 && !P.olu) b.t = dusman.Where(e => e.tur.ad != "vein" && Gecerli(e, 12) && Bizden(e.hedef)).OrderBy(e => U(e, b)).FirstOrDefault();
            // Alp başkasına saldıranı üstüne çeker
            if (c == "alp") { var k = dusman.Where(e => !e.olu && e.tur.spd > 0 && Bizden(e.hedef) && e.hedef != b && U(e, b) < 9 && Gecerli(e, 14)).OrderBy(e => U(e, b)).FirstOrDefault(); if (k != null) { if (b.t == null || b.t.hedef == b && !b.t.tur.dev || b.t.tur.ad == "vein") b.t = k; if (b.becT < 0) { b.becT = 7; b.act = .4f; fx.Halka(b.x, b.z, 7, "#ffd76a", .6f); foreach (var e in dusman) if (!e.olu && e.tur.spd > 0 && !e.ozel && U(e, b) < 7 && Bizden(e.hedef) && !(e.tur.dev && Tank(e.hedef))) { e.hedef = b; e.kovT = 0; } } } }
            if (c == "kam" && b.becT < 0)
            {
                Canli z = P.olu || U(P, b) > 14 ? null : P.hp < P.max * .75f ? P : null; foreach (var o in takim) if (!o.olu && o.hp < o.max * .7f && (z == null || o.hp / o.max < z.hp / z.max)) z = o;
                if (z != null) { b.becT = 6; b.act = .4f; b.rot = Mathf.Atan2(z.x - b.x, z.z - b.z); fx.Isik(z.x, z.z, "#8df0a8"); if (z == P) Iyiles(P.max * .13f); else { z.hp = Mathf.Min(z.max, z.hp + z.max * .3f); fx.Sac(z.x, z.y + 1, z.z, 10, "#8df0a8", 1.5f, 4, .8f); } return; }
            }
            if (b.t == null) { var (x, z) = Yeri(b); BotYuru(b, x, z, 1, up > 7 ? 9 : 7, dt); return; }
            // devin büyük dairesinden çıkar
            if (b.t.tur.dev) { DevDovus(b, c, dt); return; }
            var t = b.t; float d = U(t, b) - t.r * t.boy, men = b.cls.yakin > 0 ? 1.5f : 8; if (d > men) { BotYuru(b, t.x, t.z, men, 7, dt); return; }
            // uzaktan vuranlar dibine gelen olursa geri çekilir
            if (b.cls.yakin == 0 && d < 3 && t.hedef != b) { float a = Mathf.Atan2(b.x - t.x, b.z - t.z); BotYuru(b, b.x + Mathf.Sin(a) * 3, b.z + Mathf.Cos(a) * 3, .1f, 4.5f, dt); return; }
            YoldasVur(b, t, c, dt);
        }
        /// Dev dövüşünde herkes kendi yerini alır ve orada kalır: öncüler dibinde durur, kırıcı daireden bir adım çıkıp döner, uzaktan vuranlar hiç kıpırdamaz
        void DevDovus(Bot b, string c, float dt)
        {
            var t = b.t; bool yakin = b.cls.yakin > 0; int n = takim.IndexOf(b); float ic = t.r + 1.35f, d = U(t, b); if (b.yerDev != t) { b.yerDev = t; b.yerli = false; b.yerT = 0; }
            if (c == "ocakli" && t.ozel && t.wind < 1.1f && d < DevDaire + .5f) { float a = Mathf.Atan2(b.x - t.x, b.z - t.z); BotYuru(b, t.x + Mathf.Sin(a) * (DevDaire + .9f), t.z + Mathf.Cos(a) * (DevDaire + .9f), .1f, 7.5f, dt); b.yerli = false; b.yerT = 0; return; }
            if (c == "ocakli" && t.ozel && d < DevDaire + 1.6f && d > ic + 1) { b.rot = Mathf.Atan2(t.x - b.x, t.z - b.z); return; }
            float en = yakin ? ic + 1.1f : 10.5f; if (b.yerli && d <= en && (yakin || d > DevDaire + .3f)) { YoldasVur(b, t, c, dt); return; }
            b.yerli = false; b.yerT += dt; float ac = n * 2 * Mathf.PI / YoldasSay + t.devNo, r = yakin ? ic : DevDaire + 2.2f, yx = t.hx + Mathf.Sin(ac) * r, yz = t.hz + Mathf.Cos(ac) * r; if (yakin) { yx = t.x + Mathf.Sin(ac) * r; yz = t.z + Mathf.Cos(ac) * r; } float q = Mathf.Sqrt((b.x - yx) * (b.x - yx) + (b.z - yz) * (b.z - yz));
            if (q < .5f || b.yerT > 2.5f && d <= en && (yakin || d > DevDaire + .3f)) { b.yerli = true; b.yerT = 0; b.takil = 0; return; } BotYuru(b, yx, yz, .3f, 7, dt);
        }
        void YoldasVur(Bot b, Mob t, string c, float dt)
        {
            b.rot += Kural.Sar(Mathf.Atan2(t.x - b.x, t.z - b.z) - b.rot) * Mathf.Min(1, dt * 10); if (b.cd > 0) return; b.act = .4f; b.cd = c switch { "ocakli" => 1.5f, "alp" => 1.2f, _ => 1.15f }; if (P.hizT > 0) b.cd /= 1 + P.gucO; float g = Guc() / El.atk * c switch { "alp" => .28f, "ocakli" => .52f, "avci" => .42f, _ => .25f };
            if (c == "ocakli" && b.becT < 0) { b.becT = 9; Sonra(.18f, () => { if (!t.olu) { fx.Halka(t.x, t.z, 2.6f, "#ff9a3a"); Vur(t, g * 1.8f, b, 0, t.tur.bas ? .4f : 1.2f); } }); } else if (b.cls.yakin > 0) Sonra(.16f, () => Vur(t, g, b)); else At(b, t, g, c == "avci");
        }
        void TakimYara(Bot b, float d) { if (b.olu) return; b.hp -= d * R(.85f, 1.1f) * (b.cls.ad == "alp" ? .42f : .8f) * (P.korT > 0 ? 1 - P.gucO : 1); b.yaraT = 0; fx.Sac(b.x, b.y + 1.1f, b.z, 4, "#ff8a78", 2, 2, .3f); if (b.hp > 0) return; b.hp = 0; b.olu = true; b.yatT = 0; b.t = null; ui.Haber(Dil.Al("mateDown", "n", b.ad), "#ff9a86"); }
        /// Vurulan yaratığın kime döneceği
        void Kizdir(Mob e, Canli kim)
        {
            if (e.tur.spd <= 0 || !Bizden(kim) && e.hedef != null) return; if (e.hedef == null) { Canli h = kim; if (Bizden(kim) && !Tank(kim)) { var t = takim.FirstOrDefault(b => Tank(b) && !b.olu && U(b, e) < 8); if (t != null && UnityEngine.Random.value < .65f) h = t; } e.hedef = h; e.kovT = 0; } else if (Tank(kim) && !Tank(e.hedef) && !e.ozel && (kim == P || UnityEngine.Random.value < .5f)) { e.hedef = kim; e.kovT = 0; }
        }
        // ---- takım devi ----
        public const int DevKisi = 4, DevDon = 240; public const float DevDaire = 5.4f;
        /// Son altı saniyede bu deve kaç ayrı kişi vurdu
        public int DevVuran(Mob e) => e.vuran.Count(v => gecen - v.Value < 6 && !v.Key.olu);
        public bool KabukKapali(Mob e) => e.tur.dev && DevVuran(e) < DevKisi;
        void DevDogur(int n, bool yeni = false) { var (t, x, z, lv) = Kural.D.devler[n]; var e = Dogur(t, x, z, lv, null); e.devNo = n; if (yeni) ui.Haber(Dil.Al("giantBack", "n", e.ad), "#c79bff"); }
        void DevlerDogur() { rakip = null; rakipT = 45; for (int i = 0; i < Kural.D.devler.Length; i++) DevDogur(i); }
        /// Dev yuvasında dövüşür: en çok üç adım kayar. Hedefi uzaklaşırsa dibindeki başka birine döner; kimse vurmuyorsa bırakır
        const float DevIp = 3;
        void DevSabit(Mob e, float dt)
        {
            if (e.hedef == null || e.ozel || e.wind > 0) return; bool Var(Canli c) => c != null && !c.olu && (c.x - e.hx) * (c.x - e.hx) + (c.z - e.hz) * (c.z - e.hz) < 196; bool Son(Canli c) => e.vuran.TryGetValue(c, out var t) && gecen - t < 10;
            bool uzak = !Var(e.hedef) || U(e, e.hedef) > e.r + 2.6f; e.kovT = uzak ? e.kovT + dt : 0; if (Var(e.hedef) && e.kovT < .7f) return; e.kovT = 0;
            var l = takim.Cast<Canli>().Append(P).Concat(bot.Where(b => b.devT == e)).Where(c => Var(c) && Son(c)).OrderBy(c => U(c, e) - (Tank(c) ? 3 : 0)).ToList(); var y = l.FirstOrDefault(); if (y == null && Var(e.hedef) && U(e, e.hedef) < 14) return; e.hedef = y; if (y == null) { e.wind = 0; e.vazT = 6; }
        }
        /// İpinin ucundaysa yürümez; erişemediği hedefe kaya fırlatır
        bool DevUzak(Mob e, float a)
        {
            float nx = e.x + Mathf.Sin(a) * .3f - e.hx, nz = e.z + Mathf.Cos(a) * .3f - e.hz; if (nx * nx + nz * nz < DevIp * DevIp && U(e, e.hedef) < e.r + 5) return false;
            if (e.cd < 0 && Bizden(e.hedef)) { e.cd = 3.2f; e.act = .3f; Patla(e.hedef.x, e.hedef.z, 2.2f, 1.1f, e.dmg * .8f, e.ad, Zemin.No > 0, e); ui.Ses("savur"); } return true;
        }
        /// Canı azaldıkça küçük taş yaratıkları yardıma çağırır; dev devrilince onlar da dağılır
        void DevCagir(Mob e) { while (e.dalga < 2 && e.hp / e.max < (e.dalga == 0 ? .66f : .33f)) { e.dalga++; fx.Halka(e.x, e.z, 7, "#ff8a26", .7f); ui.Ses("yer"); sars = Mathf.Max(sars, .25f); float a0 = R(0, 6.28f); for (int i = 0; i < 3; i++) { float a = a0 + i * 2.094f; var y = Dogur(Zemin.No > 0 ? "buz" : "yonga", e.x + Mathf.Sin(a) * 4, e.z + Mathf.Cos(a) * 4, Mathf.Max(1, e.lv - 5), null); y.sahip = e; y.hedef = e.hedef ?? P; y.cd = R(.8f, 1.6f); } } }
        // ---- rakip takım: takımda olmayan yapay oyuncular ara sıra başka bir devi keser ----
        Mob rakip; float rakipT = 45; public Mob Rakip => rakip;
        void RakipAkli(float dt)
        {
            if (rakip != null) { if (rakip.olu || !dusman.Contains(rakip) || !bot.Any(b => b.devT == rakip)) { foreach (var b in bot) b.devT = null; rakip = null; rakipT = R(60, 110); } return; }
            if ((rakipT -= dt) > 0) return; rakipT = 15; var d = dusman.Where(e => e.tur.dev && !e.olu && e.hedef == null && U(e, P) > 14 && P.kilit != e).OrderBy(_ => UnityEngine.Random.value).FirstOrDefault(); if (d == null) return;
            var l = bot.Where(b => !b.takim).GroupBy(b => b.cls.ad).SelectMany(g => g.OrderBy(b => b.i).Select((b, n) => (b, n))).OrderBy(q => q.n).Take(5).Select(q => q.b).ToList(); if (l.Count < DevKisi) return; rakip = d; foreach (var b in l) { b.devT = d; b.t = null; } ui.Haber(Dil.Al("rivalGo", "n", d.ad), "#9fc4ff");
        }
        void DevDus(Mob e)
        {
            string ak = "kut.dev." + e.tur.ad; bool ilk = PlayerPrefs.GetInt(ak, 0) == 0; PlayerPrefs.SetInt(ak, 1); int t = Mathf.Max(Kural.KademeOf(P.lvl), Kural.KademeOf(e.lv)); if (Kusam.Seviye[t] > P.lvl + 3) t--; float ks = e.tur.ad.EndsWith("ata") ? .6f : .25f; if (ilk || UnityEngine.Random.value < ks) Sacil(e, Kusam.Yap(ilk ? 0 : UnityEngine.Random.Range(0, 8), t, 4, 4)); else Sacil(e, Kusam.Yap(UnityEngine.Random.Range(0, 8), t, 3)); for (int i = 0; i < 2; i++) Sacil(e, Kusam.Dussun(P.lvl + 1, 40, null)); P.pot = Mathf.Min(99, P.pot + 5);
        }
        /// Büyük düşmanların (dev, bölge efendisi, sürü başı) önü sert, arkası zayıftır: önden .85, yandan 1, arkadan 1.35
        public static bool Buyuk(Mob e) => e.tur.spd > 0 && (e.tur.dev || e.tur.bas || e.sefi); public const float ArkaAci = 2;
        static float YonAci(Mob e, Canli k) => Mathf.Abs(Kural.Sar(Mathf.Atan2(k.x - e.x, k.z - e.z) - e.rot)); static bool Arkada(Mob e, Canli k) => YonAci(e, k) > ArkaAci;
        static float Yonu(Mob e, Canli k) { if (!Buyuk(e)) return 1; float a = YonAci(e, k); return a > ArkaAci ? 1.35f : a < .9f ? .85f : 1; } float arkaT = -9;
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
        float RolGuc(Mob e) { if (P.Bicakli) return 1; float d = U(e, P) - e.r; return P.cls.ad switch { "avci" => d > 6 ? 1.3f : d < 2.5f ? .8f : 1, "ocakli" => e.tur.tas || e.tur.bas ? 1.4f : 1, _ => 1 }; }
        void TakimIyi(float oran) { foreach (var b in takim) if (!b.olu && U(b, P) < 12) { b.hp = Mathf.Min(b.max, b.hp + b.max * oran); fx.Sac(b.x, b.y + 1, b.z, 8, "#8df0a8", 1.5f, 4, .8f); } }
    }
}
