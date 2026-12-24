using System; using System.Collections.Generic; using System.IO; using System.IO.Compression; using System.Linq; using System.Security.Cryptography; using System.Text; using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Kut
{
    /// Kayıt yedeği. İlerleme tek bir metne sığar: kopyalanıp başka telefonda geri yüklenir. iPhone'da aynı metin iCloud'a da yazılır.
    public static class Yedek
    {
        [Serializable] class Veri { public List<string> k = new(), v = new(), ik = new(); public List<int> iv = new(); public long t; public int no; }
        const string Bas = "KUT1-"; static readonly byte[] Muhur = Encoding.UTF8.GetBytes("kut-kayit-muhru-1");
        static IEnumerable<string> Yazilar => Kural.Sira.Select(c => "kut." + c).Concat(new[] { "kut.kese", "kut.karakter", "kut.ad", "kut.takimAd", "kut.klan", "kut.klanUye" });
        static IEnumerable<string> Sayilar => new[] { "kut.ruya", "kut.yetSay" }.Concat(Kural.Turler.Where(q => q.Value.dev).Select(q => "kut.dev." + q.Key)).Concat(Kural.Sira.Select(c => "kut.teklif." + c));
        public static bool Bos => Kural.Sira.All(c => PlayerPrefs.GetString("kut." + c, "") == "");
        static byte[] Imza(byte[] b) { using var h = new HMACSHA256(Muhur); return h.ComputeHash(b).Take(8).ToArray(); }
        public static string Kod()
        {
            var d = new Veri { t = DateTimeOffset.UtcNow.ToUnixTimeSeconds(), no = Guncelleme.No }; foreach (var k in Yazilar) { var s = PlayerPrefs.GetString(k, ""); if (s != "") { d.k.Add(k); d.v.Add(s); } } foreach (var k in Sayilar) if (PlayerPrefs.HasKey(k)) { d.ik.Add(k); d.iv.Add(PlayerPrefs.GetInt(k)); }
            using var m = new MemoryStream(); using (var z = new GZipStream(m, System.IO.Compression.CompressionLevel.Optimal, true)) { var b = Encoding.UTF8.GetBytes(JsonUtility.ToJson(d)); z.Write(b, 0, b.Length); } var g = m.ToArray(); return Bas + Convert.ToBase64String(Imza(g).Concat(g).ToArray()).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }
        static Veri Coz(string kod)
        {
            try
            {
                kod = new string((kod ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray()); int i = kod.IndexOf(Bas, StringComparison.Ordinal); if (i < 0) return null; kod = kod[(i + Bas.Length)..].Replace('-', '+').Replace('_', '/'); kod += new string('=', (4 - kod.Length % 4) % 4); var h = Convert.FromBase64String(kod); if (h.Length < 20) return null; var g = h.Skip(8).ToArray(); if (!Imza(g).SequenceEqual(h.Take(8))) return null;
                using var z = new GZipStream(new MemoryStream(g), CompressionMode.Decompress); using var m = new MemoryStream(); z.CopyTo(m); return JsonUtility.FromJson<Veri>(Encoding.UTF8.GetString(m.ToArray()));
            }
            catch (Exception e) when (e is FormatException or InvalidDataException or IOException or ArgumentException) { return null; }
        }
        /// Kodun içinde ne var: sınıf ve seviye. Kod bozuksa null
        public static (string cls, int lvl)? Oku(string kod) { var d = Coz(kod); if (d == null) return null; (string, int) en = ("", 0); for (int i = 0; i < d.k.Count; i++) if (Kural.Siniflar.ContainsKey(d.k[i][4..])) { int l = JsonUtility.FromJson<Lv>(d.v[i])?.lvl ?? 0; if (l > en.Item2) en = (d.k[i][4..], l); } return en.Item2 > 0 ? en : null; }
        [Serializable] class Lv { public int lvl; }
        public static bool Yukle(string kod)
        {
            var d = Coz(kod); if (d == null || Oku(kod) == null) return false; var y = Yazilar.ToHashSet(); var s = Sayilar.ToHashSet(); foreach (var k in y) PlayerPrefs.DeleteKey(k); foreach (var k in s) PlayerPrefs.DeleteKey(k);
            for (int i = 0; i < d.k.Count; i++) if (y.Contains(d.k[i])) PlayerPrefs.SetString(d.k[i], d.v[i]); for (int i = 0; i < d.ik.Count; i++) if (s.Contains(d.ik[i])) PlayerPrefs.SetInt(d.ik[i], d.iv[i]); PlayerPrefs.Save(); Kese.Oku(); return true;
        }

        // ---- iCloud: yalnız iPhone ----
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void KutBulutYaz(string s); [DllImport("__Internal")] static extern string KutBulutOku();
        public static bool BulutVar => true;
#else
        static void KutBulutYaz(string s) { } static string KutBulutOku() => "";
        public static bool BulutVar => false;
#endif
        static float son = -999; public static void BulutaYaz(bool hemen = false) { if (!BulutVar || Bos || !hemen && Time.realtimeSinceStartup - son < 60) return; son = Time.realtimeSinceStartup; KutBulutYaz(Kod()); }
        /// Telefonda hiç kayıt yoksa (yeni telefon, silip yeniden kurma) buluttakini geri getirir; var olan kaydın üstüne asla yazmaz
        public static bool BuluttanGel() => BulutVar && Bos && Yukle(KutBulutOku());
    }
}
