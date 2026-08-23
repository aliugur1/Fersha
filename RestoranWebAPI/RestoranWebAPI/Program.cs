using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data;
using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// CORS ayarý (web sayfasýndan eriþim için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseStaticFiles();

// Veritabaný baðlantý string'i
string connectionString = "Server=.\\SQLEXPRESS;Database=FERSHA;Trusted_Connection=True;TrustServerCertificate=True;";

// ==================== API ENDPOINTS ====================

// Müsait masalarý getir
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

// Belirli tarihte müsait masalarý getir
app.MapGet("/api/masalar/musait/{tarih}", (string tarih) =>
{
    var masalar = new List<object>();
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();
        string query = @"SELECT m.MasaID, m.MasaKod, m.MasaKapasite 
                        FROM Masa m
                        WHERE m.MasaDurum = 'UYGUN'
                        AND m.MasaID NOT IN (
                            SELECT r.MasaID FROM Rezervasyon r 
                            WHERE CAST(r.RezervasyonBaslangic AS DATE) = @Tarih
                            AND r.RezervasyonDurum IN ('BEKLIYOR', 'ONAYLI')
                        )
                        ORDER BY m.MasaKod";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Tarih", tarih);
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

// Yeni rezervasyon oluþtur
app.MapPost("/api/rezervasyon", async (HttpContext context) =>
{
    var form = await context.Request.ReadFromJsonAsync<RezervasyonModel>();
    if (form == null)
        return Results.BadRequest(new { success = false, message = "Geçersiz veri" });

    try
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // Önce müþteriyi ekle veya bul
            int musteriID = 0;

            // Telefon ile müþteri ara
            string queryMusteri = "SELECT MusteriID FROM Musteri WHERE MusteriTelefon = @Telefon";
            using (SqlCommand cmdMusteri = new SqlCommand(queryMusteri, conn))
            {
                cmdMusteri.Parameters.AddWithValue("@Telefon", form.Telefon ?? "");
                var result = cmdMusteri.ExecuteScalar();
                if (result != null)
                {
                    musteriID = Convert.ToInt32(result);
                }
            }

            // Müþteri yoksa ekle
            if (musteriID == 0)
            {
                string insertMusteri = @"INSERT INTO Musteri (MusteriAd, MusteriSoyad, MusteriTelefon, Musterimail) 
                                        OUTPUT INSERTED.MusteriID 
                                        VALUES (@Ad, @Soyad, @Telefon, @Mail)";
                using (SqlCommand cmdInsert = new SqlCommand(insertMusteri, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@Ad", form.Ad);
                    cmdInsert.Parameters.AddWithValue("@Soyad", form.Soyad);
                    cmdInsert.Parameters.AddWithValue("@Telefon", form.Telefon ?? (object)DBNull.Value);
                    cmdInsert.Parameters.AddWithValue("@Mail", form.Email ?? (object)DBNull.Value);
                    musteriID = (int)cmdInsert.ExecuteScalar();
                }
            }

            // Rezervasyon ekle
            string insertRezervasyon = @"INSERT INTO Rezervasyon 
                                        (MusteriID, MasaID, RezervasyonBaslangic, RezervasyonBitis, RezervasyonKisiSayisi, RezervasyonDurum, RezervasyonNot)
                                        OUTPUT INSERTED.RezervasyonID
                                        VALUES (@MusteriID, @MasaID, @Baslangic, @Bitis, @KisiSayisi, 'BEKLIYOR', @Not)";
            using (SqlCommand cmdRez = new SqlCommand(insertRezervasyon, conn))
            {
                DateTime baslangic = DateTime.Parse(form.Tarih + " " + form.Saat);
                DateTime bitis = baslangic.AddHours(2); // Varsayýlan 2 saat

                cmdRez.Parameters.AddWithValue("@MusteriID", musteriID);
                cmdRez.Parameters.AddWithValue("@MasaID", form.MasaID);
                cmdRez.Parameters.AddWithValue("@Baslangic", baslangic);
                cmdRez.Parameters.AddWithValue("@Bitis", bitis);
                cmdRez.Parameters.AddWithValue("@KisiSayisi", form.KisiSayisi);
                cmdRez.Parameters.AddWithValue("@Not", form.Not ?? (object)DBNull.Value);

                int rezID = (int)cmdRez.ExecuteScalar();

                return Results.Ok(new { success = true, message = "Rezervasyonunuz alýndý!", rezervasyonID = rezID });
            }
        }
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, message = "Hata: " + ex.Message });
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
            cmd.Parameters.AddWithValue("@Telefon", telefon);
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

// Rezervasyon iptal
app.MapDelete("/api/rezervasyon/{id}", (int id) =>
{
    try
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE Rezervasyon SET RezervasyonDurum = 'IPTAL' WHERE RezervasyonID = @ID";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    return Results.Ok(new { success = true, message = "Rezervasyon iptal edildi" });
                else
                    return Results.NotFound(new { success = false, message = "Rezervasyon bulunamadý" });
            }
        }
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, message = ex.Message });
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

// Model sýnýfý
public class RezervasyonModel
{
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public int MasaID { get; set; }
    public string Tarih { get; set; } = "";
    public string Saat { get; set; } = "";
    public int KisiSayisi { get; set; }
    public string? Not { get; set; }
}