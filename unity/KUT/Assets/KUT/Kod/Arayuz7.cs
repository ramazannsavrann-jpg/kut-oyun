using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Küçük pencereler: birlikte avlanma teklifi, düşü geçme tuşu, kayıt yedeği
    public partial class Arayuz
    {
        // ---- teklif ----
        RectTransform tek; Text tekA, tekE, tekH; Image tekR;
        public void Teklif(Bot b)
        {
            if (b == null) { if (tek) tek.gameObject.SetActive(false); return; }
            if (!tek) { tek = Kose(hud, "Teklif", new(.5f, 0), -62, 44, 356, 104); Kap(tek, "pano", true); tekR = Boya(Kose(tek, "R", new(0, 1), 16, 18, 34, 34), Color.white); tekA = Yazi(Kose(tek, "A", new(0, 1), 60, 13, 282, 44), "", 16, Mur, TextAnchor.MiddleLeft, yazi); Dugme(Kose(tek, "H", new(0, 0), 12, 10, 162, 38), "", Mor, () => o.TeklifKapat(), out tekH); Dugme(Kose(tek, "E", new(1, 0), 12, 10, 162, 38), "", Kural.Renk("#1b7a5a"), () => o.TeklifKabul(), out tekE); tekH.fontSize = tekE.fontSize = 16; }
            tekR.sprite = Simge("w_" + b.cls.ad); tekA.text = $"<color=#ffcf7a>{b.ad}</color> · {Dil.Al("cls." + b.cls.ad)} · {Dil.Al("bot")}\n{Dil.Al("ask.team." + b.cls.ad)}"; tekH.text = Dil.Al("askLater"); tekE.text = Dil.Al("askYes"); tek.gameObject.SetActive(true);
        }
        // ---- düş ----
        RectTransform rgec; Text rgecY; void RuyaCiz() { if (o.ruya && !rgec) { rgec = Kose(hud, "DusGec", new(.5f, 0), 0, 14, 132, 38); Dugme(rgec, "", Mor, () => o.RuyaBitir(), out rgecY); rgecY.fontSize = 16; } if (rgec && rgec.gameObject.activeSelf != o.ruya) rgec.gameObject.SetActive(o.ruya); if (o.ruya) rgecY.text = Dil.Al("dreamSkip"); }

        // ---- kayıt yedeği ----
        RectTransform yed; Text yedB, yedA, yedK, yedY, yedX, yedD; bool yedOnay; string yedKod;
        public void YedekAc(bool v)
        {
            if (!yed && !v) return; if (!yed)
            {
                yed = Kutu(kok, "YedekEkran", Vector2.zero, Vector2.one, 0, -60, 0, -60); Boya(yed, new(.1f, .06f, .09f, .88f), null, true); var p = Kose(yed, "P", new(.5f, .5f), 0, 0, 520, 310); Kap(p, "pano", true); yedB = Yazi(Kose(p, "B", new(.5f, 1), 0, 18, 460, 36), "", 27, Mur, TextAnchor.MiddleCenter, baslik); yedA = Yazi(Kose(p, "A", new(.5f, 1), 0, 60, 480, 92), "", 16, Mur, TextAnchor.UpperCenter, yazi); yedD = Yazi(Kose(p, "D", new(.5f, 1), 0, 152, 480, 24), "", 15, Altin, TextAnchor.MiddleCenter, yazi);
                Dugme(Kose(p, "K", new(0, 0), 14, 72, 242, 50), "", Kural.Renk("#1b7a5a"), () => { o.Kaydet(); GUIUtility.systemCopyBuffer = Yedek.Kod(); yedOnay = false; YedekYaz(Dil.Al("bakCopied")); }, out yedK); Dugme(Kose(p, "Y", new(1, 0), 14, 72, 242, 50), "", Mor, YedekBas, out yedY); Dugme(Kose(p, "X", new(.5f, 0), 0, 14, 492, 50), "", Kirmizi, () => YedekAc(false), out yedX); yedK.fontSize = yedY.fontSize = 17;
            }
            yed.gameObject.SetActive(v); if (v) { yedOnay = false; yed.SetAsLastSibling(); YedekYaz(""); }
        }
        void YedekYaz(string s) { yedB.text = Dil.Al("bakTitle"); yedA.text = Dil.Al(Yedek.BulutVar ? "bakTextCloud" : "bakText"); yedK.text = Dil.Al("bakCopy"); yedK.transform.parent.gameObject.SetActive(!Yedek.Bos); yedY.text = Dil.Al(yedOnay ? "bakSure" : "bakPaste"); yedX.text = Dil.Al("close"); yedD.text = s; }
        // yükleme, telefondaki kaydın yerine geçtiği için iki basış ister
        void YedekBas()
        {
            if (yedOnay) { yedOnay = false; if (o.YedekYukle(yedKod)) { YedekAc(false); return; } YedekYaz(Dil.Al("bakBad")); return; }
            yedKod = GUIUtility.systemCopyBuffer; var v = Yedek.Oku(yedKod); if (v == null) { YedekYaz(Dil.Al("bakBad")); return; } yedOnay = true; YedekYaz(Dil.Al("bakFound", "c", Dil.Al("cls." + v.Value.cls), "l", v.Value.lvl) + (Yedek.Bos ? "" : " " + Dil.Al("bakLose")));
        }
        public void SinaYedek(int n) { if (n == 0) YedekAc(true); else if (n == 1) YedekBas(); else YedekAc(false); }
    }
}
