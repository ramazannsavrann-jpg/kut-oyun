using System; using System.Collections.Generic; using System.Linq; using UnityEngine;

namespace Kut
{
    /// Her karede çalışan bölüm: kurallar (Ilerle) ve görüntü (Ciz).
    public partial class Oyun
    {
        // ---- yaratıklar ----
        static Vector2 Bos(Alan f) { for (int i = 0; i < 20; i++) { float a = R(0, 6.28f), d = Mathf.Sqrt(R(0, 1)) * f.r, x = f.x + Mathf.Cos(a) * d, z = f.z + Mathf.Sin(a) * d; if (Mathf.Abs(x) < 45 && Mathf.Abs(z) < 45 && !Zemin.Engel.Any(s => Mathf.Sqrt((x - s.x) * (x - s.x) + (z - s.y) * (z - s.y)) < s.z + .9f)) return new(x, z); } return new(f.x, f.z); }
        Mob Dogur(string k, float x, float z, int lv, Alan f)
        {
            var t = Kural.Turler[k]; float L = k == "vein" ? 1.2f + Zemin.No * 2.2f : t.bas ? 1.2f : 1 + (lv - 1) * .42f; var e = new Mob { tur = t, ad = Dil.Al("mob." + k), alan = f, lv = lv, hp = t.hp * L, max = t.hp * L, r = t.r, dmg = t.dmg * (1.45f + (lv - 1) * .27f), rot = R(0, 6.28f), hx = x, hz = z, cd = R(0, 1), ph = R(0, 9), m = new Model(Al(t.model), canlilar) }; Koy(e, x, z); e.golge = fx.Golge(t.r * 1.05f, e.m.kok); dusman.Add(e); return e;
        }
        void DusmanAkli(Mob e, float dt)
        {
            e.cd -= dt; e.stun -= dt; e.mark -= dt; e.hitT = Mathf.Max(0, e.hitT - dt); e.born = Mathf.Min(1, e.born + dt * 2.2f); e.act = Mathf.Max(0, e.act - dt); if (e.kx != 0 || e.kz != 0) { Adim(e, e.kx * dt, e.kz * dt, Zemin.Buyuk, true); float s = 1 - Mathf.Min(1, dt * 7); e.kx *= s; e.kz *= s; } e.mv = 0; if (e.stun > 0) { e.dal = e.wind = e.zip = 0; e.ozel = false; } if (e.tur.spd == 0 || e.stun > 0) return;
            bool bas = e.tur.bas; if (e.tur.ad == "konco" && !e.soruldu) { e.rot += Kural.Sar(Mathf.Atan2(P.x - e.x, P.z - e.z) - e.rot) * dt * 2; if (U(e, P) < 6.5f && !P.olu && konusan == null) Sor(e); return; } if (konusan != null) return;
            // kovalama: yetişemezse ya da yuvasından uzaklaşırsa vazgeçip döner
            e.vazT -= dt; if (e.tur.dev) { e.kx = e.kz = 0; DevSabit(e, dt); } else if (e.hedef != null && e.dal <= 0 && !e.ozel) { bool uzak = U(e, e.hedef) > e.r + (bas ? 2.6f : 1.7f); e.kovT = uzak ? e.kovT + dt : 0; float yu = bas ? 17 : e.sefi ? 16 : 13; if (e.hedef.olu || Bizden(e.hedef) && (e.kovT > (bas ? 5 : 2.6f) || U(e, e.hedef) > 11) || (e.x - e.hx) * (e.x - e.hx) + (e.z - e.hz) * (e.z - e.hz) > yu * yu) { e.hedef = null; e.kovT = e.wind = 0; e.vazT = 6; } }
            // yaratıklar kendiliğinden saldırmaz: yalnız vurulan karşılık verir
            if (Ozel(e, dt)) return;
            if (e.wind > 0) { e.wind -= dt; if (e.wind <= 0) { e.act = .3f; if (bas) { float bx = e.x + Mathf.Sin(e.rot) * 1.6f, bz = e.z + Mathf.Cos(e.rot) * 1.6f; ui.Ses("yer"); fx.Halka(bx, bz, 3.8f, "#c9d6ff"); if ((!e.tur.dev || Bizden(e.hedef)) && Mathf.Sqrt((P.x - bx) * (P.x - bx) + (P.z - bz) * (P.z - bz)) < 3.7f) Yaralan(e.dmg, e.ad, e); foreach (var b in takim) if (Mathf.Sqrt((b.x - bx) * (b.x - bx) + (b.z - bz) * (b.z - bz)) < 3.7f) TakimYara(b, e.dmg); } else if (e.hedef == P && U(e, P) < e.r + 1.7f) Yaralan(e.dmg, e.ad, e); else if (e.hedef is Bot { takim: true } tb && U(e, tb) < e.r + 1.9f) TakimYara(tb, e.dmg); } return; }
            if (e.hedef != null) { float d = U(e, e.hedef), a = Mathf.Atan2(e.hedef.x - e.x, e.hedef.z - e.z); e.rot += Kural.Sar(a - e.rot) * Mathf.Min(1, dt * 7); if (e.tur.dev && d > e.r + 2.4f && DevUzak(e, a)) { } else if (d > e.r + (e.tur.dev ? 2.4f : bas ? 1.7f : .85f)) { e.mv = 1; Adim(e, Mathf.Sin(a) * e.tur.spd * dt, Mathf.Cos(a) * e.tur.spd * dt, Zemin.Buyuk, true); } else if (e.cd < 0) { e.cd = bas ? e.ofke ? 1.5f : 2.1f : R(1.3f, 1.9f); e.wind = e.windT = bas ? .85f : .42f; if (bas) fx.Halka(e.x + Mathf.Sin(e.rot) * 1.6f, e.z + Mathf.Cos(e.rot) * 1.6f, 3.6f, "#ff3a1a", .85f); } }
            else if (e.vazT > 0 && (e.x - e.hx) * (e.x - e.hx) + (e.z - e.hz) * (e.z - e.hz) > 4) { e.rot += Kural.Sar(Mathf.Atan2(e.hx - e.x, e.hz - e.z) - e.rot) * Mathf.Min(1, dt * 7); e.mv = 1; Adim(e, Mathf.Sin(e.rot) * e.tur.spd * dt, Mathf.Cos(e.rot) * e.tur.spd * dt, Zemin.Buyuk, true); e.hp = Mathf.Min(e.max, e.hp + e.max * .12f * dt); if (e.hp >= e.max) { e.hasar.Clear(); e.by.Clear(); } }
            else { if (e.cd < 0) { e.cd = R(2, 5); e.wx = e.hx + R(-3, 3); e.wz = e.hz + R(-3, 3); e.gez = true; } if (e.gez) { float dx = e.wx - e.x, dz = e.wz - e.z; if (dx * dx + dz * dz > .16f) { e.rot += Kural.Sar(Mathf.Atan2(dx, dz) - e.rot) * dt * 4; e.mv = .4f; Adim(e, Mathf.Sin(e.rot) * 1.4f * dt, Mathf.Cos(e.rot) * 1.4f * dt, Zemin.Buyuk, true); } } }
            if (!e.tur.dev) foreach (var o in dusman) if (o != e && !o.olu && Mathf.Abs(o.x - e.x) < 1.6f) { float dx = e.x - o.x, dz = e.z - o.z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d < (e.r + o.r) * .8f && d > .01f) { e.x += dx / d * dt * 2.5f; e.z += dz / d * dt * 2.5f; } }
        }
        public int Pesinde => dusman.Count(q => !q.olu && q.hedef == P && q.tur.ad != "vein");
        void BotAkli(Bot b, float dt)
        {
            if (b.takim) { TakimAkli(b, dt); return; } if (TeklifYuru(b, dt)) return;
            b.cd -= dt; b.act = Mathf.Max(0, b.act - dt); Canli hedef = null; float gx = 0, gz = 0, pay = .5f; bool var = false; if (b.oldurme >= b.amac) { b.oldurme = 0; b.amac = UnityEngine.Random.Range(5, 10); b.t = null; var l = Kural.D.alanlar.Where(f => f.lv <= Mathf.Max(b.lv + 2, 8)).ToList(); b.f = l[UnityEngine.Random.Range(0, l.Count)]; }
            if (b.devT != null) { b.t = b.devT; b.oldurme = 0; } else if (b.t != null && b.t.tur.dev) b.t = null;
            if (b.t == null || b.t.olu) { float en = 1e9f; b.t = null; foreach (var m in dusman) { if (m.olu || m.tur.bas || Mathf.Abs(m.x - b.f.x) > b.f.r + 5 || Mathf.Abs(m.z - b.f.z) > b.f.r + 5 || m.tur.ad == "vein" && UnityEngine.Random.value > .25f) continue; float d = U(m, b) + R(0, 5); if (d < en) { en = d; b.t = m; } } }
            if (b.t != null) { hedef = b.t; gx = b.t.x; gz = b.t.z; pay = b.t.r + (b.cls.yakin > 0 ? 1.5f : 7) + b.i % 3 * .3f; var = true; } else if (Mathf.Abs(b.x - b.f.x) + Mathf.Abs(b.z - b.f.z) > 4) { gx = b.f.x + b.ox * 2; gz = b.f.z + b.oz * 2; var = true; }
            b.mv = 0; if (var)
            {
                float d = Mathf.Sqrt((gx - b.x) * (gx - b.x) + (gz - b.z) * (gz - b.z)), h = 4.7f * dt; b.rot += Kural.Sar(Mathf.Atan2(gx - b.x, gz - b.z) - b.rot) * Mathf.Min(1, dt * 9); if (d > pay) { b.mv = 1; Adim(b, Mathf.Sin(b.rot) * h, Mathf.Cos(b.rot) * h, Zemin.Buyuk, true); b.takil = d > b.ld - .5f * dt ? b.takil + dt : 0; b.ld = d; if (b.takil > .6f) Adim(b, Mathf.Cos(b.rot) * h * 1.3f * b.yan, -Mathf.Sin(b.rot) * h * 1.3f * b.yan, Zemin.Buyuk, true); }
                else if (hedef != null && b.cd < 0) { b.cd = b.cls.hiz * 1.5f; b.act = .4f; var t = b.t; float p = (5 + Mathf.Max(b.lv, b.devT?.lv ?? 0) * 1.7f) * b.str * (b.devT != null ? 2.6f : 1); if (b.cls.yakin > 0) Sonra(.16f, () => Vur(t, p, b)); else At(b, t, p, b.cls.ad == "avci"); }
            }
            foreach (var o in bot) if (o != b) { float dx = b.x - o.x, dz = b.z - o.z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d < .8f && d > .01f) { b.x += dx / d * dt * 2; b.z += dz / d * dt * 2; } }
        }

        // ---- yol bulma: göreve dokununca engelleri dolaşarak gider ----
        const int NG = 93; static int gNo = -1; static float[] GH; static bool[] GB; static readonly ushort[] GD = new ushort[NG * NG]; int gk = -1; readonly Queue<int> kuyruk = new(); static int Kare(float v) => Mathf.Clamp(Mathf.RoundToInt(v) + 46, 0, NG - 1); float yanS;
        static void Izgara() { if (gNo == Zemin.No) return; gNo = Zemin.No; GH = new float[NG * NG]; GB = new bool[NG * NG]; for (int j = 0; j < NG; j++) for (int i = 0; i < NG; i++) { float x = i - 46, z = j - 46; GH[j * NG + i] = Zemin.Yuk(x, z); GB[j * NG + i] = z < -45 || Zemin.Engel.Any(s => (x - s.x) * (x - s.x) + (z - s.y) * (z - s.y) < (s.z + .45f) * (s.z + .45f)); } }
        void Akis(float x, float z) { int k0 = Kare(z) * NG + Kare(x); if (gk == k0) return; gk = k0; Array.Fill(GD, (ushort)65535); GD[k0] = 0; kuyruk.Clear(); kuyruk.Enqueue(k0); while (kuyruk.Count > 0) { int k = kuyruk.Dequeue(), i = k % NG, j = k / NG; for (int dj = -1; dj < 2; dj++) for (int di = -1; di < 2; di++) { int a = i + di, b = j + dj; if (di == 0 && dj == 0 || a < 0 || b < 0 || a >= NG || b >= NG) continue; int n = b * NG + a, c = GD[k] + (di != 0 && dj != 0 ? 7 : 5); if (c >= GD[n] || GB[n] && c > 14 || GH[k] - GH[n] > 2.2f || di != 0 && dj != 0 && c > 14 && (GB[j * NG + a] || GB[b * NG + i])) continue; GD[n] = (ushort)c; kuyruk.Enqueue(n); } } }
        bool Acik(float x, float z, float d) { float l = Mathf.Sqrt((x - P.x) * (x - P.x) + (z - P.z) * (z - P.z)), m = Mathf.Min(l, d); for (float s = .6f; s < m; s += .5f) if (GB[Kare(P.z + (z - P.z) * s / l) * NG + Kare(P.x + (x - P.x) * s / l)]) return false; return true; }
        bool Yuru(float dt, float x, float z, float r)
        {
            float d = Mathf.Sqrt((x - P.x) * (x - P.x) + (z - P.z) * (z - P.z)); if (d < r) return true; Izgara(); float gx = x, gz = z; if (d > 1.6f && !Acik(x, z, d)) { Akis(x, z); int k = Kare(P.z) * NG + Kare(P.x); for (int s = 0; s < 7; s++) { int en = k, v = s > 0 || !GB[k] ? GD[k] : 65535, i = k % NG, j = k / NG; for (int dj = -1; dj < 2; dj++) for (int di = -1; di < 2; di++) { int a = i + di, b = j + dj; if (a < 0 || b < 0 || a >= NG || b >= NG) continue; int n = b * NG + a; if (GD[n] < v) { v = GD[n]; en = n; } } if (en == k) break; k = en; float cx = k % NG - 46, cz = k / NG - 46; if (s > 0 && !Acik(cx, cz, 99)) break; gx = cx; gz = cz; } }
            float h = Hiz * dt, q = Mathf.Atan2(gx - P.x, gz - P.z); P.mv = 1; P.rot += Kural.Sar(q - P.rot) * Mathf.Min(1, dt * 12); float ox = P.x, oz = P.z; Adim(P, Mathf.Sin(q) * h, Mathf.Cos(q) * h, Zemin.Engel); if (Mathf.Sqrt((P.x - ox) * (P.x - ox) + (P.z - oz) * (P.z - oz)) < h * .47f) { yanS += dt; float s = Mathf.Sin(yanS * .7f) > 0 ? 1 : -1; Adim(P, Mathf.Cos(q) * h * s, -Mathf.Sin(q) * h * s, Zemin.Engel); } return false;
        }
        // sınama için kendi kendine oynar
        int OtoSv => Simdiki.tur.Contains(Kural.D.bas) ? Kural.D.basLv - 3 : Kural.D.alanlar.Where(a => Simdiki.tur.Contains(a.tur)).Select(a => a.lv).DefaultIfEmpty(0).Max();
        float otoT, otoK; void OtoOyna(float dt) { if (konusan != null) { Cevapla("kara"); return; } if (ors) return; if ((otoK -= dt) < 0) { otoK = 5; Kusam.EnIyi(P); Kusam.PuanDagit(P); if (P.lvl >= Kusam.YolSv && string.IsNullOrEmpty(P.yol)) P.yol = Kusam.Yollar[P.cls.ad][UnityEngine.Random.Range(0, 2)]; Kusam.BeceriDagit(P); foreach (var e in Kusam.Zayif(P)) { var b = Kusam.Bozum(e); P.akce += b.akce; P.koz += b.koz; P.bag.Remove(e); } Yenile(); } if (P.Bicakli && DukkanYakin == 0 && P.akce >= Fiyat(0, 0)) { SatinAl(0, 0); return; } if (Simdiki.demirci && U(P, new Canli { x = Kural.Durak.x, z = Kural.Durak.y }) < 3.3f) { orsYer = 0; for (int i = 0; i < 60 && Simdiki.demirci && OrsOde(); i++) OrsSonuc(6); if (Simdiki.demirci) P.akce += 200; return; } if (P.hp < P.max * .45f) Ic(); if (Gecerli(P.kilit, 14) || dusman.Any(q => Gecerli(q, 9) && !q.tur.dev && (q.hedef == P || Simdiki.tur.Contains(q.tur.ad) || q.tur.ad != "vein" && (Simdiki.tur.Length == 0 || Simdiki.tur.Contains("sef") || P.lvl < OtoSv)))) { if (!P.savas) VurBas(); if (P.savas) { Savas(dt); if ((otoT -= dt) < 0 && U(P.kilit, P) < 9) { otoT = 1.3f; var ya = Enumerable.Range(1, 6).Where(q => YetAcik(q) && Bekleme(q) <= 0).ToList(); if (ya.Count > 0) Yetenek(ya[UnityEngine.Random.Range(0, ya.Count)]); } return; } } var y = GorevYer() ?? new Vector3(Kural.D.alanlar[^1].x, 0, Kural.D.alanlar[^1].z); if (P.hp > P.max * .5f && Yuru(dt, y.x, y.z, 3) && Simdiki.diyar != Zemin.No) Gec(Simdiki.diyar); }

        // ---- mantık ----
        void Ilerle(float dt)
        {
            if (evre == Evre.Secim) return; if (durak > 0) { durak -= dt; dt *= .08f; } else if (agir > 0) { agir -= dt; dt *= .4f; } gecen += dt; if (evre == Evre.Oyun && !panel) BasSay(dt); for (int i = sayac.Count; i-- > 0;) { var s = sayac[i]; s.t -= dt; if (s.t <= 0) { sayac.RemoveAt(i); s.f(); } else sayac[i] = s; }
            if (evre == Evre.Basliyor) { say -= dt; if (say <= 0) { evre = Evre.Oyun; ui.Bildir(Dil.Al("opened"), ""); ui.Ses("seviye"); } return; }
            if (ruya) { RuyaIlerle(dt); if (!ruya) return; } TeklifBak(dt); if (panel) return; uyku = Mathf.Min(100, uyku + dt * .02f); if ((kayitT += dt) > 8) { kayitT = 0; Kaydet(); }
            P.cdA -= dt; P.cd1 -= dt; P.cd2 -= dt; P.cdD -= dt; P.cdP -= dt; P.cd3 -= dt; EkSay(dt); P.kacT -= dt; P.yavas -= dt; P.duvar -= dt; if (P.sira > 0 && (P.sirT -= dt) < 0) P.sira = 0; if (P.sira > 0 && Bekleme(P.sira) <= 0 && P.atil <= 0 && konusan == null) { int q = P.sira; P.sira = 0; Yetenek(q); } ozelT -= dt; if ((P.kalkanT -= dt) < 0) P.kalkan = 0; P.inv -= dt; P.guc -= dt; P.sakin += dt;
            if (P.olu) { if ((P.dusT -= dt) <= 0) { P.olu = false; P.hp = P.max; Koy(P, Kural.D.dogus.x, Kural.D.dogus.y + 1); P.inv = 2; ui.Oldu(false); fx.Isik(P.x, P.z, "#ffd76a"); } }
            else if (ors || konusan != null) { P.mv = 0; P.sakin += dt; if (oto) OtoOyna(dt); }
            else
            {
                if (P.sakin > 4 && P.hp < P.max) P.hp = Mathf.Min(P.max, P.hp + P.max * .045f * dt); var y = Yon(); float x = y.x, z = y.y, l = Mathf.Min(1, y.magnitude); P.mv = 0;
                if (oto) OtoOyna(dt); else if (git) { var q = l > .15f ? null : GorevYer(); if (q == null || Yuru(dt, q.Value.x, q.Value.z, Simdiki.demirci ? 1.1f : 2.6f)) { git = false; ui.Gorevi(); if (q != null && Simdiki.diyar != Zemin.No) Gec(Simdiki.diyar); } }
                if (farm && !oto && P.atil <= 0) { if (l > .15f || git) { farmX = P.x; farmZ = P.z; } else FarmAkli(dt); }
                if (P.atil > 0) { P.atil -= dt; Adim(P, P.dx * 21 * dt, P.dz * 21 * dt, Zemin.Engel); }
                else
                {
                    if (l > .15f) P.bekleyen = 0; else if (P.savas && P.kosuyor && !Gecerli(P.kilit, 8.5f + P.cls.menzil * .3f)) P.savas = false; P.kosuyor = l > .15f;
                    bool kilitli = P.vur != null && P.vur.tur != "firtina" && P.vur.t < P.vur.sure * .6f; if (l > .15f) { float u = Mathf.Sqrt(x * x + z * z), s = Hiz * l * (kilitli ? .35f : 1); P.mv = l * (kilitli ? .4f : 1); if (!kilitli) P.rot += Kural.Sar(Mathf.Atan2(x, z) - P.rot) * Mathf.Min(1, dt * 14); Adim(P, x / u * s * dt, z / u * s * dt, Zemin.Engel); } else if (P.savas) Savas(dt);
                }
                P.y = Zemin.Yuk(P.x, P.z); foreach (var m in dusman) if (!m.olu) { float dx = P.x - m.x, dz = P.z - m.z, d = Mathf.Sqrt(dx * dx + dz * dz), r = m.r + .25f; if (d < r && d > .01f) { P.x = m.x + dx / d * r; P.z = m.z + dz / d * r; } }
            }
            // takip kamerası: yürünen yöne ya da vurulan düşmana yumuşakça döner; parmakla çevrilince bir süre karışmaz
            dinlen = suruk ? 4 : Mathf.Max(0, dinlen - dt); float ist = 0, jl = kol.magnitude; if (izle && dinlen <= 0 && !P.olu) { if (jl > .2f) { float a = Mathf.Atan2(kol.x, kol.y), m = Mathf.Abs(a); ist = -Mathf.Sign(a) * Kural.Yumusak(.12f, 1.25f, m) * (1 - Kural.Yumusak(2.3f, 3, m)) * .95f * Mathf.Min(1, jl); } else if (oto || git || farm || P.savas && P.kilit != null && !P.kilit.olu) { float a = Kural.Sar((git || P.kilit == null || P.kilit.olu ? P.rot : Mathf.Atan2(P.kilit.x - P.x, P.kilit.z - P.z)) - ka - Mathf.PI), m = Mathf.Abs(a); if (m > .5f) ist = Mathf.Sign(a) * Mathf.Min(1.2f, (m - .5f) * 1.6f); } } kv = Mathf.Lerp(kv, ist, 1 - Mathf.Exp(-dt * (ist != 0 ? 4 : 9))); ka += kv * dt;
            if (P.vur != null) { var a = P.vur; a.t += dt; if (a.f != null && a.t >= a.sure * a.an) { var f = a.f; a.f = null; f(); } if (P.vur == a && a.t >= a.sure) P.vur = null; }
            YoldasAkli(dt); RakipAkli(dt); XpYaz(dt); foreach (var b in bot) BotAkli(b, dt); for (int i = dusman.Count; i-- > 0;) { var m = dusman[i]; if (!m.olu) DusmanAkli(m, dt); else if ((m.cik += dt) > (m.tur.spd > 0 ? 2.4f : .5f)) { m.m.Sil(); dusman.RemoveAt(i); if (P.kilit == m) P.kilit = null; } }
            for (int i = mermi.Count; i-- > 0;) { var s = mermi[i]; var m = s.m; float ty = m.y + m.tur.h * .5f, dx = m.x - s.x, dy = ty - s.y, dz = m.z - s.z, d = Mathf.Sqrt(dx * dx + dy * dy + dz * dz), v = s.v * dt; s.t += dt; if (d < v + .4f || s.t > 2.5f || m.olu) { if (!m.olu && s.t <= 2.5f) Vur(m, s.d, s.kim, 1.5f, s.sersem); s.g.localScale = Vector3.zero; mermi.RemoveAt(i); continue; } s.x += dx / d * v; s.y += dy / d * v; s.z += dz / d * v; s.g.localPosition = Zemin.Yer(s.x, s.y, s.z); s.g.LookAt(Zemin.Yer(m.x, ty, m.z)); if (s.kim == P && UnityEngine.Random.value < .5f) fx.Sac(s.x, s.y, s.z, 1, s.ruh ? "#3fe0cf" : "#8a7a60", .3f, .3f, .3f); }
        }

        // ---- çizim yükü: en yakın kişiler çizilir; hedef, takım ve büyük düşmanlar her zaman ----
        const int CizEn = 26, GolgeEn = 10; readonly HashSet<Canli> cizK = new(); readonly List<(float d, Canli c)> cizL = new(); float cizT; public int Cizilen => cizK.Count;
        void CizSec(float gor2, float dt)
        {
            if ((cizT -= dt) > 0 && cizK.Count > 0) return; cizT = .25f; cizL.Clear(); void E(Canli c) { float d = (c.x - P.x) * (c.x - P.x) + (c.z - P.z) * (c.z - P.z); if (d >= gor2) return; bool once = c == P.kilit || c is Bot { takim: true } || c is Mob m && Buyuk(m); cizL.Add((once ? d * .04f : cizK.Contains(c) ? d * .8f : d, c)); }
            foreach (var b in bot) E(b); foreach (var m in dusman) E(m); cizL.Sort((a, b) => a.d.CompareTo(b.d)); cizK.Clear(); for (int i = 0; i < cizL.Count && i < CizEn; i++) { var c = cizL[i].c; cizK.Add(c); float d = (c.x - P.x) * (c.x - P.x) + (c.z - P.z) * (c.z - P.z); c.m.Yuk(i < GolgeEn, d > 15 * 15); }
        }
        // ---- ısınma: her yaratık açılışta bir kare, görünmeyecek kadar küçük çizilir; oyunda ilk kez görününce donma olmaz ----
        int isin; Model isM; void Isin()
        {
            if (isM != null) { isM.Sil(); isM = null; } if (isin < 0 || evre != Evre.Basliyor) return; while (isin < parcalar.Length) { var g = parcalar[isin++].g; if (!g || !Kural.Turler.Values.Any(t => t.model == g.name) && !g.name.EndsWith("H")) continue; isM = new Model(g, canlilar); isM.kok.position = kamera.transform.position + kamera.transform.forward * 3; isM.kok.localScale = Vector3.one * .002f; return; } isin = -1;
        }

        // ---- görüntü ----
        void Ciz(float dt)
        {
            ui.Muzik(evre == Evre.Secim ? "menu" : ruya || dusman.Any(e => !e.olu && (e.tur.dev || e.tur.bas) && Bizden(e.hedef) && U(e, P) < 20) ? "dev" : Kural.D.muzik);
            float t = evre == Evre.Secim ? gecen += dt : gecen; dunya.uyanis = Mathf.Lerp(dunya.uyanis, Kural.Yumusak(45, 100, uyku) * .45f, dt); bool dikey = kamera.aspect < 1; float tx, ty, tz, ta = ka, tp = kp, td = kd * (dikey ? 1.06f : 1), hiz = 9; kamera.fieldOfView = dikey ? 52 : 42;
            if (evre == Evre.Secim) { tx = 0; ty = dikey ? .82f : 1.05f; tz = 2.6f; ta = .18f + Mathf.Sin(t * .25f) * .1f; tp = .03f; td = dikey ? 4.9f : 4.2f; hiz = 4; } else if (evre == Evre.Basliyor) { tx = P.x; ty = P.y + 2.6f; tz = P.z - 3; ta = 0; tp = .24f; td = 13; hiz = 2.5f; } else if (ors) { tx = Kural.Ors.x; ty = Zemin.Yuk(Kural.Ors.x, Kural.Ors.y) + (dikey ? .35f : 1); tz = Kural.Ors.y + .6f; ta = Zemin.No == 0 ? .05f : -.95f; tp = .2f; td = 6; hiz = 4; } else if (panel) { tx = P.x; ty = P.y + (dikey ? -.62f : .95f); tz = P.z; ta = P.rot + gorAci; tp = dikey ? .16f : .08f; td = dikey ? 6.6f : 4.6f; hiz = 6; } else { tx = P.x; ty = P.y + .6f; tz = P.z; float al = 1 - Kural.Yumusak(.2f, .85f, kp); ty = P.y + Mathf.Lerp(.6f, 1.45f, al); td = Mathf.Lerp(kd, 6.4f, al) * (dikey ? 1.06f : 1); if (ruya) { ty = P.y + 3; td = 14.5f; tp = Mathf.Min(kp, .3f); } }
            float k = 1 - Mathf.Exp(-dt * hiz), kk = evre == Evre.Oyun && !ors && !panel ? 1 - Mathf.Exp(-dt * 14) : k; bak = new(Mathf.Lerp(bak.x, tx, kk), Mathf.Lerp(bak.y, ty, k), Mathf.Lerp(bak.z, tz, kk)); bakA += Kural.Sar(ta - bakA) * kk; bakP = Mathf.Lerp(bakP, tp, k); bakD = Mathf.Lerp(bakD, td, k); sars = Mathf.Max(0, sars - dt * 1.6f); float s = Mathf.Min(.5f, sars) * .13f, cp = Mathf.Cos(bakP), cx = bak.x + Mathf.Sin(bakA) * cp * bakD + Mathf.Sin(t * 34) * s, cz = bak.z + Mathf.Cos(bakA) * cp * bakD, cy = Mathf.Max(bak.y + Mathf.Sin(bakP) * bakD + Mathf.Sin(t * 41) * s, Zemin.Yuk(cx, cz) + .5f); for (int i = 1; i < 10; i++) { float q = i / 10f, yk = Zemin.Yuk(Mathf.Lerp(bak.x, cx, q), Mathf.Lerp(bak.z, cz, q)) + .25f; cy = Mathf.Max(cy, P == null || evre != Evre.Oyun || ors || panel ? cy : P.y + .15f + (yk - P.y - .15f) / Mathf.Max(q, .12f)); } cyY = cyY < -90 ? cy : Mathf.Lerp(cyY, cy, cy > cyY ? 1 - Mathf.Exp(-dt * 16) : k); cy = Mathf.Max(cyY, Zemin.Yuk(cx, cz) + .4f); kamera.transform.position = Zemin.Yer(cx, cy, cz); kamera.transform.LookAt(Zemin.Yer(bak.x, bak.y, bak.z)); { float yer2 = dikey || !(panel || ors || evre == Evre.Secim) ? 0 : ui.PanoOrani; kay = Mathf.Lerp(kay, yer2, 1 - Mathf.Exp(-dt * 8)); kamera.ResetProjectionMatrix(); if (kay > .001f) { var pm = kamera.projectionMatrix; pm.m02 += kay; kamera.projectionMatrix = pm; } } kamera.nearClipPlane = panel ? Mathf.Max(.1f, bakD - 2.4f) : .1f;
            Shader.SetGlobalFloat("_KutKes", evre == Evre.Oyun && !ors && !panel ? bakD : 0); var orta = Zemin.Yer(bak.x - Mathf.Sin(bakA) * 4, 0, bak.z - Mathf.Cos(bakA) * 4); Shader.SetGlobalVector("_KutOrta", new Vector4(orta.x, orta.z)); Shader.SetGlobalVector("_KutBen", P != null ? Zemin.Yer(P.x, P.y, P.z) : new Vector3(0, -9, 0));
            foreach (var (ad, m) in tam) m.Goster(ad == TamAd(P?.cls.ad ?? secili)); string bc = P?.cls.ad ?? secili; var ben = Tam(bc); ben.Goster(true); if (P != null) P.m = ben; ben.Bicak(P != null && P.Bicakli); ben.Gorun(bc, Gorunus.Su(bc, 1), Gorunus.Su(bc, 2), P != null ? P.arti : 0, P != null && P.Bicakli);
            if (P == null) { ben.Goster(true); vitrin.y = .24f; vitrin.z = 2.6f; vitrin.rot = .1f; ben.Yerlestir(vitrin); ben.Kahraman(secili, t, ref vitrin.run, ref vitrin.ph, 0, null, dt); } else { ben.Yerlestir(P); ben.Kahraman(El.ad, t, ref P.run, ref P.ph, panel ? 0 : P.mv, P.vur, dt, P.atil > 0 ? 1 - P.atil / .24f : 0, P.olu ? 4 - P.dusT + .01f : 0); ben.Goster(!(P.inv > .5f && Mathf.Sin(t * 30) > .5f)); }
            float gor2 = evre == Evre.Oyun ? kp < .5f ? 38 * 38 : 26 * 26 : 1e6f; bool Gorunur(Canli c) { float d = P == null ? 0 : (c.x - P.x) * (c.x - P.x) + (c.z - P.z) * (c.z - P.z); return d < gor2 && !(panel && d < 60) && (P == null || cizK.Contains(c)); } if (P != null) CizSec(gor2, dt); Isin(); foreach (var y in yoldas) { y.m.Yerlestir(y.e); y.m.Dusman(y.e, t, dt); }
            foreach (var b in satici) { b.m.Yerlestir(b); b.m.Bot(b, dt); } foreach (var b in bot) { b.m.Goster(Gorunur(b)); if (!b.m.Acik) continue; b.m.Yerlestir(b); b.m.Bot(b, dt); }
            foreach (var e in dusman)
            {
                e.m.Goster(Gorunur(e)); if (!e.m.Acik) continue; float o = e.tur.boy * e.boy * (e.olu ? e.tur.spd > 0 ? 1 - Kural.Yumusak(1.9f, 2.4f, e.cik) : 1 - Kural.Yumusak(0, .45f, e.cik) : Kural.Yumusak(0, 1, e.born)); e.m.Yerlestir(e, e.zip); if (e.tur.spd == 0) e.m.kok.localRotation = Quaternion.Euler(0, e.ph * 57.3f, 0); if (e.olu && e.tur.spd > 0) e.golge.gameObject.SetActive(false); e.m.kok.localScale = new Vector3(o, o * (1 + e.hitT * .35f), o); if (e.tur.klip == "solucan") { float kv = Mathf.Sin(t * (e.mv > 0 ? 9 : 3) + e.ph), vr = e.wind > 0 ? -(1 - e.wind / e.windT) : e.act > 0 ? e.act / .3f : 0; e.m.kok.localScale = new Vector3(o * (1 - .06f * kv), o * (1 + .05f * kv + e.hitT * 1.5f) * (e.olu ? .45f : 1), o * (1 + (e.mv > 0 ? .13f : .05f) * kv + .22f * Mathf.Max(0, vr))); e.m.kok.localRotation *= Quaternion.Euler(vr * 22, 5 * Mathf.Sin(t * 2.3f + e.ph), e.olu ? 78 : 0); }
                e.m.Dusman(e, t, dt);
            }
            IzCiz(t); fx.HedefCiz(P != null && evre == Evre.Oyun && !panel && P.kilit != null && !P.kilit.olu ? P.kilit : null, P != null && P.savas, t, P?.kilit != null && Buyuk(P.kilit) && Arkada(P.kilit, P)); fx.Ilerle(dt, kamera); ui.Ciz(dt);
        }
        readonly Canli vitrin = new(); float cyY = -99, kay;
    }
}
