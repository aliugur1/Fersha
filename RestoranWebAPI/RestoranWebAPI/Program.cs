using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseStaticFiles();

// Bağlantı cümlesi: önce FERSHA_DB ortam değişkeni, yoksa appsettings.json
string connectionString = Environment.GetEnvironmentVariable("FERSHA_DB") is { Length: > 0 } ozel
    ? ozel
    : builder.Configuration.GetConnectionString("Fersha")
        ?? throw new InvalidOperationException("ConnectionStrings:Fersha ayarı bulunamadı.");

// "0555 000 01 01" ve "+90 555 000 01 01" gibi yazımları veritabanındaki 11 haneli biçime çevirir
static string? TelefonDuzelt(string? telefon)
{
    string rakamlar = new string((telefon ?? "").Where(char.IsAsciiDigit).ToArray());
    if (rakamlar.Length == 12 && rakamlar.StartsWith("90")) rakamlar = rakamlar[2..];
    if (rakamlar.Length == 10) rakamlar = "0" + rakamlar;
    return rakamlar.Length == 11 && rakamlar[0] == '0' ? rakamlar : null;
}

// ==================== API ENDPOINTS ====================

// Müsait masaları getir
app.MapGet("/api/masalar", () =>
{
    var masalar = new List<object>();
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();
        string query = "SELECT MasaID, MasaKod, MasaKapasite FROM Masa WHERE MasaDurum = 'UYGUN' ORDER BY MasaKod";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                masalar.Add(new
                {
                    id = reader.GetInt32(0),
                    kod = reader.GetString(1),
                    kapasite = reader.GetInt32(2)
                });
            }
        }
    }
    return Results.Ok(masalar);
});

// Seçilen gün, saat ve kişi sayısına uygun masaları getir
app.MapGet("/api/masalar/musait/{tarih}", (string tarih, string? saat, int? kisi) =>
{
    if (!DateTime.TryParseExact($"{tarih} {saat ?? "00:00"}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime baslangic))
        return Results.BadRequest(new { success = false, message = "Geçersiz tarih veya saat" });

    // Saat verilmezse bütün güne, verilirse iki saatlik aralığa bakılır
    DateTime bitis = saat == null ? baslangic.AddDays(1) : baslangic.AddHours(2);

    var masalar = new List<object>();
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();
        // Masanın şu anki durumu yalnızca hemen başlayacak rezervasyonlarda önemlidir
        string query = @"SELECT m.MasaID, m.MasaKod, m.MasaKapasite 
                        FROM Masa m
                        WHERE m.MasaKapasite >= @Kisi
                        AND (@Baslangic >= DATEADD(HOUR, 2, GETDATE()) OR m.MasaDurum = 'UYGUN')
                        AND NOT EXISTS (
                            SELECT 1 FROM Rezervasyon r 
                            WHERE r.MasaID = m.MasaID
                            AND r.RezervasyonDurum IN ('BEKLIYOR', 'ONAYLI')
                            AND r.RezervasyonBaslangic < @Bitis AND r.RezervasyonBitis > @Baslangic
                        )
                        ORDER BY m.MasaKapasite, m.MasaKod";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Kisi", kisi ?? 1);
            cmd.Parameters.AddWithValue("@Baslangic", baslangic);
            cmd.Parameters.AddWithValue("@Bitis", bitis);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    masalar.Add(new
                    {
                        id = reader.GetInt32(0),
                        kod = reader.GetString(1),
                        kapasite = reader.GetInt32(2)
                    });
                }
            }
        }
    }
    return Results.Ok(masalar);
});

// Yeni rezervasyon oluştur
app.MapPost("/api/rezervasyon", (RezervasyonModel form, ILogger<Program> log) =>
{
    IResult Hata(string mesaj) => Results.BadRequest(new { success = false, message = mesaj });

    string ad = (form.Ad ?? "").Trim(), soyad = (form.Soyad ?? "").Trim();
    string? telefon = TelefonDuzelt(form.Telefon);
    string? email = string.IsNullOrWhiteSpace(form.Email) ? null : form.Email.Trim();
    string? not = string.IsNullOrWhiteSpace(form.Not) ? null : form.Not.Trim();

    if (ad.Length is 0 or > 30 || soyad.Length is 0 or > 30) return Hata("Ad ve soyad 1 ile 30 karakter arasında olmalı.");
    if (telefon == null) return Hata("Telefon numarasını 05XX XXX XX XX biçiminde yazın.");
    if (email?.Length > 50) return Hata("E-posta en fazla 50 karakter olabilir.");
    if (not?.Length > 200) return Hata("Not en fazla 200 karakter olabilir.");
    if (form.KisiSayisi < 1) return Hata("Kişi sayısı en az 1 olmalı.");
    if (!DateTime.TryParseExact($"{form.Tarih} {form.Saat}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime baslangic))
        return Hata("Geçersiz tarih veya saat.");
    if (baslangic <= DateTime.Now) return Hata("Geçmiş bir saat için rezervasyon yapılamaz.");
    DateTime bitis = baslangic.AddHours(2); // Varsayılan 2 saat

    try
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlTransaction tr = conn.BeginTransaction())
            {
                // Masa hâlâ boş mu? Kilit, aynı anda gelen ikinci isteği bekletir
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT CASE
                        WHEN NOT EXISTS (SELECT 1 FROM Masa WITH (UPDLOCK, HOLDLOCK) WHERE MasaID = @MasaID AND MasaKapasite >= @Kisi) THEN 1
                        WHEN EXISTS (SELECT 1 FROM Rezervasyon WITH (UPDLOCK, HOLDLOCK)
                                     WHERE MasaID = @MasaID AND RezervasyonDurum IN ('BEKLIYOR', 'ONAYLI')
                                     AND RezervasyonBaslangic < @Bitis AND RezervasyonBitis > @Baslangic) THEN 2
                        ELSE 0 END", conn, tr))
                {
                    cmd.Parameters.AddWithValue("@MasaID", form.MasaID);
                    cmd.Parameters.AddWithValue("@Kisi", form.KisiSayisi);
                    cmd.Parameters.AddWithValue("@Baslangic", baslangic);
                    cmd.Parameters.AddWithValue("@Bitis", bitis);
                    int durum = (int)cmd.ExecuteScalar();
                    if (durum == 1) return Hata("Seçilen masa bu kişi sayısı için uygun değil.");
                    if (durum == 2) return Hata("Bu masa az önce doldu, lütfen başka bir masa seçin.");
                }

                // Telefon ile müşteriyi bul, yoksa ekle
                int musteriID;
                using (SqlCommand cmd = new SqlCommand("SELECT MusteriID FROM Musteri WHERE MusteriTelefon = @Telefon", conn, tr))
                {
                    cmd.Parameters.AddWithValue("@Telefon", telefon);
                    musteriID = (int?)cmd.ExecuteScalar() ?? 0;
                }

                if (musteriID == 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Musteri (MusteriAd, MusteriSoyad, MusteriTelefon, MusteriMail) 
                          OUTPUT INSERTED.MusteriID 
                          VALUES (@Ad, @Soyad, @Telefon, @Mail)", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@Ad", ad);
                        cmd.Parameters.AddWithValue("@Soyad", soyad);
                        cmd.Parameters.AddWithValue("@Telefon", telefon);
                        cmd.Parameters.AddWithValue("@Mail", email ?? (object)DBNull.Value);
                        musteriID = (int)cmd.ExecuteScalar();
                    }
                }

                // Rezervasyon ekle
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Rezervasyon 
                      (MusteriID, MasaID, RezervasyonBaslangic, RezervasyonBitis, RezervasyonKisiSayisi, RezervasyonDurum, RezervasyonNot)
                      OUTPUT INSERTED.RezervasyonID
                      VALUES (@MusteriID, @MasaID, @Baslangic, @Bitis, @KisiSayisi, 'BEKLIYOR', @Not)", conn, tr))
                {
                    cmd.Parameters.AddWithValue("@MusteriID", musteriID);
                    cmd.Parameters.AddWithValue("@MasaID", form.MasaID);
                    cmd.Parameters.AddWithValue("@Baslangic", baslangic);
                    cmd.Parameters.AddWithValue("@Bitis", bitis);
                    cmd.Parameters.AddWithValue("@KisiSayisi", form.KisiSayisi);
                    cmd.Parameters.AddWithValue("@Not", not ?? (object)DBNull.Value);

                    int rezID = (int)cmd.ExecuteScalar();
                    tr.Commit();
                    return Results.Ok(new { success = true, message = "Rezervasyonunuz alındı!", rezervasyonID = rezID });
                }
            }
        }
    }
    catch (SqlException ex)
    {
        log.LogError(ex, "Rezervasyon kaydedilemedi");
        return Results.Json(new { success = false, message = "Rezervasyon kaydedilemedi, lütfen tekrar deneyin." }, statusCode: 500);
    }
});

// Rezervasyon sorgula (telefon ile)
app.MapGet("/api/rezervasyon/sorgula/{telefon}", (string telefon) =>
{
    var rezervasyonlar = new List<object>();
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();
        string query = @"SELECT r.RezervasyonID, m.MasaKod, r.RezervasyonBaslangic, 
                        r.RezervasyonKisiSayisi, r.RezervasyonDurum
                        FROM Rezervasyon r
                        INNER JOIN Masa m ON r.MasaID = m.MasaID
                        INNER JOIN Musteri mu ON r.MusteriID = mu.MusteriID
                        WHERE mu.MusteriTelefon = @Telefon
                        AND r.RezervasyonBaslangic >= GETDATE()
                        ORDER BY r.RezervasyonBaslangic";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Telefon", TelefonDuzelt(telefon) ?? "");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    rezervasyonlar.Add(new
                    {
                        id = reader.GetInt32(0),
                        masa = reader.GetString(1),
                        tarih = reader.GetDateTime(2).ToString("dd.MM.yyyy HH:mm"),
                        kisiSayisi = reader.GetInt32(3),
                        durum = reader.GetString(4)
                    });
                }
            }
        }
    }
    return Results.Ok(rezervasyonlar);
});

// Rezervasyon iptal: numara tahmin edilerek başkasınınki silinmesin diye telefon da eşleşmeli
app.MapDelete("/api/rezervasyon/{id}", (int id, string? telefon, ILogger<Program> log) =>
{
    try
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = @"UPDATE r SET RezervasyonDurum = 'IPTAL'
                            FROM Rezervasyon r
                            INNER JOIN Musteri m ON r.MusteriID = m.MusteriID
                            WHERE r.RezervasyonID = @ID AND m.MusteriTelefon = @Telefon
                            AND r.RezervasyonDurum <> 'IPTAL' AND r.RezervasyonBaslangic >= GETDATE()";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Telefon", TelefonDuzelt(telefon) ?? "");
                return cmd.ExecuteNonQuery() > 0
                    ? Results.Ok(new { success = true, message = "Rezervasyon iptal edildi" })
                    : Results.NotFound(new { success = false, message = "Rezervasyon bulunamadı" });
            }
        }
    }
    catch (SqlException ex)
    {
        log.LogError(ex, "Rezervasyon iptal edilemedi");
        return Results.Json(new { success = false, message = "Rezervasyon iptal edilemedi, lütfen tekrar deneyin." }, statusCode: 500);
    }
});

// Tüm menüyü kategorilere göre getir
app.MapGet("/api/menu", () =>
{
    var menu = new Dictionary<string, List<object>>();

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();

        // Kategorileri al
        string queryKategori = "SELECT KategoriID, KategoriAd FROM Kategori ORDER BY KategoriSira";
        var kategoriler = new List<(int id, string ad)>();

        using (SqlCommand cmd = new SqlCommand(queryKategori, conn))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                kategoriler.Add((reader.GetInt32(0), reader.GetString(1)));
            }
        }

        // Her kategori için ürünleri al
        foreach (var kategori in kategoriler)
        {
            var urunler = new List<object>();
            string queryUrun = @"SELECT MenuDetay, MenuTutar, MenuStokDurum 
                                FROM Menu 
                                WHERE KategoriID = @KategoriID AND MenuStokDurum = 'VAR'
                                ORDER BY MenuDetay";

            using (SqlCommand cmd = new SqlCommand(queryUrun, conn))
            {
                cmd.Parameters.AddWithValue("@KategoriID", kategori.id);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        urunler.Add(new
                        {
                            ad = reader.GetString(0),
                            fiyat = reader.GetDecimal(1)
                        });
                    }
                }
            }

            if (urunler.Count > 0)
            {
                menu[kategori.ad] = urunler;
            }
        }
    }

    return Results.Ok(menu);
});

// Kategoriye göre menüyü getir
app.MapGet("/api/menu/kategori/{kategoriId}", (int kategoriId) =>
{
    var urunler = new List<object>();

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();
        string query = @"SELECT MenuDetay, MenuTutar 
                        FROM Menu 
                        WHERE KategoriID = @KategoriID AND MenuStokDurum = 'VAR'
                        ORDER BY MenuDetay";

        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@KategoriID", kategoriId);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    urunler.Add(new
                    {
                        ad = reader.GetString(0),
                        fiyat = reader.GetDecimal(1)
                    });
                }
            }
        }
    }

    return Results.Ok(urunler);
});

// Ana sayfa
app.MapGet("/", () => Results.Redirect("/menu.html"));

app.Run();

// Model sınıfı
public class RezervasyonModel
{
    public string? Ad { get; set; } = "";
    public string? Soyad { get; set; } = "";
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public int MasaID { get; set; }
    public string Tarih { get; set; } = "";
    public string Saat { get; set; } = "";
    public int KisiSayisi { get; set; }
    public string? Not { get; set; }
}
