using System; using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Altın kesesi: koruma tılsımı ve premium. DENEME: altın bedava, gerçek ödeme yok. Gerçek mağazada kese ve saat sunucuda tutulacak.
    /// Silah, + seviyesi ve basma şansı satılmaz.
    public static class Kese
    {
        [Serializable] class Veri { public int altin, tal = 1, hafta, al; public long prem; public bool kul = true; public List<string> gor = new(); public string[] giy = { "", "", "" }; }
        static Veri v; static Veri V { get { if (v == null) { v = new Veri(); var s = PlayerPrefs.GetString("kut.kese", ""); if (s != "") JsonUtility.FromJsonOverwrite(s, v); } return v; } }
        static void Yaz() { PlayerPrefs.SetString("kut.kese", JsonUtility.ToJson(V)); PlayerPrefs.Save(); }
        public static void Oku() => v = null;
        /// Yalnız sınama: saati ileri alır
        public static long Kay; static long Simdi => DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Kay;
        public const int TalFiyat = 60, TalHafta = 5; public static readonly (int gun, int altin)[] Prem = { (15, 300), (30, 500) }; public static readonly int[] Paket = { 100, 550, 1200 }; public const float PremKat = 1.3f; public const int PremCanta = 12;
        public static int Altin => V.altin; public static int Tilsim => V.tal;
        /// Demircide tılsım kullanılsın mı
        public static bool Kullan { get => V.kul && V.tal > 0; set { V.kul = value; Yaz(); } }
        public static bool Premium => V.prem > Simdi; public static int PremGun => Premium ? (int)((V.prem - Simdi + 86399) / 86400) : 0; public static float Kat => Premium ? PremKat : 1;
        // hafta pazartesi başlar (1 Ocak 1970 perşembeydi)
        public static int HaftaKalan { get { int h = (int)((Simdi / 86400 + 3) / 7); if (V.hafta != h) { V.hafta = h; V.al = 0; } return TalHafta - V.al; } }
        public static void AltinVer(int n) { V.altin += n; Yaz(); } public static void TilsimVer(int n) { V.tal += n; if (n > 0 && V.tal == n) V.kul = true; Yaz(); }
        public static bool TilsimAl() { if (HaftaKalan < 1 || V.altin < TalFiyat) return false; V.altin -= TalFiyat; V.al++; TilsimVer(1); return true; }
        /// Görünüşler alınınca kalıcıdır; giy: 0 kostüm, 1 silah, 2 ışık
        public static bool Var(string id) => V.gor.Contains(id); public static string Giyili(int tur) => V.giy[tur]; public static void Giy(int tur, string id) { V.giy[tur] = id; Yaz(); }
        public static bool GorAl(Gorunus.Gor g) { if (Var(g.id) || V.altin < g.fiyat) return false; V.altin -= g.fiyat; V.gor.Add(g.id); V.giy[g.tur] = g.id; Yaz(); return true; }
        /// Açıkken alınırsa süre üstüne eklenir
        public static bool PremAl(int i) { var (gun, altin) = Prem[i]; if (V.altin < altin) return false; V.altin -= altin; V.prem = Math.Max(V.prem, Simdi) + gun * 86400L; Yaz(); return true; }
    }
}
