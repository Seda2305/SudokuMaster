using System;
using System.Data.SQLite;
using System.Net.NetworkInformation;
using System.Security.Cryptography;

namespace SudokuMaster.Data
{
    internal class DatabaseManager
    {
        private static string connectionString = "Data Source=SudokuMaster.db;Version=3;";
        public static SQLiteConnection BaglantiOlustur()
        {
            SQLiteConnection baglanti = new SQLiteConnection(connectionString);
            return baglanti;
        }
        public static bool BaglantiyiTestEt()
        {
            try
            {
                using (SQLiteConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static void TablolariOlustur()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = @" 
                     CREATE TABLE IF NOT EXISTS Kullanicilar (
                         Id INTEGER PRIMARY KEY AUTOINCREMENT,
                         KullaniciAdi TEXT NOT NULL,
                         Sifre TEXT NOT NULL
                     );";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.ExecuteNonQuery();
                    string oyunSorgu = @"
                        CREATE TABLE IF NOT EXISTS OyunGecmisi (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciId INTEGER NOT NULL,
                            Seviye TEXT NOT NULL,
                            Puan INTEGER,
                            Sure INTEGER,
                            Tarih TEXT,
                            FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                        );";
                    using (SQLiteCommand oyunKomut = new SQLiteCommand(oyunSorgu, baglanti))
                    {
                        oyunKomut.ExecuteNonQuery();
                    }
                }
            }
        }
        public static bool TabloKontrolEt(string tabloAdi)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "SELECT name FROM sqlite_master WHERE type='table' AND name=@tabloAdi";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@tabloAdi", tabloAdi);
                    object sonuc = komut.ExecuteScalar();
                    return sonuc != null;
                }

            }
        }
        public static void SifreTuzKolonuEkle()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "ALTER TABLE Kullanicilar ADD COLUMN SifreTuz TEXT";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    try
                    {
                        komut.ExecuteNonQuery();
                    }
                    catch (SQLiteException hata)
                    {
                        if (!hata.Message.Contains("duplicate column name"))
                        {
                            throw;
                        }
                    }
                }
            }
        }
        public static string SifreHashOlustur(string sifre, byte[] tuz)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, 600000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }
        public static byte[] RasgeleTuzOlustur()
        {
            byte[] tuz = new byte[16];
            using (RandomNumberGenerator rasgele = RandomNumberGenerator.Create())
            {
                rasgele.GetBytes(tuz);
            }
            return tuz;
        }
        public static bool SifreKontrolEt(string girilenSifre, string kayitliHash, byte[] kayitliTuz)
        {
            string yeniHash = SifreHashOlustur(girilenSifre, kayitliTuz);
            return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(yeniHash), Convert.FromBase64String(kayitliHash));
        }
        public static bool KullaniciAdiVarMi(string kullaniciAdi)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());
                    return sonuc > 0;
                }
            }
        }
        public static void KullaniciAdiBenzersizliginiAyarla()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "CREATE UNIQUE INDEX IF NOT EXISTS IX_Kullanicilar_KullaniciAdi ON Kullanicilar(KullaniciAdi)";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }
        public static bool KullaniciEkle(string kullaniciAdi, string sifre)
        {
            if (KullaniciAdiVarMi(kullaniciAdi))
            {
                return false;
            }
            byte[] tuz = RasgeleTuzOlustur();
            string hash = SifreHashOlustur(sifre, tuz);
            string tuzMetni = Convert.ToBase64String(tuz);
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, SifreTuz) VALUES (@kullaniciAdi, @sifre, @sifreTuz)";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", hash);
                    komut.Parameters.AddWithValue("@sifreTuz", tuzMetni);

                    komut.ExecuteNonQuery();
                    return true;
                }
            }
        }
        public static bool KullaniciBilgileriniGetir(string kullaniciAdi, out int kullaniciId, out string kayitliHash, out byte[] kayitliTuz)
        {
            kullaniciId = 0;
            kayitliHash = "";
            kayitliTuz = Array.Empty<byte>();

            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "SELECT Id, Sifre, SifreTuz FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi";
                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            kullaniciId = Convert.ToInt32(okuyucu["Id"]);
                            kayitliHash = okuyucu["Sifre"]?.ToString() ?? "";
                            kayitliTuz = Convert.FromBase64String(okuyucu["SifreTuz"]?.ToString() ?? "");

                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public static void OyunSonucuKaydet(int kullaniciId, string seviye, int puan, int sureSaniye)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO OyunGecmisi (KullaniciId, Seviye, Puan, Sure, Tarih) VALUES (@kullaniciId, @seviye, @puan, @sure, @tarih)";

                using (SQLiteCommand komut = new SQLiteCommand (sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    komut.Parameters.AddWithValue("@seviye", seviye);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@sure", sureSaniye);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

                    komut.ExecuteNonQuery ();
                }
            }
        }
        
           
            
            

        


    }
}
