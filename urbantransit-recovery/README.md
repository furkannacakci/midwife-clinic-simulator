# Begum Midwife Clinic

Unity FPS/TPS ebelik simulasyonu icin ilk oynanabilir iskelet.

## Unity'de acma

1. Unity Hub ile bu klasoru proje olarak ac:
   `/Users/furkannacakci/Documents/Playground/urbantransit-recovery`
2. Unity acilinca ust menuden `Tools > Midwife Clinic > Create Demo Scene` sec.
3. `Assets/MidwifeClinicDemo.unity` sahnesini Play et.

## Oynanis

- Begum FPS kamera ile klinikte gezer.
- Bankoya hasta geldiginde `E` ile konusma acilir.
- Konusmada TPS kamera aktif olur ve hasta sikayetini soyler.
- Dogru oda secilirse hasta odaya gider.
- Odadaki istasyonda `E` ile sureli islem baslar.
- Hasta ustundeki halka islem ilerlemesini gosterir.
- Islem bitince iyi/kotu sonuc cikar.
- Kotu veya supheli sonuc varsa hasta otomatik tedavi odasina gider.
- Tedavi tamamlaninca hasta taburcu olur ve klinik para kazanir.
- Upgrade bankosunda `1` calisan, `2` makine, `3` oda yatirimi alinir.

## Eklenen vaka ornekleri

- Dogum destegi
- Ultrason kontrolu
- Muayene
- Rontgen
- Asi
- Ilac danismanligi

## Yeni sistemler

- Hastalar hastane girisinden gelir ve banko onunde siraya girer.
- Hastalar farkli isim ve cinsiyetlerle uretilir.
- Muayene, rontgen, ultrason ve diger islemler farkli surelere sahiptir.
- Kazanilan para HUD'da gorunur.
- Calisan yukseltmesi hasta akis hizini artirir.
- Makine yukseltmesi islem surelerini kisaltir.
- Oda yukseltmesi ayni anda kabul edilebilecek hasta sayisini artirir.

## NavMesh

Hastalar `NavMeshAgent` destekler. Duvarlardan gecmemeleri icin Unity'de sahneyi olusturduktan sonra Navigation/NavMesh bake yap:

1. `Tools > Midwife Clinic > Create Demo Scene`
2. Play'e bir kez basip klinigi olustur.
3. Play'i kapat.
4. Navigation penceresinde zemini walkable, duvarlari obstacle/static olarak bake et.

NavMesh bake yoksa hastalar eski duz hareket sistemiyle calisir; oyun bozulmaz ama duvarlardan gecme riski kalir.

## iOS hazirligi

Unity'de `Tools > Midwife Clinic > Prepare iOS Build Settings` temel iOS hedefini acar.
App Store'a cikmadan once bundle identifier, signing team, ikonlar ve gizlilik metinleri mutlaka duzenlenmeli.
