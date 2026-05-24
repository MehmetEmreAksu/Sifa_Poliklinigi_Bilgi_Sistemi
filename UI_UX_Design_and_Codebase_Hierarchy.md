# Şifa Polikliniği Bilgi Sistemi - UI/UX Tasarımı ve Kod Tabanı Hiyerarşisi

## 1. UI/UX Tasarım Analizi ve Ekran Açıklamaları

Gönderdiğiniz görseller doğrultusunda, uygulamanın bir sağlık bilgi sistemi için oldukça uygun; modern, temiz ve işlevsel bir tasarım dili benimsediği görülmektedir.

### Ekran Açıklamaları
1.  **Giriş Yap Ekranı**: Kullanıcı adı ve şifre ile sisteme giriş yapılmasını sağlayan, karmaşadan uzak, merkeze yerleştirilmiş bir form. Alt kısmında test hesaplarına dair bilgilendirici metinler bulunması geliştirme/test aşamaları için oldukça faydalı.
2.  **Ana Sayfa (Dashboard)**: Kullanıcı rolleri baz alınarak hazırlanmış, karta dayalı bir yönlendirme paneli. Sekreter, Doktor, Vezne ve Yönetim işlemleri için farklı renklerle çerçevelendirilmiş modüller içeriyor. Bu sayede kullanıcılar sadece yetkili oldukları alanlara hızlıca erişebiliyor.
3.  **Randevu Slot Arama**: İlgili klinik ve tarih seçildiğinde, doktorların o güne ait uygun randevu saatlerini listeleyen, ızgara (grid) yapısında temiz bir ekran. Boş saatlerin yeşil çerçeveli kutucuklar halinde sunulması, tıklanabilir olduklarını net bir şekilde gösteriyor.
4.  **Muayene Ekranı (Muayene Bilgileri Sekmesi)**: Hastanın detaylı demografik bilgilerini, doktorun tanısını, uygulanan tedaviyi, notlarını ve muayene ücretini girebildiği form. Sağ üstte "Devam Ediyor" (sarı renkli) durum rozeti kullanılarak kullanıcı bilgilendiriliyor.
5.  **Muayene Ekranı (Reçeteler Sekmesi)**: Hastaya ilaç yazmak için kullanılan, "+ İlaç Satırı Ekle" butonu ile dinamik olarak satır eklenebilen işlevsel bir form ekranı.
6.  **Muayene Ekranı (Raporlar Sekmesi)**: Hastaya istirahat veya tıbbi durum raporu yazılmasına olanak tanıyan bölüm. Rapor başlığı, gün sayısı ve detaylı rapor içeriği girişleri için geniş metin alanları barındırıyor. Tüm muayene ekranlarının "sekmeli" (tab) bir yapıda sunulması, sayfayı çok fazla uzatmadan karmaşık tıbbi verilerin düzenli tutulmasını sağlamış.

### Görsel Stil ve Kullanıcı Deneyimi (UX)
*   **Minimalizm ve Netlik**: Arayüz gereksiz detaylardan arındırılmış, tamamen yapılacak işleme odaklanılmış. Mantıksal bölümleri ayırmak için bolca boşluk (whitespace) kullanılmış.
*   **Renk Paleti**: 
    *   **Birincil/Aksiyon (Mavi)**: "Giriş", "Ara", "Kaydet" gibi kullanıcının bir sonraki adımda ne yapması gerektiğini belirten butonlar için kullanılmış.
    *   **Başarı/Tamamlama (Yeşil)**: İşlemi bitirme ("Muayeneyi Tamamla") ve uygun slotlar gibi olumlu durumları temsil ediyor.
    *   **Uyarı/Durum (Sarı)**: İşlemin devam ettiğini belirten rozetlerde ("Devam Ediyor") veya Vezne işlemlerini ayırt etmekte kullanılmış.
*   **Tipografi**: Sağlık verileri gibi yoğun bilgilerin rahat okunabilmesi için temiz, tırnaksız (sans-serif) fontlar tercih edilmiş.

---

## 2. Kod Tabanı Hiyerarşisi (ASP.NET Core MVC Mimari Tahmini)

Görsellerdeki arayüze ve standart bir ASP.NET Core MVC proje yapısına (README dosyasında da belirtilen .NET 9 + MVC yapısına) göre, kod tabanının şu şekilde organize edildiği öngörülebilir:

### Controller Katmanı (`Controllers/`)
Gelen HTTP isteklerini karşılayan ve iş akışını yöneten sınıflar:
*   `AccountController.cs`: Giriş (Login) ekranı, kimlik doğrulama (Authentication) ve rol atama işlemlerini yönetir. (Görsel 1)
*   `HomeController.cs`: Kullanıcının rolüne göre Ana Sayfa (Dashboard) kartlarının gösterilmesinden sorumludur. (Görsel 2)
*   `RandevuController.cs`: Randevu arama, boş slotları getirme ve randevu oluşturma işlemlerini yönetir. (Görsel 3)
*   `MuayeneController.cs`: Sekmeli yapısıyla muayene işlemlerini barındırır. Tanı/tedavi kaydetme, reçete listesine ilaç ekleme ve rapor oluşturma uç noktalarını (endpoint) içerir. (Görseller 4, 5 ve 6)

### View Katmanı (`Views/`)
Kullanıcıya gösterilen ekranları temsil eden HTML ve Razor (`.cshtml`) dosyaları:
*   `Account/Login.cshtml`: Giriş formu.
*   `Home/Index.cshtml`: Rol bazlı gösterim yapan ana yönetim paneli.
*   `Randevu/Ara.cshtml` (veya benzeri): Tarih/Klinik seçici ve saat ızgarasını (grid) içeren randevu sayfası.
*   `Muayene/Detay.cshtml` (veya benzeri): Muayene bilgilerinin tümünü tutan ana sayfa. İçerisindeki sekmeler büyük ihtimalle "Partial View" olarak ayrılmıştır:
    *   `_MuayeneBilgileriPartial.cshtml`
    *   `_RecetelerPartial.cshtml`
    *   `_RaporlarPartial.cshtml`

### Model / ViewModel Katmanı (`Models/`)
View ve Controller arasında taşınan veri yapıları:
*   `LoginViewModel`: `KullaniciAdi`, `Sifre`.
*   `RandevuAramaViewModel`: `KlinikId`, `Tarih`, `UygunSlotlar`.
*   `MuayeneViewModel`: Hasta bilgileri, `Tani`, `Tedavi`, `Ucret`.
*   `ReceteViewModel`: İlaç listesi (`IlacAdi`, `Doz`, `KullanimTalimati`).
*   `RaporViewModel`: `Baslik`, `IstirahatGunSayisi`, `Icerik`.

### Frontend Statik Dosyaları (`wwwroot/`)
*   **CSS**: Buton, form ve kart yapıları incelendiğinde Bootstrap 5 kullanıldığı barizdir. Ek olarak duruma özel renkli kart kenarlıkları ve "Devam Ediyor" gibi rozetler için `site.css` içerisine özel stiller yazılmıştır.
*   **JavaScript / jQuery**: Muayene ekranındaki sekmeler arası geçişler, "+ İlaç Satırı Ekle" gibi dinamik form işlemleri ve muhtemelen sayfa yenilenmeden randevu slotlarının getirilmesi (AJAX) için JavaScript/jQuery kullanılmıştır.
