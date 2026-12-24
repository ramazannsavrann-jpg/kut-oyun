using System; using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEngine.UI;

namespace Kut
{
    /// Kahraman ekranı: üstte adam ve sekiz kuşam yeri, altta çanta, güç ve yetenek sekmeleri
    public partial class Arayuz
    {
        class Goz { public RectTransform r; public Image kenar, ikon, zemin, yeni, isik; public bool sec; public Text p; public Button b; }
        class Satir { public RectTransform r; public Image ikon; public Text ad, alt, sayi; public Button b; }
        RectTransform kah, kAlt, kCanta, kGuc, kBec, kNokta, kTus; readonly Image[] sek = new Image[3]; readonly Text[] sekY = new Text[3]; readonly Image[] sekN = new Image[3], sekI = new Image[3]; Text kDolu, kAd, kGucY, kSv, cB, cAd, cAc, cSol, cSag, gB, gOz, gOn, beB, bOn; Button cSolB, cSagB, gOnB, bOnB; readonly Goz[] kus = new Goz[8], can2 = new Goz[Kusam.CantaBoy], orsG = new Goz[8]; readonly Satir[] guc = new Satir[4], bec = new Satir[6]; readonly Satir[] yol = new Satir[2]; int sekme; int sec = -1; bool secUst;
        static readonly Color Acik = Kural.Renk("#8df07a"), Kizil2 = Kural.Renk("#ff8a78");
        Goz GozKur(Transform u, Vector2 k, float x, float y, float b, Action bas) { var g = new Goz { r = Kose(u, "Goz", k, x, y, b, b) }; g.isik = Boya(Kutu(g.r, "Isik", Vector2.zero, Vector2.one, 1, 1, 1, 1), Color.clear, Kor("goz_i")); float p = b * .2f; g.ikon = Boya(Kutu(g.r, "Ikon", Vector2.zero, Vector2.one, p, p, p, p), Mur); g.kenar = Kap(g.r, "goz_c"); g.kenar.transform.SetAsLastSibling(); g.kenar.name = "Kenar"; g.zemin = Kap(g.r, "goz_z", true); g.p = Yazi(Kutu(g.r, "Arti", Vector2.zero, Vector2.one, 2, 1, 4, 1), "", 13, Altin, TextAnchor.LowerRight, null, true); g.yeni = Boya(Kose(g.r, "Yeni", new(1, 1), -3, -3, 13, 13), Kural.Renk("#ff5a3a"), daire); g.yeni.enabled = false; g.b = g.r.gameObject.AddComponent<Button>(); g.b.targetGraphic = g.zemin; g.b.onClick.AddListener(() => { Ses("tik"); bas(); }); return g; }
        Sprite EsyaSimge(int s) => Simge(s == 0 ? "w_" + o.P.cls.ad : Kusam.Yer[s]);
        // gerçek zırh ve silah görselleri: araclar/gercek/esya.py
        readonly Dictionary<string, Sprite> esyaS = new(); Sprite EsyaResim(Esya e) { string k = e.b ? "ortak_weapon_bicak" : (e.s > 4 ? "ortak" : o.P.cls.ad) + "_" + Kusam.Yer[e.s] + "_" + e.t; if (!esyaS.TryGetValue(k, out var r)) { var t = Resources.Load<Texture2D>("Esya/" + k); esyaS[k] = r = t ? Sprite.Create(t, new(0, 0, t.width, t.height), new(.5f, .5f)) : null; } return r; }
        void GozYaz(Goz g, Esya e, int yer, bool secili)
        {
            g.ikon.enabled = e != null || yer >= 0; g.yeni.enabled = e != null && e.y; float b = g.r.rect.width, pay = e == null ? b * .2f : b * .06f; if (g.sec != secili) { g.sec = secili; KorKoy(g.kenar, secili ? "goz_s" : "goz_c"); float dd = secili ? 5 : 1; g.kenar.rectTransform.offsetMin = new(-dd, -dd); g.kenar.rectTransform.offsetMax = new(dd, dd); } g.ikon.rectTransform.offsetMin = new(pay, pay); g.ikon.rectTransform.offsetMax = new(-pay, -pay);
            if (e == null) { g.kenar.color = secili ? Mur : Kural.Renk("#4a3c40"); g.isik.color = Color.clear; if (yer >= 0) { g.ikon.sprite = EsyaSimge(yer); g.ikon.color = new(1, 1, 1, .16f); } g.p.text = ""; return; }
            // kenar rengi eşyanın nadirliğidir; seviyen yetmiyorsa resim kızarır
            var c = Kural.Renk(Kusam.Renk[e.r]); g.kenar.color = secili ? Kural.Renk("#fff4d8") : c; g.isik.color = new(c.r, c.g, c.b, e.r == 0 ? .3f : .6f); g.ikon.sprite = EsyaResim(e); g.ikon.color = o.P.lvl < Kusam.Seviye[e.t] ? new(.8f, .5f, .5f, .6f) : Color.white; g.p.text = e.p > 0 ? "+" + e.p : "";
        }
        Satir SatirKur(Transform u, float y, float h, Action bas) { var s = new Satir { r = Kose(u, "Satir", new(.5f, 1), 0, y, 380, h) }; Kap(s.r, "kart"); s.ikon = Boya(Kose(s.r, "Ikon", new(0, .5f), 8, 0, 30, 30), Altin); s.ad = Yazi(Kutu(s.r, "Ad", new(0, .5f), Vector2.one, 48, -2, 118, 2), "", 17, Mur, TextAnchor.MiddleLeft); s.alt = Yazi(Kutu(s.r, "Alt", Vector2.zero, new(1, .5f), 48, 3, 72, -3), "", 13, Kural.Renk("#d9c4b4"), TextAnchor.MiddleLeft, yazi); s.sayi = Yazi(Kose(s.r, "Sayi", new(1, .5f), 68, 0, 50, 40), "", 19, Altin, TextAnchor.MiddleRight); s.b = Dugme(Kose(s.r, "Arti", new(1, .5f), 7, 0, 52, h - 12), "+", Kirmizi, bas, out var t).GetComponent<Button>(); t.fontSize = 26; return s; }

        void KahramanKur()
        {
            kah = Kutu(kok, "Kahraman", Vector2.zero, Vector2.one, 0, 0, 0, 0); var ust = Kose(kah, "Ust", new(0, 1), 12, 10, 232, 52); Kap(ust, "panoO", true); KapY(Kose(ust, "Sv", new(0, .5f), 6, 0, 40, 40), "y_koyu"); kSv = Yazi(Kose(ust, "SvY", new(0, .5f), 6, 1, 40, 40), "", 20, KozR, TextAnchor.MiddleCenter, baslik); kAd = Yazi(Kose(ust, "Ad", new(0, 1), 58, 4, 166, 24), "", 19, Mur, TextAnchor.MiddleLeft); kGucY = Yazi(Kose(ust, "Guc", new(0, 1), 58, 26, 166, 20), "", 15, Kural.Renk("#ffcf7a"), TextAnchor.MiddleLeft);
            for (int i = 0; i < 8; i++) { int s = i; kus[i] = GozKur(kah, new(i < 4 ? 0 : 1, 1), i < 4 ? 14 : 424, 74 + i % 4 * 70, 60, () => Sec(s, true)); }
            var kz = Kutu(kah, "AltZemin", new(1, 0), Vector2.one, -412, -60, -60, -60); kAlt = Kose(kz, "Alt", new(0, .5f), 0, 0, 412, 412); PanoZemin(kAlt); Kapa(kAlt, 13, 18, () => o.PanelAc(false)); for (int i = 0; i < 3; i++) { int s = i; sek[i] = Dugme(Kose(kAlt, "Sekme", new(0, 1), 14 + i * 116, 18, 110, 37), "", Mor, () => { sekme = s; sec = -1; KahYaz(); }, out sekY[i]); sekY[i].rectTransform.offsetMin = new(26, 1); sekY[i].fontSize = 16; sekI[i] = Boya(Kose(sek[i].transform, "I", new(0, .5f), 11, 0, 17, 17), Mur, Simge(new[] { "armor", "blade", "rune" }[i])); sekN[i] = Boya(Kose(sek[i].transform, "Nokta", new(1, 1), 6, 6, 11, 11), Kural.Renk("#ff5a3a"), daire); }
            RectTransform Say() => Kutu(kAlt, "Sayfa", Vector2.zero, Vector2.one, 0, 0, 0, 62); kCanta = Say(); kGuc = Say(); kBec = Say();
            cB = Yazi(Kose(kCanta, "B", new(0, 1), 16, 0, 180, 22), "", 15, Mur, TextAnchor.MiddleLeft); for (int i = 0; i < can2.Length; i++) { int s = i; can2[i] = GozKur(kCanta, new(0, 1), 14 + i % 8 * 48.6f, 27 + i / 8 * 49, 44, () => Sec(s, false)); }
            paraC = ParaKur(kCanta, new(1, 1), 14, 1); var kt = Kose(kCanta, "Kart", new(0, 1), 14, 178, 384, 104); Kap(kt, "kart"); cG = GozKur(kt, new(0, .5f), 10, 0, 66, () => { }); cAd = Yazi(Kutu(kt, "Ad", new(0, 1), Vector2.one, 88, -30, 10, 6), "", 18, Mur, TextAnchor.MiddleLeft); cAc = Yazi(Kutu(kt, "Ac", Vector2.zero, Vector2.one, 88, 4, 10, 32), "", 14, Mur, TextAnchor.UpperLeft, yazi); cSolB = Dugme(Kose(kCanta, "Sol", new(0, 1), 14, 291, 188, 45), "", Mor, SolBas, out cSol).GetComponent<Button>(); cSol.fontSize = 14; cSagB = Dugme(Kose(kCanta, "Sag", new(1, 1), 14, 291, 188, 45), "", Kirmizi, SagBas, out cSag).GetComponent<Button>();
            gB = Yazi(Kose(kGuc, "B", new(0, 1), 16, 0, 380, 26), "", 17, Altin, TextAnchor.MiddleLeft); for (int i = 0; i < 4; i++) { int s = i; guc[i] = SatirKur(kGuc, 28 + i * 49, 46, () => { if (Kusam.BosPuan(o.P) > 0) { o.P.st[s]++; Degisti(); } }); } gOz = Yazi(Kose(kGuc, "Oz", new(.5f, 1), 0, 224, 380, 62), "", 16, Mur, TextAnchor.MiddleLeft); gOnB = Dugme(Kose(kGuc, "On", new(.5f, 1), 0, 290, 380, 48), "", Kirmizi, () => { Kusam.PuanDagit(o.P); Degisti(); }, out gOn).GetComponent<Button>();
            beB = Yazi(Kose(kBec, "B", new(0, 1), 16, 0, 380, 24), "", 16, Altin, TextAnchor.MiddleLeft); for (int i = 0; i < 6; i++) { int s = i; bec[i] = SatirKur(kBec, 24 + i * 44, 42, () => { int n = becD[becS][s]; if (Kusam.BosBeceri(o.P) > 0 && o.P.sk[n] < Kusam.Kademe) { o.P.sk[n]++; Degisti(); } }); } becSB = Dugme(Kose(kBec, "Oteki", new(0, 1), 16, 292, 186, 46), "", Mor, () => { becS = 1 - becS; KahYaz(); }, out becSY).GetComponent<Button>(); becSY.fontSize = 15; bOnB = Dugme(Kose(kBec, "On", new(1, 1), 16, 292, 186, 46), "", Kirmizi, () => { Kusam.BeceriDagit(o.P); Degisti(); }, out bOn).GetComponent<Button>();
            for (int i = 0; i < 2; i++) { int s = i; var y = yol[i] = SatirKur(kBec, 28 + i * 156, 148, () => { if (o.P.lvl < Kusam.YolSv) return; o.P.yol = Kusam.Yollar[o.P.cls.ad][s]; Ses("seviye"); T3(); Degisti(); }); y.b.GetComponent<RectTransform>().sizeDelta = new(92, 46); y.b.GetComponent<RectTransform>().anchoredPosition = new(-8, 44); y.b.GetComponentInChildren<Text>().fontSize = 17; y.sayi.enabled = false; y.ikon.rectTransform.anchoredPosition = new(10, 46); y.ad.rectTransform.offsetMin = new(50, 22); y.ad.fontSize = 20; y.alt.rectTransform.anchorMax = Vector2.one; y.alt.rectTransform.offsetMin = new(12, 6); y.alt.rectTransform.offsetMax = new(-12, -54); y.alt.fontSize = 15; y.alt.alignment = TextAnchor.UpperLeft; }
            kah.gameObject.SetActive(false);
            // oyun ekranındaki çanta tuşu
            kTus = Kose(hud, "CantaTus", new(1, 1), 162, 12, 42, 42); Boya(kTus, Color.clear, null, true); KapY(kTus, "y_koyu"); Boya(Kutu(kTus, "Ikon", Vector2.zero, Vector2.one, 12, 12, 12, 12), Mur, Simge("armor")); var kb = kTus.gameObject.AddComponent<Button>(); kb.onClick.AddListener(() => { Ses("tik"); o.PanelAc(true); }); kDolu = Yazi(Kose(kTus, "Dolu", new(.5f, 0), 0, -9, 64, 16), "", 13, Kural.Renk("#ff8a78"), TextAnchor.MiddleCenter, null, true); kNokta = Kose(kTus, "Nokta", new(1, 1), 0, 0, 14, 14); Boya(kNokta, Kural.Renk("#ff5a3a"), daire);
            haberY = Yazi(Kose(hud, "Haber", new(.5f, 0), 0, 96, 420, 66), "", 16, Mur, TextAnchor.LowerCenter, null, true); haberY.supportRichText = true;
            for (int i = 0; i < 8; i++) { int s = i; orsG[i] = GozKur(dem, new(0, 1), 14 + i * 48.5f, 22, 44, () => { if (o.P.eq[s] == null || durum == 1) return; o.orsYer = s; OrsYaz(); }); }
        }
        // yetenek sayfası: altı yetenek (açılma sırasıyla) ve üç kalıcı güç
        static readonly int[][] becD = { new[] { 0, 1, 6, 2, 7, 8 }, new[] { 3, 4, 5 } }; int becS; Button becSB; Text becSY;
        void Degisti() { o.Yenile(); o.Ui.Gorevi(); T3(); KahYaz(); }
        public void KahramanAc(bool v) { kah.gameObject.SetActive(v); hud.gameObject.SetActive(!v && o.evre != Kut.Oyun.Evre.Secim); var P = o.P; if (!v) { if (P != null) { foreach (var e in P.bag) e.y = false; nokT = 0; } return; } sec = -1; kolId = -99; sekme = Kusam.BosPuan(P) > 0 && !P.bag.Any() ? 1 : 0; KahYaz(); }
        public void SinaSekme(int s, int secim = -1) { sekme = s; sec = secim; secUst = false; KahYaz(); }
        public void SinaBas(int i) => Sec(i, false); public void SinaSat() => SolBas();
        void Sec(int i, bool ust) { if (ust ? o.P.eq[i] == null : i >= o.P.bag.Count) { sec = -1; } else if (sec == i && secUst == ust) sec = -1; else { sec = i; secUst = ust; if (Secili != null) Secili.y = false; } sekme = 0; nokT = 0; KahYaz(); }
        Esya Secili => sec < 0 ? null : secUst ? o.P.eq[sec] : sec < o.P.bag.Count ? o.P.bag[sec] : null;
        void SolBas()
        {
            var P = o.P; var e = Secili; int a = 0, k = 0; void Boz(Esya x) { var b = Kusam.Bozum(x); a += b.akce; k += b.koz; P.bag.Remove(x); }
            if (e == null) foreach (var x in Kusam.Zayif(P)) Boz(x); else if (secUst) { if (e.s == 0 || P.bag.Count >= Kusam.CantaBoy) return; P.eq[e.s] = null; P.bag.Add(e); } else Boz(e); P.akce += a; P.koz += k; sec = -1; Degisti(); if (a > 0) { Ses("akce"); cAd.color = Altin; cAd.text = Dil.Al(k > 0 ? "soldK" : "sold", "g", a, "k", k); }
        }
        void SagBas() { var P = o.P; var e = Secili; if (e == null) { if (Kusam.EnIyi(P) > 0) Ses("ors"); } else if (!secUst) { if (P.lvl < Kusam.Seviye[e.t]) return; e.y = false; Kusam.Giy(P, e); Ses("ors"); } sec = -1; Degisti(); }
        string Deger(string k, float v) => Kusam.Yuzde(k) ? (Dil.Sec == 1 ? "%" + v.ToString("0.#") : v.ToString("0.#") + "%") : v.ToString("0.#");
        void KahYaz()
        {
            var P = o.P; int bp = Kusam.BosPuan(P), bb = Kusam.BosBeceri(P); bool yolAc = P.lvl >= Kusam.YolSv && string.IsNullOrEmpty(P.yol); kAd.text = P.ad; kSv.text = P.lvl.ToString(); kGucY.text = Dil.Al("power", "p", o.GucSayisi(P)); var ad = new[] { "bagTab", "h.stats", "h.skills" }; for (int i = 0; i < 3; i++) { Renkle(sek[i], i == sekme ? Altin : Mor); sekI[i].color = i == sekme ? OnYazi : KozR; sekY[i].text = Dil.Al(ad[i]); sekY[i].color = i == sekme ? OnYazi : Mur; } sekN[0].enabled = P.bag.Any(e => e.y); sekN[1].enabled = bp > 0; sekN[2].enabled = bb > 0 || yolAc;
            kCanta.gameObject.SetActive(sekme == 0); kGuc.gameObject.SetActive(sekme == 1); kBec.gameObject.SetActive(sekme == 2); for (int i = 0; i < 8; i++) GozYaz(kus[i], P.eq[i], i, secUst && sec == i);
            if (sekme == 0)
            {
                cB.text = Dil.Al("bag", "a", P.bag.Count, "b", Kusam.CantaBoy); ParaYaz(paraC, P.akce, P.koz); for (int i = 0; i < can2.Length; i++) GozYaz(can2[i], i < P.bag.Count ? P.bag[i] : null, -1, !secUst && sec == i); var e = Secili; cSagB.gameObject.SetActive(e == null || !secUst);
                cG.r.gameObject.SetActive(e != null); { float sx = e == null ? 16 : 88; cAd.rectTransform.offsetMin = new(sx, cAd.rectTransform.offsetMin.y); cAc.rectTransform.offsetMin = new(sx, 4); } if (e != null) GozYaz(cG, e, -1, false);
                if (e == null) { cAd.color = Mur; cAd.text = ""; cAc.text = Dil.Al(P.bag.Count == 0 ? "emptyBag" : "tapItem"); var zy = Kusam.Zayif(P); int z = zy.Count; cSol.text = Dil.Al(z > 0 ? "sellWeak" : "sellNone", "n", z, "g", zy.Sum(x => Kusam.Bozum(x).akce)); cSolB.interactable = z > 0; cSag.text = Dil.Al("bestGear"); cSagB.interactable = Enumerable.Range(0, 8).Any(s => Kusam.Daha(P, s) != null); }
                else { cAd.color = Kural.Renk(Kusam.Renk[e.r]); cAd.text = o.EsyaAdi(e); bool az = P.lvl < Kusam.Seviye[e.t]; int f = secUst ? 0 : o.GucFarki(e); cAc.text = string.Join(", ", Kusam.Satirlar(e).Select(q => Dil.Al("st." + q.k) + " +" + Deger(q.k, q.v))) + (secUst ? "" : az ? $"\n<color=#ff8a78>{Dil.Al("needLevel", "l", Kusam.Seviye[e.t])}</color>" : $"\n<color={(f < 0 ? "#ff8a78" : "#8df07a")}>{Dil.Al("cpDiff", "d", (f < 0 ? "" : "+") + f)}</color>"); var bz = Kusam.Bozum(e); cSol.text = secUst ? Dil.Al("unequip") : Dil.Al(bz.koz > 0 ? "sellK" : "sell", "g", bz.akce, "k", bz.koz); cSolB.interactable = !(secUst && e.s == 0); cSag.text = Dil.Al("equip"); cSagB.interactable = !az; }
            }
            else if (sekme == 1)
            {
                gB.text = bp > 0 ? Dil.Al("points", "n", bp) : Dil.Al("noPoints"); var ik = new[] { "blade", "guard", "kac", "rune" }; for (int i = 0; i < 4; i++) { var k = Kusam.Puan[i]; guc[i].ikon.sprite = Simge(ik[i]); guc[i].ad.text = Dil.Al("s." + k); guc[i].alt.text = Dil.Al("sd." + k); guc[i].sayi.text = P.st[i].ToString(); guc[i].b.interactable = bp > 0; } var d = P.d; gOz.text = $"{Dil.Al("st.atk")} <color=#e0a63c>{o.SaldiriGucu:0}</color>     {Dil.Al("st.hp")} <color=#e0a63c>{P.max:0}</color>     {Dil.Al("st.def")} <color=#e0a63c>{d.def:0}</color>\n{Dil.Al("st.crit")} <color=#e0a63c>{Deger("crit", d.crit)}</color>     {Dil.Al("st.skill")} <color=#e0a63c>{Deger("skill", d.skill * 100)}</color>"; gOn.text = Dil.Al("recommended"); gOnB.interactable = bp > 0;
            }
            else
            {
                beB.text = yolAc ? Dil.Al("pathPick") : bb > 0 ? Dil.Al("skPoints", "n", bb) : Dil.Al("noSk"); for (int i = 0; i < 6; i++) bec[i].r.gameObject.SetActive(!yolAc && i < becD[becS].Length); becSB.gameObject.SetActive(!yolAc); becSY.text = Dil.Al(becS == 0 ? "skPassive" : "skActive"); foreach (var y in yol) y.r.gameObject.SetActive(yolAc); bOnB.gameObject.SetActive(!yolAc); if (yolAc) { for (int i = 0; i < 2; i++) { var q = Kusam.Yollar[P.cls.ad][i]; yol[i].ikon.sprite = Simge(q); yol[i].ad.text = Dil.Al("pt." + q); yol[i].alt.text = Dil.Al("pd." + q) + $"\n<color=#e0a63c>{Dil.Al("u." + q)}:</color> " + Dil.Al("ud." + q); yol[i].b.GetComponentInChildren<Text>().text = Dil.Al("choose"); } return; }
                string C = P.cls.ad; string Y(float v) => Deger("crit", v); for (int q = 0; q < becD[becS].Length; q++)
                {
                    var s = bec[q]; int i = becD[becS][q], r = P.sk[i], n = i < 3 ? i + 1 : i - 2; bool yet = i < 3 || i > 5, kilit = yet && !o.YetAcik(n); s.ikon.sprite = yet ? YetResim(i == 2 ? kilit ? "rune" : P.yol : C + n) : Simge(i switch { 3 => "armor", 4 => "iks", _ => "boots" }); s.ikon.color = !yet ? Altin : kilit ? new(.4f, .38f, .42f, 1) : Color.white;
                    s.ad.text = i == 2 ? Dil.Al(kilit ? "lock3" : "u." + P.yol) : Dil.Al(yet ? $"{C}.s{n}" : Kusam.Beceri[i]); s.alt.text = i == 2 && kilit ? Dil.Al("lock3Sub", "l", Kusam.YolSv) : kilit ? Dil.Al("skLock", "l", Kut.Oyun.YetSv[n - 1]) : i == 6 ? Dil.Al("yd." + C + 4, "p", o.GucYuzde) + (r < Kusam.Kademe ? " " + Dil.Al("nextPct", "p", Mathf.RoundToInt(Kut.Oyun.GucOran(r + 1) * 100)) : "") : yet ? r == 0 && i > 6 ? Dil.Al("yd." + C + n) : Dil.Al("skillUp", "p", Y(r * 14), "c", Y(r * 4)) : i == 3 ? Dil.Al("pd.p1", "a", Y(r * 5), "b", Y(r * 3)) : i == 4 ? Dil.Al("pd.p2", "a", Y(r)) : Dil.Al("pd.p3", "a", Y(r * 1.5f), "b", Y(r * 8));
                    s.sayi.text = $"{r}/{Kusam.Kademe}"; s.b.interactable = bb > 0 && r < Kusam.Kademe && !kilit;
                } bOn.text = Dil.Al("recommended"); bOnB.interactable = bb > 0;
            }
        }

        // ---- üçüncü yetenek tuşu, haberler, yerdeki eşya adları ----
        Tus t3; Text haberY; readonly List<(string s, float t)> haber = new();
        void T3() { bool v = !string.IsNullOrEmpty(o.P?.yol); if (v) { if (t3.yet != o.P.yol) YetKur(t3, o.P.yol); t3.ikon.color = Color.white; } else { t3.yet = null; if (t3.isik) { t3.isik.color = Color.clear; t3.ad.text = ""; } var p = t3.r.sizeDelta.x * .24f; t3.ikon.rectTransform.offsetMin = new(p, p); t3.ikon.rectTransform.offsetMax = new(-p, -p); t3.ikon.sprite = Simge("rune"); t3.ikon.color = new(1, 1, 1, .25f); } }
        public void Haber(string s, string renk) { haber.Add(($"<color={renk}>{s}</color>", 3.4f)); if (haber.Count > 3) haber.RemoveAt(0); }
        void EkCiz(float dt, Kut.Oyun.Kahraman P)
        {
            for (int i = haber.Count; i-- > 0;) { var h = haber[i]; h.t -= dt; if (h.t <= 0) haber.RemoveAt(i); else haber[i] = h; } haberY.text = string.Join("\n", haber.Select(h => h.s)); if (string.IsNullOrEmpty(P.yol)) { t3.doluluk.fillAmount = 0; t3.t.text = ""; } else Bekle(t3, P.cd3, 28);
            bool n = Kusam.BosPuan(P) > 0 || Kusam.BosBeceri(P) > 0 || P.lvl >= Kusam.YolSv && string.IsNullOrEmpty(P.yol) || nokS; if ((nokT -= dt) < 0) { nokT = 1; nokS = P.bag.Any(e => e.y); kDolu.text = P.bag.Count >= Kusam.CantaBoy ? Dil.Al("bagFullTag") : P.bag.Count >= 20 ? $"{P.bag.Count}/{Kusam.CantaBoy}" : ""; } kNokta.gameObject.SetActive(n); if (n) kNokta.localScale = Vector3.one * (1 + .15f * Mathf.Sin(o.Gecen * 5));
        }
        float nokT; bool nokS; Para paraC; Goz cG;
    }
}
