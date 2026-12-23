# KUT devir notu

Bu notu okuyan Claude: işe buradan devam et. Son güncelleme 23 Aralık 2026. Kullanıcıyla Türkçe konuş, işi kendin yap, ondan yalnız onay iste.

## Oyun ne

Metin2 ve Knight Online tarzında, tasarımı bize özgü, **yalnız telefon için** çok oyunculu rol yapma oyunu. Ana dil İngilizce, Türkçe de duruyor, telefonun dilinde açılıyor. Önce App Store, sonra Android. Oyun bir bütün olarak bitmeden mağazaya gönderilmeyecek.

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
| 8'e 8 Damar Savaşı (`war.js`), skor, klan canları, işaret, toplanma, sonuç, şan ve unvan | Oynanıyor, **denge ayarı bitmedi** |
| Botların yer tutma kuralı (`seats.js`) | Kural yazıldı ve sınandı, **oyuna bağlanmadı** |
| Unity projesi (`unity/KUT`) | Yalnız modeller ve köy sahnesi var |
| Sunucu, hesap, gerçek oyuncular | Başlanmadı |

## Sıradaki işler

### 1. `seats.js` dosyasını oyuna bağla

`seats(line)` yerleri tutar. `join(who, opt)`, `leave(id)`, `people(team)`, `bots(team)`, `short(team)` işlevleri var. Çizim içermez, sunucuda da aynı dosya kullanılacak.

- **Oba:** `game.js` içindeki `begin()` 12 botu `NICK` listesinden kuruyor. Bunu 13 yerlik `seats([...])` ile kur (1 oyuncu, 12 bot). Oyuncu gelince bir bot ışıkla ayrılsın (`opt.rank` ile kahramana en uzak olan seçilsin), yeni kişi kapıdan girsin.
- **Savaş:** `war.js` içindeki `start()` `LINE` ve `NAMES` ile iki klan kuruyor. Bunu `seats([takım0, takım1])` ile kur, kahraman takım 0'a girsin. Savaş sürerken gelen oyuncu bir botun yerini alsın ve kendi üssünden başlasın.
- **Denge:** Az oyunculu tarafın botları biraz daha güçlü olsun, `short(team)` bunun sayısını verir.
- **Deneme tuşu:** Menüye "oyuncu gelsin" ve "oyuncu gitsin" koy, kullanıcı kuralı gözüyle görebilsin. Üstüne "13 yer: 1 oyuncu, 12 bot" yazısı koy.
- **Dürüstlük:** Botların adının yanında "bot" yazısı var. Kaldırma, kaldırmak isterse önce oyuncuyu yanıltma ve mağaza kuralı riskini anlat.

### 2. Savaşın dengesini bitir

`cd araclar && python3 savas.py alp,kam,avci,ocakli 20 auto 12`

Hedef: ortalama oyuncu ilk savaşlarda yaklaşık %65-75 kazansın, savaş 2,5-3,5 dakika sürsün. Bugünkü ölçüm:

| Durum | Kazanma | Süre |
| --- | --- | --- |
| 12 seviye sonrası, dört sınıf, 20'şer savaş | 17-20 / 20 | 118-140 sn |
| 1 seviye sonrası, Alp ve Avcı, 12'şer savaş | 12 / 12 | 125-129 sn |
| 24 seviye sonrası, dört sınıf, 12'şer savaş | 10-12 / 12 | 91-132 sn |
| Kahraman hiç oynamazsa (önceki ayarda) | 0 / 14 | |

Ayar yerleri: `war.js` içinde `skill: R(.88, 1.12) * (team ? 1.02 + .035 * titleOf(...) : 1)` düşmanın gücü, `game.js` içinde `WAR.A.M * .037` kahramanın hasarı, `war.js` `tick` içinde `.42 + .07 * ...` çember puanı. Düşman gücüne kahramanın seviyesine göre küçük bir artış da ekle, çünkü yüksek seviyede savaş fazla kolay.

### 3. Savaştan çıkma

`leaveWar` yazısı iki dilde hazır ama tuşu yok. Menüye savaş sırasında "Savaştan çık" ekle (`warLeave()`, ödülsüz). Şimdilik yalnız kahraman seçimine dönülebiliyor, o yol çalışıyor. Çıkınca `G.cam.d` 7.6'ya dönmeli.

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
| `dus_kurali.py` | Av bölgelerinde bot sayısını ve yalnız kalma süresini benzetir |
| `sunucu_yuku.mjs` | Dünyanın kaba işlemci ve veri yükünü ölçer |
| `koltuk.mjs` | Yer kuralını 80.000 giriş çıkışla sınar (son sonuç: hata 0) |

Sayfada `window.kut` oyunun içini verir. `kut.logic(dt)` ilerletir, `kut.draw(dt)` çizer, `window.__hold = true` döngüyü durdurur.

## Bilinen tuzaklar

- `.sheet`, `#bas` ve `.alt3` zeminleri hafif saydam kalmalı (`#33202bfa`). Tam opak olunca görüntü almada tuvalin üstü boş çıkıyor.
- `panel.js` içinde `S()` doğrudan ses nesnesini verir, `S().sfx` yoktur.
- Uzun yürüyüşler `flow` ve `walk` yol bulucusunu kullanır, düz çizgi yürütme takılıyor.
- Oyun **gerçek telefonda ölçülmedi**. Yazılımla çizimde savaş, obayla aynı yükte çıktı (115 çizim çağrısı, 172 bin üçgen; oba 177 ve 198 bin).
