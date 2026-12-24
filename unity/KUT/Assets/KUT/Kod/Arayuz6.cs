using System.Linq; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Görünüş penceresi: kostüm, silah ve ışık solda kahramanın üstünde denenir, beğenilirse alınır
    public partial class Arayuz
    {
        class GKart { public RectTransform r; public Image resim, kenar; public Text t; } RectTransform gor; Text gorB, gorAd, gorAc, gorAlY, gorCikY, gorA; readonly Image[] gorSek = new Image[3]; readonly Text[] gorSekY = new Text[3]; readonly GKart[] gorK = new GKart[8]; Gorunus.Gor[] gorL = new Gorunus.Gor[0]; int gorS, gorSec = -1; bool gorOnay; float gorT; Button gorAl, gorCik;
        void GorKur()
        {
            gor = Kutu(kok, "Gorunus", Vector2.zero, Vector2.one, 0, 0, 0, 0); var sl = Kutu(gor, "Cevir", Vector2.zero, Vector2.one, 0, -60, 0, -60); Boya(sl, Color.clear, null, true); sl.gameObject.AddComponent<Dokun>().surukle = e => o.gorAci -= e.delta.x / Olcek * .011f; gorB = Yazi(Kose(gor, "Ipucu", new(0, 0), 18, 14, 330, 24), "", 15, Mur, TextAnchor.MiddleLeft, null, true);
            var dz = Kutu(gor, "Pano", new(1, 0), Vector2.one, -412, -60, -60, -60); var p = Kose(dz, "Ic", new(0, .5f), 0, 0, 412, 412); PanoZemin(p); Kapa(p, 13, 18, () => o.GorKapat());
            for (int i = 0; i < 3; i++) { int s = i; gorSek[i] = Dugme(Kose(p, "Sekme", new(0, 1), 14 + i * 116, 18, 110, 37), "", Mor, () => { gorS = s; gorSec = -1; for (int q = 0; q < 3; q++) Gorunus.Dene[q] = null; GorYaz(); }, out gorSekY[i]); gorSekY[i].fontSize = 16; }
            var h = Kose(p, "Altin", new(1, 1), 14, 60, 92, 23); Kap(h, "hap"); Boya(Kose(h, "I", new(0, .5f), 5, 0, 15, 15), Color.white, Kor("altin")); gorA = Yazi(Kutu(h, "Y", Vector2.zero, Vector2.one, 22, 0, 9, 0), "", 15, KozR, TextAnchor.MiddleRight);
            for (int i = 0; i < 8; i++) { int n = i; var k = gorK[i] = new GKart { r = Kose(p, "Kart", new(0, 1), 0, 0, 91, 98) }; var z = Kap(k.r, "goz_z", true); k.resim = Boya(Kutu(k.r, "Resim", Vector2.zero, Vector2.one, 4, 20, 4, 4), Color.white); k.resim.preserveAspect = true; k.t = Yazi(Kutu(k.r, "Y", Vector2.zero, new(1, 0), 2, 2, 2, -20), "", 13, KozR); k.kenar = Kap(k.r, "goz_c"); k.kenar.transform.SetAsLastSibling(); var b = k.r.gameObject.AddComponent<Button>(); b.targetGraphic = z; b.onClick.AddListener(() => { Ses("tik"); gorSec = n; gorOnay = false; Gorunus.Dene[gorS] = gorL[n].id; GorYaz(); }); }
            gorAd = Yazi(Kose(p, "Ad", new(0, 1), 16, 296, 380, 22), "", 18, Kural.Renk("#ffcf7a"), TextAnchor.MiddleLeft); gorAc = Yazi(Kose(p, "Ac", new(0, 1), 16, 318, 380, 34), "", 13, Mur, TextAnchor.UpperLeft, yazi);
            gorCik = Dugme(Kose(p, "Cik", new(0, 1), 14, 354, 164, 45), "", Mor, () => { Kese.Giy(gorS, ""); Gorunus.Dene[gorS] = null; gorSec = -1; GorYaz(); }, out gorCikY).GetComponent<Button>(); gorCikY.fontSize = 15; gorAl = Dugme(Kose(p, "Al", new(1, 1), 14, 354, 212, 45), "", Kirmizi, GorBas, out gorAlY).GetComponent<Button>(); gor.gameObject.SetActive(false);
        }
        public void Gor(bool v) { gor.gameObject.SetActive(v); if (o.evre != Kut.Oyun.Evre.Secim) hud.gameObject.SetActive(!v); if (!v) return; kolId = -99; gorS = 0; gorSec = -1; GorYaz(); }
        // altın harcayan düğme iki kez basılınca alır
        void GorBas()
        {
            if (gorSec < 0) return; var g = gorL[gorSec]; if (Kese.Var(g.id)) { Kese.Giy(g.tur, g.id); Ses("ors"); Gorunus.Dene[g.tur] = null; GorYaz(); return; } if (Kese.Altin < g.fiyat) { o.GorKapat(); MagazaAc(true); return; }
            if (!gorOnay) { gorOnay = true; gorT = Time.unscaledTime; GorYaz(); return; } gorOnay = false; if (Kese.GorAl(g)) { Ses("seviye"); Titre(60); Gorunus.Dene[g.tur] = null; } GorYaz();
        }
        void GorCiz() { if (gorOnay && gor.gameObject.activeSelf && Time.unscaledTime - gorT > 4) { gorOnay = false; GorYaz(); } }
        void GorYaz()
        {
            string c = o.P.cls.ad; gorL = Gorunus.Liste.Where(g => g.tur == gorS && (g.cls == null || g.cls == c)).ToArray(); gorB.text = Dil.Al("lookTurn"); gorA.text = Kese.Altin.ToString("N0", Dil.Sec == 1 ? tr : en); for (int i = 0; i < 3; i++) { gorSekY[i].text = Dil.Al("lookT" + i); Renkle(gorSek[i], i == gorS ? Altin : Mor); gorSekY[i].color = i == gorS ? OnYazi : Mur; }
            bool az = gorL.Length <= 3; float w = az ? 122 : 91, h = az ? 196 : gorL.Length <= 4 ? 130 : 98; int sut = az ? 3 : 4;
            for (int i = 0; i < 8; i++)
            {
                var k = gorK[i]; bool v = i < gorL.Length; k.r.gameObject.SetActive(v); if (!v) continue; var g = gorL[i]; bool va = Kese.Var(g.id), gi = Kese.Giyili(gorS) == g.id, s = i == gorSec; k.r.sizeDelta = new(w, h); k.r.anchoredPosition = new(14 + i % sut * (w + 6.6f), -(92 + i / sut * (h + 6))); var sp = Gorunus.Al<Texture2D>("i_" + (g.tur == 2 ? g.id + "_" + c : g.id)); k.resim.sprite = sp ? GorSp(sp) : null; k.t.text = gi ? Dil.Al("lookOn") : va ? Dil.Al("lookHave") : g.fiyat.ToString(); k.t.color = va ? Acik : KozR;
                KorKoy(k.kenar, s ? "goz_s" : "goz_c"); float d = s ? 5 : 1; k.kenar.rectTransform.offsetMin = new(-d, -d); k.kenar.rectTransform.offsetMax = new(d, d); k.kenar.color = s ? Kural.Renk("#fff4d8") : gi ? Acik : Kural.Renk("#6b4f45");
            }
            bool giy = Kese.Giyili(gorS) != "" && gorL.Any(g => g.id == Kese.Giyili(gorS)); gorCik.gameObject.SetActive(giy); gorCikY.text = Dil.Al("lookOff"); gorAl.gameObject.SetActive(gorSec >= 0);
            if (gorSec < 0) { gorAd.text = Dil.Al(gorL.Length > 0 ? "lookPick" : "lookNone"); gorAc.text = Dil.Al(gorL.Length > 0 ? "lookTip" + gorS : "lookNoneSub"); return; }
            { var g = gorL[gorSec]; bool va = Kese.Var(g.id); gorAd.text = Dil.Al("g." + g.id); gorAc.text = Dil.Al("lookTip" + gorS); gorAl.interactable = !(va && Kese.Giyili(gorS) == g.id); gorAlY.text = va ? Dil.Al(gorAl.interactable ? "equip" : "lookOn") : Kese.Altin < g.fiyat ? Dil.Al("goldGet") : gorOnay ? Dil.Al("buySure") : Dil.Al("goldBuy", "g", g.fiyat); }
        }
        readonly System.Collections.Generic.Dictionary<Texture2D, Sprite> gorSpr = new(); Sprite GorSp(Texture2D t) => gorSpr.TryGetValue(t, out var s) && s ? s : gorSpr[t] = Sprite.Create(t, new(0, 0, t.width, t.height), new(.5f, .5f));
        public void SinaGor(int sekme, int kart, int bas = 0) { gorS = sekme; gorSec = -1; for (int q = 0; q < 3; q++) Gorunus.Dene[q] = null; GorYaz(); if (kart >= 0) { gorSec = kart; Gorunus.Dene[gorS] = gorL[kart].id; GorYaz(); } for (int i = 0; i < bas; i++) GorBas(); }
    }
}
