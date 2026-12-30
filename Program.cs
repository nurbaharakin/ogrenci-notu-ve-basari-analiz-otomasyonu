using System;

namespace OgrenciNotOtomasyonu
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] numaralar = new string[30];
            string[] adSoyadlar = new string[30];
            double[] vizeler = new double[30];
            double[] finaller = new double[30];
            double[] ortalamalar = new double[30];
            string[] harfNotlari = new string[30];
            int sayac = 0;
            bool calisiyor = true;

            while (calisiyor)
            {
                Console.Clear();
                Console.WriteLine("--- OGRENCI NOT VE BASARI ANALIZI ---");
                Console.WriteLine("1- Ogrenci Notu Ekle");
                Console.WriteLine("2- Tum Ogrencileri Listele");
                Console.WriteLine("3- Ogrenci Ara");
                Console.WriteLine("4- Ortalamalari Sirala");
                Console.WriteLine("5- Sinif Istatistikleri");
                Console.WriteLine("0- Cikis");
                Console.Write("Secim: ");



                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        if (sayac >= 30)
                        {
                            Console.WriteLine("Sinif kontenjani doldu.");
                            break;
                        }


                        Console.Write("Ogrenci No: ");
                        string ogrNo = Console.ReadLine().Trim();

                        Console.Write("Ad Soyad: ");
                        string ad = Console.ReadLine().Trim();
                        double vize = NotAl("Vize Notu (0-100): ");
                        double final = NotAl("Final Notu (0-100): ");

                        double ort = OrtalamaBul(vize, final);
                        string harf = "";


                        if (ort >= 90)
                            harf = "AA";
                        else if (ort >= 80)
                            harf = "BA";
                        else if (ort >= 70)
                            harf = "BB";
                        else if (ort >= 60)
                            harf = "CB";
                        else if (ort >= 50)
                            harf = "CC";
                        else
                            harf = "FF";

                        numaralar[sayac] = ogrNo;
                        adSoyadlar[sayac] = ad;
                        vizeler[sayac] = vize;
                        finaller[sayac] = final;
                        ortalamalar[sayac] = ort;
                        harfNotlari[sayac] = harf;
                        sayac++;

                        Console.WriteLine("\nOgrenci kaydedildi.");
                        Console.WriteLine("Ortalama: " + Math.Round(ort, 2));
                        Console.WriteLine("Harf Notu: " + harf);
                        Console.WriteLine("Durum: " + (ort >= 50 ? "Gecti" : "Kaldi"));
                        break;

                    case "2":
                        Console.WriteLine("\n--- OGRENCI LISTESI ---");
                        if (sayac == 0)
                        {
                            Console.WriteLine("Kayitli ogrenci yok.");
                        }
                        else
                        {
                            for (int i = 0; i < sayac; i++)
                            {
                                Console.WriteLine((i + 1) + ". " + numaralar[i] + " - " + adSoyadlar[i] + " | Vize: " + vizeler[i] + " | Final: " + finaller[i] + " | Ort: " + Math.Round(ortalamalar[i], 2) + " (" + harfNotlari[i] + ")");
                            }
                        }
                        break;

                    case "3":
                        Console.Write("Aranacak ad soyad veya numara: ");
                        string ara = Console.ReadLine().Trim().ToLower();
                        bool varMi = false;

                        for (int i = 0; i < sayac; i++)
                        {
                            if (numaralar[i].ToLower().Contains(ara) || adSoyadlar[i].ToLower().Contains(ara))
                            {
                                Console.WriteLine(numaralar[i] + " - " + adSoyadlar[i] + " | Ort: " + Math.Round(ortalamalar[i], 2) + " | Harf: " + harfNotlari[i]);
                                varMi = true;
                            }
                        }

                        if (!varMi)
                        {
                            Console.WriteLine("Ogrenci bulunamadi.");
                        }
                        break;
                        

                    case "4":
                        if (sayac == 0)
                        {
                            Console.WriteLine("Siralanacak kayit yok.");
                            break;
                        }

                        double[] kopya = new double[sayac];
                        for (int i = 0; i < sayac; i++)
                        {
                            kopya[i] = ortalamalar[i];
                        }
                        Array.Sort(kopya);

                        Console.WriteLine("\n--- ORTALAMA SIRALAMASI (Kucukten Buyuge) ---");
                        foreach (double o in kopya)
                        {
                            Console.WriteLine(Math.Round(o, 2));
                        }
                        break;

                    case "5":
                        if (sayac == 0)
                        {
                            Console.WriteLine("Istatistik icin kayit yok.");
                            break;
                        }

                        // recursive metot ile toplam not hesaplama
                        double toplamNot = ToplamHesapla(ortalamalar, sayac);
                        double sinifOrt = toplamNot / sayac;
                        int gecenSayisi = 0;
                        int kalanSayisi = 0;

                        for (int i = 0; i < sayac; i++)
                        {
                            if (ortalamalar[i] >= 50)
                                gecenSayisi++;
                            else
                                kalanSayisi++;
                        }
                        Console.WriteLine("\n--- SINIF ISTATISTIKLERI ---");
                        Console.WriteLine("Toplam Ogrenci: " + sayac);
                        Console.WriteLine("Sinif Ortalamasi: " + Math.Round(sinifOrt, 2));
                        Console.WriteLine("Gecen Sayisi: " + gecenSayisi);
                        Console.WriteLine("Kalan Sayisi: " + kalanSayisi);
                        break;
                        case "0":
                        calisiyor = false;
                        Console.WriteLine("Cikis yapiliyor...");
                        break;

                    default:
                        Console.WriteLine("Yanlis secim yaptiniz.");
                        break;
                }

                if (calisiyor)
                {
                    Console.WriteLine("\nDevam etmek icin bir tusa basin...");
                    Console.ReadKey();
                }
            }
        }

        // vize %40, final %60 ortalama metodu
        static double OrtalamaBul(double vize, double final)
        {
            return (vize * 0.4) + (final * 0.6);
        }

        // 0-100 arasi not alma metodu
        static double NotAl(string yazi)
        {
            double notDegeri;
            bool gecerli = false;
            do

    {
                Console.Write(yazi);
                if (double.TryParse(Console.ReadLine(), out notDegeri) && notDegeri >= 0 && notDegeri <= 100)
                    gecerli = true;
                else
                    Console.WriteLine("0 ile 100 arasi gecerli bir not girin.");
            } while (!gecerli);

            return notDegeri;
        }

        // Recursive (özyinelemeli) toplam not hesaplama metodu
        static double ToplamHesapla(double[] dizi, int elemanSayisi)
        {
            if (elemanSayisi <= 0)
                return 0;
            return dizi[elemanSayisi - 1] + ToplamHesapla(dizi, elemanSayisi - 1);
        }
    }
}
