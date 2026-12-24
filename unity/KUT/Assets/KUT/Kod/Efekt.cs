using System; using System.Collections.Generic; using UnityEngine; using UnityEngine.Rendering;

namespace Kut
{
    /// Kıvılcım, halka, ışık sütunu, vurma izi. Konumlar web yönündedir.
    public class Efekt
    {
        const int N = 360; struct Z { public Vector3 p, v; public float l, m; public Color c; }
        readonly Z[] z = new Z[N]; int s; readonly Mesh ag; readonly Vector3[] P = new Vector3[N * 4]; readonly Color[] C = new Color[N * 4]; readonly Transform ust; readonly Material mat, golgeMat; Material izMat; readonly MaterialPropertyBlock mb = new(); static readonly int Gun = Shader.PropertyToID("_Gun");
        class Sekil { public GameObject g; public MeshRenderer r; public float t, d; public Action<Transform, float> f; public Func<float, float> a; public Color c; public Action son; }
        readonly List<Sekil> sk = new(); readonly Dictionary<string, Mesh> M = new(); readonly Dictionary<string, Stack<GameObject>> havuz = new();
        public Efekt(Transform ust, Material mat, Material golge)
        {
            this.ust = ust; this.mat = mat; golgeMat = golge; ag = new Mesh { name = "Kivilcim" }; ag.MarkDynamic(); var U = new Vector2[N * 4]; var T = new int[N * 6]; for (int i = 0; i < N; i++) { U[i * 4] = new(-1, -1); U[i * 4 + 1] = new(1, -1); U[i * 4 + 2] = new(1, 1); U[i * 4 + 3] = new(-1, 1); int k = i * 6, v = i * 4; T[k] = v; T[k + 1] = v + 1; T[k + 2] = v + 2; T[k + 3] = v; T[k + 4] = v + 2; T[k + 5] = v + 3; }
            ag.vertices = P; ag.uv = U; ag.colors = C; ag.triangles = T; ag.bounds = new Bounds(Vector3.zero, Vector3.one * 400); var g = new GameObject("Kivilcim"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = ag; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            M["hedef"] = Halka(.86f, 1, 40, 0, 6.2832f); M["arka"] = Halka(1.12f, 1.3f, 24, Mathf.PI - 1.14f, 2.28f); M["halka"] = Halka(.93f, 1, 48, 0, 6.2832f); M["disk"] = Halka(0, 1, 32, 0, 6.2832f); M["yay"] = Halka(.9f, 2.5f, 20, -1.15f, 2.3f); M["tur"] = Halka(1.1f, 3, 32, 0, 6.2832f); M["sutun"] = Sutun(); M["kure"] = Kure(); M["ok"] = Cubuk(); M["serit"] = Bitir(new() { new(-.5f, 0, 0), new(.5f, 0, 0), new(.5f, 0, 1), new(-.5f, 0, 1) }, new() { 0, 2, 1, 0, 3, 2 }); M["kutu"] = Kutu(); M["iz"] = Bitir(new() { new(0, 0, .9f), new(.85f, 0, -.1f), new(.85f, 0, -.65f), new(0, 0, .3f), new(-.85f, 0, -.65f), new(-.85f, 0, -.1f) }, new() { 0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 5 });
        }
        static Mesh Bitir(List<Vector3> v, List<int> t) { var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); var c = new Color[v.Count]; Array.Fill(c, Color.white); m.colors = c; m.uv = new Vector2[v.Count]; m.RecalculateBounds(); return m; }
        // yerde yatan halka dilimi; açı 0 ileri (+z) yönüdür
        static Mesh Halka(float a, float b, int n, float bas, float boy) { var v = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i <= n; i++) { float q = bas + boy * i / n; var d = new Vector3(Mathf.Sin(q), 0, Mathf.Cos(q)); v.Add(d * a); v.Add(d * b); if (i < n) { int k = i * 2; t.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); } } return Bitir(v, t); }
        static Mesh Sutun() { var v = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i <= 10; i++) { float q = i / 10f * 6.2832f; v.Add(new(Mathf.Sin(q) * .8f, 0, Mathf.Cos(q) * .8f)); v.Add(new(Mathf.Sin(q) * .5f, 9, Mathf.Cos(q) * .5f)); if (i < 10) { int k = i * 2; t.AddRange(new[] { k, k + 1, k + 3, k, k + 3, k + 2 }); } } var m = Bitir(v, t); var c = m.colors; for (int i = 1; i < c.Length; i += 2) c[i].a = 0; m.colors = c; return m; }
        static Mesh Kure() { var v = new List<Vector3> { new(0, .17f, 0), new(0, -.17f, 0) }; var t = new List<int>(); for (int i = 0; i < 6; i++) v.Add(new(Mathf.Sin(i * 1.0472f) * .17f, 0, Mathf.Cos(i * 1.0472f) * .17f)); for (int i = 0; i < 6; i++) { int a = 2 + i, b = 2 + (i + 1) % 6; t.AddRange(new[] { 0, a, b, 1, b, a }); } return Bitir(v, t); }
        static Mesh Kutu() { var v = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i < 8; i++) v.Add(new((i & 1) > 0 ? .2f : -.2f, (i & 2) > 0 ? .28f : 0, (i & 4) > 0 ? .15f : -.15f)); t.AddRange(new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 }); return Bitir(v, t); }
        static Mesh Cubuk() { var v = new List<Vector3> { new(-.03f, 0, -.45f), new(.03f, 0, -.45f), new(0, 0, .5f), new(0, -.03f, -.45f), new(0, .03f, -.45f), new(0, 0, .5f) }; return Bitir(v, new List<int> { 0, 2, 1, 3, 5, 4 }); }

        public void Sac(float x, float y, float zz, int n, string renk, float hiz = 4, float yukari = 3, float omur = .6f)
        { var c = Kural.Renk(renk).linear; for (int i = 0; i < n; i++) { float a = Kural.R(0, 6.28f), q = Kural.R(.3f, 1) * hiz, l = omur * Kural.R(.6f, 1.2f); z[s] = new Z { p = Zemin.Yer(x, y, zz), v = new(Mathf.Cos(a) * q, Kural.R(.2f, 1) * yukari, Mathf.Sin(a) * q), l = l, m = l, c = c }; s = (s + 1) % N; } }
        public Transform Ekle(string tur, string renk, float sure, Action<Transform, float> f, Func<float, float> alfa, Action son = null)
        {
            GameObject g; if (havuz.TryGetValue(tur, out var h) && h.Count > 0) { g = h.Pop(); g.SetActive(true); g.GetComponent<MeshRenderer>().sharedMaterial = mat; } else { g = new GameObject(tur); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = M[tur]; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; }
            g.transform.localScale = Vector3.one; g.transform.localRotation = Quaternion.identity; var k = new Sekil { g = g, r = g.GetComponent<MeshRenderer>(), d = sure, f = f, a = alfa, c = Kural.Renk(renk).linear, son = son }; sk.Add(k); Boya(k, 0); f?.Invoke(g.transform, 0); return g.transform;
        }
        void Boya(Sekil k, float o) { var c = k.c; c.a = k.a(o); mb.SetColor(Gun, c); k.r.SetPropertyBlock(mb); }
        public void Halka(float x, float zz, float r, string renk, float d = .5f) => Ekle("halka", renk, d, (t, k) => t.localScale = Vector3.one * (Mathf.Lerp(.3f, 1, Mathf.Sqrt(k)) * r), k => .6f * (1 - k)).SetLocalPositionAndRotation(Zemin.Yatir(x, zz, r * .8f, .13f).p, Zemin.Yatir(x, zz, r * .8f, .13f).q);
        public void Isik(float x, float zz, string renk) => Ekle("sutun", renk, 1.1f, (t, k) => t.localScale = new(1 - k * .7f, 1, 1 - k * .7f), k => .085f * (1 - k)).localPosition = Zemin.Yer(x, Zemin.Yuk(x, zz), zz);
        public Transform Golge(float r, Transform kok) { var g = new GameObject("Golge"); g.transform.SetParent(kok, false); g.transform.localPosition = Vector3.up * .05f; g.transform.localScale = Vector3.one * r * 1.25f; g.AddComponent<MeshFilter>().sharedMesh = M["disk"]; var q = g.AddComponent<MeshRenderer>(); q.sharedMaterial = golgeMat; q.shadowCastingMode = ShadowCastingMode.Off; return g.transform; }
        public void Ilerle(float dt, Camera cam)
        {
            var sag = cam.transform.right; var yu = cam.transform.up; for (int i = 0; i < N; i++) { ref var o = ref z[i]; int k = i * 4; if (o.l <= 0) { P[k] = P[k + 1] = P[k + 2] = P[k + 3] = Vector3.zero; continue; } o.l -= dt; o.v.y -= 9 * dt; o.p += o.v * dt; float b = .13f * Mathf.Clamp01(o.l / o.m * 2), a = Mathf.Clamp01(o.l / o.m); var x = sag * b; var y = yu * b; P[k] = o.p - x - y; P[k + 1] = o.p + x - y; P[k + 2] = o.p + x + y; P[k + 3] = o.p - x + y; var c = o.c; c.a = a; C[k] = C[k + 1] = C[k + 2] = C[k + 3] = c; }
            ag.vertices = P; ag.colors = C; for (int i = sk.Count; i-- > 0;) { var k = sk[i]; k.t += dt; if (k.t >= k.d) { sk.RemoveAt(i); k.g.SetActive(false); if (!havuz.TryGetValue(k.g.name, out var h)) havuz[k.g.name] = h = new(); h.Push(k.g); k.son?.Invoke(); continue; } float q = k.t / k.d; k.f?.Invoke(k.g.transform, q); Boya(k, q); }
        }
        Material SonMat { get { if (!izMat) { izMat = new Material(mat); izMat.SetFloat("_Son", 10); } return izMat; } }
        // yerdeki kırmızı uyarı: çimende okunsun diye üstüne eklenmez, boyanır
        public Transform Uyar(string tur, float sure, Action<Transform, float> f, float alfa) { var t = Ekle(tur, "#e01c10", sure, f, k => alfa * Mathf.Min(1, (1 - k) * 6), () => { }); t.GetComponent<MeshRenderer>().sharedMaterial = SonMat; return t; }
        Transform hh, ha; public void HedefCiz(Mob m, bool vuruyor, float t, bool arkada = false)
        {
            // büyük düşmanın arkasında altın yay: oradan vuran daha çok vurur
            bool ar = m != null && Oyun.Buyuk(m); if (!ha) { var g = new GameObject("ArkaYay"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = M["arka"]; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = SonMat; r.shadowCastingMode = ShadowCastingMode.Off; ha = g.transform; } if (ha.gameObject.activeSelf != ar) ha.gameObject.SetActive(ar); if (ar) { float ab = m.r + .55f; var (ap, aq) = Zemin.Yatir(m.x, m.z, ab, .14f); ha.localPosition = ap; ha.localRotation = aq * Quaternion.Euler(0, -m.rot * Mathf.Rad2Deg, 0); ha.localScale = Vector3.one * ab * (arkada ? 1 + .04f * Mathf.Sin(t * 8) : 1); mb.SetColor(Gun, arkada ? new Color(1, .72f, .12f, .95f) : new Color(1, .62f, .1f, .5f)); ha.GetComponent<MeshRenderer>().SetPropertyBlock(mb); }
            if (!hh) { var g = new GameObject("HedefHalka"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = M["hedef"]; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = SonMat; r.shadowCastingMode = ShadowCastingMode.Off; hh = g.transform; }
            if (hh.gameObject.activeSelf != (m != null)) hh.gameObject.SetActive(m != null); if (m == null) return; var (hp, hq) = Zemin.Yatir(m.x, m.z, m.r + .45f, .12f); hh.localPosition = hp; hh.localRotation = hq; hh.localScale = Vector3.one * (m.r + .45f) * (1 + (vuruyor ? .06f * Mathf.Sin(t * 9) : 0)); mb.SetColor(Gun, vuruyor ? new Color(.9f, .05f, .02f, .95f) : new Color(.95f, .35f, .08f, .7f)); hh.GetComponent<MeshRenderer>().SetPropertyBlock(mb);
        }
        public Transform IzOku() { var g = new GameObject("IzOku"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = M["iz"]; var r = g.AddComponent<MeshRenderer>(); if (!izMat) { izMat = new Material(mat); izMat.SetFloat("_Son", 10); } r.sharedMaterial = izMat; r.shadowCastingMode = ShadowCastingMode.Off; mb.SetColor(Gun, new Color(1, .42f, .03f, .85f)); r.SetPropertyBlock(mb); g.SetActive(false); return g.transform; }
        public void Temizle() { for (int i = 0; i < N; i++) z[i].l = 0; foreach (var k in sk) { k.g.SetActive(false); if (!havuz.TryGetValue(k.g.name, out var h)) havuz[k.g.name] = h = new(); h.Push(k.g); } sk.Clear(); }
    }
}
