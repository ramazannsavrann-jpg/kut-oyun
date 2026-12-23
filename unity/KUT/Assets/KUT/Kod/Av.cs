using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Av: hedef seçme, düşmanların özel saldırıları, eşya düşmesi, üçüncü yetenek
    public partial class Oyun
    {
        public Texture2D tas, ahsap, kumas; public AnimationClip[] klipler; public AnimationClip kurtKlip;
        [NonSerialized] public bool panel; [NonSerialized] public int orsYer; float ozelT;
        public class Yerdeki { public float x, y, z, t; public string ad; public Color c; } public readonly List<Yerdeki> yerde = new();
        class Yoldas { public Model m; public float x, y, z, rot, t, cd, guc; public Mob e = new(); } readonly List<Yoldas> yoldas = new();

        // telefon yetişemezse görüntü basamak basamak hafifler
        int hafifK; public void Hafifle() { if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is not UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset a || hafifK > 3) return; switch (hafifK++) { case 0: a.renderScale = .75f; break; case 1: a.shadowDistance = 18; break; case 2: ot.gameObject.SetActive(false); break; case 3: a.renderScale = .6f; break; } }

        // ---- hedef ----
        bool Gecerli(Mob m, float r) => m != null && !m.olu && U(m, P) - m.r < r && !(m.tur.ad == "konco" && !m.soruldu);
        public void Sec(Mob m) { P.kilit = m; P.savas = true; P.bekleyen = 0; git = false; ui.Ses("tik"); ui.Gorevi(); }
        /// Kırmızı tuş: seçili hedefe saldırır, yoksa en yakındakini seçer. Hedef ölünce kendiliğinden başkasına geçmez.
        public void VurBas() { if (P == null || P.olu || evre != Evre.Oyun || konusan != null || panel) return; var m = Gecerli(P.kilit, 22) ? P.kilit : dusman.Where(q => Gecerli(q, 15)).OrderBy(q => U(q, P) - q.r + (q.hedef == P ? -4 : 0)).FirstOrDefault(); if (m == null) { Bosa(); return; } if (P.kilit != m || !P.savas) Sec(m); }
        void Bosa() { if (P.cdA > 0) return; P.cdA = P.cls.hiz; Hareket("vur", P.cls.hiz * .95f, .38f, () => ui.Ses("savur")); }
        /// Ekrana dokununca: parmağın altındaki düşmanı seçer. v: 0..1 ekran yeri
        public bool Dokun(Vector2 v)
        {
            if (P == null || P.olu || evre != Evre.Oyun || konusan != null || panel || ors) return false; Mob en = null; float ed = .075f; foreach (var m in dusman) { if (!Gecerli(m, 30)) continue; for (float h = .2f; h <= 1; h += .4f) { var q = kamera.WorldToViewportPoint(Zemin.Yer(m.x, m.y + m.tur.h * m.boy * h, m.z)); if (q.z < 0) continue; float d = new Vector2(q.x - v.x, (q.y - v.y) / kamera.aspect).magnitude - m.r * m.boy * .02f; if (d < ed) { ed = d; en = m; } } }
            if (en == null) return false; Sec(en); return true;
        }
        void Savas(float dt)
        {
            var m = P.kilit; if (!Gecerli(m, 24)) { P.savas = false; P.bekleyen = 0; return; } var C = P.cls; float d = U(m, P) - m.r, men = P.bekleyen > 0 ? Mathf.Min(C.menzil, 3.6f) : C.menzil; bool vuruyor = P.vur != null && P.vur.t < P.vur.sure * .8f; if (d > men - .15f) { if (!vuruyor) Yuru(dt, m.x, m.z, .1f); return; }
            if (P.bekleyen > 0) { int i = P.bekleyen; P.bekleyen = 0; Yetenek(i); return; } if (vuruyor || P.cdA > 0) { if (!vuruyor) Bak(m); return; } Bak(m); P.cdA = C.hiz * P.d.rate; P.kombo = (P.kombo + 1) % 3; bool agir = P.kombo == 0; float kat = (agir ? 1.45f : 1) * (C.yakin > 0 ? 1.25f : 1);
            Hareket("vur", C.hiz * P.d.rate * .98f, .4f, () =>
            {
                if (m.olu) return; if (C.yakin > 0) { float r0 = P.rot, y = P.yan ? 1 : -1; fx.Ekle("yay", P.guc > 0 ? "#ff9a3a" : "#fff0d0", .16f, (t, k) => t.localRotation = Quaternion.Euler(0, -(r0 + y * (k - .5f) * 1.3f) * Mathf.Rad2Deg, 0), k => .16f * (1 - k)).localPosition = Zemin.Yer(P.x, P.y + 1.05f, P.z); if (U(m, P) - m.r < C.menzil + 1.2f) Vur(m, Guc() * kat, P, agir ? 5 : 1.2f); else ui.Ses("savur"); }
                else { At(P, m, Guc() * kat, C.ad == "avci"); ui.Ses(C.ad == "avci" ? "ok" : "davul"); }
            });
        }

        // ---- düşmanların özel saldırısı: önce yerde kırmızı iz, sonra atılma ----
        bool Ozel(Mob e, float dt)
        {
            bool kurt = e.tur.ad is "wolf" or "boz"; e.cd2 -= dt; if (e.dal > 0)
            {
                e.dal -= dt; e.mv = 1; Adim(e, e.dx * dt, e.dz * dt, Zemin.Buyuk, true); float q = 1 - e.dal / e.dalT; e.zip = kurt ? Mathf.Sin(Mathf.Clamp01(q) * Mathf.PI) * 1.15f : 0; if (!e.vurdu && U(e, P) < e.r * e.boy + (kurt ? .85f : .7f) && (!kurt || q > .62f)) { e.vurdu = true; Yaralan(e.dmg * 1.5f, e.ad, e); } if (!kurt && UnityEngine.Random.value < .6f) fx.Sac(e.x, e.y + .2f, e.z, 1, "#ff9a3a", 2, 2, .4f); if (e.dal <= 0) { e.zip = 0; e.cd = R(1, 1.6f); if (kurt) fx.Sac(e.x, e.y + .1f, e.z, 5, "#cbb894", 2, 1.4f, .35f); } return true;
            }
            if (e.ozel) { e.wind -= dt; if (e.wind <= 0) { e.ozel = false; e.wind = 0; e.vurdu = false; e.dalT = e.dal = kurt ? .38f : .8f; } return true; }
            if (e.hedef != P || P.olu || e.cd2 > 0 || ozelT > 0 || e.wind > 0 || !(kurt || e.tur.ad == "yonga") || panel) return false; float d = U(e, P); if (d < 2.4f || d > (kurt ? 6 : 8)) return false;
            ozelT = 1.1f; e.cd2 = R(5, 10); e.ozel = true; e.wind = e.windT = kurt ? .6f : .85f; float a = Mathf.Atan2(P.x - e.x, P.z - e.z); e.rot = a; if (kurt) { e.dx = (P.x - e.x) / .38f; e.dz = (P.z - e.z) / .38f; Uyari(P.x, P.z, 1.35f * e.boy, .98f); } else { e.dx = Mathf.Sin(a) * 11.5f; e.dz = Mathf.Cos(a) * 11.5f; Serit(e.x, e.z, a, 9.5f, 1.7f * e.boy, 1.5f); } return true;
        }
        void Uyari(float x, float z, float r, float s) { float y = Zemin.Yuk(x, z); fx.Uyar("disk", s, (t, k) => t.localScale = Vector3.one * r * Mathf.Min(1, k * 1.7f), .24f).localPosition = Zemin.Yer(x, y + .13f, z); fx.Uyar("halka", s, (t, _) => t.localScale = Vector3.one * r, .85f).localPosition = Zemin.Yer(x, y + .15f, z); }
        void Serit(float x, float z, float a, float boy, float en, float s) { var o = fx.Uyar("serit", s, (t, k) => t.localScale = new(en, 1, boy * Mathf.Min(1, .3f + k * 1.6f)), .24f); o.localPosition = Zemin.Yer(x, Zemin.Yuk(x, z) + .22f, z); float y2 = Zemin.Yuk(x + Mathf.Sin(a) * boy, z + Mathf.Cos(a) * boy); o.localRotation = Quaternion.Euler(-Mathf.Atan2(y2 - Zemin.Yuk(x, z), boy) * Mathf.Rad2Deg, -a * Mathf.Rad2Deg, 0); }

        // ---- eşya ----
        public string EsyaAdi(Esya e) => (e.r > 0 ? Dil.Al("r." + e.r) + " " : "") + Dil.Al("t." + e.t) + " " + (e.s > 0 ? Dil.Al("sl." + Kusam.Yer[e.s]) : Dil.Al("w." + P.cls.ad)) + (e.p > 0 ? " +" + e.p : "");
        static int[] Bolge(string t) => t switch { "wolf" => new[] { 3, 4 }, "boz" => new[] { 1, 5 }, "yonga" => new[] { 2, 7 }, "vein" => new[] { 0, 0, 6 }, _ => null };
        void EsyaDus(Mob e)
        {
            string k = e.tur.ad; int lv = Mathf.Max(e.lv, P.lvl - 2); void D(int l, float s) => Sacil(e, Kusam.Dussun(l, s, Bolge(k))); float sans = k switch { "wolf" => .16f, "boz" => .18f, "yonga" => .17f, "vein" => .9f, _ => 1 }; if (e.sefi) { D(lv + 1, 24); D(lv, 6); return; }
            if (UnityEngine.Random.value < sans) D(lv, k == "vein" ? 8 : k == "konco" ? 30 : 0); if (k == "konco") { D(lv + 2, 45); D(lv, 10); } if (k == "vein" && UnityEngine.Random.value < .4f) D(lv, 0);
        }
        // yere düşer, adı üstünde yazar, sonra kahramana uçar
        void Sacil(Mob e, Esya it)
        {
            float a = R(0, 6.28f), d = R(1.1f, 2.3f) + e.r * .5f, x = e.x + Mathf.Sin(a) * d, z = e.z + Mathf.Cos(a) * d, y0 = e.y + 1, y1 = Zemin.Yuk(x, z) + .22f, x0 = e.x, z0 = e.z, s = it.r > 1 ? 3.4f : 2.5f; var ren = Kusam.Renk[it.r]; var g = new Yerdeki { x = x, y = y1, z = z, ad = EsyaAdi(it), c = Kural.Renk(ren) }; yerde.Add(g); if (it.r > 1) { fx.Isik(x, z, ren); ui.Ses("seviye"); }
            fx.Ekle("kutu", ren, s, (t, q) => { float w = q * s, f = Mathf.Clamp01(w / .5f), u = Mathf.Clamp01((w - s + .32f) / .32f); g.t = f < 1 || u > 0 ? 0 : 1; var p = new Vector3(Mathf.Lerp(x0, x, f), Mathf.Lerp(y0, y1, f * f) + Mathf.Sin(f * Mathf.PI) * 1.3f, Mathf.Lerp(z0, z, f)); if (P != null) p = Vector3.Lerp(p, new(P.x, P.y + 1, P.z), u * u); t.localPosition = Zemin.Yer(p.x, p.y, p.z); t.localRotation = Quaternion.Euler(0, w * 90, 0); }, _ => .95f, () => { yerde.Remove(g); if (P != null) Al(it); });
        }
        void Al(Esya it)
        {
            if (P.bag.Count >= Kusam.CantaBoy) { var b = Kusam.Bozum(it); P.akce += b.akce; P.koz += b.koz; ui.Haber(Dil.Al("bagFull", "n", EsyaAdi(it), "g", b.akce), "#ffb08a"); return; } P.bag.Add(it); ui.Haber(Dil.Al("found", "n", EsyaAdi(it)), Kusam.Renk[it.r]); ui.Ses("akce");
        }
        public float SaldiriGucu => Guc(); public int GucSayisi(Oyun.Kahraman P) { var d = Kusam.Hesap(P); float g = (8 + P.lvl * 2.3f + d.atk) * (1 + P.arti * .17f) * (1 + Mathf.Min(10, P.kor) * .08f) * P.cls.atk * d.dmg * (1 + d.crit / 100 * (d.critX - 1)), hp = (P.cls.hp * (1 + (P.lvl - 1) * .11f) + d.hp) * d.hpP; return Mathf.RoundToInt(g * 7 + hp * .7f + d.def * 6 + (d.skill - 1) * 300); }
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
                case "guard": Hareket("kalkan", .6f, .3f, () => { ui.Ses("yer"); P.duvar = 7; Iyiles(P.max * .25f); fx.Halka(P.x, P.z, 6, "#ffe9c0", .8f); fx.Isik(P.x, P.z, "#ffe9c0"); foreach (var e in Hedefler(7).ToList()) { Vur(e, g * .8f, P, 0, 1); e.hedef = P; } }); break;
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
