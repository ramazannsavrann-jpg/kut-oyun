using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    [Serializable] public class Ek { public string k; public float v; }
    /// s: yer (0 silah … 7 yüzük), t: basamak, r: nadirlik, p: artı
    [Serializable] public class Esya { public bool y, b; /* y yeni: henüz bakılmadı, b başlangıç bıçağı */ public int s, t, r, p; public List<Ek> x = new(); }
    public class Toplam { public float atk, dmg, def, hp, hpP, crit, critX, skill, speed, rate, cool, leech, dash, xp, silver; }

    /// Eşya, güç puanı ve yetenek kuralları: web denemesindeki gear.js ile aynı sayılar. Uzmanlık yolu burada 5. seviyede açılır.
    public static class Kusam
    {
        public static readonly string[] Yer = { "weapon", "helmet", "armor", "gloves", "boots", "belt", "neck", "ring" }, Renk = { "#a89a92", "#69b556", "#4a9fe0", "#b272f5", "#ff9a2e" }, Puan = { "m", "v", "a", "s" }, Beceri = { "s1", "s2", "s3", "p1", "p2", "p3" };
        public static readonly int[] Seviye = { 1, 5, 10, 16, 23, 31 }; static readonly float[] Kat = { 1, 1.12f, 1.26f, 1.42f, 1.75f }; public const int Kademe = 5, YolSv = 5, CantaSayfa = 24; public static int CantaBoy => CantaSayfa + (Kese.Premium ? Kese.PremCanta : 0);
        static readonly (string k, float a, float b)[] Ana = { ("atk", 2, 5.5f), ("def", 3, 3), ("def", 5, 5), ("atk", 1, 1.6f), ("def", 2, 2.2f), ("hp", 14, 17), ("skill", 3, 1.6f), ("crit", 1.5f, .8f) };
        static readonly Dictionary<string, (float a, float b, float deger)> Ekler = new() { ["atk"] = (1, 1.2f, 6), ["def"] = (1.5f, 1.6f, 3.2f), ["hp"] = (8, 10, .55f), ["crit"] = (1, .4f, 9), ["skill"] = (1.5f, .8f, 5), ["speed"] = (1, .4f, 5), ["leech"] = (.5f, .2f, 14), ["xp"] = (2, .8f, 2), ["silver"] = (3, 1.2f, 1) };
        public static bool Yuzde(string k) => k is "crit" or "skill" or "speed" or "leech" or "xp" or "silver";
        public static readonly Dictionary<string, string[]> Yollar = new() { ["alp"] = new[] { "guard", "blade" }, ["kam"] = new[] { "beast", "storm" }, ["avci"] = new[] { "falcon", "sniper" }, ["ocakli"] = new[] { "lava", "rune" } };
        static float R1(float x) => Mathf.Round(x * 10) / 10; static float Z => UnityEngine.Random.value;
        public static Esya Yap(int s, int t, int r = 0, int p = 0) { var e = new Esya { s = s, t = t, r = r, p = p }; var ks = Ekler.Keys.ToList(); while (e.x.Count < r) { var k = ks[UnityEngine.Random.Range(0, ks.Count)]; if (e.x.Any(q => q.k == k)) continue; var v = Ekler[k]; e.x.Add(new Ek { k = k, v = R1((v.a + v.b * t) * (.8f + Z * .45f) * (r > 3 ? 1.25f : 1)) }); } return e; }
        // yer: bölgenin iyi düşürdüğü eşyalar
        public static Esya Dussun(int lv, float sans, int[] yer) { int t = Kural.KademeOf(lv); if (t > 0 && Z < .25f) t--; float q = Z * 100 - sans; int s = yer != null && Z < .6f ? yer[UnityEngine.Random.Range(0, yer.Length)] : UnityEngine.Random.Range(0, 8); return Yap(s, t, q < 1.2f ? 3 : q < 8 ? 2 : q < 36 ? 1 : 0); }
        public static Ek AnaDeger(Esya e) { if (e.b) return new Ek { k = "atk", v = 1 }; var a = Ana[e.s]; return new Ek { k = a.k, v = R1((a.a + a.b * e.t) * Kat[e.r] * (1 + e.p * .1f)) }; }
        public static IEnumerable<Ek> Satirlar(Esya e) => new[] { AnaDeger(e) }.Concat(e.x);
        public static float Skor(Esya e) => e == null ? 0 : Mathf.Round(Satirlar(e).Sum(q => q.v * Ekler[q.k].deger) + (e.s > 0 ? 0 : e.p * 14));
        public static (int akce, int koz) Bozum(Esya e) => (Mathf.RoundToInt((5 + e.t * 7) * (1 + e.r * .8f) + e.p * 6), e.r > 1 ? e.r - 1 : 0);
        public static int BosPuan(Oyun.Kahraman P) => (P.lvl - 1) * 3 - P.st.Sum(); public static int BosBeceri(Oyun.Kahraman P) => P.lvl - 1 - P.sk.Sum();
        public static Toplam Hesap(Oyun.Kahraman P)
        {
            var g = Ekler.Keys.ToDictionary(k => k, _ => 0f); foreach (var e in P.eq) if (e != null) foreach (var q in Satirlar(e)) g[q.k] += q.v; float m = P.st[0], v = P.st[1], a = P.st[2], s = P.st[3], p1 = P.sk[3], p2 = P.sk[4], p3 = P.sk[5], dm = 0, df = 0, hp = 0, cr = 0, sk = 0, sp = 0, cx = 0;
            switch (P.yol) { case "guard": hp = 20; df = 20; break; case "blade": dm = 12; cr = 6; break; case "beast": sk = 15; break; case "storm": dm = 12; break; case "falcon": sp = 8; sk = 10; break; case "sniper": cr = 10; cx = .25f; break; case "lava": dm = 10; sk = 8; break; case "rune": df = 15; hp = 10; break; }
            return new Toplam { atk = g["atk"], dmg = (1 + m * .009f) * (1 + dm / 100), def = g["def"] * (1 + p1 * .05f + df / 100), hp = g["hp"], hpP = 1 + v * .016f + p1 * .03f + hp / 100, crit = 13 + a * .3f + g["crit"] + cr, critX = 1.8f + cx, skill = 1 + s * .015f + (g["skill"] + sk) / 100, speed = 1 + Mathf.Min(.35f, a * .0015f + (g["speed"] + sp) / 100 + p3 * .015f), rate = 1 - Mathf.Min(.3f, a * .0025f), cool = 1 - Mathf.Min(.25f, s * .002f), leech = g["leech"] + p2, dash = 1 - p3 * .08f, xp = 1 + g["xp"] / 100, silver = 1 + g["silver"] / 100 };
        }
        public static float KadGuc(Oyun.Kahraman P, int i) => 1 + P.sk[i] * .14f; public static float KadSure(Oyun.Kahraman P, int i) => 1 - P.sk[i] * .04f;
        public static void Giy(Oyun.Kahraman P, Esya e) { var o = P.eq[e.s]; P.bag.Remove(e); P.eq[e.s] = e; if (o != null) P.bag.Add(o); }
        public static Esya Daha(Oyun.Kahraman P, int s) { var l = P.bag.Where(b => b.s == s && P.lvl >= Seviye[b.t]).OrderByDescending(Skor).FirstOrDefault(); return l != null && Skor(l) > Skor(P.eq[s]) ? l : null; }
        public static int EnIyi(Oyun.Kahraman P) { int n = 0; for (int s = 0; s < 8; s++) { var l = Daha(P, s); if (l != null) { Giy(P, l); n++; } } return n; }
        public static List<Esya> Zayif(Oyun.Kahraman P) => P.bag.Where(b => b.r < 2 && Skor(b) <= Skor(P.eq[b.s]) && b.p < 4).ToList();
        static readonly Dictionary<string, int[]> Plan = new() { ["alp"] = new[] { 0, 1, 0, 1, 2 }, ["kam"] = new[] { 3, 0, 3, 1 }, ["avci"] = new[] { 0, 2, 0, 2, 1 }, ["ocakli"] = new[] { 0, 1, 0, 3 } };
        public static void PuanDagit(Oyun.Kahraman P) { var l = Plan[P.cls.ad]; int n = P.st.Sum(); while (BosPuan(P) > 0) P.st[l[n++ % l.Length]]++; }
        public static void BeceriDagit(Oyun.Kahraman P) { while (BosBeceri(P) > 0) { int en = -1; for (int i = 0; i < 9; i++) if ((i != 2 || !string.IsNullOrEmpty(P.yol)) && (i < 6 || P.lvl >= Oyun.YetSv[i - 3]) && P.sk[i] < Kademe && (en < 0 || P.sk[i] < P.sk[en])) en = i; if (en < 0) break; P.sk[en]++; } }
    }
}
