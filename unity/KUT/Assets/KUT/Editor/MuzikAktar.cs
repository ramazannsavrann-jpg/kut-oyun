using UnityEditor; using UnityEngine;

namespace Kut.Duzenleyici
{
    /// Müzik dosyaları bellekte açılmaz, dosyadan akar; boyut küçük kalsın diye düşük nitelikte sıkışır.
    public class MuzikAktar : AssetPostprocessor
    {
        void OnPreprocessAudio() { if (!assetPath.Contains("/Resources/Muzik/")) return; var a = (AudioImporter)assetImporter; a.forceToMono = false; a.loadInBackground = true; var s = a.defaultSampleSettings; s.loadType = AudioClipLoadType.Streaming; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .28f; s.preloadAudioData = false; a.defaultSampleSettings = s; }
    }
}
