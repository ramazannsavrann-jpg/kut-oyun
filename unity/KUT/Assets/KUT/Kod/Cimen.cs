using System.Collections.Generic; using UnityEngine;

namespace Kut
{
    /// Kahramanın çevresindeki çimen ve laleler: tek ağ, gölgelendirici 30 metrelik karede tekrar eder.
    public class Cimen : MonoBehaviour
    {
        MeshRenderer r; MeshFilter f; Mesh[] duzey;
        public void Kur(Material m, int tutam)
        {
            f = GetComponent<MeshFilter>(); if (!f) f = gameObject.AddComponent<MeshFilter>(); r = GetComponent<MeshRenderer>(); if (!r) r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; f.sharedMesh = Yap(tutam);
        }
        static Mesh Yap(int adet)
        {
            var eski = Random.state; Random.InitState(5); var P = new List<Vector3>(); var C = new List<Color>(); var O = new List<Vector4>(); var U = new List<Vector2>(); float R(float a, float b) => Random.Range(a, b);
            for (int n = 0; n < adet; n++) { var o = new Vector4(R(0, 22), R(0, 22), R(0, 1), R(0, 6.28f)); bool uz = n % 3 == 0; float w = (uz ? .3f : .34f), h = uz ? .4f : .27f, u0 = uz ? 0 : .5f; for (int s = 0; s < 3; s++) { float a = s * 2.094f; var e = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * w; var ic = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); var ust = Vector3.up * h + ic * h * .75f; var p = ic * -.05f; void K(Vector3 q, float x, float y) { P.Add(q); C.Add(new Color(0, 0, 0, 0)); O.Add(o); U.Add(new(u0 + x * .5f, y)); } K(p - e, 0, 0); K(p + e + ust, 1, 1); K(p + e, 1, 0); K(p - e, 0, 0); K(p - e + ust, 0, 1); K(p + e + ust, 1, 1); } }
            var T = new int[P.Count]; for (int i = 0; i < T.Length; i++) T[i] = i; var m = new Mesh { name = "Cimen", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(P); m.SetColors(C); m.SetUVs(0, O); m.SetUVs(1, U); m.SetTriangles(T, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 400); m.UploadMeshData(true); Random.state = eski; return m;
        }
    }
}
