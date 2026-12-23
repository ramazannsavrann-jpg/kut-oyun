using UnityEngine;
using UnityEngine.Rendering;

namespace Kut
{
    /// Gündüzden son geceye geçiş ve devin gözü. uyanis: 0 uyuyor, 1 uyanık.
    [ExecuteAlways]
    public class Dunya : MonoBehaviour
    {
        [Range(0, 1)] public float uyanis;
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
            Shader.SetGlobalColor(Kenar, Color.Lerp(C("#ffd9a8"), C("#ff6a2a") * 1.8f, s).linear);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(C("#cfe0ea") * .5f, C("#7a68a8") * .95f, s);
            RenderSettings.ambientEquatorColor = Color.Lerp(C("#c9b48c") * .38f, C("#6a4468") * .85f, s);
            RenderSettings.ambientGroundColor = Color.Lerp(C("#6d6a4a") * .42f, C("#5a2a2c") * .85f, s);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Color.Lerp(C("#e9a981"), C("#3a1522"), s); RenderSettings.fogDensity = Mathf.Lerp(.0058f, .0075f, s);
            if (gunes) { gunes.color = Color.Lerp(C("#ffd29a"), C("#a9a4f0"), s); gunes.intensity = Mathf.Lerp(2.5f, 1.15f, s); }
            if (arka) arka.intensity = .5f * (1 - s);
            if (kizil) kizil.intensity = .9f * s;
            if (ustKapak) ustKapak.localRotation = Quaternion.Euler(Mathf.Lerp(.3f, -.5f, s) * Mathf.Rad2Deg, 0, 0);
            if (altKapak) altKapak.localRotation = Quaternion.Euler(Mathf.Lerp(.3f, .66f, s) * Mathf.Rad2Deg, 0, 0);
            if (gozKuresi) { gozKuresi.gameObject.SetActive(s > .01f); gozKuresi.localRotation = Quaternion.Euler(9 * s, 0, 0); }
        }
    }
}
