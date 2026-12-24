using System; using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEngine; using UnityEngine.Rendering;

namespace Kut.Duzenleyici
{
    /// Kostüm, silah görünüşü ve ışık ağlarını hazır parçaya çevirir (Resources/Gorunus): KostumKur.Kur. Kahraman modelleri değişince yeniden çalıştır.
    public static class KostumKur
    {
        const string K = "Assets/KUT/", D = K + "Gercek/Doku/", R = K + "Resources/Gorunus/"; static void Say(string s) => Debug.Log("KUT: " + s);
        static Texture2D T(string n) { if (n == null) return null; var t = AssetDatabase.LoadAssetAtPath<Texture2D>(D + n + ".png"); if (!t) Say("DOKU YOK " + n); return t; }
        static Material Lit(string ad, string r, string n = null, string m = null, float par = .3f, float met = 0, Color? c = null, bool iki = false) { var x = new Material(Shader.Find("Universal Render Pipeline/Lit")); x.SetTexture("_BaseMap", T(r)); x.SetColor("_BaseColor", c ?? Color.white); if (n != null) { x.SetTexture("_BumpMap", T(n)); x.EnableKeyword("_NORMALMAP"); } if (m != null) { x.SetTexture("_MetallicGlossMap", T(m)); x.EnableKeyword("_METALLICSPECGLOSSMAP"); x.SetFloat("_Smoothness", 1); } else { x.SetFloat("_Metallic", met); x.SetFloat("_Smoothness", par); } if (iki) x.SetFloat("_Cull", 0); AssetDatabase.CreateAsset(x, R + ad + ".mat"); return x; }
        static Vector3 El(Animator a, bool sol) => a.GetBoneTransform(sol ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand).position;
        /// Işık ağı: normaller birleştirilir ki kabuk çatlamasın; renk.r namlu boyunca 0-1. T_ ağı yalnız ışıyan yerin noktaları (kıvılcım çıkışı)
        static void IsikAg(string ad, Mesh kay, Func<Vector3, float> boy)
        {
            var v = kay.vertices; var n = kay.normals; var s = new Dictionary<Vector3Int, Vector3>(); Vector3Int Ky(Vector3 p) => Vector3Int.RoundToInt(p * 900); for (int i = 0; i < v.Length; i++) s[Ky(v[i])] = s.GetValueOrDefault(Ky(v[i])) + n[i]; var y = new Dictionary<Vector3Int, int>(); var V = new List<Vector3>(); var N = new List<Vector3>(); var C = new List<Color>(); var e = new int[v.Length];
            for (int i = 0; i < v.Length; i++) { var k = Ky(v[i]); if (!y.TryGetValue(k, out e[i])) { e[i] = y[k] = V.Count; V.Add(v[i]); N.Add(s[k].normalized); C.Add(new Color(Mathf.Clamp01(boy(v[i])), 0, 0, 1)); } }
            var u = new List<int>(); for (int k = 0; k < kay.subMeshCount; k++) { var t = kay.GetTriangles(k); for (int i = 0; i < t.Length; i += 3) { int a = e[t[i]], b = e[t[i + 1]], c = e[t[i + 2]]; if (a != b && b != c && a != c && C[a].r + C[b].r + C[c].r > 0) { u.Add(a); u.Add(b); u.Add(c); } } }
            var m = new Mesh { name = "I_" + ad, indexFormat = V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.SetVertices(V); m.SetNormals(N); m.SetColors(C); m.SetTriangles(u, 0); m.RecalculateBounds(); AssetDatabase.CreateAsset(m, R + "I_" + ad + ".asset"); var np = V.Where((_, i) => C[i].r > .05f).ToArray(); var tz = new Mesh { name = "T_" + ad, vertices = np, normals = np.Select(_ => Vector3.up).ToArray(), triangles = new[] { 0, 1, 2 } }; AssetDatabase.CreateAsset(tz, R + "T_" + ad + ".asset"); Say($"ışık ağı {ad}: {u.Count / 3} üçgen");
        }
        static GameObject Hazir(string ad) { var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(K + "Gercek/Hazir/" + ad + ".prefab")); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); return g; }
        static void Kaydet(GameObject g, string ad) { PrefabUtility.SaveAsPrefabAsset(g, R + ad + ".prefab"); UnityEngine.Object.DestroyImmediate(g); }
        public static void Kur()
        {
            if (AssetDatabase.IsValidFolder(K + "Resources/Gorunus")) foreach (var f in Directory.GetFiles(R).Where(f => !f.EndsWith(".meta") && !f.EndsWith(".png"))) AssetDatabase.DeleteAsset(f); else AssetDatabase.CreateFolder(K + "Resources", "Gorunus");
            AssetDatabase.CreateAsset(new Material(Shader.Find("Kut/Isik")), R + "isik.mat"); var silah = new Dictionary<string, (Mesh m, Material[] mt)>();
            foreach (var (ad, c) in new[] { ("Alp", "alp"), ("Kam", "kam"), ("Avci", "avci"), ("Ocakli", "ocakli") })
            {
                var g = Hazir(ad); var an = g.GetComponentInChildren<Animator>(); var r = g.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(x => x.name == "SilahAsil"); var el = El(an, c == "avci"); var m = new Mesh(); r.BakeMesh(m, true); var M = Matrix4x4.Translate(-el) * Matrix4x4.TRS(r.transform.position, r.transform.rotation, r.transform.lossyScale); m.vertices = m.vertices.Select(p => M.MultiplyPoint3x4(p)).ToArray(); m.normals = m.normals.Select(p => M.MultiplyVector(p).normalized).ToArray(); m.RecalculateTangents(); m.RecalculateBounds(); var kul = Enumerable.Range(0, m.subMeshCount).SelectMany(k => m.GetTriangles(k)).Distinct().Select(i => m.vertices[i]).ToArray(); Vector3 lo = kul.Aggregate(Vector3.Min), hi = kul.Aggregate(Vector3.Max), b = hi - lo; int e = b.x > b.y && b.x > b.z ? 0 : b.y > b.z ? 1 : 2;
                // ağır uç: asanın başı, çekicin başı; kılıçta elden uzak uç
                float Gen(bool ust) { var q = kul.Where(p => ust ? p[e] > hi[e] - b[e] * .16f : p[e] < lo[e] + b[e] * .16f).ToArray(); int i = (e + 1) % 3, j = (e + 2) % 3; return q.Max(p => p[i]) - q.Min(p => p[i]) + q.Max(p => p[j]) - q.Min(p => p[j]); } bool yk = c == "alp" ? Mathf.Abs(hi[e]) > Mathf.Abs(lo[e]) : Gen(true) > Gen(false); float bas = c switch { "alp" => .24f, "avci" => -.3f, "kam" => .74f, _ => .66f };
                IsikAg(c, m, p => { float t = (p[e] - lo[e]) / b[e]; if (!yk && c != "avci") t = 1 - t; return (t - bas) / (1 - bas); }); Say($"{c} silahı: lo {lo} hi {hi} eksen {e} uç {yk}"); m.name = "W_" + c; AssetDatabase.CreateAsset(m, R + "W_" + c + ".asset"); silah[c] = (m, r.sharedMaterials); { var w = new GameObject("W_" + c); w.AddComponent<MeshFilter>().sharedMesh = m; w.AddComponent<MeshRenderer>().sharedMaterials = r.sharedMaterials; Kaydet(w, "W_" + c); }
                if (c is "avci" or "ocakli")
                {
                    foreach (var q in Gorunus.Liste.Where(x => x.cls == c && x.tur == 0)) { var y = UnityEngine.Object.Instantiate(g); y.name = q.id; string rk = q.id[(c.Length + 1)..]; var on = new Dictionary<Material, Material>(); foreach (var s in y.GetComponentsInChildren<SkinnedMeshRenderer>(true)) s.sharedMaterials = s.sharedMaterials.Select(x => { if (on.TryGetValue(x, out var z)) return z; string n = x.GetTexture("_BaseMap") ? x.GetTexture("_BaseMap").name : ""; bool d = n is "avci_r" or "avci_bas_r" or "ocakli_zirh_r" or "ocakli_bez_r"; if (!d) return on[x] = x; z = new Material(x); if (c == "avci") { z.SetTexture("_BaseMap", T("kos_" + n[..^2] + "_" + rk + "_r")); if (n == "avci_r") z.SetColor("_BaseColor", Color.white); } else z.SetColor("_BaseColor", (rk, n == "ocakli_zirh_r") switch { ("altin", true) => new(1.7f, 1.05f, .32f), ("altin", _) => new(2.6f, .5f, .4f), ("gumus", true) => new(1.25f, 1.3f, 1.4f), ("gumus", _) => new(.7f, 1.3f, 2.8f), (_, true) => new(1.25f, .28f, .22f), _ => new(.5f, .5f, .5f) }); AssetDatabase.CreateAsset(z, AssetDatabase.GenerateUniqueAssetPath(R + q.id + ".mat")); return on[x] = z; }).ToArray(); Kaydet(y, q.id); }
                }
                else foreach (var q in Gorunus.Liste.Where(x => x.cls == c && x.tur == 0)) Giydir(q.id, c, g, an, silah[c]);
                UnityEngine.Object.DestroyImmediate(g);
            }
            string[] kl = { "sword_e", "sword_c_2", "sword_f", "sword_j_3", "sword_b", "sword_d_3", "sword_h_2" }; for (int i = 0; i < 7; i++)
            {
                string ob = kl[i][..7], id = "k" + (i + 1); var a = AssetDatabase.LoadAssetAtPath<GameObject>(K + "Gercek/Cevre/kos_" + ob + ".obj").GetComponentsInChildren<MeshFilter>(); var co = a.Select(f => new CombineInstance { mesh = f.sharedMesh, transform = f.transform.localToWorldMatrix }).ToArray(); var m = new Mesh { name = "S_" + id }; m.CombineMeshes(co, true); var b = m.bounds; const float boy = 1.18f; float o = boy / b.size.y;
                // kabza avuçta, uç ileri (T duruşunda), ağız yukarı aşağı
                var M = Matrix4x4.TRS(new Vector3(0, -.02f, 0), Quaternion.LookRotation(Vector3.right, Vector3.forward), Vector3.one * o) * Matrix4x4.Translate(-new Vector3(b.center.x, b.min.y + b.size.y * .11f, b.center.z)); var y0 = m.vertices; var boyR = y0.Select(p => ((p.y - b.min.y) / b.size.y - .27f) / .73f).ToArray(); m.vertices = y0.Select(p => M.MultiplyPoint3x4(p)).ToArray(); m.normals = m.normals.Select(p => M.MultiplyVector(p).normalized).ToArray(); m.RecalculateBounds(); m.RecalculateTangents(); AssetDatabase.CreateAsset(m, R + "S_" + id + ".asset");
                var ters = M.inverse; IsikAg(id, m, p => ((ters.MultiplyPoint3x4(p).y - b.min.y) / b.size.y - .27f) / .73f); var g = new GameObject(id); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = Lit(id, "kos_" + kl[i], null, null, .35f, .1f, new Color(1.25f, 1.25f, 1.25f)); Kaydet(g, id);
            }
            AssetDatabase.SaveAssets(); Say("görünüş parçaları hazır: " + Directory.GetFiles(R, "*.prefab").Length);
        }
        /// Yeni modeli giydirir: asıl silah ve başlangıç bıçağı elden ele aktarılır
        static void Giydir(string id, string c, GameObject asil, Animator aa, (Mesh m, Material[] mt) sl)
        {
            string rk = id[(c.Length + 1)..]; var ust = new GameObject(id); var f = c == "alp" ? "spartan" : "rahip"; var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(K + "Gercek/Kisi/" + f + ".fbx")); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.name = "Beden"; g.transform.SetParent(ust.transform, false); var an = g.GetComponentInChildren<Animator>(); Func<string, Material> mal; var on = new Dictionary<string, Material>();
            if (c == "alp") { var m = Lit(id, "kos_spartan_" + rk + "_r", "kos_spartan_n", "kos_spartan_m", 1, 0, null, true); mal = _ => m; }
            else
            {
                Color gum = new(1.7f, 1.7f, 1.8f), al = new(2.2f, 1.55f, .6f); var (cu, at, ba, mt) = rk switch { "duman" => (new Color(1.5f, 1.4f, 1.5f), Color.white, gum, .85f), "turkuaz" => (new Color(.9f, 1.7f, 1.9f), new Color(.12f, .9f, 1.1f), al, .9f), _ => (new Color(3.2f, 3, 2.7f), new Color(1.1f, .9f, .5f), al, .9f) };
                mal = n => { n = n.ToLower(); string k = n.Contains("helmet") ? "bas" : n.Contains("tunic") || n.Contains("metal") ? "atki" : n.Contains("stripes") ? "serit" : n == "body" ? "cubbe" : "beden"; if (!on.TryGetValue(k, out var m)) on[k] = m = k switch { "bas" => Lit(id + "_bas", "kos_rahip_bas_r", "kos_rahip_bas_n", null, .62f, mt, ba), "atki" => Lit(id + "_atki", "kos_rahip_atki_r", "kos_rahip_atki_n", null, .2f, 0, at, true), "serit" => Lit(id + "_serit", "kos_rahip_serit_r", "kos_rahip_serit_n", null, .5f, .6f, ba, true), "cubbe" => Lit(id + "_cubbe", "kos_rahip_cubbe_r", "kos_rahip_cubbe_n", null, .2f, 0, cu, true), _ => Lit(id + "_beden", "kos_rahip_beden_r", "kos_rahip_beden_n", null, .4f, 0, new Color(.32f, .3f, .33f)) }; return m; };
            }
            foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { r.sharedMaterials = r.sharedMaterials.Select(s => mal(s ? s.name : r.name)).ToArray(); r.updateWhenOffscreen = false; var b = r.localBounds; b.Expand(1.2f); r.localBounds = b; }
            var el = an.GetBoneTransform(HumanBodyBones.RightHand); var w = new GameObject("SilahAsil"); w.AddComponent<MeshFilter>().sharedMesh = sl.m; w.AddComponent<MeshRenderer>().sharedMaterials = sl.mt; w.transform.position = el.position; w.transform.SetParent(el, true); var bc = asil.GetComponentsInChildren<Transform>(true).First(t => t.name == "SilahBicak"); var eb = aa.GetBoneTransform(HumanBodyBones.RightHand).position; var y = UnityEngine.Object.Instantiate(bc.gameObject); y.name = "SilahBicak"; y.transform.SetPositionAndRotation(el.position + bc.position - eb, bc.rotation); y.transform.localScale = Vector3.one * 1.25f; y.transform.SetParent(el, true); y.SetActive(false); Kaydet(ust, id); Say("kostüm " + id);
        }
    }
}
