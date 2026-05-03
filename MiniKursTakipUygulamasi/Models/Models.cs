namespace MiniKursTakipUygulamasi.Models
{
    public enum DevamDurumu
    {
        Geldi = 1,
        Gelmedi = 2,
        Mazeretli = 3
    }

    public enum BasariDurumu
    {
        DevamEdiyor = 1,
        Basarili = 2,
        Basarisiz = 3
    }

    public class Ogrenci
    {
        public int OgrenciId { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public List<int> KursIds { get; set; } = new();
        public string Notlar { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;
    }

    public class Kurs
    {
        public int KursId { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
        public DateTime BitisTarihi { get; set; } = DateTime.Today.AddMonths(2);
        public string Egitmen { get; set; } = string.Empty;
        public string DersProgrami { get; set; } = string.Empty;
        public string Grup { get; set; } = string.Empty;
        public int Kapasite { get; set; } = 20;
        public bool AktifMi { get; set; } = true;
    }

    public class Ders
    {
        public int DersId { get; set; }
        public int KursId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Today;
        public TimeSpan BaslangicSaati { get; set; } = new(19, 0, 0);
        public TimeSpan BitisSaati { get; set; } = new(21, 0, 0);
        public string Konu { get; set; } = string.Empty;
        public string Sinif { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
    }

    public class DevamKaydi
    {
        public int DersId { get; set; }
        public int OgrenciId { get; set; }
        public DevamDurumu Durum { get; set; } = DevamDurumu.Geldi;
    }

    public class BasariNotu
    {
        public int KursId { get; set; }
        public int OgrenciId { get; set; }
        public decimal Puan { get; set; }
        public string Aciklama { get; set; } = string.Empty;
    }

    public class UygulamaVerisi
    {
        public List<Ogrenci> Ogrenciler { get; set; } = new();
        public List<Kurs> Kurslar { get; set; } = new();
        public List<Ders> Dersler { get; set; } = new();
        public List<DevamKaydi> DevamKayitlari { get; set; } = new();
        public List<BasariNotu> BasariNotlari { get; set; } = new();
    }
}
