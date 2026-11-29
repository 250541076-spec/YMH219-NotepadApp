using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp;

/// <summary>
/// Ana pencere. Arayüz kodla oluşturulur (ArayuzuOlustur), olaylar aşağıda tanımlanır.
/// </summary>
public class MainForm : Form
{
    private readonly NotDeposu _depo = new();
    private Not? _seciliNot;              // null => yeni not yazılıyor
    private bool _degisiklikVar;          // kaydedilmemiş düzenleme var mı
    private bool _listeGuncelleniyor;     // ListBox doldurulurken olayları yok saymak için
    private bool _alanlarDolduruluyor;    // alanlar kodla doldurulurken değişiklik sayma

    // --- Kontroller ---
    private readonly TextBox txtAra = new() { Dock = DockStyle.Top, PlaceholderText = "Ara (başlık / içerik / kategori)..." };
    private readonly ListBox lstNotlar = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TextBox txtBaslik = new() { Dock = DockStyle.Fill, MaxLength = 100 };
    private readonly ComboBox cmbKategori = new() { Dock = DockStyle.Fill };
    private readonly RichTextBox rtbIcerik = new() { Dock = DockStyle.Fill, AcceptsTab = true, Font = new Font("Segoe UI", 11) };
    private readonly Label lblTarih = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.DimGray };
    private readonly Button btnYeni = new() { Text = "Yeni", AutoSize = true };
    private readonly Button btnKaydet = new() { Text = "Kaydet", AutoSize = true };
    private readonly Button btnSil = new() { Text = "Sil", AutoSize = true };
    private readonly Button btnDisaAktar = new() { Text = ".txt Dışa Aktar", AutoSize = true };
    private readonly ToolStripStatusLabel lblDurum = new() { Text = "Hazır" };

    public MainForm()
    {
        Text = "YMH219 Not Defteri";
        MinimumSize = new Size(800, 500);
        Size = new Size(1000, 620);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        ArayuzuOlustur();
        OlaylariBagla();
    }

    // ------------------------------------------------------------------
    // Arayüz
    // ------------------------------------------------------------------
    private void ArayuzuOlustur()
    {
        // Menü
        var menu = new MenuStrip();
        var mDosya = new ToolStripMenuItem("&Dosya");
        mDosya.DropDownItems.Add(MenuOgesi("Yeni Not", Keys.Control | Keys.N, () => YeniNot()));
        mDosya.DropDownItems.Add(MenuOgesi("Kaydet", Keys.Control | Keys.S, () => NotuKaydet()));
        mDosya.DropDownItems.Add(MenuOgesi(".txt Olarak Dışa Aktar", Keys.Control | Keys.E, () => DisaAktar()));
        mDosya.DropDownItems.Add(new ToolStripSeparator());
        mDosya.DropDownItems.Add("Çıkış", null, (_, _) => Close());
        var mDuzen = new ToolStripMenuItem("Dü&zen");
        mDuzen.DropDownItems.Add(MenuOgesi("Notu Sil", Keys.Delete | Keys.Control, () => NotuSil()));
        mDuzen.DropDownItems.Add(MenuOgesi("Kalın (B)", Keys.Control | Keys.B, () => StilDegistir(FontStyle.Bold)));
        mDuzen.DropDownItems.Add(MenuOgesi("İtalik (I)", Keys.Control | Keys.I, () => StilDegistir(FontStyle.Italic)));
        var mYardim = new ToolStripMenuItem("&Yardım");
        mYardim.DropDownItems.Add("Hakkında", null, (_, _) => MessageBox.Show(
            $"YMH219 Not Defteri\nNotlar şu dosyada saklanır:\n{_depo.DosyaYolu}",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information));
        menu.Items.AddRange(new ToolStripItem[] { mDosya, mDuzen, mYardim });

        // Durum çubuğu
        var durum = new StatusStrip();
        durum.Items.Add(lblDurum);

        // Sol: arama + liste
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Size = new Size(1000, 540),   // SplitterDistance'tan önce boyut verilmeli, yoksa hata fırlatabilir
            SplitterDistance = 320, FixedPanel = FixedPanel.Panel1 };
        split.Panel1.Padding = new Padding(8);
        split.Panel1.Controls.Add(lstNotlar);
        split.Panel1.Controls.Add(txtAra);

        // Sağ: düzenleme alanı
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(8) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        tablo.Controls.Add(new Label { Text = "Başlık:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        tablo.Controls.Add(txtBaslik, 1, 0);
        tablo.Controls.Add(new Label { Text = "Kategori:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        tablo.Controls.Add(cmbKategori, 1, 1);
        tablo.Controls.Add(rtbIcerik, 0, 2);
        tablo.SetColumnSpan(rtbIcerik, 2);
        tablo.Controls.Add(lblTarih, 0, 3);
        tablo.SetColumnSpan(lblTarih, 2);

        var butonlar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        butonlar.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnSil, btnDisaAktar });
        tablo.Controls.Add(butonlar, 0, 4);
        tablo.SetColumnSpan(butonlar, 2);

        split.Panel2.Controls.Add(tablo);

        // Sıra önemli: Fill olan en son eklenenin altına yerleşir
        Controls.Add(split);
        Controls.Add(menu);
        Controls.Add(durum);
        MainMenuStrip = menu;
        AcceptButton = null;
    }

    private void OlaylariBagla()
    {
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
        txtAra.TextChanged += (_, _) => ListeyiYenile();
        btnYeni.Click += (_, _) => YeniNot();
        btnKaydet.Click += (_, _) => NotuKaydet();
        btnSil.Click += (_, _) => NotuSil();
        btnDisaAktar.Click += (_, _) => DisaAktar();

        // Herhangi bir alan değişince "kaydedilmemiş değişiklik" işaretle
        txtBaslik.TextChanged += (_, _) => DegisiklikIsaretle();
        rtbIcerik.TextChanged += (_, _) => DegisiklikIsaretle();
        cmbKategori.TextChanged += (_, _) => DegisiklikIsaretle();
    }

    // ------------------------------------------------------------------
    // Olaylar
    // ------------------------------------------------------------------
    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            bool bulundu = _depo.Yukle();
            Durum(bulundu ? $"{_depo.Notlar.Count} not yüklendi." : "Henüz kayıtlı not yok. İlk notunu ekle!");
        }
        catch (InvalidDataException ex)
        {
            MessageBox.Show(ex.Message + "\n\nUygulama boş bir not listesiyle açılacak.",
                "Dosya Bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Durum("Bozuk dosya yedeklendi, boş liste ile başlandı.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Notlar okunamadı:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        KategorileriYenile();
        ListeyiYenile();
        YeniNot();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_degisiklikVar) return;

        var cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
            "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (cevap == DialogResult.Cancel)
            e.Cancel = true;
        else if (cevap == DialogResult.Yes && !NotuKaydet())
            e.Cancel = true; // kaydetme başarısızsa kapanma
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_listeGuncelleniyor) return;
        if (lstNotlar.SelectedItem is not Not secilen || secilen == _seciliNot) return;

        if (!DegisikliklerIcinSor())
        {
            // Kullanıcı vazgeçti: eski seçime dön
            SeciliyiListedeGoster();
            return;
        }
        NotuGoster(secilen);
        SeciliyiListedeGoster(); // kaydetme listeyi yenilediyse seçimi tekrar doğru nota getir
    }

    // ------------------------------------------------------------------
    // İşlemler
    // ------------------------------------------------------------------
    private void YeniNot()
    {
        if (!DegisikliklerIcinSor()) return;

        _seciliNot = null;
        AlanlariDoldur(string.Empty, string.Empty, "Genel");
        lblTarih.Text = "Yeni not";
        _listeGuncelleniyor = true;
        lstNotlar.ClearSelected();
        _listeGuncelleniyor = false;
        txtBaslik.Focus();
    }

    /// <summary>Yeni notu ekler ya da seçili notu günceller, sonra dosyaya yazar.</summary>
    private bool NotuKaydet()
    {
        string baslik = txtBaslik.Text.Trim();
        string kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text.Trim();

        if (baslik.Length == 0)
        {
            MessageBox.Show("Başlık boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return false;
        }

        bool yeni = _seciliNot is null;
        if (yeni)
        {
            _seciliNot = new Not { Baslik = baslik, Icerik = rtbIcerik.Text, Kategori = kategori };
            _depo.Ekle(_seciliNot);
        }
        else
        {
            _depo.Guncelle(_seciliNot!, baslik, rtbIcerik.Text, kategori);
        }

        if (!DosyayaYaz()) return false;

        _degisiklikVar = false;
        KategorileriYenile();
        ListeyiYenile();
        TarihEtiketiniGuncelle();
        Durum(yeni ? "Not eklendi ve kaydedildi." : "Not güncellendi ve kaydedildi.");
        return true;
    }

    private void NotuSil()
    {
        if (_seciliNot is null)
        {
            MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cevap = MessageBox.Show($"\"{_seciliNot.Baslik}\" silinsin mi?", "Silme Onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes) return;

        _depo.Sil(_seciliNot);
        DosyayaYaz();
        _degisiklikVar = false;
        KategorileriYenile();
        ListeyiYenile();
        YeniNot();
        Durum("Not silindi.");
    }

    private void DisaAktar()
    {
        if (_seciliNot is null || _degisiklikVar)
        {
            MessageBox.Show("Dışa aktarmadan önce notu kaydedin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = GecerliDosyaAdi(_seciliNot.Baslik) + ".txt",
            Title = "Notu .txt olarak kaydet"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            NotDeposu.TxtOlarakDisaAktar(_seciliNot, dlg.FileName);
            Durum("Dışa aktarıldı: " + dlg.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void StilDegistir(FontStyle stil)
    {
        var mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        rtbIcerik.SelectionFont = new Font(mevcut, mevcut.Style ^ stil);
    }

    // ------------------------------------------------------------------
    // Yardımcı metotlar
    // ------------------------------------------------------------------
    private bool DosyayaYaz()
    {
        try
        {
            _depo.Kaydet();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Notlar kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    /// <summary>Kaydedilmemiş değişiklik varsa sorar. Devam edilebilirse true döner.</summary>
    private bool DegisikliklerIcinSor()
    {
        if (!_degisiklikVar) return true;

        var cevap = MessageBox.Show("Mevcut nottaki değişiklikler kaydedilsin mi?", "Kaydedilmemiş Değişiklik",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (cevap == DialogResult.Cancel) return false;
        if (cevap == DialogResult.Yes) return NotuKaydet();

        _degisiklikVar = false; // "Hayır": değişiklikleri at
        return true;
    }

    private void NotuGoster(Not not)
    {
        _seciliNot = not;
        AlanlariDoldur(not.Baslik, not.Icerik, not.Kategori);
        TarihEtiketiniGuncelle();
    }

    private void AlanlariDoldur(string baslik, string icerik, string kategori)
    {
        _alanlarDolduruluyor = true; // programatik doldurma değişiklik sayılmaz
        txtBaslik.Text = baslik;
        rtbIcerik.Text = icerik;
        cmbKategori.Text = kategori;
        _alanlarDolduruluyor = false;
        _degisiklikVar = false;
    }

    private void ListeyiYenile()
    {
        _listeGuncelleniyor = true;
        lstNotlar.BeginUpdate();
        lstNotlar.Items.Clear();
        foreach (var not in _depo.Ara(txtAra.Text))
            lstNotlar.Items.Add(not);
        lstNotlar.EndUpdate();
        SeciliyiListedeGoster();
        _listeGuncelleniyor = false;
    }

    private void SeciliyiListedeGoster()
    {
        bool onceki = _listeGuncelleniyor;
        _listeGuncelleniyor = true;
        lstNotlar.SelectedItem = _seciliNot; // listede yoksa seçim kalkar
        _listeGuncelleniyor = onceki;
    }

    private void KategorileriYenile()
    {
        string mevcut = cmbKategori.Text;
        var kategoriler = _depo.Notlar.Select(n => n.Kategori)
            .Append("Genel").Append("Okul").Append("İş").Append("Kişisel")
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(k => k)
            .ToArray();
        _alanlarDolduruluyor = true;
        cmbKategori.Items.Clear();
        cmbKategori.Items.AddRange(kategoriler);
        cmbKategori.Text = mevcut;
        _alanlarDolduruluyor = false;
    }

    private void TarihEtiketiniGuncelle()
    {
        if (_seciliNot is null) return;
        lblTarih.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}    " +
                        $"Son düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }

    private void DegisiklikIsaretle()
    {
        if (_alanlarDolduruluyor) return;
        _degisiklikVar = true;
        Durum("Kaydedilmemiş değişiklik var (Ctrl+S ile kaydet).");
    }

    private static ToolStripMenuItem MenuOgesi(string metin, Keys kisayol, Action islem)
    {
        var oge = new ToolStripMenuItem(metin) { ShortcutKeys = kisayol };
        oge.Click += (_, _) => islem();
        return oge;
    }

    private void Durum(string mesaj) => lblDurum.Text = mesaj;

    private static string GecerliDosyaAdi(string ad)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            ad = ad.Replace(c, '_');
        return string.IsNullOrWhiteSpace(ad) ? "not" : ad;
    }
}
