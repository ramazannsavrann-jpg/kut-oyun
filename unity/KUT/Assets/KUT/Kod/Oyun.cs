using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Oyunun döngüsü: kahraman, kamera, dövüş, görevler. Kurallar web denemesinden taşındı, konumlar web yönündedir.
    public partial class Oyun : MonoBehaviour
    {
        [Serializable] public struct Parca { public string ad; public GameObject g; }
        public Parca[] parcalar; public Camera kamera; public Dunya dunya; public Material yuzey, koz, parilti, golge, cimenMat; public Texture2D cayir, gurultu, harita, harita2; public GameObject[] diyarKok; public Font yazi, yaziKalin, baslik;
        public enum Evre { Secim, Basliyor, Oyun }
        [Serializable] class Kayit { public string cls; public int lvl = 1, xp, akce = 20, koz, pot = 3, gorev, sayac, arti, kor; public float uyku; public List<Esya> eq, bag; public int[] st, sk, kz; public string yol; public int diyar, surum; }

        public class Kahraman : Canli { public Sinif cls; public int lvl = 1, xp, akce, koz, pot, kombo, kor, bekleyen; public int arti { get => eq[0].p; set => eq[0].p = value; } public Esya[] eq = new Esya[8]; public bool Bicakli => eq[0] != null && eq[0].b; public List<Esya> bag = new(); public int[] st = new int[4], sk = new int[9], kz = new int[8]; public float[] cdE = new float[3]; public float savT, korT, hizT, kesT, gucO; public string yol; public Toplam d; public bool savas, kosuyor; public float cd3, kacT, kacX, kacZ, yavas, sirT, duvar, kalkan, kalkanT, cdA, cd1, cd2, cdD, cdP, inv, guc, sakin, atil, dx, dz, dusT; public int sira; public Mob kovala, kilit; public Model.Vurus vur; public bool yan; }
        [NonSerialized] public Kahraman P; [NonSerialized] public Evre evre; [NonSerialized] public string secili = "alp"; public readonly List<Mob> dusman = new(); public readonly List<Bot> bot = new(); class Mermi { public Transform g; public Mob m; public float d, v, t, sersem; public Canli kim; public float x, y, z; public bool ruh; } readonly List<Mermi> mermi = new(); readonly List<(float t, Action f)> sayac = new();
        [NonSerialized] public Vector2 kol; [NonSerialized] public bool suruk, oto, izle; [NonSerialized] public int gorev, adet; [NonSerialized] public float uyku, say; [NonSerialized] public bool git;
        float ka, kp = .9f, kd = 11.2f, kv, dinlen, sars, durak, gecen, kayitT; Vector3 bak; float bakA, bakP = .1f, bakD = 5; Efekt fx; Arayuz ui; readonly Dictionary<string, GameObject> hafif = new(); readonly Dictionary<string, Model> tam = new(); Transform canlilar; bool hazir; Gorev[] G, Av; Cimen ot;
        static float R(float a, float b) => UnityEngine.Random.Range(a, b); static float U(Canli a, Canli b) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));
        public GameObject Al(string ad) => parcalar.First(p => p.ad == ad).g;
        public Efekt Fx => fx; public Arayuz Ui => ui; public float KameraAcisi => ka; public float Gecen => gecen;

        void Start() => Hazirla(); void Update() { if (hazir) { float dt = Mathf.Min(.05f, Time.deltaTime); Ilerle(dt); Ciz(dt); ui.Olc(Time.unscaledDeltaTime); } }
        void OnApplicationPause(bool d) { if (ui != null) ui.olcAtla = 2; if (d) { Kaydet(); Yedek.BulutaYaz(true); } }
        public void Hazirla()
        {
            if (hazir) return; hazir = true; Application.targetFrameRate = 60; Screen.sleepTimeout = SleepTimeout.NeverSleep; Zemin.Yukle(0); Shader.SetGlobalTexture("_KutGurultu", gurultu); Shader.SetGlobalTexture("_KutTas", tas); Shader.SetGlobalTexture("_KutAhsap", ahsap); Shader.SetGlobalTexture("_KutKumas", kumas); Model.Klip = klipler; Model.KurtKlip = kurtKlip; float e = 1 / ((Zemin.N - 1) * Zemin.C); Shader.SetGlobalVector("_KutAlan", new Vector4(Zemin.X0, Zemin.Z0, e, e));
            canlilar = new GameObject("Canlilar").transform; fx = new Efekt(new GameObject("Efektler").transform, parilti, golge); ot = new GameObject("Cimen").AddComponent<Cimen>(); ot.Kur(cimenMat, 4200); kar = KarYagis.Kur(karMat, 700); foreach (var c in Kural.Siniflar.Values) hafif[c.ad] = Al(c.model + "H");
            Vector3? Y(float x, float z) => new Vector3(x, 0, z); Vector3? Damar() { var m = Yakin(dusman.Where(q => q.tur.ad == "vein" && !q.olu)); return m == null ? null : Y(m.x, m.z); }
            Vector3? BasYer() => Y(Kural.D.basYer.x, Kural.D.basYer.y); Vector3? Sef() { var m = Yakin(dusman.Where(q => q.sefi && !q.olu)); return m == null ? null : Y(m.x, m.z); }
            G = new Gorev[] { new() { yazi = "s.0", tur = new[] { "solucan" }, n = 5, yer = () => Y(13, 9) }, new() { yazi = "s.1", tur = new[] { "yavru" }, n = 6, yer = () => Y(-2, 17) }, new() { yazi = "q.0", tur = new[] { "wolf", "boz" }, n = 5, yer = () => Y(0, -29) }, new() { yazi = "q.1", tur = new[] { "vein" }, n = 1, yer = Damar }, new() { yazi = "q.2", tur = Array.Empty<string>(), demirci = true, n = 3, yer = () => Y(Kural.Durak.x, Kural.Durak.y) }, new() { yazi = "q.3", tur = new[] { "yonga" }, n = 6, yer = () => P.x < 0 ? Y(-29, 13) : Y(30, 17) }, new() { yazi = "q.5", tur = new[] { "boz" }, n = 10, yer = () => Y(2, 31) }, new() { yazi = "q.6", tur = new[] { "vein" }, n = 3, yer = Damar },
                new() { yazi = "q.4", tur = new[] { "konco" }, n = 1, yer = BasYer },
                new() { yazi = "o.gec", tur = Array.Empty<string>(), gec = true, n = 1, diyar = 1, yer = BasYer }, new() { yazi = "o.ak", tur = new[] { "ak" }, n = 14, diyar = 1, yer = () => P.x < 0 ? Y(-24, 21) : Y(23, 23) }, new() { yazi = "o.obur", tur = new[] { "obur" }, n = 14, diyar = 1, yer = () => Y(-28, -6) }, new() { yazi = "o.buz", tur = new[] { "buz" }, n = 12, diyar = 1, yer = () => Y(27, -3) }, new() { yazi = "o.sef", tur = new[] { "sef" }, n = 1, diyar = 1, yer = Sef }, new() { yazi = "o.arcura", tur = new[] { "arcura" }, n = 8, diyar = 1, yer = () => Y(-15, -28) }, new() { yazi = "o.boga", tur = new[] { "boga" }, n = 1, diyar = 1, yer = BasYer } };
            // ana görevler bitince sırayla gelen av görevleri
            Av = new Gorev[] { new() { av = true, yazi = "hunt.ak", tur = new[] { "ak" }, n = 15, diyar = 1, yer = G[10].yer }, new() { av = true, yazi = "hunt.obur", tur = new[] { "obur" }, n = 15, diyar = 1, yer = G[11].yer }, new() { av = true, yazi = "hunt.vein", tur = new[] { "vein" }, n = 3, diyar = 1, yer = Damar }, new() { av = true, yazi = "hunt.buz", tur = new[] { "buz" }, n = 12, diyar = 1, yer = G[12].yer }, new() { av = true, yazi = "hunt.arcura", tur = new[] { "arcura" }, n = 8, diyar = 1, yer = G[14].yer }, new() { av = true, yazi = "hunt.boga", tur = new[] { "boga" }, n = 1, diyar = 1, yer = BasYer } };
            Yedek.BuluttanGel(); KarakterBul(); ui = new Arayuz(this); Secime();
        }
        T Yakin<T>(IEnumerable<T> l) where T : Canli => l.OrderBy(m => U(m, P)).FirstOrDefault();
        public Transform canlilarSina => canlilar; string TamAd(string cls) => cls + "/" + Gorunus.Su(cls, 0);
        Model Tam(string cls) { var ta = TamAd(cls); if (!tam.TryGetValue(ta, out var m)) { var ks = Gorunus.Su(cls, 0); var kp = ks == "" ? null : Gorunus.Al<GameObject>(ks); m = new Model(kp ? kp : Al(Kural.Siniflar[cls].model), canlilar); m.kok.localScale = Vector3.one * Kural.Siniflar[cls].boy; fx.Golge(.5f, m.kok); tam[ta] = m; } return m; }

        // ---- kayıt ----
        Kayit Oku(string c) { var s = PlayerPrefs.GetString("kut." + c, ""); return s == "" ? null : JsonUtility.FromJson<Kayit>(s); }
        public int KayitliSeviye(string c) => Oku(c)?.lvl ?? 0;
        public void Kaydet() { if (P == null || evre != Evre.Oyun || ruya) return; KameraYaz(); PlayerPrefs.SetString("kut." + P.cls.ad, JsonUtility.ToJson(new Kayit { cls = P.cls.ad, lvl = P.lvl, xp = P.xp, akce = P.akce, koz = P.koz, pot = P.pot, gorev = gorev, sayac = adet, uyku = uyku, arti = P.arti, kor = P.kor, eq = P.eq.Where(e => e != null).ToList(), bag = P.bag, st = P.st, sk = P.sk, kz = P.kz, yol = P.yol, diyar = Zemin.No, surum = 6 })); PlayerPrefs.SetString("kut.ad", P.ad); PlayerPrefs.Save(); Yedek.BulutaYaz(); }
        /// Yedek kodundaki kaydı açar; oyundaysa önce çıkar, eskisini üstüne yazmaz
        public bool YedekYukle(string kod) { if (!Yedek.Yukle(kod)) return false; if (ruya) { ruya = false; for (int i = 0; i < 3; i++) Gorunus.Dene[i] = null; } P = null; KarakterBul(); Secime(); return true; }

        // ---- başlat ----
        void Bosalt() { foreach (var m in dusman) m.m.Sil(); foreach (var b in bot) b.m.Sil(); dusman.Clear(); bot.Clear(); takim.Clear(); farm = false; mermi.Clear(); sayac.Clear(); basT = 0; yerde.Clear(); foreach (var y in yoldas) y.m.Sil(); yoldas.Clear(); panel = dukkanda = false; fx.Temizle(); satici.ForEach(b => b.m.Sil()); satici.Clear(); }

        public void Secime() { Kaydet(); if (ruya) { ruya = false; for (int i = 0; i < 3; i++) Gorunus.Dene[i] = null; } if (teklif != null) TeklifKapat(); Bosalt(); P = null; DiyarKur(0); evre = Evre.Secim; ui.Secim(); }
        public void Basla(string ad)
        {
            if (!RuyaGordu) { RuyaBas(ad); return; } Bosalt(); var c = Kural.Siniflar[secili]; var k = Oku(secili); bool yeni = k == null; k ??= new Kayit { surum = 6 }; DiyarKur(Mathf.Clamp(k.diyar, 0, 1)); if (k.surum < 4 && k.gorev >= 7) { k.gorev = 7; k.sayac = 0; } if (k.surum < 5 && k.gorev > 0) k.gorev += 2; /* demirci görevi 7. sıradan 4. sıraya geldi */ if (k.surum < 6) { if (k.gorev == 7) { k.gorev = 8; k.sayac = 0; } else if (k.gorev is >= 4 and < 7) k.gorev++; } P = new Kahraman { cls = c, ad = ad, rot = Mathf.PI, lvl = k.lvl, xp = k.xp, akce = k.akce, koz = k.koz, pot = k.pot, kor = k.kor, sakin = 9, m = Tam(secili), yol = k.yol }; if (k.kz?.Length == 8) P.kz = k.kz;
            // eski kayıtta eşya yoktu: seviyesine uygun başlangıç kuşamı verilir
            if (k.eq != null && k.eq.Any(e => e.s == 0)) { foreach (var e in k.eq) P.eq[e.s] = e; P.bag = k.bag ?? new(); if (k.st?.Length == 4) P.st = k.st; if (k.sk != null) for (int i = 0; i < Mathf.Min(9, k.sk.Length); i++) P.sk[i] = k.sk[i]; } else if (yeni) P.eq[0] = new Esya { b = true }; else { int t0 = Kural.KademeOf(k.lvl); P.eq[0] = Kusam.Yap(0, t0, 0, k.arti); P.eq[2] = Kusam.Yap(2, t0); P.eq[4] = Kusam.Yap(4, t0); } P.d = Kusam.Hesap(P); orsYer = 0; gorev = Mathf.Max(0, k.gorev); adet = k.sayac; uyku = k.uyku; P.max = CanOf(); P.hp = P.max; Koy(P, Kural.D.dogus.x, Kural.D.dogus.y); ka = 0; kp = PlayerPrefs.GetFloat("kut.aci", .42f); izle = PlayerPrefs.GetInt("kut.izle", 1) == 1; git = false; kol = Vector2.zero;
            Doldur(); TakimKur(); isin = 0; DemirciSina(); if (Simdiki.gec && Zemin.No == 1) GorevBitti(); else SefSina();
            evre = Evre.Basliyor; say = 3.2f; ui.Oyun(); ui.Gorevi();
        }
        void Doldur()
        {
            for (int i = 0; i < 12; i++) { float a = i / 12f * 6.283f, d = 1.1f * (i % 2); var s = Kural.Siniflar[Kural.Botlar[i, 1]]; var b = new Bot { ad = Kural.Botlar[i, 0], cls = s, i = i, lv = P.lvl, str = R(.8f, 1.3f), rot = Mathf.PI + R(-.4f, .4f), f = Kural.D.alanlar[i % 5 < 3 ? 0 : 1 + i % 2], cd = R(0, 1), ph = R(0, 6), ox = R(-1.6f, 1.6f), oz = R(-1.2f, 1.2f), yan = i % 2 > 0 ? 1 : -1, amac = UnityEngine.Random.Range(5, 10), m = new Model(hafif[s.ad], canlilar) }; b.m.g.SetActive(true); fx.Golge(.5f, b.m.kok); Koy(b, Kural.D.dogus.x + Mathf.Cos(a) * (2.6f + d), Kural.D.dogus.y - 1 + Mathf.Sin(a) * (2.4f + d)); if (b.ad == P.ad) b.ad += "2"; bot.Add(b); }
            foreach (var f in Kural.D.alanlar) for (int i = 0; i < f.n; i++) { var q = Bos(f); Dogur(f.tur, q.x, q.y, f.lv, f); } foreach (var v in Kural.D.damarlar) Dogur("vein", v.x, v.y, 1, null); BasDogur(); DevlerDogur(); SaticiKoy(); konusan = null; ors = false;
        }
        public Gorev Simdiki => P == null ? null : ruya ? RuyaGorev : P.Bicakli && gorev >= 1 ? SilahGorev : gorev < G.Length ? G[gorev] : Av[(gorev - G.Length) % Av.Length];

        // ---- hareket ----
        static void Koy(Canli e, float x, float z) { e.x = x; e.z = z; e.y = Zemin.Yuk(x, z); }
        static void It(Canli e, IReadOnlyList<Vector3> l) { for (int i = 0; i < l.Count; i++) { var s = l[i]; float dx = e.x - s.x, dz = e.z - s.y, m = s.z + .35f; if (Mathf.Abs(dx) < m && Mathf.Abs(dz) < m) { float d = Mathf.Sqrt(dx * dx + dz * dz); if (d < m && d > .001f) { e.x = s.x + dx / d * m; e.z = s.y + dz / d * m; } } } }
        static void Adim(Canli e, float dx, float dz, IReadOnlyList<Vector3> l, bool serbest = false) { float ox = e.x, oz = e.z; e.x = Mathf.Clamp(e.x + dx, -46, 46); e.z = Mathf.Clamp(e.z + dz, -45.5f, 46); It(e, l); float y = Zemin.Yuk(e.x, e.z), u = Mathf.Sqrt((e.x - ox) * (e.x - ox) + (e.z - oz) * (e.z - oz)); if (!serbest && u > .001f && y - e.y > u * 1.5f + .28f) { e.x = ox; e.z = oz; } e.y = Zemin.Yuk(e.x, e.z); }
        Vector2 Yon() => new(Mathf.Cos(ka) * kol.x - Mathf.Sin(ka) * kol.y, -Mathf.Sin(ka) * kol.x - Mathf.Cos(ka) * kol.y);
        public void KamerayiCevir(Vector2 d) { ka -= d.x * .0075f; kp = Mathf.Clamp(kp - d.y * .0055f, .1f, 1.3f); dinlen = 4; }
        static readonly float[] Aci = { .9f, .42f, .16f }; public int KameraTuru => kp > .66f ? 0 : kp > .28f ? 1 : 2;
        public void KameraSec() { kp = Aci[(KameraTuru + 1) % 3]; if (P != null) ka = Kural.Sar(P.rot + Mathf.PI); dinlen = 0; KameraYaz(); }
        void KameraYaz() { PlayerPrefs.SetFloat("kut.aci", kp); PlayerPrefs.SetInt("kut.izle", izle ? 1 : 0); }
        public void IzleDegis() { izle = !izle; KameraYaz(); }

        // ---- güç ----
        float CanOf() => Mathf.Round((P.cls.hp * (1 + (P.lvl - 1) * .11f) + P.d.hp) * P.d.hpP);
        float Guc() => (8 + P.lvl * 2.3f + P.d.atk) * (1 + P.arti * .17f) * (1 + Mathf.Min(10, P.kor) * .08f) * El.atk * P.d.dmg * (P.guc > 0 ? 1.45f : 1) * (P.savT > 0 ? 1 + P.gucO : 1);
        void Kazan(int xp, int akce, int koz)
        {
            P.xp += xp; P.akce += akce; P.koz += koz; if (P.lvl >= Kural.EnSv) P.xp = 0; while (P.lvl < Kural.EnSv && P.xp >= Kural.Gerek(P.lvl)) { P.xp -= Kural.Gerek(P.lvl); P.lvl++; Yenile(true); fx.Isik(P.x, P.z, "#ffd76a"); fx.Sac(P.x, P.y + 1, P.z, 26, "#ffd76a", 4, 6, .9f); ui.Sayi(P.x, P.y + 3, P.z, Dil.Al("levelUp", "l", P.lvl), "#ffe28a", 24); ui.Ses("seviye"); ui.Titre(60); if (P.lvl == Kusam.YolSv) ui.Bildir(Dil.Al("pathOpen"), Dil.Al("pathOpenSub")); else if (YetSv.Contains(P.lvl)) ui.Bildir(Dil.Al("newSkill"), Dil.Al(P.cls.ad + ".s" + (Array.LastIndexOf(YetSv, P.lvl) + 1))); else if (P.lvl == 2) ui.Bildir(Dil.Al("points", "n", 3), Dil.Al("tipPoints2")); }
        }
        public void SeviyeVer(int n) { for (int i = 0; i < n; i++) Kazan(Kural.Gerek(P.lvl) - P.xp, 0, 0); }

        // ---- vurma ----
        void Sonra(float d, Action f) => sayac.Add((d, f));
        IEnumerable<Mob> Hedefler(float r) => Hedefler(r, P.x, P.z); IEnumerable<Mob> Hedefler(float r, float x, float z) => dusman.Where(m => !m.olu && Mathf.Sqrt((m.x - x) * (m.x - x) + (m.z - z) * (m.z - z)) - m.r < r);
        Mob Nisan(float r) { if (Gecerli(P.kilit, r) && !(P.kilit.tur.ad == "vein" && Saldiran(5) != null)) return P.kilit; float F(Mob m) => U(m, P) - m.r + Mathf.Abs(Kural.Sar(Mathf.Atan2(m.x - P.x, m.z - P.z) - P.rot)) * .8f + (m.tur.ad == "vein" ? 20 : 0) + (m.tur.ad == "konco" && !m.soruldu ? 50 : 0) + (m == P.kilit ? -2 : 0); var b = Hedefler(r).Where(q => !q.tur.dev || q.hedef == P).OrderBy(F).FirstOrDefault(); if (b != null) P.kilit = b; return b; }
        void Bak(Canli m) => P.rot = Mathf.Atan2(m.x - P.x, m.z - P.z);
        void Hareket(string tur, float sure, float an, Action f) { P.yan = !P.yan; P.vur = new Model.Vurus { tur = tur, sure = sure, an = an, f = f, yan = P.yan, no = P.kombo }; }
        void At(Canli kim, Mob m, float d, bool ok, float v = 0, float sersem = 0) { var g = fx.Ekle(ok ? "ok" : "kure", ok ? "#f0dfb8" : "#6ff5e2", 9, null, _ => 1); mermi.Add(new Mermi { g = g, m = m, d = d, kim = kim, v = v > 0 ? v : ok ? 27 : 17, sersem = sersem, ruh = !ok, x = kim.x + Mathf.Sin(kim.rot) * .6f, y = kim.y + 1.35f, z = kim.z + Mathf.Cos(kim.rot) * .6f }); }
        bool Onde(Canli e, float a) => Mathf.Abs(Kural.Sar(Mathf.Atan2(e.x - P.x, e.z - P.z) - P.rot)) < a;
        public void Yetenek(int i)
        {
            if (P == null || P.olu || evre != Evre.Oyun || panel || konusan != null || P.atil > 0 || Bekleme(i) > 0) { if (P != null && !P.olu && evre == Evre.Oyun && !panel && Bekleme(i) < .8f) { P.sira = i; P.sirT = .9f; } return; } if (P.Bicakli) { ui.Bildir("", Dil.Al("needWeapon")); return; } if (i == 3) { Uzman(); return; } if (i > 3) { EkYetenek(i); return; } var m = Nisan(14); float g = Guc() * P.d.skill * Kusam.KadGuc(P, i - 1); string c = P.cls.ad + i; if (c is "alp1" or "ocakli1" && m != null && U(m, P) - m.r > 4.2f) { P.kilit = m; P.savas = true; P.bekleyen = i; return; } if (m == null && c is "kam1" or "avci1" or "avci2") { if (m == null) { ui.Bildir(Dil.Al("noTarget"), ""); return; } } if (m != null) Bak(m); { float kc = Kusam.KadSure(P, i - 1) * P.d.cool; if (i == 1) P.cd1 = P.cls.s1 * kc; else P.cd2 = P.cls.s2 * kc; }
            switch (c)
            {
                case "alp1": Hareket("kalkan", .5f, .35f, () => { ui.Ses("yer"); sars = .3f; fx.Halka(P.x + Mathf.Sin(P.rot) * 2, P.z + Mathf.Cos(P.rot) * 2, 3.4f, "#ffe9c0"); foreach (var e in Hedefler(7).ToList()) if (e.tur.spd > 0 && Bizden(e.hedef)) { e.hedef = P; e.kovT = 0; } foreach (var e in Hedefler(4.4f).Where(e => Onde(e, 1.3f)).ToList()) Vur(e, g * 1.7f, P, 13, 1.8f); }); break;
                case "alp2": Hareket("firtina", 1.35f, 0, () => { for (int n = 0; n < 5; n++) Sonra(n * .25f, () => { ui.Ses("savur"); fx.Ekle("tur", "#fff0d0", .26f, (t, k) => t.localScale = Vector3.one * (.7f + k * .5f), k => .4f * (1 - k)).localPosition = Zemin.Yer(P.x, P.y + 1, P.z); foreach (var e in Hedefler(3.4f).ToList()) Vur(e, g * .85f, P, 2); }); }); break;
                case "kam1": Hareket("vur", .5f, .3f, () => { ui.Ses("davul"); var l = Hedefler(14).OrderBy(e => U(e, P)).ToList(); for (int n = 0; n < 6; n++) { int k = n; Sonra(n * .09f, () => { var e = l.Where(q => !q.olu).ToList(); if (e.Count > 0) At(P, e[k % e.Count], g * .85f, false); }); } }); break;
                case "kam2": Hareket("vur", .6f, .2f, () => { for (int n = 0; n < 3; n++) Sonra(n * .25f, () => { ui.Ses("davul"); fx.Halka(P.x, P.z, 9, "#6ff5e2", .7f); foreach (var e in Hedefler(8).ToList()) Vur(e, g * .4f, P, 0, .7f); }); Iyiles(P.max * .5f); TakimIyi(.5f); }); break;
                case "avci1": Hareket("vur", .4f, .25f, () => { ui.Ses("ok"); At(P, m, g * 2.6f, false, 30, 1.4f); m.mark = 6; }); break;
                case "avci2": Hareket("vur", .6f, .3f, () => { float x = m.x, z = m.z; fx.Halka(x, z, 4.2f, "#ffd76a", .6f); for (int n = 0; n < 22; n++) { int k = n; Sonra(.35f + n * .05f, () => { float a = R(0, 6.28f), d = Mathf.Sqrt(R(0, 1)) * 4.2f, ax = x + Mathf.Cos(a) * d, az = z + Mathf.Sin(a) * d, ay = Zemin.Yuk(ax, az); fx.Ekle("ok", "#f0dfb8", .22f, (t, q) => { t.localPosition = Zemin.Yer(ax, ay + 9 * (1 - q), az); t.localRotation = Quaternion.Euler(90, 0, 0); }, _ => 1, () => fx.Sac(ax, ay + .2f, az, 2, "#ffe9c0", 2, 2, .3f)); if (k % 4 == 0) { ui.Ses("ok"); foreach (var e in Hedefler(4.6f, x, z).ToList()) Vur(e, g * .62f, P); } }); } }); break;
                case "ocakli1": Hareket("slam", .75f, .5f, () => { ui.Ses("yer"); sars = .5f; durak = .035f; float x = P.x + Mathf.Sin(P.rot) * 1.8f, z = P.z + Mathf.Cos(P.rot) * 1.8f; fx.Halka(x, z, 5.4f, "#ff9a3a", .55f); fx.Sac(x, Zemin.Yuk(x, z) + .3f, z, 30, "#ff8a26", 7, 6, .7f); foreach (var e in Hedefler(5, x, z).ToList()) Vur(e, g * 2.1f, P, 9, 1.2f); }); break;
                case "ocakli2": Hareket("vur", .6f, .4f, () => { ui.Ses("ors"); P.guc = 8; fx.Halka(P.x, P.z, 8, "#ff8a26", .7f); fx.Sac(P.x, P.y + 1, P.z, 30, "#ff8a26", 3, 6, 1); Iyiles(P.max * .2f); ui.Bildir(Dil.Al("tempered"), Dil.Al("temperedSub")); }); break;
            }
        }
        void Sefles(Mob e) { e.sefi = true; e.boy = 1.5f; e.lv++; e.max = e.hp = e.max * 4.5f; e.dmg *= 1.35f; e.r *= 1.35f; e.ad = Dil.Al("chief." + e.tur.ad); if (U(e, P) < 45) ui.Haber(Dil.Al("chiefUp", "n", e.ad), "#ffd76a"); }
        void Iyiles(float v) { P.hp = Mathf.Min(P.max, P.hp + v); ui.Sayi(P.x, P.y + 2.4f, P.z, "+" + Mathf.Round(v), "#8df0a8", 20); fx.Sac(P.x, P.y + 1, P.z, 14, "#8df0a8", 1.5f, 4, .8f); }
        public void Atil() { if (P == null || P.cdD > 0 || panel || P.olu || evre != Evre.Oyun) return; P.cdD = 2.2f * P.d.dash; P.inv = .42f; P.kacT = .45f; P.kacX = P.x; P.kacZ = P.z; P.atil = .24f; var d = Yon(); if (d.sqrMagnitude < .01f) d = new(Mathf.Sin(P.rot), Mathf.Cos(P.rot)); d.Normalize(); P.dx = d.x; P.dz = d.y; P.rot = Mathf.Atan2(d.x, d.y); P.vur = null; ui.Ses("savur"); fx.Sac(P.x, P.y + .4f, P.z, 8, "#ffe9c0", 2, 1, .4f); }
        public void Ic() { if (P == null || P.cdP > 0 || P.olu || P.hp >= P.max || P.pot < 1) return; P.pot--; P.cdP = 12; Iyiles(P.max * .35f); }
        public void Vur(Mob e, float d, Canli kim, float geri = 0, float sersem = 0)
        {
            if (e.olu || e.tur.dev && !Bizden(e.hedef) && !(P.kilit == e && Bizden(kim)) && !(kim is Bot { devT: not null } rb && rb.devT == e)) return; bool ben = kim == P, kr = ben && UnityEngine.Random.value * 100 < P.d.crit + (P.kesT > 0 ? P.gucO * 100 : 0); if (e.mark > 0) d *= 1.4f; if (ben) d *= RolGuc(e); float yn = Bizden(kim) ? Yonu(e, kim) : 1; if (Bizden(kim)) d *= Ustun(e) * Isleme(e) * yn; if (kr) d *= P.d.critX; else if (P.kesT > 0 && !ben && kim is Bot { takim: true } && UnityEngine.Random.value < P.gucO) d *= 1.6f; bool kab = false; if (e.tur.dev) { e.vuran[kim] = gecen; if (kab = KabukKapali(e)) { d *= .05f; if (ben && gecen - e.kabukT > 2.5f) { e.kabukT = gecen; ui.Sayi(e.x, e.y + e.tur.h + .8f, e.z, Dil.Al("shellShut", "n", DevVuran(e), "k", DevKisi), "#9fc4ff", 18); } } } d = Mathf.Max(1, Mathf.Round(d * R(.9f, 1.1f))); e.hasar[kim] = e.hasar.GetValueOrDefault(kim) + Mathf.Min(d, e.hp); e.hp -= d; e.hitT = .12f; e.by.Add(kim); if (ben && P.d.leech > 0 && !P.olu) P.hp = Mathf.Min(P.max, P.hp + d * P.d.leech / 100); bool tas = e.tur.tas;
            if (ben) { ui.Sayi(e.x, e.y + e.tur.h, e.z, d.ToString("0"), kr ? "#ffd23f" : yn > 1 ? "#ffab4a" : "#fff4e0", (kr ? 27 : 19) + (yn > 1 ? 4 : 0)); if (yn > 1 && gecen - arkaT > 2.4f) { arkaT = gecen; ui.Sayi(e.x, e.y + e.tur.h * .6f + .9f, e.z, Dil.Al("backHit"), "#ffab4a", 20); } ui.Ses(kr ? "kritik" : tas ? "tas" : El.ad == "avci" ? "okvur" : "vur"); if (kr) { sars = .18f; durak = .025f; ui.Titre(18); } fx.Sac(e.x, e.y + 1, e.z, kr ? 12 : 6, tas ? "#ff9a3a" : "#ffe9c0", 4, 3, .35f); }
            if (ben) { e.kovT = 0; e.vazT = 0; } { Kizdir(e, kim); } if (geri > 0 && e.tur.spd > 0 && !e.tur.dev) { float a = Mathf.Atan2(e.x - kim.x, e.z - kim.z); e.kx = Mathf.Sin(a) * geri; e.kz = Mathf.Cos(a) * geri; }
            if (e.tur.ad == "vein" && e.hp > 0 && e.by.Contains(P)) while (e.dalga < 3 && e.hp / e.max < new[] { .78f, .52f, .26f }[e.dalga]) { e.dalga++; fx.Halka(e.x, e.z, 6, "#ff8a26", .7f); ui.Ses("yer"); sars = Mathf.Max(sars, .22f); float a0 = R(0, 6.28f); for (int i = 0; i < 3; i++) { float a = a0 + i * 2.094f; var y = Dogur(Zemin.No > 0 ? "buz" : "yonga", e.x + Mathf.Sin(a) * 3.2f, e.z + Mathf.Cos(a) * 3.2f, Mathf.Clamp(P.lvl - 1, 1, Zemin.No > 0 ? 13 : 5), null); y.sahip = e; y.hedef = P; y.cd = R(.8f, 1.6f); } }
            if (e.tur.dev && e.hp > 0 && Bizden(e.hedef)) DevCagir(e); if (sersem > 0) e.stun = Mathf.Max(e.stun, e.tur.dev ? Mathf.Min(.25f, sersem) : sersem); if (e.hp <= 0) Oldur(e, kim);
        }
        public string SonOlduren;
        void Oldur(Mob e, Canli kim)
        {
            if (ruya) { RuyaDevrildi(e); return; }
            e.olu = true; e.cik = 0; e.zip = 0; if (e.by.Any(q => q is Bot { takim: true }) && U(e, P) < Yan) e.by.Add(P); bool ben = e.by.Contains(P); fx.Sac(e.x, e.y + .8f, e.z, 18, e.tur.ad is "wolf" or "boz" ? "#e8d2b0" : Zemin.No > 0 && e.tur.ad != "vein" ? "#d8ecff" : "#ff9a3a", 4, 5, .7f); if (e.tur.ad == "buz" && U(e, P) < 14) Patla(e.x, e.z, 2.7f, 1.05f, e.dmg * 1.1f, e.ad, true); if (P.kilit == e) Siradaki(e);
            float pay = Pay(e); if (pay < .02f) ben = false; if (ben) { if (pay < .98f) ui.Sayi(e.x, e.y + e.tur.h + .5f, e.z, Dil.Al("shareGot", "p", Mathf.RoundToInt(pay * 100)), "#ffd76a", 16); bool dus = UnityEngine.Random.value < pay; int a = Mathf.RoundToInt(pay * UnityEngine.Random.Range(e.tur.akce.x, e.tur.akce.y + 1) * P.d.silver * Kese.Kat * (e.sefi ? 4 : 1)), k = e.tur.dev ? 30 : e.tur.ad == "vein" ? 4 : e.tur.bas ? 10 : UnityEngine.Random.value < e.tur.koz ? 1 : 0, xp = Mathf.RoundToInt(e.tur.xp * (1 + (e.lv - 1) * .16f) * Kural.DenPay(P.lvl, e.lv + (e.tur.bas || e.tur.ad == "vein" ? 99 : 0)) * P.d.xp * Kese.Kat * TakimDeneyim * pay * (e.sefi ? 5 : 1)); xpT += xp; Kazan(xp, 0, 0); Ganimet(e, a, dus ? k : 0); sonOlen = e; if (dus) EsyaDus(e); if (pay >= .1f) { Ilerlet(e.tur.ad); if (e.sefi) Ilerlet("sef"); } if (UnityEngine.Random.value < (e.tur.ad == "vein" ? .6f : .08f)) P.pot = Mathf.Min(99, P.pot + 1); }
            if (kim is Bot b) { b.oldurme++; if (++b.xp > 3 + b.lv) { b.xp = 0; b.lv++; } }
            if (e.tur.ad == "vein") { uyku = Mathf.Min(100, uyku + 1.6f); fx.Halka(e.x, e.z, 7, "#ff8a26", .8f); ui.Ses("yer"); if (ben) sars = Mathf.Max(sars, .3f); foreach (var y in dusman.Where(o => o.sahip == e && !o.olu).ToList()) { if (ben) y.by.Add(P); Oldur(y, kim); } Sonra(26, () => Dogur("vein", e.x, e.z, 1, null)); }
            else if (e.tur.dev) { foreach (var y in dusman.Where(q => q.sahip == e && !q.olu).ToList()) { y.by.Clear(); Oldur(y, kim); } if (ben) { ui.Ses("seviye"); ui.Titre(200); sars = 1; ui.Bildir(Dil.Al("giantDown", "n", e.ad), Dil.Al("giantSub")); if (pay >= .1f && UnityEngine.Random.value < .25f) { Kese.TilsimVer(1); ui.Haber(Dil.Al("charmFound"), "#8ff0dc"); } } else ui.Haber(Dil.Al("rivalDone", "n", e.ad), "#9fc4ff"); int dn = e.devNo; Sonra(DevDon, () => DevDogur(dn, true)); }
            else if (e.tur.bas) { ui.Ses("seviye"); ui.Titre(120); ui.Bildir(Dil.Al(e.tur.ad == "konco" ? "koncoDown" : "bogaDown", "n", P.ad), ""); basT = BasGorev ? 45 : Kural.D.basDon; }
            else if (e.alan != null) Sonra(R(3, 6), () => { var q = Bos(e.alan); var y = Dogur(e.tur.ad, q.x, q.y, e.alan.lv, e.alan); if (++e.alan.olen % 14 == 0) Sefles(y); else SefSina(); });
        }
        // akçe ve köz saçılır, sonra kahramana uçar
        void Ganimet(Mob e, int akce, int koz)
        {
            int n = e.tur.ad == "vein" || e.tur.bas ? 6 : akce > 24 ? 3 : 2; for (int i = 0; i < n + koz; i++) { bool k = i >= n; int v = k ? 1 : Mathf.Max(1, akce / n); float a = R(0, 6.28f), d = R(.9f, 2.4f) + e.r * .5f, x = e.x + Mathf.Sin(a) * d, z = e.z + Mathf.Cos(a) * d, y0 = e.y + 1, y1 = Zemin.Yuk(x, z) + .2f, x0 = e.x, z0 = e.z, s = R(1.1f, 1.7f); fx.Ekle("kure", k ? "#ff8a26" : "#ffcf4a", s, (t, q) => { float w = q * s, f = Mathf.Clamp01(w / .5f), u = Mathf.Clamp01((w - s + .32f) / .32f); var p = new Vector3(Mathf.Lerp(x0, x, f), Mathf.Lerp(y0, y1, f * f) + Mathf.Sin(f * Mathf.PI) * 1.1f, Mathf.Lerp(z0, z, f)); if (P != null) p = Vector3.Lerp(p, new(P.x, P.y + 1, P.z), u * u); t.localPosition = Zemin.Yer(p.x, p.y, p.z); t.localScale = Vector3.one * (k ? .75f : .6f); }, _ => .9f, () => { if (P == null) return; if (k) P.koz += v; else P.akce += v; ui.Ses("akce"); }); }
        }
        int xpT; float xpS; void XpYaz(float dt) { if (xpT > 0 && (xpS -= dt) < 0) { ui.Sayi(P.x, P.y + 2.9f, P.z, Dil.Al("gotXp", "x", xpT), "#8df07a", 15); xpT = 0; xpS = .7f; } }
        void Ilerlet(string t) { var g = Simdiki; if (g == null || g.diyar != Zemin.No || !g.tur.Contains(t)) { ui.Gorevi(); return; } if (++adet >= g.n) GorevBitti(); ui.Gorevi(); }
        void GorevBitti() { if (gorev == 2) IlkNadir(); { int o = Mathf.Min(gorev + 1, 12); gorev++; adet = 0; BasSira(); Kazan(20 + o * 14 + P.lvl * 6, 30 + o * 15, o == 1 ? 1 : 3); ui.Bildir(Dil.Al("questDone"), Dil.Al("next", "q", Dil.Al(Simdiki.yazi))); ui.Ses("seviye"); git = false; } DemirciSina(); SefSina(); if (Simdiki.gec && Zemin.No == 1) GorevBitti(); ui.Gorevi(); }
        void DemirciSina() { var g = Simdiki; if (g != null && g.demirci) { adet = Mathf.Min(P.arti, g.n); if (P.arti >= g.n) GorevBitti(); } }
        void Yaralan(float d, string neden, Mob kim = null)
        {
            if (P.olu) return; if (P.inv > 0) { if (P.kacT > 0) TamZamaninda(); return; } if (kim != null && (!Gecerli(P.kilit, 14) || P.kilit.tur.ad == "vein" && !P.savas) && !(kim.tur.dev && kim.hedef != P)) P.kilit = kim; d = d * R(.9f, 1.1f) * 100 / (100 + P.d.def * 1.15f) * P.cls.zarar / (kim != null ? Mathf.Sqrt(Ustun(kim)) : 1) * (P.duvar > 0 ? .4f : 1) * (P.korT > 0 ? 1 - P.gucO : 1); if (P.kalkan > 0) { float s0 = Mathf.Min(P.kalkan, d); P.kalkan -= s0; d -= s0; } d = Mathf.Round(d); if (P.duvar > 0 && kim != null) Vur(kim, Guc() * .5f, P); if (d <= 0) { ui.Sayi(P.x, P.y + 2.3f, P.z, Dil.Al("blocked"), "#8fd8ff", 16); return; } P.sakin = 0; P.hp -= d; ui.Kan(); ui.Titre(35); ui.Ses("yara"); sars = Mathf.Max(sars, .16f); ui.Sayi(P.x, P.y + 2.3f, P.z, "-" + d, "#ff6a5a", 20); if (P.hp <= 0) { SonOlduren = kim?.ad; if (P.kilit?.tur.dev == true) P.kilit = null; P.hp = 0; P.olu = true; P.dusT = 4; P.vur = null; git = farm = P.savas = false; ui.Oldu(true); }
        }
        public void SonrakiKare(float dt) { Ilerle(dt); Ciz(dt); }
    }
}
