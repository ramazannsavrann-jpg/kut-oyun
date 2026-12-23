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
            var eski = Random.state; Random.InitState(5); var P = new List<Vector3>(); var C = new List<Color>(); var O = new List<Vector4>(); float R(float a, float b) => Random.Range(a, b);
            var yaprak = new Vector3[8, 3]; for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2 + R(-.3f, .3f), d = R(.04f, .36f), h = R(.26f, .52f), w = R(.032f, .05f), t = R(0, 6.28f), k = h * R(.1f, .5f); var o = new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d); var e = new Vector3(Mathf.Cos(t) * w, 0, Mathf.Sin(t) * w); yaprak[i, 0] = o - e; yaprak[i, 1] = o + e; yaprak[i, 2] = o + new Vector3(Mathf.Cos(a) * k, h, Mathf.Sin(a) * k); }
            void Uc(Vector3 a, Vector3 b, Vector3 c, Color x, Vector4 o) { P.Add(a); P.Add(b); P.Add(c); C.Add(x); C.Add(x); C.Add(x); O.Add(o); O.Add(o); O.Add(o); }
            for (int n = 0; n < adet; n++) { var o = new Vector4(R(0, 30), R(0, 30), R(0, 1), R(0, 6.28f)); for (int i = 0; i < 8; i++) Uc(yaprak[i, 0], yaprak[i, 1], yaprak[i, 2], new Color(0, 0, 0, 0), o); }
            var bas = new[] { "#e2382b", "#f6c53d", "#f3ead6", "#9a5fb8" }; for (int n = 0; n < adet / 7; n++)
            {
                var o = new Vector4(R(0, 30), R(0, 30), R(0, 1), R(0, 6.28f)); var x = Kural.Renk(bas[n % 4]).linear; var sap = Kural.Renk("#5c8a35").linear; for (int i = 0; i < 3; i++)
                {
                    float a = i / 3f * 6.28f + R(-.5f, .5f), d = R(.08f, .42f), h = R(.46f, .72f); var q = new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d); var u = q + Vector3.up * h; Uc(q - Vector3.right * .014f, q + Vector3.right * .014f, u, sap, o);
                    for (int k = 0; k < 2; k++) { float b = k / 2f * Mathf.PI + a; var e = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * .068f; Uc(u + Vector3.down * .035f, u + e * -1 + Vector3.up * .05f, u + e + Vector3.up * .05f, x * .8f + Color.black * .2f, o); Uc(u - e + Vector3.up * .05f, u - e * .7f + Vector3.up * .125f, u + Vector3.up * .06f, x, o); Uc(u + e + Vector3.up * .05f, u + Vector3.up * .06f, u + e * .7f + Vector3.up * .125f, x, o); }
                }
            }
            var T = new int[P.Count]; for (int i = 0; i < T.Length; i++) T[i] = i; var m = new Mesh { name = "Cimen", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(P); m.SetColors(C); m.SetUVs(0, O); m.SetTriangles(T, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 400); m.UploadMeshData(true); Random.state = eski; return m;
        }
    }
}
