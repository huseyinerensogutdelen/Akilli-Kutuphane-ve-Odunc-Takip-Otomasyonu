using System;
using System.Data;
using Npgsql;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Host=ep-silent-tooth-aqc2ceyi.c-8.us-east-1.aws.neon.tech;Database=neondb;Username=neondb_owner;Password=npg_Vv4AnIDyUqr3;SslMode=Require;Pooling=true;MinPoolSize=2;MaxPoolSize=10;ConnectionIdleLifetime=300;Timeout=15;Command Timeout=30;";

        // In-memory book cover cache to avoid re-reading files
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Image> _coverCache = new System.Collections.Concurrent.ConcurrentDictionary<string, Image>();

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        
        public static void InitializeDatabase()
        {
            try
            {
                CreateTablesAndInitialData();
                UpdateExistingDatabaseSchemaAndData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı oluşturulurken hata oluştu: " + ex.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CreateTablesAndInitialData()
        {
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();

                string createKitaplarTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Kitaplar (
                        KitapID SERIAL PRIMARY KEY,
                        ISBN VARCHAR(50) NOT NULL,
                        KitapAdi VARCHAR(255) NOT NULL,
                        Yazar VARCHAR(255) NOT NULL,
                        SayfaSayisi INT NOT NULL,
                        YayinEvi VARCHAR(255),
                        BasimYili INT,
                        Tur VARCHAR(100) DEFAULT 'Genel',
                        MevcutStok INT NOT NULL,
                        EklemeTarihi TIMESTAMP,
                        AktifMi BOOLEAN DEFAULT TRUE
                    )";

                using (NpgsqlCommand cmd = new NpgsqlCommand(createKitaplarTableQuery, conn)) { cmd.ExecuteNonQuery(); }

                string createKullanicilarTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        KullaniciID SERIAL PRIMARY KEY,
                        Ad VARCHAR(100) NOT NULL,
                        Soyad VARCHAR(100) NOT NULL,
                        KullaniciAdi VARCHAR(50) UNIQUE NOT NULL,
                        Sifre VARCHAR(255) NOT NULL,
                        Rol VARCHAR(20) DEFAULT 'Uye',
                        ToplamCeza DECIMAL(18,2) DEFAULT 0
                    )";
                    
                using (NpgsqlCommand cmd = new NpgsqlCommand(createKullanicilarTableQuery, conn)) { cmd.ExecuteNonQuery(); }

                string createOduncIslemleriTableQuery = @"
                    CREATE TABLE IF NOT EXISTS OduncIslemleri (
                        IslemID SERIAL PRIMARY KEY,
                        KullaniciID INT REFERENCES Kullanicilar(KullaniciID),
                        KitapID INT REFERENCES Kitaplar(KitapID),
                        AlisTarihi TIMESTAMP NOT NULL,
                        SonTeslimTarihi TIMESTAMP NOT NULL,
                        TeslimTarihi TIMESTAMP NULL,
                        Durum VARCHAR(50) NOT NULL,
                        UygulananCeza DECIMAL(18,2) DEFAULT 0
                    )";
                    
                using (NpgsqlCommand cmd = new NpgsqlCommand(createOduncIslemleriTableQuery, conn)) { cmd.ExecuteNonQuery(); }

                string createFavorilerTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Favoriler (
                        FavoriID SERIAL PRIMARY KEY,
                        KullaniciID INT REFERENCES Kullanicilar(KullaniciID),
                        KitapID INT REFERENCES Kitaplar(KitapID),
                        EklemeTarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        CONSTRAINT UQ_Kullanici_Kitap UNIQUE (KullaniciID, KitapID)
                    )";

                using (NpgsqlCommand cmd = new NpgsqlCommand(createFavorilerTableQuery, conn)) { cmd.ExecuteNonQuery(); }

                // Check if we need to insert initial data
                using (NpgsqlCommand checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM Kullanicilar", conn))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        InsertInitialData(conn);
                    }
                }
            }
        }

        private static void InsertInitialData(NpgsqlConnection conn)
        {
            // === ROMAN ===
            string insertRoman = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-07-1938-7', 'Şeker Portakalı', 'José Mauro de Vasconcelos', 183, 'Can Yayınları', 2000, 'Roman', 15, '2026-05-18 10:00:00', TRUE),
                ('978-975-07-2157-1', 'Simyacı', 'Paulo Coelho', 188, 'Can Yayınları', 2010, 'Roman', 8, '2026-05-18 10:05:00', TRUE),
                ('978-975-08-0294-2', 'Kürk Mantolu Madonna', 'Sabahattin Ali', 160, 'Yapı Kredi Yayınları', 1998, 'Roman', 20, '2026-05-18 10:10:00', TRUE),
                ('978-605-332-607-6', 'Sefiller', 'Victor Hugo', 1700, 'İş Bankası Yayınları', 2017, 'Roman', 2, '2026-05-18 10:35:00', TRUE),
                ('978-975-07-1856-4', 'Yüzyıllık Yalnızlık', 'Gabriel García Márquez', 461, 'Can Yayınları', 2016, 'Roman', 7, '2026-05-18 10:40:00', TRUE),
                ('978-975-07-3001-5', 'İnce Memed', 'Yaşar Kemal', 436, 'Yapı Kredi Yayınları', 2005, 'Roman', 10, '2026-05-18 11:00:00', TRUE),
                ('978-975-07-3002-2', 'Çalıkuşu', 'Reşat Nuri Güntekin', 504, 'İnkılap Kitabevi', 2003, 'Roman', 12, '2026-05-18 11:05:00', TRUE),
                ('978-975-07-3003-9', 'Anna Karenina', 'Lev Tolstoy', 864, 'İş Bankası Yayınları', 2014, 'Roman', 6, '2026-05-18 11:10:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertRoman, conn)) { cmd.ExecuteNonQuery(); }

            // === KLASIK ===
            string insertKlasik = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-605-360-611-6', 'Suç ve Ceza', 'Fyodor Dostoyevski', 687, 'İş Bankası Yayınları', 2015, 'Klasik', 5, '2026-05-18 10:15:00', TRUE),
                ('978-605-360-703-8', 'Satranç', 'Stefan Zweig', 83, 'İş Bankası Yayınları', 2018, 'Klasik', 30, '2026-05-18 10:45:00', TRUE),
                ('978-975-07-3004-6', 'Karamazov Kardeşler', 'Fyodor Dostoyevski', 957, 'İş Bankası Yayınları', 2016, 'Klasik', 4, '2026-05-18 11:15:00', TRUE),
                ('978-975-07-3005-3', 'Don Kişot', 'Miguel de Cervantes', 1056, 'Yapı Kredi Yayınları', 2012, 'Klasik', 3, '2026-05-18 11:20:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertKlasik, conn)) { cmd.ExecuteNonQuery(); }

            // === DISTOPYA ===
            string insertDistopya = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-342-031-6', '1984', 'George Orwell', 352, 'Can Yayınları', 2018, 'Distopya', 12, '2026-05-18 10:20:00', TRUE),
                ('978-975-07-1853-3', 'Hayvan Çiftliği', 'George Orwell', 152, 'Can Yayınları', 2019, 'Distopya', 25, '2026-05-18 10:25:00', TRUE),
                ('978-975-07-3006-0', 'Cesur Yeni Dünya', 'Aldous Huxley', 288, 'İş Bankası Yayınları', 2017, 'Distopya', 9, '2026-05-18 11:25:00', TRUE),
                ('978-975-07-3007-7', 'Fahrenheit 451', 'Ray Bradbury', 192, 'İş Bankası Yayınları', 2019, 'Distopya', 14, '2026-05-18 11:30:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertDistopya, conn)) { cmd.ExecuteNonQuery(); }

            // === BILIM KURGU ===
            string insertBilimKurgu = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-342-436-9', 'Otostopçunun Galaksi Rehberi', 'Douglas Adams', 224, 'Kabalcı Yayınevi', 2012, 'Bilim Kurgu', 3, '2026-05-18 10:30:00', TRUE),
                ('978-975-07-3008-4', 'Dune', 'Frank Herbert', 412, 'İthaki Yayınları', 2020, 'Bilim Kurgu', 8, '2026-05-18 11:35:00', TRUE),
                ('978-975-07-3009-1', 'Solaris', 'Stanisław Lem', 214, 'İş Bankası Yayınları', 2018, 'Bilim Kurgu', 6, '2026-05-18 11:40:00', TRUE),
                ('978-975-07-3010-7', 'Neuromancer', 'William Gibson', 288, 'Altıkırkbeş Yayınları', 2019, 'Bilim Kurgu', 5, '2026-05-18 11:45:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertBilimKurgu, conn)) { cmd.ExecuteNonQuery(); }

            // === ŞİİR ===
            string insertSiir = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-07-3011-4', 'Seyir Defteri', 'Turgut Uyar', 128, 'Yapı Kredi Yayınları', 2010, 'Şiir', 18, '2026-05-18 12:00:00', TRUE),
                ('978-975-07-3012-1', 'Otuz Beş Yaş', 'Cahit Sıtkı Tarancı', 96, 'Can Yayınları', 2015, 'Şiir', 22, '2026-05-18 12:05:00', TRUE),
                ('978-975-07-3013-8', 'Kaldırımlar', 'Necip Fazıl Kısakürek', 144, 'Büyük Doğu Yayınları', 2012, 'Şiir', 15, '2026-05-18 12:10:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertSiir, conn)) { cmd.ExecuteNonQuery(); }

            // === TARIH ===
            string insertTarih = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-07-3014-5', 'Nutuk', 'Mustafa Kemal Atatürk', 543, 'İş Bankası Yayınları', 2019, 'Tarih', 20, '2026-05-18 12:15:00', TRUE),
                ('978-975-07-3015-2', 'Sapiens', 'Yuval Noah Harari', 464, 'Kolektif Kitap', 2020, 'Tarih', 11, '2026-05-18 12:20:00', TRUE),
                ('978-975-07-3016-9', 'Bir Ömrün Öyküsü', 'İlber Ortaylı', 320, 'Kronik Kitap', 2021, 'Tarih', 8, '2026-05-18 12:25:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertTarih, conn)) { cmd.ExecuteNonQuery(); }

            // === FELSEFE ===
            string insertFelsefe = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-07-3017-6', 'Sofie''nin Dünyası', 'Jostein Gaarder', 530, 'Pan Yayıncılık', 2013, 'Felsefe', 9, '2026-05-18 12:30:00', TRUE),
                ('978-975-07-3018-3', 'Yabancı', 'Albert Camus', 120, 'Can Yayınları', 2018, 'Felsefe', 16, '2026-05-18 12:35:00', TRUE),
                ('978-975-07-3019-0', 'Veba', 'Albert Camus', 304, 'Can Yayınları', 2017, 'Felsefe', 7, '2026-05-18 12:40:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertFelsefe, conn)) { cmd.ExecuteNonQuery(); }

            // === POLISIYE ===
            string insertPolisiye = @"
                INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi)
                VALUES 
                ('978-975-07-3020-6', 'Sherlock Holmes Seçme Hikayeler', 'Arthur Conan Doyle', 368, 'İş Bankası Yayınları', 2018, 'Polisiye', 13, '2026-05-18 12:45:00', TRUE),
                ('978-975-07-3021-3', 'Doğu Ekspresinde Cinayet', 'Agatha Christie', 256, 'Altın Kitaplar', 2019, 'Polisiye', 10, '2026-05-18 12:50:00', TRUE),
                ('978-975-07-3022-0', 'Da Vinci Şifresi', 'Dan Brown', 489, 'Altın Kitaplar', 2016, 'Polisiye', 7, '2026-05-18 12:55:00', TRUE)";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertPolisiye, conn)) { cmd.ExecuteNonQuery(); }

            // Kullanıcılar
            string insertUsersQuery = @"
                INSERT INTO Kullanicilar (Ad, Soyad, KullaniciAdi, Sifre, Rol)
                VALUES
                ('Admin', 'Yonetici', 'admin', 'admin123', 'Admin'),
                ('Eren', 'Kullanici', 'eren', '1234', 'Uye')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(insertUsersQuery, conn)) { cmd.ExecuteNonQuery(); }
        }

        public static DataTable GetKitaplar(string aramaMetni = "", string tur = "")
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT kitapid AS ""KitapID"", isbn AS ""ISBN"", kitapadi AS ""KitapAdi"", yazar AS ""Yazar"", sayfasayisi AS ""SayfaSayisi"", yayinevi AS ""YayinEvi"", basimyili AS ""BasimYili"", tur AS ""Tur"", mevcutstok AS ""MevcutStok"", eklemetarihi AS ""EklemeTarihi"", aktifmi AS ""AktifMi"" FROM Kitaplar WHERE AktifMi = TRUE"; 
                    
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        query += " AND (KitapAdi ILIKE @arama OR Yazar ILIKE @arama)";
                    }

                    if (!string.IsNullOrEmpty(tur))
                    {
                        query += " AND Tur = @tur";
                    }

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(aramaMetni))
                        {
                            cmd.Parameters.AddWithValue("@arama", "%" + aramaMetni + "%");
                        }
                        if (!string.IsNullOrEmpty(tur))
                        {
                            cmd.Parameters.AddWithValue("@tur", tur);
                        }

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static System.Collections.Generic.List<string> GetKitapTurleri()
        {
            var turler = new System.Collections.Generic.List<string>();
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT DISTINCT Tur FROM Kitaplar WHERE AktifMi = TRUE AND Tur IS NOT NULL ORDER BY Tur";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                turler.Add(reader["Tur"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Türler çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return turler;
        }

        public static bool KitapEkle(string isbn, string ad, string yazar, int sayfa, string yayinEvi, int yil, int stok, string tur = "Genel")
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Kitaplar (ISBN, KitapAdi, Yazar, SayfaSayisi, YayinEvi, BasimYili, Tur, MevcutStok, EklemeTarihi, AktifMi) 
                                     VALUES (@isbn, @ad, @yazar, @sayfa, @yayinevi, @yil, @tur, @stok, @tarih, TRUE)";
                    
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@yazar", yazar);
                        cmd.Parameters.AddWithValue("@sayfa", sayfa);
                        cmd.Parameters.AddWithValue("@yayinevi", yayinEvi);
                        cmd.Parameters.AddWithValue("@yil", yil);
                        cmd.Parameters.AddWithValue("@stok", stok);
                        cmd.Parameters.AddWithValue("@tur", tur);
                        cmd.Parameters.AddWithValue("@tarih", DateTime.Now);

                        int sonuc = cmd.ExecuteNonQuery();
                        return sonuc > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool KitapGuncelle(int id, string isbn, string ad, string yazar, int sayfa, string yayinEvi, int yil, int stok, string tur = "Genel")
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Kitaplar SET 
                                     ISBN = @isbn, KitapAdi = @ad, Yazar = @yazar, SayfaSayisi = @sayfa, 
                                     YayinEvi = @yayinevi, BasimYili = @yil, MevcutStok = @stok, Tur = @tur 
                                     WHERE KitapID = @id";
                    
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@yazar", yazar);
                        cmd.Parameters.AddWithValue("@sayfa", sayfa);
                        cmd.Parameters.AddWithValue("@yayinevi", yayinEvi);
                        cmd.Parameters.AddWithValue("@yil", yil);
                        cmd.Parameters.AddWithValue("@stok", stok);
                        cmd.Parameters.AddWithValue("@tur", tur);
                        cmd.Parameters.AddWithValue("@id", id);

                        int sonuc = cmd.ExecuteNonQuery();
                        return sonuc > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool KitapSil(int id)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Kitaplar WHERE KitapID = @id";
                    
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        int sonuc = cmd.ExecuteNonQuery();
                        return sonuc > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GirisYap(string kullaniciAdi, string sifre)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT kullaniciid AS ""KullaniciID"", ad AS ""Ad"", soyad AS ""Soyad"", kullaniciadi AS ""KullaniciAdi"", sifre AS ""Sifre"", rol AS ""Rol"", toplamceza AS ""ToplamCeza"" FROM Kullanicilar WHERE KullaniciAdi = @ka AND Sifre = @sifre";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ka", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message);
            }
            return dt;
        }

        public static bool KullaniciKayit(string ad, string soyad, string kullaniciAdi, string sifre)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Kullanicilar (Ad, Soyad, KullaniciAdi, Sifre, Rol) VALUES (@ad, @soyad, @ka, @sifre, 'Uye')";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);
                        cmd.Parameters.AddWithValue("@ka", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        int sonuc = cmd.ExecuteNonQuery();
                        return sonuc > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
                return false;
            }
        }

        public static bool KitapOduncAl(int kullaniciId, int kitapId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    // Önce stok ve tür kontrolü
                    string stokQuery = "SELECT MevcutStok, Tur FROM Kitaplar WHERE KitapID = @kid";
                    int stok = 0;
                    string tur = "Genel";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(stokQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                stok = Convert.ToInt32(reader["MevcutStok"]);
                                tur = reader["Tur"].ToString();
                            }
                        }
                    }

                    if (stok <= 0) return false;

                    DateTime alisTarihi = DateTime.Now;
                    DateTime teslimTarihi = tur == "Sözlük" ? alisTarihi.AddHours(6) : alisTarihi.AddDays(30);

                    // Ödünç ekle
                    string insertQuery = @"INSERT INTO OduncIslemleri (KullaniciID, KitapID, AlisTarihi, SonTeslimTarihi, Durum) 
                                           VALUES (@uid, @kid, @alis, @teslim, 'Oduncte')";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        cmd.Parameters.AddWithValue("@alis", alisTarihi);
                        cmd.Parameters.AddWithValue("@teslim", teslimTarihi);
                        cmd.ExecuteNonQuery();
                    }

                    // Stoğu 1 azalt
                    string updateStokQuery = "UPDATE Kitaplar SET MevcutStok = MevcutStok - 1 WHERE KitapID = @kid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(updateStokQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç alma hatası: " + ex.Message);
                return false;
            }
        }

        public static bool KitapIadeEt(int islemId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // İşlem bilgilerini ve kitap türünü al
                    string infoQuery = @"SELECT o.kullaniciid AS ""KullaniciID"", o.kitapid AS ""KitapID"", o.sonteslimtarihi AS ""SonTeslimTarihi"", k.tur AS ""Tur"" 
                                         FROM OduncIslemleri o 
                                         INNER JOIN Kitaplar k ON o.KitapID = k.KitapID 
                                         WHERE o.IslemID = @iid AND o.Durum = 'Oduncte'";
                    int kullaniciId = 0, kitapId = 0;
                    DateTime sonTeslim = DateTime.Now;
                    string tur = "";
                    bool bulundu = false;

                    using (NpgsqlCommand cmd = new NpgsqlCommand(infoQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@iid", islemId);
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                kullaniciId = Convert.ToInt32(reader["KullaniciID"]);
                                kitapId = Convert.ToInt32(reader["KitapID"]);
                                sonTeslim = Convert.ToDateTime(reader["SonTeslimTarihi"]);
                                tur = reader["Tur"].ToString();
                                bulundu = true;
                            }
                        }
                    }

                    if (!bulundu) return false;

                    decimal ceza = 0;
                    if (DateTime.Now > sonTeslim)
                    {
                        if (tur == "Sözlük")
                        {
                            TimeSpan gecikme = DateTime.Now - sonTeslim;
                            // Kesirli saat bazlı ceza hesaplama (örn 1.5 saat = 75 TL)
                            ceza = (decimal)(gecikme.TotalHours * 50.0);
                        }
                        else
                        {
                            ceza = 1000; // Normal kitaplar için standart ceza
                        }
                        
                        // Kullanıcının toplam cezasını güncelle
                        string updateKullaniciQuery = "UPDATE Kullanicilar SET ToplamCeza = ToplamCeza + @ceza WHERE KullaniciID = @uid";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(updateKullaniciQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ceza", ceza);
                            cmd.Parameters.AddWithValue("@uid", kullaniciId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // İşlemi güncelle
                    string updateIslemQuery = "UPDATE OduncIslemleri SET TeslimTarihi = @teslim, Durum = 'TeslimEdildi', UygulananCeza = @ceza WHERE IslemID = @iid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(updateIslemQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@teslim", DateTime.Now);
                        cmd.Parameters.AddWithValue("@ceza", ceza);
                        cmd.Parameters.AddWithValue("@iid", islemId);
                        cmd.ExecuteNonQuery();
                    }

                    // Stoğu 1 artır
                    string updateStokQuery = "UPDATE Kitaplar SET MevcutStok = MevcutStok + 1 WHERE KitapID = @kid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(updateStokQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade hatası: " + ex.Message);
                return false;
            }
        }
        
        public static DataTable GetAllKullaniciOduncDurumlari()
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            kullaniciid AS ""KullaniciID"",
                            ad AS ""Ad"",
                            soyad AS ""Soyad"",
                            ad || ' ' || soyad as ""AdSoyad"",
                            kullaniciadi AS ""KullaniciAdi"",
                            rol AS ""Rol"",
                            toplamceza AS ""ToplamCeza""
                        FROM Kullanicilar
                        ORDER BY Rol ASC, Ad ASC";
                        
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı listesi çekilirken hata oluştu: " + ex.Message);
            }
            return dt;
        }

        public static bool UpdateKullanici(int kullaniciId, string ad, string soyad, string rol, decimal ceza)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Kullanicilar SET Ad = @ad, Soyad = @soyad, Rol = @rol, ToplamCeza = @ceza WHERE KullaniciID = @uid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);
                        cmd.Parameters.AddWithValue("@rol", rol);
                        cmd.Parameters.AddWithValue("@ceza", ceza);
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        cmd.ExecuteNonQuery();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı güncellenirken hata oluştu: " + ex.Message);
                return false;
            }
        }

        public static bool DeleteKullanici(int kullaniciId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (NpgsqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Kullanıcının aktif ödünç aldığı kitapların mevcut stoklarını 1 artıralım (Çünkü kullanıcı siliniyor, kitaplar iade edilmiş sayılır/boşa çıkar)
                            string selectActive = "SELECT kitapid AS \"KitapID\" FROM OduncIslemleri WHERE KullaniciID = @uid AND Durum = 'Oduncte'";
                            System.Collections.Generic.List<int> kitapIds = new System.Collections.Generic.List<int>();
                            using (NpgsqlCommand cmdSelect = new NpgsqlCommand(selectActive, conn, trans))
                            {
                                cmdSelect.Parameters.AddWithValue("@uid", kullaniciId);
                                using (NpgsqlDataReader reader = cmdSelect.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        kitapIds.Add(Convert.ToInt32(reader["KitapID"]));
                                    }
                                }
                            }

                            foreach (int kitapId in kitapIds)
                            {
                                string updateStok = "UPDATE Kitaplar SET MevcutStok = MevcutStok + 1 WHERE KitapID = @kid";
                                using (NpgsqlCommand cmdUpdate = new NpgsqlCommand(updateStok, conn, trans))
                                {
                                    cmdUpdate.Parameters.AddWithValue("@kid", kitapId);
                                    cmdUpdate.ExecuteNonQuery();
                                }
                            }

                            // 2. Kullanıcının tüm ödünç işlemlerini silelim
                            string deleteLoans = "DELETE FROM OduncIslemleri WHERE KullaniciID = @uid";
                            using (NpgsqlCommand cmdDeleteLoans = new NpgsqlCommand(deleteLoans, conn, trans))
                            {
                                cmdDeleteLoans.Parameters.AddWithValue("@uid", kullaniciId);
                                cmdDeleteLoans.ExecuteNonQuery();
                            }

                            // 3. Kullanıcıyı silelim
                            string deleteUser = "DELETE FROM Kullanicilar WHERE KullaniciID = @uid";
                            using (NpgsqlCommand cmdDeleteUser = new NpgsqlCommand(deleteUser, conn, trans))
                            {
                                cmdDeleteUser.Parameters.AddWithValue("@uid", kullaniciId);
                                cmdDeleteUser.ExecuteNonQuery();
                            }

                            trans.Commit();
                            return true;
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı silinirken hata oluştu: " + ex.Message);
                return false;
            }
        }

        public static DataRow GetKullaniciDetay(int kullaniciId)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT kullaniciid AS ""KullaniciID"", ad AS ""Ad"", soyad AS ""Soyad"", kullaniciadi AS ""KullaniciAdi"", rol AS ""Rol"", toplamceza AS ""ToplamCeza"" 
                        FROM Kullanicilar 
                        WHERE KullaniciID = @uid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı detayları çekilirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static DataTable GetKullaniciOduncGecmisi(int kullaniciId)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT o.islemid AS ""IslemID"", k.kitapadi AS ""KitapAdi"", k.yazar AS ""Yazar"", o.alistarihi AS ""AlisTarihi"", o.sonteslimtarihi AS ""SonTeslimTarihi"", o.teslimtarihi AS ""TeslimTarihi"", o.durum AS ""Durum"", o.uygulananceza AS ""UygulananCeza"" 
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        WHERE o.KullaniciID = @uid
                        ORDER BY o.AlisTarihi DESC";
                        
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş çekilirken hata oluştu: " + ex.Message);
            }
            return dt;
        }

        public static DataTable GetKullaniciAktifOduncKitaplari(int kullaniciId)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT o.islemid AS ""IslemID"", k.kitapid AS ""KitapID"", k.kitapadi AS ""KitapAdi"", o.alistarihi AS ""AlisTarihi"", o.sonteslimtarihi AS ""SonTeslimTarihi"" 
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        WHERE o.KullaniciID = @uid AND o.Durum = 'Oduncte'
                        ORDER BY o.AlisTarihi DESC";
                        
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aktif ödünçler çekilirken hata oluştu: " + ex.Message);
            }
            return dt;
        }

        public static void SetFormIcon(System.Windows.Forms.Form form)
        {
            try
            {
                string iconPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_icon.ico");
                if (System.IO.File.Exists(iconPath))
                {
                    form.Icon = new System.Drawing.Icon(iconPath);
                }
            }
            catch
            {
                // Ignore any icon load errors to prevent app crashes
            }
        }

        private static void UpdateExistingDatabaseSchemaAndData()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Favoriler table is already created properly in CreateTablesAndInitialData

                    // 2. Update category from "Siir" to "Şiir"
                    string updateGenreQuery = "UPDATE Kitaplar SET Tur = 'Şiir' WHERE Tur = 'Şiir'";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(updateGenreQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Update existing books to Turkish characters using ISBN
                    var updates = new System.Collections.Generic.Dictionary<string, (string title, string author, string yayinevi)>
                    {
                        { "978-975-07-1938-7", ("Şeker Portakalı", "José Mauro de Vasconcelos", "Can Yayınları") },
                        { "978-975-07-2157-1", ("Simyacı", "Paulo Coelho", "Can Yayınları") },
                        { "978-975-08-0294-2", ("Kürk Mantolu Madonna", "Sabahattin Ali", "Yapı Kredi Yayınları") },
                        { "978-605-332-607-6", ("Sefiller", "Victor Hugo", "İş Bankası Yayınları") },
                        { "978-975-07-1856-4", ("Yüzyıllık Yalnızlık", "Gabriel García Márquez", "Can Yayınları") },
                        { "978-975-07-3001-5", ("İnce Memed", "Yaşar Kemal", "Yapı Kredi Yayınları") },
                        { "978-975-07-3002-2", ("Çalıkuşu", "Reşat Nuri Güntekin", "İnkılap Kitabevi") },
                        { "978-975-07-3003-9", ("Anna Karenina", "Lev Tolstoy", "İş Bankası Yayınları") },
                        { "978-605-360-611-6", ("Suç ve Ceza", "Fyodor Dostoyevski", "İş Bankası Yayınları") },
                        { "978-605-360-703-8", ("Satranç", "Stefan Zweig", "İş Bankası Yayınları") },
                        { "978-975-07-3004-6", ("Karamazov Kardeşler", "Fyodor Dostoyevski", "İş Bankası Yayınları") },
                        { "978-975-07-3005-3", ("Don Kişot", "Miguel de Cervantes", "Yapı Kredi Yayınları") },
                        { "978-975-342-031-6", ("1984", "George Orwell", "Can Yayınları") },
                        { "978-975-07-1853-3", ("Hayvan Çiftliği", "George Orwell", "Can Yayınları") },
                        { "978-975-07-3006-0", ("Cesur Yeni Dünya", "Aldous Huxley", "İş Bankası Yayınları") },
                        { "978-975-07-3007-7", ("Fahrenheit 451", "Ray Bradbury", "İş Bankası Yayınları") },
                        { "978-975-342-436-9", ("Otostopçunun Galaksi Rehberi", "Douglas Adams", "Kabalcı Yayınevi") },
                        { "978-975-07-3008-4", ("Dune", "Frank Herbert", "İthaki Yayınları") },
                        { "978-975-07-3009-1", ("Solaris", "Stanisław Lem", "İş Bankası Yayınları") },
                        { "978-975-07-3010-7", ("Neuromancer", "William Gibson", "Altıkırkbeş Yayınları") },
                        { "978-975-07-3011-4", ("Seyir Defteri", "Turgut Uyar", "Yapı Kredi Yayınları") },
                        { "978-975-07-3012-1", ("Otuz Beş Yaş", "Cahit Sıtkı Tarancı", "Can Yayınları") },
                        { "978-975-07-3013-8", ("Kaldırımlar", "Necip Fazıl Kısakürek", "Büyük Doğu Yayınları") },
                        { "978-975-07-3014-5", ("Nutuk", "Mustafa Kemal Atatürk", "İş Bankası Yayınları") },
                        { "978-975-07-3015-2", ("Sapiens", "Yuval Noah Harari", "Kolektif Kitap") },
                        { "978-975-07-3016-9", ("Bir Ömrün Öyküsü", "İlber Ortaylı", "Kronik Kitap") },
                        { "978-975-07-3017-6", ("Sofie'nin Dünyası", "Jostein Gaarder", "Pan Yayıncılık") },
                        { "978-975-07-3018-3", ("Yabancı", "Albert Camus", "Can Yayınları") },
                        { "978-975-07-3019-0", ("Veba", "Albert Camus", "Can Yayınları") },
                        { "978-975-07-3020-6", ("Sherlock Holmes Seçme Hikayeler", "Arthur Conan Doyle", "İş Bankası Yayınları") },
                        { "978-975-07-3021-3", ("Doğu Ekspresinde Cinayet", "Agatha Christie", "Altın Kitaplar") },
                        { "978-975-07-3022-0", ("Da Vinci Şifresi", "Dan Brown", "Altın Kitaplar") }
                    };

                    string updateBookQuery = "UPDATE Kitaplar SET KitapAdi = @adi, Yazar = @yazar, YayinEvi = @yayinevi WHERE ISBN = @isbn";
                    foreach (var kvp in updates)
                    {
                        using (NpgsqlCommand cmd = new NpgsqlCommand(updateBookQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@isbn", kvp.Key);
                            cmd.Parameters.AddWithValue("@adi", kvp.Value.title);
                            cmd.Parameters.AddWithValue("@yazar", kvp.Value.author);
                            cmd.Parameters.AddWithValue("@yayinevi", kvp.Value.yayinevi);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Mevcut veri tabanı güncellenirken hata: " + ex.Message);
            }
        }

        public static bool IsKitapFavori(int kullaniciId, int kitapId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Favoriler WHERE KullaniciID = @uid AND KitapID = @kid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("IsKitapFavori Hatası: " + ex.Message);
                return false;
            }
        }

        public static bool FavoriEkle(int kullaniciId, int kitapId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Favoriler (KullaniciID, KitapID) VALUES (@uid, @kid)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        int res = cmd.ExecuteNonQuery();
                        return res > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FavoriEkle Hatası: " + ex.Message);
                return false;
            }
        }

        public static bool FavoriCikar(int kullaniciId, int kitapId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Favoriler WHERE KullaniciID = @uid AND KitapID = @kid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        cmd.Parameters.AddWithValue("@kid", kitapId);
                        int res = cmd.ExecuteNonQuery();
                        return res > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FavoriCikar Hatası: " + ex.Message);
                return false;
            }
        }

        public static System.Collections.Generic.HashSet<int> GetKullaniciFavoriKitapIds(int kullaniciId)
        {
            var set = new System.Collections.Generic.HashSet<int>();
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT kitapid AS \"KitapID\" FROM Favoriler WHERE KullaniciID = @uid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                set.Add(Convert.ToInt32(r["KitapID"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciFavoriKitapIds Hatası: " + ex.Message);
            }
            return set;
        }

        public static DataTable GetKullaniciFavoriKitaplari(int kullaniciId)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT k.kitapid AS ""KitapID"", k.isbn AS ""ISBN"", k.kitapadi AS ""KitapAdi"", k.yazar AS ""Yazar"", k.sayfasayisi AS ""SayfaSayisi"", k.yayinevi AS ""YayinEvi"", k.basimyili AS ""BasimYili"", k.tur AS ""Tur"", k.mevcutstok AS ""MevcutStok"", k.eklemetarihi AS ""EklemeTarihi"", k.aktifmi AS ""AktifMi"" 
                        FROM Favoriler f
                        INNER JOIN Kitaplar k ON f.KitapID = k.KitapID
                        WHERE f.KullaniciID = @uid AND k.AktifMi = TRUE";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciFavoriKitaplari Hatası: " + ex.Message);
            }
            return dt;
        }

        public static int GetKullaniciBuAyOkunanSayisi(int kullaniciId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM OduncIslemleri 
                        WHERE KullaniciID = @uid 
                          AND EXTRACT(MONTH FROM AlisTarihi) = EXTRACT(MONTH FROM CURRENT_TIMESTAMP) 
                          AND EXTRACT(YEAR FROM AlisTarihi) = EXTRACT(YEAR FROM CURRENT_TIMESTAMP)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciBuAyOkunanSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static DataTable GetKullaniciEnCokOkunanKategoriler(int kullaniciId)
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT k.tur AS ""Tur"", COUNT(*) as ""Adet""
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        WHERE o.KullaniciID = @uid
                        GROUP BY k.Tur
                        ORDER BY ""Adet"" DESC";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciEnCokOkunanKategoriler Hatası: " + ex.Message);
            }
            return dt;
        }

        public static int GetKullaniciToplamOkunanSayisi(int kullaniciId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM OduncIslemleri WHERE KullaniciID = @uid";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciToplamOkunanSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static int GetKullaniciAktifOduncSayisi(int kullaniciId)
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM OduncIslemleri WHERE KullaniciID = @uid AND Durum = 'Oduncte'";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", kullaniciId);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetKullaniciAktifOduncSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        // ══════════════════════════════════════════════════════════
        // ──── ADMIN SİSTEM İSTATİSTİKLERİ ────
        // ══════════════════════════════════════════════════════════

        public static int GetSistemToplamOkunanSayisi()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM OduncIslemleri";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemToplamOkunanSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static int GetSistemAktifOduncSayisi()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM OduncIslemleri WHERE Durum = 'Oduncte'";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemAktifOduncSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static int GetSistemToplamUyeSayisi()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Uye'";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemToplamUyeSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static int GetSistemToplamKitapSayisi()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Kitaplar";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemToplamKitapSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static int GetSistemToplamStokSayisi()
        {
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COALESCE(SUM(MevcutStok), 0) FROM Kitaplar";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemToplamStokSayisi Hatası: " + ex.Message);
                return 0;
            }
        }

        public static DataTable GetSistemEnCokOkunanKategoriler()
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT k.tur AS ""Tur"", COUNT(*) as ""Adet""
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        GROUP BY k.Tur
                        ORDER BY ""Adet"" DESC
                        LIMIT 5";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemEnCokOkunanKategoriler Hatası: " + ex.Message);
            }
            return dt;
        }

        // Sistemdeki aktif ödünç kitap kayıtlarını detaylarıyla (kitap adı, üye adı vb.) getiren metot
        public static DataTable GetSistemAktifOduncLoglari()
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    // Kitaplar, Kullanıcılar ve Ödünç tablolarını birleştirip (JOIN) durumu 'Oduncte' olanları getiriyoruz
                    string query = @"
                        SELECT k.kitapadi AS ""KitapAdi"", k.yazar AS ""Yazar"", k.tur AS ""Tur"",
                               u.ad || ' ' || u.soyad AS ""UyeAdi"",
                               o.alistarihi AS ""AlisTarihi"", o.sonteslimtarihi AS ""SonTeslimTarihi""
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        INNER JOIN Kullanicilar u ON o.KullaniciID = u.KullaniciID
                        WHERE o.Durum = 'Oduncte'
                        ORDER BY o.AlisTarihi DESC";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt); // Çekilen verileri tablo nesnesine doldur
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemAktifOduncLoglari Hatası: " + ex.Message);
            }
            return dt;
        }

        // Sistemdeki geçmişte tamamlanmış tüm ödünç/iade işlemlerini getiren metot
        public static DataTable GetSistemGecmisOduncLoglari()
        {
            DataTable dt = new DataTable();
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                using (NpgsqlConnection conn = GetConnection())
                {
                    conn.Open();
                    // Durumu 'Oduncte' olmayan (yani TeslimEdildi vb. olan) iade edilmiş kayıtları detaylarıyla çekiyoruz
                    string query = @"
                        SELECT k.kitapadi AS ""KitapAdi"", k.yazar AS ""Yazar"", k.tur AS ""Tur"",
                               u.ad || ' ' || u.soyad AS ""UyeAdi"",
                               o.alistarihi AS ""AlisTarihi"", o.sonteslimtarihi AS ""SonTeslimTarihi"",
                               o.teslimtarihi AS ""TeslimTarihi"", o.durum AS ""Durum"", o.uygulananceza AS ""UygulananCeza""
                        FROM OduncIslemleri o
                        INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                        INNER JOIN Kullanicilar u ON o.KullaniciID = u.KullaniciID
                        WHERE o.Durum <> 'Oduncte'
                        ORDER BY o.TeslimTarihi DESC";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt); // Çekilen verileri tablo nesnesine doldur
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetSistemGecmisOduncLoglari Hatası: " + ex.Message);
            }
            return dt;
        }

        public static Image GetBookCover(string isbn, string title, string author, string genre)
        {
            try
            {
                string coversDir = Path.Combine(Application.StartupPath, "Resources", "BookCovers");
                if (!Directory.Exists(coversDir))
                {
                    Directory.CreateDirectory(coversDir);
                }

                // Clean ISBN to use as filename
                string safeIsbn = string.Join("_", isbn.Split(Path.GetInvalidFileNameChars()));
                string filePath = Path.Combine(coversDir, safeIsbn + ".jpg");

                // Check in-memory cache first
                if (_coverCache.TryGetValue(isbn, out Image cachedImg))
                {
                    return new Bitmap(cachedImg);
                }

                if (File.Exists(filePath))
                {
                    using (Image original = Image.FromFile(filePath))
                    {
                        Bitmap copy = new Bitmap(original);
                        _coverCache.TryAdd(isbn, new Bitmap(copy));
                        return copy;
                    }
                }

                // Generate dynamic cover
                int width = 200;
                int height = 260;
                Bitmap bmp = new Bitmap(width, height);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                    // Get colors based on genre
                    Color colorStart = Color.FromArgb(41, 128, 185);
                    Color colorEnd = Color.FromArgb(44, 62, 80);

                    if (genre == "Roman")
                    {
                        colorStart = Color.FromArgb(39, 174, 96);
                        colorEnd = Color.FromArgb(22, 160, 133);
                    }
                    else if (genre == "Klasik")
                    {
                        colorStart = Color.FromArgb(142, 68, 173);
                        colorEnd = Color.FromArgb(44, 62, 80);
                    }
                    else if (genre == "Distopya")
                    {
                        colorStart = Color.FromArgb(192, 57, 43);
                        colorEnd = Color.FromArgb(44, 44, 44);
                    }
                    else if (genre == "Bilim Kurgu")
                    {
                        colorStart = Color.FromArgb(41, 128, 185);
                        colorEnd = Color.FromArgb(155, 89, 182);
                    }
                    else if (genre == "Şiir")
                    {
                        colorStart = Color.FromArgb(243, 156, 18);
                        colorEnd = Color.FromArgb(211, 84, 0);
                    }
                    else if (genre == "Tarih")
                    {
                        colorStart = Color.FromArgb(211, 84, 0);
                        colorEnd = Color.FromArgb(120, 40, 10);
                    }
                    else if (genre == "Felsefe")
                    {
                        colorStart = Color.FromArgb(26, 188, 156);
                        colorEnd = Color.FromArgb(52, 73, 94);
                    }
                    else if (genre == "Polisiye")
                    {
                        colorStart = Color.FromArgb(192, 57, 43);
                        colorEnd = Color.FromArgb(20, 20, 20);
                    }
                    else if (genre == "Sözlük")
                    {
                        colorStart = Color.FromArgb(52, 152, 219);
                        colorEnd = Color.FromArgb(41, 128, 185);
                    }

                    // 1. Draw Background Gradient
                    Rectangle rect = new Rectangle(0, 0, width, height);
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, colorStart, colorEnd, LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillRectangle(brush, rect);
                    }

                    // 2. Draw Spine Shadow (Left edge 3D depth)
                    using (LinearGradientBrush spineBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, 15, height),
                        Color.FromArgb(150, 0, 0, 0),
                        Color.FromArgb(0, 0, 0, 0),
                        LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(spineBrush, new Rectangle(0, 0, 15, height));
                    }

                    // 3. Draw Book Title
                    using (Font titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
                    using (SolidBrush textBrush = new SolidBrush(Color.White))
                    {
                        RectangleF textRect = new RectangleF(25, 45, width - 40, height - 110);
                        StringFormat stringFormat = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        g.DrawString(title, titleFont, textBrush, textRect, stringFormat);
                    }

                    // 4. Draw Book Author
                    using (Font authorFont = new Font("Segoe UI", 9F, FontStyle.Italic))
                    using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(220, 220, 220)))
                    {
                        RectangleF authorRect = new RectangleF(20, height - 55, width - 30, 40);
                        StringFormat stringFormat = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Near
                        };
                        g.DrawString(author, authorFont, textBrush, authorRect, stringFormat);
                    }

                    // 5. Draw inner borders for premium hardcover look
                    using (Pen borderPen = new Pen(Color.FromArgb(50, 255, 255, 255), 1))
                    {
                        g.DrawRectangle(borderPen, 5, 5, width - 10, height - 10);
                    }
                }

                // Cache to file and memory so we don't regenerate
                bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                _coverCache.TryAdd(isbn, new Bitmap(bmp));
                return bmp;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetBookCover error: " + ex.Message);
                
                // Return a simple blank fallback bitmap
                Bitmap fallback = new Bitmap(200, 260);
                using (Graphics g = Graphics.FromImage(fallback))
                {
                    g.Clear(Color.FromArgb(41, 128, 185));
                }
                return fallback;
            }
        }
    }
}
