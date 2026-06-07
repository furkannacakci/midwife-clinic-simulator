# Begum Midwife Clinic - iPhone'a Direkt Yukleme Checklist

Bu oyun App Store hedeflemez. Amac Unity'den Xcode projesi alip iPhone/iPad'e direkt yuklemektir.

## 1. Unity Icinde Hazirlik

1. Unity'de projeyi ac.
2. `Tools > Midwife Clinic > Create Demo Scene` calistir.
3. `Tools > Midwife Clinic > Prepare iOS Build Settings` calistir.
4. Play'e basip sahnenin acildigini kontrol et.

Bu ayar su degerleri hazirlar:

- Product Name: `Begum Midwife Clinic`
- Bundle ID: `com.furkannacakci.begummidwifeclinic`
- Platform: iOS
- Orientation: Landscape
- Build Scene: `Assets/MidwifeClinicDemo.unity`

## 2. Xcode Projesi Alma

Unity'de:

1. `Tools > Midwife Clinic > Build iOS Xcode Project` calistir.
2. Build bittiginde proje su klasore cikar:

```text
Builds/iOS
```

## 3. iPhone'a Yukleme

1. Mac'te Xcode'u ac.
2. `Builds/iOS/Unity-iPhone.xcodeproj` dosyasini ac.
3. iPhone'u kabloyla Mac'e bagla.
4. Xcode ust bardan hedef cihaz olarak iPhone'u sec.
5. Signing & Capabilities bolumunde kendi Apple ID/Team sec.
6. Play/Run tusuna bas.

## 4. App Store Gerekli Degil

Bu yontemde oyun App Store'a yuklenmez. Xcode, uygulamayi direkt bagli cihaza kurar.

Not:
- Ucretsiz Apple ID ile uygulama belirli sure sonra tekrar imza isteyebilir.
- Apple Developer hesabi varsa cihazda daha uzun sure sorunsuz kalir.

## 5. Test Edilecekler

iPhone'da ilk testte su maddeler kontrol edilmeli:

- Sol joystick hareket ettiriyor mu?
- Sag ekran surukleme kamerayi ceviriyor mu?
- `E` butonu hasta/banko/tedavi etkilesiminde calisiyor mu?
- `G` butonu FPS/TPS degistiriyor mu?
- Oda secim paneli parmakla rahat kullaniliyor mu?
- Hastalar bankoya ve odalara yuruyor mu?
- Sabir bari, can, para ve memnuniyet okunuyor mu?
- Aşırı kalabalikta FPS dusuyor mu?

## 6. Sonraki Mobil Iyilestirmeler

- UI safe area destegi.
- Daha buyuk oda secim butonlari.
- Sadece mobilde gorunen kontrol ayari.
- Grafik kalite ayari.
- Dokunmatik asi/tedavi mini oyunlari.

