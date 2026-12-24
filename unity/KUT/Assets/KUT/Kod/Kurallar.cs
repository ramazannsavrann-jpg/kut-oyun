using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Sınıflar, düşmanlar, görevler: web denemesindeki game.js ile aynı sayılar.
    public class Sinif { public string ad, model; public float hp, atk, menzil, hiz, s1, s2; public int yakin; public float boy = 1, zarar = 1; }
    public class Tur { public string ad, model; public float hp, dmg, spd, r, xp, koz, h, boy = 1, zirh; public Vector2Int akce; public string oz, klip; public bool bas, tas, dev; }
    public class Alan { public string tur; public float x, z, r; public int n, lv; [NonSerialized] public int olen; }
    public class Gorev { public string yazi; public string[] tur; public int n; public bool demirci, av, gec; public int diyar; public Func<Vector3?> yer; }
    /// Bir harita: avlar, damarlar, oba yerleri, büyük düşman
    public class Diyar { public string ad, muzik; public Alan[] alanlar; public Vector2[] damarlar; public Vector2 ors, durak, sifaci, kapi, dogus, basYer; public string bas; public int basLv, basDon; public (string tur, float x, float z, int lv)[] devler; /* satıcının önü ve satıcının baktığı yön: 0 silahçı, 1 zırhçı */ public (float x, float z, float rot)[] dukkan; public float ka; public (string k, float x, float z, string renk)[] yerler; }

    public static class Kural
    {
        public static readonly string[] Sira = { "alp", "kam", "avci", "ocakli" };
        public static readonly Dictionary<string, Sinif> Siniflar = new()
        {
            ["alp"] = new() { ad = "alp", model = "Alp", hp = 165, atk = .95f, zarar = .8f, menzil = 2.5f, hiz = .6f, yakin = 3, s1 = 6, s2 = 11 },
            ["kam"] = new() { ad = "kam", model = "Kam", hp = 100, atk = .92f, menzil = 10.5f, hiz = .72f, s1 = 6, s2 = 13 },
            ["avci"] = new() { ad = "avci", model = "Avci", hp = 92, atk = 1.02f, zarar = 1.1f, menzil = 12, hiz = .66f, s1 = 6, s2 = 11 },
            ["ocakli"] = new() { ad = "ocakli", model = "Ocakli", hp = 140, atk = 1.32f, zarar = .95f, menzil = 2.8f, hiz = .88f, yakin = 4, s1 = 7, s2 = 14, boy = 1.06f },
        };
        public static readonly Dictionary<string, Tur> Turler = new()
        {
            ["solucan"] = new() { ad = "solucan", zirh = 0, klip = "solucan", model = "Solucan", hp = 20, dmg = 3, spd = 2.2f, r = .5f, xp = 12, akce = new(4, 8), koz = .12f, h = 1 },
            ["yavru"] = new() { ad = "yavru", zirh = 1, model = "Kurt", hp = 24, dmg = 4, spd = 4.4f, r = .55f, xp = 14, akce = new(6, 11), koz = .2f, h = 1.1f, boy = .72f },
            ["wolf"] = new() { ad = "wolf", zirh = 1, oz = "atla", model = "Kurt", hp = 30, dmg = 6, spd = 5, r = .7f, xp = 14, akce = new(9, 16), koz = .3f, h = 1.5f },
            ["boz"] = new() { ad = "boz", zirh = 4, oz = "atla", model = "Bozkurt", hp = 46, dmg = 9, spd = 5.6f, r = .75f, xp = 26, akce = new(16, 28), koz = .45f, h = 1.7f, boy = 1.18f },
            ["yonga"] = new() { ad = "yonga", zirh = 7, oz = "yuvar", tas = true, model = "Yonga", hp = 52, dmg = 8, spd = 3.4f, r = .75f, xp = 21, akce = new(12, 22), koz = .5f, h = 1.8f },
            ["konco"] = new() { ad = "konco", zirh = 8, bas = true, model = "Karakoncolos", hp = 1250, dmg = 24, spd = 3.6f, r = 1.3f, xp = 240, akce = new(200, 260), koz = 1, h = 3.1f },
            ["vein"] = new() { ad = "vein", zirh = 5, tas = true, model = "DevDamari", hp = 420, dmg = 0, spd = 0, r = 1.2f, xp = 34, akce = new(20, 30), koz = 1, h = 3 },
            // takım devleri: kabukları yalnız üç kişi birden vurunca açılır
            ["korbek"] = new() { ad = "korbek", zirh = 5, oz = "ata", klip = "agir", bas = true, tas = true, dev = true, model = "Yonga", hp = 7500, dmg = 29, spd = 2.6f, r = 1.5f, xp = 420, akce = new(700, 1000), koz = 1, h = 4.6f, boy = 1.95f },
            ["korata"] = new() { ad = "korata", zirh = 10, oz = "ata", klip = "agir", bas = true, tas = true, dev = true, model = "Yonga", hp = 35000, dmg = 38, spd = 2.6f, r = 1.7f, xp = 1500, akce = new(2200, 3000), koz = 1, h = 4.6f, boy = 2.45f },
            ["ayazbek"] = new() { ad = "ayazbek", zirh = 11, oz = "ata", klip = "agir", bas = true, tas = true, dev = true, model = "Buzul", hp = 37000, dmg = 33, spd = 2.8f, r = 1.6f, xp = 2400, akce = new(3000, 4000), koz = 1, h = 4.9f, boy = 2.1f },
            ["ayazata"] = new() { ad = "ayazata", zirh = 14, oz = "ata", klip = "agir", bas = true, tas = true, dev = true, model = "Buzul", hp = 66000, dmg = 35, spd = 2.8f, r = 1.8f, xp = 4200, akce = new(4500, 6000), koz = 1, h = 4.9f, boy = 2.6f },
            // Devin Omzu
            ["ak"] = new() { ad = "ak", zirh = 8, oz = "atla", model = "AkKurt", hp = 64, dmg = 8, spd = 5.8f, r = .78f, xp = 34, akce = new(20, 34), koz = .4f, h = 1.7f, boy = 1.22f },
            ["obur"] = new() { ad = "obur", zirh = 6, oz = "ayaz", model = "Obur", hp = 60, dmg = 8, spd = 4.2f, r = .6f, xp = 38, akce = new(22, 38), koz = .45f, h = 2 },
            ["buz"] = new() { ad = "buz", zirh = 16, oz = "yuvar", tas = true, model = "Buzul", hp = 80, dmg = 8, spd = 3.5f, r = .8f, xp = 42, akce = new(24, 40), koz = .55f, h = 1.95f, boy = 1.1f },
            ["arcura"] = new() { ad = "arcura", zirh = 14, oz = "ez", klip = "agir", model = "Arcura", hp = 150, dmg = 11, spd = 3.1f, r = .9f, xp = 80, akce = new(48, 70), koz = .8f, h = 2.7f, boy = .76f },
            ["boga"] = new() { ad = "boga", zirh = 20, oz = "tos", klip = "agir", bas = true, model = "DemirBoga", hp = 5000, dmg = 12.5f, spd = 4, r = 1.25f, xp = 900, akce = new(500, 650), koz = 1, h = 3.2f },
        };
        public static readonly Diyar[] Diyarlar =
        {
            new() { ad = "land.0", muzik = "koy", dukkan = new[] { (8.05f, .2f, -1.5708f), (8.05f, 3.8f, -1.5708f) }, devler = new[] { ("korbek", -15f, 14f, 5), ("korbek", 36f, -19f, 5), ("korata", -38f, 34f, 12), ("korata", 24f, 38f, 12) }, bas = "konco", basLv = 9, basDon = 240, basYer = new(-3, 41), ors = new(6.9f, -3.5f), durak = new(6.75f, -2.35f), sifaci = new(-7.2f, 1.2f), kapi = new(-4.5f, 9), dogus = new(0, 3),
                alanlar = new Alan[] { new() { tur = "solucan", x = 13, z = 9, r = 5, n = 9, lv = 1 }, new() { tur = "yavru", x = -2, z = 17, r = 5, n = 8, lv = 2 }, new() { tur = "wolf", x = 0, z = -29, r = 8.5f, n = 12, lv = 3 }, new() { tur = "yonga", x = -29, z = 13, r = 10, n = 11, lv = 4 }, new() { tur = "yonga", x = 30, z = 17, r = 10, n = 11, lv = 5 }, new() { tur = "boz", x = 2, z = 31, r = 9.5f, n = 11, lv = 7 } },
                damarlar = new Vector2[] { new(-8, -28), new(9, -30), new(-35, 8), new(-23, 20), new(35, 11), new(25, 24), new(13, 35) },
                yerler = new[] { ("place.giant", 0f, -43f, "#b8a6c0"), ("place.solucan", 13, 9, "#ff4a38"), ("place.yavru", -2, 17, "#ff4a38"), ("place.wolf", 0, -29, "#ff4a38"), ("place.yonga", -29, 13, "#ff4a38"), ("place.yonga", 30, 17, "#ff4a38"), ("place.boz", 6, 30, "#ff4a38"), ("place.konco", -4, 41, "#ff4a38"), ("place.camp", 0, 4, "#fff4e0"), ("place.smith", 9, -4, "#ffd76a"), ("place.shop", 11, 2, "#ffb04a"), ("place.healer", -10, 0, "#6ff5e2"), ("place.gate", -4.5f, 9, "#b272f5") } },
            new() { ad = "land.1", muzik = "kar", dukkan = new[] { (6.65f, 29.6f, -1.5708f), (6.65f, 33.2f, -1.5708f) }, devler = new[] { ("ayazbek", -27f, 7f, 14), ("ayazbek", 21f, -16f, 14), ("ayazata", 0f, 4f, 20), ("ayazata", 27f, 11f, 20) }, bas = "boga", basLv = 17, basDon = 300, basYer = new(17, -33), ors = new(3.3f, 29.5f), durak = new(2.6f, 28.3f), sifaci = new(-3.5f, 29.8f), kapi = new(0, 41.4f), dogus = new(0, 35),
                alanlar = new Alan[] { new() { tur = "ak", x = -24, z = 21, r = 8.5f, n = 10, lv = 10 }, new() { tur = "ak", x = 23, z = 23, r = 8, n = 9, lv = 11 }, new() { tur = "obur", x = -28, z = -6, r = 9, n = 10, lv = 12 }, new() { tur = "buz", x = 27, z = -3, r = 9, n = 9, lv = 13 }, new() { tur = "arcura", x = -15, z = -28, r = 9, n = 7, lv = 15 } },
                damarlar = new Vector2[] { new(-10, 17), new(34, 12), new(-38, 7), new(-34, -20), new(32, -15), new(1, -17), new(-27, -34) },
                yerler = new[] { ("place.ak", -24f, 21f, "#ff4a38"), ("place.ak", 23, 23, "#ff4a38"), ("place.obur", -28, -6, "#ff4a38"), ("place.buz", 27, -3, "#ff4a38"), ("place.arcura", -15, -28, "#ff4a38"), ("place.boga", 17, -33, "#ff4a38"), ("place.camp", 0, 31, "#fff4e0"), ("place.shop", 9, 31.4f, "#ffb04a"), ("place.gate", 0, 41, "#b272f5") } },
        };
        public static Diyar D => Diyarlar[Zemin.No]; public static Vector2 Ors => D.ors; public static Vector2 Durak => D.durak; public static Vector2 Sifaci => D.sifaci;
        public static readonly string[,] Botlar = { { "Borte", "alp" }, { "Tomris07", "avci" }, { "IronFist", "ocakli" }, { "Moonveil", "kam" }, { "Kursad34", "alp" }, { "Mistral", "avci" }, { "QuietArrow", "avci" }, { "SkyWolf", "ocakli" }, { "Asena", "kam" }, { "SaltyCoffee", "alp" }, { "Yamtar", "ocakli" }, { "NovaBlade", "kam" } };
        public static readonly int[] Sans = { 100, 100, 100, 75, 55, 40, 25, 14, 7 };
        static readonly int[] Kademe = { 1, 5, 10, 16, 23, 31 };
        public static int KademeOf(int lv) { int t = 0; for (int i = 0; i < Kademe.Length; i++) if (lv >= Kademe[i]) t = i; return t; }
        /// En yüksek seviye. Bir bölge aşağı yukarı on seviyedir.
        public const int EnSv = 80;
        /// Deneyim yaratıkla aranızdaki farka bağlıdır: güçlüsü fazla, sizden çok zayıfı neredeyse hiç vermez
        public static float DenPay(int sen, int o) => o >= sen ? 1 + .04f * Mathf.Min(8, o - sen) : Mathf.Clamp(1 - .14f * (sen - o - 2), .05f, 1);
        public static int Gerek(int l) => Mathf.RoundToInt(68 * Mathf.Pow(l, 1.7f) * (1 + l * l / 144f));
        public static float Sar(float a) => Mathf.Atan2(Mathf.Sin(a), Mathf.Cos(a));
        public static float Yumusak(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3 - 2 * t); }
        public static float R(float a, float b) => UnityEngine.Random.Range(a, b);
        public static Color Renk(string h, float a = 1) { ColorUtility.TryParseHtmlString(h, out var c); c.a = a; return c; }
    }

    /// Bütün yazılar: Resources/yazilar.txt (anahtar, İngilizce, Türkçe). Yeni kurulumda İngilizce açılır; önceden Türkçe oynayan Türkçe kalır.
    public static class Dil
    {
        static Dictionary<string, string[]> T; public static int Sec = -1;
        static void Yukle()
        {
            if (T != null) return; T = new(); foreach (var d in new[] { "yazilar", "yazilar2" }) foreach (var s in Resources.Load<TextAsset>(d).text.Split('\n')) { var p = s.TrimEnd('\r').Split('\t'); if (p.Length > 2) T[p[0]] = new[] { p[1], p[2] }; }
            if (Sec < 0) Sec = PlayerPrefs.GetInt("kut.dil", Application.systemLanguage == SystemLanguage.Turkish && PlayerPrefs.HasKey("kut.karakter") ? 1 : 0);
        }
        public static string Al(string k, params object[] v) { Yukle(); if (!T.TryGetValue(k, out var s)) return k; var o = s[Sec]; for (int i = 0; i + 1 < v.Length; i += 2) o = o.Replace("{" + v[i] + "}", v[i + 1].ToString()); return o; }
        public static void Degistir() { Yukle(); Sec = 1 - Sec; PlayerPrefs.SetInt("kut.dil", Sec); }
    }

    /// Yerin yüksekliği ve engeller. Konumlar web denemesindeki gibidir, çizerken x ters çevrilir.
    public static class Zemin
    {
        public static int No, N; public static float C, X0, Z0; public static float[] H; public static Vector3[] Engel; public static readonly List<Vector3> Buyuk = new();
        static int yuklu = -1;
        public static void Yukle(int no)
        {
            No = no; if (yuklu == no) return; yuklu = no; var b = Resources.Load<TextAsset>(no > 0 ? "zemin2" : "zemin").bytes; var f = new float[b.Length / 4]; Buffer.BlockCopy(b, 0, f, 0, b.Length); N = (int)f[0]; C = f[1]; X0 = f[2]; Z0 = f[3]; int m = (int)f[4]; if (no == 0) { Array.Resize(ref f, f.Length + 6); int e = f.Length - 6; m += 2; f[e] = -6.4f; f[e + 1] = 9; f[e + 2] = .8f; f[e + 3] = -2.6f; f[e + 4] = 9; f[e + 5] = .8f; } { // dükkân tezgâhları da engeldir
                var tz = Kural.Diyarlar[no].dukkan; int e = f.Length; Array.Resize(ref f, e + tz.Length * 9); m += tz.Length * 3; foreach (var t in tz) for (int i = -1; i < 2; i++) { float sx = -Mathf.Sin(t.rot), sz = -Mathf.Cos(t.rot); f[e++] = t.x + sx * 1.55f + sz * i * .95f; f[e++] = t.z + sz * 1.55f - sx * i * .95f; f[e++] = .62f; } } H = new float[N * N]; Array.Copy(f, 5, H, 0, H.Length); Engel = new Vector3[m]; Buyuk.Clear();
            for (int i = 0; i < m; i++) { int k = 5 + N * N + i * 3; Engel[i] = new(f[k], f[k + 1], f[k + 2]); if (f[k + 2] > 1) Buyuk.Add(Engel[i]); }
        }
        public static float Toprak(float x, float z)
        {
            float u = Mathf.Clamp((x - X0) / C, 0, N - 1.001f), v = Mathf.Clamp((z - Z0) / C, 0, N - 1.001f); int i = (int)u, j = (int)v, k = j * N + i; float a = u - i, b = v - j, A = H[k], B = H[k + N], D = H[k + N + 1], E = H[k + 1];
            return a + b < 1 ? A + (E - A) * a + (B - A) * b : D + (B - D) * (1 - a) + (E - D) * (1 - b);
        }
        // toprak, taş meydan ve köprü
        public static float Yuk(float x, float z)
        {
            if (No > 0) return Toprak(x, z); float h = Mathf.Max(Toprak(x, z), Mathf.Sqrt(x * x + (z - 2) * (z - 2)) < 4.5f ? .24f : 0), u = (z + 17.95f) / 3.9f; if (Mathf.Abs(x + .5f) < 1.55f && Mathf.Abs(u) < 1) h = Mathf.Max(h, .1f + .5f * (1 - u * u)); return h;
        }
        public static Vector3 Yer(float x, float y, float z) => new(-x, y, z);
        /// Yerdeki daireyi yamaca yatırır: çizim yeri ve dönüşü, tümseklerin altında kalmayacak kadar yukarıda
        public static (Vector3 p, Quaternion q) Yatir(float x, float z, float r, float ek)
        {
            float y = Yuk(x, z), gx = (Yuk(x + r, z) - Yuk(x - r, z)) / (2 * r), gz = (Yuk(x, z + r) - Yuk(x, z - r)) / (2 * r), o = 0; for (int i = 0; i < 16; i++) { float a = i * .785f, u = i < 8 ? r : r * .55f, dx = Mathf.Cos(a) * u, dz = Mathf.Sin(a) * u; o = Mathf.Max(o, Yuk(x + dx, z + dz) - y - gx * dx - gz * dz); }
            return (Yer(x, y + ek + Mathf.Min(o, .7f), z), Quaternion.FromToRotation(Vector3.up, new Vector3(gx, 1, -gz)));
        }
        // çimen için: yükseklik ve eğim
        public static Texture2D YerDokusu()
        {
            var t = new Texture2D(N, N, TextureFormat.RGBAHalf, false, true) { wrapMode = TextureWrapMode.Clamp }; var c = new Color[N * N]; float A(int i, int j) => H[Mathf.Clamp(j, 0, N - 1) * N + Mathf.Clamp(i, 0, N - 1)];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) c[j * N + i] = new Color(A(i, j), -(A(i - 1, j) - A(i + 1, j)) / (2 * C), (A(i, j - 1) - A(i, j + 1)) / (2 * C), 1); t.SetPixels(c); t.Apply(false, false); return t;
        }
    }
}
