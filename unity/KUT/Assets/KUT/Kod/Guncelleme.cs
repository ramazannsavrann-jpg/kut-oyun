using System; using System.Collections; using System.IO; using System.Security.Cryptography; using UnityEngine; using UnityEngine.Networking;

namespace Kut
{
    /// Deneme sürümünde GitHub'daki yeni sürümü bulur, indirir ve Android'in kurulum ekranını açar.
    /// Mağaza sürümünde KUT_MAGAZA tanımlanır ve bu özellik kapanır: mağazalar kendi dışından güncellemeye izin vermez.
    public class Guncelleme : MonoBehaviour
    {
        const string Kaynak = "https://raw.githubusercontent.com/ramazannsavrann-jpg/kut-oyun/apk/";
        [Serializable] public class Bilgi { public int no, mb; public string surum, sha256, tr, en; }
        public Bilgi Yeni; public bool Iniyor, Hazir, Hata; public int Yuzde; float son = -999; bool soruyor;
        public static int No { get { var p = Application.version.Split('.'); return int.TryParse(p[p.Length - 1], out var n) ? n : 0; } }
        public bool Var => Yeni != null && Yeni.no > No; public string Not => Yeni == null ? "" : Dil.Sec == 1 ? Yeni.tr : Yeni.en;
        string Yol => Path.Combine(Application.temporaryCachePath, "guncel", "KUT.apk");
#if UNITY_ANDROID && !KUT_MAGAZA && !UNITY_EDITOR
        void Start() => Bak(); void OnApplicationPause(bool d) { if (!d) Bak(); }
        void Bak() { if (soruyor || Iniyor || Hazir || Time.realtimeSinceStartup - son < 120) return; son = Time.realtimeSinceStartup; StartCoroutine(Sor()); }
#endif
        IEnumerator Sor() { soruyor = true; using var r = UnityWebRequest.Get(Kaynak + "surum.json?t=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds()); r.timeout = 15; yield return r.SendWebRequest(); soruyor = false; if (r.result != UnityWebRequest.Result.Success) yield break; try { var b = JsonUtility.FromJson<Bilgi>(r.downloadHandler.text); if (b != null && b.no > No) Yeni = b; } catch (ArgumentException) { } }
        public void Bas() { if (Iniyor) return; if (Hazir) Kur(); else StartCoroutine(Indir()); }
        IEnumerator Indir()
        {
            Iniyor = true; Hata = false; Yuzde = 0; Directory.CreateDirectory(Path.GetDirectoryName(Yol)); using (var r = new UnityWebRequest(Kaynak + "KUT.apk?t=" + Yeni.no, UnityWebRequest.kHttpVerbGET, new DownloadHandlerFile(Yol) { removeFileOnAbort = true }, null)) { var i = r.SendWebRequest(); while (!i.isDone) { Yuzde = (int)(Mathf.Clamp01(r.downloadProgress) * 100); yield return null; } Hata = r.result != UnityWebRequest.Result.Success; }
            // inen dosya yayımlanan dosyanın aynısı mı
            if (!Hata) { using var s = File.OpenRead(Yol); using var h = SHA256.Create(); Hata = BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant() != Yeni.sha256; } Iniyor = false; if (Hata) { if (File.Exists(Yol)) File.Delete(Yol); yield break; } Hazir = true; Kur();
        }
        void Kur()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var a = u.GetStatic<AndroidJavaObject>("currentActivity"); using var f = new AndroidJavaObject("java.io.File", Yol); using var p = new AndroidJavaClass("androidx.core.content.FileProvider"); using var uri = p.CallStatic<AndroidJavaObject>("getUriForFile", a, Application.identifier + ".guncelleme", f); using var n = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW"); n.Call<AndroidJavaObject>("setDataAndType", uri, "application/vnd.android.package-archive"); n.Call<AndroidJavaObject>("addFlags", 1 | 0x10000000); a.Call("startActivity", n); } catch (AndroidJavaException e) { Debug.LogException(e); Hata = true; }
#endif
        }
    }
}
