using System.Linq; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Dükkân penceresi: silah, zırh, takı ve iksir tek yerde
    public partial class Arayuz
    {
        RectTransform duk, dukIz, dukIk; Text dukB, dukP, dukAd, dukAc, dukAlY, dukKY, dukSY; Button dukAl, dukSat; readonly Image[] dukSek = new Image[4]; readonly Text[] dukSekY = new Text[4]; readonly Goz[] dukG = new Goz[24]; readonly Text[] dukF = new Text[24]; readonly Text[] dukSv = new Text[6]; int dukS, dukSec = -1; float dukT;
        static readonly int[][] DukYer = { new[] { 0 }, new[] { 1, 2, 3, 4 }, new[] { 5, 6, 7 }, new int[0] };
        void DukkanKur()
        {
            var dz = Kutu(kok, "Dukkan", new(1, 0), Vector2.one, -412, -60, -60, -60); duk = dz; var p = Kose(dz, "Ic", new(0, .5f), 0, 0, 412, 412); Boya(dz, Kural.Renk("#33202b", .98f), null, true); Kilim(p);
            for (int i = 0; i < 4; i++) { int s = i; dukSek[i] = Dugme(Kose(p, "Sekme", new(0, 1), 12 + i * 98, 18, 94, 38), "", Mor, () => { dukS = s; dukSec = -1; DukYaz(); }, out dukSekY[i]); dukSekY[i].fontSize = 16; }
            dukP = Yazi(Kose(p, "Para", new(0, 1), 16, 60, 380, 22), "", 16, Altin, TextAnchor.MiddleLeft); dukIz = Kose(p, "Izgara", new(0, 1), 0, 84, 412, 220);
            for (int i = 0; i < 6; i++) dukSv[i] = Yazi(Kose(dukIz, "Sv", new(0, 1), 14 + i * 64.5f, 0, 60, 16), "", 12, Mur, TextAnchor.MiddleCenter, yazi);
            for (int i = 0; i < 24; i++) { int n = i; dukG[i] = GozKur(dukIz, new(0, 1), 0, 0, 44, () => { dukSec = n; DukYaz(); }); dukF[i] = Yazi(Kose(dukIz, "F", new(0, 1), 0, 0, 62, 14), "", 11, Mur); }
            dukIk = Kose(p, "Iksir", new(0, 1), 0, 84, 412, 220); for (int i = 0; i < 2; i++) { int n = i == 0 ? 5 : 20; var r = SatirKur(dukIk, 10 + i * 72, 62, () => { if (o.IksirSatinAl(n)) DukYaz(); }); r.ikon.sprite = Simge("iks"); r.b.GetComponent<RectTransform>().sizeDelta = new(92, 48); r.b.GetComponentInChildren<Text>().fontSize = 17; r.sayi.enabled = false; dukR[i] = r; }
            dukAd = Yazi(Kose(p, "Ad", new(0, 1), 16, 297, 380, 20), "", 18, Mur, TextAnchor.MiddleLeft); dukAc = Yazi(Kose(p, "Ac", new(0, 1), 16, 317, 380, 38), "", 14, Mur, TextAnchor.UpperLeft, yazi);
            Dugme(Kose(p, "Kapat", new(0, 1), 12, 356, 122, 48), "", Mor, () => o.DukkanKapat(), out dukKY); dukSat = Dugme(Kose(p, "Sat", new(0, 1), 140, 356, 122, 48), "", Mor, () => { int a = 0, k = 0; foreach (var x in Kusam.Zayif(o.P)) { var b = Kusam.Bozum(x); a += b.akce; k += b.koz; o.P.bag.Remove(x); } o.P.akce += a; o.P.koz += k; if (a > 0) Ses("akce"); DukYaz(); }, out dukSY).GetComponent<Button>(); dukSY.fontSize = 14; dukAl = Dugme(Kose(p, "Al", new(0, 1), 268, 356, 132, 48), "", Kirmizi, DukAl, out dukAlY).GetComponent<Button>(); dukAlY.fontSize = 16; duk.gameObject.SetActive(false);
        }
        readonly Satir[] dukR = new Satir[2]; public void SinaDukkan(int s, int g) { dukS = s; dukSec = g; DukYaz(); } public void SinaAl() => DukAl();
        public void Dukkan(int i) { duk.gameObject.SetActive(i >= 0); if (o.evre != Kut.Oyun.Evre.Secim) hud.gameObject.SetActive(i < 0); if (i < 0) return; kolId = -99; dukS = i; dukSec = -1; DukYaz(); if (i == 0 && o.P.Bicakli) { dukSec = 0; DukYaz(); } }
        void DukAl() { if (dukSec < 0 || dukS > 2) return; var y = DukYer[dukS]; int s = y[dukSec / 6], t = dukSec % 6, r = o.SatinAl(s, t); DukYaz(); dukAd.color = r < 2 ? Acik : Kizil2; dukAd.text = Dil.Al(r switch { 0 => "shopWorn", 1 => "shopBag", 2 => "shopPoor", 3 => "shopLow", _ => "shopFull" }, "l", Kusam.Seviye[t]); }
        void DukYaz()
        {
            var P = o.P; var ad = new[] { "shopT0", "shopT1", "shopT2", "shopT3" }; for (int i = 0; i < 4; i++) { dukSek[i].color = i == dukS ? Altin : Mor; dukSekY[i].text = Dil.Al(ad[i]); dukSekY[i].color = i == dukS ? Kural.Renk("#2a1a24") : Mur; } dukP.text = Dil.Al("shopMoney", "g", P.akce); dukKY.text = Dil.Al("close"); var zy = Kusam.Zayif(P); int sf = zy.Sum(x => Kusam.Bozum(x).akce); dukSY.text = Dil.Al(sf > 0 ? "sellWeakS" : "sellNoneS", "g", sf); dukSat.interactable = sf > 0;
            bool ik = dukS == 3; dukIz.gameObject.SetActive(!ik); dukIk.gameObject.SetActive(ik); dukAl.gameObject.SetActive(!ik); dukAd.color = Mur; dukAd.text = dukAc.text = "";
            if (ik) { for (int i = 0; i < 2; i++) { int n = i == 0 ? 5 : 20, f = o.IksirFiyat(n); dukR[i].ad.text = Dil.Al("shopPot", "n", n); dukR[i].alt.text = Dil.Al("shopPotSub", "h", P.pot); dukR[i].b.GetComponentInChildren<Text>().text = f.ToString(); dukR[i].b.interactable = P.akce >= f; } return; }
            var y = DukYer[dukS]; float hb = y.Length > 3 ? 47 : 62, bo = y.Length > 3 ? 32 : y.Length > 1 ? 44 : 60;
            for (int i = 0; i < 6; i++) { dukSv[i].text = Dil.Al("lvShort", "l", Kusam.Seviye[i]); dukSv[i].color = P.lvl >= Kusam.Seviye[i] ? Acik : Kizil2; }
            for (int i = 0; i < 24; i++) { bool g = i / 6 < y.Length; dukG[i].r.gameObject.SetActive(g); dukF[i].gameObject.SetActive(g); if (!g) continue; int s = y[i / 6], t = i % 6, f = Kut.Oyun.Fiyat(s, t); float x = 14 + t * 64.5f, yy = 18 + i / 6 * hb; dukG[i].r.sizeDelta = new(bo, bo); dukG[i].r.anchoredPosition = new(x + (60 - bo) / 2, -yy); dukF[i].rectTransform.anchoredPosition = new(x - 1, -yy - bo); GozYaz(dukG[i], new Esya { s = s, t = t }, s, i == dukSec); if (P.lvl < Kusam.Seviye[t]) dukG[i].ikon.color = new(.8f, .76f, .82f, .85f); dukF[i].text = f.ToString("N0", tr); dukF[i].color = P.akce >= f ? Mur : Kizil2; }
            if (dukSec < 0) { dukAd.text = Dil.Al("shopPick"); dukAc.text = Dil.Al("shopTip"); dukAl.interactable = false; dukAlY.text = Dil.Al("shopBuy"); return; }
            { var e = new Esya { s = y[dukSec / 6], t = dukSec % 6 }; int f = Kut.Oyun.Fiyat(e.s, e.t), d = o.GucFarki(e); bool sv = P.lvl >= Kusam.Seviye[e.t]; dukAd.text = o.EsyaAdi(e); dukAc.text = string.Join(", ", Kusam.Satirlar(e).Select(q => Dil.Al("st." + q.k) + " +" + Deger(q.k, q.v))) + (sv ? $"   <color={(d < 0 ? "#ff8a78" : "#8df07a")}>{Dil.Al("cpDiff", "d", (d < 0 ? "" : "+") + d)}</color>" : $"   <color=#ff8a78>{Dil.Al("needLevel", "l", Kusam.Seviye[e.t])}</color>"); dukAl.interactable = sv && P.akce >= f; dukAlY.text = Dil.Al("shopBuyG", "g", f.ToString("N0", tr)); }
        }
        static readonly System.Globalization.NumberFormatInfo tr = new() { NumberGroupSeparator = ".", NumberDecimalDigits = 0 };
    }
}
