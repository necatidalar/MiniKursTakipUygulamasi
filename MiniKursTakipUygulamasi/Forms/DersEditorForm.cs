using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.Forms
{
    public class DersEditorForm : Form
    {
        private readonly List<Kurs> _kurslar;
        private readonly ComboBox cmbKurs = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpTarih = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker dtpBaslangic = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true };
        private readonly DateTimePicker dtpBitis = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true };
        private readonly TextBox txtKonu = new();
        private readonly TextBox txtSinif = new();
        private readonly TextBox txtAciklama = new() { Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };

        public Ders Result { get; private set; }

        public DersEditorForm(Ders ders, IEnumerable<Kurs> kurslar)
        {
            Result = ders;
            _kurslar = kurslar.Where(x => x.AktifMi).OrderBy(x => x.Ad).ToList();

            Text = ders.DersId == 0 ? "Yeni Ders" : "Ders Düzenle";
            Width = 520;
            Height = 430;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            BuildForm();
            LoadValues(ders);
        }

        private void BuildForm()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 8
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddRow(root, 0, "Kurs", cmbKurs);
            AddRow(root, 1, "Tarih", dtpTarih);
            AddRow(root, 2, "Başlangıç", dtpBaslangic);
            AddRow(root, 3, "Bitiş", dtpBitis);
            AddRow(root, 4, "Konu", txtKonu);
            AddRow(root, 5, "Sınıf / Salon", txtSinif);
            AddRow(root, 6, "Açıklama", txtAciklama);

            cmbKurs.DataSource = _kurslar;
            cmbKurs.DisplayMember = nameof(Kurs.Ad);
            cmbKurs.ValueMember = nameof(Kurs.KursId);

            var buttonPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            var btnKaydet = new Button { Text = "Kaydet", Width = 95, Height = 32, DialogResult = DialogResult.OK };
            var btnIptal = new Button { Text = "İptal", Width = 95, Height = 32, DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (_, e) =>
            {
                if (!SaveValues())
                {
                    DialogResult = DialogResult.None;
                }
            };

            buttonPanel.Controls.Add(btnKaydet);
            buttonPanel.Controls.Add(btnIptal);
            root.Controls.Add(buttonPanel, 1, 7);

            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Controls.Add(root);
        }

        private static void AddRow(TableLayoutPanel root, int rowIndex, string label, Control control)
        {
            root.RowStyles.Add(rowIndex == 6 ? new RowStyle(SizeType.Absolute, 84) : new RowStyle(SizeType.Absolute, 40));
            root.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, rowIndex);

            control.Dock = DockStyle.Fill;
            root.Controls.Add(control, 1, rowIndex);
        }

        private void LoadValues(Ders ders)
        {
            if (_kurslar.Count > 0)
            {
                cmbKurs.SelectedItem = _kurslar.FirstOrDefault(x => x.KursId == ders.KursId) ?? _kurslar.First();
            }

            dtpTarih.Value = ders.Tarih == default ? DateTime.Today : ders.Tarih.Date;
            dtpBaslangic.Value = DateTime.Today.Add(ders.BaslangicSaati == default ? new TimeSpan(19, 0, 0) : ders.BaslangicSaati);
            dtpBitis.Value = DateTime.Today.Add(ders.BitisSaati == default ? new TimeSpan(21, 0, 0) : ders.BitisSaati);
            txtKonu.Text = ders.Konu;
            txtSinif.Text = ders.Sinif;
            txtAciklama.Text = ders.Aciklama;
        }

        private void InitializeComponent()
        {

        }

        private bool SaveValues()
        {
            if (cmbKurs.SelectedItem is not Kurs kurs)
            {
                MessageBox.Show("Ders için kurs seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKonu.Text))
            {
                MessageBox.Show("Ders konusu boş bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var baslangic = dtpBaslangic.Value.TimeOfDay;
            var bitis = dtpBitis.Value.TimeOfDay;
            if (bitis <= baslangic)
            {
                MessageBox.Show("Bitiş saati başlangıç saatinden sonra olmalıdır.", "Saat Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpTarih.Value.Date < kurs.BaslangicTarihi.Date || dtpTarih.Value.Date > kurs.BitisTarihi.Date)
            {
                var devam = MessageBox.Show(
                    "Ders tarihi kurs başlangıç/bitiş tarihleri dışında. Yine de kaydedilsin mi?",
                    "Tarih Uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (devam != DialogResult.Yes) return false;
            }

            Result.KursId = kurs.KursId;
            Result.Tarih = dtpTarih.Value.Date;
            Result.BaslangicSaati = baslangic;
            Result.BitisSaati = bitis;
            Result.Konu = txtKonu.Text.Trim();
            Result.Sinif = txtSinif.Text.Trim();
            Result.Aciklama = txtAciklama.Text.Trim();
            return true;
        }
    }
}
