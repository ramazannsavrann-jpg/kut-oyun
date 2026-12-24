using System; using System.Collections.Generic; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// "Kor Taş" görünümü: yuvarlak köşeli koyu taş panolar, köz ışıklı düğmeler. Parçaları araclar/kor_parca.py çizer (Resources/Kor).
    public partial class Arayuz
    {
        // ad: (kenar payı piksel, dışarı taşan ışık payı birim, ortası döşenir mi)
        static readonly Dictionary<string, (int k, float d, bool dose)> KorB = new() {
            { "pano", (125, 16, true) }, { "panoO", (125, 10, true) }, { "panoK", (71, 8, true) }, { "kart", (45, 2, false) }, { "d_koyu", (66, 10, false) }, { "d_sonuk", (66, 10, false) }, { "d_on", (66, 10, false) }, { "d_ana", (66, 10, false) }, { "d_yesil", (66, 10, false) }, { "d_bakir", (66, 10, false) },
            { "goz_z", (33, 1, false) }, { "goz_c", (33, 1, false) }, { "goz_s", (48, 5, false) }, { "maske", (36, 0, false) }, { "hap", (36, 1, false) }, { "bar_z", (33, 2, false) }, { "bar_d", (24, 0, false) } };
        static readonly Dictionary<string, Sprite> korS = new(); static readonly Color OnYazi = Kural.Renk("#2a0f04"), KozR = Kural.Renk("#ffe3a6");
        static Sprite Kor(string ad) { if (korS.TryGetValue(ad, out var s) && s) return s; var t = Resources.Load<Texture2D>("Kor/" + ad); if (!t) return null; t.wrapMode = TextureWrapMode.Clamp; int k = KorB.TryGetValue(ad, out var b) ? b.k : 0; return korS[ad] = Sprite.Create(t, new(0, 0, t.width, t.height), new(.5f, .5f), 300, 0, SpriteMeshType.FullRect, Vector4.one * k); }
        static void KorKoy(Image i, string ad) { i.sprite = Kor(ad); bool b = KorB.TryGetValue(ad, out var v); i.type = !b ? Image.Type.Simple : v.dose ? Image.Type.Tiled : Image.Type.Sliced; }
        /// Kutunun arkasına parça koyar; ışık ve gölge kutunun dışına taşar. dokun: arkasındaki dünyaya dokunuş geçmez.
        static Image Kap(RectTransform r, string ad, bool dokun = false) { if (dokun) Boya(r, Color.clear, null, true); float d = KorB.TryGetValue(ad, out var v) ? v.d : 0; var i = Boya(Kutu(r, "Kor", Vector2.zero, Vector2.one, -d, -d, -d, -d), Color.white); KorKoy(i, ad); i.transform.SetAsFirstSibling(); return i; }
        /// Yuvarlak parça: ışık payı boya oranla büyür
        static Image KapY(RectTransform r, string ad) { float d = r.sizeDelta.x * (ad == "y_cember" ? 8 / 96f : 8 / 64f); var i = Boya(Kutu(r, "Kor", Vector2.zero, Vector2.one, -d, -d, -d, -d), Color.white, Kor(ad)); i.transform.SetAsFirstSibling(); return i; }
        static string Tur(Color c) => c == Altin ? "d_on" : c == Kirmizi ? "d_ana" : c == Mor ? "d_koyu" : c == Koyu ? "d_sonuk" : c.g > c.r ? "d_yesil" : "d_bakir";
        /// Düğmenin rengini değiştirir (i: Dugme'nin verdiği resim)
        static void Renkle(Image i, Color c) { var g = i.transform.Find("Kor").GetComponent<Image>(); var s = Kor(Tur(c)); if (g.sprite != s) g.sprite = s; }
        /// Sağdaki panonun taş zemini
        static void PanoZemin(RectTransform p) => Kap(Kutu(p, "Zemin", Vector2.zero, Vector2.one, 4, 5, 4, 5), "pano", true);
        void Kapa(RectTransform p, float x, float y, Action f) { var r = Kose(p, "X", new(1, 1), x, y, 36, 36); Boya(r, Color.clear, null, true); var g = KapY(r, "y_koyu"); Boya(Kutu(r, "Ikon", Vector2.zero, Vector2.one, 7, 7, 7, 7), Mur, Kor("x")); var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = g; b.onClick.AddListener(() => { Ses("tik"); f(); }); }
        /// Dolan çubuk: yuvarlak uçlu, üstü parlak. Uçlar çubuğun yüksekliğine göre küçülür.
        static RectTransform Bar(RectTransform z, float h, Color c) { float m = Mathf.Max(1, 16 / h), p = 2 / m; var i = Boya(Kutu(z, "Kor", Vector2.zero, Vector2.one, -p, -p, -p, -p), Color.white); KorKoy(i, "bar_z"); i.pixelsPerUnitMultiplier = m; float ic = h > 9 ? 1.5f : .8f; var d = Kutu(z, "Dolu", Vector2.zero, Vector2.one, ic, ic, ic, ic); d.pivot = new(0, .5f); var q = Boya(d, c); KorKoy(q, "bar_d"); q.pixelsPerUnitMultiplier = Mathf.Max(1, 16 / Mathf.Max(1, h - 2 * ic)); return d; }
        /// Akçe ve köz: sağa yaslı iki küçük hap
        class Para { public RectTransform a, k; public Text ay, ky; public int sa = -1, sk = -1; }
        Para ParaKur(Transform u, Vector2 kose, float x, float y) { var p = new Para(); (RectTransform, Text) Hap(string ad) { var r = Kose(u, ad, kose, x, y, 60, 21); Kap(r, "hap"); Boya(Kose(r, "I", new(0, .5f), 5, 0, 13, 13), Color.white, Kor(ad)); return (r, Yazi(Kutu(r, "Y", Vector2.zero, Vector2.one, 21, 0, 8, 0), "", 14, KozR, TextAnchor.MiddleRight)); } (p.k, p.ky) = Hap("koz"); (p.a, p.ay) = Hap("akce"); return p; }
        void ParaYaz(Para p, int a, int k) { if (p.sa == a && p.sk == k) return; p.sa = a; p.sk = k; p.ay.text = a.ToString("N0", Dil.Sec == 1 ? tr : en); p.ky.text = k.ToString("N0", Dil.Sec == 1 ? tr : en); float w = Mathf.Ceil(p.ky.preferredWidth) + 31; p.k.sizeDelta = new(w, 21); p.a.sizeDelta = new(Mathf.Ceil(p.ay.preferredWidth) + 31, 21); p.a.anchoredPosition = p.k.anchoredPosition + new Vector2(-w - 6, 0); }
        static readonly System.Globalization.NumberFormatInfo en = new() { NumberGroupSeparator = ",", NumberDecimalDigits = 0 };
    }
}
