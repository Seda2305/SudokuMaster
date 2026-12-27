using System;
using System.Collections.Generic;
using System.Text;

namespace SudokuMaster.Algorithms
{
    internal class SudokuEngine
    {
        private Random rastgele = new Random();

        public int[,] CozumTahtasi { get; private set; } = new int[9, 9];

        public bool HamleGecerliMi(int[,] tahta, int satir, int sutun, int sayi)
        {
            for (int c = 0; c < 9; c++)
            {
                if (tahta[satir, c] == sayi)
                    return false;
            }
            for (int r = 0; r < 9; r++)
            {
                if (tahta[r, sutun] == sayi)
                    return false;
            }

            int baslangicSatir = (satir / 3) * 3;
            int baslangicSutun = (sutun / 3) * 3;

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (tahta[baslangicSatir + r, baslangicSutun + c] == sayi)
                        return false;
                }
            }

            return true;

        }
        public bool SudokuCoz(int[,] tahta)
        {
            for (int satir = 0; satir < 9; satir++)
            {
                for (int sutun = 0; sutun < 9; sutun++)
                {
                    if (tahta[satir,sutun] == 0)
                    {
                        List<int> sayilar = KarisikSayilarGetir();

                        foreach (int sayi in sayilar)
                        {
                            if (HamleGecerliMi(tahta, satir, sutun, sayi))
                            {
                                tahta[satir, sutun] = sayi;

                                if (SudokuCoz(tahta))
                                    return true;

                                tahta[satir, sutun] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }
        public int[,] BulmacaUret(string seviye)
        {
            int[,] tahta = new int[9, 9];
            SudokuCoz(tahta);
            Array.Copy(tahta, CozumTahtasi, tahta.Length);

            int silinecekHucreSayisi = 36;
            if (seviye == "Orta")
                silinecekHucreSayisi = 46;
            else if (seviye =="Zor")
                silinecekHucreSayisi= 54;

            int silinen = 0;
            while(silinen < silinecekHucreSayisi)
            {
                int r = rastgele.Next(0, 9);
                int c = rastgele.Next(0, 9);

                if (tahta[r,c] != 0)
                {
                    tahta[r, c] = 0;
                    silinen++;

                }
            }
            return tahta;

        }
        private List<int> KarisikSayilarGetir()
        {
            List<int> sayilar = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int i = sayilar.Count - 1; i > 0; i--)
            {
                int j = rastgele.Next(0, i + 1);
                int gecici = sayilar[i];
                sayilar[i] = sayilar[j];
                sayilar[j] = gecici;
            }
            return sayilar;
        }
    }
}
