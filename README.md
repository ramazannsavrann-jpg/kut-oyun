# KUT

Uyuyan bir devin sırtına kurulmuş obada geçen, telefon için çok oyunculu rol yapma oyunu. Çalışma adı KUT'tur, oyun geliştirme aşamasındadır.

![Son gece](gorseller/son-gece.jpg)

## Fikir

- **Dünya altı hafta yaşar.** Herkes aynı gece sıfırdan başlar.
- **Harita uyuyan bir devin sırtıdır.** Dev damarlarını kırdıkça köz toplarsın, ama devi de uyandırırsın.
- **Son gece dev uyanır.** Bütün oba ona karşı savaşır, en çok katkı verenin adı sonraki dünyada köye verilir.
- **Demirci meydandadır.** Silah yanınca yok olmaz, közü yeni silaha geçer.
- **Silah, + seviyesi ve basma şansı satılmaz.** Premium gelişimi hızlandırır, koruma tılsımı haftada en çok 5 tane alınır ve oyunda da düşer.

## Sınıflar

| Sınıf | Rol |
| --- | --- |
| Alp | Kılıç ve kalkan, öncü savaşçı |
| Kam | Davul ve ruhlar, iyileştirici |
| Avcı | Yay ve doğan, uzaktan vurur |
| Ocaklı | Örs çekici, savaşan demirci |

![Dört sınıf](gorseller/dort-sinif.jpg)

Unity telefon sürümünden:

![Oba](gorseller/telefon-oba.jpg)

Web denemesinden görüntü:

![Web denemesi](gorseller/web-deneme.jpg)

## Durum

- [x] Karakter ve dünya çizimi (`web-cizim`)
- [x] Tarayıcıda oynanan tek kişilik deneme, yapay oyuncularla (`web-deneme`)
- [x] Sekiz parça kuşam, çanta, ortak depo, güç ve yetenek puanları, sınıf başına iki uzmanlık (`web-deneme/gear.js`, `web-deneme/panel.js`)
- [x] Dalga dalga yonga çağıran dev damarı, yere saçılan ganimet, küçük harita, göreve yürüme, otomatik av
- [x] 8'e 8 klan savaşı denemesi, yapay savaşçılarla (`web-deneme/war.js`)
- [x] Boş yerleri botların tutması, oyuncu gelince bir botun ayrılması: kural hazır (`web-deneme/seats.js`)
- [x] Bu kuralın oba ve savaşa bağlanması
- [x] Deneme mağazası: altın, premium, sezon bileti, seviye fonu, kılıklar, yoldaşlar. Gerçek ödeme yok (`web-deneme/shop.js`)
- [x] Telefonun dilinde açılma, ana dil İngilizce (`web-deneme/lang.js`)
- [x] Modellerin ve köyün Unity'ye taşınması (`unity/KUT`)
- [x] Yürüme, kamera, dövüş, düşmanlar, botlar ve görevlerin Unity'ye taşınması
- [x] Demirci, Karakoncolos, harita, görev izi ve uygulama içi güncelleme
- [x] Gerçekçi modeller, çanta, kuşam, stat ve yetenekler
- [ ] Son gece ve klan savaşının Unity'ye taşınması
- [ ] Gerçek çok oyunculu sunucu

Kaldığımız yer ve sıradaki işler: [HANDOFF.md](HANDOFF.md)

## Klasörler

| Klasör | İçerik |
| --- | --- |
| `unity/KUT` | Unity 6000.3.31f1 projesi (URP). Sahne: `Assets/KUT/Sahne/Oyun.unity` |
| `unity/aktarim` | Web denemesinden Unity'ye aktarılan model verisi |
| `web-deneme` | Oynanabilir deneme. Derleme gerekmez, bir yerel sunucuyla açılır |
| `web-cizim` | Karakter ve dünya görüntüleyici |
| `araclar` | Otomatik oynatma sınaması ve model aktarımı |

### Çalıştırma

```bash
cd web-deneme
python3 -m http.server 8000
# tarayıcıda http://localhost:8000
```

Unity'de modelleri yeniden kurmak için üst menüden **KUT > Modelleri ve sahneyi kur** seçilir.

Obanın yapıları ve sesler koddan üretilir. Karakterler, hareketler ve doğa dokuları hazır ücretsiz kaynaklardan gelir: [KAYNAKLAR.md](KAYNAKLAR.md). Web sürümü çizim için [three.js](https://threejs.org) kütüphanesini (MIT) internetten yükler.

## Haklar

`KAYNAKLAR.md` içinde sayılan modeller kendi lisanslarındadır. Bunlar dışındaki kod, tasarım ve görseller için tüm hakları saklıdır. İncelemek serbesttir; kopyalamak, yayımlamak veya ticari olarak kullanmak için izin gerekir. Unity şablon dosyaları kendi lisanslarına tabidir.
