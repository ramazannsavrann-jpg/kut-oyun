using UnityEngine;
using UnityEngine.Rendering;

namespace Kut
{
    /// Gündüzden son geceye geçiş ve devin gözü. uyanis: 0 uyuyor, 1 uyanık.
    [ExecuteAlways]
    public class Dunya : MonoBehaviour
    {
        [Range(0, 1)] public float uyanis; [Range(0, 1)] public int diyar; public GameObject koyIsik;
        public Light gunes, arka, kizil;
        public Transform ustKapak, altKapak, gozKuresi;

        static readonly int Uyanis = Shader.PropertyToID("_KutUyanis"), Kenar = Shader.PropertyToID("_KutKenarRenk");
        static Color C(string h) => ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.white;

        void OnEnable() => Uygula();
        void OnValidate() => Uygula();
        void Update() => Uygula();

        public void Uygula()
        {
            float s = Mathf.SmoothStep(0, 1, uyanis);
            Shader.SetGlobalFloat(Uyanis, s);
            Shader.SetGlobalColor(Kenar, Color.Lerp(C("#8f9aa0"), C("#ff6a2a") * 1.8f, s).linear);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(C("#c4d4e2") * .62f, C("#7a68a8") * .95f, s);
            RenderSettings.ambientEquatorColor = Color.Lerp(C("#b4b8b0") * .42f, C("#6a4468") * .85f, s);
            RenderSettings.ambientGroundColor = Color.Lerp(C("#5c5a48") * .4f, C("#5a2a2c") * .85f, s);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Color.Lerp(C("#aebac2"), C("#3a1522"), s); RenderSettings.fogDensity = Mathf.Lerp(.0088f, .008f, s);
            if (gunes) { gunes.color = Color.Lerp(C("#ffeccf"), C("#a9a4f0"), s); gunes.intensity = Mathf.Lerp(2.7f, 1.15f, s); }
            Shader.SetGlobalFloat("_KutKar", diyar); if (koyIsik && koyIsik.activeSelf != (diyar == 0)) koyIsik.SetActive(diyar == 0);
            if (diyar > 0)
            {
                // karlı yamaç: soğuk, sisli, güneş alçak
                RenderSettings.ambientSkyColor = Color.Lerp(C("#b9cfe8") * .62f, C("#5a5a9a") * .9f, s); RenderSettings.ambientEquatorColor = Color.Lerp(C("#a9bccf") * .5f, C("#5a4a7a") * .8f, s); RenderSettings.ambientGroundColor = Color.Lerp(C("#93a7bd") * .42f, C("#4a3a5a") * .8f, s); RenderSettings.fogColor = Color.Lerp(C("#b4c4d4"), C("#3a2a48"), s); RenderSettings.fogDensity = .0155f; Shader.SetGlobalColor(Kenar, C("#9fb4cc").linear); if (gunes) { gunes.color = Color.Lerp(C("#fff0e0"), C("#c9c6ff"), s); gunes.intensity = Mathf.Lerp(2.3f, 1.5f, s); }
            }
            if (arka) arka.intensity = .5f * (1 - s);
            if (kizil) kizil.intensity = .9f * s;
            if (ustKapak) ustKapak.localRotation = Quaternion.Euler(Mathf.Lerp(.3f, -.5f, s) * Mathf.Rad2Deg, 0, 0);
            if (altKapak) altKapak.localRotation = Quaternion.Euler(Mathf.Lerp(.3f, .66f, s) * Mathf.Rad2Deg, 0, 0);
            if (gozKuresi) { gozKuresi.gameObject.SetActive(s > .01f); gozKuresi.localRotation = Quaternion.Euler(9 * s, 0, 0); }
        }
    }
}
