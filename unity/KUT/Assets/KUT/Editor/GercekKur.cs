using System; using System.IO; using System.Linq; using UnityEditor; using UnityEngine; 

namespace Kut.Duzenleyici
{
    /// Gerçekçi model ve dokuların içe alma ayarları
    public class GercekAl : AssetPostprocessor
    {
        const string K = "Assets/KUT/Gercek/";
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(K)) return; var t = (TextureImporter)assetImporter; var n = Path.GetFileNameWithoutExtension(assetPath); if (n.EndsWith("_n") || n.Contains("nor_gl")) t.textureType = TextureImporterType.NormalMap; t.sRGBTexture = !(n.EndsWith("_m") || n.Contains("_arm") || n.EndsWith("_n") || n.Contains("nor_gl")); t.maxTextureSize = 1024; t.anisoLevel = 4; t.mipmapEnabled = true;
            if (n is "cam" or "ot") { t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp; t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; }
        }
        void OnPreprocessAnimation()
        {
            if (!assetPath.StartsWith(K + "Hareket/")) return; var m = (ModelImporter)assetImporter; var c = m.defaultClipAnimations; foreach (var x in c) { x.lockRootHeightY = x.keepOriginalPositionY = x.lockRootRotation = x.keepOriginalOrientation = true; x.lockRootPositionXZ = false; x.keepOriginalPositionXZ = true; } m.clipAnimations = c;
        }
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(K)) return; var m = (ModelImporter)assetImporter; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; m.importCameras = m.importLights = false; m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.CalculateMikk; bool ins = assetPath.Contains("/Kisi/") && !assetPath.Contains("kurt") || assetPath.Contains("/Hareket/"); m.animationType = ins ? ModelImporterAnimationType.Human : assetPath.Contains("kurt") ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None; if (ins) m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        }
    }
    public static class GercekKur
    {
        const string K = "Assets/KUT/Gercek/"; static T Y<T>(string y) where T : UnityEngine.Object { var a = AssetDatabase.LoadAssetAtPath<T>(K + y); if (!a) Say("YOK " + y); return a; } static void Say(string s) => Debug.Log("KUT: " + s);
        static Material Lit(string r, string n = null, string m = null, float par = .3f, float met = 0, Color? ren = null, float tile = 1, bool kes = false, float norm = 1)
        {
            var x = new Material(Shader.Find("Universal Render Pipeline/Lit")); if (r != null) x.SetTexture("_BaseMap", Y<Texture2D>("Doku/" + r)); x.SetColor("_BaseColor", ren ?? Color.white); if (n != null) { x.SetTexture("_BumpMap", Y<Texture2D>("Doku/" + n)); x.SetFloat("_BumpScale", norm); x.EnableKeyword("_NORMALMAP"); } if (m != null) { x.SetTexture("_MetallicGlossMap", Y<Texture2D>("Doku/" + m)); x.EnableKeyword("_METALLICSPECGLOSSMAP"); x.SetFloat("_Smoothness", par); } else { x.SetFloat("_Metallic", met); x.SetFloat("_Smoothness", par); }
            x.SetTextureScale("_BaseMap", Vector2.one * tile); if (kes) { x.SetFloat("_AlphaClip", 1); x.EnableKeyword("_ALPHATEST_ON"); x.SetFloat("_Cutoff", .4f); x.SetFloat("_Cull", 0); x.renderQueue = 2450; } x.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; return x;
        }
        static GameObject Koy(string y, Vector3 p, float a, float o, Func<string, Material> mal) { var g = (GameObject)PrefabUtility.InstantiatePrefab(Y<GameObject>(y)); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.transform.position = p; g.transform.rotation = Quaternion.Euler(0, a, 0) * g.transform.rotation; g.transform.localScale *= o; foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(s => mal((s ? s.name : r.name) + "|" + r.name)).ToArray(); return g; }
        static Func<string, Material> Mal(string kim)
        {
            Material alp = null, z = null, b = null, bz = null, d = null; switch (kim)
            {
                case "alp": alp = Lit("alp_r.png", "alp_n.png", "alp_m.png", .85f); return _ => alp;
                case "ocakli": z = Lit("ocakli_zirh_r.png", "ocakli_zirh_n.png", "ocakli_zirh_m.png", .9f, 0, new Color(.62f, .62f, .68f)); b = Lit("ocakli_beden_r.png", "ocakli_beden_n.png", "ocakli_beden_m.png", .8f); bz = Lit("ocakli_bez_r.png", "ocakli_bez_n.png", "ocakli_bez_m.png", .5f, 0, new Color(1.6f, 1.6f, 1.7f)); d = Lit("ocakli_deri_r.png", "ocakli_deri_n.png", "ocakli_deri_m.png", .7f, 0, Color.white * 1.3f); alp = Lit("ornate_war_hammer_diff_1k.jpg", "ornate_war_hammer_nor_gl_1k.jpg", null, .55f, .7f); return n => n.StartsWith("cekic") ? alp : n.StartsWith("armor") ? z : n.StartsWith("body") ? b : n.StartsWith("cloth") ? bz : d;
                case "kam": alp = Lit("kam_r.png", "kam_n.png", "kam_m.png", .7f, 0, Color.white * 1.45f); d = Lit("pine_bark_Diffuse.jpg", "pine_bark_nor_gl.jpg", null, .3f, 0, new Color(.9f, .75f, .6f)); z = Lit(null, null, null, .8f, 0, new Color(.1f, .5f, .46f)); z.EnableKeyword("_EMISSION"); z.SetColor("_EmissionColor", new Color(.25f, 2.4f, 2f)); return n => n.StartsWith("asakor") ? z : n.StartsWith("asa") ? d : alp;
                case "avci": z = Lit("avci_r.png", "avci_n.png", null, .25f, 0, Color.white * 1.5f); b = Lit("avci_bas_r.png", "avci_bas_n.png", "avci_bas_m.png", .7f); d = Lit("avci_yay_r.png", "avci_yay_n.png", "avci_yay_m.png", .7f); bz = Lit("avci_sac_r.png", null, null, .35f, 0, Color.white * 1.6f, 1, true); return n => n.Contains("hair") ? bz : n.Contains("bow") ? d : n.Contains("head") ? b : z;
                case "konco": z = Lit("konco_r.png", "konco_n.png", null, .35f); b = Lit("konco_bez_r.png", "konco_bez_n.png", null, .15f, 0, null, 1, true); return n => n.StartsWith("cloth") ? b : z;
                case "yonga": z = Lit("rock_face_03_Diffuse.jpg", "rock_face_03_nor_gl.jpg", null, .12f, 0, new Color(.75f, .7f, .68f), 4, false, 1.3f); z.EnableKeyword("_EMISSION"); z.SetTexture("_EmissionMap", Y<Texture2D>("Doku/yonga_i.png")); z.SetTextureScale("_EmissionMap", Vector2.one); z.SetColor("_EmissionColor", new Color(3.4f, .85f, .12f)); return _ => z;
                default: float o = kim == "bozkurt" ? 1.55f : 1; z = Lit("post_705_r.png", "post_705_n.png", null, .12f, 0, new Color(.52f * o, .5f * o, .5f * o), 1, false, .5f); b = Lit("post_726_r.png", "post_726_n.png", null, .12f, 0, new Color(.8f * o, .77f * o, .74f * o)); d = Lit(null, null, null, .6f, 0, new Color(.05f, .04f, .04f)); bz = Lit(null, null, null, .5f, 0, new Color(.85f, .8f, .68f)); alp = Lit(null, null, null, .5f, 0, new Color(.2f, .05f, .05f)); return n => n.StartsWith("Fur l") ? b : n.StartsWith("Fur") ? z : n.StartsWith("Teeth") ? bz : n.StartsWith("Mouth") ? alp : d;
            }
        }
        static Material Ph(string a, string ek = "", bool kes = false) { string D = $"{a}{ek}_diff_1k.jpg", N = $"{a}{ek}_nor_gl_1k.jpg"; return Lit(File.Exists(K + "Doku/" + D) ? D : null, File.Exists(K + "Doku/" + N) ? N : null, null, .15f); }
        static AnimationClip Klip(string fbx, string ad) => AssetDatabase.LoadAllAssetsAtPath(K + "Hareket/" + fbx + ".fbx").OfType<AnimationClip>().First(x => x.name == ad || x.name.EndsWith("|" + ad) && !x.name.StartsWith("__"));
        public static AnimationClip[] Klipler() => new[] { Klip("SS_CORE", "Idle"), Klip("SS_CORE", "Walk_F"), Klip("SS_CORE", "Sprint"), Klip("SS_Main", "SS_Main_Light_Attack_01"), Klip("SS_Main", "SS_Main_Light_Attack_02"), Klip("3rdLightAttacks", "SS_Main_Light_Attack_03"), Klip("SS_Main", "SS_Main_Charge01_Heavy"), Klip("SS_Main", "SS_Main_Roll_Attack"), Klip("DamageAnimations", "DamageReact_M_F1"), Klip("SS_CORE", "Death") };
        public static AnimationClip KurtKlip() => AssetDatabase.LoadAllAssetsAtPath(K + "Kisi/kurt.fbx").OfType<AnimationClip>().First(x => !x.name.StartsWith("__"));
        public static Texture2D Doku(string ad) => Y<Texture2D>("Doku/" + ad);

        /// Gerçekçi karakterleri hazır parçaya çevirip eskilerin yerine koyar
        public static void Kisiler(System.Collections.Generic.Dictionary<string, GameObject> parca)
        {
            AssetDatabase.DeleteAsset("Assets/KUT/Gercek/Hazir"); AssetDatabase.CreateFolder("Assets/KUT/Gercek", "Hazir"); foreach (var (ad, f) in new[] { ("Alp", "alp"), ("Kam", "kam"), ("Avci", "avci"), ("Ocakli", "ocakli"), ("Karakoncolos", "konco"), ("Yonga", "yonga"), ("Kurt", "kurt"), ("Bozkurt", "bozkurt"), ("AlpH", "alp_h"), ("KamH", "kam_h"), ("AvciH", "avci_h"), ("OcakliH", "ocakli_h") })
            {
                bool hf = f.EndsWith("_h"); var ust = new GameObject(ad); var g = Koy($"Kisi/{(f == "bozkurt" ? "kurt" : f)}.fbx", Vector3.zero, 0, 1, Mal(hf ? f[..^2] : f)); g.name = "Beden"; g.transform.SetParent(ust.transform, false); var an = g.GetComponentInChildren<Animator>(); if (!an) an = g.AddComponent<Animator>(); if (!an.avatar) an.avatar = AssetDatabase.LoadAllAssetsAtPath(K + $"Kisi/{(f == "bozkurt" ? "kurt" : f)}.fbx").OfType<Avatar>().FirstOrDefault(); Say($"{ad}: {(an.avatar && an.isHuman ? "insan" : "hayvan")}, üçgen {g.GetComponentsInChildren<SkinnedMeshRenderer>().Sum(r => r.sharedMesh.triangles.Length / 3)}");
                foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { r.quality = SkinQuality.Bone2; r.updateWhenOffscreen = false; if (hf) r.sharedMaterials = r.sharedMaterials.Select(m => AssetDatabase.LoadAllAssetsAtPath(K + "Hazir/" + ad[..^1] + ".prefab").OfType<SkinnedMeshRenderer>().SelectMany(q => q.sharedMaterials).First(q => q.GetTexture("_BaseMap") == m.GetTexture("_BaseMap") && q.GetColor("_BaseColor") == m.GetColor("_BaseColor"))).ToArray(); var b = r.localBounds; b.Expand(1.2f); r.localBounds = b; foreach (var m in r.sharedMaterials.Distinct()) if (!AssetDatabase.Contains(m)) { AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath(K + "Hazir/" + ad + ".mat")); } }
                parca[ad] = PrefabUtility.SaveAsPrefabAsset(ust, K + "Hazir/" + ad + ".prefab"); UnityEngine.Object.DestroyImmediate(ust);
            }
        }
        /// Eski ağaçların yerine çam
        public static void Camlar(System.Collections.Generic.List<(Matrix4x4 m, int n)> yer)
        {
            Material M(string ad, string d, Color c, float kes) { var m = new Material(Shader.Find("KUT/Cam")) { enableInstancing = true }; m.SetTexture("_Res", Doku(d)); m.SetColor("_Gun", c); m.SetFloat("_Kes", kes); AssetDatabase.CreateAsset(m, K + "Hazir/" + ad + ".mat"); return m; } var dal = M("Dal", "cam.png", new Color(.78f, .92f, .72f), .4f); var gov = M("Govde", "pine_bark_Diffuse.jpg", new Color(1.1f, 1.05f, 1), -1); var ust = new GameObject("Orman"); var once = new System.Collections.Generic.List<Vector3>(); int i = 0;
            foreach (var (m, n) in yer) { Vector3 p = m.GetColumn(3); if (once.Any(q => (q - p).sqrMagnitude < 1)) continue; once.Add(p); float b = m.GetColumn(1).magnitude * (n > 5000 ? 1.5f : n > 1000 ? .72f : .78f); var g = Koy($"Cevre/cam{1 + i % 3}.fbx", p - Vector3.up * .1f, i * 137.5f, b, s => s.StartsWith("dal") ? dal : gov); g.transform.SetParent(ust.transform, true); g.name = "Cam"; i++; } Say("çam sayısı " + i);
        }
        public static void Yer(Material m) { foreach (var (k, a) in new[] { ("A", "leafy_grass"), ("B", "stony_dirt_path"), ("D", "rock_face_03") }) { m.SetTexture("_" + k, Doku(a + "_Diffuse.jpg")); m.SetTexture("_" + k + "N", Doku(a + "_nor_gl.jpg")); } EditorUtility.SetDirty(m); }
    }
}
