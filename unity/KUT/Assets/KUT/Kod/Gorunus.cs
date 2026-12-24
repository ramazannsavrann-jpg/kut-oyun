using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEngine.Rendering;

namespace Kut
{
    /// Görünüşler: kostüm, silah ve silah ışığı. Yalnız görüntüyü değiştirir, güç vermez. Alınca kalıcıdır.
    /// Parçaları Editor/KostumKur.cs hazırlar (Resources/Gorunus).
    public static class Gorunus
    {
        public class Gor { public string id, cls; public int tur, fiyat; }
        public static readonly Gor[] Liste = Kur().ToArray();
        static IEnumerable<Gor> Kur()
        {
            foreach (var (c, r, f) in new[] { ("alp", "kizil mavi kara", 450), ("kam", "duman turkuaz fildisi", 450), ("avci", "kizil beyaz gece", 300), ("ocakli", "altin gumus kan", 300) }) foreach (var q in r.Split(' ')) yield return new() { id = c + "_" + q, cls = c, tur = 0, fiyat = f };
            for (int i = 1; i <= 7; i++) yield return new() { id = "k" + i, cls = "alp", tur = 1, fiyat = 400 }; foreach (var q in new[] { "ates", "buz", "ruh", "zehir" }) yield return new() { id = q, tur = 2, fiyat = 250 };
        }
        public static Gor Bul(string id) => Liste.FirstOrDefault(g => g.id == id);
        /// Görünüş penceresinde denenen; boş yazı "çıplak" demek, null denenmiyor
        public static readonly string[] Dene = new string[3];
        public static string Su(string cls, int tur) { var id = Dene[tur] ?? Kese.Giyili(tur); if (string.IsNullOrEmpty(id)) return ""; var g = Bul(id); return g != null && g.tur == tur && (g.cls == null || g.cls == cls) ? id : ""; }
        static readonly Dictionary<string, Object> on = new(); public static T Al<T>(string ad) where T : Object { if (on.TryGetValue(ad, out var o) && o) return (T)o; var r = Resources.Load<T>("Gorunus/" + ad); on[ad] = r; return r; }

        // ---- silah ışığı ----
        struct Renk { public Color a, b; public float olcek, hiz, keskin, guc; public int kat, toz; }
        static Renk R(string id, int arti) => id switch
        {
            "ates" => new() { a = new(1.6f, .28f, .03f), b = new(2.2f, 1.2f, .3f), olcek = 9, hiz = 1.2f, keskin = .34f, guc = 1.1f, kat = 3, toz = 14 }, "buz" => new() { a = new(.1f, .5f, 1.7f), b = new(.8f, 1.7f, 2.2f), olcek = 13, hiz = .4f, keskin = .38f, guc = 1, kat = 3, toz = 12 },
            "ruh" => new() { a = new(.75f, .1f, 1.7f), b = new(1.8f, .7f, 2.3f), olcek = 7, hiz = .8f, keskin = .32f, guc = 1, kat = 3, toz = 12 }, "zehir" => new() { a = new(.12f, 1.1f, .1f), b = new(1, 2, .35f), olcek = 8, hiz = .7f, keskin = .34f, guc = .95f, kat = 3, toz = 12 },
            // satın alınmadan gelen parıltı: +7 soluk mavi, +8 altın, +9 parlak altın ve kıvılcım
            _ => arti < 8 ? new() { a = new(.3f, .55f, 1), b = new(.8f, 1.1f, 1.5f), olcek = 6, hiz = .5f, keskin = .36f, guc = .55f, kat = 2 } : arti < 9 ? new() { a = new(1, .62f, .15f), b = new(1.6f, 1.25f, .6f), olcek = 6, hiz = .6f, keskin = .34f, guc = .65f, kat = 2 } : new() { a = new(1.2f, .75f, .2f), b = new(2.1f, 1.7f, .9f), olcek = 7, hiz = .8f, keskin = .3f, guc = .9f, kat = 3, toz = 10 }
        };
        static readonly Dictionary<string, Material> mal = new();
        static Material Mal(string anahtar, System.Action<Material> f) { if (mal.TryGetValue(anahtar, out var m) && m) return m; m = new Material(Al<Material>("isik")); f(m); return mal[anahtar] = m; }
        /// ag: silahın el başlangıçlı ağı; renginin kırmızısı namlu boyunca 0-1 artar
        public static GameObject Isik(Mesh ag, Transform ust, string id, int arti)
        {
            var g = new GameObject("Isik"); g.transform.SetParent(ust, false); if (!ag) return g; var r = R(id, arti); string k = id == "" ? "+" + Mathf.Min(9, arti) : id; float[] kal = { .005f, .018f, .04f }, guc = { .36f, .34f, .26f };
            for (int i = 0; i < r.kat; i++) { int n = i; var q = new GameObject("Kabuk" + i); q.transform.SetParent(g.transform, false); q.AddComponent<MeshFilter>().sharedMesh = ag; var mr = q.AddComponent<MeshRenderer>(); mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false; mr.sharedMaterial = Mal(k + i, m => { m.SetColor("_Renk1", r.a); m.SetColor("_Renk2", r.b); m.SetFloat("_Kalin", kal[n]); m.SetFloat("_Olcek", r.olcek); m.SetFloat("_Hiz", r.hiz); m.SetFloat("_Keskin", r.keskin + n * .07f); m.SetFloat("_Guc", r.guc * guc[n]); }); }
            if (r.toz == 0) return g; var p = new GameObject("Toz").AddComponent<ParticleSystem>(); p.transform.SetParent(g.transform, false); p.Stop(); var mn = p.main; mn.startLifetime = new ParticleSystem.MinMaxCurve(.4f, 1); mn.startSpeed = new ParticleSystem.MinMaxCurve(.02f, .12f); mn.startSize = new ParticleSystem.MinMaxCurve(.018f, .05f); mn.simulationSpace = ParticleSystemSimulationSpace.World; mn.gravityModifier = id == "buz" ? .03f : -.06f; mn.maxParticles = 24; var em = p.emission; em.rateOverTime = r.toz; var sh = p.shape; sh.shapeType = ParticleSystemShapeType.Mesh; sh.mesh = Al<Mesh>("T_" + ag.name[2..]) ?? ag; sh.meshShapeType = ParticleSystemMeshShapeType.Vertex; var so = p.sizeOverLifetime; so.enabled = true; so.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
            var pr = p.GetComponent<ParticleSystemRenderer>(); pr.shadowCastingMode = ShadowCastingMode.Off; pr.sharedMaterial = Mal(k + "t", m => { m.SetFloat("_Tur", 1); m.SetFloat("_Kalin", 0); m.SetColor("_Renk1", r.a); m.SetColor("_Renk2", r.b); m.SetFloat("_Guc", 1.4f); }); p.Play(); return g;
        }
    }
}
