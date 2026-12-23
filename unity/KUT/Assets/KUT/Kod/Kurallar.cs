using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Sınıflar, düşmanlar, görevler: web denemesindeki game.js ile aynı sayılar.
    public class Sinif { public string ad, model; public float hp, atk, menzil, hiz, s1, s2; public int yakin; public float boy = 1; }
    public class Tur { public string ad, model; public float hp, dmg, spd, r, xp, koz, h, boy = 1; public Vector2Int akce; }
    public class Alan { public string tur; public float x, z, r; public int n, lv; [NonSerialized] public int olen; }
    public class Gorev { public string yazi; public string[] tur; public int n; public bool demirci, av; public Func<Vector3?> yer; }

    public static class Kural
    {
        public static readonly string[] Sira = { "alp", "kam", "avci", "ocakli" };
        public static readonly Dictionary<string, Sinif> Siniflar = new()
        {
            ["alp"] = new() { ad = "alp", model = "Alp", hp = 135, atk = 1, menzil = 2.5f, hiz = .6f, yakin = 3, s1 = 6, s2 = 11 },
            ["kam"] = new() { ad = "kam", model = "Kam", hp = 105, atk = .92f, menzil = 10.5f, hiz = .72f, s1 = 6, s2 = 13 },
            ["avci"] = new() { ad = "avci", model = "Avci", hp = 100, atk = .95f, menzil = 12, hiz = .66f, s1 = 6, s2 = 11 },
            ["ocakli"] = new() { ad = "ocakli", model = "Ocakli", hp = 150, atk = 1.32f, menzil = 2.8f, hiz = .88f, yakin = 4, s1 = 7, s2 = 14, boy = 1.06f },
        };
        public static readonly Dictionary<string, Tur> Turler = new()
        {
            ["wolf"] = new() { ad = "wolf", model = "Kurt", hp = 30, dmg = 6, spd = 5, r = .7f, xp = 14, akce = new(9, 16), koz = .3f, h = 1.5f },
            ["boz"] = new() { ad = "boz", model = "Bozkurt", hp = 46, dmg = 9, spd = 5.6f, r = .75f, xp = 26, akce = new(16, 28), koz = .45f, h = 1.7f, boy = 1.18f },
            ["yonga"] = new() { ad = "yonga", model = "Yonga", hp = 52, dmg = 8, spd = 3.4f, r = .75f, xp = 21, akce = new(12, 22), koz = .5f, h = 1.8f },
            ["konco"] = new() { ad = "konco", model = "Karakoncolos", hp = 1250, dmg = 24, spd = 3.6f, r = 1.3f, xp = 240, akce = new(200, 260), koz = 1, h = 3.1f },
            ["vein"] = new() { ad = "vein", model = "DevDamari", hp = 420, dmg = 0, spd = 0, r = 1.2f, xp = 34, akce = new(20, 30), koz = 1, h = 3 },
        };
        public static readonly Alan[] Alanlar = { new() { tur = "wolf", x = 0, z = -29, r = 8.5f, n = 9, lv = 1 }, new() { tur = "yonga", x = -29, z = 13, r = 10, n = 8, lv = 3 }, new() { tur = "yonga", x = 30, z = 17, r = 10, n = 8, lv = 4 }, new() { tur = "boz", x = 2, z = 31, r = 9.5f, n = 8, lv = 5 } };
        public static readonly Vector2[] Damarlar = { new(-8, -28), new(9, -30), new(-35, 8), new(-23, 20), new(35, 11), new(25, 24), new(13, 35) };
        public static readonly string[,] Botlar = { { "Borte", "alp" }, { "Tomris07", "avci" }, { "IronFist", "ocakli" }, { "Moonveil", "kam" }, { "Kursad34", "alp" }, { "Mistral", "avci" }, { "QuietArrow", "avci" }, { "SkyWolf", "ocakli" }, { "Asena", "kam" }, { "SaltyCoffee", "alp" }, { "Yamtar", "ocakli" }, { "NovaBlade", "kam" } };
        public static readonly Vector2 Ors = new(6.9f, -3.5f), Durak = new(6.75f, -2.35f), Sifaci = new(-7.2f, 1.2f), In = new(-3, 41);
        public static readonly int[] Sans = { 95, 90, 80, 70, 60, 50, 40, 30, 20 };
        static readonly int[] Kademe = { 1, 5, 10, 16, 23, 31 };
        public static int KademeOf(int lv) { int t = 0; for (int i = 0; i < Kademe.Length; i++) if (lv >= Kademe[i]) t = i; return t; }
        public static int Gerek(int l) => Mathf.RoundToInt(68 * Mathf.Pow(l, 1.7f));
        public static float Sar(float a) => Mathf.Atan2(Mathf.Sin(a), Mathf.Cos(a));
        public static float Yumusak(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3 - 2 * t); }
        public static float R(float a, float b) => UnityEngine.Random.Range(a, b);
        public static Color Renk(string h, float a = 1) { ColorUtility.TryParseHtmlString(h, out var c); c.a = a; return c; }
    }

    /// Bütün yazılar: Resources/yazilar.txt (anahtar, İngilizce, Türkçe). Telefonun dilinde açılır.
    public static class Dil
    {
        static Dictionary<string, string[]> T; public static int Sec = -1;
        static void Yukle()
        {
            if (T != null) return; T = new(); foreach (var d in new[] { "yazilar", "yazilar2" }) foreach (var s in Resources.Load<TextAsset>(d).text.Split('\n')) { var p = s.TrimEnd('\r').Split('\t'); if (p.Length > 2) T[p[0]] = new[] { p[1], p[2] }; }
            if (Sec < 0) Sec = PlayerPrefs.GetInt("kut.dil", Application.systemLanguage == SystemLanguage.Turkish ? 1 : 0);
        }
        public static string Al(string k, params object[] v) { Yukle(); if (!T.TryGetValue(k, out var s)) return k; var o = s[Sec]; for (int i = 0; i + 1 < v.Length; i += 2) o = o.Replace("{" + v[i] + "}", v[i + 1].ToString()); return o; }
        public static void Degistir() { Yukle(); Sec = 1 - Sec; PlayerPrefs.SetInt("kut.dil", Sec); }
    }

    /// Yerin yüksekliği ve engeller. Konumlar web denemesindeki gibidir, çizerken x ters çevrilir.
    public static class Zemin
    {
        public static int N; public static float C, X0, Z0; public static float[] H; public static Vector3[] Engel; public static readonly List<Vector3> Buyuk = new();
        public static void Yukle()
        {
            if (H != null) return; var b = Resources.Load<TextAsset>("zemin").bytes; var f = new float[b.Length / 4]; Buffer.BlockCopy(b, 0, f, 0, b.Length); N = (int)f[0]; C = f[1]; X0 = f[2]; Z0 = f[3]; int m = (int)f[4]; H = new float[N * N]; Array.Copy(f, 5, H, 0, H.Length); Engel = new Vector3[m]; Buyuk.Clear();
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
            float h = Mathf.Max(Toprak(x, z), Mathf.Sqrt(x * x + (z - 2) * (z - 2)) < 4.5f ? .24f : 0), u = (z + 17.95f) / 3.9f; if (Mathf.Abs(x + .5f) < 1.55f && Mathf.Abs(u) < 1) h = Mathf.Max(h, .1f + .5f * (1 - u * u)); return h;
        }
        public static Vector3 Yer(float x, float y, float z) => new(-x, y, z);
        // çimen için: yükseklik ve eğim
        public static Texture2D YerDokusu()
        {
            var t = new Texture2D(N, N, TextureFormat.RGBAHalf, false, true) { wrapMode = TextureWrapMode.Clamp }; var c = new Color[N * N]; float A(int i, int j) => H[Mathf.Clamp(j, 0, N - 1) * N + Mathf.Clamp(i, 0, N - 1)];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) c[j * N + i] = new Color(A(i, j), -(A(i - 1, j) - A(i + 1, j)) / (2 * C), (A(i, j - 1) - A(i, j + 1)) / (2 * C), 1); t.SetPixels(c); t.Apply(false, false); return t;
        }
    }
}
