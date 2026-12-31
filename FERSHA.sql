-- Fersha Restoran veritabanı: tablolar, görünümler, saklı yordamlar ve örnek veriler.
-- Buradaki kişi, telefon, e-posta ve şifrelerin hepsi örnektir.
-- FERSHA adında bir veritabanı varsa betik hiçbir şeye dokunmadan durur.
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO
IF DB_ID('FERSHA') IS NOT NULL
BEGIN
    RAISERROR('FERSHA veritabanı zaten var. Yeniden kurmak için önce onu yedekleyip silin.', 16, 1);
    SET NOEXEC ON;
END
GO
CREATE DATABASE FERSHA;
GO
USE FERSHA;
GO

CREATE TABLE Kategori (
    KategoriID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAd NVARCHAR(30) NOT NULL UNIQUE,
    KategoriSira INT DEFAULT 0
);
INSERT INTO Kategori (KategoriAd, KategoriSira)
VALUES 
    (N'Ana Yemek', 1),
    (N'Çorbalar', 2),
    (N'Salatalar', 3),
    (N'Tatlılar', 4),
    (N'İçecekler', 5);
GO
CREATE TABLE Calisan (
    CalisanID INT IDENTITY(1,1) PRIMARY KEY,
    CalisanAd NVARCHAR(30) NOT NULL,
    CalisanSoyad NVARCHAR(30) NOT NULL,
    CalisanTelefon NVARCHAR(11) NOT NULL,
    CalisanGorev NVARCHAR(9) NOT NULL DEFAULT 'GARSON'
        CHECK (CalisanGorev IN ('ASCI', 'GARSON', 'KASIYER', 'SEF')),
    CalisanMaas DECIMAL(10,2),
    CalisanDurum NVARCHAR(9) DEFAULT 'AKTIF'
        CHECK (CalisanDurum IN ('AKTIF', 'IZINLI', 'AYRILDI')),
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE()
);
INSERT INTO Calisan (CalisanAd, CalisanSoyad, CalisanTelefon, CalisanGorev, CalisanMaas, CalisanDurum)
VALUES
    (N'Deniz', N'Aksoy', '05550000001', 'GARSON', 20000, 'AKTIF'),
    (N'Ece', N'Yıldız', '05550000002', 'GARSON', 20000, 'AKTIF'),
    (N'Kerem', N'Toprak', '05550000003', 'GARSON', 20000, 'IZINLI'),
    (N'Selin', N'Güneş', '05550000004', 'GARSON', 20000, 'AYRILDI'),
    (N'Onur', N'Kılıç', '05550000005', 'KASIYER', 22000, 'IZINLI'),
    (N'Melis', N'Çınar', '05550000006', 'KASIYER', 22000, 'AKTIF'),
    (N'Barış', N'Uslu', '05550000007', 'ASCI', 25000, 'AKTIF'),
    (N'Gizem', N'Eren', '05550000008', 'ASCI', 25000, 'IZINLI'),
    (N'Tolga', N'Şen', '05550000009', 'SEF', 30000, 'AKTIF');
GO
CREATE TABLE Kullanici (
    KullaniciID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(30) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    CalisanID INT NULL,
    Rol NVARCHAR(15) NOT NULL DEFAULT 'GARSON'
        CHECK (Rol IN ('ADMIN', 'MUDUR', 'KASIYER', 'GARSON', 'ASCI')),
    SonGiris DATETIME2 NULL,
    Durum NVARCHAR(10) DEFAULT 'AKTIF'
        CHECK (Durum IN ('AKTIF', 'PASIF')),
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE(),
    
    CONSTRAINT FK_Kullanici_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisan(CalisanID)
);
-- Şifreler PBKDF2 özeti olarak tutulur. Örnek girişler: admin/admin123, mudur/mudur123,
-- kasiyer1/kasa123, garson1/garson123. Gerçek kullanımda hepsini değiştirin.
INSERT INTO Kullanici (KullaniciAdi, Sifre, CalisanID, Rol)
VALUES 
    ('admin', 'pbkdf2$100000$4We7vGwhw0cdN7Y3uD7apA==$/UXkJ3HwZKetkGRZqvElE2cdz5/mG1ylpkE2Dsz+J4g=', NULL, 'ADMIN'),
    ('mudur', 'pbkdf2$100000$33RXQhXtiqXAt2TAw3JolA==$0l0nKAxn35abOD86r9wvTFfNwSKT0Fj2KHIyjpENnqA=', NULL, 'MUDUR'),
    ('kasiyer1', 'pbkdf2$100000$vXIlhc9BDoPdzeJtCC8ZWg==$mFMa+MCWBwtkes1FogbVZq6dwtsM/WMbPIi/9snrRRg=', 6, 'KASIYER'),
    ('garson1', 'pbkdf2$100000$FmPrlY/SDJhabf62IsJl/Q==$nhGvECvENTTRBmtVkuBsmbuSA9vgBsEfFqSGcB2w7pY=', 1, 'GARSON');
GO
CREATE TABLE Musteri (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriAd NVARCHAR(30) NOT NULL,
    MusteriSoyad NVARCHAR(30) NOT NULL,
    MusteriTelefon NVARCHAR(11) NULL,
    MusteriMail NVARCHAR(50) NULL,
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE()
);
CREATE UNIQUE INDEX UQ_MusteriTelefon ON Musteri(MusteriTelefon) WHERE MusteriTelefon IS NOT NULL; -- Yalnızca dolu telefon numaraları benzersiz olsun
INSERT INTO Musteri (MusteriAd, MusteriSoyad, MusteriTelefon, MusteriMail)
VALUES 
    (N'Aylin', N'Koç', '05550000101', 'aylin@example.com'),
    (N'Mert', N'Sezer', '05550000102', 'mert@example.com'),
    (N'Derya', N'Polat', '05550000103', 'derya@example.com'),
    (N'Cem', N'Aydın', '05550000104', NULL),
    (N'Naz', N'Erdem', '05550000105', 'naz@example.com'),
    (N'Umut', N'Bulut', '05550000106', NULL);
GO
CREATE TABLE Masa (
    MasaID INT IDENTITY(1,1) PRIMARY KEY,
    MasaKod NVARCHAR(4) NOT NULL UNIQUE,
    MasaKapasite INT NOT NULL CHECK (MasaKapasite > 0),
    MasaDurum NVARCHAR(13) NOT NULL DEFAULT 'UYGUN'
        CHECK (MasaDurum IN ('UYGUN', 'DOLU', 'REZERVE', 'TEMIZLIKTE'))
);
INSERT INTO Masa (MasaKod, MasaKapasite, MasaDurum)
VALUES
    ('A1', 2, 'UYGUN'),
    ('A2', 4, 'UYGUN'),
    ('A3', 4, 'UYGUN'),
    ('A4', 6, 'UYGUN'),
    ('A5', 8, 'TEMIZLIKTE'),
    ('B1', 2, 'UYGUN'),
    ('B2', 4, 'UYGUN'),
    ('B3', 4, 'UYGUN'),
    ('B4', 6, 'UYGUN'),
    ('B5', 8, 'UYGUN');
GO
CREATE TABLE Menu (
    MenuID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriID INT NULL,
    MenuDetay NVARCHAR(100) NOT NULL,
    MenuTutar DECIMAL(10,2) NOT NULL CHECK (MenuTutar >= 0),
    MenuSure INT CHECK (MenuSure >= 0),
    MenuStokDurum NVARCHAR(5) DEFAULT 'VAR'
        CHECK (MenuStokDurum IN ('VAR', 'YOK')),
    MenuResim NVARCHAR(200) NULL,
    
    CONSTRAINT FK_Menu_Kategori FOREIGN KEY (KategoriID) REFERENCES Kategori(KategoriID)
);
INSERT INTO Menu (KategoriID, MenuDetay, MenuTutar, MenuSure, MenuStokDurum)
VALUES 
    (1, N'Izgara Tavuk', 180, 20, 'VAR'),
    (1, N'Köfte Menü', 200, 25, 'VAR'),
    (1, N'Lazanya', 150, 30, 'YOK'),
    (2, N'Mercimek Çorbası', 80, 10, 'VAR'),
    (2, N'Ezogelin Çorbası', 80, 10, 'VAR'),
    (1, N'Etliekmek', 250, 20, 'VAR'),
    (3, N'Çoban Salata', 60, 5, 'VAR'),
    (3, N'Mevsim Salata', 70, 5, 'VAR'),
    (4, N'Sütlaç', 90, 5, 'VAR'),
    (4, N'Baklava', 120, 5, 'VAR'),
    (5, N'Kola', 40, 1, 'VAR'),
    (5, N'Ayran', 25, 1, 'VAR'),
    (5, N'Su', 10, 1, 'VAR'),
    (5, N'Çay', 20, 3, 'VAR'),
    (5, N'Türk Kahvesi', 50, 5, 'VAR');
GO
CREATE TABLE Rezervasyon (
    RezervasyonID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL,
    MasaID INT NOT NULL,
    RezervasyonBaslangic DATETIME2 NOT NULL,
    RezervasyonBitis DATETIME2 NOT NULL,
    RezervasyonKisiSayisi INT NOT NULL CHECK (RezervasyonKisiSayisi > 0),
    RezervasyonDurum NVARCHAR(10) NOT NULL DEFAULT 'BEKLIYOR'
        CHECK (RezervasyonDurum IN ('BEKLIYOR', 'ONAYLI', 'IPTAL')),
    RezervasyonNot NVARCHAR(200) NULL,
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE(),
    
    CONSTRAINT UQ_MasaZaman UNIQUE (MasaID, RezervasyonBaslangic, RezervasyonBitis),
    CONSTRAINT FK_Rezervasyon_Musteri FOREIGN KEY (MusteriID) 
        REFERENCES Musteri(MusteriID) ON DELETE CASCADE,
    CONSTRAINT FK_Rezervasyon_Masa FOREIGN KEY (MasaID) 
        REFERENCES Masa(MasaID)
);
CREATE TABLE Siparis (
    SiparisID INT IDENTITY(1,1) PRIMARY KEY,
    MasaID INT NOT NULL,
    RezervasyonID INT NULL,
    CalisanID INT NOT NULL,
    SiparisZaman DATETIME2 NOT NULL DEFAULT GETDATE(),
    SiparisTutar DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (SiparisTutar >= 0),
    SiparisDurum NVARCHAR(14) NOT NULL DEFAULT 'HAZIRLANIYOR'
        CHECK (SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR', 'TESLIM', 'IPTAL')),
    SiparisNot NVARCHAR(200) NULL,
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE(),
    
    CONSTRAINT FK_Siparis_Masa FOREIGN KEY (MasaID) REFERENCES Masa(MasaID),
    CONSTRAINT FK_Siparis_Rezervasyon FOREIGN KEY (RezervasyonID) REFERENCES Rezervasyon(RezervasyonID),
    CONSTRAINT FK_Siparis_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisan(CalisanID)
);
CREATE TABLE SiparisDetay (
    SiparisDetayID INT IDENTITY(1,1) PRIMARY KEY,
    SiparisID INT NOT NULL,
    MenuID INT NOT NULL,
    SiparisAdet INT NOT NULL CHECK (SiparisAdet > 0),
    SiparisBirimFiyat DECIMAL(10,2) NOT NULL CHECK (SiparisBirimFiyat >= 0),
    SiparisDetayDurum NVARCHAR(14) NOT NULL DEFAULT 'HAZIRLANIYOR'
        CHECK (SiparisDetayDurum IN ('HAZIRLANIYOR', 'HAZIR', 'TESLIM', 'IPTAL')),
    DetayNot NVARCHAR(100) NULL,
    
    CONSTRAINT FK_SiparisDetay_Siparis FOREIGN KEY (SiparisID) 
        REFERENCES Siparis(SiparisID) ON DELETE CASCADE,
    CONSTRAINT FK_SiparisDetay_Menu FOREIGN KEY (MenuID) 
        REFERENCES Menu(MenuID)
);
CREATE TABLE DoluMasa (
    CalisanID INT NOT NULL,
    MasaID INT NOT NULL,
    AtamaZamani DATETIME2 DEFAULT GETDATE(),
    
    PRIMARY KEY (CalisanID, MasaID),
    CONSTRAINT FK_DoluMasa_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisan(CalisanID),
    CONSTRAINT FK_DoluMasa_Masa FOREIGN KEY (MasaID) REFERENCES Masa(MasaID)
);
CREATE TABLE Mutfak (
    MutfakID INT IDENTITY(1,1) PRIMARY KEY,
    SiparisDetayID INT NOT NULL,
    CalisanID INT NOT NULL,
    MutfakSure INT CHECK (MutfakSure >= 0),
    MutfakDurum NVARCHAR(14) NOT NULL DEFAULT 'HAZIRLANIYOR'
        CHECK (MutfakDurum IN ('HAZIRLANIYOR', 'HAZIR', 'TESLIM', 'IPTAL')),
    BaslamaZamani DATETIME2 DEFAULT GETDATE(),
    BitisZamani DATETIME2 NULL,
    
    CONSTRAINT FK_Mutfak_SiparisDetay FOREIGN KEY (SiparisDetayID) REFERENCES SiparisDetay(SiparisDetayID),
    CONSTRAINT FK_Mutfak_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisan(CalisanID)
);
CREATE TABLE Odeme (
    OdemeID INT IDENTITY(1,1) PRIMARY KEY,
    SiparisID INT NOT NULL,
    OdemeTutar DECIMAL(10,2) NOT NULL CHECK (OdemeTutar > 0),
    OdemeZaman DATETIME2 NOT NULL DEFAULT GETDATE(),
    OdemeYontem NVARCHAR(7) NOT NULL 
        CHECK (OdemeYontem IN ('NAKIT', 'KART', 'QR')),
    OdemeDurum NVARCHAR(11) DEFAULT 'BEKLEMEDE'
        CHECK (OdemeDurum IN ('ODENDI', 'BEKLEMEDE', 'IADE')),
    
    CONSTRAINT FK_Odeme_Siparis FOREIGN KEY (SiparisID) REFERENCES Siparis(SiparisID)
);
CREATE TABLE IslemLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciID INT NOT NULL,
    IslemTipi NVARCHAR(30) NOT NULL,
    IslemDetay NVARCHAR(500) NULL,
    IslemTarihi DATETIME2 DEFAULT GETDATE(),
    
    CONSTRAINT FK_Log_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID)
);
GO
CREATE TABLE GunSonu (
    GunSonuID INT IDENTITY(1,1) PRIMARY KEY,
    Tarih DATE NOT NULL UNIQUE,
    ToplamSiparis INT DEFAULT 0,
    ToplamTutar DECIMAL(12,2) DEFAULT 0,
    NakitTutar DECIMAL(12,2) DEFAULT 0,
    KartTutar DECIMAL(12,2) DEFAULT 0,
    QRTutar DECIMAL(12,2) DEFAULT 0,
    IptalSayisi INT DEFAULT 0,
    KapanisYapanID INT NULL,
    KapanisSaati DATETIME2 NULL,
    
    CONSTRAINT FK_GunSonu_Kullanici FOREIGN KEY (KapanisYapanID) REFERENCES Kullanici(KullaniciID)
);
GO
CREATE TABLE Stok (
    StokID INT IDENTITY(1,1) PRIMARY KEY,
    UrunAd NVARCHAR(50) NOT NULL,
    Birim NVARCHAR(10) NOT NULL DEFAULT 'ADET'
        CHECK (Birim IN ('ADET', 'KG', 'LT', 'PORSIYON')),
    Miktar DECIMAL(10,2) DEFAULT 0,
    MinMiktar DECIMAL(10,2) DEFAULT 10,
    BirimFiyat DECIMAL(10,2) DEFAULT 0,
    SonGuncelleme DATETIME2 DEFAULT GETDATE()
);
INSERT INTO Stok (UrunAd, Birim, Miktar, MinMiktar, BirimFiyat)
VALUES 
    (N'Tavuk Göğsü', 'KG', 50, 10, 150),
    (N'Kıyma', 'KG', 30, 8, 350),
    ('Makarna', 'KG', 20, 5, 50),
    ('Domates', 'KG', 8, 10, 40),
    (N'Soğan', 'KG', 15, 5, 30),
    (N'Pirinç', 'KG', 40, 10, 80),
    ('Un', 'KG', 25, 10, 45),
    (N'Şeker', 'KG', 20, 5, 55),
    ('Tuz', 'KG', 10, 3, 25),
    (N'Zeytinyağı', 'LT', 15, 5, 250),
    ('Kola', 'ADET', 100, 20, 15),
    ('Ayran', 'ADET', 80, 20, 10),
    ('Su', 'ADET', 200, 50, 5);
GO


CREATE VIEW vw_AktifSiparisler AS
SELECT 
    s.SiparisID,
    m.MasaKod,
    c.CalisanAd + ' ' + c.CalisanSoyad AS Garson,
    me.MenuDetay,
    sd.SiparisAdet,
    sd.SiparisBirimFiyat,
    (sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamFiyat,
    s.SiparisTutar,
    s.SiparisDurum,
    s.SiparisZaman
FROM Siparis s
INNER JOIN Masa m ON s.MasaID = m.MasaID
INNER JOIN Calisan c ON s.CalisanID = c.CalisanID
INNER JOIN SiparisDetay sd ON s.SiparisID = sd.SiparisID
INNER JOIN Menu me ON sd.MenuID = me.MenuID
WHERE s.SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR');
GO
CREATE VIEW vw_GunlukSatisRaporu AS
SELECT 
    CAST(s.SiparisZaman AS DATE) AS Tarih,
    COUNT(DISTINCT s.SiparisID) AS ToplamSiparis,
    SUM(s.SiparisTutar) AS ToplamTutar,
    COUNT(DISTINCT s.MasaID) AS KullanilanMasa
FROM Siparis s
WHERE s.SiparisDurum != 'IPTAL'
GROUP BY CAST(s.SiparisZaman AS DATE);
GO
CREATE VIEW vw_MutfakDurumu AS
SELECT 
    mu.MutfakID,
    m.MasaKod,
    me.MenuDetay,
    sd.SiparisAdet,
    c.CalisanAd AS Asci,
    mu.MutfakSure,
    mu.MutfakDurum,
    mu.BaslamaZamani
FROM Mutfak mu
INNER JOIN SiparisDetay sd ON mu.SiparisDetayID = sd.SiparisDetayID
INNER JOIN Siparis s ON sd.SiparisID = s.SiparisID
INNER JOIN Masa m ON s.MasaID = m.MasaID
INNER JOIN Menu me ON sd.MenuID = me.MenuID
INNER JOIN Calisan c ON mu.CalisanID = c.CalisanID
WHERE mu.MutfakDurum = 'HAZIRLANIYOR';
GO
CREATE VIEW vw_MasaDurumu AS
SELECT 
    m.MasaID,
    m.MasaKod,
    m.MasaKapasite,
    m.MasaDurum,
    c.CalisanAd + ' ' + c.CalisanSoyad AS SorumluGarson,
    s.SiparisID,
    s.SiparisTutar
FROM Masa m
LEFT JOIN DoluMasa dm ON m.MasaID = dm.MasaID
LEFT JOIN Calisan c ON dm.CalisanID = c.CalisanID
LEFT JOIN Siparis s ON m.MasaID = s.MasaID AND s.SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR');
GO
CREATE VIEW vw_MenuKategorili AS
SELECT 
    m.MenuID,
    k.KategoriAd,
    m.MenuDetay,
    m.MenuTutar,
    m.MenuSure,
    m.MenuStokDurum
FROM Menu m
LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID;
GO
CREATE VIEW vw_DusukStok AS
SELECT StokID, UrunAd, Birim, Miktar, MinMiktar, BirimFiyat
FROM Stok
WHERE Miktar <= MinMiktar;
GO


CREATE PROCEDURE sp_MasaDurumGuncelle
    @MasaID INT,
    @YeniDurum NVARCHAR(13)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Masa SET MasaDurum = @YeniDurum WHERE MasaID = @MasaID;
END;
GO
CREATE PROCEDURE sp_SiparisDurumGuncelle
    @SiparisID INT,
    @YeniDurum NVARCHAR(14)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Siparis SET SiparisDurum = @YeniDurum WHERE SiparisID = @SiparisID;
    UPDATE SiparisDetay SET SiparisDetayDurum = @YeniDurum WHERE SiparisID = @SiparisID;
    UPDATE Mutfak SET MutfakDurum = @YeniDurum 
    WHERE SiparisDetayID IN (SELECT SiparisDetayID FROM SiparisDetay WHERE SiparisID = @SiparisID);
END;
GO
CREATE PROCEDURE sp_OdemeTamamla
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MasaID INT;
    
    UPDATE Odeme SET OdemeDurum = 'ODENDI' WHERE SiparisID = @SiparisID;
    -- Detay ve mutfak kayıtları da kapanır, ödenen sipariş mutfakta bekler görünmez
    EXEC sp_SiparisDurumGuncelle @SiparisID, 'TESLIM';
    
    SELECT @MasaID = MasaID FROM Siparis WHERE SiparisID = @SiparisID;
    
    DELETE FROM DoluMasa WHERE MasaID = @MasaID;
    UPDATE Masa SET MasaDurum = 'TEMIZLIKTE' WHERE MasaID = @MasaID;
END;
GO
CREATE PROCEDURE sp_MusaitMasalar
    @KisiSayisi INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MasaID, MasaKod, MasaKapasite, MasaDurum
    FROM Masa 
    WHERE MasaDurum = 'UYGUN' AND MasaKapasite >= @KisiSayisi
    ORDER BY MasaKapasite;
END;
GO
CREATE PROCEDURE sp_MevcutMenu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MenuID, k.KategoriAd, m.MenuDetay, m.MenuTutar, m.MenuSure 
    FROM Menu m
    LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID
    WHERE m.MenuStokDurum = 'VAR'
    ORDER BY k.KategoriSira, m.MenuDetay;
END;
GO
CREATE PROCEDURE sp_AktifCalisanlar
    @Gorev NVARCHAR(9) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CalisanID, CalisanAd, CalisanSoyad, CalisanGorev
    FROM Calisan
    WHERE CalisanDurum = 'AKTIF' 
      AND (@Gorev IS NULL OR CalisanGorev = @Gorev);
END;
GO
CREATE PROCEDURE sp_LogKaydet
    @KullaniciID INT,
    @IslemTipi NVARCHAR(30),
    @IslemDetay NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO IslemLog (KullaniciID, IslemTipi, IslemDetay)
    VALUES (@KullaniciID, @IslemTipi, @IslemDetay);
END;
GO
CREATE PROCEDURE sp_YeniSiparis
    @MasaID INT,
    @CalisanID INT,
    @RezervasyonID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Siparis (MasaID, RezervasyonID, CalisanID, SiparisTutar, SiparisDurum)
    VALUES (@MasaID, @RezervasyonID, @CalisanID, 0, 'HAZIRLANIYOR');
    
    DECLARE @SiparisID INT = SCOPE_IDENTITY();
    
    IF NOT EXISTS (SELECT 1 FROM DoluMasa WHERE MasaID = @MasaID)
    BEGIN
        INSERT INTO DoluMasa (CalisanID, MasaID) VALUES (@CalisanID, @MasaID);
    END
    
    UPDATE Masa SET MasaDurum = 'DOLU' WHERE MasaID = @MasaID;
    
    SELECT @SiparisID AS SiparisID;
END;
GO
CREATE PROCEDURE sp_SiparisUrunEkle
    @SiparisID INT,
    @MenuID INT,
    @Adet INT = 1,
    @Not NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @BirimFiyat DECIMAL(10,2);
    DECLARE @MenuSure INT;
    DECLARE @AsciID INT;
    
    SELECT @BirimFiyat = MenuTutar, @MenuSure = MenuSure FROM Menu WHERE MenuID = @MenuID;
    SELECT TOP 1 @AsciID = CalisanID FROM Calisan WHERE CalisanGorev = 'ASCI' AND CalisanDurum = 'AKTIF';
    
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    
    INSERT INTO SiparisDetay (SiparisID, MenuID, SiparisAdet, SiparisBirimFiyat, SiparisDetayDurum, DetayNot)
    VALUES (@SiparisID, @MenuID, @Adet, @BirimFiyat, 'HAZIRLANIYOR', @Not);
    
    DECLARE @DetayID INT = SCOPE_IDENTITY();
    
    -- Aktif aşçı yoksa sipariş yine de alınır, yalnızca mutfak kaydı açılmaz
    IF @AsciID IS NOT NULL
        INSERT INTO Mutfak (SiparisDetayID, CalisanID, MutfakSure, MutfakDurum)
        VALUES (@DetayID, @AsciID, @MenuSure, 'HAZIRLANIYOR');
    
    UPDATE Siparis 
    SET SiparisTutar = (SELECT SUM(SiparisAdet * SiparisBirimFiyat) FROM SiparisDetay WHERE SiparisID = @SiparisID)
    WHERE SiparisID = @SiparisID;
    
    COMMIT;
    SELECT @DetayID AS SiparisDetayID;
END;
GO
CREATE PROCEDURE sp_SiparisUrunSil
    @SiparisDetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @SiparisID INT, @MasaID INT;
    
    SELECT @SiparisID = s.SiparisID, @MasaID = s.MasaID
    FROM SiparisDetay sd
    INNER JOIN Siparis s ON sd.SiparisID = s.SiparisID
    WHERE sd.SiparisDetayID = @SiparisDetayID;
    
    BEGIN TRANSACTION;
    DELETE FROM Mutfak WHERE SiparisDetayID = @SiparisDetayID;
    DELETE FROM SiparisDetay WHERE SiparisDetayID = @SiparisDetayID;
    
    UPDATE Siparis 
    SET SiparisTutar = ISNULL((SELECT SUM(SiparisAdet * SiparisBirimFiyat) FROM SiparisDetay WHERE SiparisID = @SiparisID), 0)
    WHERE SiparisID = @SiparisID;
    
    -- Son ürün de silindiyse sipariş iptal olur ve masa boşalır
    IF NOT EXISTS (SELECT 1 FROM SiparisDetay WHERE SiparisID = @SiparisID)
    BEGIN
        UPDATE Siparis SET SiparisDurum = 'IPTAL' WHERE SiparisID = @SiparisID;
        DELETE FROM DoluMasa WHERE MasaID = @MasaID;
        UPDATE Masa SET MasaDurum = 'UYGUN' WHERE MasaID = @MasaID AND MasaDurum = 'DOLU';
    END
    COMMIT;
END;
GO
CREATE PROCEDURE sp_OdemeEkle
    @SiparisID INT,
    @OdemeYontem NVARCHAR(7)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Tutar DECIMAL(10,2);
    
    SELECT @Tutar = SiparisTutar FROM Siparis WHERE SiparisID = @SiparisID;
    
    INSERT INTO Odeme (SiparisID, OdemeTutar, OdemeYontem, OdemeDurum)
    VALUES (@SiparisID, @Tutar, @OdemeYontem, 'BEKLEMEDE');
    
    SELECT SCOPE_IDENTITY() AS OdemeID;
END;
GO
CREATE PROCEDURE sp_GunSonuRapor
    @Tarih DATE = NULL,
    @KullaniciID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Tarih IS NULL SET @Tarih = CAST(GETDATE() AS DATE);
    
    IF NOT EXISTS (SELECT 1 FROM GunSonu WHERE Tarih = @Tarih)
    BEGIN
        INSERT INTO GunSonu (Tarih, ToplamSiparis, ToplamTutar, NakitTutar, KartTutar, QRTutar, IptalSayisi, KapanisYapanID, KapanisSaati)
        SELECT 
            @Tarih,
            COUNT(DISTINCT s.SiparisID),
            ISNULL(SUM(CASE WHEN s.SiparisDurum != 'IPTAL' THEN s.SiparisTutar END), 0),
            ISNULL(SUM(CASE WHEN o.OdemeYontem = 'NAKIT' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar END), 0),
            ISNULL(SUM(CASE WHEN o.OdemeYontem = 'KART' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar END), 0),
            ISNULL(SUM(CASE WHEN o.OdemeYontem = 'QR' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar END), 0),
            COUNT(CASE WHEN s.SiparisDurum = 'IPTAL' THEN 1 END),
            @KullaniciID,
            GETDATE()
        FROM Siparis s
        LEFT JOIN Odeme o ON s.SiparisID = o.SiparisID
        WHERE CAST(s.SiparisZaman AS DATE) = @Tarih;
    END
    
    SELECT * FROM GunSonu WHERE Tarih = @Tarih;
END;
GO
CREATE PROCEDURE sp_RezervasyonEkle
    @MusteriAd NVARCHAR(30),
    @MusteriSoyad NVARCHAR(30),
    @MusteriTelefon NVARCHAR(11) = NULL,
    @MasaID INT,
    @Baslangic DATETIME2,
    @Bitis DATETIME2,
    @KisiSayisi INT,
    @Not NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @MusteriID INT;
    
    BEGIN TRANSACTION;
    -- Aynı masada saatleri çakışan ikinci rezervasyon alınmaz
    IF EXISTS (SELECT 1 FROM Rezervasyon WITH (UPDLOCK, HOLDLOCK)
               WHERE MasaID = @MasaID AND RezervasyonDurum IN ('BEKLIYOR', 'ONAYLI')
                 AND RezervasyonBaslangic < @Bitis AND RezervasyonBitis > @Baslangic)
        THROW 50001, N'Bu masa seçilen saatlerde başka bir rezervasyona ayrılmış.', 1;
    
    IF @MusteriTelefon IS NOT NULL
        SELECT @MusteriID = MusteriID FROM Musteri WHERE MusteriTelefon = @MusteriTelefon;
    
    IF @MusteriID IS NULL
    BEGIN
        INSERT INTO Musteri (MusteriAd, MusteriSoyad, MusteriTelefon)
        VALUES (@MusteriAd, @MusteriSoyad, @MusteriTelefon);
        SET @MusteriID = SCOPE_IDENTITY();
    END
    
    INSERT INTO Rezervasyon (MusteriID, MasaID, RezervasyonBaslangic, RezervasyonBitis, RezervasyonKisiSayisi, RezervasyonDurum, RezervasyonNot)
    VALUES (@MusteriID, @MasaID, @Baslangic, @Bitis, @KisiSayisi, 'BEKLIYOR', @Not);
    
    DECLARE @RezervasyonID INT = SCOPE_IDENTITY();
    COMMIT;
    SELECT @RezervasyonID AS RezervasyonID, @MusteriID AS MusteriID;
END;
GO
CREATE PROCEDURE sp_RezervasyonOnayla
    @RezervasyonID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MasaID INT;
    
    UPDATE Rezervasyon SET RezervasyonDurum = 'ONAYLI' WHERE RezervasyonID = @RezervasyonID;
    
    SELECT @MasaID = MasaID FROM Rezervasyon WHERE RezervasyonID = @RezervasyonID;
    -- Masa yalnızca rezervasyon bugünse ve boşsa ayrılır
    UPDATE Masa SET MasaDurum = 'REZERVE'
    WHERE MasaID = @MasaID AND MasaDurum = 'UYGUN'
      AND EXISTS (SELECT 1 FROM Rezervasyon WHERE RezervasyonID = @RezervasyonID
                  AND CAST(RezervasyonBaslangic AS DATE) = CAST(GETDATE() AS DATE)
                  AND RezervasyonBitis > GETDATE());
END;
GO
CREATE PROCEDURE sp_RezervasyonIptal
    @RezervasyonID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MasaID INT;
    
    SELECT @MasaID = MasaID FROM Rezervasyon WHERE RezervasyonID = @RezervasyonID;
    
    UPDATE Rezervasyon SET RezervasyonDurum = 'IPTAL' WHERE RezervasyonID = @RezervasyonID;
    -- Müşterisi olan ya da bugün başka onaylı rezervasyonu bulunan masa boşaltılmaz
    UPDATE Masa SET MasaDurum = 'UYGUN'
    WHERE MasaID = @MasaID AND MasaDurum = 'REZERVE'
      AND NOT EXISTS (SELECT 1 FROM Rezervasyon WHERE MasaID = @MasaID AND RezervasyonDurum = 'ONAYLI'
                      AND CAST(RezervasyonBaslangic AS DATE) = CAST(GETDATE() AS DATE)
                      AND RezervasyonBitis > GETDATE());
END;
GO
CREATE PROCEDURE sp_MutfakDurumGuncelle
    @MutfakID INT,
    @YeniDurum NVARCHAR(14)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SiparisDetayID INT;
    
    UPDATE Mutfak 
    SET MutfakDurum = @YeniDurum,
        BitisZamani = CASE WHEN @YeniDurum IN ('HAZIR', 'TESLIM') THEN GETDATE() ELSE NULL END
    WHERE MutfakID = @MutfakID;
    
    SELECT @SiparisDetayID = SiparisDetayID FROM Mutfak WHERE MutfakID = @MutfakID;
    UPDATE SiparisDetay SET SiparisDetayDurum = @YeniDurum WHERE SiparisDetayID = @SiparisDetayID;
END;
GO
CREATE PROCEDURE sp_StokGuncelle
    @StokID INT,
    @Miktar DECIMAL(10,2),
    @IslemTipi NVARCHAR(10) = 'EKLE'
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @IslemTipi = 'EKLE'
        UPDATE Stok SET Miktar = Miktar + @Miktar, SonGuncelleme = GETDATE() WHERE StokID = @StokID;
    ELSE
        UPDATE Stok SET Miktar = Miktar - @Miktar, SonGuncelleme = GETDATE() WHERE StokID = @StokID;
END;
GO
CREATE PROCEDURE sp_DusukStokUyari
AS
BEGIN
    SET NOCOUNT ON;
    SELECT StokID, UrunAd, Birim, Miktar, MinMiktar
    FROM Stok
    WHERE Miktar <= MinMiktar;
END;
GO
CREATE PROCEDURE sp_TarihAraligiRapor
    @BaslangicTarih DATE,
    @BitisTarih DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CAST(s.SiparisZaman AS DATE) AS Tarih,
        COUNT(DISTINCT s.SiparisID) AS SiparisSayisi,
        SUM(CASE WHEN s.SiparisDurum != 'IPTAL' THEN s.SiparisTutar ELSE 0 END) AS ToplamTutar,
        SUM(CASE WHEN o.OdemeYontem = 'NAKIT' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS Nakit,
        SUM(CASE WHEN o.OdemeYontem = 'KART' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS Kart,
        SUM(CASE WHEN o.OdemeYontem = 'QR' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS QR,
        COUNT(CASE WHEN s.SiparisDurum = 'IPTAL' THEN 1 END) AS IptalSayisi
    FROM Siparis s
    LEFT JOIN Odeme o ON s.SiparisID = o.SiparisID
    WHERE CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
    GROUP BY CAST(s.SiparisZaman AS DATE)
    ORDER BY Tarih;
END;
GO
CREATE PROCEDURE sp_EnCokSatanlar
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopN)
        m.MenuDetay,
        k.KategoriAd,
        SUM(sd.SiparisAdet) AS ToplamSatis,
        SUM(sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamTutar
    FROM SiparisDetay sd
    INNER JOIN Menu m ON sd.MenuID = m.MenuID
    LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID
    INNER JOIN Siparis s ON sd.SiparisID = s.SiparisID
    WHERE s.SiparisDurum != 'IPTAL'
    GROUP BY m.MenuDetay, k.KategoriAd
    ORDER BY ToplamSatis DESC;
END;
GO
CREATE PROCEDURE sp_GarsonPerformans
    @BaslangicTarih DATE = NULL,
    @BitisTarih DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @BaslangicTarih IS NULL SET @BaslangicTarih = CAST(GETDATE() AS DATE);
    IF @BitisTarih IS NULL SET @BitisTarih = CAST(GETDATE() AS DATE);
    
    SELECT 
        c.CalisanAd + ' ' + c.CalisanSoyad AS Garson,
        COUNT(DISTINCT s.SiparisID) AS SiparisSayisi,
        SUM(s.SiparisTutar) AS ToplamTutar,
        COUNT(DISTINCT s.MasaID) AS HizmetVerilenMasa
    FROM Siparis s
    INNER JOIN Calisan c ON s.CalisanID = c.CalisanID
    WHERE c.CalisanGorev = 'GARSON'
      AND CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
      AND s.SiparisDurum != 'IPTAL'
    GROUP BY c.CalisanAd, c.CalisanSoyad
    ORDER BY ToplamTutar DESC;
END;
GO

-- ==================== ÖRNEK SİPARİŞ VE REZERVASYONLAR ====================
-- Raporlar boş açılmasın diye son 14 güne ödenmiş siparişler eklenir.
DECLARE @Gun INT = 14, @No INT, @Zaman DATETIME2, @SiparisID INT, @Masa INT, @Garson INT, @Yontem NVARCHAR(7);
DECLARE @Yeni TABLE (ID INT);
WHILE @Gun >= 1
BEGIN
    SET @No = 0;
    WHILE @No < 5 + (@Gun * 3) % 4
    BEGIN
        SET @Zaman = DATEADD(MINUTE, 720 + @No * 75, CAST(CAST(DATEADD(DAY, -@Gun, GETDATE()) AS DATE) AS DATETIME2));
        SET @Masa = 1 + (@Gun * 3 + @No * 7) % 10;
        SET @Garson = 1 + (@Gun + @No) % 2;
        SET @Yontem = CASE (@Gun + @No * 2) % 5 WHEN 0 THEN 'QR' WHEN 1 THEN 'NAKIT' WHEN 3 THEN 'NAKIT' ELSE 'KART' END;
        
        INSERT INTO Siparis (MasaID, CalisanID, SiparisZaman, SiparisDurum) VALUES (@Masa, @Garson, @Zaman, 'TESLIM');
        SET @SiparisID = SCOPE_IDENTITY();
        
        INSERT INTO SiparisDetay (SiparisID, MenuID, SiparisAdet, SiparisBirimFiyat, SiparisDetayDurum)
        SELECT @SiparisID, MenuID, 1 + (MenuID + @No + @Gun) % 3, MenuTutar, 'TESLIM'
        FROM Menu
        WHERE MenuStokDurum = 'VAR'
          AND MenuID IN (1 + (@Gun + @No) % 2, 4 + (@Gun * 2 + @No) % 3, 7 + (@No + @Gun) % 4, 11 + (@Gun + @No * 3) % 5);
        
        UPDATE Siparis SET SiparisTutar = (SELECT SUM(SiparisAdet * SiparisBirimFiyat) FROM SiparisDetay WHERE SiparisID = @SiparisID)
        WHERE SiparisID = @SiparisID;
        INSERT INTO Odeme (SiparisID, OdemeTutar, OdemeZaman, OdemeYontem, OdemeDurum)
        SELECT SiparisID, SiparisTutar, DATEADD(MINUTE, 50, @Zaman), @Yontem, 'ODENDI' FROM Siparis WHERE SiparisID = @SiparisID;
        SET @No += 1;
    END
    SET @Gun -= 1;
END

-- Şu an açık olan masalar
INSERT INTO @Yeni EXEC sp_YeniSiparis @MasaID = 2, @CalisanID = 1;
SELECT @SiparisID = MAX(ID) FROM @Yeni;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 1, 2;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 7, 1;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 12, 2;
EXEC sp_SiparisDurumGuncelle @SiparisID, 'HAZIR';

DELETE FROM @Yeni;
INSERT INTO @Yeni EXEC sp_YeniSiparis @MasaID = 4, @CalisanID = 2;
SELECT @SiparisID = MAX(ID) FROM @Yeni;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 6, 4;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 4, 4;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 12, 4;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 10, 2;

DELETE FROM @Yeni;
INSERT INTO @Yeni EXEC sp_YeniSiparis @MasaID = 8, @CalisanID = 1;
SELECT @SiparisID = MAX(ID) FROM @Yeni;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 2, 2;
INSERT INTO @Yeni EXEC sp_SiparisUrunEkle @SiparisID, 14, 3;

-- Yarın ve sonraki günler için rezervasyonlar
DECLARE @Yarin DATETIME2 = DATEADD(HOUR, 19, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME2));
INSERT INTO Rezervasyon (MusteriID, MasaID, RezervasyonBaslangic, RezervasyonBitis, RezervasyonKisiSayisi, RezervasyonDurum, RezervasyonNot)
VALUES
    (4, 1, @Yarin, DATEADD(HOUR, 2, @Yarin), 2, 'ONAYLI', NULL),
    (5, 6, @Yarin, DATEADD(HOUR, 2, @Yarin), 2, 'BEKLIYOR', N'Cam kenarı'),
    (6, 10, DATEADD(DAY, 1, @Yarin), DATEADD(HOUR, 26, @Yarin), 8, 'ONAYLI', N'Doğum günü'),
    (1, 3, DATEADD(DAY, 2, @Yarin), DATEADD(HOUR, 50, @Yarin), 4, 'IPTAL', NULL);
GO
SET NOEXEC OFF;
GO
