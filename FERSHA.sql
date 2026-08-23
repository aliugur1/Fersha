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
    ('Ana Yemek', 1),
    ('Corbalar', 2),
    ('Salatalar', 3),
    ('Tatlilar', 4),
    ('Icecekler', 5);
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
    ('Ali', 'Yilmaz', '05555555505', 'GARSON', 20000, 'AKTIF'),
    ('Ayse', 'Demir', '05555555515', 'GARSON', 20000, 'AKTIF'),
    ('Mehmet', 'Kaya', '05555555525', 'GARSON', 20000, 'IZINLI'),
    ('Leyla', 'Celik', '05555555535', 'GARSON', 20000, 'AYRILDI'),
    ('Rustu', 'Sahin', '05555555545', 'KASIYER', 22000, 'IZINLI'),
    ('Fatma', 'Ozturk', '05555555565', 'KASIYER', 22000, 'AKTIF'),
    ('Furkan', 'Arslan', '05555555575', 'ASCI', 25000, 'AKTIF'),
    ('Ceyda', 'Aydin', '05555555585', 'ASCI', 25000, 'IZINLI'),
    ('Rabia', 'Kurt', '05555555595', 'SEF', 30000, 'AKTIF');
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
INSERT INTO Kullanici (KullaniciAdi, Sifre, Rol)
VALUES 
    ('admin', 'admin123', 'ADMIN'),
    ('mudur', 'mudur123', 'MUDUR'),
    ('kasiyer1', 'kasa123', 'KASIYER'),
    ('garson1', 'garson123', 'GARSON');
GO
CREATE TABLE Musteri (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriAd NVARCHAR(30) NOT NULL,
    MusteriSoyad NVARCHAR(30) NOT NULL,
    MusteriTelefon NVARCHAR(11) NULL,
    MusteriMail NVARCHAR(50) NULL,
    OlusturmaTarihi DATETIME2 DEFAULT GETDATE()
);
CREATE UNIQUE INDEX UQ_MusteriTelefon ON Musteri(MusteriTelefon) WHERE MusteriTelefon IS NOT NULL;-- Sadece dolu telefon numaralarýný unique yap
INSERT INTO Musteri (MusteriAd, MusteriSoyad, MusteriTelefon, MusteriMail)
VALUES 
    ('Ali', 'Ugur', '05555555551', 'ali@gmail.com'),
    ('Rustu', 'Ferliarslan', '05555555552', 'rustu@gmail.com'),
    ('Furkan', 'Sahin', '05555555553', 'furkan@hotmail.com'),
    ('Ahmet', 'Korku', '05555555554', NULL),
    ('Yunus', 'Ilgaz', '05555555556', 'yunus@yahoo.com'),
    ('Mucahit', 'Duman', '05555555557', NULL);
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
    ('A1', 2, 'REZERVE'),
    ('A2', 4, 'DOLU'),
    ('A3', 4, 'UYGUN'),
    ('A4', 6, 'DOLU'),
    ('A5', 8, 'TEMIZLIKTE'),
    ('B1', 2, 'REZERVE'),
    ('B2', 4, 'UYGUN'),
    ('B3', 4, 'DOLU'),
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
    (1, 'Izgara Tavuk', 180, 20, 'VAR'),
    (1, 'Kofte Menu', 200, 25, 'VAR'),
    (1, 'Lazanya', 150, 30, 'YOK'),
    (2, 'Mercimek Corbasi', 80, 10, 'VAR'),
    (2, 'Ezogelin Corbasi', 80, 10, 'VAR'),
    (1, 'Etliekmek', 250, 20, 'VAR'),
    (3, 'Coban Salata', 60, 5, 'VAR'),
    (3, 'Mevsim Salata', 70, 5, 'VAR'),
    (4, 'Sutlac', 90, 5, 'VAR'),
    (4, 'Baklava', 120, 5, 'VAR'),
    (5, 'Kola', 40, 1, 'VAR'),
    (5, 'Ayran', 25, 1, 'VAR'),
    (5, 'Su', 10, 1, 'VAR'),
    (5, 'Cay', 20, 3, 'VAR'),
    (5, 'Turk Kahvesi', 50, 5, 'VAR');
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
INSERT INTO Rezervasyon (MusteriID, MasaID, RezervasyonBaslangic, RezervasyonBitis, RezervasyonKisiSayisi, RezervasyonDurum)
VALUES 
    (4, 1, '2025-12-20 19:00', '2025-12-20 21:00', 2, 'ONAYLI'),
    (5, 6, '2025-12-20 19:00', '2025-12-20 21:00', 2, 'ONAYLI'),
    (6, 10, '2025-12-20 19:00', '2025-12-20 21:00', 8, 'ONAYLI');
GO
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
INSERT INTO Siparis (MasaID, RezervasyonID, CalisanID, SiparisTutar, SiparisZaman, SiparisDurum)
VALUES 
    (2, NULL, 1, 180, GETDATE(), 'HAZIR'),
    (4, NULL, 1, 250, GETDATE(), 'HAZIRLANIYOR'),
    (8, NULL, 2, 80, GETDATE(), 'TESLIM'),
    (1, 1, 2, 200, GETDATE(), 'HAZIRLANIYOR'),
    (6, 2, 1, 180, GETDATE(), 'HAZIR'),
    (10, 3, 1, 80, GETDATE(), 'IPTAL');
GO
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
INSERT INTO SiparisDetay (SiparisID, MenuID, SiparisAdet, SiparisBirimFiyat, SiparisDetayDurum)
VALUES
    (1, 1, 1, 180, 'HAZIR'),
    (2, 6, 1, 250, 'HAZIRLANIYOR'),
    (3, 4, 1, 80, 'TESLIM'),
    (4, 2, 1, 200, 'HAZIRLANIYOR'),
    (5, 1, 1, 180, 'HAZIR'),
    (6, 4, 1, 80, 'IPTAL');
GO
CREATE TABLE DoluMasa (
    CalisanID INT NOT NULL,
    MasaID INT NOT NULL,
    AtamaZamani DATETIME2 DEFAULT GETDATE(),
    
    PRIMARY KEY (CalisanID, MasaID),
    CONSTRAINT FK_DoluMasa_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisan(CalisanID),
    CONSTRAINT FK_DoluMasa_Masa FOREIGN KEY (MasaID) REFERENCES Masa(MasaID)
);
INSERT INTO DoluMasa (CalisanID, MasaID)
VALUES
    (1, 2),
    (1, 4),
    (2, 8),
    (2, 1),
    (1, 6),
    (1, 10);
GO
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
INSERT INTO Mutfak (SiparisDetayID, CalisanID, MutfakSure, MutfakDurum)
VALUES 
    (1, 7, 20, 'HAZIR'),
    (2, 7, 20, 'HAZIRLANIYOR'),
    (3, 7, 10, 'TESLIM'),
    (4, 7, 25, 'HAZIRLANIYOR'),
    (5, 7, 20, 'HAZIR'),
    (6, 7, 10, 'IPTAL');
GO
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
INSERT INTO Odeme (SiparisID, OdemeTutar, OdemeZaman, OdemeYontem, OdemeDurum)
VALUES
    (1, 180, GETDATE(), 'NAKIT', 'ODENDI'),
    (2, 250, GETDATE(), 'KART', 'BEKLEMEDE'),
    (3, 80, GETDATE(), 'QR', 'ODENDI'),
    (4, 200, GETDATE(), 'KART', 'ODENDI'),
    (5, 180, GETDATE(), 'NAKIT', 'ODENDI');
GO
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
    ('Tavuk Gogsu', 'KG', 50, 10, 150),
    ('Kiyma', 'KG', 30, 8, 350),
    ('Makarna', 'KG', 20, 5, 50),
    ('Domates', 'KG', 25, 10, 40),
    ('Sogan', 'KG', 15, 5, 30),
    ('Pirinc', 'KG', 40, 10, 80),
    ('Un', 'KG', 25, 10, 45),
    ('Seker', 'KG', 20, 5, 55),
    ('Tuz', 'KG', 10, 3, 25),
    ('Zeytinyagi', 'LT', 15, 5, 250),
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


CREATE PROCEDURE sp_KullaniciGiris
    @KullaniciAdi NVARCHAR(30),
    @Sifre NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @KullaniciID INT;
    
    SELECT @KullaniciID = KullaniciID 
    FROM Kullanici 
    WHERE KullaniciAdi = @KullaniciAdi 
      AND Sifre = @Sifre 
      AND Durum = 'AKTIF';
    
    IF @KullaniciID IS NOT NULL
    BEGIN
        UPDATE Kullanici SET SonGiris = GETDATE() WHERE KullaniciID = @KullaniciID;
        
        SELECT k.KullaniciID, k.KullaniciAdi, k.Rol, 
               c.CalisanAd, c.CalisanSoyad
        FROM Kullanici k
        LEFT JOIN Calisan c ON k.CalisanID = c.CalisanID
        WHERE k.KullaniciID = @KullaniciID;
    END
    ELSE
    BEGIN
        SELECT NULL AS KullaniciID, 'HATALI' AS Durum;
    END
END;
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
    UPDATE Siparis SET SiparisDurum = 'TESLIM' WHERE SiparisID = @SiparisID;
    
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
    
    INSERT INTO SiparisDetay (SiparisID, MenuID, SiparisAdet, SiparisBirimFiyat, SiparisDetayDurum, DetayNot)
    VALUES (@SiparisID, @MenuID, @Adet, @BirimFiyat, 'HAZIRLANIYOR', @Not);
    
    DECLARE @DetayID INT = SCOPE_IDENTITY();
    
    INSERT INTO Mutfak (SiparisDetayID, CalisanID, MutfakSure, MutfakDurum)
    VALUES (@DetayID, @AsciID, @MenuSure, 'HAZIRLANIYOR');
    
    UPDATE Siparis 
    SET SiparisTutar = (SELECT SUM(SiparisAdet * SiparisBirimFiyat) FROM SiparisDetay WHERE SiparisID = @SiparisID)
    WHERE SiparisID = @SiparisID;
    
    SELECT @DetayID AS SiparisDetayID;
END;
GO
CREATE PROCEDURE sp_SiparisUrunSil
    @SiparisDetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SiparisID INT;
    
    SELECT @SiparisID = SiparisID FROM SiparisDetay WHERE SiparisDetayID = @SiparisDetayID;
    
    DELETE FROM Mutfak WHERE SiparisDetayID = @SiparisDetayID;
    DELETE FROM SiparisDetay WHERE SiparisDetayID = @SiparisDetayID;
    
    UPDATE Siparis 
    SET SiparisTutar = ISNULL((SELECT SUM(SiparisAdet * SiparisBirimFiyat) FROM SiparisDetay WHERE SiparisID = @SiparisID), 0)
    WHERE SiparisID = @SiparisID;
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
    DECLARE @MusteriID INT;
    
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
    
    SELECT SCOPE_IDENTITY() AS RezervasyonID, @MusteriID AS MusteriID;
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
    UPDATE Masa SET MasaDurum = 'REZERVE' WHERE MasaID = @MasaID;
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
    UPDATE Masa SET MasaDurum = 'UYGUN' WHERE MasaID = @MasaID;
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