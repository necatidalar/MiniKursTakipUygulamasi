using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.Forms
{
    public class KursEditorForm : Form
    {
        private readonly TextBox txtAd = new();
        private readonly DateTimePicker dtpBaslangic = new();
        private readonly DateTimePicker dtpBitis = new();
        private readonly TextBox txtEgitmen = new();
        private readonly TextBox txtDersProgrami = new();
        private readonly TextBox txtGrup = new();
        private readonly NumericUpDown nudKapasite = new();
        private readonly Kurs _kurs;

        public Kurs Result { get; private set; }

        public KursEditorForm(Kurs kurs)
        {
            _kurs = kurs;
            Result = kurs;

            Text = kurs.KursId == 0 ? "Yeni Kurs" : "Kurs Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            Width = 580;
            Height = 530;
            MinimumSize = new Size(520, 500);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 9
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtAd.Text = kurs.Ad;
            dtpBaslangic.Value = kurs.BaslangicTarihi == default ? DateTime.Today : kurs.BaslangicTarihi;
            dtpBitis.Value = kurs.BitisTarihi == default ? DateTime.Today.AddMonths(2) : kurs.BitisTarihi;
            txtEgitmen.Text = kurs.Egitmen;
            txtDersProgrami.Text = kurs.DersProgrami;
            txtDersProgrami.Multiline = true;
            txtDersProgrami.ScrollBars = ScrollBars.Vertical;
            txtGrup.Text = kurs.Grup;
            nudKapasite.Minimum = 1;
            nudKapasite.Maximum = 500;
            nudKapasite.Value = Math.Max(1, kurs.Kapasite);

            AddRow(layout, 0, "Kurs Adı", txtAd);
            AddRow(layout, 1, "Başlangıç Tarihi", dtpBaslangic);
            AddRow(layout, 2, "Bitiş Tarihi", dtpBitis);
            AddRow(layout, 3, "Eğitmen", txtEgitmen);
            AddRow(layout, 4, "Ders Programı", txtDersProgrami, 90);
            AddRow(layout, 5, "Grup", txtGrup);
            AddRow(layout, 6, "Kapasite", nudKapasite);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            var btnKaydet = new Button { Text = "Kaydet", Width = 100, Height = 32 };
            var btnIptal = new Button { Text = "İptal", Width = 100, Height = 32 };
            btnKaydet.Click += (_, _) => SaveAndClose();
            btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
            buttons.Controls.Add(btnKaydet);
            buttons.Controls.Add(btnIptal);

            layout.Controls.Add(buttons, 1, 8);
            Controls.Add(layout);
        }

        private static void AddRow(TableLayoutPanel layout, int row, string label, Control control, int height = 42)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            control.Dock = DockStyle.Fill;
            layout.Controls.Add(lbl, 0, row);
            layout.Controls.Add(control, 1, row);
        }

        private void InitializeComponent()
        {

        }

        private void SaveAndClose()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Kurs adı zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.", "Tarih Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _kurs.Ad = txtAd.Text.Trim();
            _kurs.BaslangicTarihi = dtpBaslangic.Value.Date;
            _kurs.BitisTarihi = dtpBitis.Value.Date;
            _kurs.Egitmen = txtEgitmen.Text.Trim();
            _kurs.DersProgrami = txtDersProgrami.Text.Trim();
            _kurs.Grup = txtGrup.Text.Trim();
            _kurs.Kapasite = Convert.ToInt32(nudKapasite.Value);
            _kurs.AktifMi = true;

            Result = _kurs;
            DialogResult = DialogResult.OK;
        }
    }
}
