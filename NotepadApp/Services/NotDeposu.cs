using System.Text;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Notların listesini tutar ve JSON dosyasına kaydeder / dosyadan yükler.
/// Dosya işlemleri (System.IO) ve serileştirme (System.Text.Json) burada toplanır.
/// </summary>
public class NotDeposu
{
    private static readonly JsonSerializerOptions JsonAyar = new() { WriteIndented = true };

    public List<Not> Notlar { get; private set; } = new();
    public string DosyaYolu { get; }

    public NotDeposu(string? dosyaYolu = null)
    {
        // Varsayılan: %AppData%\YMH219-NotepadApp\notlar.json
        DosyaYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp", "notlar.json");
    }

    public void Ekle(Not not) => Notlar.Add(not);

    public void Sil(Not not) => Notlar.Remove(not);

    public void Guncelle(Not not, string baslik, string icerik, string kategori)
    {
        not.Baslik = baslik;
        not.Icerik = icerik;
        not.Kategori = kategori;
        not.DuzenlemeTarihi = DateTime.Now;
    }

    /// <summary>Başlık, içerik veya kategoride arama yapar (büyük/küçük harf duyarsız).</summary>
    public List<Not> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return Notlar.OrderByDescending(n => n.DuzenlemeTarihi).ToList();

        return Notlar
            .Where(n => n.Baslik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
                     || n.Icerik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
                     || n.Kategori.Contains(metin, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    /// <summary>Tüm notları JSON olarak dosyaya yazar.</summary>
    public void Kaydet()
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        string json = JsonSerializer.Serialize(Notlar, JsonAyar);

        // Önce geçici dosyaya yaz, sonra yer değiştir: yazma yarıda kalırsa eski dosya bozulmaz.
        string geciciDosya = DosyaYolu + ".tmp";
        using (var yazici = new StreamWriter(geciciDosya, false, Encoding.UTF8))
        {
            yazici.Write(json);
        }
        File.Move(geciciDosya, DosyaYolu, overwrite: true);
    }

    /// <summary>
    /// Notları dosyadan yükler.
    /// Dosya yoksa boş liste ile başlar. Dosya bozuksa yedekler ve hata fırlatır.
    /// </summary>
    /// <returns>Dosya bulunduysa true, ilk açılışsa false.</returns>
    public bool Yukle()
    {
        if (!File.Exists(DosyaYolu))
        {
            Notlar = new List<Not>();
            return false;
        }

        string json;
        using (var okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
        {
            json = okuyucu.ReadToEnd();
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            Notlar = new List<Not>();
            return true;
        }

        try
        {
            Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
            return true;
        }
        catch (JsonException ex)
        {
            // Bozuk dosyayı silmek yerine yedekle; kullanıcının verisi kaybolmasın.
            string yedek = DosyaYolu + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}";
            File.Copy(DosyaYolu, yedek, overwrite: true);
            Notlar = new List<Not>();
            throw new InvalidDataException(
                $"Not dosyası bozuk olduğu için okunamadı.\nYedeği: {yedek}", ex);
        }
    }

    /// <summary>Tek bir notu .txt dosyası olarak dışa aktarır.</summary>
    public static void TxtOlarakDisaAktar(Not not, string hedefYol)
    {
        File.WriteAllText(hedefYol, not.DuzMetneCevir(), Encoding.UTF8);
    }
}
