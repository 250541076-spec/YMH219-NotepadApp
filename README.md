# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda **kalıcı olarak** saklayan bir Windows Forms not defteri.
Notlar JSON dosyasına serileştirilerek kaydedilir; uygulama kapatılıp açılsa bile notlar korunur.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi 6: Dosya İşlemleri + Serileştirme

## Öğrenci

- **Ad Soyad:** Sabiha Nur Çay
- **Öğrenci No:** 250541076

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Arayüz (TextBox, RichTextBox, ListBox, ComboBox, Button, MenuStrip, StatusStrip) |
| `System.IO` | `File`, `Directory`, `StreamReader`, `StreamWriter` ile dosya okuma/yazma |
| `System.Text.Json` | `List<Not>` koleksiyonunu JSON'a serileştirme / JSON'dan geri yükleme |

**NuGet paketi:** Yok. Tüm kütüphaneler .NET ile birlikte gelir.

## Proje Yapısı

```
YMH219-NotepadApp/
├── YMH219-NotepadApp.sln
├── NotepadApp/
│   ├── Program.cs            # Giriş noktası
│   ├── MainForm.cs           # Arayüz ve olaylar
│   ├── Models/Not.cs         # Not sınıfı (Id, Başlık, İçerik, Kategori, tarihler)
│   └── Services/NotDeposu.cs # List<Not> yönetimi + JSON kaydet/yükle + .txt dışa aktarma
└── docs/screenshots/         # Ekran görüntüleri
```

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/250541076-spec/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını **Visual Studio 2022** ile açın
   (".NET masaüstü geliştirme" iş yükü kurulu olmalı).
3. `F5` ile çalıştırın.

Komut satırından (Windows):
```bash
dotnet run --project NotepadApp
```

## Özellikler

**Temel**
- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme, silme**
- Notlar `%AppData%\YMH219-NotepadApp\notlar.json` dosyasına **JSON** olarak kaydedilir; açılışta **otomatik yüklenir**
- Seçili notu **düz metin (.txt)** olarak dışa aktarma
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur
- Notlar `Not` sınıfı ve `List<Not>` koleksiyonu ile yönetilir

**Hata yönetimi**
- Dosya yoksa (ilk açılış) boş listeyle başlar
- JSON dosyası **bozuksa** silinmez, `notlar.json.bozuk_<tarih>` olarak yedeklenir ve kullanıcı uyarılır
- Kaydetme önce geçici dosyaya yazılır, sonra yer değiştirilir (yarım yazma dosyayı bozmaz)
- Erişim/okuma/yazma hataları `MessageBox` ile bildirilir
- Boş başlıkla kayıt engellenir; silmeden önce onay istenir
- Kaydedilmemiş değişiklik varken not değiştirilir veya uygulama kapatılırsa sorulur

**İsteğe bağlı geliştirmeler**
- Başlık / içerik / kategoriye göre **anlık arama**
- **Kategori** desteği (Genel, Okul, İş, Kişisel veya özel kategori)
- Her ekle/güncelle/sil işleminden sonra **otomatik kaydetme**
- RichTextBox ile **kalın / italik** biçimlendirme (Ctrl+B / Ctrl+I, yalnızca ekranda)

**Kısayollar:** Ctrl+N yeni, Ctrl+S kaydet, Ctrl+E dışa aktar, Ctrl+Del sil

## Ekran Görüntüleri

**Ana ekran:** notlar listesi ve düzenleme alanı

![Ana ekran](docs/screenshots/ana-ekran.png)

**.txt dışa aktarma:** Market notunun dışa aktarılmış hâli

![Dışa aktarma](docs/screenshots/disa-aktar.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Kalın/italik biçimlendirme JSON'a kaydedilmez; notlar düz metin olarak saklanır (ileride RTF olarak saklanabilir).
- Uygulama yalnızca Windows'ta çalışır (Windows Forms).
- Tek kullanıcı ve tek dosya varsayılmıştır.
