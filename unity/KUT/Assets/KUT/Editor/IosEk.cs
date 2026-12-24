#if UNITY_IOS
using System.IO; using UnityEditor; using UnityEditor.Callbacks; using UnityEditor.iOS.Xcode;

namespace Kut.Duzenleyici
{
    /// Xcode projesine iCloud kayıt yedeği yetkisini ve mağazanın istediği bilgileri ekler.
    public static class IosEk
    {
        [PostProcessBuild(50)] public static void Ekle(BuildTarget t, string yol)
        {
            if (t != BuildTarget.iOS) return; var pp = PBXProject.GetPBXProjectPath(yol); var p = new PBXProject(); p.ReadFromFile(pp); var c = new ProjectCapabilityManager(pp, "Unity-iPhone/KUT.entitlements", null, p.GetUnityMainTargetGuid()); c.AddiCloud(true, false, new string[0]); c.WriteToFile();
            // yalnız anahtar-değer deposu gerekir; Unity'nin eklediği CloudKit satırları çıkarılır
            var yp = Path.Combine(yol, "Unity-iPhone/KUT.entitlements"); var y = new PlistDocument(); y.ReadFromFile(yp); y.root.values.Remove("com.apple.developer.icloud-services"); y.root.values.Remove("com.apple.developer.icloud-container-identifiers"); y.WriteToFile(yp);
            // oyun kendi şifrelemesini kullanmaz; yalnız standart https
            var ip = Path.Combine(yol, "Info.plist"); var l = new PlistDocument(); l.ReadFromFile(ip); l.root.SetBoolean("ITSAppUsesNonExemptEncryption", false); l.WriteToFile(ip);
        }
    }
}
#endif
