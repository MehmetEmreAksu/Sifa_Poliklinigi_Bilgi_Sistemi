# 5. Bakım

Bu bölümde Şifa Polikliniği Bilgi Sistemi projesinin yaşam döngüsü boyunca karşılaşılabilecek veya geçmişte giderilmiş olası hata türleri ve bu hataların bakım süreçlerine etkileri incelenmiştir.

## 5.1 Kodlama Hataları
Kodlama hataları, geliştirme aşamasında yazılım dilinin veya kullanılan framework'ün (örneğin .NET Core, Entity Framework) yanlış kullanımı sonucunda ortaya çıkan teknik ve mantıksal (syntax/logic) aksaklıklardır.

*   **Null Referans Hataları (NullReferenceException):** Muayene veya randevu işlemleri sırasında hastanın bilgisi henüz veritabanından tam çekilmemişse veya "null" dönüyorsa uygulamanın çökmesi.
*   **Veritabanı Bağlantı ve Sorgu Hataları:** LINQ sorgularının eksik yazılması nedeniyle (örneğin `.Include()` fonksiyonunun unutulması) randevuya ait doktor bilgilerinin ekranda gösterilememesi.
*   **Yetkilendirme Zafiyetleri:** Controller seviyesinde yetki (`[Authorize(Roles="...")]`) etiketlerinin unutulması sonucu, veznedarın doktorların rapor yazma ekranlarına erişebilmesi.
*   **Matematiksel/Hesaplama Hataları:** Vezne modülünde sigorta indirim yüzdelerinin hesaplanması sırasında ondalık (decimal) veri tiplerinin yanlış yuvarlanması sonucu ödemenin kuruş bazında eksik alınması.

*Bakım Yaklaşımı:* Bu hatalar genellikle birim testleri (unit tests) ve loglama (hata ayıklama) yöntemleriyle kolayca tespit edilip yama (patch) aracılığıyla düzeltilebilir.

## 5.2 Tasarım Hataları
Tasarım hataları, sistemin mimari yapısı, veritabanı şeması veya kullanıcı arayüzü kurgulanırken yapılan yapısal yanlışlıklardır. Yazılım hata fırlatmadan çalışabilir ancak sistemin yanlış bir mantıkla veya çok hantal çalışmasına neden olurlar.

*   **Performans ve Sistem Darboğazları:** Randevu uygunluk durumu (slotlar) aranırken veritabanının yanlış bir mimariyle gereksiz yere her seferinde baştan taranması.
*   **Veritabanı Tasarım Yanlışları:** Hastanın birden fazla iletişim numarasının olabileceği düşünülmeden veritabanında "Hasta" tablosunda sadece tek bir "Telefon" sütunu açılması ve bu durumun sonradan sisteme numara eklenmesini imkânsız kılması.
*   **Kullanıcı Arayüzü (UI/UX) Tutarsızlıkları:** Kullanıcının (örneğin doktorun) muayeneyi tamamlayıp kaydetmesi için gereken butonun her sayfada farklı bir konumda olması veya sistemin işlem başarılı olduğunda ekranda yeşil bir onay mesajı göstermemesi.
*   **Sıkı Bağımlılık (Tight Coupling) Sorunları:** Ödeme kodlarının doğrudan sigorta sistemiyle iç içe (spagetti kod) yazılması; ileride sigorta servisi değiştiğinde ödeme sisteminin de tamamen çökmesine yol açması.

*Bakım Yaklaşımı:* Yazılımı yeniden yapılandırma (Refactoring) ve tasarım kalıplarının (Strategy, DI) kullanılmasıyla modüller arası bağımlılıklar azaltılarak tasarım iyileştirilir.

## 5.3 Gereksinim ve Analiz Hataları
Gereksinim ve analiz hataları, yazılımın müşteri veya kurum beklentileriyle örtüşmemesi durumudur. Kod veya mimari kusursuz olsa bile program istenen işi yapmıyorsa veya eksik yapıyorsa bu bir analiz hatasıdır.

*   **Eksik İş Süreci Analizi:** Sistem sadece nakit ve kredi kartı ödemesini destekleyecek şekilde yazılmıştır ancak gerçek bir poliklinikte "Açık Hesap / Sonradan Ödeme" gibi gereksinimlerin başlangıçta mühendisler tarafından tespit edilememesi.
*   **Yanlış Varsayımlarda Bulunmak:** Bir doktorun aynı gün içerisinde sadece bir klinikte çalışabileceğinin varsayılması. Gerçekte doktor sabah "Göz", öğleden sonra "Acil" servisinde görev alabiliyorsa, yazılımın bu saat bazlı esnekliği sağlayamaması.
*   **Yasal Mevzuat ve KVKK Uyumu:** Hastaların özel sağlık verilerinin gizlenmeden veya maskelenmeden, sekreter gibi yetkisiz kullanıcıların ekranlarında çok detaylı bir şekilde gösterilmesi. 

*Bakım Yaklaşımı:* Bu tür sorunların düzeltilmesi en maliyetli bakım sürecidir. Müşteri (hastane yönetimi) ile yeniden toplantılar yapılır, iş kuralları (Business Rules) güncellenir ve uygulamanın ilgili kısımları baştan (Redesign) tasarlanır.
