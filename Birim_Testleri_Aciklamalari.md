# Şifa Polikliniği - Birim Testleri (Unit Tests) Raporu

Bu doküman, projede bulunan tüm birim testlerinin neyi amaçladığını ve hangi senaryoları doğruladığını açıklamaktadır.

## 1. Randevu Servisi Testleri (`UnitTest1.cs` / `RandevuServiceTests`)
Bu testler randevu oluşturma ve günlük saat slotlarının (aralıklarının) hesaplanmasıyla ilgili iş kurallarını doğrular.

*   **`GunlukSlotlariUret_OgleAralariniHaricTutar`**:
    *   **Açıklama**: Sistemin bir doktora ait günlük randevu saatlerini üretirken öğle arası (12:00 - 13:00) saatlerini randevu alınabilir aralıklardan çıkardığını doğrular.
*   **`RandevuOlustur_AyniSlotaIkiKezKabulEtmez`**:
    *   **Açıklama**: Aynı doktora, aynı tarih ve saatte (aynı slot) birden fazla hastaya randevu verilmesini engeller. Bu kuralın ihlali durumunda servisin `InvalidOperationException` hatası fırlatmasını bekler.

## 2. Şifre Şifreleme Testleri (`SifreHasherTests.cs`)
Kullanıcı güvenliği için oluşturulan şifre hash'leme (PBKDF2) ve doğrulama algoritmasının doğru çalışıp çalışmadığını test eder.

*   **`Dogrula_DogruSifreIcinTrue_YanlisIcinFalseDoner`**:
    *   **Açıklama**: Sisteme önceden kaydedilmiş şifreli bir metnin, doğru açık şifre ile eşleşip eşleşmediğini (True), yanlış şifre denemesinde ise reddedilip edilmediğini (False) doğrular.
*   **`Hash_AyniSifreIcinFarkliHashUretir_CunkuSaltFarklidir`**:
    *   **Açıklama**: Aynı şifrenin sisteme farklı zamanlarda hash'lenmesi durumunda bile "Salt" eklendiği için birbirine benzemeyen kriptolanmış metinler ürettiğini doğrular.

## 3. Mock Sigorta Servisi Testleri (`MockSigortaServiceTests.cs`)
Hastaların sigorta durumlarını ve muayene indirimlerini test ortamı (mock) kurallarına göre değerlendiren servisin davranışlarını kontrol eder.

*   **`SorgulaAsync_EksikVeyaHataliTcIcin_SigortasizDoner`**:
    *   **Açıklama**: Sisteme girilen TC kimlik numarasının uzunluğu 11 haneden kısaysa veya formatı yanlışsa, sistemin hastayı "sigortasız" (indirim oranı %0) kabul ettiğini kontrol eder.
*   **`SorgulaAsync_CiftRakamlaBitenTcIcin_YuzdeKirkIndirimDoner`**:
    *   **Açıklama**: Sahte veri üreten (mock) servisin kuralına uygun olarak; TC kimlik numarası çift rakamla biten hastalara %40 indirim oranı verdiğini, tek rakamla bitenleri ise sigortasız (indirim yok) kabul ettiğini test eder.

## 4. Ödeme Stratejisi Testleri (`OdemeStrategyTests.cs`)
Farklı ödeme türlerinin (Nakit, Kredi Kartı) ve sigorta indirimlerinin matematiksel olarak doğru hesaplanmasını güvence altına alır.

*   **`Ode_IndirimYuzdesiSifirIse_NetTutarBrutTutaraEsittir`**:
    *   **Açıklama**: Herhangi bir indirim (sigorta) söz konusu değilse, hastanın ödeyeceği net tutarın muayene brüt tutarı ile birebir aynı olması gerektiğini test eder.
*   **`Ode_IndirimYuzdesiVarsa_NetTutarIndirimliOlarakHesaplanir`**:
    *   **Açıklama**: Belli bir indirim yüzdesi (örn: %40) uygulandığında, sistemin brüt tutar üzerinden indirimi doğru matematiksel kurallarla hesaplayıp net tutarı çıkardığını doğrular.

## 5. Ödeme Servisi Testleri (`OdemeServisiTests.cs`)
Vezne modülünde ödeme alırken yaşanabilecek veri bütünlüğü ve süreç hatalarını yakalayan ana test grubudur.

*   **`OdemeAlAsync_MuayeneBulunamazsa_HataFirlatir`**:
    *   **Açıklama**: Veritabanında (veya bellekte) olmayan, geçersiz bir muayene ID'si için ödeme alınmaya çalışıldığında sürecin durdurulup hata fırlatıldığını doğrular.
*   **`OdemeAlAsync_OdemeZatenYapilmissa_HataFirlatir`**:
    *   **Açıklama**: Geçmişte ödemesi zaten alınmış ve kapatılmış bir muayene kaydı için tekrar (mükerrer) ödeme alınmaya çalışılırsa servisin buna izin vermediğini test eder.

---

## Tüm Testlerin Çalıştırılma Çıktısı (Terminal Sonucu)

```text
  Geri yüklenecek projeler belirleniyor...
  Geri yükleme için tüm projeler güncel.
  SifaPoliklinigi.Web -> G:\Sifa_Poliklinigi_Bilgi_Sistemi\SifaPoliklinigi.Web\bin\Debug\net9.0\SifaPoliklinigi.Web.dll
  SifaPoliklinigi.Tests -> G:\Sifa_Poliklinigi_Bilgi_Sistemi\SifaPoliklinigi.Tests\bin\Debug\net9.0\SifaPoliklinigi.Tests.dll
G:\Sifa_Poliklinigi_Bilgi_Sistemi\SifaPoliklinigi.Tests\bin\Debug\net9.0\SifaPoliklinigi.Tests.dll (.NETCoreApp,Version=v9.0) için test çalıştırması
VSTest sürümü 18.0.1 (x64)

Test yürütmesi başlatılıyor, lütfen bekleyin...
Toplam 1 test dosyası belirtilen desenle eşleşti.

Başarılı!  - Başarısız:     0, Başarılı:    10, Atlanan:     0, Toplam:    10, Süre: 872 ms - SifaPoliklinigi.Tests.dll (net9.0)
```
