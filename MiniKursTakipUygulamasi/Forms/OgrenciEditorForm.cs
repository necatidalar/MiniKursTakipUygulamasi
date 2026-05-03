using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.Forms
{
    public class OgrenciEditorForm : Form
    {
        private readonly TextBox txtAd = new();
        private readonly TextBox txtSoyad = new();
        private readonly TextBox txtTelefon = new();
        private readonly TextBox txtEposta = new();
        private readonly TextBox txtNotlar = new();
        private readonly CheckedListBox clbKurslar = new();
        private readonly Ogrenci _ogrenci;

        public Ogrenci Result { get; private set; }

        public OgrenciEditorForm(Ogrenci ogrenci, IEnumerable<Kurs> kurslar)
        {
            _ogrenci = ogrenci;
            Result = ogrenci;

            Text = ogrenci.OgrenciId == 0 ? "Yeni Öğrenci" : "Öğrenci Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            Width = 560;
            Height = 590;
            MinimumSize = new Size(520, 560);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 8
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtAd.Text = ogrenci.Ad;
            txtSoyad.Text = ogrenci.Soyad;
            txtTelefon.Text = ogrenci.Telefon;
            txtEposta.Text = ogrenci.Eposta;
            txtNotlar.Text = ogrenci.Notlar;
            txtNotlar.Multiline = true;
            txtNotlar.ScrollBars = ScrollBars.Vertical;
            txtNotlar.Height = 90;

            clbKurslar.CheckOnClick = true;
            clbKurslar.Height = 140;
            foreach (var kurs in kurslar.Where(x => x.AktifMi).OrderBy(x => x.Ad))
            {
                var item = new KursSecimItem(kurs.KursId, kurs.Ad, kurs.Kapasite);
                clbKurslar.Items.Add(item, ogrenci.KursIds.Contains(kurs.KursId));
            }

            AddRow(layout, 0, "Ad", txtAd);
            AddRow(layout, 1, "Soyad", txtSoyad);
            AddRow(layout, 2, "Telefon", txtTelefon);
            AddRow(layout, 3, "E-posta", txtEposta);
            AddRow(layout, 4, "Kurs Kayıtları", clbKurslar);
            AddRow(layout, 5, "Notlar", txtNotlar);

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

            layout.Controls.Add(buttons, 1, 7);
            Controls.Add(layout);
        }

        private static void AddRow(TableLayoutPanel layout, int row, string label, Control control)
        {
            layout.RowStyles.Add(new RowStyle(row == 4 || row == 5 ? SizeType.Absolute : SizeType.AutoSize, row == 4 ? 150 : row == 5 ? 110 : 42));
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
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve soyad zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _ogrenci.Ad = txtAd.Text.Trim();
            _ogrenci.Soyad = txtSoyad.Text.Trim();
            _ogrenci.Telefon = txtTelefon.Text.Trim();
            _ogrenci.Eposta = txtEposta.Text.Trim();
            _ogrenci.Notlar = txtNotlar.Text.Trim();
            _ogrenci.KursIds = clbKurslar.CheckedItems.Cast<KursSecimItem>().Select(x => x.KursId).ToList();
            _ogrenci.AktifMi = true;

            Result = _ogrenci;
            DialogResult = DialogResult.OK;
        }

        private sealed class KursSecimItem
        {
            public int KursId { get; }
            private string Ad { get; }
            private int Kapasite { get; }

            public KursSecimItem(int kursId, string ad, int kapasite)
            {
                KursId = kursId;
                Ad = ad;
                Kapasite = kapasite;
            }

            public override string ToString() => $"{Ad}  | Kapasite: {Kapasite}";
        }
    }
}
