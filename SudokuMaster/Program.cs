using SudokuMaster.Data;
namespace SudokuMaster
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            if (DatabaseManager.BaglantiyiTestEt())
            {
               
                DatabaseManager.TablolariOlustur();
                DatabaseManager.SifreTuzKolonuEkle();
                DatabaseManager.KullaniciAdiBenzersizliginiAyarla();

                bool kullaniciTablosu = DatabaseManager.TabloKontrolEt("Kullanicilar");
                bool oyunGecmisiTablosu = DatabaseManager.TabloKontrolEt("OyunGecmisi");

                if ( !kullaniciTablosu || !oyunGecmisiTablosu)
                {
                    MessageBox.Show("Tablolardan biri veya ikisi bulunamadı.");
                    return;
                }
            }
            else
            {
                MessageBox.Show("SQLite bağlantısı başarısız!");
                return;
            }
            Application.Run(new Forms.GirisForm());
        }
    }
}