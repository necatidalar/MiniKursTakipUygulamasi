using Microsoft.Data.SqlClient;
using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.DAL
{
    public class SqlServerKursTakipRepository : IKursTakipRepository
    {
        private readonly string _connectionString;
        private readonly string _databaseName;

        public string Description { get; }

        public SqlServerKursTakipRepository(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
            {
                builder.InitialCatalog = "EgitimKursTakip";
            }

            _databaseName = builder.InitialCatalog;
            _connectionString = builder.ConnectionString;
            Description = $"SQL Server / {_databaseName}";
        }

        public UygulamaVerisi Load()
        {
            EnsureDatabaseAndSchema();

            var veri = new UygulamaVerisi();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using (var cmd = new SqlCommand("SELECT OgrenciId, Ad, Soyad, Telefon, Eposta, Notlar, AktifMi FROM dbo.Ogrenciler", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    veri.Ogrenciler.Add(new Ogrenci
                    {
                        OgrenciId = reader.GetInt32(0),
                        Ad = ReadString(reader, 1),
                        Soyad = ReadString(reader, 2),
                        Telefon = ReadString(reader, 3),
                        Eposta = ReadString(reader, 4),
                        Notlar = ReadString(reader, 5),
                        AktifMi = reader.GetBoolean(6)
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT KursId, Ad, BaslangicTarihi, BitisTarihi, Egitmen, DersProgrami, Grup, Kapasite, AktifMi FROM dbo.Kurslar", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    veri.Kurslar.Add(new Kurs
                    {
                        KursId = reader.GetInt32(0),
                        Ad = ReadString(reader, 1),
                        BaslangicTarihi = reader.GetDateTime(2),
                        BitisTarihi = reader.GetDateTime(3),
                        Egitmen = ReadString(reader, 4),
                        DersProgrami = ReadString(reader, 5),
                        Grup = ReadString(reader, 6),
                        Kapasite = reader.GetInt32(7),
                        AktifMi = reader.GetBoolean(8)
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT OgrenciId, KursId FROM dbo.KursKayitlari WHERE AktifMi = 1", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var ogrenci = veri.Ogrenciler.FirstOrDefault(x => x.OgrenciId == reader.GetInt32(0));
                    if (ogrenci != null)
                    {
                        ogrenci.KursIds.Add(reader.GetInt32(1));
                    }
                }
            }

            using (var cmd = new SqlCommand("SELECT DersId, KursId, Tarih, BaslangicSaati, BitisSaati, Konu, Sinif, Aciklama FROM dbo.Dersler", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    veri.Dersler.Add(new Ders
                    {
                        DersId = reader.GetInt32(0),
                        KursId = reader.GetInt32(1),
                        Tarih = reader.GetDateTime(2),
                        BaslangicSaati = reader.IsDBNull(3) ? new TimeSpan(19, 0, 0) : reader.GetTimeSpan(3),
                        BitisSaati = reader.IsDBNull(4) ? new TimeSpan(21, 0, 0) : reader.GetTimeSpan(4),
                        Konu = ReadString(reader, 5),
                        Sinif = ReadString(reader, 6),
                        Aciklama = ReadString(reader, 7)
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT DersId, OgrenciId, Durum FROM dbo.DevamKayitlari", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var durumText = ReadString(reader, 2);
                    veri.DevamKayitlari.Add(new DevamKaydi
                    {
                        DersId = reader.GetInt32(0),
                        OgrenciId = reader.GetInt32(1),
                        Durum = Enum.TryParse<DevamDurumu>(durumText, out var durum) ? durum : DevamDurumu.Geldi
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT KursId, OgrenciId, Puan, Aciklama FROM dbo.BasariNotlari", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    veri.BasariNotlari.Add(new BasariNotu
                    {
                        KursId = reader.GetInt32(0),
                        OgrenciId = reader.GetInt32(1),
                        Puan = reader.GetDecimal(2),
                        Aciklama = ReadString(reader, 3)
                    });
                }
            }

            return veri;
        }

        public void Save(UygulamaVerisi veri)
        {
            EnsureDatabaseAndSchema();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                Execute(connection, transaction, "DELETE FROM dbo.DevamKayitlari");
                Execute(connection, transaction, "DELETE FROM dbo.BasariNotlari");
                Execute(connection, transaction, "DELETE FROM dbo.Dersler");
                Execute(connection, transaction, "DELETE FROM dbo.KursKayitlari");
                Execute(connection, transaction, "DELETE FROM dbo.Ogrenciler");
                Execute(connection, transaction, "DELETE FROM dbo.Kurslar");

                if (veri.Ogrenciler.Count > 0)
                {
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Ogrenciler ON");
                    foreach (var ogrenci in veri.Ogrenciler.OrderBy(x => x.OgrenciId))
                    {
                        Execute(connection, transaction,
                            "INSERT INTO dbo.Ogrenciler (OgrenciId, Ad, Soyad, Telefon, Eposta, Notlar, AktifMi) VALUES (@id, @ad, @soyad, @telefon, @eposta, @notlar, @aktif)",
                            P("@id", ogrenci.OgrenciId), P("@ad", ogrenci.Ad), P("@soyad", ogrenci.Soyad), P("@telefon", ogrenci.Telefon), P("@eposta", ogrenci.Eposta), P("@notlar", ogrenci.Notlar), P("@aktif", ogrenci.AktifMi));
                    }
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Ogrenciler OFF");
                }

                if (veri.Kurslar.Count > 0)
                {
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Kurslar ON");
                    foreach (var kurs in veri.Kurslar.OrderBy(x => x.KursId))
                    {
                        Execute(connection, transaction,
                            "INSERT INTO dbo.Kurslar (KursId, Ad, BaslangicTarihi, BitisTarihi, Egitmen, DersProgrami, Grup, Kapasite, AktifMi) VALUES (@id, @ad, @baslangic, @bitis, @egitmen, @program, @grup, @kapasite, @aktif)",
                            P("@id", kurs.KursId), P("@ad", kurs.Ad), P("@baslangic", kurs.BaslangicTarihi.Date), P("@bitis", kurs.BitisTarihi.Date), P("@egitmen", kurs.Egitmen), P("@program", kurs.DersProgrami), P("@grup", kurs.Grup), P("@kapasite", kurs.Kapasite), P("@aktif", kurs.AktifMi));
                    }
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Kurslar OFF");
                }

                foreach (var ogrenci in veri.Ogrenciler.OrderBy(x => x.OgrenciId))
                {
                    foreach (var kursId in ogrenci.KursIds.Distinct().OrderBy(x => x))
                    {
                        Execute(connection, transaction,
                            "INSERT INTO dbo.KursKayitlari (OgrenciId, KursId, AktifMi) VALUES (@ogrenciId, @kursId, 1)",
                            P("@ogrenciId", ogrenci.OgrenciId), P("@kursId", kursId));
                    }
                }

                if (veri.Dersler.Count > 0)
                {
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Dersler ON");
                    foreach (var ders in veri.Dersler.OrderBy(x => x.DersId))
                    {
                        Execute(connection, transaction,
                            "INSERT INTO dbo.Dersler (DersId, KursId, Tarih, BaslangicSaati, BitisSaati, Konu, Sinif, Aciklama) VALUES (@id, @kursId, @tarih, @baslangic, @bitis, @konu, @sinif, @aciklama)",
                            P("@id", ders.DersId), P("@kursId", ders.KursId), P("@tarih", ders.Tarih.Date), P("@baslangic", ders.BaslangicSaati), P("@bitis", ders.BitisSaati), P("@konu", ders.Konu), P("@sinif", ders.Sinif), P("@aciklama", ders.Aciklama));
                    }
                    Execute(connection, transaction, "SET IDENTITY_INSERT dbo.Dersler OFF");
                }

                foreach (var kayit in veri.DevamKayitlari)
                {
                    Execute(connection, transaction,
                        "INSERT INTO dbo.DevamKayitlari (DersId, OgrenciId, Durum) VALUES (@dersId, @ogrenciId, @durum)",
                        P("@dersId", kayit.DersId), P("@ogrenciId", kayit.OgrenciId), P("@durum", kayit.Durum.ToString()));
                }

                foreach (var not in veri.BasariNotlari)
                {
                    Execute(connection, transaction,
                        "INSERT INTO dbo.BasariNotlari (KursId, OgrenciId, Puan, Aciklama) VALUES (@kursId, @ogrenciId, @puan, @aciklama)",
                        P("@kursId", not.KursId), P("@ogrenciId", not.OgrenciId), P("@puan", not.Puan), P("@aciklama", not.Aciklama));
                }

                transaction.Commit();
            }
            catch
            {
                try
                {
                    Execute(connection, transaction, "IF OBJECTPROPERTY(OBJECT_ID('dbo.Ogrenciler'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Ogrenciler OFF");
                    Execute(connection, transaction, "IF OBJECTPROPERTY(OBJECT_ID('dbo.Kurslar'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Kurslar OFF");
                    Execute(connection, transaction, "IF OBJECTPROPERTY(OBJECT_ID('dbo.Dersler'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Dersler OFF");
                }
                catch
                {
                    // Rollback öncesi identity insert kapatma denemesi başarısız olsa bile asıl hatayı koru.
                }

                transaction.Rollback();
                throw;
            }
        }

        private void EnsureDatabaseAndSchema()
        {
            EnsureDatabase();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            Execute(connection, null, SchemaSql);
        }

        private void EnsureDatabase()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString)
            {
                InitialCatalog = "master"
            };

            using var connection = new SqlConnection(builder.ConnectionString);
            connection.Open();

            var databaseName = QuoteName(_databaseName);
            using var command = new SqlCommand($"IF DB_ID(N'{_databaseName.Replace("'", "''")}') IS NULL CREATE DATABASE {databaseName};", connection);
            command.ExecuteNonQuery();
        }

        private static string QuoteName(string identifier)
        {
            return "[" + identifier.Replace("]", "]]" ) + "]";
        }

        private static string ReadString(SqlDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        private static SqlParameter P(string name, object? value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        private static void Execute(SqlConnection connection, SqlTransaction? transaction, string sql, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }
            command.ExecuteNonQuery();
        }

        private const string SchemaSql = @"
IF OBJECT_ID(N'dbo.Ogrenciler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ogrenciler
    (
        OgrenciId INT IDENTITY(1,1) PRIMARY KEY,
        Ad NVARCHAR(80) NOT NULL,
        Soyad NVARCHAR(80) NOT NULL,
        Telefon NVARCHAR(30) NULL,
        Eposta NVARCHAR(120) NULL,
        Notlar NVARCHAR(MAX) NULL,
        AktifMi BIT NOT NULL CONSTRAINT DF_Ogrenciler_AktifMi DEFAULT 1,
        KayitTarihi DATETIME2 NOT NULL CONSTRAINT DF_Ogrenciler_KayitTarihi DEFAULT SYSDATETIME()
    );
END;

IF OBJECT_ID(N'dbo.Kurslar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kurslar
    (
        KursId INT IDENTITY(1,1) PRIMARY KEY,
        Ad NVARCHAR(150) NOT NULL,
        BaslangicTarihi DATE NOT NULL,
        BitisTarihi DATE NOT NULL,
        Egitmen NVARCHAR(120) NULL,
        DersProgrami NVARCHAR(MAX) NULL,
        Grup NVARCHAR(80) NULL,
        Kapasite INT NOT NULL CONSTRAINT DF_Kurslar_Kapasite DEFAULT 20,
        AktifMi BIT NOT NULL CONSTRAINT DF_Kurslar_AktifMi DEFAULT 1
    );
END;

IF COL_LENGTH('dbo.Ogrenciler', 'AktifMi') IS NULL ALTER TABLE dbo.Ogrenciler ADD AktifMi BIT NOT NULL CONSTRAINT DF_Ogrenciler_AktifMi2 DEFAULT 1;
IF COL_LENGTH('dbo.Kurslar', 'Grup') IS NULL ALTER TABLE dbo.Kurslar ADD Grup NVARCHAR(80) NULL;
IF COL_LENGTH('dbo.Kurslar', 'AktifMi') IS NULL ALTER TABLE dbo.Kurslar ADD AktifMi BIT NOT NULL CONSTRAINT DF_Kurslar_AktifMi2 DEFAULT 1;

IF OBJECT_ID(N'dbo.KursKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KursKayitlari
    (
        KursKayitId INT IDENTITY(1,1) PRIMARY KEY,
        OgrenciId INT NOT NULL,
        KursId INT NOT NULL,
        KayitTarihi DATETIME2 NOT NULL CONSTRAINT DF_KursKayitlari_KayitTarihi DEFAULT SYSDATETIME(),
        AktifMi BIT NOT NULL CONSTRAINT DF_KursKayitlari_AktifMi DEFAULT 1,
        CONSTRAINT FK_KursKayitlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId),
        CONSTRAINT FK_KursKayitlari_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId)
    );
END;

IF COL_LENGTH('dbo.KursKayitlari', 'AktifMi') IS NULL ALTER TABLE dbo.KursKayitlari ADD AktifMi BIT NOT NULL CONSTRAINT DF_KursKayitlari_AktifMi2 DEFAULT 1;

IF OBJECT_ID(N'dbo.Dersler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Dersler
    (
        DersId INT IDENTITY(1,1) PRIMARY KEY,
        KursId INT NOT NULL,
        Tarih DATE NOT NULL,
        BaslangicSaati TIME(0) NOT NULL CONSTRAINT DF_Dersler_BaslangicSaati DEFAULT '19:00',
        BitisSaati TIME(0) NOT NULL CONSTRAINT DF_Dersler_BitisSaati DEFAULT '21:00',
        Konu NVARCHAR(250) NOT NULL,
        Sinif NVARCHAR(80) NULL,
        Aciklama NVARCHAR(500) NULL,
        CONSTRAINT FK_Dersler_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId)
    );
END;

IF COL_LENGTH('dbo.Dersler', 'BaslangicSaati') IS NULL ALTER TABLE dbo.Dersler ADD BaslangicSaati TIME(0) NOT NULL CONSTRAINT DF_Dersler_BaslangicSaati2 DEFAULT '19:00';
IF COL_LENGTH('dbo.Dersler', 'BitisSaati') IS NULL ALTER TABLE dbo.Dersler ADD BitisSaati TIME(0) NOT NULL CONSTRAINT DF_Dersler_BitisSaati2 DEFAULT '21:00';
IF COL_LENGTH('dbo.Dersler', 'Sinif') IS NULL ALTER TABLE dbo.Dersler ADD Sinif NVARCHAR(80) NULL;
IF COL_LENGTH('dbo.Dersler', 'Aciklama') IS NULL ALTER TABLE dbo.Dersler ADD Aciklama NVARCHAR(500) NULL;

IF OBJECT_ID(N'dbo.DevamKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DevamKayitlari
    (
        DevamKayitId INT IDENTITY(1,1) PRIMARY KEY,
        DersId INT NOT NULL,
        OgrenciId INT NOT NULL,
        Durum NVARCHAR(20) NOT NULL,
        CONSTRAINT FK_DevamKayitlari_Dersler FOREIGN KEY (DersId) REFERENCES dbo.Dersler(DersId),
        CONSTRAINT FK_DevamKayitlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId)
    );
END;

IF OBJECT_ID(N'dbo.BasariNotlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BasariNotlari
    (
        BasariNotId INT IDENTITY(1,1) PRIMARY KEY,
        KursId INT NOT NULL,
        OgrenciId INT NOT NULL,
        Puan DECIMAL(5,2) NOT NULL CONSTRAINT DF_BasariNotlari_Puan DEFAULT 0,
        Aciklama NVARCHAR(300) NULL,
        CONSTRAINT FK_BasariNotlari_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId),
        CONSTRAINT FK_BasariNotlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId)
    );
END;
";
    }
}
