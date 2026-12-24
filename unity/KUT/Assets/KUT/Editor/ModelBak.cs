using System; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering.Universal;

namespace Kut.Duzenleyici
{
    /// Modelleri oyunun kendi ışığında, birkaç duruşta çeker: ModelBak.Cek -cikti KLASÖR -kim Alp,AlpH [-boy 1.9]
    public static class ModelBak
    {
        public static void Cek()
        {
            var a = Environment.GetCommandLineArgs(); string Al(string k, string v) { int i = Array.IndexOf(a, k); return i < 0 ? v : a[i + 1]; } string cikti = Al("-cikti", "/tmp/model"); Directory.CreateDirectory(cikti); float boy = float.Parse(Al("-boy", "1.9"), System.Globalization.CultureInfo.InvariantCulture);
            EditorSceneManager.OpenScene("Assets/KUT/Sahne/Oyun.unity"); QualitySettings.SetQualityLevel(Mathf.Max(0, Array.IndexOf(QualitySettings.names, "Mobile")), true); var o = UnityEngine.Object.FindFirstObjectByType<Kut.Oyun>(); o.Hazirla(); o.secili = "alp"; Kut.Oyun.Kayitli = "alp"; o.Basla("Test"); for (int i = 0; i < 60; i++) o.SonrakiKare(1 / 30f); o.Ui.tuval.gameObject.SetActive(false); foreach (var b in o.bot) b.m?.Goster(false); o.P.m.Goster(false);
            var cam = o.kamera; cam.ResetProjectionMatrix(); cam.usePhysicalProperties = false; cam.fieldOfView = 24; cam.nearClipPlane = .05f; float x0 = 2, z0 = 12;
            foreach (var kim in Al("-kim", "Alp").Split(','))
            {
                string cls = kim.TrimEnd('H').ToLowerInvariant(); var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/KUT/Gercek/Hazir/" + kim + ".prefab") ?? Gorunus.Al<GameObject>(kim); if (!p) { Debug.Log("KUT: YOK " + kim); continue; }
                var us = new GameObject("U"); us.transform.position = Zemin.Yer(x0, Zemin.Yuk(x0, z0), z0); var m = new Model(p, us.transform); float r = 0, ph = 0, yu = 0; bool ins = Kural.Sira.Contains(cls);
                void Kare(string ad, float don, Action<float> f, int n, float yakin = 1, float yuk = .5f) { for (int i = 0; i < n; i++) f(1 / 30f); m.kok.localRotation = Quaternion.Euler(0, don, 0); var h = us.transform.position + Vector3.up * boy * yuk; float uz = boy * 3.1f * yakin; cam.transform.position = h + new Vector3(0, uz * .16f, uz); cam.transform.LookAt(h); var rt = new RenderTexture(620, 760, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.aspect = 620f / 760; cam.Render(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(620, 760, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 620, 760), 0, 0); t.Apply(); File.WriteAllBytes($"{cikti}/{kim}-{ad}.png", t.EncodeToPNG()); cam.targetTexture = null; }
                void Dur(float dt) { yu = 0; if (ins) m.Kahraman(cls, 1, ref r, ref ph, 0, null, dt); else m.Yaratik(yu, dt); } void Kos(float dt) { yu = 1; if (ins) m.Kahraman(cls, 1, ref r, ref ph, 1, null, dt); else m.Yaratik(yu, dt); }
                Kare("dur", 25, Dur, 20); Kare("arka", 160, Dur, 1); if (!ins) Kare("kos", 60, Kos, 24); else { var v = new Model.Vurus { tur = "vur", sure = 1, t = .30f, an = .38f, no = 1 }; Kare("kos", 60, Kos, 24); Kare("vur", 20, dt => { v.t += dt * .1f; m.Kahraman(cls, 1, ref r, ref ph, 0, v, dt); }, 20); v.no = 3; v.t = .35f; Kare("vur2", -30, dt => { v.t += dt * .1f; m.Kahraman(cls, 1, ref r, ref ph, 0, v, dt); }, 20); } Kare("yakin", 12, Dur, 20, .42f, .82f); m.Sil(); UnityEngine.Object.DestroyImmediate(us);
            }
            Debug.Log("KUT: model resimleri " + cikti); EditorApplication.Exit(0);
        }
    }
}
