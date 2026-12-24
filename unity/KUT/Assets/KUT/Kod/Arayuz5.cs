using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Altın mağazası: koruma tılsımı, premium ve deneme altını
    public partial class Arayuz
    {
        class Kart { public Text ad, ac, dy; public Button b; } RectTransform mag; Text magB, magN, magA; readonly Kart[] magK = new Kart[6]; int magOnay = -1; float magT; RectTransform magG; Text magGY; Button orsK; Text orsKY;
        static readonly string[] MagSimge = { "tilsim", "tac", "tac", "altin", "altin", "altin" };
        void MagazaTus() { var r = Kose(hud, "MagazaTus", new(1, 1), 35, 107, 42, 42); Boya(r, Color.clear, null, true); var g = KapY(r, "y_koyu"); Boya(Kutu(r, "Ikon", Vector2.zero, Vector2.one, 7, 7, 7, 7), Color.white, Kor("kese")); var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = g; b.onClick.AddListener(() => { Ses("tik"); MagazaAc(true); }); }
        public void MagazaAc(bool v)
        {
            if (!mag)
            {
                mag = Kutu(kok, "MagazaEkran", Vector2.zero, Vector2.one, 0, -60, 0, -60); Boya(mag, new(.1f, .06f, .09f, .84f), null, true); var p = Kose(mag, "P", new(.5f, .5f), 0, 0, 724, 392); Kap(p, "pano", true); magB = Yazi(Kose(p, "B", new(0, 1), 20, 14, 300, 40), "", 28, Mur, TextAnchor.MiddleLeft, baslik); Kapa(p, 14, 15, () => MagazaAc(false)); magG = Kose(p, "Gor", new(1, 1), 172, 15, 190, 36); Dugme(magG, "", Kural.Renk("#1b7a5a"), () => { MagazaAc(false); o.GorAc(); }, out magGY); magGY.fontSize = 16;
                var h = Kose(p, "Altin", new(1, 1), 62, 21, 96, 25); Kap(h, "hap"); Boya(Kose(h, "I", new(0, .5f), 5, 0, 17, 17), Color.white, Kor("altin")); magA = Yazi(Kutu(h, "Y", Vector2.zero, Vector2.one, 24, 0, 10, 0), "", 16, KozR, TextAnchor.MiddleRight);
                for (int i = 0; i < 6; i++)
                {
                    int n = i; bool ust = i < 3; var r = Kose(p, "Kart", new(0, 1), 16 + i % 3 * 233, ust ? 62 : 268, 226, ust ? 198 : 76); Kap(r, "kart"); var k = magK[i] = new Kart(); float b = ust ? 46 : 40; Boya(Kose(r, "I", new(0, 1), 11, ust ? 9 : 18, b, b), Color.white, Kor(MagSimge[i]));
                    if (ust) { k.ad = Yazi(Kose(r, "Ad", new(0, 1), 66, 9, 152, 46), "", 18, Kural.Renk("#ffcf7a"), TextAnchor.MiddleLeft); k.ac = Yazi(Kose(r, "Ac", new(0, 1), 12, 60, 204, 88), "", 13, Mur, TextAnchor.UpperLeft, yazi); } else k.ad = Yazi(Kose(r, "Ad", new(0, 1), 58, 18, 56, 40), "", 20, KozR, TextAnchor.MiddleLeft);
                    k.b = Dugme(ust ? Kose(r, "D", new(.5f, 0), 0, 9, 206, 40) : Kose(r, "D", new(1, .5f), 9, 0, 104, 44), "", ust ? Kirmizi : Kural.Renk("#1b7a5a"), () => MagBas(n), out k.dy).GetComponent<Button>(); k.dy.fontSize = ust ? 16 : 14;
                }
                magN = Yazi(Kose(p, "Not", new(.5f, 0), 0, 9, 690, 34), "", 13, Kural.Renk("#d9c4b4"), TextAnchor.MiddleCenter, yazi);
            }
            mag.gameObject.SetActive(v); magOnay = -1; if (v) { kolId = -99; o.kol = Vector2.zero; mag.SetAsLastSibling(); MagYaz(); } else if (o.ors && durum == 0) OrsYaz();
        }
        // altın harcayan düğme iki kez basılınca alır, yanlışlıkla gitmesin
        void MagBas(int i)
        {
            if (i > 2) { Kese.AltinVer(Kese.Paket[i - 3]); Ses("akce"); magOnay = -1; MagYaz(); return; }
            if (magOnay != i) { magOnay = i; magT = Time.unscaledTime; MagYaz(); return; }
            magOnay = -1; if (i == 0 ? Kese.TilsimAl() : Kese.PremAl(i - 1)) { Ses("seviye"); if (i > 0) o.Yenile(); } MagYaz();
        }
        void MagazaCiz() { if (mag && mag.gameObject.activeSelf && magOnay >= 0 && Time.unscaledTime - magT > 4) { magOnay = -1; MagYaz(); } }
        void MagYaz()
        {
            magB.text = Dil.Al("store"); magGY.text = Dil.Al("looks"); magG.gameObject.SetActive(!o.ors); magA.text = Kese.Altin.ToString("N0", Dil.Sec == 1 ? tr : en); magN.text = Dil.Al("storeNote"); int hk = Kese.HaftaKalan;
            for (int i = 0; i < 6; i++)
            {
                var k = magK[i]; if (i > 2) { k.ad.text = Kese.Paket[i - 3].ToString("N0", Dil.Sec == 1 ? tr : en); k.dy.text = Dil.Al("goldTry"); continue; }
                int f = i == 0 ? Kese.TalFiyat : Kese.Prem[i - 1].altin; bool yeter = Kese.Altin >= f, hak = i > 0 || hk > 0; k.ad.text = i == 0 ? Dil.Al("charm") : Dil.Al("premN", "d", Kese.Prem[i - 1].gun); k.ac.text = i == 0 ? Dil.Al("charmSub", "n", hk, "h", Kese.Tilsim) : Dil.Al("premAc", "p", Yuzde(Mathf.RoundToInt((Kese.PremKat - 1) * 100)), "b", Kese.PremCanta) + (Kese.Premium ? $"\n<color=#8df07a>{Dil.Al("premLeft", "d", Kese.PremGun)}</color>" : "");
                k.b.interactable = yeter && hak; k.dy.text = !hak ? Dil.Al("charmWeek") : !yeter ? Dil.Al("goldShort", "g", f) : magOnay == i ? Dil.Al("buySure") : Dil.Al("goldBuy", "g", f);
            }
        }
        // demircide tılsım düğmesi
        void OrsKoruKur() { orsK = Dugme(Kose(dem, "Koru", new(0, 1), 16, 274, 380, 42), "", Mor, () => { if (Kese.Tilsim < 1) MagazaAc(true); else { Kese.Kullan = !Kese.Kullan; OrsYaz(); } }, out orsKY).GetComponent<Button>(); orsKY.fontSize = 16; Boya(Kose(orsK.transform, "I", new(0, .5f), 12, 0, 28, 28), Color.white, Kor("tilsim")); }
        void OrsKoruYaz(bool goster) { orsK.gameObject.SetActive(goster); if (!goster) return; int h = Kese.Tilsim; Renkle(orsK.GetComponent<Image>(), h < 1 ? Kural.Renk("#8a4a1c") : Kese.Kullan ? Kural.Renk("#1b7a5a") : Mor); orsKY.text = Dil.Al(h < 1 ? "charmGet" : Kese.Kullan ? "charmOn" : "charmOff", "h", h); }
        public void SinaMagaza(int i) => MagBas(i); public void SinaSayfa() { canS = 1 - canS; KahYaz(); }
    }
}
