# Begum Midwife Clinic - Yapim Sureci ve Asamalar

## 1. Oyun Amaci

Bu oyun, ebe olarak calisan Begum icin telefonunda rahatca oynayabilecegi kisisel bir hediye oyunudur. Oyun App Store yayini hedeflemez; PC'den dogrudan Apple cihaza aktarilip oynanacak sekilde gelistirilir.

Ana duygu: Begum'un kendi meslegini tatli, oynanabilir, hafif tycoon destekli ama simulator tarafi daha guclu bir klinik deneyimi olarak gormesi.

## 2. Ana Oyun Dongusu

1. Hasta hastane girisinden gelir.
2. Bankoya gidip sirasina girer.
3. Begum hasta ile konusur.
4. Hasta sikayetini soyler.
5. Begum dogru odaya yonlendirir.
6. Hasta odada veya bekleme alaninda sirasini bekler.
7. Begum gerekli isleme katilir.
8. Tahlil/tetkik sonucu cikar.
9. Sonuca gore tedavi uygulanir.
10. Hasta iyilesirse bankoya doner.
11. Odeme alinir.
12. Hasta yuruyerek hastaneden cikar.
13. Kazanilan para ile oda, cihaz, mobilya ve calisan gelistirilir.

## 3. Su Ana Kadar Kurulan Sistemler

- FPS oynanis temeli.
- `G` tusu ile FPS/TPS kamera gecisi.
- Hasta ile bankoda diyalog sistemi.
- Diyalogda dis kamera/TPS benzeri gorunum.
- Oda secim paneli.
- Muayene, ultrason, rontgen, asi, ilac, tedavi ve dogum odalari.
- Hastalarin odalara yonlendirilmesi.
- Tetkik/tedavi sure sistemi.
- Yuvarlak ilerleme gostergesi.
- Sonuc/tedavi takip mantigi.
- Odeme ve taburcu akisi.
- Para kazanma ve gelisim temeli.
- Begum modeli, renkleri ve yurume animasyonu.
- Furkan modeli, ziyaret sistemi, sohbet/opusme ani.
- Dogum hastasi icin ozel model.
- Gercek banko modeli.
- Runtime NavMesh temeli.

## 4. Hedef Platform

Ilk gelistirme Unity Editor ve PC uzerinden yapilir.

Son hedef:
- iPhone/iPad uzerinde oynanabilir build.
- App Store gerekmez.
- Xcode ile cihaza direkt yukleme hedeflenir.
- Mobil kontroller FPS/TPS icin eklenir.

## 5. Oynanis Tarzi

Oyun ilk kiside oynanir.

Ek gorunumler:
- `G` ile dis kamera/TPS gorunum.
- Hasta diyaloglarinda otomatik dis kamera.
- Bazi islem anlarinda kamera isleme odaklanabilir.

Mobilde:
- Sol tarafta sanal joystick.
- Sag tarafta kamera bakis alani.
- E tusunun yerine ekranda etkilesim butonu.
- Oda secimi, tedavi, asi gibi islemler icin dokunmatik UI.

## 6. Klinik Akisi

### Banko

Hasta bankoya gelir ve sikayetini soyler.

Begum:
- Hastayi dinler.
- Dogru odayi secer.
- Yanlis secim yaparsa hasta ipucu verir veya memnuniyet duser.

### Bekleme Alani

Odalar ilk basta tek kisiliktir.

Eger gerekli oda doluysa:
- Hasta bekleme alanindaki koltuklara gider.
- Sabir bari azalmaya baslar.
- Oda bosalinca otomatik veya Begum yonlendirmesiyle odaya gider.

### Odalar

Baslangic odalari:
- Dogum odasi
- Muayene odasi
- Ultrason odasi
- Rontgen odasi
- Asi odasi
- Ilac danisma
- Tedavi odasi

Her odada:
- Odaya ait cihaz/mobilya olur.
- Hasta cihaz/sedye/koltuk pozisyonuna gider.
- Begum odada bulunmadan bazi islemler ilerlemez.
- Ultrason/rontgen gibi cihaz islemleri baslatildiktan sonra otomatik ilerleyebilir.

## 7. Tetkik ve Tedavi Sistemi

Her hasta vakasi su bilgilerle tanimlanir:

- Hasta adi
- Cinsiyet
- Sikayet metni
- Gerekli oda
- Gerekli islem
- Islem suresi
- Islem sonucu
- Tedavi gerekip gerekmedigi
- Odeme miktari
- Memnuniyet etkisi

Ornek:

```text
Hasta: Zeynep
Sikayet: Sancilarim siklasti, dogum destegi gerekiyor.
Gerekli oda: Dogum odasi
Islem: Dogum destegi
Sure: 9 saniye
Sonuc: Anne ve bebek stabil.
Odeme: 420 TL
```

## 8. Gorunen Mekanikler

Oyuncu islemleri ekranda gormelidir.

Ornekler:

- Asi yapma:
  - Hasta sandalyeye oturur.
  - Begum hastanin yanina gelir.
  - Ekranda asi butonu veya mini islem cikar.
  - Enjektor/kol animasyonu oynar.
  - Hasta bar dolunca islem tamamlanir.

- Ultrason:
  - Hasta sedyeye uzanir.
  - Begum cihazin yanina gelir.
  - Cihaz baslatilir.
  - Ekranda ultrason sonucu cikar.

- Rontgen:
  - Hasta cihaza pozisyonlanir.
  - Kisa bekleme suresi olur.
  - Film/sonuc paneli cikar.

- Muayene:
  - Hasta sedyeye oturur veya uzanir.
  - Begum odadayken sure ilerler.
  - Sonuc metni cikar.

## 9. Sabir ve Memnuniyet Sistemi

Her hastanin sabir bari olur.

Sabir azalir:
- Bankoda uzun beklerse.
- Oda doluyken cok beklerse.
- Begum yanlis odaya yonlendirirse.
- Islem baslamadan uzun sure beklerse.
- Tedavi gecikirse.

Sabir artabilir veya kayip yavaslayabilir:
- Bekleme alani konforluysa.
- Daha iyi mobilya varsa.
- Calisan sayisi artarsa.
- Dogru ve hizli yonlendirme yapilirsa.

Memnuniyet etkisi:
- Yuksek memnuniyet daha fazla odeme getirir.
- Dusuk memnuniyet odemeyi azaltir.
- Cok dusuk sabir kriz/saldiri ihtimali dogurur.

## 10. Sinirlenme ve Kriz Sistemi

Sabir bari sifira yaklasan hasta sinirlenebilir.

Sinirlenen hasta iki sekilde davranir:

1. Soylenme
   - Hasta bankoda veya bekleme alaninda sikayet eder.
   - Konusma balonu cikar.
   - Klinik memnuniyeti duser.
   - Begum hasta ile konusup sakinlestirebilir.

2. Saldiri
   - Dusuk ihtimalle hasta Begum'e saldirir.
   - Hasta Begum'e dogru yurur.
   - Kavga/itme animasyonu baslar.
   - Begum'un can bari azalabilir.

## 11. Can ve Kavga Mekanigi

Begum'un can bari olur.

Can azalir:
- Saldiran hasta vurursa.
- Kriz aninda Begum zamaninda kacamazsa.

Begum savunabilir:
- Ekranda savunma butonu.
- Kisa refleks mini oyunu.
- Dogru zamanda basarsa hasar azalir.

Hasta can/sakinlik bari:
- Saldiran hastanin sakinlestirme veya etkisiz hale getirme bari olur.
- Begum tek basina zor sakinlestirir.
- Calisan varsa yardim edebilir.

Furkan yardimi:
- Furkan hastane icindeyse ve Begum'e saldiri olursa otomatik yardima gelir.
- Saldiran hastaya tek hamleyle mudahale eder.
- Hasta etkisiz hale gelir veya hastaneden cikar.
- Bu sahne kisa, tatli ve abartisiz olmalidir.

## 12. Tycoon ve Gelisim Sistemi

Para kazanma:
- Hasta odemeleri.
- Dogru tedavi bonusu.
- Hizli hizmet bonusu.
- Yuksek memnuniyet bonusu.

Para harcama:
- Yeni oda acma.
- Oda buyutme.
- Cihaz gelistirme.
- Mobilya alma.
- Bekleme koltugu alma.
- Calisan ise alma.

Gelistirme etkileri:
- Daha hizli tetkik.
- Daha yavas sabir kaybi.
- Ayni anda daha fazla hasta bakma.
- Daha yuksek odeme.
- Daha iyi klinik gorunumu.

## 13. Calisan Sistemi

Baslangicta klinikte sadece Begum vardir.

Sonra:
- Hemsire/yardimci alinabilir.
- Calisanlar basit hasta yonlendirme yapabilir.
- Bazi islemleri hazirlayabilir.
- Sabirsiz hastalari sakinlestirebilir.

Calisan seviyesi:
- Hiz
- Sakinlestirme gucu
- Islem yardimi
- Maas gideri

## 14. UI Parametreleri

Ust barda gosterilecekler:

- Begum can bari
- Para
- Klinik memnuniyeti
- Calisan sayisi
- Gun/saat bilgisi
- Aktif hasta sayisi

Hasta ustunde:
- Isim
- Sabir bari
- Islem ilerleme bari
- Durum ikonu

Banko/oda UI:
- Etkilesim butonu
- Oda secimi
- Tetkik sonucu
- Tedavi secimi
- Odeme bilgisi

## 15. Mobil Kontrol Asamasi

PC kontrolleri tamamlandiktan sonra mobil kontrol eklenir.

Mobil icin:
- Sol joystick
- Sag kamera kaydirma alani
- Etkilesim butonu
- Kosma/yavas yurumeyi gerekirse otomatik ayarlama
- Oda secimi icin buyuk butonlar
- Asi/tedavi mini oyunlari icin dokunmatik kontroller

## 16. Uretim Asamalari

### Asama 1 - Mevcut Sistemi Saglamlastirma

- Hasta duvardan gecme sorunlarini tamamen bitir.
- Oda giris/cikis noktalarini netlestir.
- Banko modelini dogru konum/rotasyona oturt.
- Begum/Furkan/hasta animasyonlarini stabil hale getir.
- Diyalog panelini mobil ekran icin uygun hale getir.

### Asama 2 - Hasta Sirasi ve Oda Doluluk Sistemi

- Her oda tek kisilik baslasin.
- Oda doluysa hasta bekleme alanina otursun.
- Oda bosalinca hasta siradaki isleme gitsin.
- Oda kapisi/cihaz/sedye konumlari net olsun.

### Asama 3 - Sabir ve Memnuniyet

- Her hastaya sabir bari ekle.
- Bekleme surelerine gore sabir azalsin.
- Dogru/hizli tedavide memnuniyet artsin.
- Memnuniyet odemeye yansisin.

### Asama 4 - Gorunen Tedavi Mekanikleri

- Asi yapma mini mekanigi.
- Ultrason baslatma ve sonuc alma.
- Rontgen cekme ve film sonucu.
- Muayene animasyonu.
- Dogum destegi animasyonu.

### Asama 5 - Kriz ve Saldiri Sistemi

- Sinirlenen hasta davranislari.
- Soylenme balonlari.
- Saldiri ihtimali.
- Begum can bari.
- Savunma/kacma/sakinlestirme.
- Furkan yardim sistemi.

### Asama 6 - Tycoon Gelisim

- Oda satin alma.
- Oda buyutme.
- Cihaz gelistirme.
- Mobilya alma.
- Calisan alma.
- Gelismelerin oynanisa etkisi.

### Asama 7 - Mobil Hazirlik

- Dokunmatik kontroller.
- Mobil UI duzeni.
- Performans optimizasyonu.
- iPhone ekran oranlari.
- Xcode ile cihaza yukleme.

### Asama 8 - Kisisel Dokunuslar

- Furkan'in ara ara gelmesi.
- Begum'e ozel tatli mesajlar.
- Klinik icinde kucuk surpriz objeler.
- Baslangic ekraninda hediye notu.
- Kazanilan basarilarla anilar veya mesajlar acilmasi.

## 17. Oncelik Sirasi

En yakin hedef:

1. Banko ve klinik yerlesimini tamamen oturtmak.
2. Hasta oda sirasi/bekleme sistemini tamamlamak.
3. Sabir bari eklemek.
4. Asi ve muayene gibi gorunen tedavi mekaniklerini eklemek.
5. Oda/cihaz gelistirme sistemini genisletmek.
6. Mobil kontrolleri eklemek.

## 18. Ton ve Sinirlar

Oyun tatli, eglenceli ve kisisel olmalidir.

Saldiri/kavga mekanigi fazla sert olmamalidir:
- Komik ve hafif abartili olabilir.
- Begum'u rahatsiz edecek seviyede siddetli olmamali.
- Furkan yardimi koruyucu ve tatli hissettirmelidir.

Oyunun genel hissi:
- "Begum'un kendi klinigi"
- "Furkan'in kucuk surprizleri"
- "Meslegini sevimli bir oyunda yasamak"
- "Can sikildiginda telefonda acip 5-10 dakika oynanacak sicak bir simulator"

