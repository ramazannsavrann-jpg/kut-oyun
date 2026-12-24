using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Av: hedef seçme, düşmanların özel saldırıları, eşya düşmesi, üçüncü yetenek
    public partial class Oyun
    {
        public Texture2D tas, ahsap, kumas; public AnimationClip[] klipler; public AnimationClip kurtKlip; public Material karMat; Transform kar;
        [NonSerialized] public bool panel; [NonSerialized] public int orsYer; float ozelT;
        public class Yerdeki { public float x, y, z, t; public string ad; public Color c; } public readonly List<Yerdeki> yerde = new();
        class Yoldas { public Model m; public float x, y, z, rot, t, cd, guc; public Mob e = new(); } readonly List<Yoldas> yoldas = new();

        // telefon yetişemezse görüntü basamak basamak hafifler
        int hafifK; public void Hafifle() { if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is not UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset a || hafifK > 3) return; switch (hafifK++) { case 0: a.renderScale = .75f; break; case 1: a.shadowDistance = 18; break; case 2: ot.gameObject.SetActive(false); break; case 3: a.renderScale = .6f; break; } }

        // ---- hedef ----
        bool Gecerli(Mob m, float r) => m != null && !m.olu && U(m, P) - m.r < r && !(m.tur.ad == "konco" && !m.soruldu);
        public void Sec(Mob m) { if (m.tur.dev && m.lv > P.lvl + 3 && P.kilit != m) ui.Bildir(Dil.Al("giantHigh", "l", m.lv), Dil.Al("giantHighSub")); P.kilit = m; P.savas = true; P.bekleyen = 0; git = false; ui.Ses("tik"); ui.Gorevi(); }
        /// Yakında size saldıran en yakın yaratık
        Mob Saldiran(float r) => dusman.Where(q => q.hedef == P && q.tur.ad != "vein" && Gecerli(q, r)).OrderBy(q => U(q, P) - q.r).FirstOrDefault();
        /// Kırmızı tuş: seçili hedefe vurur. Hedef uzakta ya da taşsa ve dibinizde saldıran varsa ona döner. Taş yalnız dokununca, görev isteyince ya da başka yaratık yokken seçilir.
        public void VurBas()
        {
            if (P == null || P.olu || evre != Evre.Oyun || konusan != null || panel) return; bool tas = P.kilit != null && P.kilit.tur.ad == "vein"; Mob m = Gecerli(P.kilit, 22) ? P.kilit : null, s = Saldiran(5); if (m != null && s != null && s != m && (tas || U(m, P) - m.r > 6)) m = s; if (m != null && tas && m == P.kilit && !P.savas && !Simdiki.tur.Contains("vein")) m = null;
            if (m == null) { bool ist = Simdiki.tur.Contains("vein"); m = s ?? dusman.Where(q => Gecerli(q, 15) && !q.tur.dev && (ist || q.tur.ad != "vein")).OrderBy(q => U(q, P) - q.r - (Simdiki.tur.Contains(q.tur.ad) ? 6 : 0) + Mathf.Max(0, q.lv - P.lvl - 2) * 2.5f).FirstOrDefault() ?? dusman.Where(q => Gecerli(q, 7) && !q.tur.dev).OrderBy(q => U(q, P)).FirstOrDefault(); }
            if (m == null) { if (dusman.Any(q => q.tur.dev && Gecerli(q, 9))) ui.Bildir("", Dil.Al("giantTap")); Bosa(); return; } if (P.kilit != m || !P.savas) Sec(m);
        }
        void Bosa() { if (P.cdA > 0) return; P.cdA = El.hiz; Hareket("vur", El.hiz * .95f, .38f, () => ui.Ses("savur")); }
        /// Ekrana dokununca: parmağın altındaki düşmanı seçer. v: 0..1 ekran yeri
        public bool Dokun(Vector2 v)
        {
            if (P == null || P.olu || evre != Evre.Oyun || konusan != null || panel || ors) return false; Mob en = null; float ed = .075f; foreach (var m in dusman) { if (!Gecerli(m, 30)) continue; for (float h = .2f; h <= 1; h += .4f) { var q = kamera.WorldToViewportPoint(Zemin.Yer(m.x, m.y + m.tur.h * m.boy * h, m.z)); if (q.z < 0) continue; float d = new Vector2(q.x - v.x, (q.y - v.y) / kamera.aspect).magnitude - m.r * m.boy * .02f + (m.tur.ad == "vein" ? .035f : 0); if (d < ed) { ed = d; en = m; } } }
            if (en == null) return false; Sec(en); return true;
        }
        void Savas(float dt)
        {
            var m = P.kilit; if (!Gecerli(m, 24)) { P.savas = false; P.bekleyen = 0; return; } var C = El; float d = U(m, P) - m.r, men = P.bekleyen > 0 ? Mathf.Min(C.menzil, 3.6f) : C.menzil; bool vuruyor = P.vur != null && P.vur.t < P.vur.sure * .8f; if (d > men - .15f) { if (!vuruyor) Yuru(dt, m.x, m.z, .1f); return; }
            if (P.bekleyen > 0) { int i = P.bekleyen; P.bekleyen = 0; Yetenek(i); return; } if (vuruyor || P.cdA > 0) { if (!vuruyor) Bak(m); return; } Bak(m); float vs = C.hiz * P.d.rate / (P.hizT > 0 ? 1 + P.gucO : 1); P.cdA = vs; P.kombo = (P.kombo + 1) % 3; bool agir = P.kombo == 0; float kat = (agir ? 1.45f : 1) * (C.yakin > 0 ? 1.25f : 1);
            Hareket("vur", vs * .98f, .4f, () =>
            {
                if (m.olu) return; if (C.yakin > 0) { float r0 = P.rot, y = P.yan ? 1 : -1; fx.Ekle("yay", P.guc > 0 ? "#ff9a3a" : "#fff0d0", .16f, (t, k) => t.localRotation = Quaternion.Euler(0, -(r0 + y * (k - .5f) * 1.3f) * Mathf.Rad2Deg, 0), k => .16f * (1 - k)).localPosition = Zemin.Yer(P.x, P.y + 1.05f, P.z); if (U(m, P) - m.r < C.menzil + 1.2f) Vur(m, Guc() * kat, P, agir ? 5 : 1.2f); else ui.Ses("savur"); }
                else { At(P, m, Guc() * kat, C.ad == "avci"); ui.Ses(C.ad == "avci" ? "ok" : "davul"); }
            });
        }

        // ---- düşmanların özel saldırısı: önce yerde kırmızı iz, sonra atılma ----
        bool Ozel(Mob e, float dt)
        {
            string k = e.tur.oz; if (k == null) return false; if (k == "ata") return Ata(e, dt); bool kurt = k == "atla", tos = k == "tos"; e.cd2 -= dt; if (tos && !e.ofke && e.hp < e.max * .5f) { e.ofke = true; e.cd2 = .5f; ui.Bildir(Dil.Al("rage", "n", e.ad), Dil.Al("rageSub")); ui.Ses("yer"); sars = .5f; fx.Halka(e.x, e.z, 7, "#ff3a1a", .8f); } if (e.dal > 0)
            {
                e.dal -= dt; e.mv = 1; if (tos && Zemin.Engel.Any(q => q.z > 1 && Mathf.Sqrt((q.x - e.x - e.dx * .05f) * (q.x - e.x - e.dx * .05f) + (q.y - e.z - e.dz * .05f) * (q.y - e.z - e.dz * .05f)) < q.z + .5f)) { e.dal = 0; ui.Ses("yer"); sars = .6f; fx.Sac(e.x, e.y + 1.2f, e.z, 40, "#cfe0f0", 6, 6, .9f); ui.Sayi(e.x, e.y + 3.6f, e.z, Dil.Al("crash"), "#ffd23f", 25); Vur(e, e.max * .05f, P); e.stun = Mathf.Max(e.stun, 3.4f); e.mark = 3.4f; return true; }
                Adim(e, e.dx * dt, e.dz * dt, Zemin.Buyuk, true); float q0 = 1 - e.dal / e.dalT; e.zip = kurt ? Mathf.Sin(Mathf.Clamp01(q0) * Mathf.PI) * 1.15f : 0; if (!e.vurdu && U(e, P) < e.r * e.boy + (kurt ? .85f : .7f) && (!kurt || q0 > .62f)) { e.vurdu = true; Yaralan(e.dmg * (tos ? 1.9f : 1.5f), e.ad, e); } else if (!e.vurdu && (!kurt || q0 > .62f) && Kacti(e.x, e.z, e.r * e.boy + .9f)) { e.vurdu = true; TamZamaninda(); } if (!kurt && UnityEngine.Random.value < .6f) fx.Sac(e.x, e.y + .2f, e.z, 1, Zemin.No > 0 ? "#e8f2ff" : "#ff9a3a", 2, 2, .4f); if (e.dal <= 0) { e.zip = 0; e.cd = R(1, 1.6f); if (kurt) fx.Sac(e.x, e.y + .1f, e.z, 5, Zemin.No > 0 ? "#f0f6ff" : "#cbb894", 2, 1.4f, .35f); } return true;
            }
            if (e.ozel) { e.wind -= dt; if (e.wind <= 0) { e.ozel = false; e.wind = 0; e.vurdu = false; if (k is "ayaz" or "ez") { e.act = .3f; e.cd = R(.9f, 1.4f); } else e.dalT = e.dal = kurt ? .38f : tos ? .95f : .8f; } return true; }
            if (e.hedef != P && !tos || e.hedef == null || P.olu || e.cd2 > 0 || e.kovT > 1.4f && !tos || ozelT > 0 || e.wind > 0 || panel) return false; float d = U(e, P); if (d < (k == "ez" ? 0 : k == "ayaz" ? 1.2f : 1) || d > (kurt ? 6 : k == "ez" ? 3.6f : k == "ayaz" ? 9 : tos ? 13 : 8)) return false;
            ozelT = 1.1f; e.cd2 = tos ? e.ofke ? R(3, 4.5f) : R(5, 7) : R(5, 10); e.ozel = true; e.wind = e.windT = kurt ? .6f : k == "ayaz" ? .7f : k == "ez" ? 1 : tos ? e.ofke ? .8f : 1.05f : .85f; float a = Mathf.Atan2(P.x - e.x, P.z - e.z); e.rot = a;
            if (kurt) { e.dx = (P.x - e.x) / .38f; e.dz = (P.z - e.z) / .38f; Uyari(P.x, P.z, 1.35f * e.boy, .98f); } else if (k == "ayaz") { Patla(P.x, P.z, 2, 1.05f, e.dmg * 1.3f, e.ad, true, e); fx.Isik(e.x, e.z, "#8fd8ff"); } else if (k == "ez") Patla(e.x + Mathf.Sin(a) * 1.7f, e.z + Mathf.Cos(a) * 1.7f, 3, 1, e.dmg * 1.6f, e.ad, false, e);
            else { float v = tos ? 17 : 11.5f; e.dx = Mathf.Sin(a) * v; e.dz = Mathf.Cos(a) * v; Serit(e.x, e.z, a, tos ? 16.5f : 9.5f, (tos ? 2.7f : 1.7f) * e.boy, e.windT + (tos ? .7f : .65f)); } return true;
        }
        // takım devi: çevresini yakan büyük daire; kabuğu kapalıyken canı geri dolar
        bool Ata(Mob e, float dt)
        {
            e.cd2 -= dt; if (e.hp < e.max && KabukKapali(e)) e.hp = Mathf.Min(e.max, e.hp + e.max * .007f * dt); if (e.ozel) { e.wind -= dt; if (e.wind <= 0) { e.ozel = false; e.wind = 0; e.act = .3f; e.cd = 1.4f; } return true; }
            if (!Bizden(e.hedef) || e.cd2 > 0 || e.wind > 0 || U(e, e.hedef) > 6) return false; bool of = e.hp < e.max * .4f; e.cd2 = of ? R(6, 7.5f) : R(8, 10.5f); e.ozel = true; e.wind = e.windT = of ? 1.35f : 1.7f; Patla(e.x, e.z, DevDaire, e.windT, e.dmg * 1.5f, e.ad, Zemin.No > 0, e); fx.Isik(e.x, e.z, Zemin.No > 0 ? "#8fd8ff" : "#ff8a26"); ui.Ses("yer"); return true;
        }
        /// Yerde kırmızı daire dolunca patlar; içinde kalan yaralanır, ayazsa yavaşlar
        void Patla(float x, float z, float r, float s, float d, string neden, bool ayaz, Mob kim = null)
        {
            Uyari(x, z, r, s); Sonra(s, () => { if (P == null || kim != null && (kim.olu || kim.stun > 0)) return; float y = Zemin.Yuk(x, z); fx.Halka(x, z, r * 1.2f, ayaz ? "#9fe0ff" : "#e8f2ff", .5f); fx.Sac(x, y + .2f, z, 22, ayaz ? "#bfeaff" : "#e8eef6", 4, 6, .6f); ui.Ses(ayaz ? "tas" : "yer"); float u = Mathf.Sqrt((P.x - x) * (P.x - x) + (P.z - z) * (P.z - z)); if (u < r) { bool iyi = P.inv > 0; Yaralan(d, neden, kim); if (ayaz && !iyi && !P.olu) { P.yavas = 2.2f; ui.Sayi(P.x, P.y + 2.7f, P.z, Dil.Al("frozen"), "#9fe0ff", 17); } } else if (Kacti(x, z, r)) TamZamaninda(); });
        }
        // az önce atıldıysa ve atıldığı yer tehlikenin içindeyse
        bool Kacti(float x, float z, float r) => P.kacT > 0 && !P.olu && Mathf.Sqrt((P.kacX - x) * (P.kacX - x) + (P.kacZ - z) * (P.kacZ - z)) < r;
        float agir; float Hiz => 6.4f * P.d.speed * (P.yavas > 0 ? .55f : 1) * (P.hizT > 0 ? 1 + P.gucO * .7f : 1) * (P.sakin > 6 ? 1.14f : 1);
        /// Kırmızı uyarıdan son anda kaçınca: kısa ağır çekim, üç saniye güç, yetenekler erken dolar
        void TamZamaninda() { P.kacT = -1; agir = .35f; P.guc = Mathf.Max(P.guc, 3.5f); P.cd1 -= 2; P.cd2 -= 2; P.cd3 -= 2; for (int i = 0; i < 3; i++) P.cdE[i] -= 2; P.cdD = Mathf.Min(P.cdD, .5f); ui.Sayi(P.x, P.y + 2.9f, P.z, Dil.Al("justInTime"), "#6ff5e2", 24); ui.Ses("kritik"); ui.Titre(25); fx.Halka(P.x, P.z, 3.5f, "#6ff5e2", .5f); }
        /// Hedef ölünce: size saldıran biri varsa işaretlenir; saldırıya yalnız oyuncu isterse ya da menüden açıldıysa geçilir
        void Siradaki(Mob olen) { var m = dusman.Where(q => q != olen && Gecerli(q, 9) && q.hedef == P && q.tur.ad != "vein").OrderBy(q => U(q, P)).FirstOrDefault(); if (m == null && otoSira) m = dusman.Where(q => q != olen && Gecerli(q, 9) && q.tur == olen.tur).OrderBy(q => U(q, P)).FirstOrDefault(); P.savas = otoSira && m != null && P.savas; P.kilit = m; }
        [NonSerialized] public bool otoSira;
        /// Hedef değiştirme tuşu: çevredekileri yakından uzağa dolaşır
        public void HedefDegis() { if (P == null || P.olu || evre != Evre.Oyun || konusan != null || panel) return; var l = dusman.Where(q => Gecerli(q, 13)).OrderBy(q => U(q, P) + (q.tur.ad == "vein" ? 50 : q.hedef == P ? -20 : 0)).ToList(); if (l.Count == 0) { ui.Bildir(Dil.Al("noTarget"), ""); return; } int i = l.IndexOf(P.kilit); Sec(l[(i + 1) % l.Count]); }

        // ---- diyarlar ----
        public readonly List<Bot> satici = new(); public bool KapiAcik => P != null && (gorev >= 9 || Zemin.No > 0); public bool KapiYakin => Yakinda(Kural.D.kapi, 3); public bool GecebilirMi => KapiAcik && evre == Evre.Oyun && !P.olu && !ors && konusan == null && P.sakin > 3;
        public Texture2D HaritaResmi => Zemin.No > 0 ? harita2 : harita;
        public Vector3? GorevYer() { var g = Simdiki; if (g == null) return null; if (g.diyar != Zemin.No) return new Vector3(Kural.D.kapi.x, 0, Kural.D.kapi.y); return g.yer(); }
        void DiyarKur(int no)
        {
            Zemin.Yukle(no); for (int i = 0; i < diyarKok.Length; i++) diyarKok[i].SetActive(i == no); dunya.diyar = no; dunya.Uygula(); Shader.SetGlobalTexture("_KutCayir", HaritaResmi); Shader.SetGlobalTexture("_KutYer", Zemin.YerDokusu()); if (ot) ot.gameObject.SetActive(hafifK < 3); if (kar) kar.gameObject.SetActive(no > 0); gk = -1; yol.Clear(); izT = -9;
            if (no > 0) foreach (var (c, ad, v, bk) in new[] { ("kam", "place.healer", Kural.D.sifaci, 0f), ("ocakli", "place.smith", Kural.D.ors + new Vector2(.9f, .5f), -.8f) }) { var b = new Bot { ad = Dil.Al(ad), cls = Kural.Siniflar[c], rot = Mathf.PI + bk, m = new Model(hafif[c], canlilar) }; fx.Golge(.5f, b.m.kok); Koy(b, v.x, v.y); satici.Add(b); }
        }
        public void Gec(int no)
        {
            if (P == null || no == Zemin.No || !KapiAcik) return; Bosalt(); DiyarKur(no); git = P.savas = false; P.kilit = null; P.vur = null; P.atil = P.yavas = 0; P.sira = 0; kol = Vector2.zero; Koy(P, Kural.D.dogus.x, Kural.D.dogus.y); P.rot = Mathf.PI; P.inv = 2; ka = 0; bak = new(P.x, P.y + .6f, P.z); bakA = 0; Doldur(); TakimKur(); ui.Perde(); ui.Bildir(Dil.Al(Kural.D.ad), Dil.Al(Kural.D.ad + "s")); ui.Ses("seviye"); fx.Isik(P.x, P.z, "#b272f5"); if (Simdiki.gec && no == 1) GorevBitti(); ui.Gorevi(); Kaydet();
        }
        // büyük düşman devrilince kaç saniye sonra döneceği; görev onu istiyorsa en çok 45 saniye beklenir
        float basT; bool BasGorev => P != null && !ruya && Simdiki.diyar == Zemin.No && Simdiki.tur.Contains(Kural.D.bas); public int BasBekle => BasGorev && basT > 0 ? Mathf.CeilToInt(basT) : 0;
        void BasSay(float dt) { if (basT <= 0) return; int o = BasBekle; if (BasGorev) basT = Mathf.Min(basT, 45); if ((basT -= dt) <= 0) { basT = 0; BasDogur(); } if (BasBekle != o) ui.Gorevi(); }
        // sıradaki av yerde olmayan büyük düşmansa sonraki ava geçilir
        void BasSira() { if (Simdiki.av && BasGorev && !dusman.Any(q => q.tur.ad == Kural.D.bas && !q.olu)) gorev++; }
        void BasDogur() => Dogur(Kural.D.bas, Kural.D.basYer.x, Kural.D.basYer.y, Kural.D.basLv, null);
        // sürü başı görevi varken ortada yoksa biri sürü başı olur
        void SefSina() { if (P == null || !Simdiki.tur.Contains("sef") || Simdiki.diyar != Zemin.No || dusman.Any(q => q.sefi && !q.olu)) return; var l = dusman.Where(q => !q.olu && q.alan != null && q.tur.ad == "ak" && q.hedef == null).ToList(); if (l.Count > 0) Sefles(l[UnityEngine.Random.Range(0, l.Count)]); }
        void Uyari(float x, float z, float r, float s) { var (p, q) = Zemin.Yatir(x, z, r, .12f); var a = fx.Uyar("disk", s, (t, k) => t.localScale = Vector3.one * r * Mathf.Min(1, k * 1.7f), .24f); a.localPosition = p; a.localRotation = q; var b = fx.Uyar("halka", s, (t, _) => t.localScale = Vector3.one * r, .85f); b.localPosition = p + Vector3.up * .02f; b.localRotation = q; }
        void Serit(float x, float z, float a, float boy, float en, float s) { var o = fx.Uyar("serit", s, (t, k) => t.localScale = new(en, 1, boy * Mathf.Min(1, .3f + k * 1.6f)), .24f); float y0 = Zemin.Yuk(x, z), tum = 0; for (int i = 1; i < 10; i++) { float u = boy * i / 10, yb = Zemin.Yuk(x + Mathf.Sin(a) * boy, z + Mathf.Cos(a) * boy); tum = Mathf.Max(tum, Zemin.Yuk(x + Mathf.Sin(a) * u, z + Mathf.Cos(a) * u) - Mathf.Lerp(y0, yb, i / 10f)); } o.localPosition = Zemin.Yer(x, y0 + .22f + Mathf.Min(tum, .8f), z); float y2 = Zemin.Yuk(x + Mathf.Sin(a) * boy, z + Mathf.Cos(a) * boy); o.localRotation = Quaternion.Euler(-Mathf.Atan2(y2 - Zemin.Yuk(x, z), boy) * Mathf.Rad2Deg, -a * Mathf.Rad2Deg, 0); }

        // ---- eşya ----
        public string EsyaAdi(Esya e) => (e.r > 0 ? Dil.Al("r." + e.r) + " " : "") + (e.b ? "" : Dil.Al("t." + e.t) + " ") + (e.s > 0 ? Dil.Al("sl." + Kusam.Yer[e.s]) : Dil.Al(e.b ? "w.knife" : "w." + P.cls.ad)) + (e.p > 0 ? " +" + e.p : "");
        static int[] Bolge(string t) => t switch { "wolf" => new[] { 3, 4 }, "boz" => new[] { 1, 5 }, "yonga" => new[] { 2, 7 }, "vein" => new[] { 0, 0, 6 }, "ak" => new[] { 3, 4 }, "obur" => new[] { 6, 7 }, "buz" => new[] { 1, 2 }, "arcura" => new[] { 0, 2, 5 }, _ => null };
        void EsyaDus(Mob e)
        {
            string k = e.tur.ad; int lv = Mathf.Max(e.lv, P.lvl - 2); void D(int l, float s) => Sacil(e, Kusam.Dussun(l, s, Bolge(k))); float sans = k switch { "solucan" or "yavru" => .1f, "wolf" => .16f, "boz" => .18f, "yonga" => .17f, "vein" => .9f, "ak" or "obur" or "buz" => .2f, "arcura" => .4f, _ => 1 }; if (e.tur.dev) { DevDus(e); return; } if (e.sefi) { D(lv + 1, 24); D(lv, 6); return; }
            // sizden 7 seviyeden çok aşağıdakiler iyi eşya düşürmez
            if (P.lvl > e.lv + 7 && k != "vein" && !e.tur.bas) { if (UnityEngine.Random.value < sans * .3f) D(e.lv, -99); return; } if (UnityEngine.Random.value < sans) D(lv, k == "vein" ? 8 : e.tur.bas ? 30 : k == "arcura" ? 6 : 0); if (e.tur.bas) { D(lv + 2, 45); D(lv, 10); } if (k == "vein" && UnityEngine.Random.value < .4f) D(lv, 0);
        }
        // yere düşer, adı üstünde yazar, sonra kahramana uçar
        void Sacil(Mob e, Esya it)
        {
            float a = R(0, 6.28f), d = R(1.1f, 2.3f) + e.r * .5f, x = e.x + Mathf.Sin(a) * d, z = e.z + Mathf.Cos(a) * d, y0 = e.y + 1, y1 = Zemin.Yuk(x, z) + .22f, x0 = e.x, z0 = e.z, s = it.r > 1 ? 3.4f : 2.5f; var ren = Kusam.Renk[it.r]; var g = new Yerdeki { x = x, y = y1, z = z, ad = EsyaAdi(it), c = Kural.Renk(ren) }; yerde.Add(g); if (it.r > 1) { fx.Isik(x, z, ren); ui.Ses("seviye"); }
            fx.Ekle("kutu", ren, s, (t, q) => { float w = q * s, f = Mathf.Clamp01(w / .5f), u = Mathf.Clamp01((w - s + .32f) / .32f); g.t = f < 1 || u > 0 ? 0 : 1; var p = new Vector3(Mathf.Lerp(x0, x, f), Mathf.Lerp(y0, y1, f * f) + Mathf.Sin(f * Mathf.PI) * 1.3f, Mathf.Lerp(z0, z, f)); if (P != null) p = Vector3.Lerp(p, new(P.x, P.y + 1, P.z), u * u); t.localPosition = Zemin.Yer(p.x, p.y, p.z); t.localRotation = Quaternion.Euler(0, w * 90, 0); }, _ => .95f, () => { yerde.Remove(g); if (P != null) Al(it); });
        }
        void Al(Esya it)
        {
            if (P.bag.Count >= Kusam.CantaBoy) { var z = P.bag.Append(it).OrderBy(e => e.r).ThenBy(e => e.p).ThenBy(Kusam.Skor).First(); var b = Kusam.Bozum(z); P.akce += b.akce; P.koz += b.koz; ui.Haber(Dil.Al("bagFull", "n", EsyaAdi(z), "g", b.akce), "#ffb08a"); if (z == it) return; P.bag.Remove(z); }
            it.y = true; P.bag.Add(it); if (P.bag.Count == Kusam.CantaBoy - 4 || P.bag.Count == Kusam.CantaBoy) ui.Haber(Dil.Al(P.bag.Count < Kusam.CantaBoy ? "bagNear" : "bagIsFull"), "#ff9a86"); ui.Haber(Dil.Al("found", "n", EsyaAdi(it)), Kusam.Renk[it.r]); ui.Ses("akce");
        }
        public float SaldiriGucu => Guc(); public int GucSayisi(Oyun.Kahraman P) { var d = Kusam.Hesap(P); float g = (8 + P.lvl * 2.3f + d.atk) * (1 + P.arti * .17f) * (1 + Mathf.Min(10, P.kor) * .08f) * (P.eq[0] is { b: true } ? BicakEl : P.cls).atk * d.dmg * (1 + d.crit / 100 * (d.critX - 1)), hp = (P.cls.hp * (1 + (P.lvl - 1) * .11f) + d.hp) * d.hpP; return Mathf.RoundToInt(g * 7 + hp * .7f + d.def * 6 + (d.skill - 1) * 300); }
        /// Bu eşya giyilse güç ne kadar değişir
        public int GucFarki(Esya it) { int a = GucSayisi(P); var o = P.eq[it.s]; P.eq[it.s] = it; int b = GucSayisi(P); P.eq[it.s] = o; return b - a; }
        public void Yenile(bool dolu = false) { float o = P.max; P.d = Kusam.Hesap(P); P.max = CanOf(); P.hp = dolu ? P.max : Mathf.Clamp(P.hp + Mathf.Max(0, P.max - o), 1, P.max); DemirciSina(); ui.Gorevi(); }
        public void PanelAc(bool v) { if (P == null || evre != Evre.Oyun || P.olu || ors || konusan != null) v = false; panel = v; git = false; P.savas = false; P.vur = null; kol = Vector2.zero; ui.KahramanAc(v); if (!v) Kaydet(); }

        // ---- üçüncü yetenek: seçilen yola göre ----
        void Uzman()
        {
            var q = P.yol; if (string.IsNullOrEmpty(q)) { ui.Bildir(Dil.Al("lock3"), Dil.Al("lock3Sub", "l", Kusam.YolSv)); return; } var m = Nisan(15); float g = Guc() * P.d.skill * Kusam.KadGuc(P, 2); if (m == null && q is not ("guard" or "rune" or "beast")) { ui.Bildir(Dil.Al("noTarget"), ""); return; } if (m != null) Bak(m); P.cd3 = 28 * Kusam.KadSure(P, 2) * P.d.cool; ui.Bildir(Dil.Al("u." + q), ""); sars = .25f;
            switch (q)
            {
                case "guard": Hareket("kalkan", .6f, .3f, () => { ui.Ses("yer"); P.duvar = 7; Iyiles(P.max * .25f); fx.Halka(P.x, P.z, 6, "#ffe9c0", .8f); fx.Isik(P.x, P.z, "#ffe9c0"); TakimIyi(.25f); foreach (var e in Hedefler(7).ToList()) { Vur(e, g * .8f, P, 0, 1); if (e.tur.spd > 0 && (!e.tur.dev || Bizden(e.hedef))) e.hedef = P; } }); break;
                case "blade": P.inv = 1.6f; Hareket("firtina", 1.5f, 0, () => { for (int n = 0; n < 6; n++) Sonra(n * .22f, () => { var l = Hedefler(13).Where(e => Gecerli(e, 13)).ToList(); if (l.Count == 0 || P.olu) return; var e = l[UnityEngine.Random.Range(0, l.Count)]; float a = R(0, 6.28f); fx.Sac(P.x, P.y + 1, P.z, 8, "#fff0d0", 2, 2, .3f); Koy(P, e.x + Mathf.Cos(a) * (e.r + .8f), e.z + Mathf.Sin(a) * (e.r + .8f)); Bak(e); ui.Ses("savur"); fx.Ekle("tur", "#ffd76a", .22f, null, k => .3f * (1 - k)).localPosition = Zemin.Yer(P.x, P.y + 1, P.z); Vur(e, g * 2.1f, P, 0, .5f); }); }); break;
                case "beast": Hareket("vur", .6f, .3f, () => { ui.Ses("davul"); var y = new Yoldas { m = new Model(Al("Kurt"), canlilar), x = P.x + 1, z = P.z + 1, t = 15, guc = g * 1.25f }; y.e.tur = Kural.Turler["wolf"]; y.m.kok.localScale = Vector3.one * 1.6f; yoldas.Add(y); fx.Isik(P.x, P.z, "#6ff5e2"); }); break;
                case "storm": Hareket("vur", .6f, .25f, () => { for (int n = 0; n < 5; n++) Sonra(n * .3f, () => { ui.Ses("yer"); foreach (var e in Hedefler(12).OrderBy(e => U(e, P)).Take(6).ToList()) { fx.Isik(e.x, e.z, "#b9d8ff"); Vur(e, g * 1.15f, P, 0, .3f); } }); }); break;
                case "falcon": Hareket("vur", .5f, .25f, () => { for (int n = 0; n < 14; n++) { int k = n; Sonra(n * .2f, () => { var l = Hedefler(15).ToList(); if (l.Count == 0 || P.olu) return; At(P, l[k % l.Count], g * .75f, false, 26); }); } }); break;
                case "sniper": Hareket("vur", .9f, .6f, () => { ui.Ses("ok"); sars = .5f; if (m.olu) return; m.mark = 4; At(P, m, g * 6.2f, true, 60, 1.5f); fx.Isik(m.x, m.z, "#ffd76a"); }); break;
                case "lava": Hareket("slam", .8f, .5f, () => { ui.Ses("yer"); sars = .7f; float x = P.x + Mathf.Sin(P.rot) * 3, z = P.z + Mathf.Cos(P.rot) * 3; fx.Ekle("disk", "#ff5a14", 6, (t, k) => t.localScale = Vector3.one * 5.5f * Mathf.Min(1, k * 8), k => .4f * (1 - k * k)).localPosition = Zemin.Yer(x, Zemin.Yuk(x, z) + .16f, z); for (int n = 0; n < 12; n++) Sonra(n * .5f, () => { fx.Halka(x, z, 5.5f, "#ff9a3a"); fx.Sac(x + R(-3, 3), Zemin.Yuk(x, z) + .3f, z + R(-3, 3), 8, "#ff8a26", 2, 6, .7f); foreach (var e in Hedefler(5.5f, x, z).ToList()) Vur(e, g * .62f, P); }); }); break;
                case "rune": Hareket("vur", .6f, .4f, () => { ui.Ses("ors"); P.kalkan = P.max * .7f; P.kalkanT = 12; P.guc = 12; fx.Halka(P.x, P.z, 7, "#8fd8ff", .8f); fx.Isik(P.x, P.z, "#8fd8ff"); }); break;
            }
        }
        void YoldasAkli(float dt)
        {
            for (int i = yoldas.Count; i-- > 0;)
            {
                var a = yoldas[i]; a.t -= dt; a.cd -= dt; if (a.t <= 0) { fx.Sac(a.x, a.y + 1, a.z, 20, "#6ff5e2", 3, 4, .7f); a.m.Sil(); yoldas.RemoveAt(i); continue; } var e = dusman.Where(o => Gecerli(o, 16)).OrderBy(o => (o.x - a.x) * (o.x - a.x) + (o.z - a.z) * (o.z - a.z)).FirstOrDefault(); float gx = e?.x ?? P.x + 1.5f, gz = e?.z ?? P.z + 1.5f, d = Mathf.Sqrt((gx - a.x) * (gx - a.x) + (gz - a.z) * (gz - a.z)) - (e?.r ?? .5f), r = Mathf.Atan2(gx - a.x, gz - a.z); a.rot += Kural.Sar(r - a.rot) * Mathf.Min(1, dt * 10); a.e.mv = 0; a.e.act = Mathf.Max(0, a.e.act - dt);
                if (d > 1.1f) { a.e.mv = 1; a.x += Mathf.Sin(r) * 8.5f * dt; a.z += Mathf.Cos(r) * 8.5f * dt; } else if (e != null && a.cd < 0) { a.cd = .75f; a.e.act = .3f; Vur(e, a.guc, P, 1.5f); fx.Sac(e.x, e.y + 1, e.z, 8, "#6ff5e2", 3, 3, .4f); } a.y = Zemin.Yuk(a.x, a.z); a.e.x = a.x; a.e.y = a.y; a.e.z = a.z; a.e.rot = a.rot;
            }
        }
    }
}
