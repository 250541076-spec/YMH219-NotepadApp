namespace NotepadApp.Models;

/// <summary>
/// Tek bir notu temsil eden sınıf. JSON'a serileştirilen nesne budur.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public string Kategori { get; set; } = "Genel";
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    /// <summary>ListBox'ta görünecek metin.</summary>
    public override string ToString()
        => $"[{Kategori}] {Baslik}  ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";

    /// <summary>Notu düz metin (.txt) biçimine çevirir.</summary>
    public string DuzMetneCevir()
        => $"Başlık   : {Baslik}{Environment.NewLine}" +
           $"Kategori : {Kategori}{Environment.NewLine}" +
           $"Oluşturma: {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
           $"Düzenleme: {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
           new string('-', 40) + Environment.NewLine +
           Icerik;
}
