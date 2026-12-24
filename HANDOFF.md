# KUT devir notu

Bu notu okuyan Claude: işe buradan devam et. Son güncelleme 24 Aralık 2026. Kullanıcıyla Türkçe konuş, işi kendin yap, ondan yalnız onay iste.

## Oyun ne

Metin2 ve Knight Online tarzında, tasarımı bize özgü, **yalnız telefon için** çok oyunculu rol yapma oyunu. Ana dil İngilizce, Türkçe de duruyor, yeni kurulumda İngilizce açılıyor. Önce App Store, sonra Android. Oyun bir bütün olarak bitmeden mağazaya gönderilmeyecek.

Bütün sistemlerin listesi ve aşamalar: [YOL_HARITASI.md](YOL_HARITASI.md). Satış planı herkese açık depoya konmadı, kullanıcıdaki `KUT sistem listesi ve yol haritasi.md` dosyasında duruyor; gerekince ondan iste.

## Kullanıcının kararları

- Premium üyelik ve koruma tılsımı (haftada en çok 5) satılır. Silah, + seviyesi ve basma şansı satılmaz.
- Metin2 ve Knight Online'daki bütün sistemler olacak, eksik kalmayacak, fazlası eklenebilir.
- Depo herkese açık. Parola, kişisel bilgi ve iş planı buraya yazılmaz.
- **Yerler hep dolu görünür:** gerçek oyuncu gelene kadar boş yerleri botlar tutar. Bir oyuncu gelince bir bot ayrılır, oyuncu çıkınca yerine bot döner.
- Ücretli bir şey (sunucu gibi) açmadan önce sorulur.

## Şu an nerede

`web-deneme` tarayıcıda oynanan tek kişilik deneme. Obadaki 12 kişi ve savaştaki 15 savaşçı bottur.

| Parça | Durum |
| --- | --- |
| Kuşam, çanta, depo, güç ve yetenek puanı, uzmanlık, iksir, tılsım, otomatik av | Bitti, sınandı |
| Mağaza (altın, premium, sezon, seviye fonu, kılık, yoldaş). Gerçek ödeme yok | Bitti |
| 8'e 8 Damar Savaşı (`war.js`), skor, klan canları, işaret, toplanma, sonuç, şan ve unvan | Oynanıyor, denge ayarı yapıldı |
| Botların yer tutma kuralı (`seats.js`) | Oba ve savaşa bağlandı, sınandı |
| Unity projesi (`unity/KUT`) | Yalnız modeller ve köy sahnesi var |
| Sunucu, hesap, gerçek oyuncular | Başlanmadı |

## Sıradaki işler

### Biten: yerler, savaş dengesi, savaştan çıkma

- **Yerler:** Oba 13, savaş 16 yerdir. İkisi de `seats.js` ile kurulur. Oyuncu gelince bir bot ayrılır, çıkınca yerine bot döner. Menüde "oyuncu gelsin" ve "oyuncu gitsin" deneme tuşları var; gelenler yapay deneme oyuncusudur, gerçek kişi değildir. Sınama: `python3 yerler.py`.
- **Az oyunculu taraf:** Botları, eksik her oyuncu için %6 daha güçlü vurur (`war.js`, `force`).
- **Savaştan çık:** Menüde, ödülsüz.
- **Denge** (hedef %65-75 kazanma), her satır dört sınıfın toplamı:

| Denemede verilen seviye | Savaş | Kazanma | Ortalama süre |
| --- | --- | --- | --- |
| +1 | 48 | %73 | 150 sn |
| +12 | 80 | %65 | 146 sn |
| +24 | 80 | %69 | 140 sn |

Kahramanı "ortalama oyuncu" gibi oynayan yapay deneme ölçtü, gerçek oyuncu değil. Ocaklı +24 seviyede zayıf kaldı (7/20). Ayar yerleri: `war.js` içinde `EDGE`, `game.js` içinde `WAR.A.M * .037` satırındaki sınıf çarpanları.

### Unity'de telefon sürümü (`unity/KUT`)

Kullanıcının kararı (23 Aralık): **web sürümü yayımlanmayacak, oyun yalnız mobil.** `web-deneme` kuralların kaynağı olarak kalır. Mac'e Unity kurulmayacak.

**Gerçek telefonda ilk ölçüm (23 Aralık, 1080x2340, deneme 1):** 45-57 fps.

**Unity'de olanlar:** uygulama içi güncelleme, demirci (üç vuruş, +9, kor), Karakoncolos, iksirci, yerde görev izi, büyük harita, ana görevlerden sonra dönen av görevleri, yenilenen harita (zemin dokusu, çimen, dere, dağlar), dört sınıf ve ikişer yetenek, atılma, iksir, kurt, bozkurt, yonga, dev damarı, 12 bot, 5 görev, göreve yürüme, takip kamerası, küçük harita, sesler, iki dil, kayıt, hız göstergesi (sol alt). **Sürüm 3:** gerçekçi modeller (`Assets/KUT/Gercek`, hazırlayan betikler `araclar/gercek/`, kaynak ve lisans `KAYNAKLAR.md`), tepeden kamera, dokunarak hedef seçme (`Av.cs`), kırmızı uyarılı düşman saldırıları, sürü başı, eşya düşmesi, çanta ve 8 parça kuşam (`Esya.cs`, `Arayuz3.cs`), stat ve yetenek puanı, 8. seviyede yol ve üçüncü yetenek, demircide her parçaya + basma. Kahramanlar Humanoid iskelet kullanır, hareketleri `Model.cs` PlayableGraph ile elle ilerletir.

**Sürüm 4 (0.1.4):** ikinci harita **Devin Omzu**. Haritalar `Kural.Diyarlar` içinde, etkin olan `Kural.D` / `Zemin.No`; geçiş `Oyun.Gec` (`Av.cs`), yol taşı ya da büyük haritadaki tuşla, yedi oba görevi bitince açılır. Yükseklik, engel, küçük harita ve dizilim `araclar/gercek/omuz.py` ile üretilir (`zemin2.bytes`, `zemin2.png`, `aktarim/omuz.json`), sahneye `GercekKur.OmuzYap` koyar. Yeni düşman modelleri `araclar/gercek/kit2.py`. Düşman özel saldırısı `Tur.oz`: atla, yuvar, ayaz (daire, yavaşlatır), ez (önüne vurur), tos (boğa, taşa çarpınca sersemler). Oynanış: son anda kaçma ödülü (`TamZamaninda`), dolmak üzere olan yeteneğin sıraya alınması, koşunca saldırının sürmesi, hedef değiştirme tuşu, menüde "sıradaki hedef" ve titreşim. Yedi yeni görev, altı av görevi. Sınama: `OyunKur.Dene -kisim 2` (`-poz 1` yalnız görüntü).

**Sürüm 5 (0.1.5), kullanıcının geri bildirimi:** yaratıklar kaçınca bırakır (`kovT`, `vazT`), aynı anda en çok üçü saldırır; vuruş taşa (dev damarı) yalnız dokununca ya da görev isteyince gider (`VurBas`); kamera varsayılan arkadan, kamera tuşuyla üç duruş, parmakla her açı, açı kaydedilir; can azalınca yalnız kenarlar kızarır. İlk ölçüm: Devin Omzu'nda 48 fps (1080x2340, 0.1.4). Sınama: `-kisim 2 -poz 2`.

**Sürüm 6 (0.1.6), kullanıcının kararları:** (1) Karakter bir kez seçilir, sonra hep onunla oynanır (`Oyun.Kayitli`). (2) Roller (`Takim.cs`): Alp öncü, Kam şifacı, Avcı nişancı, Ocaklı kırıcı; oyuncunun yanında eksik üç rolü yapay arkadaşlar doldurur, menüden kapanır. (3) Yaratıklar kendiliğinden saldırmaz, yalnız vurulan karşılık verir. (4) Knight Online düzeni: her yaratığın canı ve zırhı var (`Tur.zirh`, `Zirh`, `Isleme`, `Ustun`), güç arttıkça vuruş sayısı düşer; hedefin adı yeşil/sarı/kırmızı kolaylığını gösterir. (5) En yüksek seviye 80 (`Kural.EnSv`), bölge başına yaklaşık on seviye; deneyim seviye farkına bağlı (`DenPay`), yedi seviyeden çok aşağıdaki yaratık iyi eşya düşürmez. Merdiven: solucan 1, yavru 2, kurt 3, yonga 4-5, bozkurt 7, Karakoncolos 9; ak kurt 10-11, obur 12, buzul 13, arçura 15, Demir Boğa 17. Başa iki görev eklendi, eski kayıtlar kaydırılır (`Kayit.surum` 5). Yer artık kameranın önünde kesilmez. "Güçlen" tuşu en iyi eşyaları giydirir, puanları dağıtır. Sınama: `-kisim 2 -poz 2` (pasiflik, vuruş sayıları), `-poz 3` (roller).

**Sürüm 7 (0.1.7), kullanıcının kararları:** takım kendiliğinden gelmez, oyuncu kurar (`Davet`, `Cikar`, en çok 4 kişi). Hasar payı: deneyim ve ganimet indirilen cana göre bölünür, takım tek kişi sayılır (`Mob.hasar`, `Pay`). Takım çarpanı 1.05 / 1.1 / 1.15, dördü de klandansa 1.2 (`TakimDeneyim`; Metin2'de 4 kişi %26, Knight'ta 4 kişinin toplamı %160). Klan 5. seviyede 1000 akçeyle kurulur (`KlanKur`), üyeler şimdilik yapay, gerçek klan sunucu ister. Otomatik av `FarmAkli`: görev yaratığını yeğler, yürüyünce yeri değişir. Seviye eğrisi `Gerek` ağırlaştırıldı. Sınama: `-kisim 2 -poz 4` (`-kisa 1` hızlı), takımlı oynatma `-takim 1`.

**Sürüm 8 (0.1.8):** devler yalnız dokunulunca hedef olur (`giantTap`), yoldaşlar dairesinden kaçar; Avcı düğmesi yeniden çizildi (`araclar/yay_simge.py`); takım devleri Kor Ata (oba, sv12) ve Ayaz Ata (donmuş göl, sv20): `Tur.dev`. Son 6 saniyede 3 ayrı kişi vurmuyorsa kabuk kapanır (`KabukKapali`): hasar yirmide bire iner, can dolar. Ödül: başka yerden düşmeyen **Kadim** (r=4, +4) eşya, ilk devirişte silah kesin, sonra %60. Demirci şansı Knight düzenine çekildi. Kullanıcı Knight/Metin2 örneklerini tek tek vermek istemiyor, kendimiz inceleyip uyarlayacağız: `KNIGHT_METIN_INCELEME.md` (yapım sırası da orada). Sınama: `-kisim 2 -poz 5`.

**Sürüm 9 (0.1.9):** takım 8 kişi (`TakimBoy`, önerilen 2 Alp 2 Avcı 2 Ocaklı 2 Kam, `TakimDoldur`). Harita başına dört dev (`Diyar.devler`: Bekçi ve Ata), en az 4 kişi, 4 dakikada geri doğar, can azalınca yardımcı çağırır (`DevCagir`); oyuncu düşse de takım dövüşür. Rakip takım (`RakipAkli`) boştaki devi keser. Dev yalnız dokunulunca hedef olur, alan vuruşu ve çekme yeteneği değmez. Çanta: gerçek görseller (`araclar/gercek/esya.py` + `esya_renk.py` -> `Resources/Esya`), yeni işareti `Esya.y`. Sesler `araclar/gercek/ses.py` (Kenney Impact Sounds CC0 + üretilmiş kiriş ve rüzgâr) -> `Resources/Ses`. Sınama: `-poz 5` dev dövüşü (`-kisa 1`: oyuncu düşürülür), `-poz 6` takım, rakip, çanta.

**Sürüm 14 (0.1.14):** bıçakla başlangıç (`Esya.b`, `Oyun.El`, `Model.Bicak`; parçaları `GercekKur.SilahHazirla` hazırlar), ilk görevden sonra araya giren silah görevi (`SilahGorev`, numaraları kaydırmaz), dükkân (`Dukkan.cs`, `Arayuz4.cs`, yerler `Kural.D.dukkan`, tezgâhlar `GercekKur.Tezgahlar`, modeller `araclar/gercek/dukkan.py`). Dükkân yalnız düz eşya satar, fiyat `SilahFiyat` x `YerOran`. Takım deneyimi arttı: 12. seviyede her ikili yalnızdan %23-39 hızlı (3 tekrar, aynı eşya, `-poz 10 -tekrar 3`). "Takımdan çık" tuşu. Sınama: `-poz 11`.

**Sürüm 15 (0.1.15):** 0.1.14'teki dükkân tezgâhları demirci penceresinin görüşünü kapatıyordu, kamera açısı haritaya göre ayrıldı (`Dongu.cs`). Yeni kurulum İngilizce açılır; önceden Türkçe oynayan Türkçe kalır. `OyunKur.Dene -dil 0` İngilizce dener.

**Sürüm 16 (0.1.16):** kullanıcı üç menü tasarımından 1'i, **Kor Taş**'ı seçti; bütün pencereler ve savaş ekranı ona göre kuruldu. Parçaları `araclar/kor_parca.py` çizer (`Resources/Kor`), `Kod/KorTas.cs` kullanır: `Kap` pano ve kutu, `KapY` yuvarlak düğme, `Bar` dolan çubuk, `Renkle` düğme rengi, `Para` akçe ve köz hapları, `Kapa` ✕. Yeni pencere eklerken düz renkli `Boya` yerine bunları kullan.

**Sürüm 17 (0.1.17):** `Kod/Kese.cs` altın kesesi (PlayerPrefs `kut.kese`), koruma tılsımı (haftada 5, yanacak eşya bir seviye düşer, şans değişmez, devden %25 düşer) ve premium 15/30 gün (deneyim ve akçe 1.3 kat, çanta 36). `Arayuz5.cs` mağaza penceresi ve demircideki koruma düğmesi. **Altın denemede bedava, gerçek ödeme yok.** Gerçek mağazada kese ve saat sunucuda tutulmalı. Takım bonusu yalnız 15 metre içindeki ayakta arkadaşları sayar (`Takim.cs` `Yan`); oyuncu uzaktaysa takımın kestiğinden yalnız kendi vurduğunun payını alır. Sınama: `-poz 12`.

**Sürüm 22 (0.1.22):** kullanıcı 0.1.21'de 46-52 fps, arada 5 fps gördü. Ölçüm (`-poz 17`): oyun hesabı karede 2 ms, en uzun 44 ms; donma çizimden geliyor olmalı (telefonda doğrulanmadı). `Dongu.CizSec`: en yakın 26 kişi çizilir, 10'u gölge atar, 15 m ötesi seyrek canlanır. `Isin`: yaratıklar açılışta görünmeden bir kez çizilir. Sol alttaki yazı en uzun donmayı, zamanını ve kişi sayısını tutar. Demir Boğa görevi: boğa ölüyken av görevi atlanır, görev eldeyse geri sayım yazar ve en çok 45 sn sürer (`Av.BasSay`). Kullanıcı oyunu sıkıcı buluyor: ana görevler bitince aynı 6 av dönüyor.

**Sürüm 21 (0.1.21):** lisansı sakıncalı 9 model yerine kendi modellerimiz (4 kahraman, kurtlar, Karakoncolos, Boğa, Obur; ayrıca kostümler ve çanta resimleri). Hepsi CC0 temelli, liste `KAYNAKLAR.md`. Üretim betikleri `araclar/gercek/insan/` (Blender `bpy`; `RENK=…` kostüm rengi, `hafif2.py` uzak kopya). Resim almak: `ModelBak.Cek -kim Alp,Kam -boy 1.9`. **Tuzaklar:** iskelet değişince yalnız FBX `.meta` dosyası `fileFormatVersion`+`guid` satırlarına indirilir; doku `.meta` dosyaları SIFIRLANMAZ (`KostumKur.Kur` "DOKU YOK" yazar, kostümler dokusuz kalır). GitHub 100 MB üstü dosyayı almaz: APK 98,7 MB (103,5 milyon bayt), bu yüzden kostüm dokuları 1024. Yeni içerik eklenmeden önce yer açılmalı. Denenmedi: telefonda akıcılık ve ısınma, yeni modellerle iPhone derlemesi.

**Sürüm 20 (0.1.20):** sol taraf küçüldü (kullanıcı `Arayuz.Duzen = 1` seçti; `Arayuz8.cs`): kısa can panosu, tek satır görev, üyeler can halkası. Düzen 2 (sağ da küçük) ve 3 (gizlenen) kodda duruyor, sınama `-poz 16 -duzen N` (`Kaplama` ekranın dolu yüzdesini verir). iPhone derlemesi iki kez geçti.

**Sürüm 19 (0.1.19):** ilk dakikalar. `Baslangic.cs`: oyun bir düşle açılır (`ruya`, seviye 40, 8 kişi, Kor Ata, en çok 42 sn, `kut.ruya` bir kez; düşte `Kaydet`, `TakimYaz` ve ganimet kapalı), kurt görevinde bir savaşçı yanına gelip takım teklif eder (`Teklif`), görev sonunda bir nadir parça düşer. Demirci görevi 7. sıradan 4. sıraya geldi (kayıt sürümü 6, eskiler taşınır). Büyük düşmanın önü .85, arkası 1.35 vurur (`Takim.Yonu`, altın yay `Efekt.HedefCiz`). Zırh ve takılar da yandıkça şans kazanır (`Kahraman.kz`, yuva başına; +9 ortalama 58 deneme, önceden binlerceydi). Müzik: `Ses.Muzik`, dosyalar `Resources/Muzik`, üretimi `araclar/gercek/muzik.py`, harita müziği `Diyar.muzik`. Kayıt yedeği `Yedek.cs`: kopyalanan kod, iPhone'da ayrıca iCloud (`Plugins/iOS/KutBulut.mm`, yetki `Editor/IosEk.cs`). Sınama: `-poz 14` (düş, teklif, yedek, arkadan vurma, zırh), `-poz 15` (ilk dakikaların saati).

**iPhone:** `araclar/unity.sh OyunKur.Ios` Xcode projesi çıkarır (`KUT_IOS`, ayrı bir proje kopyasında çalıştır: hedef değişince her şey yeniden içeri alınır). `iphone` dalına parça parça konur, oradaki `.github/workflows/iphone.yml` macOS makinesinde derler. İmzasız derleme geçti; imza ve TestFlight sırada. App Store'un kopya koruması CC-BY ve CC-BY-SA'nın "teknik önlem" maddesiyle çelişebilir: iPhone sürümünde yalnız CC0, OGA-BY ya da sanatçısından izinli modeller kalmalı (liste `KAYNAKLAR.md`).

**Sürüm 18 (0.1.18):** görünüşler: 12 kostüm (sınıf başına 3), Alp için 7 kılıç, bütün silahlar için 4 ışık. Kalıcıdır, güç vermez (kullanıcının kararı). Liste ve fiyat `Kod/Gorunus.cs`, pencere `Arayuz6.cs`, sahiplik `Kese.cs`, takma `Model.Gorun`. Silah +7'den sonra kendiliğinden parlar (+7 mavi, +8 altın, +9 parlak altın). Parçaları `KostumKur.Kur` üretir (kahraman modeli değişince yeniden çalıştır), küçük resimleri `KostumBak.Cek` çeker. Yeni modeller `araclar/gercek/kostum_kit.py` ile iskelete oturtulur. Sınama: `-poz 13`. Kullanıcı elle çizilmiş resimleri yapay buluyor; görsellerde gerçek sanatçı modelleri kullan.

**Sürüm 13 (0.1.13):** takım gücü puanla büyür (`GucOran`, %12-30, 60 sn). Dev canları altı yetenekle yeniden ölçülüp artırıldı (`-poz 5` artık altı yeteneği de kullanır). `-poz 10`: 1, 2, 3 kişiyle seviye kasma ve akçe geliri. Mana eklenmeyecek (kullanıcı kararı).

**Sürüm 12 (0.1.12):** sınıf başına altı yetenek (`Yetenek.cs`: `YetSv` açılma seviyeleri, 4 takım gücü, 5 ve 6 saldırı ya da şifa), yol 5. seviyede, `sk` dizisi 9 uzunlukta (`YetPuan` eşler), yetenek sayfası iki bölüm. Logo "Kor Taş": `araclar/gercek/logo.py` çizer, `araclar/logo_yerlestir.py` oyuna ve `Assets/KUT/Simge` simgelerine koyar, `SimgeKoy` Android simgesini ayarlar. Sınama: `-poz 9`.

**Sürüm 10 (0.1.10):** dev yuvasında sabit (`DevSabit`, `DevUzak`: erişemediğine kaya atar, geri itilmez), yoldaşlar dev çevresinde sabit yer alır (`DevDovus`). Seviye farkı büyükse uyarı (`giantHigh`); takım gücü oyuncunun seviyesiyle artar, kullanıcı böyle istedi. Renkli yetenek simgeleri `araclar/yetenek_simge.py` -> `Resources/Yetenek`, hazır olunca parlar, "BAS!" (`YetParla`). "Parçala" yerine "Sat", çanta dolunca en değersiz eşya satılır, 20/24 ve DOLU uyarısı. Sınama: `-poz 7`. 

**Sürüm 11 (0.1.11):** oyun **yalnız yatay** (kullanıcı istedi). Arayüz ölçüsü 412 birim yükseklik; bütün pencereler yeniden yerleşti: savaş tuşları sağ altta, harita sağ üstte, takım solda iki sütun, çanta ve demirci sağda pano (`PanoOrani`, kamera kahramanı boş yarıya kaydırır). Bütün pencerelerin resmi: `-poz 8`. Deneme resimleri 1786x824. Logo fikirleri kullanıcıya gösterildi, seçilmeden oyuna konmaz.

**Unity'de henüz olmayanlar:** üçüncü ve sonraki bölgeler, son gece, klan savaşı, mağaza, otomatik av, botların oyuncuya yer bırakması.

| Betik | İş |
| --- | --- |
| `araclar/aktar.py` | Modelleri, zemin yüksekliğini ve dokusunu web denemesinden yazar |
| `araclar/ikon.py` | Simgeleri ve yazıları yazar |
| `araclar/unity.sh Aktar.Hepsi` | Sahneyi yeniden kurar (`Sahne/Oyun.unity`) |
| `araclar/unity.sh OyunKur.Dene -cikti /tmp/kut` | Oyunu ekransız oynatır, görüntü alır |
| `araclar/unity.sh OyunKur.Android` | APK çıkarır (`KUT_APK` yol, `KUT_NO` sürüm numarası) |
| `araclar/yayinla.sh APK NO "tr not" "en not"` | APK'yı ve `surum.json` dosyasını `apk` dalına koyar, telefondaki oyun güncellemeyi görür |

Konumlar kodda web yönündedir, çizerken x ters çevrilir (`Zemin.Yer`). **İmza anahtarı:** `~/.android/debug.keystore`. Güncellemenin eski sürümün üstüne kurulması için hep aynı anahtar gerekir (sertifika SHA-256 `66688033…1068`). Anahtar depoda yok, kullanıcıda `kut-deneme-anahtari.keystore` adıyla duruyor; yeni bir çalışma alanında ondan iste ve bu yola koy.

Mağaza sürümünde `KUT_MAGAZA` tanımlanmalı ve `KutGuncelle.androidlib` çıkarılmalı: mağazalar kendi dışından güncellemeye izin vermez.

### 4. Sonra

1. Unity'ye taşıma ve sunucu: hesap, gerçek oyuncular, taraflar, grup, sohbet, pazar, zindan. Sunucu aylık ücretlidir, önce bütçe sorulur.
2. Klanlar, klan savaşı, kuşatma, Apple ödemesi, ardından App Store.
3. Binek, simya, balıkçılık ve benzerleri.

Kullanıcının karar vereceği iki konu var: iki tarafın adı (öneri: Uyutanlar ve Uyandıranlar) ve aylık sunucu bütçesi.

## Bot kuralı ve sunucu için ölçümler (ayrı sohbette yapıldı)

Bunlar benzetim ve kaba ölçüm, gerçek oyuncu ya da gerçek sunucuyla denenmedi.

- **Av bölgesi sayısı az olmalı.** Bölge başına 20 kişilik yer varsayıldı. Yüzde, bir oyuncunun avda başka gerçek oyuncu olmadan geçirdiği süredir (`python3 dus_kurali.py`, 20 tekrar):

| Günlük oyuncu | 2 av bölgesi | 6 av bölgesi |
| --- | --- | --- |
| 75 | %43 | %69 |
| 220 | %14 | %42 |
| 730 | %1 | %11 |

- **Av bölgesinde yer sayısı sabit kalamaz.** `seats.js` dolunca yeni oyuncuyu almaz. Oba ve savaş için doğru, ama av bölgesinde yer dolunca bölgenin ikinci kopyası açılmalı. Benzetimde bir bölge 39 kişiye çıktı.
- **Bot göz önünde birden kaybolmasın.** Av bölgesinde işini bitirsin, kampa yürüsün, orada ayrılsın. Benzetimde 90 saniyede en çok bir bot ayrıldı, 60 saniyede en çok bir bot döndü.
- **Botların sınırı (öneri):** sıralamaya girmez, ödül almaz, eşya satmaz. Çevrimiçi sayısı yalnız gerçek oyuncuyu gösterir.
- **Hikâye adı (öneri):** botlar uyuyan devin düşleri olabilir. Adın yanındaki "bot" yazısının yerine geçmez.
- **Sunucu yükü:** 200 gerçek oyuncu ve 300 yaratık bir çekirdeğin %1'inden azını kullandı, kişi başı veri 4-15 KB/sn çıktı (`node sunucu_yuku.mjs`). Ağ kitaplığı, şifreleme ve veritabanı dahil değil; gerçek yük belirgin biçimde yüksek olur.

Düzeltilecek iki şey:

- `README.md` herkesin altı haftada bir sıfırdan başladığını söylüyor. Sistem listesinde ise karakter, seviye ve silah kalıcı, yalnız toprak ve klan sıralaması sıfırlanıyor. Kullanıcıya sorup README'yi düzelt.
- `shop.js` içindeki seviye fonu son ödülünü 40. seviyede veriyor. İlk sürümün seviye tavanı 40'ın altında kalırsa bu ürün satılmamalı.

İlk sürüm planı, sunucu gideri ve gelir hesabı bu açık depoda yok. Kullanıcıda "KUT ilk surum plani" adlı dosya var, gerekince ondan iste.

## Dosyalar (`web-deneme`)

| Dosya | İş |
| --- | --- |
| `index.html` | Ekranlar, tuşlar, stil |
| `game.js` | Oyun döngüsü, dövüş, görevler, botlar, kayıt |
| `war.js` | 8'e 8 savaş kuralları ve yapay savaşçılar |
| `seats.js` | Yerleri botlarla doldurma kuralı |
| `gear.js`, `panel.js` | Kuşam kuralları ve kahraman, demirci, savaş pencereleri |
| `shop.js` | Mağaza, premium, sezon |
| `lang.js` | İngilizce ve Türkçe yazılar, ikisi hep aynı sayıda olmalı |
| `heroes.js`, `mobs.js`, `world.js`, `nature.js`, `kit.js`, `sfx.js` | Karakterler, yaratıklar, dünya, doğa, model araçları, ses |

Oynanabilir sayfa ilk hesaptaki özel bir artifact'ta duruyor, diğer hesaptan güncellenemez. Yeni hesapta `web-deneme` içindeki 14 dosyayla yeni bir artifact oluştur ve kullanıcıya onun bağlantısını ver.

## Sınama

Playwright (Python) ve Chrome gerekir. `three` paketi `araclar` içinde `npm i three@0.180` ile kurulur. Chrome yolu `CHROME` değişkeninden okunur.

| Betik | İş |
| --- | --- |
| `savas.py` | Savaşı çok kez kendi oynatır |
| `savas_ekran.py`, `canli.py` | Savaş ekranı görüntüleri ve gerçek dokunuşla deneme |
| `cizim_yuku.py` | Oba ve savaşın çizim yükü |
| `denge.py` | Baştan sona birkaç dünya oynatır |
| `islev.py` | 14 işlev denetimi |
| `yerler.py` | Oyuncu gelince botun ayrılmasını oyunun içinde sınar |
| `dus_kurali.py` | Av bölgelerinde bot sayısını ve yalnız kalma süresini benzetir |
| `sunucu_yuku.mjs` | Dünyanın kaba işlemci ve veri yükünü ölçer |
| `koltuk.mjs` | Yer kuralını 80.000 giriş çıkışla sınar (son sonuç: hata 0) |

Sayfada `window.kut` oyunun içini verir. `kut.logic(dt)` ilerletir, `kut.draw(dt)` çizer, `window.__hold = true` döngüyü durdurur.

## Bilinen tuzaklar

- `.sheet`, `#bas` ve `.alt3` zeminleri hafif saydam kalmalı (`#33202bfa`). Tam opak olunca görüntü almada tuvalin üstü boş çıkıyor.
- `panel.js` içinde `S()` doğrudan ses nesnesini verir, `S().sfx` yoktur.
- Uzun yürüyüşler `flow` ve `walk` yol bulucusunu kullanır, düz çizgi yürütme takılıyor.
- Oyun **gerçek telefonda ölçülmedi**. Yazılımla çizimde savaş, obayla aynı yükte çıktı (115 çizim çağrısı, 172 bin üçgen; oba 177 ve 198 bin).
