using System.Linq; using UnityEngine;

namespace Kut
{
    /// Dördüncü, beşinci ve altıncı yetenek. Metin2'deki düzen: 5. seviyede yol, sınıf başına altı yetenek; Knight'taki düzen: her sınıfın takıma verdiği bir güç.
    public partial class Oyun
    {
        /// Yeteneklerin açıldığı seviye ve bekleme süresi (1..6)
        public static readonly int[] YetSv = { 1, 1, Kusam.YolSv, 3, 9, 13 }; static readonly float[] EkSure = { 50, 12, 20 }; public const float GucSure = 60;
        /// Takım gücü Metin2'deki gibi puanla büyür: puansız %12, tam dolu %30
        public static float GucOran(int puan) => .12f + .036f * puan; public int GucYuzde => Mathf.RoundToInt(GucOran(P.sk[6]) * 100);
        /// Puan sırasındaki yeri (sk dizisi): 1,2,3 -> 0,1,2; 4,5,6 -> 6,7,8
        public static int YetPuan(int i) => i < 4 ? i - 1 : i + 2;
        public bool YetAcik(int i) => P != null && !P.Bicakli && P.lvl >= YetSv[i - 1] && (i != 3 || !string.IsNullOrEmpty(P.yol));
        public float EkBekleme(int i) => EkSure[i - 4]; float Bekleme(int i) => i switch { 1 => P.cd1, 2 => P.cd2, 3 => P.cd3, _ => P.cdE[i - 4] };
        /// Takım gücü sürüyorsa kalan saniye
        public float GucKalan => Mathf.Max(Mathf.Max(P.savT, P.korT), Mathf.Max(P.hizT, P.kesT));
        void EkSay(float dt) { for (int i = 0; i < 3; i++) P.cdE[i] -= dt; P.savT -= dt; P.korT -= dt; P.hizT -= dt; P.kesT -= dt; }

        void EkYetenek(int i)
        {
            if (!YetAcik(i)) { ui.Bildir("", Dil.Al("skLock", "l", YetSv[i - 1])); return; }
            string c = P.cls.ad + i; Mob m = null; if (i != 4 && c != "kam6")
            {
                m = Nisan(14); if (m == null) { ui.Bildir(Dil.Al("noTarget"), ""); return; }
                // yakın dövüş yetenekleri önce hedefe yürür
                float men = c switch { "alp5" => 3.4f, "alp6" => 7, "ocakli6" => 9, _ => 14 }; if (U(m, P) - m.r > men) { P.kilit = m; P.savas = true; P.bekleyen = i; return; } Bak(m);
            }
            int k = YetPuan(i); float g = Guc() * P.d.skill * Kusam.KadGuc(P, k); P.cdE[i - 4] = EkSure[i - 4] * Kusam.KadSure(P, k) * P.d.cool;
            if (i == 4) { TakimGucu(k); return; }
            switch (c)
            {
                // Yarma: tek hedefe ağır vuruş, zırhı bir süre açar
                case "alp5": Hareket("slam", .7f, .5f, () => { if (m.olu) return; ui.Ses("kritik"); sars = .35f; m.mark = Mathf.Max(m.mark, 6); fx.Halka(m.x, m.z, 2.6f, "#ffd76a", .4f); fx.Sac(m.x, m.y + 1, m.z, 22, "#ffe9c0", 5, 5, .5f); Vur(m, g * 3.2f, P, 0, .8f); }); break;
                // Yer Dalgası: önündeki çizgide ilerler
                case "alp6": Hareket("kalkan", .7f, .45f, () => Dalga(P.rot, 9, 1.9f, g * 2.3f, "#ffb04a", 1)); break;
                // Ruh Zinciri: hedefi altı kez yakar, yanındaki ikisine sıçrar
                case "kam5": Hareket("vur", .5f, .3f, () => { ui.Ses("davul"); foreach (var e in Hedefler(4.5f, m.x, m.z).OrderBy(e => e == m ? -1 : U(e, m)).Take(3).ToList()) Yak(e, g * .62f, 6, .5f, "#6ff5e2"); }); break;
                // Şifa Halkası: içinde duran takım iyileşir, düşman yanar
                case "kam6": { float x = P.x, z = P.z; Hareket("vur", .6f, .3f, () => { ui.Ses("davul"); fx.Isik(x, z, "#8df0a8"); for (int n = 0; n < 8; n++) Sonra(n, () => { if (P == null) return; fx.Halka(x, z, 6, "#8df0a8", .9f); if (!P.olu && Mathf.Sqrt((P.x - x) * (P.x - x) + (P.z - z) * (P.z - z)) < 6) Iyiles(P.max * .05f); foreach (var b in takim) if (!b.olu && Mathf.Sqrt((b.x - x) * (b.x - x) + (b.z - z) * (b.z - z)) < 6) b.hp = Mathf.Min(b.max, b.hp + b.max * .06f); foreach (var e in Hedefler(6, x, z).Where(e => Bizden(e.hedef)).ToList()) Vur(e, g * .4f, P); }); }); break; }
                // Zehirli Ok: sekiz kez işler
                case "avci5": Hareket("vur", .45f, .3f, () => { ui.Ses("ok"); At(P, m, g * 1.2f, true, 32); Yak(m, g * .42f, 8, .75f, "#a6f03c", .4f); }); break;
                // Delen Ok: çizgideki herkesi deler
                case "avci6": Hareket("vur", .7f, .5f, () => { ui.Ses("ok"); Dalga(P.rot, 14, 1.5f, g * 2.6f, "#d8fff6", .5f, true); }); break;
                // Çekiç Savur: uzağa fırlatır, sersemletir
                case "ocakli5": Hareket("slam", .6f, .45f, () => { if (m.olu) return; ui.Ses("savur"); float x0 = P.x, z0 = P.z, y0 = P.y + 1.3f; fx.Ekle("kutu", "#ffb04a", .28f, (t, q) => { t.localPosition = Zemin.Yer(Mathf.Lerp(x0, m.x, q), Mathf.Lerp(y0, m.y + 1, q) + Mathf.Sin(q * 3.14f) * .8f, Mathf.Lerp(z0, m.z, q)); t.localRotation = Quaternion.Euler(q * 900, 0, 0); t.localScale = Vector3.one * 2.4f; }, _ => 1, () => { if (P == null || m.olu) return; ui.Ses("yer"); sars = .3f; fx.Halka(m.x, m.z, 2.8f, "#ff9a3a"); Vur(m, g * 2.7f, P, 3, 1.6f); }); }); break;
                // Dağ Düşüşü: hedefin üstüne atlar
                case "ocakli6": { float x0 = P.x, z0 = P.z, a = P.rot, u = Mathf.Max(0, U(m, P) - m.r - .9f), x1 = x0 + Mathf.Sin(a) * u, z1 = z0 + Mathf.Cos(a) * u; P.inv = Mathf.Max(P.inv, .5f); Hareket("slam", .9f, .5f, () => { if (P.olu) return; Koy(P, x1, z1); ui.Ses("yer"); sars = .8f; durak = .04f; fx.Halka(x1, z1, 6.2f, "#ff8a26", .6f); fx.Sac(x1, P.y + .3f, z1, 44, "#ff8a26", 8, 7, .8f); foreach (var e in Hedefler(5.6f, x1, z1).ToList()) Vur(e, g * 2.9f, P, 7, 1.4f); }); break; }
            }
        }
        /// Her sınıfın takıma verdiği güç: Alp koruma, Kam hasar, Avcı hız, Ocaklı kritik
        void TakimGucu(int k)
        {
            float s = GucSure; P.gucO = GucOran(P.sk[k]); string renk = P.cls.ad switch { "alp" => "#8fc4ff", "kam" => "#6ff5e2", "avci" => "#c8f27a", _ => "#ff9a3a" }; Hareket(P.cls.ad == "alp" ? "kalkan" : "vur", .6f, .35f, () =>
            {
                switch (P.cls.ad) { case "alp": P.korT = s; break; case "kam": P.savT = s; break; case "avci": P.hizT = s; break; default: P.kesT = s; break; }
                ui.Ses(P.cls.ad == "ocakli" ? "ors" : "davul"); ui.Ses("seviye"); fx.Halka(P.x, P.z, 9, renk, .8f); fx.Isik(P.x, P.z, renk); foreach (var b in takim) if (!b.olu && U(b, P) < 16) fx.Isik(b.x, b.z, renk); ui.Bildir(Dil.Al(P.cls.ad + ".s4"), Dil.Al("yd." + P.cls.ad + "4", "p", GucYuzde));
            });
        }
        /// Süren hasar: n kez, ara saniyede bir
        void Yak(Mob e, float d, int n, float ara, string renk, float ilk = 0) { for (int i = 0; i < n; i++) Sonra(ilk + i * ara, () => { if (P == null || e.olu || !dusman.Contains(e)) return; fx.Sac(e.x, e.y + 1, e.z, 6, renk, 1.6f, 3, .5f); Vur(e, d, P); }); }
        /// Düz çizgide ilerleyen vuruş; çizgideki herkese bir kez değer
        void Dalga(float a, float boy, float en, float d, string renk, float sersem, bool ok = false)
        {
            float x = P.x, z = P.z, sx = Mathf.Sin(a), sz = Mathf.Cos(a); if (!ok) { ui.Ses("yer"); sars = .4f; } var vuruldu = new System.Collections.Generic.HashSet<Mob>(); int n = Mathf.CeilToInt(boy / 1.5f); if (ok) fx.Ekle("ok", renk, .3f, (t, q) => { t.localPosition = Zemin.Yer(x + sx * boy * q, Zemin.Yuk(x + sx * boy * q, z + sz * boy * q) + 1.2f, z + sz * boy * q); t.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0); t.localScale = new Vector3(5, 5, 2.4f); }, _ => 1);
            for (int i = 0; i < n; i++) { float u = (i + 1) * boy / n; Sonra(i * (ok ? .03f : .05f), () => { if (P == null) return; float px = x + sx * u, pz = z + sz * u; if (ok) fx.Sac(px, Zemin.Yuk(px, pz) + 1.2f, pz, 5, renk, 1, 1, .4f); else { fx.Halka(px, pz, en, renk, .35f); fx.Sac(px, Zemin.Yuk(px, pz) + .2f, pz, 9, renk, 2.5f, 6, .6f); } foreach (var e in Hedefler(en, px, pz).ToList()) if (vuruldu.Add(e)) Vur(e, d, P, 3, sersem); }); }
        }
    }
}
