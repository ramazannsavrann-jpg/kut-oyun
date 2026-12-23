using System.Collections.Generic; using UnityEngine; using UnityEngine.Rendering;

namespace Kut
{
    /// Bir karakterin eklemleri ve duruşu. Açılar web denemesindeki pose() ile aynıdır.
    public class Model
    {
        public GameObject g; public Transform kok, govde, bas, solKol, sagKol, solBacak, sagBacak, solDiz, sagDiz, pelerin, a, b; readonly Dictionary<Transform, Quaternion> dur = new(); readonly Renderer[] rs;
        public Model(GameObject parca, Transform ust)
        {
            g = Object.Instantiate(parca, ust); g.name = parca.name; kok = new GameObject("Kok").transform; kok.SetParent(ust, false); g.transform.SetParent(kok, false); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity; rs = g.GetComponentsInChildren<Renderer>();
            Transform B(string n) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == n) { dur[t] = t.localRotation; return t; } return null; }
            govde = B("Govde"); bas = B("Bas"); solKol = B("SolKol"); sagKol = B("SagKol"); solBacak = B("SolBacak"); sagBacak = B("SagBacak"); solDiz = B("SolDiz"); sagDiz = B("SagDiz"); pelerin = B("Pelerin"); a = B("BacakA"); b = B("BacakB");
        }
        public void Goster(bool v) { if (kok.gameObject.activeSelf != v) kok.gameObject.SetActive(v); }
        public void Sil() { if (kok) { if (Application.isPlaying) Object.Destroy(kok.gameObject); else Object.DestroyImmediate(kok.gameObject); } }
        // web açıları (radyan, XYZ) -> Unity: y ve z ters
        public void Don(Transform t, float x, float y = 0, float z = 0) { if (t) t.localRotation = dur[t] * Quaternion.AngleAxis(x * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-y * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-z * Mathf.Rad2Deg, Vector3.forward); }
        public void Yerlestir(Canli c, float ek = 0) { kok.localPosition = Zemin.Yer(c.x, c.y + ek, c.z); kok.localRotation = Quaternion.Euler(0, -c.rot * Mathf.Rad2Deg, 0); }

        public class Vurus { public string tur; public float sure, t, an; public System.Action f; public bool yan; }
        /// Kahraman duruşu: yürüme, vurma, yetenekler
        public void Kahraman(string cls, float t, ref float run, ref float ph, float mv, Vurus v, float dt)
        {
            run = Mathf.Lerp(run, mv, Mathf.Min(1, dt * 10)); ph += dt * 10.5f * Mathf.Max(.3f, run); float A = run, s = Mathf.Sin(ph), q = Mathf.Sin(t * 1.5f), c = Mathf.Cos(ph);
            Don(solBacak, -s * .8f * A); Don(sagBacak, s * .8f * A); Don(solDiz, Mathf.Max(0, c) * 1.25f * A + .06f); Don(sagDiz, Mathf.Max(0, -c) * 1.25f * A + .06f);
            float bx = .16f * A, rx = q * .02f + s * .22f * A, ry = 0, rz = 0, lx = -q * .015f - s * .18f * A, ly = 0, gy = 0, gz = 0; Don(bas, .06f * A + q * .015f, Mathf.Sin(t * .45f) * .16f * (1 - A)); Don(pelerin, (.42f + .07f * Mathf.Sin(ph * 1.9f)) * A + .03f * q, 0, .06f * s * A);
            if (v != null)
            {
                float k = Mathf.Clamp01(v.t / v.sure), sw = k < v.an ? -Kural.Yumusak(0, v.an, k) * .75f : Mathf.Lerp(-.75f, 1.45f, Kural.Yumusak(v.an, v.an + .22f, k)) * (1 - Kural.Yumusak(.72f, 1, k));
                if (v.tur == "firtina") { gy = -k * Mathf.PI * 6; rx = .9f; rz = -.7f; } else if (v.tur == "kalkan") { lx = -Mathf.Sin(k * Mathf.PI); ly = -Mathf.Sin(k * Mathf.PI) * .6f; gz = Mathf.Sin(k * Mathf.PI) * .5f; }
                else if (cls == "avci") { lx = -1.05f * Mathf.Sin(Mathf.Min(1, k * 1.6f) * Mathf.PI / 2) * (1 - Kural.Yumusak(.8f, 1, k)); ly = -.35f; gy = -.2f; } else if (cls == "kam") { rx += sw * .35f; ry = -sw * .3f; lx = -.15f * Mathf.Sin(k * Mathf.PI); }
                else { float f = v.tur == "slam" ? 1.35f : 1; rx = sw * f; rz = v.yan ? .35f * sw : -.2f * sw; gy = (v.yan ? -.35f : .35f) * sw * .8f; bx += Mathf.Max(0, sw) * .2f; }
            }
            Don(govde, bx); Don(sagKol, rx, ry, rz); Don(solKol, lx, ly); g.transform.localPosition = new(0, Mathf.Abs(c) * .07f * A, gz); g.transform.localRotation = Quaternion.Euler(0, -gy * Mathf.Rad2Deg, 0);
        }
        /// Botun duruşu: gövde, iki bacak, sağ kol
        public void Bot(Bot b, float dt)
        {
            b.run = Mathf.Lerp(b.run, b.mv > 0 ? 1 : 0, Mathf.Min(1, dt * 9)); b.ph += dt * 10 * Mathf.Max(.2f, b.run); float s = Mathf.Sin(b.ph) * .75f * b.run, k = 1 - b.act / .4f, arm = b.act > 0 ? Mathf.Lerp(-.6f, 1.3f, Kural.Yumusak(.2f, .6f, k)) * (1 - Kural.Yumusak(.7f, 1, k)) : Mathf.Sin(b.ph) * .2f * b.run; if (b.cls.ad == "avci") arm *= -.3f;
            Don(solBacak, -s); Don(sagBacak, s); Don(sagKol, arm); Don(govde, .12f * b.run); if (govde) govde.localPosition = new(0, Mathf.Abs(Mathf.Cos(b.ph)) * .06f * b.run, 0);
        }
        public void Dusman(Mob e, float t, float dt)
        {
            if (e.tur.spd > 0) e.ph += dt * (e.tur.ad == "yonga" ? 9 : 12) * Mathf.Max(.1f, e.mv); if (e.tur.ad == "konco") { float q = Mathf.Sin(e.ph * .6f) * .55f * e.mv, up = e.wind > 0 ? 1 - e.wind / .85f : 0, dn = e.act > 0 ? e.act / .3f : 0, n = Mathf.Sin(t * 1.1f) * .03f; Don(solBacak, q); Don(sagBacak, -q); Don(sagKol, n - up * 1.5f + dn * .8f); Don(solKol, n - up * 1.7f + dn * .7f); Don(govde, -up * .15f + dn * .25f, 0, e.stun > 0 ? Mathf.Sin(t * 9) * .06f : 0); Don(bas, n, Mathf.Sin(t * .5f) * .22f); return; }
            float s = Mathf.Sin(e.ph) * .8f * e.mv; Don(a, s); Don(b, -s); if (!govde) return;
            float y = e.tur.ad == "yonga" ? Mathf.Abs(Mathf.Cos(e.ph)) * .1f * e.mv : Mathf.Abs(Mathf.Sin(e.ph)) * .07f * e.mv; if (a) govde.localPosition = new(0, y, 0); e.egim = Mathf.Lerp(e.egim, (e.wind > 0 ? -.25f : 0) + (e.act > 0 ? .45f : 0), Mathf.Min(1, dt * 16)); Don(govde, e.egim, 0, e.stun > 0 ? Mathf.Sin(t * 14) * .1f : 0);
        }
        /// Kalabalık için hafif kopya: gövde, iki bacak ve sağ kol tek tek birleşir, metal de mat malzemeye iner
        public static GameObject Hafiflet(GameObject parca, Material mat, Material koz)
        {
            var g = Object.Instantiate(parca); g.transform.position = Vector3.zero; g.transform.rotation = Quaternion.identity; var son = new GameObject(parca.name + "Hafif"); var adlar = new[] { "SolBacak", "SagBacak", "SagKol", "Govde" }; var yer = new Dictionary<string, Transform>(); foreach (var t in g.GetComponentsInChildren<Transform>(true)) foreach (var n in adlar) if (t.name == n && n != "Govde") yer[n] = t;
            string Kim(Transform t) { for (; t; t = t.parent) if (t.name != "Govde" && yer.ContainsKey(t.name)) return t.name; return "Govde"; }
            var top = new Dictionary<(string, bool), List<CombineInstance>>(); foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) { var k = (Kim(r.transform), r.sharedMaterial == koz); var o = k.Item1 == "Govde" ? Matrix4x4.identity : Matrix4x4.Translate(-yer[k.Item1].position); if (!top.TryGetValue(k, out var l)) top[k] = l = new(); l.Add(new CombineInstance { mesh = r.GetComponent<MeshFilter>().sharedMesh, transform = o * r.transform.localToWorldMatrix }); }
            foreach (var n in adlar) { var t = new GameObject(n).transform; t.SetParent(son.transform, false); if (n != "Govde") t.localPosition = yer[n].position; foreach (var e in new[] { false, true }) if (top.TryGetValue((n, e), out var l)) { var m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.CombineMeshes(l.ToArray(), true, true); m.UploadMeshData(true); var p = new GameObject("parca"); p.transform.SetParent(t, false); p.AddComponent<MeshFilter>().sharedMesh = m; var r = p.AddComponent<MeshRenderer>(); r.sharedMaterial = e ? koz : mat; r.shadowCastingMode = e ? ShadowCastingMode.Off : ShadowCastingMode.On; } }
            if (Application.isPlaying) Object.Destroy(g); else Object.DestroyImmediate(g); son.SetActive(false); return son;
        }
    }

    public class Canli { public float x, y, z, rot, hp, max, r = .4f, mv, ph, run; public bool olu; public string ad; public Model m; public Transform golge; }
    public class Mob : Canli { public Tur tur; public Alan alan; public int lv, dalga; public float dmg, cd, stun, mark, hitT, born, act, wind, kx, kz, hx, hz, wx, wz, cik, egim; public bool gez, soruldu; public Canli hedef; public Mob sahip; public readonly HashSet<Canli> by = new(); }
    public class Bot : Canli { public Sinif cls; public int lv = 1, i, oldurme, amac; public float str, cd, act, xp, ox, oz, yan, takil, ld = 99; public Alan f; public Mob t; }
}
