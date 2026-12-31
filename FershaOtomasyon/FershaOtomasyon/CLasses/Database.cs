using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FershaOtomasyon.Classes
{
    public class Database
    {
        // Farklı bir sunucu için FERSHA_DB ortam değişkenine bağlantı cümlesini yazın.
        // Örnek formatlar:
        // Local SQLEXPRESS: @"Server=.\SQLEXPRESS;Database=FERSHA;Trusted_Connection=True;"
        // Local SQL Server: @"Server=localhost;Database=FERSHA;Trusted_Connection=True;"
        // SQL Authentication: @"Server=localhost;Database=FERSHA;User Id=sa;Password=yourpassword;"

        private const string VarsayilanBaglanti = @"Server=.\SQLEXPRESS;Database=FERSHA;Trusted_Connection=True;TrustServerCertificate=True;";

        private static readonly string connectionString =
            Environment.GetEnvironmentVariable("FERSHA_DB") is { Length: > 0 } ozel ? ozel : VarsayilanBaglanti;

        /// <summary>
        /// Son çağrı hatasız bittiyse true. Saklı yordamlar satır sayısı döndürmediği için
        /// ekranlar başarı mesajını buna bakarak gösterir.
        /// </summary>
        public static bool SonIslemBasarili { get; private set; }

        private static void HataGoster(Exception ex)
        {
            string mesaj = ex is SqlException sql
                ? sql.Number switch
                {
                    547 => "Bu kayıt başka kayıtlarda kullanıldığı ya da geçersiz bir değer içerdiği için işlem yapılamadı.",
                    2601 or 2627 => "Aynı bilgiyle bir kayıt zaten var.",
                    50001 => sql.Message,
                    _ => "Veritabanı hatası: " + sql.Message
                }
                : "Veritabanı hatası: " + ex.Message;
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Bağlantı al
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // SELECT sorguları için (DataTable döner)
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return dt;
        }

        // INSERT, UPDATE, DELETE için (etkilenen satır sayısı döner)
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int result = 0;
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        result = cmd.ExecuteNonQuery();
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return result;
        }

        // Tek değer dönen sorgular için (COUNT, MAX, vs.)
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        result = cmd.ExecuteScalar();
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return result;
        }

        // Stored Procedure çalıştır (DataTable döner)
        public static DataTable ExecuteProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return dt;
        }

        // Stored Procedure çalıştır (NonQuery)
        public static int ExecuteProcedureNonQuery(string procedureName, SqlParameter[] parameters = null)
        {
            int result = 0;
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        result = cmd.ExecuteNonQuery();
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return result;
        }

        // Birden çok komutu tek işlemde çalıştırır; biri hata verirse hiçbiri kaydedilmez
        public static bool ExecuteTransaction(Action<SqlConnection, SqlTransaction> islem)
        {
            SonIslemBasarili = false;
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tr = conn.BeginTransaction())
                    {
                        islem(conn, tr);
                        tr.Commit();
                    }
                }
                SonIslemBasarili = true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
            return SonIslemBasarili;
        }

        // Bağlantı testi
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}