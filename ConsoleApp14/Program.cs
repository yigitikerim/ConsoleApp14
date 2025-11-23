using ConsoleApp14;
using System;
using System.Collections.Generic;

namespace ConsoleApp14
{
    internal class Program
    {
        static List<Masa> masalar = new List<Masa>();

        static void Main(string[] args)
        {
     
            for (int i = 1; i <= 5; i++)
            {
                Masa masa = new Masa();
                masa.Id = i;
                masalar.Add(masa);
            }

            
            Menu corbalar = new Menu
            {
                Id = 1,
                Ad = "Çorbalar",
                Yemekler = new List<Yemek>
                {
                    new Yemek{ Id=1, Ad="Mercimek", Fiyat=40 },
                    new Yemek{ Id=2, Ad="Yayla", Fiyat=45 },
                    new Yemek{ Id=3, Ad="Ezogelin", Fiyat=54.5 },
                    new Yemek{ Id=4, Ad="Tarhana", Fiyat=50 },
                    new Yemek{ Id=5, Ad="Kelle Paça", Fiyat=90 }
                }
            };

            Menu anayemek = new Menu
            {
                Id = 2,
                Ad = "Ana Yemekler",
                Yemekler = new List<Yemek>
                {
                    new Yemek{ Id=1, Ad="Karnıyarık", Fiyat=120 },
                    new Yemek{ Id=2, Ad="Tavuk Şiş", Fiyat=100 },
                    new Yemek{ Id=3, Ad="Adana Kebap", Fiyat=160 },
                    new Yemek{ Id=4, Ad="Pilav Üstü Döner", Fiyat=140 },
                    new Yemek{ Id=5, Ad="Köfte", Fiyat=110 }
                }
            };

            Menu icecekler = new Menu
            {
                Id = 3,
                Ad = "İçecekler",
                Yemekler = new List<Yemek>
                {
                    new Yemek{ Id=1, Ad="Ayran", Fiyat=20 },
                    new Yemek{ Id=2, Ad="Kola", Fiyat=35 },
                    new Yemek{ Id=3, Ad="Fanta", Fiyat=35 },
                    new Yemek{ Id=4, Ad="Su", Fiyat=10 }
                }
            };

            List<Menu> tumMenu = new List<Menu> { corbalar, anayemek, icecekler };


            while (true)
            {
                Console.Clear();
                Console.WriteLine("*** RESTAURANT OTOMASYONU ***\n");
                Console.WriteLine("1 - Yeni Müşteri");
                Console.WriteLine("2 - Hesap Al");
                Console.WriteLine("3 - Çıkış");
                Console.Write("Seçim: ");
                string secim = Console.ReadLine();

                if (secim == "1")
                    YeniMusteri(tumMenu);

                else if (secim == "2")
                    HesapAl();

                else if (secim == "3")
                    break;

                else
                    Console.WriteLine("Hatalı seçim!");

                Console.WriteLine("\nDevam etmek için ENTER");
                Console.ReadLine();
            }
        }

        static void YeniMusteri(List<Menu> menuler)
        {
            Console.WriteLine("\nKaç kişi?");
            int kisi = Convert.ToInt32(Console.ReadLine());


            Masa uygunMasa = null;
            foreach (Masa m in masalar)
            {
                if (!m.DoluMu)
                {
                    uygunMasa = m;
                    break;
                }
            }

            if (uygunMasa == null)
            {
                Console.WriteLine("Boş masa yok!");
                return;
            }

            uygunMasa.DoluMu = true;
            Console.WriteLine($"{uygunMasa.Id}. masaya alındınız.");


            for (int i = 1; i <= kisi; i++)
            {
                Console.WriteLine($"\n{i}. müşterinin siparişi:");

                bool devam = true;
                while (devam)
                {

                    Console.WriteLine("\nMENÜLER:");
                    foreach (Menu m in menuler)
                        Console.WriteLine($"{m.Id} - {m.Ad}");

                    Console.Write("Seçim: ");
                    int menuNo = Convert.ToInt32(Console.ReadLine());
                    Menu secilenMenu = menuler.Find(x => x.Id == menuNo);

                    Console.WriteLine("\nYemekler:");
                    foreach (var y in secilenMenu.Yemekler)
                        Console.WriteLine($"{y.Id} - {y.Ad} = {y.Fiyat} TL");

                    Console.Write("Yemek seç: ");
                    int yemekNo = Convert.ToInt32(Console.ReadLine());
                    Yemek secilen = secilenMenu.Yemekler.Find(x => x.Id == yemekNo);

                    uygunMasa.Siparisler.Add(secilen);
                    uygunMasa.Hesap += secilen.Fiyat;
                    Console.WriteLine($"{secilen.Ad} eklendi!");

                    Console.Write("Başka bir şey ister misiniz? (e/h): ");
                    if (Console.ReadLine().ToLower() == "h")
                        devam = false;
                }
            }
        }

        static void HesapAl()
        {
            Console.WriteLine("\nHangi masadan hesap alınacak?");
            foreach (Masa m in masalar)
                if (m.DoluMu)
                    Console.WriteLine($"{m.Id}. Masa = {m.Hesap} TL");

            Console.Write("Seçim: ");
            int no = Convert.ToInt32(Console.ReadLine());
            Masa masa = masalar.Find(m => m.Id == no);

            if (masa == null || !masa.DoluMu)
            {
                Console.WriteLine("Bu masa dolu değil.");
                return;
            }

            Console.WriteLine("\nSiparişler:");
            foreach (var y in masa.Siparisler)
                Console.WriteLine($"- {y.Ad} ({y.Fiyat} TL)");

            Console.WriteLine($"\nToplam: {masa.Hesap} TL");

            masa.DoluMu = false;
            masa.Hesap = 0;
            masa.Siparisler.Clear();

            Console.WriteLine("Hesap alındı. Masa boşaltıldı.");
        }
    }
}