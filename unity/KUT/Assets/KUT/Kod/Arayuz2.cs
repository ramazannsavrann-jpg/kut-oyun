using System.Collections.Generic; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Büyük harita, demirci, iksirci, soru penceresi ve güncelleme şeridi
    public partial class Arayuz
    {
        // ---- büyük harita ----
        RectTransform buyuk, bAlan, bBen, bGorev; Text bB, bA, bK; readonly List<(Text t, string k)> yerAd = new(); readonly GameObject[] bKat = new GameObject[2]; RawImage bRes; Button bGec; Text bGecY;
        static Vector2 HaritaYeri(float x, float z) => new(x / 92 * 372, -z / 92 * 372);
        void BuyukHaritaKur()
        {
            buyuk = Kutu(kok, "BuyukHarita", Vector2.zero, Vector2.one, 0, -60, 0, -60); Boya(buyuk, new(.1f, .06f, .09f, .8f), null, true); bB = Yazi(Kose(buyuk, "B", new(.5f, .5f), 0, 226, 380, 44), "", 34, Mur, TextAnchor.MiddleCenter, baslik, true); var c = Kose(buyuk, "Cerceve", new(.5f, .5f), 0, 0, 384, 384); Boya(c, Kenar); bAlan = Kose(c, "Resim", new(.5f, .5f), 0, 0, 372, 372); bAlan.gameObject.AddComponent<RectMask2D>(); var rr = Kutu(bAlan, "Doku", Vector2.zero, Vector2.one, 0, 0, 0, 0); rr.localScale = new(1, -1, 1); var r = rr.gameObject.AddComponent<RawImage>(); bRes = r; r.raycastTarget = false; float L = (Zemin.N - 1) * Zemin.C; r.uvRect = new((-46 - Zemin.X0) / L, (-46 - Zemin.Z0) / L, 92 / L, 92 / L);
            for (int d = 0; d < 2; d++)
            {
                var kat = Kutu(bAlan, "Kat" + d, Vector2.zero, Vector2.one, 0, 0, 0, 0); bKat[d] = kat.gameObject; foreach (var v in Kural.Diyarlar[d].damarlar) { var p = HaritaYeri(v.x, v.y); Boya(Kose(kat, "Damar", new(.5f, .5f), p.x, p.y, 8, 8), Kural.Renk("#ff9a3a"), daire); }
                foreach (var (k, x, z, renk) in Kural.Diyarlar[d].yerler) { var p = HaritaYeri(x, z); var n = Kose(kat, k, new(.5f, .5f), p.x, p.y, 12, 12); Boya(n, Kural.Renk(renk), daire); Boya(Kutu(n, "k", Vector2.zero, Vector2.one, -1, -1, -1, -1), Koyu, halka); var t = Yazi(Kose(kat, k + "Y", new(.5f, .5f), p.x, p.y + 16, 150, 20), "", 15, Mur, TextAnchor.MiddleCenter, null, true); yerAd.Add((t, k)); }
            }
            bGorev = Kose(bAlan, "Gorev", new(.5f, .5f), 0, 0, 34, 34); Boya(bGorev, Kural.Renk("#ffd23f"), halka); bBen = Kose(bAlan, "Ben", new(.5f, .5f), 0, 0, 24, 24); Boya(bBen, Color.white, Simge("ok")); bA = Yazi(Kose(buyuk, "A", new(.5f, .5f), 0, -214, 380, 24), "", 16, Kural.Renk("#ffe28a"), TextAnchor.MiddleCenter, null, true); Dugme(Kose(buyuk, "Kapat", new(.5f, .5f), 0, -262, 200, 50), "", Kirmizi, () => HaritaAc(false), out bK); bGec = Dugme(Kose(buyuk, "Gec", new(.5f, .5f), 0, -320, 300, 50), "", Mor, () => { if (!o.GecebilirMi) return; HaritaAc(false); o.Gec(1 - Zemin.No); }, out bGecY).GetComponent<Button>(); buyuk.gameObject.SetActive(false);
        }
        public void HaritaAc(bool v) { buyuk.gameObject.SetActive(v); if (!v) return; bB.text = Dil.Al(Kural.D.ad); bRes.texture = o.HaritaResmi; for (int i = 0; i < 2; i++) bKat[i].SetActive(i == Zemin.No); bGec.gameObject.SetActive(o.KapiAcik); bA.text = Dil.Al("mapQuest"); bK.text = Dil.Al("close"); foreach (var (t, k) in yerAd) t.text = Dil.Al(k); }
        void BuyukHaritaCiz(Oyun.Kahraman P) { if (!buyuk.gameObject.activeSelf) return; bGec.interactable = o.GecebilirMi; bGecY.text = Dil.Al(o.GecebilirMi ? "land." + (1 - Zemin.No) + "g" : "goBusy"); bBen.anchoredPosition = HaritaYeri(P.x, P.z); bBen.localRotation = Quaternion.Euler(0, 0, P.rot * Mathf.Rad2Deg); var y = o.GorevYer(); bGorev.gameObject.SetActive(y != null); if (y != null) { bGorev.anchoredPosition = HaritaYeri(y.Value.x, y.Value.z); bGorev.localScale = Vector3.one * (1 + .15f * Mathf.Sin(o.Gecen * 5)); } }

        // ---- demirci ----
        RectTransform dem, konB, soru, rit, ritH; Text dB, dS, dM, dK, dV, konY, soB, soS, soC, ritY; Button dVb, konD; InputField soY; int durum, vurus, ek; float ritT, bekle; bool kilit;
        void ObaKur()
        {
            konB = Kose(hud, "Konus", new(.5f, 0), 0, 292, 230, 50); konD = Dugme(konB, "", Kirmizi, () => { if (o.DemirciYakin) o.OrsAc(); else if (o.SifaciYakin) o.IksirAl(); else o.Gec(1 - Zemin.No); }, out konY).GetComponent<Button>(); konB.gameObject.SetActive(false);
            dem = Kutu(kok, "Demirci", Vector2.zero, new(1, 0), 0, -60, 0, -388); Boya(dem, Kural.Renk("#33202b", .98f), null, true); Kilim(dem); dB = Yazi(Kose(dem, "B", new(0, 1), 16, 74, 380, 40), "", 28, Mur, TextAnchor.MiddleLeft, baslik); dS = Yazi(Kose(dem, "S", new(0, 1), 16, 114, 130, 60), "", 50, Altin, TextAnchor.MiddleLeft, baslik); dM = Yazi(Kose(dem, "M", new(0, 1), 16, 176, 380, 140), "", 16, Mur, TextAnchor.UpperLeft, yazi);
            Dugme(Kose(dem, "Kapat", new(0, 1), 16, 326, 184, 52), "", Mor, () => o.OrsKapat(), out dK); var v = Kose(dem, "Vur", new(1, 1), 16, 326, 184, 52); dVb = Dugme(v, "", Kirmizi, () => { if (durum == 2) OrsYaz(); else if (o.OrsOde()) { durum = 1; vurus = ek = 0; ritT = 0; kilit = false; rit.gameObject.SetActive(true); dB.text = Dil.Al("threeHits"); dM.text = ""; dS.text = ""; ritY.text = Dil.Al("hit"); } }, out dV).GetComponent<Button>();
            rit = Kutu(dem, "Ritim", Vector2.zero, Vector2.one, 16, 76, 16, 122); Boya(rit, Kural.Renk("#241620"), null, true); var d = rit.gameObject.AddComponent<Dokun>(); d.bas = _ => Vurdu(Mathf.Max(0, 1 - Mathf.Abs(RitOlcek - 1) * 1.5f)); var hc = Kose(rit, "Hedef", new(.5f, .5f), 0, 0, 84, 84); Boya(hc, new(1, .69f, .29f, .25f), daire); Boya(Kutu(hc, "k", Vector2.zero, Vector2.one, 0, 0, 0, 0), Mur, halka); ritH = Kose(rit, "Halka", new(.5f, .5f), 0, 0, 84, 84); Boya(ritH, Kural.Renk("#ff8a26"), halka); ritY = Yazi(Kutu(rit, "Y", Vector2.zero, Vector2.one, 0, 0, 0, 0), "", 22, Mur, TextAnchor.MiddleCenter, null, true); dem.gameObject.SetActive(false);
            soru = Kutu(kok, "Soru", new(0, .5f), new(1, .5f), 12, -110, 12, -130); Boya(soru, Kural.Renk("#33202b", .98f), null, true); Kilim(soru); soB = Yazi(Kose(soru, "B", new(.5f, 1), 0, 24, 360, 34), "", 26, Altin, TextAnchor.MiddleCenter, baslik); soS = Yazi(Kose(soru, "S", new(.5f, 1), 0, 62, 356, 50), "", 19, Mur); var a = Kose(soru, "Cevap", new(.5f, 1), 0, 118, 352, 48); Boya(a, Kural.Renk("#241620"), null, true); var at = Yazi(Kutu(a, "Y", Vector2.zero, Vector2.one, 12, 4, 8, 4), "", 18, Mur, TextAnchor.MiddleLeft); at.supportRichText = false; soY = a.gameObject.AddComponent<InputField>(); soY.textComponent = at; soY.characterLimit = 40; Dugme(Kose(soru, "Gonder", new(.5f, 1), 0, 176, 352, 50), "", Kirmizi, () => o.Cevapla(soY.text), out soC); soru.gameObject.SetActive(false);
        }
        static void Kilim(RectTransform p) { var k = Kutu(p, "Kilim", new(0, 1), Vector2.one, 0, -12, 0, 0).gameObject.AddComponent<RawImage>(); k.texture = Resources.Load<Texture2D>("Simge/kilim"); k.uvRect = new(0, 0, 412 / 42f, 1); k.raycastTarget = false; }
        public void Demirci(bool v) { dem.gameObject.SetActive(v); if (o.evre != Kut.Oyun.Evre.Secim) hud.gameObject.SetActive(!v); if (v) OrsYaz(); }
        string Yuzde(int n) => Dil.Sec == 1 ? "%" + n : n + "%";
        void OrsYaz() { var P = o.P; var e = o.OrsEsya; var b = o.OrsBedel; durum = 0; rit.gameObject.SetActive(false); for (int i = 0; i < 8; i++) GozYaz(orsG[i], P.eq[i], i, i == e.s); dB.text = e.s == 0 && P.kor > 0 ? Dil.Al("ashen", "w", o.EsyaAdi(e)) : o.EsyaAdi(e); dK.text = Dil.Al("back"); if (e.p > 8) { dS.text = "+9"; dM.text = Dil.Al(e.s > 0 ? "maxedItem" : "maxed"); dVb.gameObject.SetActive(false); return; } dVb.gameObject.SetActive(true); dVb.interactable = o.OrsYeter; dS.text = Yuzde(o.OrsSans); dV.text = Dil.Al(o.OrsYeter ? "place" : "short"); dM.text = Dil.Al("chance", "p", e.p + 1) + ". " + Dil.Al("chanceTip", "m", Yuzde(15)) + "\n" + (e.p >= 4 ? e.s > 0 ? Dil.Al("burnRuleItem", "p", e.p >> 1) : Dil.Al("burnRule", "p", e.p >> 1, "d", Yuzde(8), "c", Yuzde(4)) : Dil.Al("safeRule")) + "\n" + Dil.Al("price", "g", b.akce, "k", b.koz, "G", P.akce, "K", P.koz); }
        float RitOlcek => 2.7f - 2.3f * (ritT / .95f);
        void Vurdu(float q) { if (durum != 1 || kilit || vurus > 2) return; kilit = true; bekle = .42f; int p = q > .88f ? 5 : q > .6f ? 3 : q > .3f ? 1 : 0; ek += p; o.OrsVur(q); ritY.text = Dil.Al(p == 5 ? "perfect" : p == 3 ? "good" : p > 0 ? "ok" : "miss"); vurus++; }
        void OrsCiz(float dt)
        {
            if (!dem.gameObject.activeSelf || durum != 1) return; dV.text = ""; dVb.interactable = false; if (kilit) { if ((bekle -= dt) > 0) return; if (vurus < 3) { kilit = false; ritT = 0; ritY.text = Dil.Al("hit"); return; } var es = o.OrsEsya; int e = es.p, s = o.OrsSonuc(ek); for (int i = 0; i < 8; i++) GozYaz(orsG[i], o.P.eq[i], i, i == es.s); durum = 2; rit.gameObject.SetActive(false); dVb.interactable = true; dV.text = Dil.Al("again"); dB.text = s > 0 ? Dil.Al("success", "p", es.p) : Dil.Al(s < 0 ? es.s > 0 ? "itemBurned" : "weaponBurned" : "noLuck"); dM.text = s > 0 ? Dil.Al("successSub") : s < 0 ? (es.s > 0 ? Dil.Al("itemBurnedSub", "o", e, "p", es.p) : Dil.Al("burnedSub", "o", e, "p", es.p, "k", o.P.kor)) : Dil.Al("noLuckSub"); return; }
            ritT += dt; ritH.localScale = Vector3.one * Mathf.Max(.2f, RitOlcek); if (ritT > .95f) Vurdu(0);
        }
        void ObaCiz() { bool d = o.DemirciYakin, s = o.SifaciYakin, g = o.KapiYakin; if (konB.gameObject.activeSelf != (d || s || g)) konB.gameObject.SetActive(d || s || g); if (d) { konY.text = Dil.Al("talkSmith"); konD.interactable = true; } else if (s) { konY.text = Dil.Al("buy5", "g", o.IksirBedel); konD.interactable = o.P.akce >= o.IksirBedel; } else if (g) { konY.text = Dil.Al(o.KapiAcik ? "land." + (1 - Zemin.No) + "g" : "gateShut"); konD.interactable = o.KapiAcik; } OrsCiz(Application.isPlaying ? Time.deltaTime : 1 / 30f); }
        public void Soru(string s) { soru.gameObject.SetActive(s != null); if (s == null) return; soB.text = Dil.Al("mob.konco"); soS.text = s; soC.text = Dil.Al("reply"); soY.text = ""; kolId = -99; }

        // ---- güncelleme ----
        Guncelleme guncel; RectTransform gun; Text guB, guA, guD; Button guDb;
        void GuncelKur()
        {
            guncel = tuval.gameObject.AddComponent<Guncelleme>(); gun = Kutu(secim, "Guncelleme", new(0, 1), Vector2.one, 12, -178, 12, 104); Boya(gun, Kural.Renk("#1b5f5d", .96f), null, true); guB = Yazi(Kutu(gun, "B", new(0, .5f), Vector2.one, 12, -2, 128, 6), "", 19, Mur, TextAnchor.MiddleLeft); guA = Yazi(Kutu(gun, "A", Vector2.zero, new(1, .5f), 12, 6, 128, 0), "", 14, Mur, TextAnchor.MiddleLeft, yazi); guDb = Dugme(Kose(gun, "Dugme", new(1, .5f), 10, 0, 112, 50), "", Kirmizi, () => guncel.Bas(), out guD).GetComponent<Button>(); gun.gameObject.SetActive(false);
        }
        void GuncelCiz() { bool v = guncel.Var; if (gun.gameObject.activeSelf != v) gun.gameObject.SetActive(v); if (!v || !secim.gameObject.activeSelf) return; guB.text = Dil.Al("upNew", "v", guncel.Yeni.surum); guA.text = guncel.Hata ? Dil.Al("upFail") : string.IsNullOrEmpty(guncel.Not) ? Dil.Al("upSize", "m", guncel.Yeni.mb) : guncel.Not; guD.text = guncel.Iniyor ? Dil.Al("upDown", "p", guncel.Yuzde) : Dil.Al(guncel.Hazir ? "upReady" : "upBtn"); guD.fontSize = guncel.Iniyor ? 14 : 17; guDb.interactable = !guncel.Iniyor; }
        public void SinaGuncel() { guncel.Yeni = new Guncelleme.Bilgi { no = 99, surum = "0.1.99", mb = 38, tr = "Deneme notu", en = "Test note" }; gun.gameObject.SetActive(true); GuncelCiz(); }
    }
}
