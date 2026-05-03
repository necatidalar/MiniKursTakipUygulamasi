IF DB_ID(N'EgitimKursTakip') IS NULL
BEGIN
    CREATE DATABASE EgitimKursTakip;
END
GO

USE EgitimKursTakip;
GO

IF OBJECT_ID(N'dbo.vw_DersTakvimi', N'V') IS NOT NULL DROP VIEW dbo.vw_DersTakvimi;
IF OBJECT_ID(N'dbo.vw_OgrenciBasari', N'V') IS NOT NULL DROP VIEW dbo.vw_OgrenciBasari;
IF OBJECT_ID(N'dbo.vw_OgrenciDevamOranlari', N'V') IS NOT NULL DROP VIEW dbo.vw_OgrenciDevamOranlari;
IF OBJECT_ID(N'dbo.vw_KursKontenjan', N'V') IS NOT NULL DROP VIEW dbo.vw_KursKontenjan;
GO

IF OBJECT_ID(N'dbo.sp_DersSil', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_DersSil;
IF OBJECT_ID(N'dbo.sp_DersKaydet', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_DersKaydet;
GO

IF OBJECT_ID(N'dbo.BasariNotlari', N'U') IS NOT NULL DROP TABLE dbo.BasariNotlari;
IF OBJECT_ID(N'dbo.DevamKayitlari', N'U') IS NOT NULL DROP TABLE dbo.DevamKayitlari;
IF OBJECT_ID(N'dbo.Dersler', N'U') IS NOT NULL DROP TABLE dbo.Dersler;
IF OBJECT_ID(N'dbo.KursKayitlari', N'U') IS NOT NULL DROP TABLE dbo.KursKayitlari;
IF OBJECT_ID(N'dbo.Ogrenciler', N'U') IS NOT NULL DROP TABLE dbo.Ogrenciler;
IF OBJECT_ID(N'dbo.Kurslar', N'U') IS NOT NULL DROP TABLE dbo.Kurslar;
GO

CREATE TABLE dbo.Ogrenciler
(
    OgrenciId INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(80) NOT NULL,
    Soyad NVARCHAR(80) NOT NULL,
    Telefon NVARCHAR(30) NULL,
    Eposta NVARCHAR(120) NULL,
    Notlar NVARCHAR(MAX) NULL,
    AktifMi BIT NOT NULL DEFAULT 1,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Kurslar
(
    KursId INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(150) NOT NULL,
    BaslangicTarihi DATE NOT NULL,
    BitisTarihi DATE NOT NULL,
    Egitmen NVARCHAR(120) NULL,
    DersProgrami NVARCHAR(MAX) NULL,
    Grup NVARCHAR(80) NULL,
    Kapasite INT NOT NULL DEFAULT 20,
    AktifMi BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Kurslar_Kapasite CHECK (Kapasite > 0),
    CONSTRAINT CK_Kurslar_Tarih CHECK (BitisTarihi >= BaslangicTarihi)
);
GO

CREATE TABLE dbo.KursKayitlari
(
    KursKayitId INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciId INT NOT NULL,
    KursId INT NOT NULL,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    AktifMi BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_KursKayitlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId),
    CONSTRAINT FK_KursKayitlari_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId),
    CONSTRAINT UQ_KursKayitlari UNIQUE (OgrenciId, KursId)
);
GO

CREATE TABLE dbo.Dersler
(
    DersId INT IDENTITY(1,1) PRIMARY KEY,
    KursId INT NOT NULL,
    Tarih DATE NOT NULL,
    BaslangicSaati TIME(0) NOT NULL DEFAULT '19:00',
    BitisSaati TIME(0) NOT NULL DEFAULT '21:00',
    Konu NVARCHAR(250) NOT NULL,
    Sinif NVARCHAR(80) NULL,
    Aciklama NVARCHAR(500) NULL,
    CONSTRAINT FK_Dersler_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId),
    CONSTRAINT UQ_Dersler UNIQUE (KursId, Tarih),
    CONSTRAINT CK_Dersler_Saat CHECK (BitisSaati > BaslangicSaati)
);
GO

CREATE TABLE dbo.DevamKayitlari
(
    DevamKayitId INT IDENTITY(1,1) PRIMARY KEY,
    DersId INT NOT NULL,
    OgrenciId INT NOT NULL,
    Durum NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_DevamKayitlari_Dersler FOREIGN KEY (DersId) REFERENCES dbo.Dersler(DersId),
    CONSTRAINT FK_DevamKayitlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId),
    CONSTRAINT CK_DevamKayitlari_Durum CHECK (Durum IN (N'Geldi', N'Gelmedi', N'Mazeretli')),
    CONSTRAINT UQ_DevamKayitlari UNIQUE (DersId, OgrenciId)
);
GO

CREATE TABLE dbo.BasariNotlari
(
    BasariNotId INT IDENTITY(1,1) PRIMARY KEY,
    KursId INT NOT NULL,
    OgrenciId INT NOT NULL,
    Puan DECIMAL(5,2) NOT NULL DEFAULT 0,
    Aciklama NVARCHAR(300) NULL,
    CONSTRAINT FK_BasariNotlari_Kurslar FOREIGN KEY (KursId) REFERENCES dbo.Kurslar(KursId),
    CONSTRAINT FK_BasariNotlari_Ogrenciler FOREIGN KEY (OgrenciId) REFERENCES dbo.Ogrenciler(OgrenciId),
    CONSTRAINT CK_BasariNotlari_Puan CHECK (Puan BETWEEN 0 AND 100),
    CONSTRAINT UQ_BasariNotlari UNIQUE (KursId, OgrenciId)
);
GO

CREATE INDEX IX_Dersler_Tarih ON dbo.Dersler(Tarih);
CREATE INDEX IX_Dersler_Kurs_Tarih ON dbo.Dersler(KursId, Tarih);
CREATE INDEX IX_DevamKayitlari_Ogrenci ON dbo.DevamKayitlari(OgrenciId);
GO

CREATE VIEW dbo.vw_KursKontenjan
AS
SELECT
    k.KursId,
    k.Ad AS KursAdi,
    k.Kapasite,
    COUNT(CASE WHEN kk.AktifMi = 1 THEN 1 END) AS KayitliSayisi,
    k.Kapasite - COUNT(CASE WHEN kk.AktifMi = 1 THEN 1 END) AS BosKontenjan
FROM dbo.Kurslar k
LEFT JOIN dbo.KursKayitlari kk ON kk.KursId = k.KursId
WHERE k.AktifMi = 1
GROUP BY k.KursId, k.Ad, k.Kapasite;
GO

CREATE VIEW dbo.vw_DersTakvimi
AS
SELECT
    d.DersId,
    d.KursId,
    k.Ad AS KursAdi,
    k.Egitmen,
    k.Grup,
    d.Tarih,
    d.BaslangicSaati,
    d.BitisSaati,
    d.Konu,
    d.Sinif,
    d.Aciklama,
    COUNT(dk.DevamKayitId) AS YoklamaGirilen
FROM dbo.Dersler d
INNER JOIN dbo.Kurslar k ON k.KursId = d.KursId
LEFT JOIN dbo.DevamKayitlari dk ON dk.DersId = d.DersId
WHERE k.AktifMi = 1
GROUP BY d.DersId, d.KursId, k.Ad, k.Egitmen, k.Grup, d.Tarih, d.BaslangicSaati, d.BitisSaati, d.Konu, d.Sinif, d.Aciklama;
GO

CREATE VIEW dbo.vw_OgrenciDevamOranlari
AS
SELECT
    o.OgrenciId,
    o.Ad,
    o.Soyad,
    k.KursId,
    k.Ad AS KursAdi,
    COUNT(dk.DevamKayitId) AS ToplamKayit,
    SUM(CASE WHEN dk.Durum = N'Geldi' THEN 1 ELSE 0 END) AS GeldiSayisi,
    CAST(CASE WHEN COUNT(dk.DevamKayitId) = 0 THEN 0 ELSE SUM(CASE WHEN dk.Durum = N'Geldi' THEN 1 ELSE 0 END) * 100.0 / COUNT(dk.DevamKayitId) END AS DECIMAL(5,2)) AS DevamOrani
FROM dbo.Ogrenciler o
INNER JOIN dbo.KursKayitlari kk ON kk.OgrenciId = o.OgrenciId AND kk.AktifMi = 1
INNER JOIN dbo.Kurslar k ON k.KursId = kk.KursId
LEFT JOIN dbo.Dersler d ON d.KursId = k.KursId
LEFT JOIN dbo.DevamKayitlari dk ON dk.DersId = d.DersId AND dk.OgrenciId = o.OgrenciId
WHERE o.AktifMi = 1 AND k.AktifMi = 1
GROUP BY o.OgrenciId, o.Ad, o.Soyad, k.KursId, k.Ad;
GO

CREATE VIEW dbo.vw_OgrenciBasari
AS
SELECT
    o.OgrenciId,
    o.Ad,
    o.Soyad,
    k.KursId,
    k.Ad AS KursAdi,
    bn.Puan,
    CASE
        WHEN bn.Puan IS NULL THEN N'Devam Ediyor'
        WHEN bn.Puan >= 70 THEN N'Başarılı'
        ELSE N'Başarısız'
    END AS BasariDurumu
FROM dbo.Ogrenciler o
INNER JOIN dbo.KursKayitlari kk ON kk.OgrenciId = o.OgrenciId AND kk.AktifMi = 1
INNER JOIN dbo.Kurslar k ON k.KursId = kk.KursId
LEFT JOIN dbo.BasariNotlari bn ON bn.OgrenciId = o.OgrenciId AND bn.KursId = k.KursId
WHERE o.AktifMi = 1 AND k.AktifMi = 1;
GO

CREATE PROCEDURE dbo.sp_DersKaydet
    @DersId INT = NULL,
    @KursId INT,
    @Tarih DATE,
    @BaslangicSaati TIME(0),
    @BitisSaati TIME(0),
    @Konu NVARCHAR(250),
    @Sinif NVARCHAR(80) = NULL,
    @Aciklama NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Dersler WHERE KursId = @KursId AND Tarih = @Tarih AND (@DersId IS NULL OR DersId <> @DersId))
    BEGIN
        RAISERROR(N'Aynı kurs için aynı tarihte ders kaydı zaten var.', 16, 1);
        RETURN;
    END

    IF @DersId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Dersler WHERE DersId = @DersId)
    BEGIN
        INSERT INTO dbo.Dersler (KursId, Tarih, BaslangicSaati, BitisSaati, Konu, Sinif, Aciklama)
        VALUES (@KursId, @Tarih, @BaslangicSaati, @BitisSaati, @Konu, @Sinif, @Aciklama);

        SELECT SCOPE_IDENTITY() AS YeniDersId;
    END
    ELSE
    BEGIN
        UPDATE dbo.Dersler
        SET KursId = @KursId,
            Tarih = @Tarih,
            BaslangicSaati = @BaslangicSaati,
            BitisSaati = @BitisSaati,
            Konu = @Konu,
            Sinif = @Sinif,
            Aciklama = @Aciklama
        WHERE DersId = @DersId;

        SELECT @DersId AS YeniDersId;
    END
END;
GO

CREATE PROCEDURE dbo.sp_DersSil
    @DersId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.DevamKayitlari WHERE DersId = @DersId;
    DELETE FROM dbo.Dersler WHERE DersId = @DersId;
END;
GO
