using MiniKursTakipUygulamasi.DAL;
using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.BLL
{
    public class KursTakipService
    {
        private readonly IKursTakipRepository _repository;

        public UygulamaVerisi Veri { get; private set; } = new();

        public string DataFile
        {
            get
            {
                if (_repository is SqlServerKursTakipRepository sqlRepository)
                {
                    return sqlRepository.Description;
                }

                if (_repository is JsonKursTakipRepository jsonRepository)
                {
                    return jsonRepository.DataFile;
                }

                return _repository.GetType().Name;
            }
        }

        public KursTakipService(IKursTakipRepository repository)
        {
            _repository = repository;
        }

        public void Load()
        {
            Veri = _repository.Load();

            // SQL veritabanı ilk kez oluşturulduysa uygulama boş açılmasın diye örnek verileri ekle.
            if (!Veri.Ogrenciler.Any() && !Veri.Kurslar.Any() && !Veri.Dersler.Any())
            {
                Seed();
                Save();
            }
        }

        public void Save()
        {
            _repository.Save(Veri);
        }

        public int NextOgrenciId() => Veri.Ogrenciler.Count == 0 ? 1 : Veri.Ogrenciler.Max(x => x.OgrenciId) + 1;
        public int NextKursId() => Veri.Kurslar.Count == 0 ? 1 : Veri.Kurslar.Max(x => x.KursId) + 1;
        public int NextDersId() => Veri.Dersler.Count == 0 ? 1 : Veri.Dersler.Max(x => x.DersId) + 1;

        public string KursAdi(int kursId)
        {
            return Veri.Kurslar.FirstOrDefault(x => x.KursId == kursId)?.Ad ?? "-";
        }

        public int KursKayitSayisi(int kursId)
        {
            return Veri.Ogrenciler.Count(x => x.AktifMi && x.KursIds.Contains(kursId));
        }

        public int BosKontenjan(int kursId)
        {
            var kurs = Veri.Kurslar.FirstOrDefault(x => x.KursId == kursId);
            if (kurs == null) return 0;
            return Math.Max(0, kurs.Kapasite - KursKayitSayisi(kursId));
        }

        public bool KursKontenjaniMusait(int kursId, int ogrenciId = 0)
        {
            var kurs = Veri.Kurslar.FirstOrDefault(x => x.KursId == kursId && x.AktifMi);
            if (kurs == null) return false;

            var kayitli = Veri.Ogrenciler.Count(x => x.AktifMi && x.OgrenciId != ogrenciId && x.KursIds.Contains(kursId));
            return kayitli < kurs.Kapasite;
        }

        public decimal DevamOrani(int ogrenciId, int? kursId = null)
        {
            var ogrenci = Veri.Ogrenciler.FirstOrDefault(x => x.OgrenciId == ogrenciId);
            if (ogrenci == null) return 0;

            var dersIds = kursId.HasValue
                ? Veri.Dersler.Where(d => d.KursId == kursId.Value).Select(d => d.DersId).ToList()
                : Veri.Dersler.Where(d => ogrenci.KursIds.Contains(d.KursId)).Select(d => d.DersId).ToList();

            if (kursId.HasValue && !ogrenci.KursIds.Contains(kursId.Value)) return 0;

            var kayitlar = Veri.DevamKayitlari
                .Where(x => x.OgrenciId == ogrenciId && dersIds.Contains(x.DersId))
                .ToList();

            if (kayitlar.Count == 0) return 0;

            var geldi = kayitlar.Count(x => x.Durum == DevamDurumu.Geldi);
            return Math.Round((decimal)geldi * 100 / kayitlar.Count, 2);
        }

        public decimal OrtalamaPuan(int ogrenciId, int? kursId = null)
        {
            var notlar = Veri.BasariNotlari
                .Where(x => x.OgrenciId == ogrenciId && (!kursId.HasValue || x.KursId == kursId.Value))
                .ToList();

            if (notlar.Count == 0) return 0;
            return Math.Round(notlar.Average(x => x.Puan), 2);
        }

        public BasariDurumu BasariDurumuGetir(int ogrenciId, int? kursId = null)
        {
            var ortalama = OrtalamaPuan(ogrenciId, kursId);
            if (ortalama == 0) return BasariDurumu.DevamEdiyor;
            return ortalama >= 70 ? BasariDurumu.Basarili : BasariDurumu.Basarisiz;
        }

        public Ders DersBulVeyaOlustur(int kursId, DateTime tarih, string konu)
        {
            var gun = tarih.Date;
            var ders = Veri.Dersler.FirstOrDefault(x => x.KursId == kursId && x.Tarih.Date == gun);
            if (ders == null)
            {
                ders = new Ders
                {
                    DersId = NextDersId(),
                    KursId = kursId,
                    Tarih = gun,
                    Konu = konu,
                    BaslangicSaati = new TimeSpan(19, 0, 0),
                    BitisSaati = new TimeSpan(21, 0, 0)
                };
                Veri.Dersler.Add(ders);
            }
            else
            {
                ders.Konu = konu;
            }

            return ders;
        }

        public bool DersTakvimindeCakisiyor(Ders ders)
        {
            return Veri.Dersler.Any(x => x.DersId != ders.DersId
                && x.KursId == ders.KursId
                && x.Tarih.Date == ders.Tarih.Date);
        }

        public void DersKaydet(Ders ders)
        {
            var mevcut = Veri.Dersler.FirstOrDefault(x => x.DersId == ders.DersId);
            if (mevcut == null)
            {
                ders.DersId = ders.DersId == 0 ? NextDersId() : ders.DersId;
                ders.Tarih = ders.Tarih.Date;
                Veri.Dersler.Add(ders);
                return;
            }

            mevcut.KursId = ders.KursId;
            mevcut.Tarih = ders.Tarih.Date;
            mevcut.BaslangicSaati = ders.BaslangicSaati;
            mevcut.BitisSaati = ders.BitisSaati;
            mevcut.Konu = ders.Konu;
            mevcut.Sinif = ders.Sinif;
            mevcut.Aciklama = ders.Aciklama;
        }

        public void DersSil(int dersId)
        {
            Veri.DevamKayitlari.RemoveAll(x => x.DersId == dersId);
            Veri.Dersler.RemoveAll(x => x.DersId == dersId);
        }

        private void Seed()
        {
            Veri = new UygulamaVerisi();

            var yazilim = new Kurs
            {
                KursId = 1,
                Ad = "C# ile Yazılım Geliştirme",
                BaslangicTarihi = DateTime.Today.AddDays(-10),
                BitisTarihi = DateTime.Today.AddMonths(2),
                Egitmen = "Ayşe Demir",
                DersProgrami = "Pazartesi / Çarşamba 19:00-21:00",
                Grup = "A Grubu",
                Kapasite = 15
            };

            var ingilizce = new Kurs
            {
                KursId = 2,
                Ad = "Temel İngilizce",
                BaslangicTarihi = DateTime.Today.AddDays(-5),
                BitisTarihi = DateTime.Today.AddMonths(3),
                Egitmen = "Mehmet Kaya",
                DersProgrami = "Salı / Perşembe 18:30-20:00",
                Grup = "B Grubu",
                Kapasite = 20
            };

            Veri.Kurslar.AddRange(new[] { yazilim, ingilizce });

            Veri.Ogrenciler.AddRange(new[]
            {
                new Ogrenci { OgrenciId = 1, Ad = "Zeynep", Soyad = "Yılmaz", Telefon = "0555 111 22 33", Eposta = "zeynep@example.com", KursIds = new List<int> { 1 }, Notlar = "Düzenli katılım sağlıyor." },
                new Ogrenci { OgrenciId = 2, Ad = "Emir", Soyad = "Aydın", Telefon = "0555 222 33 44", Eposta = "emir@example.com", KursIds = new List<int> { 1, 2 }, Notlar = "Ek çalışma önerildi." },
                new Ogrenci { OgrenciId = 3, Ad = "Elif", Soyad = "Şahin", Telefon = "0555 333 44 55", Eposta = "elif@example.com", KursIds = new List<int> { 2 }, Notlar = "Konuşma pratiği iyi." }
            });

            Veri.Dersler.AddRange(new[]
            {
                new Ders { DersId = 1, KursId = 1, Tarih = DateTime.Today.AddDays(-7), BaslangicSaati = new TimeSpan(19, 0, 0), BitisSaati = new TimeSpan(21, 0, 0), Konu = "Giriş ve değişkenler", Sinif = "Lab 1", Aciklama = "Tanışma ve kurulum" },
                new Ders { DersId = 2, KursId = 1, Tarih = DateTime.Today.AddDays(-5), BaslangicSaati = new TimeSpan(19, 0, 0), BitisSaati = new TimeSpan(21, 0, 0), Konu = "Koşullar ve döngüler", Sinif = "Lab 1", Aciklama = "Uygulamalı ders" },
                new Ders { DersId = 3, KursId = 2, Tarih = DateTime.Today.AddDays(-4), BaslangicSaati = new TimeSpan(18, 30, 0), BitisSaati = new TimeSpan(20, 0, 0), Konu = "Basic greetings", Sinif = "Sınıf B", Aciklama = "Konuşma pratiği" },
                new Ders { DersId = 4, KursId = 1, Tarih = DateTime.Today.AddDays(2), BaslangicSaati = new TimeSpan(19, 0, 0), BitisSaati = new TimeSpan(21, 0, 0), Konu = "Metotlar", Sinif = "Lab 1", Aciklama = "Gelecek ders" },
                new Ders { DersId = 5, KursId = 2, Tarih = DateTime.Today.AddDays(3), BaslangicSaati = new TimeSpan(18, 30, 0), BitisSaati = new TimeSpan(20, 0, 0), Konu = "Daily routines", Sinif = "Sınıf B", Aciklama = "Gelecek ders" }
            });

            Veri.DevamKayitlari.AddRange(new[]
            {
                new DevamKaydi { DersId = 1, OgrenciId = 1, Durum = DevamDurumu.Geldi },
                new DevamKaydi { DersId = 1, OgrenciId = 2, Durum = DevamDurumu.Gelmedi },
                new DevamKaydi { DersId = 2, OgrenciId = 1, Durum = DevamDurumu.Geldi },
                new DevamKaydi { DersId = 2, OgrenciId = 2, Durum = DevamDurumu.Mazeretli },
                new DevamKaydi { DersId = 3, OgrenciId = 2, Durum = DevamDurumu.Geldi },
                new DevamKaydi { DersId = 3, OgrenciId = 3, Durum = DevamDurumu.Geldi }
            });

            Veri.BasariNotlari.AddRange(new[]
            {
                new BasariNotu { KursId = 1, OgrenciId = 1, Puan = 88, Aciklama = "Ödevler başarılı" },
                new BasariNotu { KursId = 1, OgrenciId = 2, Puan = 62, Aciklama = "Tekrar gerekli" },
                new BasariNotu { KursId = 2, OgrenciId = 2, Puan = 75, Aciklama = "İyi" },
                new BasariNotu { KursId = 2, OgrenciId = 3, Puan = 91, Aciklama = "Çok iyi" }
            });
        }
    }
}
