using MiniKursTakipUygulamasi.BLL;
using MiniKursTakipUygulamasi.Configuration;
using MiniKursTakipUygulamasi.DAL;
using MiniKursTakipUygulamasi.Forms;
using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi
{
    public class MainForm : Form
    {
        private readonly KursTakipService _store = new(new SqlServerKursTakipRepository(AppSettings.DefaultConnectionString));
        private readonly TabControl tabs = new();
        private readonly StatusStrip statusStrip = new();
        private readonly ToolStripStatusLabel statusLabel = new();

        private DataGridView dgvOgrenciler = new();
        private TextBox txtOgrenciAra = new();
        private ComboBox cmbOgrenciKursFiltre = new();
        private ComboBox cmbBasariFiltre = new();
        private ComboBox cmbDevamFiltre = new();

        private DataGridView dgvKurslar = new();
        private TextBox txtKursAra = new();

        private ComboBox cmbTakvimKurs = new();
        private MonthCalendar calDersTakvimi = new();
        private DataGridView dgvSeciliGunDersleri = new();
        private DataGridView dgvDersPaneli = new();
        private DataGridView? aktifDersGrid;
        private Label lblSeciliGunOzeti = new();

        private ComboBox cmbDevamKurs = new();
        private DateTimePicker dtpDersTarihi = new();
        private TextBox txtDersKonu = new();
        private DataGridView dgvDevam = new();

        private ComboBox cmbBasariKurs = new();
        private DataGridView dgvBasari = new();

        private ComboBox cmbRaporTuru = new();
        private DataGridView dgvRapor = new();

        public MainForm()
        {
            Text = "Mini Kurs Takip Uygulaması";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            try
            {
                _store.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SQL Server bağlantısı kurulamadı veya veritabanı oluşturulamadı.\n\n" +
                    "ConnectionString ayarını appsettings.json dosyasından kontrol edin.\n\n" +
                    ex.Message,
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }

            tabs.Dock = DockStyle.Fill;
            statusStrip.Items.Add(statusLabel);
            statusStrip.Dock = DockStyle.Bottom;

            Controls.Add(tabs);
            Controls.Add(statusStrip);

            BuildOgrenciTab();
            BuildKursTab();
            BuildDersTakvimiTab();
            BuildDevamTab();
            BuildBasariTab();
            BuildRaporTab();

            RefreshAll();
            SetStatus("Hazır");
        }

        private void BuildOgrenciTab()
        {
            var tab = new TabPage("Öğrenciler");
            var root = CreateRootLayout();
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6), WrapContents = false };

            txtOgrenciAra = new TextBox { Width = 220, PlaceholderText = "Ad, soyad, telefon, e-posta ara..." };
            cmbOgrenciKursFiltre = new ComboBox { Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBasariFiltre = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDevamFiltre = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            cmbBasariFiltre.Items.AddRange(new object[] { "Başarı: Tümü", "Başarılı", "Başarısız", "Devam Ediyor" });
            cmbBasariFiltre.SelectedIndex = 0;
            cmbDevamFiltre.Items.AddRange(new object[] { "Devam: Tümü", "%80 ve üstü", "%50 - %79", "%50 altı" });
            cmbDevamFiltre.SelectedIndex = 0;

            var btnYeni = new Button { Text = "Yeni Öğrenci", Width = 120, Height = 32 };
            var btnDuzenle = new Button { Text = "Düzenle", Width = 95, Height = 32 };
            var btnSil = new Button { Text = "Sil", Width = 80, Height = 32 };
            var btnYenile = new Button { Text = "Yenile", Width = 80, Height = 32 };

            txtOgrenciAra.TextChanged += (_, _) => RefreshOgrenciler();
            cmbOgrenciKursFiltre.SelectedIndexChanged += (_, _) => RefreshOgrenciler();
            cmbBasariFiltre.SelectedIndexChanged += (_, _) => RefreshOgrenciler();
            cmbDevamFiltre.SelectedIndexChanged += (_, _) => RefreshOgrenciler();
            btnYeni.Click += (_, _) => AddOgrenci();
            btnDuzenle.Click += (_, _) => EditSelectedOgrenci();
            btnSil.Click += (_, _) => DeleteSelectedOgrenci();
            btnYenile.Click += (_, _) => RefreshAll();

            toolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Arama", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                txtOgrenciAra,
                cmbOgrenciKursFiltre,
                cmbBasariFiltre,
                cmbDevamFiltre,
                btnYeni,
                btnDuzenle,
                btnSil,
                btnYenile
            });

            dgvOgrenciler = CreateGrid();
            dgvOgrenciler.CellDoubleClick += (_, _) => EditSelectedOgrenci();

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(dgvOgrenciler, 0, 1);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private void BuildKursTab()
        {
            var tab = new TabPage("Kurslar / Etkinlikler");
            var root = CreateRootLayout();
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6), WrapContents = false };

            txtKursAra = new TextBox { Width = 260, PlaceholderText = "Kurs, eğitmen, grup ara..." };
            var btnYeni = new Button { Text = "Yeni Kurs", Width = 105, Height = 32 };
            var btnDuzenle = new Button { Text = "Düzenle", Width = 95, Height = 32 };
            var btnSil = new Button { Text = "Sil", Width = 80, Height = 32 };
            var btnYenile = new Button { Text = "Yenile", Width = 80, Height = 32 };

            txtKursAra.TextChanged += (_, _) => RefreshKurslar();
            btnYeni.Click += (_, _) => AddKurs();
            btnDuzenle.Click += (_, _) => EditSelectedKurs();
            btnSil.Click += (_, _) => DeleteSelectedKurs();
            btnYenile.Click += (_, _) => RefreshAll();

            toolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Arama", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                txtKursAra,
                btnYeni,
                btnDuzenle,
                btnSil,
                btnYenile
            });

            dgvKurslar = CreateGrid();
            dgvKurslar.CellDoubleClick += (_, _) => EditSelectedKurs();

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(dgvKurslar, 0, 1);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private void BuildDersTakvimiTab()
        {
            var tab = new TabPage("Ders Takvimi / Ders Paneli");
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(6)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(6)
            };
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            cmbTakvimKurs = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTakvimKurs.SelectedIndexChanged += (_, _) =>
            {
                RefreshDersTakvimi();
                RefreshDersPaneli();
            };

            calDersTakvimi = new MonthCalendar
            {
                Dock = DockStyle.Fill,
                MaxSelectionCount = 1,
                ShowTodayCircle = true
            };
            calDersTakvimi.DateSelected += (_, _) => RefreshDersTakvimi();

            lblSeciliGunOzeti = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font, FontStyle.Bold)
            };

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
            var btnYeniDers = new Button { Text = "Yeni Ders", Width = 95, Height = 32 };
            var btnDersDuzenle = new Button { Text = "Düzenle", Width = 85, Height = 32 };
            var btnDersSil = new Button { Text = "Sil", Width = 70, Height = 32 };
            var btnYoklamaAc = new Button { Text = "Yoklama Aç", Width = 110, Height = 32 };
            btnYeniDers.Click += (_, _) => AddDers();
            btnDersDuzenle.Click += (_, _) => EditSelectedDers();
            btnDersSil.Click += (_, _) => DeleteSelectedDers();
            btnYoklamaAc.Click += (_, _) => OpenSelectedDersAttendance();
            buttonPanel.Controls.AddRange(new Control[] { btnYeniDers, btnDersDuzenle, btnDersSil, btnYoklamaAc });

            leftPanel.Controls.Add(cmbTakvimKurs, 0, 0);
            leftPanel.Controls.Add(calDersTakvimi, 0, 1);
            leftPanel.Controls.Add(lblSeciliGunOzeti, 0, 2);
            leftPanel.Controls.Add(buttonPanel, 0, 3);

            var rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(6)
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));

            var lblGun = new Label
            {
                Text = "Seçili gündeki dersler",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font, FontStyle.Bold)
            };
            dgvSeciliGunDersleri = CreateGrid();
            dgvSeciliGunDersleri.Enter += (_, _) => aktifDersGrid = dgvSeciliGunDersleri;
            dgvSeciliGunDersleri.CellClick += (_, _) => aktifDersGrid = dgvSeciliGunDersleri;
            dgvSeciliGunDersleri.CellDoubleClick += (_, _) => { aktifDersGrid = dgvSeciliGunDersleri; EditSelectedDers(); };

            var lblPanel = new Label
            {
                Text = "Ders paneli / kursun tüm dersleri",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font, FontStyle.Bold)
            };
            dgvDersPaneli = CreateGrid();
            dgvDersPaneli.Enter += (_, _) => aktifDersGrid = dgvDersPaneli;
            dgvDersPaneli.CellClick += (_, _) => aktifDersGrid = dgvDersPaneli;
            dgvDersPaneli.CellDoubleClick += (_, _) => { aktifDersGrid = dgvDersPaneli; EditSelectedDers(); };

            rightPanel.Controls.Add(lblGun, 0, 0);
            rightPanel.Controls.Add(dgvSeciliGunDersleri, 0, 1);
            rightPanel.Controls.Add(lblPanel, 0, 2);
            rightPanel.Controls.Add(dgvDersPaneli, 0, 3);

            root.Controls.Add(leftPanel, 0, 0);
            root.Controls.Add(rightPanel, 1, 0);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private void BuildDevamTab()
        {
            var tab = new TabPage("Devam Takibi");
            var root = CreateRootLayout();
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6), WrapContents = false };

            cmbDevamKurs = new ComboBox { Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            dtpDersTarihi = new DateTimePicker { Width = 150, Format = DateTimePickerFormat.Short };
            txtDersKonu = new TextBox { Width = 280, PlaceholderText = "Ders konusu" };
            var btnListele = new Button { Text = "Listele", Width = 90, Height = 32 };
            var btnKaydet = new Button { Text = "Devam Kaydet", Width = 125, Height = 32 };

            cmbDevamKurs.SelectedIndexChanged += (_, _) => LoadDevamGrid();
            dtpDersTarihi.ValueChanged += (_, _) => LoadDevamGrid();
            btnListele.Click += (_, _) => LoadDevamGrid();
            btnKaydet.Click += (_, _) => SaveDevam();

            toolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Kurs", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                cmbDevamKurs,
                new Label { Text = "Tarih", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                dtpDersTarihi,
                txtDersKonu,
                btnListele,
                btnKaydet
            });

            dgvDevam = CreateGrid(readOnly: false);
            dgvDevam.AllowUserToAddRows = false;
            dgvDevam.Columns.Add(new DataGridViewTextBoxColumn { Name = "OgrenciId", HeaderText = "Öğrenci ID", ReadOnly = true, Width = 90 });
            dgvDevam.Columns.Add(new DataGridViewTextBoxColumn { Name = "AdSoyad", HeaderText = "Ad Soyad", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDevam.Columns.Add(new DataGridViewComboBoxColumn { Name = "Durum", HeaderText = "Devam Durumu", DataSource = Enum.GetNames(typeof(DevamDurumu)), Width = 150 });

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(dgvDevam, 0, 1);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private void BuildBasariTab()
        {
            var tab = new TabPage("Başarı / Puanlama");
            var root = CreateRootLayout();
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6), WrapContents = false };

            cmbBasariKurs = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnListele = new Button { Text = "Listele", Width = 90, Height = 32 };
            var btnKaydet = new Button { Text = "Notları Kaydet", Width = 125, Height = 32 };

            cmbBasariKurs.SelectedIndexChanged += (_, _) => LoadBasariGrid();
            btnListele.Click += (_, _) => LoadBasariGrid();
            btnKaydet.Click += (_, _) => SaveBasari();

            toolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Kurs", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                cmbBasariKurs,
                btnListele,
                btnKaydet
            });

            dgvBasari = CreateGrid(readOnly: false);
            dgvBasari.AllowUserToAddRows = false;
            dgvBasari.Columns.Add(new DataGridViewTextBoxColumn { Name = "OgrenciId", HeaderText = "Öğrenci ID", ReadOnly = true, Width = 90 });
            dgvBasari.Columns.Add(new DataGridViewTextBoxColumn { Name = "AdSoyad", HeaderText = "Ad Soyad", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvBasari.Columns.Add(new DataGridViewTextBoxColumn { Name = "Puan", HeaderText = "Puan", Width = 100 });
            dgvBasari.Columns.Add(new DataGridViewTextBoxColumn { Name = "Aciklama", HeaderText = "Açıklama", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(dgvBasari, 0, 1);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private void BuildRaporTab()
        {
            var tab = new TabPage("Raporlama");
            var root = CreateRootLayout();
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6), WrapContents = false };

            cmbRaporTuru = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRaporTuru.Items.AddRange(new object[]
            {
                "Katılım Oranları",
                "Başarı Analizi",
                "Devamsızlık Listesi",
                "Kurs Performans Özeti"
            });
            cmbRaporTuru.SelectedIndex = 0;

            var btnRapor = new Button { Text = "Rapor Oluştur", Width = 125, Height = 32 };
            var btnCsv = new Button { Text = "CSV Dışa Aktar", Width = 125, Height = 32 };
            btnRapor.Click += (_, _) => GenerateReport();
            btnCsv.Click += (_, _) => ExportReportToCsv();

            toolbar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Rapor Türü", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0,7,0,0) },
                cmbRaporTuru,
                btnRapor,
                btnCsv
            });

            dgvRapor = CreateGrid();
            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(dgvRapor, 0, 1);
            tab.Controls.Add(root);
            tabs.TabPages.Add(tab);
        }

        private static TableLayoutPanel CreateRootLayout()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return root;
        }

        private static DataGridView CreateGrid(bool readOnly = true)
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = readOnly,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void RefreshAll()
        {
            RefreshCourseCombos();
            RefreshOgrenciler();
            RefreshKurslar();
            RefreshDersTakvimi();
            RefreshDersPaneli();
            LoadDevamGrid();
            LoadBasariGrid();
            GenerateReport();
        }

        private void RefreshCourseCombos()
        {
            var allItem = new KursComboItem(0, "Kurs: Tümü");
            var courseItems = _store.Veri.Kurslar.Where(x => x.AktifMi).OrderBy(x => x.Ad).Select(x => new KursComboItem(x.KursId, x.Ad)).ToList();

            FillCombo(cmbOgrenciKursFiltre, new[] { allItem }.Concat(courseItems).ToList(), keepAll: true);
            FillCombo(cmbTakvimKurs, new[] { allItem }.Concat(courseItems).ToList(), keepAll: true);
            FillCombo(cmbDevamKurs, courseItems, keepAll: false);
            FillCombo(cmbBasariKurs, courseItems, keepAll: false);
        }

        private static void FillCombo(ComboBox combo, List<KursComboItem> items, bool keepAll)
        {
            var selectedId = combo.SelectedItem is KursComboItem old ? old.KursId : (keepAll ? 0 : items.FirstOrDefault()?.KursId ?? 0);
            combo.DataSource = null;
            combo.DataSource = items;
            combo.DisplayMember = nameof(KursComboItem.Ad);
            combo.ValueMember = nameof(KursComboItem.KursId);

            if (items.Count == 0) return;
            var selected = items.FirstOrDefault(x => x.KursId == selectedId) ?? items.First();
            combo.SelectedItem = selected;
        }

        private void RefreshOgrenciler()
        {
            var ara = txtOgrenciAra.Text.Trim().ToLowerInvariant();
            var seciliKursId = cmbOgrenciKursFiltre.SelectedItem is KursComboItem k ? k.KursId : 0;
            var basariFiltre = cmbBasariFiltre.SelectedItem?.ToString() ?? "Başarı: Tümü";
            var devamFiltre = cmbDevamFiltre.SelectedItem?.ToString() ?? "Devam: Tümü";

            var rows = _store.Veri.Ogrenciler
                .Where(x => x.AktifMi)
                .Where(x => string.IsNullOrWhiteSpace(ara)
                    || x.Ad.ToLowerInvariant().Contains(ara)
                    || x.Soyad.ToLowerInvariant().Contains(ara)
                    || x.Telefon.ToLowerInvariant().Contains(ara)
                    || x.Eposta.ToLowerInvariant().Contains(ara))
                .Where(x => seciliKursId == 0 || x.KursIds.Contains(seciliKursId))
                .Select(x => new
                {
                    x.OgrenciId,
                    x.Ad,
                    x.Soyad,
                    x.Telefon,
                    x.Eposta,
                    Kurslar = string.Join(", ", x.KursIds.Select(id => _store.KursAdi(id))),
                    DevamOrani = _store.DevamOrani(x.OgrenciId, seciliKursId == 0 ? null : seciliKursId),
                    Basari = BasariDurumuText(_store.BasariDurumuGetir(x.OgrenciId, seciliKursId == 0 ? null : seciliKursId)),
                    Notlar = x.Notlar
                })
                .Where(x => basariFiltre == "Başarı: Tümü" || x.Basari == basariFiltre)
                .Where(x => DevamFiltresineUygun(x.DevamOrani, devamFiltre))
                .OrderBy(x => x.Ad)
                .ThenBy(x => x.Soyad)
                .ToList();

            dgvOgrenciler.DataSource = rows;
            FormatGridHeaders(dgvOgrenciler);
        }

        private static bool DevamFiltresineUygun(decimal devamOrani, string filtre)
        {
            return filtre switch
            {
                "%80 ve üstü" => devamOrani >= 80,
                "%50 - %79" => devamOrani >= 50 && devamOrani < 80,
                "%50 altı" => devamOrani < 50,
                _ => true
            };
        }

        private void RefreshKurslar()
        {
            var ara = txtKursAra.Text.Trim().ToLowerInvariant();

            var rows = _store.Veri.Kurslar
                .Where(x => x.AktifMi)
                .Where(x => string.IsNullOrWhiteSpace(ara)
                    || x.Ad.ToLowerInvariant().Contains(ara)
                    || x.Egitmen.ToLowerInvariant().Contains(ara)
                    || x.Grup.ToLowerInvariant().Contains(ara))
                .OrderBy(x => x.BaslangicTarihi)
                .Select(x => new
                {
                    x.KursId,
                    x.Ad,
                    Baslangic = x.BaslangicTarihi.ToShortDateString(),
                    Bitis = x.BitisTarihi.ToShortDateString(),
                    x.Egitmen,
                    x.Grup,
                    x.DersProgrami,
                    x.Kapasite,
                    Kayitli = _store.KursKayitSayisi(x.KursId),
                    BosKontenjan = _store.BosKontenjan(x.KursId)
                })
                .ToList();

            dgvKurslar.DataSource = rows;
            FormatGridHeaders(dgvKurslar);
        }

        private void RefreshDersTakvimi()
        {
            var seciliTarih = calDersTakvimi.SelectionStart.Date;
            var seciliKursId = cmbTakvimKurs.SelectedItem is KursComboItem k ? k.KursId : 0;

            var boldDates = _store.Veri.Dersler
                .Where(d => seciliKursId == 0 || d.KursId == seciliKursId)
                .Select(d => d.Tarih.Date)
                .Distinct()
                .ToArray();
            calDersTakvimi.BoldedDates = boldDates;
            calDersTakvimi.UpdateBoldedDates();

            var rows = _store.Veri.Dersler
                .Where(d => d.Tarih.Date == seciliTarih)
                .Where(d => seciliKursId == 0 || d.KursId == seciliKursId)
                .OrderBy(d => d.BaslangicSaati)
                .Select(d => new
                {
                    d.DersId,
                    d.KursId,
                    Kurs = _store.KursAdi(d.KursId),
                    Tarih = d.Tarih.ToShortDateString(),
                    Saat = $"{d.BaslangicSaati:hh\\:mm} - {d.BitisSaati:hh\\:mm}",
                    d.Konu,
                    Sinif = d.Sinif,
                    KatilimKaydi = _store.Veri.DevamKayitlari.Count(x => x.DersId == d.DersId)
                })
                .ToList();

            dgvSeciliGunDersleri.DataSource = rows;
            FormatGridHeaders(dgvSeciliGunDersleri);
            lblSeciliGunOzeti.Text = $"{seciliTarih:dd.MM.yyyy}: {rows.Count} ders";
        }

        private void RefreshDersPaneli()
        {
            var seciliKursId = cmbTakvimKurs.SelectedItem is KursComboItem k ? k.KursId : 0;

            var rows = _store.Veri.Dersler
                .Where(d => seciliKursId == 0 || d.KursId == seciliKursId)
                .OrderBy(d => d.Tarih)
                .ThenBy(d => d.BaslangicSaati)
                .Select(d => new
                {
                    d.DersId,
                    d.KursId,
                    Kurs = _store.KursAdi(d.KursId),
                    Tarih = d.Tarih.ToShortDateString(),
                    Saat = $"{d.BaslangicSaati:hh\\:mm} - {d.BitisSaati:hh\\:mm}",
                    d.Konu,
                    Sinif = d.Sinif,
                    d.Aciklama,
                    KayitliOgrenci = _store.Veri.Ogrenciler.Count(o => o.AktifMi && o.KursIds.Contains(d.KursId)),
                    YoklamaGirilen = _store.Veri.DevamKayitlari.Count(x => x.DersId == d.DersId)
                })
                .ToList();

            dgvDersPaneli.DataSource = rows;
            FormatGridHeaders(dgvDersPaneli);
        }

        private void AddDers()
        {
            if (!_store.Veri.Kurslar.Any(x => x.AktifMi))
            {
                MessageBox.Show("Önce en az bir aktif kurs ekleyiniz.", "Kurs Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seciliKursId = cmbTakvimKurs.SelectedItem is KursComboItem k && k.KursId > 0
                ? k.KursId
                : _store.Veri.Kurslar.First(x => x.AktifMi).KursId;

            var ders = new Ders
            {
                DersId = _store.NextDersId(),
                KursId = seciliKursId,
                Tarih = calDersTakvimi.SelectionStart.Date
            };

            using var form = new DersEditorForm(ders, _store.Veri.Kurslar);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (_store.DersTakvimindeCakisiyor(form.Result))
            {
                MessageBox.Show("Aynı kurs için seçilen tarihte zaten ders var. Mevcut dersi düzenleyebilirsiniz.", "Ders Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _store.DersKaydet(form.Result);
            _store.Save();
            SelectTakvimKurs(form.Result.KursId);
            calDersTakvimi.SetDate(form.Result.Tarih);
            RefreshDersTakvimi();
            RefreshDersPaneli();
            GenerateReport();
            SetStatus("Ders takvime eklendi.");
        }

        private void EditSelectedDers()
        {
            var dersId = GetSelectedDersId();
            if (dersId == 0) return;

            var ders = _store.Veri.Dersler.FirstOrDefault(x => x.DersId == dersId);
            if (ders == null) return;

            var duzenlenen = new Ders
            {
                DersId = ders.DersId,
                KursId = ders.KursId,
                Tarih = ders.Tarih,
                BaslangicSaati = ders.BaslangicSaati,
                BitisSaati = ders.BitisSaati,
                Konu = ders.Konu,
                Sinif = ders.Sinif,
                Aciklama = ders.Aciklama
            };

            using var form = new DersEditorForm(duzenlenen, _store.Veri.Kurslar);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (_store.DersTakvimindeCakisiyor(form.Result))
            {
                MessageBox.Show("Aynı kurs için seçilen tarihte başka bir ders var.", "Ders Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _store.DersKaydet(form.Result);
            _store.Save();
            SelectTakvimKurs(form.Result.KursId);
            calDersTakvimi.SetDate(form.Result.Tarih);
            RefreshDersTakvimi();
            RefreshDersPaneli();
            LoadDevamGrid();
            GenerateReport();
            SetStatus("Ders güncellendi.");
        }

        private void DeleteSelectedDers()
        {
            var dersId = GetSelectedDersId();
            if (dersId == 0) return;

            var ders = _store.Veri.Dersler.FirstOrDefault(x => x.DersId == dersId);
            if (ders == null) return;

            var result = MessageBox.Show(
                $"'{_store.KursAdi(ders.KursId)}' - {ders.Tarih:dd.MM.yyyy} tarihli ders silinsin mi?\nBu derse bağlı yoklama kayıtları da silinir.",
                "Ders Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            _store.DersSil(dersId);
            _store.Save();
            RefreshDersTakvimi();
            RefreshDersPaneli();
            LoadDevamGrid();
            GenerateReport();
            SetStatus("Ders ve bağlı yoklama kayıtları silindi.");
        }

        private void OpenSelectedDersAttendance()
        {
            var dersId = GetSelectedDersId();
            if (dersId == 0) return;

            var ders = _store.Veri.Dersler.FirstOrDefault(x => x.DersId == dersId);
            if (ders == null) return;

            SelectComboItem(cmbDevamKurs, ders.KursId);
            dtpDersTarihi.Value = ders.Tarih.Date;
            txtDersKonu.Text = ders.Konu;
            LoadDevamGrid();
            tabs.SelectedTab = tabs.TabPages.Cast<TabPage>().FirstOrDefault(x => x.Text == "Devam Takibi") ?? tabs.SelectedTab;
            SetStatus("Seçili ders için yoklama ekranı açıldı.");
        }

        private int GetSelectedDersId()
        {
            if (aktifDersGrid != null)
            {
                var aktifId = GetSelectedId(aktifDersGrid, "DersId");
                if (aktifId != 0) return aktifId;
            }

            var id = GetSelectedId(dgvSeciliGunDersleri, "DersId");
            if (id != 0) return id;
            return GetSelectedId(dgvDersPaneli, "DersId");
        }

        private void SelectTakvimKurs(int kursId)
        {
            SelectComboItem(cmbTakvimKurs, kursId);
        }

        private static void SelectComboItem(ComboBox combo, int kursId)
        {
            foreach (var item in combo.Items)
            {
                if (item is KursComboItem kursItem && kursItem.KursId == kursId)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        private void AddOgrenci()
        {
            var ogrenci = new Ogrenci { OgrenciId = _store.NextOgrenciId() };
            using var form = new OgrenciEditorForm(ogrenci, _store.Veri.Kurslar);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (!ValidateStudentCapacity(form.Result)) return;

            _store.Veri.Ogrenciler.Add(form.Result);
            _store.Save();
            RefreshAll();
            SetStatus("Öğrenci eklendi.");
        }

        private void EditSelectedOgrenci()
        {
            var id = GetSelectedId(dgvOgrenciler, "OgrenciId");
            if (id == 0) return;

            var ogrenci = _store.Veri.Ogrenciler.FirstOrDefault(x => x.OgrenciId == id);
            if (ogrenci == null) return;

            var duzenlenen = new Ogrenci
            {
                OgrenciId = ogrenci.OgrenciId,
                Ad = ogrenci.Ad,
                Soyad = ogrenci.Soyad,
                Telefon = ogrenci.Telefon,
                Eposta = ogrenci.Eposta,
                Notlar = ogrenci.Notlar,
                KursIds = ogrenci.KursIds.ToList(),
                AktifMi = ogrenci.AktifMi
            };

            using var form = new OgrenciEditorForm(duzenlenen, _store.Veri.Kurslar);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (!ValidateStudentCapacity(form.Result)) return;

            ogrenci.Ad = form.Result.Ad;
            ogrenci.Soyad = form.Result.Soyad;
            ogrenci.Telefon = form.Result.Telefon;
            ogrenci.Eposta = form.Result.Eposta;
            ogrenci.Notlar = form.Result.Notlar;
            ogrenci.KursIds = form.Result.KursIds.ToList();
            ogrenci.AktifMi = form.Result.AktifMi;

            _store.Save();
            RefreshAll();
            SetStatus("Öğrenci güncellendi.");
        }

        private bool ValidateStudentCapacity(Ogrenci ogrenci)
        {
            foreach (var kursId in ogrenci.KursIds)
            {
                var kurs = _store.Veri.Kurslar.FirstOrDefault(x => x.KursId == kursId);
                if (kurs == null) continue;

                var kayitliDiger = _store.Veri.Ogrenciler.Count(x => x.AktifMi && x.OgrenciId != ogrenci.OgrenciId && x.KursIds.Contains(kursId));
                if (kayitliDiger >= kurs.Kapasite)
                {
                    MessageBox.Show($"'{kurs.Ad}' kursunda boş kontenjan yok.", "Kontenjan Dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private void DeleteSelectedOgrenci()
        {
            var id = GetSelectedId(dgvOgrenciler, "OgrenciId");
            if (id == 0) return;

            var ogrenci = _store.Veri.Ogrenciler.FirstOrDefault(x => x.OgrenciId == id);
            if (ogrenci == null) return;

            var result = MessageBox.Show($"{ogrenci.Ad} {ogrenci.Soyad} silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            ogrenci.AktifMi = false;
            _store.Save();
            RefreshAll();
            SetStatus("Öğrenci silindi.");
        }

        private void AddKurs()
        {
            var kurs = new Kurs { KursId = _store.NextKursId() };
            using var form = new KursEditorForm(kurs);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            _store.Veri.Kurslar.Add(form.Result);
            _store.Save();
            RefreshAll();
            SetStatus("Kurs eklendi.");
        }

        private void EditSelectedKurs()
        {
            var id = GetSelectedId(dgvKurslar, "KursId");
            if (id == 0) return;

            var kurs = _store.Veri.Kurslar.FirstOrDefault(x => x.KursId == id);
            if (kurs == null) return;

            var duzenlenen = new Kurs
            {
                KursId = kurs.KursId,
                Ad = kurs.Ad,
                BaslangicTarihi = kurs.BaslangicTarihi,
                BitisTarihi = kurs.BitisTarihi,
                Egitmen = kurs.Egitmen,
                DersProgrami = kurs.DersProgrami,
                Grup = kurs.Grup,
                Kapasite = kurs.Kapasite,
                AktifMi = kurs.AktifMi
            };

            using var form = new KursEditorForm(duzenlenen);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (_store.KursKayitSayisi(kurs.KursId) > form.Result.Kapasite)
            {
                MessageBox.Show("Kapasite mevcut kayıt sayısından küçük olamaz.", "Kapasite Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            kurs.Ad = form.Result.Ad;
            kurs.BaslangicTarihi = form.Result.BaslangicTarihi;
            kurs.BitisTarihi = form.Result.BitisTarihi;
            kurs.Egitmen = form.Result.Egitmen;
            kurs.DersProgrami = form.Result.DersProgrami;
            kurs.Grup = form.Result.Grup;
            kurs.Kapasite = form.Result.Kapasite;
            kurs.AktifMi = form.Result.AktifMi;

            _store.Save();
            RefreshAll();
            SetStatus("Kurs güncellendi.");
        }

        private void DeleteSelectedKurs()
        {
            var id = GetSelectedId(dgvKurslar, "KursId");
            if (id == 0) return;

            var kurs = _store.Veri.Kurslar.FirstOrDefault(x => x.KursId == id);
            if (kurs == null) return;

            var result = MessageBox.Show($"'{kurs.Ad}' kursu silinsin mi?\nBu kurs öğrencilerden kaldırılır; devam ve not kayıtları korunur.", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            kurs.AktifMi = false;
            foreach (var ogrenci in _store.Veri.Ogrenciler)
                ogrenci.KursIds.Remove(id);

            _store.Save();
            RefreshAll();
            SetStatus("Kurs silindi.");
        }

        private void LoadDevamGrid()
        {
            if (cmbDevamKurs.SelectedItem is not KursComboItem item || item.KursId == 0)
            {
                dgvDevam.Rows.Clear();
                return;
            }

            var kursId = item.KursId;
            var ders = _store.Veri.Dersler.FirstOrDefault(x => x.KursId == kursId && x.Tarih.Date == dtpDersTarihi.Value.Date);
            txtDersKonu.Text = ders?.Konu ?? string.Empty;

            dgvDevam.Rows.Clear();
            foreach (var ogrenci in _store.Veri.Ogrenciler.Where(x => x.AktifMi && x.KursIds.Contains(kursId)).OrderBy(x => x.Ad).ThenBy(x => x.Soyad))
            {
                var durum = DevamDurumu.Geldi.ToString();
                if (ders != null)
                {
                    var kayit = _store.Veri.DevamKayitlari.FirstOrDefault(x => x.DersId == ders.DersId && x.OgrenciId == ogrenci.OgrenciId);
                    if (kayit != null) durum = kayit.Durum.ToString();
                }

                dgvDevam.Rows.Add(ogrenci.OgrenciId, $"{ogrenci.Ad} {ogrenci.Soyad}", durum);
            }
        }

        private void SaveDevam()
        {
            if (cmbDevamKurs.SelectedItem is not KursComboItem item || item.KursId == 0)
            {
                MessageBox.Show("Önce kurs seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvDevam.Rows.Count == 0)
            {
                MessageBox.Show("Bu kursa kayıtlı öğrenci bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ders = _store.DersBulVeyaOlustur(item.KursId, dtpDersTarihi.Value.Date, txtDersKonu.Text.Trim());

            foreach (DataGridViewRow row in dgvDevam.Rows)
            {
                if (row.IsNewRow) continue;
                var ogrenciId = Convert.ToInt32(row.Cells["OgrenciId"].Value);
                var durumText = Convert.ToString(row.Cells["Durum"].Value) ?? DevamDurumu.Geldi.ToString();
                var durum = Enum.TryParse<DevamDurumu>(durumText, out var parsed) ? parsed : DevamDurumu.Geldi;

                var kayit = _store.Veri.DevamKayitlari.FirstOrDefault(x => x.DersId == ders.DersId && x.OgrenciId == ogrenciId);
                if (kayit == null)
                {
                    _store.Veri.DevamKayitlari.Add(new DevamKaydi { DersId = ders.DersId, OgrenciId = ogrenciId, Durum = durum });
                }
                else
                {
                    kayit.Durum = durum;
                }
            }

            _store.Save();
            RefreshOgrenciler();
            RefreshDersTakvimi();
            RefreshDersPaneli();
            GenerateReport();
            SetStatus("Devam kayıtları kaydedildi.");
        }

        private void LoadBasariGrid()
        {
            if (cmbBasariKurs.SelectedItem is not KursComboItem item || item.KursId == 0)
            {
                dgvBasari.Rows.Clear();
                return;
            }

            var kursId = item.KursId;
            dgvBasari.Rows.Clear();
            foreach (var ogrenci in _store.Veri.Ogrenciler.Where(x => x.AktifMi && x.KursIds.Contains(kursId)).OrderBy(x => x.Ad).ThenBy(x => x.Soyad))
            {
                var not = _store.Veri.BasariNotlari.FirstOrDefault(x => x.KursId == kursId && x.OgrenciId == ogrenci.OgrenciId);
                dgvBasari.Rows.Add(ogrenci.OgrenciId, $"{ogrenci.Ad} {ogrenci.Soyad}", not?.Puan ?? 0, not?.Aciklama ?? string.Empty);
            }
        }

        private void SaveBasari()
        {
            if (cmbBasariKurs.SelectedItem is not KursComboItem item || item.KursId == 0)
            {
                MessageBox.Show("Önce kurs seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvBasari.Rows)
            {
                if (row.IsNewRow) continue;
                var ogrenciId = Convert.ToInt32(row.Cells["OgrenciId"].Value);
                var puanText = Convert.ToString(row.Cells["Puan"].Value)?.Replace(',', '.');
                if (!decimal.TryParse(puanText, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var puan))
                    puan = 0;

                if (puan < 0 || puan > 100)
                {
                    MessageBox.Show("Puan 0 ile 100 arasında olmalıdır.", "Puan Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var aciklama = Convert.ToString(row.Cells["Aciklama"].Value) ?? string.Empty;
                var not = _store.Veri.BasariNotlari.FirstOrDefault(x => x.KursId == item.KursId && x.OgrenciId == ogrenciId);
                if (not == null)
                {
                    _store.Veri.BasariNotlari.Add(new BasariNotu { KursId = item.KursId, OgrenciId = ogrenciId, Puan = puan, Aciklama = aciklama });
                }
                else
                {
                    not.Puan = puan;
                    not.Aciklama = aciklama;
                }
            }

            _store.Save();
            RefreshOgrenciler();
            GenerateReport();
            SetStatus("Başarı notları kaydedildi.");
        }

        private void GenerateReport()
        {
            if (cmbRaporTuru.SelectedItem == null) return;
            var rapor = cmbRaporTuru.SelectedItem.ToString();

            if (rapor == "Katılım Oranları")
            {
                dgvRapor.DataSource = _store.Veri.Ogrenciler.Where(x => x.AktifMi).SelectMany(o => o.KursIds.Select(kursId => new
                {
                    o.OgrenciId,
                    AdSoyad = $"{o.Ad} {o.Soyad}",
                    Kurs = _store.KursAdi(kursId),
                    DevamOrani = _store.DevamOrani(o.OgrenciId, kursId),
                    Durum = _store.DevamOrani(o.OgrenciId, kursId) >= 80 ? "İyi" : "Takip Gerekli"
                })).OrderBy(x => x.Kurs).ThenBy(x => x.AdSoyad).ToList();
            }
            else if (rapor == "Başarı Analizi")
            {
                dgvRapor.DataSource = _store.Veri.Ogrenciler.Where(x => x.AktifMi).SelectMany(o => o.KursIds.Select(kursId => new
                {
                    o.OgrenciId,
                    AdSoyad = $"{o.Ad} {o.Soyad}",
                    Kurs = _store.KursAdi(kursId),
                    OrtalamaPuan = _store.OrtalamaPuan(o.OgrenciId, kursId),
                    BasariDurumu = BasariDurumuText(_store.BasariDurumuGetir(o.OgrenciId, kursId))
                })).OrderBy(x => x.Kurs).ThenByDescending(x => x.OrtalamaPuan).ToList();
            }
            else if (rapor == "Devamsızlık Listesi")
            {
                var rows = _store.Veri.DevamKayitlari
                    .Where(x => x.Durum == DevamDurumu.Gelmedi)
                    .Join(_store.Veri.Dersler, dk => dk.DersId, d => d.DersId, (dk, d) => new { dk, d })
                    .Join(_store.Veri.Ogrenciler.Where(o => o.AktifMi), x => x.dk.OgrenciId, o => o.OgrenciId, (x, o) => new
                    {
                        o.OgrenciId,
                        AdSoyad = $"{o.Ad} {o.Soyad}",
                        Kurs = _store.KursAdi(x.d.KursId),
                        Tarih = x.d.Tarih.ToShortDateString(),
                        x.d.Konu,
                        Durum = x.dk.Durum.ToString()
                    })
                    .OrderBy(x => x.Kurs)
                    .ThenBy(x => x.AdSoyad)
                    .ToList();
                dgvRapor.DataSource = rows;
            }
            else
            {
                dgvRapor.DataSource = _store.Veri.Kurslar.Where(x => x.AktifMi).Select(k =>
                {
                    var ogrenciler = _store.Veri.Ogrenciler.Where(o => o.AktifMi && o.KursIds.Contains(k.KursId)).ToList();
                    return new
                    {
                        k.KursId,
                        Kurs = k.Ad,
                        k.Egitmen,
                        k.Grup,
                        k.Kapasite,
                        Kayitli = ogrenciler.Count,
                        BosKontenjan = _store.BosKontenjan(k.KursId),
                        OrtalamaDevam = ogrenciler.Count == 0 ? 0 : Math.Round(ogrenciler.Average(o => _store.DevamOrani(o.OgrenciId, k.KursId)), 2),
                        OrtalamaBasari = ogrenciler.Count == 0 ? 0 : Math.Round(ogrenciler.Average(o => _store.OrtalamaPuan(o.OgrenciId, k.KursId)), 2)
                    };
                }).OrderBy(x => x.Kurs).ToList();
            }

            FormatGridHeaders(dgvRapor);
        }

        private void ExportReportToCsv()
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak rapor bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveFile = new SaveFileDialog
            {
                Filter = "CSV Dosyası|*.csv",
                FileName = $"kurs_raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (saveFile.ShowDialog(this) != DialogResult.OK) return;

            var lines = new List<string>();
            var headers = dgvRapor.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => EscapeCsv(c.HeaderText));
            lines.Add(string.Join(";", headers));

            foreach (DataGridViewRow row in dgvRapor.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = dgvRapor.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible)
                    .Select(c => EscapeCsv(Convert.ToString(row.Cells[c.Index].Value) ?? string.Empty));
                lines.Add(string.Join(";", cells));
            }

            File.WriteAllLines(saveFile.FileName, lines, System.Text.Encoding.UTF8);
            SetStatus("Rapor CSV olarak dışa aktarıldı.");
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        private static int GetSelectedId(DataGridView grid, string columnName)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) return 0;
            if (!grid.Columns.Contains(columnName)) return 0;
            return Convert.ToInt32(grid.CurrentRow.Cells[columnName].Value);
        }

        private static void FormatGridHeaders(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = column.Name switch
                {
                    "OgrenciId" => "Öğrenci ID",
                    "KursId" => "Kurs ID",
                    "AdSoyad" => "Ad Soyad",
                    "DevamOrani" => "Devam Oranı (%)",
                    "BasariDurumu" => "Başarı Durumu",
                    "OrtalamaPuan" => "Ortalama Puan",
                    "OrtalamaDevam" => "Ortalama Devam (%)",
                    "OrtalamaBasari" => "Ortalama Başarı",
                    "BosKontenjan" => "Boş Kontenjan",
                    "Baslangic" => "Başlangıç",
                    "Bitis" => "Bitiş",
                    "DersProgrami" => "Ders Programı",
                    "Eposta" => "E-posta",
                    "Tarih" => "Tarih",
                    "Saat" => "Saat",
                    "Sinif" => "Sınıf / Salon",
                    "Aciklama" => "Açıklama",
                    "KatilimKaydi" => "Yoklama Kaydı",
                    "KayitliOgrenci" => "Kayıtlı Öğrenci",
                    "YoklamaGirilen" => "Yoklama Girilen",
                    _ => column.HeaderText
                };
            }
        }

        private static string BasariDurumuText(BasariDurumu durum)
        {
            return durum switch
            {
                BasariDurumu.Basarili => "Başarılı",
                BasariDurumu.Basarisiz => "Başarısız",
                _ => "Devam Ediyor"
            };
        }

        private void InitializeComponent()
        {

        }

        private void SetStatus(string message)
        {
            statusLabel.Text = $"{message} | Veri kaynağı: {_store.DataFile}";
        }

        private sealed class KursComboItem
        {
            public int KursId { get; }
            public string Ad { get; }

            public KursComboItem(int kursId, string ad)
            {
                KursId = kursId;
                Ad = ad;
            }

            public override string ToString() => Ad;
        }
    }
}
