using System; using System.Collections.Generic; using System.IO; using System.Linq;
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal;

namespace Kut.Duzenleyici
{
    /// Web denemesindeki modelleri Unity ağına, hazır parçaya ve sahneye çevirir.
    public static class Aktar
    {
        [Serializable] class Kok { public string ad; public int dugum; }
        [Serializable] class Dugum { public string ad, mat; public int ust, mesh, say, ioff; public float[] p, q, s; }
        [Serializable] class Ag { public int off, n, nor; }
        [Serializable] class Veri { public Kok[] kokler; public Dugum[] dugumler; public Ag[] aglar; }
        const string K = "Assets/KUT/";
        static float[] F; static Veri V; static Dictionary<string, Material> Mt; static Mesh kap; static readonly Dictionary<int, Mesh> Hazir = new(); static readonly List<(Matrix4x4 m, int n)> Cam = new();

        static Mesh AgYap(int i, string ad, bool agac, Matrix4x4[] yer = null, float[] ton = null)
        {
            if (yer == null && Hazir.TryGetValue(i, out var eski)) return eski;
            var a = V.aglar[i]; int k = yer?.Length ?? 1, n = a.n * k; var P = new Vector3[n]; var C = new Color32[n]; var U = new Vector2[n]; var T = new int[n]; var N = a.nor >= 0 ? new Vector3[n] : null; int o = 0;
            for (int m = 0; m < k; m++) for (int v = 0; v < a.n; v++, o++)
            {
                int b = a.off + v * 7; var p = new Vector3(-F[b], F[b + 1], F[b + 2]); P[o] = yer == null ? p : yer[m].MultiplyPoint3x4(p); float t = ton == null ? 1 : ton[m];
                C[o] = new Color32(Kok2(F[b + 3] * t), Kok2(F[b + 4] * t), Kok2(F[b + 5] * t), 255); U[o] = new Vector2(agac ? p.y : F[b + 6], 0); if (N != null) { int e = a.nor + v * 3; var q = new Vector3(-F[e], F[e + 1], F[e + 2]); N[o] = yer == null ? q : yer[m].MultiplyVector(q).normalized; } T[o] = o - o % 3 + (o % 3 == 0 ? 0 : 3 - o % 3); // ayna: sarım yönü ters
            }
            var g = new Mesh { name = ad, indexFormat = n > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; g.vertices = P; g.colors32 = C; if (U.Any(u => u.x != 0)) g.uv = U; g.triangles = T; if (N != null) g.normals = N; else g.RecalculateNormals(); g.RecalculateBounds(); MeshUtility.SetMeshCompression(g, ModelImporterMeshCompression.Low);
            if (!kap) { kap = g; AssetDatabase.CreateAsset(g, K + "Modeller/KutModeller.asset"); } else AssetDatabase.AddObjectToAsset(g, kap);
            if (yer == null) Hazir[i] = g; return g;
        }
        // renk 8 bitte karekökle saklanır, gölgelendirici karesini alır: dosya küçük, koyu tonlar pürüzsüz
        static byte Kok2(float v) => (byte)Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255);
        static Matrix4x4 Cevir(int o) { var m = new Matrix4x4(); for (int c = 0; c < 4; c++) for (int r = 0; r < 4; r++) m[r, c] = F[o + c * 4 + r] * ((r == 0 ? -1 : 1) * (c == 0 ? -1 : 1)); return m; }

        static GameObject Kur(Kok kok)
        {
            var go = new Dictionary<int, GameObject>(); int son = V.kokler.Where(x => x.dugum > kok.dugum).Select(x => x.dugum).DefaultIfEmpty(V.dugumler.Length).Min();
            for (int i = kok.dugum; i < son; i++)
            {
                var d = V.dugumler[i]; var g = new GameObject(d.ad); go[i] = g; if (go.TryGetValue(d.ust, out var u)) g.transform.SetParent(u.transform, false);
                g.transform.localPosition = new Vector3(-d.p[0], d.p[1], d.p[2]); g.transform.localRotation = new Quaternion(d.q[0], -d.q[1], -d.q[2], d.q[3]); g.transform.localScale = new Vector3(d.s[0], d.s[1], d.s[2]);
                if (d.mesh < 0) continue; if (d.mat == "agac" && d.say > 0) { if (V.aglar[d.mesh].n > 300) for (int k = 0; k < d.say; k++) { var c = Cevir(d.ioff + k * 17); Cam.Add((go[kok.dugum].transform.localToWorldMatrix * c, V.aglar[d.mesh].n)); } continue; } Mesh m; if (d.say > 0) { var y = new Matrix4x4[d.say]; var t = new float[d.say]; for (int k = 0; k < d.say; k++) { y[k] = Cevir(d.ioff + k * 17); t[k] = F[d.ioff + k * 17 + 16]; } m = AgYap(d.mesh, kok.ad + "_ekim" + i, d.mat == "agac", y, t); } else m = AgYap(d.mesh, kok.ad + "_" + d.ad + d.mesh, d.mat == "agac");
                g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = Mt[d.mat]; if (d.mat is not ("d" or "m" or "kaya" or "agac" or "g")) r.shadowCastingMode = ShadowCastingMode.Off;
            }
            return go[kok.dugum];
        }
        static Material Renk(Material m, string gun, string gece, float x = 0, float y = 0) { ColorUtility.TryParseHtmlString(gun, out var a); ColorUtility.TryParseHtmlString(gece, out var b); m.SetColor("_Gun", a); m.SetColor("_Gece", b); m.SetVector("_Boy", new Vector4(x, y)); return m; }
        static Material Mal(string ad, string sh, params (string, float)[] p) { var m = new Material(Shader.Find(sh)) { name = ad, enableInstancing = true }; foreach (var (a, v) in p) m.SetFloat(a, v); AssetDatabase.CreateAsset(m, K + "Malzeme/" + ad + ".mat"); return m; }

        [MenuItem("KUT/Modelleri ve sahneyi kur")]
        public static void Hepsi()
        {
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../aktarim/")); V = JsonUtility.FromJson<Veri>(File.ReadAllText(dir + "kut.json")); var by = File.ReadAllBytes(dir + "kut.bytes"); F = new float[by.Length / 4]; Buffer.BlockCopy(by, 0, F, 0, by.Length); kap = null; Hazir.Clear(); Cam.Clear();
            Mt = new() { ["d"] = Mal("Yuzey", "KUT/Yuzey", ("_Kenar", .5f)), ["m"] = Mal("Metal", "KUT/Yuzey", ("_Kenar", .6f), ("_Metal", .75f)), ["g"] = Mal("Zemin", "KUT/Yuzey", ("_Kenar", 0)), ["kaya"] = Mal("Dev", "KUT/Yuzey", ("_Kenar", .5f), ("_Isima", 1)), ["e"] = Mal("Koz", "KUT/Isi", ("_Guc", 1.45f)), ["agac"] = Mal("Agac", "KUT/Yuzey", ("_Kenar", .5f), ("_Agac", 1)), ["zemin"] = Mal("Cayir", "KUT/Zemin"), ["su"] = Mal("Su", "KUT/Su"), ["sis"] = Mal("Sis", "KUT/Sis"), ["bulut"] = Renk(Mal("Bulut", "KUT/Bulut"), "#ffe3c4", "#4a1c28"), ["dag0"] = Renk(Mal("Dag0", "KUT/Dag"), "#6f7f72", "#4b1f2c", 16.5f, .86f), ["dag1"] = Renk(Mal("Dag1", "KUT/Dag"), "#8a8a93", "#3b1a30", 32.8f, .76f), ["dag2"] = Renk(Mal("Dag2", "KUT/Dag"), "#b79a9c", "#2e1630", 55.9f, .66f) };
            foreach (var ad in new[] { "zemin", "zemin2", "cimen", "gurultu" }) { var ti = (TextureImporter)AssetImporter.GetAtPath(K + "Malzeme/" + ad + ".png"); ti.sRGBTexture = ad != "gurultu"; ti.wrapMode = ad == "gurultu" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.alphaIsTransparency = false; ti.mipmapEnabled = ad != "cimen"; ti.anisoLevel = ad.StartsWith("zemin") ? 4 : 1; ti.maxTextureSize = 1024; if (!ad.StartsWith("zemin")) ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport(); }
            Texture2D Doku(string ad) => AssetDatabase.LoadAssetAtPath<Texture2D>(K + "Malzeme/" + ad + ".png"); Mt["zemin"].SetTexture("_Renk", Doku("zemin"));
            var gok = new Material(Shader.Find("KUT/Gok")) { name = "Gok" }; AssetDatabase.CreateAsset(gok, K + "Malzeme/Gok.mat");
            var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var parca = new Dictionary<string, GameObject>();
            foreach (var k in V.kokler) { var g = Kur(k); if (k.ad == "Koy") { parca[k.ad] = g; continue; } parca[k.ad] = PrefabUtility.SaveAsPrefabAssetAndConnect(g, K + "Modeller/" + k.ad + ".prefab", InteractionMode.AutomatedAction); UnityEngine.Object.DestroyImmediate(g); }
            GercekKur.Kisiler(parca); GercekKur.Camlar(Cam); GercekKur.Yer(Mt["zemin"]);
            GameObject Koy(string ad, float x, float z, float y, float aci, float b = 1) { var g = (GameObject)PrefabUtility.InstantiatePrefab(parca[ad]); g.transform.position = new Vector3(-x, y, z); g.transform.rotation = Quaternion.Euler(0, -aci * Mathf.Rad2Deg, 0); g.transform.localScale = Vector3.one * b; return g; }
            Light Isik(string ad, Vector3 yer, Vector3 hedef, string renk, LightType t = LightType.Directional) { var l = new GameObject(ad).AddComponent<Light>(); l.type = t; l.transform.position = yer; if (t == LightType.Directional) l.transform.LookAt(hedef); ColorUtility.TryParseHtmlString(renk, out var c); l.color = c; return l; }
            var w = new GameObject("Dunya").AddComponent<Dunya>(); w.gunes = Isik("Gunes", new(15, 19, 9), Vector3.zero, "#fff0d8"); w.gunes.shadows = LightShadows.Soft; w.gunes.shadowStrength = .8f; w.arka = Isik("Arka", new(-15, 8, -16), Vector3.zero, "#8fd0d8"); w.kizil = Isik("Kizil", new(0, 14, -40), Vector3.zero, "#ff5a1f");
            var f1 = Isik("DemirciAtesi", new(-8.2f, 1.7f, -4f), default, "#ff8a3a", LightType.Point); f1.intensity = 26; f1.range = 13; var f2 = Isik("OcakAtesi", new(4.4f, 1.2f, -3.6f), default, "#ff9a4a", LightType.Point); f2.intensity = 14; f2.range = 10;
            Transform Bul(string ad) => parca["Koy"].GetComponentsInChildren<Transform>(true).First(t => t.name == ad); w.ustKapak = Bul("UstKapak"); w.altKapak = Bul("AltKapak"); w.gozKuresi = Bul("GozKuresi"); RenderSettings.skybox = gok; RenderSettings.sun = w.gunes; w.Uygula();
            // ikinci harita ve iki yol taşı
            var koyKok = new GameObject("Diyar0"); foreach (var g in new[] { parca["Koy"], GameObject.Find("Orman") }) if (g) g.transform.SetParent(koyKok.transform, true); var omuz = GercekKur.OmuzYap(Doku("zemin2")); var kt = new Material(Shader.Find("KUT/Kaya")) { name = "KoyKaya", enableInstancing = true }; kt.SetTexture("_Res", GercekKur.Doku("boulder_01_diff_1k.jpg")); kt.SetTexture("_Nor", GercekKur.Doku("boulder_01_nor_gl_1k.jpg")); kt.SetFloat("_Kar", 0); kt.SetColor("_Gun", new Color(.62f, .74f, .95f)); AssetDatabase.CreateAsset(kt, K + "Malzeme/KoyKaya.mat"); GercekKur.Kapi(koyKok.transform, 0, kt); GercekKur.Tezgahlar(koyKok.transform, 0); GercekKur.Tezgahlar(omuz.transform, 1); Zemin.Yukle(0); f1.transform.SetParent(koyKok.transform); f2.transform.SetParent(koyKok.transform); omuz.SetActive(false);
            var cam = new GameObject("Kamera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); cam.fieldOfView = 36; cam.farClipPlane = 420; cam.allowHDR = true; var cd = cam.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true; cd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; KameraKur(cam, 0, 1); cam.nearClipPlane = .1f;
            var pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, K + "Malzeme/Goruntu.asset"); T Ek<T>(Action<T> a) where T : VolumeComponent { var c = pr.Add<T>(true); c.name = typeof(T).Name; a(c); AssetDatabase.AddObjectToAsset(c, pr); return c; }
            Ek<Tonemapping>(t => t.mode.value = TonemappingMode.ACES); Ek<Bloom>(b => { b.threshold.value = 1.05f; b.intensity.value = .38f; b.scatter.value = .68f; }); Ek<Vignette>(v => { v.intensity.value = .24f; v.smoothness.value = .5f; }); Ek<ColorAdjustments>(c => { c.postExposure.value = .45f; c.contrast.value = 6; c.saturation.value = 2; }); var vol = new GameObject("Goruntu").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = pr;
            OyunKur.Ekle(parca, cam, w, Doku("cimen"), Doku("gurultu"), Doku("zemin"), Doku("zemin2"), new[] { koyKok, omuz }); EditorSceneManager.SaveScene(sahne, K + "Sahne/Oyun.unity"); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(K + "Sahne/Oyun.unity", true) }; AssetDatabase.SaveAssets(); Debug.Log("KUT: aktarım tamam, ağ sayısı " + V.aglar.Length);
        }
        static void KameraKur(Camera c, int hangi, float oran)
        {
            float tn = Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2); Vector3 t; float d, a = 0, e;
            if (hangi == 0) { t = new(0, 5.15f, -8); d = Mathf.Max(18.5f / 2 / tn, 11.5f / 2 / tn / oran); e = -.035f; } else { d = Mathf.Max(2.9f / 2 / tn, 6.5f / 2 / tn / oran); t = new(0, Mathf.Max(1.32f, .1f + d * tn * .72f), 2.6f); e = .05f; }
            c.transform.position = t + new Vector3(Mathf.Sin(a) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(a) * Mathf.Cos(e)) * d; c.transform.LookAt(t);
        }
    }
}
