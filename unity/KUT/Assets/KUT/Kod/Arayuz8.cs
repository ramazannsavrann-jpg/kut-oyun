using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Savaş ekranının yerleşimi. Ölçüler 412 birim yükseklik üzerindendir; parmakla basılan hiçbir tuş 34 birimden küçük değildir.
    public partial class Arayuz
    {
        /// 0 eski, 1 yalnız sol küçük (kullanıcı bunu seçti), 2 iki taraf küçük, 3 iki taraf küçük ve duruma göre gizlenen
        public static int Duzen = 1; bool solK => Duzen > 0; bool sagK => Duzen > 1; Vector2 hOrta = new(-56, -54); float hOl = 1;
        // boyu değişen tuşun içindeki çerçeve ve simge payları aynı oranda küçülür
        static void Boyut(RectTransform r, float w, float h) { float k = w / Mathf.Max(1, r.sizeDelta.x); foreach (RectTransform c in r) if (c.anchorMin == Vector2.zero && c.anchorMax == Vector2.one) { c.offsetMin *= k; c.offsetMax *= k; } r.sizeDelta = new(w, h); }
        static void Koy(RectTransform r, float x, float y, float w, float h) { Boyut(r, w, h); var k = r.anchorMin; r.anchoredPosition = new(k.x > .9f ? -x : x, k.y > .9f ? -y : y); }
        void Koy(string ad, float x, float y, float w, float h) { if (hud.Find(ad) is RectTransform r) Koy(r, x, y, w, h); }
        RectTransform Kokte(RectTransform r) { while (r.parent != hud) r = (RectTransform)r.parent; return r; }
        void Yay(Tus t, float mx, float my, float yaricap, float aci, float b) { float a = aci * Mathf.Deg2Rad; Boyut(t.r, b, b); t.r.anchoredPosition = new(-(mx + Mathf.Cos(a) * yaricap - b / 2), my + Mathf.Sin(a) * yaricap - b / 2); t.t.fontSize = Mathf.RoundToInt(b * .36f); }
        void DuzenKur()
        {
            if (solK)
            {
                Koy("Ust", 8, 8, 196, 46); Koy("Seviye", 12, 12, 38, 38); Koy("SvYazi", 12, 11, 38, 38); sv.fontSize = 19; Koy(Kokte(can), 57, 14, 138, 15); Koy("CanYazi", 57, 14, 138, 15); canY.fontSize = 12; Koy(Kokte(xp), 57, 33, 138, 6); Koy(Kokte(uykuC), 57, 43, 138, 4); uykuY.gameObject.SetActive(false);
                Koy("Gorev", 8, 58, 196, 34); var gr = (RectTransform)hud.Find("Gorev"); Koy((RectTransform)gr.Find("OkZ"), 6, 0, 22, 22); gorevY.rectTransform.offsetMin = new(33, 1); gorevY.rectTransform.offsetMax = new(-4, -1); gorevY.fontSize = 12; gorevY.lineSpacing = .86f;
            }
            if (solK) { Boyut(kolDis, 104, 104); Boyut(kolIc, 46, 46); }
            if (!sagK) return; const float mx = 54, my = 56; Koy(vur.r, 14, 16, 80, 80); Yay(t1, mx, my, 74, -7, 50); Yay(t2, mx, my, 74, 36, 50); Yay(t3, mx, my, 74, 79, 48); Yay(tE[0], mx, my, 127, -5, 46); Yay(tE[1], mx, my, 127, 17.5f, 46); Yay(tE[2], mx, my, 127, 40, 46); Yay(iks, mx, my, 127, 62, 42); Yay(kac, mx, my, 127, 84, 44); potY.fontSize = 12;
            // hedef değiştirme düşmanın can çubuğunun yanına, otomatik av görevin yanına gider
            deg.r.anchorMin = deg.r.anchorMax = deg.r.pivot = new(.5f, 1); Boyut(deg.r, 34, 34); deg.r.anchoredPosition = new(-128, -9); frm.r.anchorMin = frm.r.anchorMax = frm.r.pivot = new(0, 1); Boyut(frm.r, 34, 34); frm.r.anchoredPosition = new(209, -58);
            hOl = .82f; hOrta = new(-(10 + 44 * hOl), -(8 + 44 * hOl)); foreach (var (ad, x, y) in new[] { ("Harita", 10f, 8f), ("HaritaKenar", 9.2f, 7.2f) }) { var r = (RectTransform)hud.Find(ad); r.localScale = Vector3.one * hOl; r.anchoredPosition = new(-x, -y); } ((RectTransform)hud.Find("Ben")).anchoredPosition = hOrta;
            int n = 0; foreach (var ad in new[] { "Menu", "CantaTus", "KameraTus", "MagazaTus" }) { if (hud.Find(ad) is not RectTransform r) continue; Koy(r, 91 + n % 2 * 38, 8 + n / 2 * 38, 34, 34); n++; } paraH.k.anchoredPosition = new(-10, -86); paraH.sa = -1;
        }
        // ---- takım: sınıf simgesi ve çevresinde can halkası ----
        class Halkali { public RectTransform r; public Image simge, can; public Text t; public string cls; } readonly List<Halkali> hal = new(); Sprite kalinHalka; RectTransform halE; const float HalB = 27;
        static Sprite KalinHalka() { const int n = 96; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = Mathf.Sqrt((x - 47.5f) * (x - 47.5f) + (y - 47.5f) * (y - 47.5f)); c[y * n + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Min(Mathf.Clamp01(47 - d), Mathf.Clamp01(d - 37)))); } t.SetPixels32(c); t.Apply(); return Sprite.Create(t, new(0, 0, n, n), new(.5f, .5f)); }
        void TakimHalka()
        {
            float X(int i) => 8 + i * (HalB + 1); if (!kalinHalka) kalinHalka = KalinHalka();
            if (!tkmB) { tkmB = Kose(hud, "TakimTus", new(0, 1), 8, 97, 108, 24); Dugme(tkmB, "", Kural.Renk("#1b5f5d", .92f), () => TakimAc(true), out tkmY); tkmY.fontSize = 12; halE = Kose(hud, "TakimArti", new(0, 1), 8, 97, HalB, HalB); var b = Boya(halE, Kural.Renk("#1b7a5a", .95f), daire, true); var bt = halE.gameObject.AddComponent<Button>(); bt.targetGraphic = b; bt.onClick.AddListener(() => TakimAc(true)); Yazi(Kutu(halE, "Y", Vector2.zero, Vector2.one, 0, 0, 0, 2), "+", 20, Mur); }
            int n = o.takim.Count; tkmB.gameObject.SetActive(n == 0); tkmY.text = Dil.Al("teamMake"); halE.gameObject.SetActive(n > 0 && n < Kut.Oyun.YoldasSay); halE.anchoredPosition = new(X(n), -97);
            while (hal.Count < Kut.Oyun.YoldasSay) { var r = Kose(hud, "TakimH", new(0, 1), X(hal.Count), 97, HalB, HalB); var z = Boya(r, new(.1f, .07f, .1f, .9f), daire, true); var bt = r.gameObject.AddComponent<Button>(); bt.targetGraphic = z; bt.onClick.AddListener(() => TakimAc(true)); var h = new Halkali { r = r, simge = Boya(Kutu(r, "S", Vector2.zero, Vector2.one, 4.5f, 4.5f, 4.5f, 4.5f), Color.white), can = Boya(Kutu(r, "C", Vector2.zero, Vector2.one, 0, 0, 0, 0), Color.white, kalinHalka), t = Yazi(Kutu(r, "T", Vector2.zero, Vector2.one, 0, 0, 0, 0), "", 14, Color.white, TextAnchor.MiddleCenter, null, true) }; h.can.type = Image.Type.Filled; h.can.fillMethod = Image.FillMethod.Radial360; h.can.fillOrigin = (int)Image.Origin360.Top; hal.Add(h); }
            for (int i = 0; i < hal.Count; i++) { var h = hal[i]; bool v = i < n; if (h.r.gameObject.activeSelf != v) h.r.gameObject.SetActive(v); if (!v) continue; var b = o.takim[i]; float k = b.hp / b.max; if (h.cls != b.cls.ad) { h.cls = b.cls.ad; h.simge.sprite = YetResim(h.cls + "1"); } h.can.fillAmount = b.olu ? 1 : k; h.can.color = b.olu ? new(.5f, .16f, .12f, 1) : Kural.Renk(k < .35f ? "#ff5a42" : k < .65f ? "#ffc23f" : "#7fe06a"); h.simge.color = b.olu ? new(.3f, .28f, .32f, 1) : o.Yanimda(b) ? Color.white : new(.45f, .42f, .46f, 1); h.t.text = b.olu ? Mathf.CeilToInt(9 - b.yatT).ToString() : ""; }
        }
        // ---- duruma göre gizleme: dövüşte dünya tuşları, dövüş yokken yetenekler çekilir ----
        readonly List<CanvasGroup> dunyaT = new(), dovusT = new(); float dovT = 9; CanvasGroup Grup(RectTransform r) { var g = r.GetComponent<CanvasGroup>(); return g ? g : r.gameObject.AddComponent<CanvasGroup>(); }
        void DuzenCiz(float dt)
        {
            if (Duzen < 3) return; var P = o.P; if (dovusT.Count == 0) { foreach (var ad in new[] { "CantaTus", "KameraTus", "MagazaTus", "koz", "akce", "Gorev" }) if (hud.Find(ad) is RectTransform r) dunyaT.Add(Grup(r)); dunyaT.Add(Grup(frm.r)); foreach (var t in new[] { t1, t2, t3, tE[0], tE[1], tE[2] }) { dovusT.Add(Grup(t.r)); if (t.isik) dovusT.Add(Grup(t.isik.rectTransform)); } }
            bool sv = P.savas || o.dusman.Any(m => !m.olu && m.hedef == P); dovT = sv ? 0 : dovT + dt; bool dov = dovT < 2.5f; void G(List<CanvasGroup> l, bool a) { foreach (var g in l) { g.alpha = Mathf.MoveTowards(g.alpha, a ? 1 : 0, dt * 5); g.blocksRaycasts = g.interactable = a; } } G(dunyaT, !dov); G(dovusT, dov);
        }
        /// Sınama: ekranın yüzde kaçını tuş ve panolar kaplıyor
        public float Kaplama()
        {
            const int N = 240; float W = hud.rect.width, H = hud.rect.height; int ny = Mathf.RoundToInt(N * H / W), say = 0; var dolu = new bool[N * ny]; var disi = new[] { "KameraAlani", "KameraAlani2", "YurumeAlani", "Sayilar", "Kan", "Oldu", "Bildirim", "GeriSay", "Isik", "Hiz", "Haber", "HedefOku", "Uzaklik", "GorevIsaret", "Ben" }; var ko = new Vector3[4];
            foreach (RectTransform r in hud) { if (!r.gameObject.activeInHierarchy || disi.Contains(r.name) || r.TryGetComponent<CanvasGroup>(out var cg) && cg.alpha < .05f) continue; r.GetWorldCorners(ko); Vector2 a = hud.InverseTransformPoint(ko[0]), b = hud.InverseTransformPoint(ko[2]); a -= hud.rect.min; b -= hud.rect.min; bool yuv = Mathf.Abs((b.x - a.x) - (b.y - a.y)) < 1; var m = (a + b) / 2; float q = (b.x - a.x) / 2; for (int j = 0; j < ny; j++) for (int i = 0; i < N; i++) { var p = new Vector2((i + .5f) * W / N, (j + .5f) * H / ny); if (p.x >= a.x && p.x <= b.x && p.y >= a.y && p.y <= b.y && (!yuv || (p - m).sqrMagnitude <= q * q)) dolu[j * N + i] = true; } }
            foreach (var d in dolu) if (d) say++; return 100f * say / dolu.Length;
        }
    }
}
