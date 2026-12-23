-- HRYS veritabanı kurulum betiği
-- Tabloları oluşturur ve uygulamayı denemek için ÖRNEK veriler ekler.
-- Tüm kişiler ve TC numaraları uydurmadır.

IF DB_ID(N'HRYS') IS NULL
    CREATE DATABASE HRYS COLLATE Turkish_CI_AS;
GO
USE HRYS;
GO

CREATE TABLE dbo.roller (
    Id int NOT NULL PRIMARY KEY,
    Ad nvarchar(50) NOT NULL
);
CREATE TABLE dbo.[kan_grupları] (
    Id int NOT NULL PRIMARY KEY,
    Ad nvarchar(10) NOT NULL
);
CREATE TABLE dbo.hastaneler (
    Id int NOT NULL PRIMARY KEY,
    Ad nvarchar(50) NOT NULL,
    Adres nvarchar(100) NOT NULL
);
CREATE TABLE dbo.poliklinikler (
    Id int NOT NULL PRIMARY KEY,
    Ad nvarchar(80) NOT NULL
);
CREATE TABLE dbo.doktorlar (
    Id int NOT NULL PRIMARY KEY,
    AdSoyad nvarchar(50) NOT NULL,
    TC nvarchar(11) NOT NULL CONSTRAINT IX_doktorlar UNIQUE,
    PoliklinikId int NOT NULL CONSTRAINT FK_doktorlar_poliklinikler REFERENCES dbo.poliklinikler(Id),
    HastaneId int NOT NULL CONSTRAINT FK_doktorlar_hastaneler REFERENCES dbo.hastaneler(Id)
);
CREATE TABLE dbo.hastalar (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AdSoyad nvarchar(50) NOT NULL,
    TC nvarchar(11) NOT NULL CONSTRAINT IX_hastalar UNIQUE,
    [DoğumTarihi] date NOT NULL,
    KanGrubuId int NOT NULL CONSTRAINT [FK_hastalar_kan_grupları] REFERENCES dbo.[kan_grupları](Id)
);
CREATE TABLE dbo.kullanicilar (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Kullanıcı_Adı] nvarchar(50) NOT NULL,
    Ad nvarchar(50) NOT NULL,
    Parola nvarchar(50) NOT NULL,
    RolId int NOT NULL CONSTRAINT FK_kullanicilar_roller REFERENCES dbo.roller(Id)
);
CREATE TABLE dbo.randevular (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HastaId int NOT NULL CONSTRAINT FK_randevular_hastalar REFERENCES dbo.hastalar(Id),
    HastaneId int NULL CONSTRAINT FK_randevular_hastaneler REFERENCES dbo.hastaneler(Id),
    DoktorId int NOT NULL CONSTRAINT FK_randevular_doktorlar REFERENCES dbo.doktorlar(Id),
    RandevuTarihi smalldatetime NOT NULL
);
CREATE TABLE dbo.muayenekayit (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RandevuId int NOT NULL CONSTRAINT FK_muayenekayit_randevular REFERENCES dbo.randevular(Id),
    [Tanı] nvarchar(50) NULL
);
CREATE TABLE dbo.receteler (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [MuayeneKayıtId] int NOT NULL CONSTRAINT FK_receteler_muayenekayit REFERENCES dbo.muayenekayit(Id),
    Tedavi nvarchar(50) NULL
);
GO

-- Doktorun verilen tarih ve saatte müsait olup olmadığını döndürür (1 = müsait)
CREATE FUNCTION dbo.fn_DoktorMusaitMi
(
    @DoktorId int,
    @TarihSaat datetime
)
RETURNS bit
AS
BEGIN
    DECLARE @Uygun bit = 1;

    IF EXISTS (
        SELECT 1
        FROM dbo.randevular
        WHERE DoktorId = @DoktorId
          AND RandevuTarihi = @TarihSaat
    )
        SET @Uygun = 0;

    RETURN @Uygun;
END;
GO

-- Randevuları doktor, hasta ve poliklinik adlarıyla listeler
CREATE VIEW dbo.DoktorBazli
AS
SELECT d.AdSoyad AS Doktor, r.RandevuTarihi, h.AdSoyad AS Hasta, p.Ad AS Poliklinik
FROM dbo.randevular r
    INNER JOIN dbo.doktorlar d ON r.DoktorId = d.Id
    INNER JOIN dbo.hastalar h ON r.HastaId = h.Id
    INNER JOIN dbo.poliklinikler p ON d.PoliklinikId = p.Id;
GO

-- Uygulama rol numaralarını sabit kullanır: 1 = doktor, 2 = hasta, 3 = sekreter
INSERT INTO dbo.roller (Id, Ad) VALUES (1, N'Doktor'), (2, N'Hasta'), (3, N'Sekreter');

INSERT INTO dbo.[kan_grupları] (Id, Ad) VALUES
    (1, N'A Rh+'), (2, N'A Rh-'), (3, N'B Rh+'), (4, N'B Rh-'),
    (5, N'AB Rh+'), (6, N'AB Rh-'), (7, N'0 Rh+'), (8, N'0 Rh-');

INSERT INTO dbo.hastaneler (Id, Ad, Adres) VALUES
    (1, N'Örnek Şehir Hastanesi', N'Ankara'),
    (2, N'Örnek Devlet Hastanesi', N'Ankara');

INSERT INTO dbo.poliklinikler (Id, Ad) VALUES (1, N'Kardiyoloji'), (2, N'Göz Hastalıkları');

INSERT INTO dbo.doktorlar (Id, AdSoyad, TC, PoliklinikId, HastaneId) VALUES
    (1, N'Örnek Doktor Bir', N'00000000001', 1, 1),
    (2, N'Örnek Doktor İki', N'00000000002', 2, 2);

INSERT INTO dbo.hastalar (AdSoyad, TC, [DoğumTarihi], KanGrubuId) VALUES
    (N'Örnek Hasta Bir', N'00000000011', '19900115', 1),
    (N'Örnek Hasta İki', N'00000000012', '20010620', 7);

-- Doktor ve hasta kullanıcılarında Ad alanı, doktorlar veya hastalar tablosundaki AdSoyad ile aynı olmalıdır.
-- Örnek kullanıcıların parolası: demo123
INSERT INTO dbo.kullanicilar ([Kullanıcı_Adı], Ad, Parola, RolId) VALUES
    (N'doktor', N'Örnek Doktor Bir', N'62cc2d8b4bf2d8728120d052163a77df', 1),
    (N'hasta', N'Örnek Hasta Bir', N'62cc2d8b4bf2d8728120d052163a77df', 2),
    (N'sekreter', N'Örnek Sekreter', N'62cc2d8b4bf2d8728120d052163a77df', 3);

INSERT INTO dbo.randevular (HastaId, HastaneId, DoktorId, RandevuTarihi) VALUES
    (1, 1, 1, '20260105 10:00'),
    (2, 1, 1, '20260106 11:30');
GO
