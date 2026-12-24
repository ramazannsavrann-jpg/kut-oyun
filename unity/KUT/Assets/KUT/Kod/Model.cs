using System.Collections.Generic; using UnityEngine; using UnityEngine.Animations; using UnityEngine.Playables;

namespace Kut
{
    /// Bir karakterin görüntüsü: hazır hareketler (duruş, yürüme, koşma, vuruş, ölüm) elle ilerletilip karıştırılır.
    public class Model
    {
        public const int Dur = 0, Yuru = 1, Kos = 2, V1 = 3, V2 = 4, V3 = 5, Agir = 6, Yuvarlan = 7, Darbe = 8, Ol = 9, N = 10;
        public static AnimationClip[] Klip; public static AnimationClip KurtKlip;
        // her vuruşun başladığı, değdiği ve bittiği yer (klibin oranı)
        static readonly Vector3[] An = { default, default, default, new(.12f, .4f, .72f), new(.08f, .33f, .62f), new(.2f, .4f, .7f), new(.3f, .5f, .84f), new(0, .45f, .92f), new(0, .5f, 1), new(0, .5f, 1) };
        public GameObject g; public Transform kok; readonly Animator an; PlayableGraph gr; AnimationMixerPlayable mix; readonly AnimationClipPlayable[] kl; readonly float[] w; readonly bool insan, kurt; float th, bekle; bool acik = true; readonly Transform su, sa, sel, gu, ga, bas;
        public Model(GameObject parca, Transform ust)
        {
            g = Object.Instantiate(parca, ust); g.name = parca.name; g.SetActive(true); kok = new GameObject("Kok").transform; kok.SetParent(ust, false); g.transform.SetParent(kok, false); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity; an = g.GetComponentInChildren<Animator>(); th = Random.value * 5; if (!an) return;
            insan = an.avatar && an.avatar.isHuman; kurt = !insan; int n = insan ? N : 3; if (insan ? Klip == null : !KurtKlip) { an = null; return; } an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate; gr = PlayableGraph.Create("Kut"); gr.SetTimeUpdateMode(DirectorUpdateMode.Manual); mix = AnimationMixerPlayable.Create(gr, n); kl = new AnimationClipPlayable[n]; w = new float[n]; for (int i = 0; i < n; i++) { kl[i] = AnimationClipPlayable.Create(gr, insan ? Klip[i] : KurtKlip); kl[i].SetApplyFootIK(false); gr.Connect(kl[i], 0, mix, i); } AnimationPlayableOutput.Create(gr, "k", an).SetSourcePlayable(mix); gr.Play();
            if (insan) { su = an.GetBoneTransform(HumanBodyBones.LeftUpperArm); sa = an.GetBoneTransform(HumanBodyBones.LeftLowerArm); sel = an.GetBoneTransform(HumanBodyBones.LeftHand); gu = an.GetBoneTransform(HumanBodyBones.RightUpperArm); ga = an.GetBoneTransform(HumanBodyBones.RightLowerArm); bas = an.GetBoneTransform(HumanBodyBones.Head); sag = Yer0(HumanBodyBones.RightHand); sol = Yer0(HumanBodyBones.LeftHand); }
        }
        // ellerin T duruşundaki yeri: silah görünüşü ve ışık buraya, düz açıyla takılır (parça kurulurken iskelet T duruşunda)
        readonly Transform sag, sol; Transform Yer0(HumanBodyBones k) { var e = an.GetBoneTransform(k); if (!e) return null; var y = new GameObject("SilahYer").transform; y.position = e.position; y.rotation = Quaternion.identity; y.SetParent(e, true); return y; }
        string gorK; GameObject gorS, gorI; static void Yok(Object o) { if (!o) return; if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }
        /// Silah görünüşü ve ışığı: +7'den sonra silah kendiliğinden parlar, alınan ışık her seviyede yanar. Bicak'tan sonra çağrılır.
        public void Gorun(string cls, string silah, string isik, int arti, bool bicakli)
        {
            if (!sag) return; string k = bicakli ? "b" : silah + "|" + isik + "|" + (isik == "" ? Mathf.Clamp(arti, 6, 9) : 0); if (k == gorK) return; gorK = k; Yok(gorS); Yok(gorI); gorS = gorI = null; if (bicakli) return; if (asil) asil.gameObject.SetActive(silah == ""); if (silah != "") { var p = Gorunus.Al<GameObject>(silah); if (p) gorS = Object.Instantiate(p, sag, false); }
            if (isik != "" || arti > 6) gorI = Gorunus.Isik(Gorunus.Al<Mesh>("I_" + (silah != "" ? silah : cls)), cls == "avci" ? sol : sag, isik, arti);
        }
        // başlangıç bıçağı: asıl silah gizlenir, sağ eldeki bıçak görünür (parçaları GercekKur hazırlar)
        Transform asil, bicak; bool bk, bkAra; public void Bicak(bool v) { if (!bkAra) { bkAra = true; foreach (var t in g.GetComponentsInChildren<Transform>(true)) { if (t.name == "SilahAsil") asil = t; else if (t.name == "SilahBicak") bicak = t; } } else if (bk == v) return; bk = v; if (asil) asil.gameObject.SetActive(!v); if (bicak) bicak.gameObject.SetActive(v); }
        // uzaklığa göre yük: yalnız yakındakiler gölge atar, uzaktakilerin hareketi seyrek işlenir
        float aralik = .03f; bool golgeli = true; Renderer[] cz; public void Yuk(bool golge, bool uzak) { aralik = uzak ? .06f : .03f; if (golgeli == golge) return; golgeli = golge; if (cz == null) { cz = g.GetComponentsInChildren<Renderer>(true); cz = System.Array.FindAll(cz, r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off); } foreach (var r in cz) if (r) r.shadowCastingMode = golge ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }
        public void Goster(bool v) { if (acik == v) return; acik = v; kok.gameObject.SetActive(v); } public bool Acik => acik;
        public void Sil() { if (gr.IsValid()) gr.Destroy(); if (kok) { if (Application.isPlaying) Object.Destroy(kok.gameObject); else Object.DestroyImmediate(kok.gameObject); } }
        public void Yerlestir(Canli c, float ek = 0) { kok.localPosition = Zemin.Yer(c.x, c.y + ek, c.z); kok.localRotation = Quaternion.Euler(0, -c.rot * Mathf.Rad2Deg, 0); }

        public class Vurus { public string tur; public float sure, t, an; public System.Action f; public bool yan; public int no; }
        void Bas(int i, float oran, float agirlik) { kl[i].SetTime(Mathf.Clamp01(oran) * Klip[i].length * .999f); w[i] = agirlik; }
        static float Yer(int i, float k, float an) { var a = An[i]; return k < an ? Mathf.Lerp(a.x, a.y, k / an) : Mathf.Lerp(a.y, a.z, (k - an) / (1 - an)); }
        // kos: 0 duruyor, 1 koşuyor; ey: üstüne binen hareket, oran: klipteki yeri, ag: ağırlığı
        void Insan(float dt, float kos, float hiz, int ey, float oran, float ag)
        {
            for (int i = 0; i < N; i++) w[i] = 0; th += dt * hiz; float yur = Mathf.Clamp01(kos * 2.2f), ko = Mathf.Clamp01(kos * 2.2f - 1.2f); ag = Mathf.Clamp01(ag); float a0 = (1 - ag) * (1 - yur), a1 = (1 - ag) * yur * (1 - ko), a2 = (1 - ag) * yur * ko;
            if (a0 > 0) Bas(Dur, Mathf.Repeat(th / Klip[Dur].length, 1), a0); float f = Mathf.Repeat(th * 1.05f, 1); if (a1 > 0) Bas(Yuru, f, a1); if (a2 > 0) Bas(Kos, Mathf.Repeat(th * 1.45f, 1), a2); if (ag > 0) Bas(ey, oran, w[ey] + ag); Isle();
        }
        void Isle() { for (int i = 0; i < w.Length; i++) mix.SetInputWeight(i, w[i]); gr.Evaluate(0); }
        static void Cevir(Transform k, Transform uc, Vector3 yon, float ag) { k.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(uc.position - k.position, yon), ag) * k.rotation; }
        // yay germe: sol kol ileri, sağ el çeneye
        void Ger(float ag) { if (ag <= 0) return; var f = kok.forward; var r = kok.right; Cevir(su, sa, f + Vector3.up * .06f, ag); Cevir(sa, sel, f + Vector3.up * .06f, ag); Cevir(gu, ga, r * .85f - f * .1f + Vector3.up * .12f, ag); Cevir(ga, ga.GetChild(0), bas.position + f * .16f + r * .06f - Vector3.up * .1f - ga.position, ag); }

        /// Kahraman: yürüme, vurma, yetenek, atılma, ölüm
        public void Kahraman(string cls, float t, ref float run, ref float ph, float mv, Vurus v, float dt, float atil = 0, float olu = 0)
        {
            run = Mathf.Lerp(run, mv, Mathf.Min(1, dt * 10)); if (an == null) return; int ey = Dur; float o = 0, ag = 0, gy = 0, ger = 0;
            if (olu > 0) { ey = Ol; o = olu / 1.1f; ag = Mathf.Clamp01(olu * 8); }
            else if (atil > 0) { ey = Yuvarlan; o = Mathf.Lerp(.05f, .5f, atil); ag = 1; }
            else if (v != null)
            {
                float k = Mathf.Clamp01(v.t / v.sure); ag = Kural.Yumusak(0, .1f, k) * (1 - Kural.Yumusak(.82f, 1, k)); if (v.tur == "firtina") { ey = V3; o = .42f; gy = -k * Mathf.PI * 8; } else { ey = v.tur is "slam" or "kalkan" ? Agir : cls == "kam" ? v.no == 0 ? Agir : V2 : v.no == 1 ? V1 : v.no == 2 ? V2 : V3; o = Yer(ey, k, Mathf.Max(.05f, v.an)); }
                if (cls == "avci") { ger = ag; ag = 0; }
            }
            Insan(dt, run, 1, ey, o, ag); Ger(ger); g.transform.localRotation = Quaternion.Euler(0, gy * Mathf.Rad2Deg, 0);
        }
        // uzaktakiler ve kalabalık iki karede bir işlenir
        bool Sira(ref float dt) { if (an == null || !acik) return false; bekle += dt; if (bekle < aralik) return false; dt = bekle; bekle = 0; return true; }
        /// Deneme çekimi: yaratık durur ya da yürür
        public void Yaratik(float yuru, float dt) { if (an == null) return; if (insan) Insan(dt, yuru, 1, Dur, 0, 0); else { th += dt; for (int i = 0; i < w.Length; i++) { w[i] = i == 0 ? 1 : 0; kl[i].SetTime(yuru > 0 ? (4 + Mathf.Repeat(th * 15, 7)) / 30f : Mathf.PingPong(th * 2.4f, 2.9f) / 30f); } Isle(); } }
        public void Bot(Bot b, float dt)
        {
            b.run = Mathf.Lerp(b.run, b.mv > 0 ? 1 : 0, Mathf.Min(1, dt * 9)); if (!Sira(ref dt)) return; if (b.olu) { Insan(dt, 0, 1, Ol, b.yatT / 1.1f, 1); return; } float k = b.act > 0 ? 1 - b.act / .4f : 0, ag = b.act > 0 ? Kural.Yumusak(0, .15f, k) * (1 - Kural.Yumusak(.75f, 1, k)) : 0; bool av = b.cls.ad == "avci"; Insan(dt, b.run, .94f, V2, Yer(V2, k, .4f), av ? 0 : ag); if (av) Ger(ag);
        }
        public void Dusman(Mob e, float t, float dt)
        {
            if (!Sira(ref dt)) return; if (kurt) { Kurt(e, dt); return; }
            bool bas = e.tur.bas || e.tur.klip == "agir"; int ey = bas ? Agir : V1; float o = 0, ag = 0; if (e.olu) { ey = Ol; o = e.cik / 1.1f; ag = 1; } else if (e.stun > 0) { ey = Darbe; o = .5f + .2f * Mathf.Sin(t * 7); ag = .9f; } else if (e.dal > 0) { ey = Agir; o = .5f; ag = 1; } else if (e.wind > 0) { float k = 1 - e.wind / e.windT; o = Mathf.Lerp(An[ey].x, An[ey].y, k * k); ag = Mathf.Clamp01(k * 5); } else if (e.act > 0) { float k = 1 - e.act / .3f; o = Mathf.Lerp(An[ey].y, An[ey].z, k); ag = 1 - k * k; } else if (e.hitT > 0) { ey = Darbe; o = .4f; ag = .5f; }
            Insan(dt, e.mv * (bas ? .5f : .55f), bas ? .75f : 1.1f, ey, o, ag);
        }
        // kurt klibi tek parça: 1-4 duruş, 5-12 koşu, 13-17 ısırık, 18-28 ölüm (saniyede 30 kare)
        void Kurt(Mob e, float dt)
        {
            void K(int i, float kare, float a) { kl[i].SetTime((kare - 1) / 30f); w[i] = a; } w[0] = w[1] = w[2] = 0; th += dt; if (e.olu) { K(0, Mathf.Lerp(18, 28, Mathf.Clamp01(e.cik / .8f)), 1); Isle(); return; } e.run = Mathf.Lerp(e.run, e.dal > 0 ? 1 : Mathf.Min(1, e.mv * 1.6f), Mathf.Min(1, dt * 9));
            float kos = 5 + Mathf.Repeat(th * (e.mv > .6f || e.dal > 0 ? 15 : 8), 8), b = Mathf.Max(0, kos - 12), vur = e.wind > 0 ? 1 - e.wind / e.windT : e.act > 0 ? 1 : 0; if (vur > 0) { float kr = e.wind > 0 ? Mathf.Lerp(13, 14.6f, vur) : Mathf.Lerp(15, 17, 1 - e.act / .3f); K(0, kr, 1); } else { float d = Mathf.PingPong(th * 2.4f, 2.9f); K(0, 1 + d, 1 - e.run); K(1, Mathf.Min(12, kos), e.run * (1 - b)); K(2, 5, e.run * b); }
            Isle();
        }
    }

    public class Canli { public float x, y, z, rot, hp, max, r = .4f, mv, ph, run; public bool olu; public string ad; public Model m; public Transform golge; }
    public class Mob : Canli { public Tur tur; public Alan alan; public int lv, dalga; public float dmg, kovT, vazT, cd, cd2, stun, mark, hitT, born, act, wind, windT = .42f, kx, kz, hx, hz, wx, wz, cik, dal, dalT, dx, dz, zip, boy = 1; public bool gez, soruldu, sefi, ozel, vurdu, ofke; public Canli hedef; public Mob sahip; public readonly HashSet<Canli> by = new(); public readonly Dictionary<Canli, float> hasar = new(), vuran = new(); public float kabukT; public int devNo; }
    public class Bot : Canli { public Mob devT, yerDev; public bool yerli; public float yerT; public Sinif cls; public int lv = 1, i, oldurme, amac; public float str, cd, act, xp, ox, oz, yan, takil, ld = 99, yatT, becT, yaraT; public bool takim; public Alan f; public Mob t; }
}
