using System;

namespace Hafta2Kapanis
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== HAFTA 2 KAPANIŞ ÖDEVİ ===");
            Console.WriteLine();

            // Soru 1 - Basit çıktı
            Console.WriteLine("1. Soru:");
            Console.WriteLine("Merhaba");
            Console.WriteLine("Nasılsın ?");
            Console.WriteLine("İyiyim");
            Console.WriteLine("Sen nasılsın ?");
            Console.WriteLine();

            // Soru 2 - Değişken tanımlama ve değer atama
            Console.WriteLine("2. Soru:");
            string metin = "Merhaba Dünya";
            int sayi = 42;
            Console.WriteLine($"Metin: {metin}");
            Console.WriteLine($"Sayı: {sayi}");
            Console.WriteLine();

            // Soru 3 - Rastgele sayı üretme
            Console.WriteLine("3. Soru:");
            Random random = new Random();
            int rastgeleSayi = random.Next(1, 100);
            Console.WriteLine($"Rastgele sayı: {rastgeleSayi}");
            Console.WriteLine();

            // Soru 4 - Rastgele sayının 3'e bölümünden kalan
            Console.WriteLine("4. Soru:");
            int rastgeleSayi2 = random.Next(1, 100);
            int kalan = rastgeleSayi2 % 3;
            Console.WriteLine($"Rastgele sayı: {rastgeleSayi2}");
            Console.WriteLine($"3'e bölümünden kalan: {kalan}");
            Console.WriteLine();

            // Soru 5 - Yaş kontrolü
            Console.WriteLine("5. Soru:");
            Console.Write("Yaşınızı girin: ");
            int yas = Convert.ToInt32(Console.ReadLine());
            if (yas > 18)
            {
                Console.WriteLine("+");
            }
            else
            {
                Console.WriteLine("-");
            }
            Console.WriteLine();

            // Soru 6 - 10 defa metin yazdırma
            Console.WriteLine("6. Soru:");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Sen Vodafone gibi anı yaşarken , ben Turkcell gibi seni her yerde çekemem.");
            }
            Console.WriteLine();

            // Soru 7 - İki metinsel değerin yerini değiştirme
            Console.WriteLine("7. Soru:");
            Console.Write("İlk ismi girin: ");
            string isim1 = Console.ReadLine();
            Console.Write("İkinci ismi girin: ");
            string isim2 = Console.ReadLine();
            
            // Yer değiştirme
            string temp = isim1;
            isim1 = isim2;
            isim2 = temp;
            
            Console.WriteLine($"Değiştirilmiş isimler: {isim1}, {isim2}");
            Console.WriteLine();

            // Soru 8 - Değer döndürmeyen metot çağırma
            Console.WriteLine("8. Soru:");
            BenDegerDondurmem();
            Console.WriteLine();

            // Soru 9 - İki sayının toplamını döndüren metot
            Console.WriteLine("9. Soru:");
            Console.Write("İlk sayıyı girin: ");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("İkinci sayıyı girin: ");
            int sayi2 = Convert.ToInt32(Console.ReadLine());
            int toplam = IkiSayininToplami(sayi1, sayi2);
            Console.WriteLine($"Toplam: {toplam}");
            Console.WriteLine();

            // Soru 10 - Boolean değeri string'e çeviren metot
            Console.WriteLine("10. Soru:");
            Console.Write("True veya False girin: ");
            bool boolDeger = Convert.ToBoolean(Console.ReadLine());
            string stringDeger = BooleanToString(boolDeger);
            Console.WriteLine($"Sonuç: {stringDeger}");
            Console.WriteLine();

            // Soru 11 - En yaşlı kişinin yaşını döndüren metot
            Console.WriteLine("11. Soru:");
            Console.Write("1. kişinin yaşını girin: ");
            int yas1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("2. kişinin yaşını girin: ");
            int yas2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("3. kişinin yaşını girin: ");
            int yas3 = Convert.ToInt32(Console.ReadLine());
            int enYasli = EnYasliKisi(yas1, yas2, yas3);
            Console.WriteLine($"En yaşlı kişinin yaşı: {enYasli}");
            Console.WriteLine();

            // Soru 12 - Sınırsız sayıdan en büyüğünü bulan metot
            Console.WriteLine("12. Soru:");
            int enBuyuk = EnBuyukSayiyiBul();
            Console.WriteLine($"En büyük sayı: {enBuyuk}");
            Console.WriteLine();

            // Soru 13 - İki ismin yerini değiştiren metot
            Console.WriteLine("13. Soru:");
            Console.Write("İlk ismi girin: ");
            string isimA = Console.ReadLine();
            Console.Write("İkinci ismi girin: ");
            string isimB = Console.ReadLine();
            IsimlerinYeriniDegistir(ref isimA, ref isimB);
            Console.WriteLine($"Değiştirilmiş isimler: {isimA}, {isimB}");
            Console.WriteLine();

            // Soru 14 - Sayının tek/çift kontrolü
            Console.WriteLine("14. Soru:");
            Console.Write("Bir sayı girin: ");
            int kontrolSayi = Convert.ToInt32(Console.ReadLine());
            bool tekMi = TekMi(kontrolSayi);
            Console.WriteLine($"Sayı tek mi? {tekMi}");
            Console.WriteLine();

            // Soru 15 - Hız ve zamanla yol hesaplama
            Console.WriteLine("15. Soru:");
            Console.Write("Hızı girin (km/saat): ");
            double hiz = Convert.ToDouble(Console.ReadLine());
            Console.Write("Zamanı girin (saat): ");
            double zaman = Convert.ToDouble(Console.ReadLine());
            double yol = YolHesapla(hiz, zaman);
            Console.WriteLine($"Gidilen yol: {yol} km");
            Console.WriteLine();

            // Soru 16 - Dairenin alanını hesaplama
            Console.WriteLine("16. Soru:");
            Console.Write("Dairenin yarıçapını girin: ");
            double yaricap = Convert.ToDouble(Console.ReadLine());
            double alan = DaireninAlani(yaricap);
            Console.WriteLine($"Dairenin alanı: {alan:F2}");
            Console.WriteLine();

            // Soru 17 - Metni büyük ve küçük harfle yazdırma
            Console.WriteLine("17. Soru:");
            string metin17 = "Zaman bir GeRi SayIm";
            Console.WriteLine($"Orijinal: {metin17}");
            Console.WriteLine($"Büyük harf: {metin17.ToUpper()}");
            Console.WriteLine($"Küçük harf: {metin17.ToLower()}");
            Console.WriteLine();

            // Soru 18 - Metnin başındaki ve sonundaki boşlukları silme
            Console.WriteLine("18. Soru:");
            string metin18 = "    Selamlar   ";
            Console.WriteLine($"Orijinal: '{metin18}'");
            metin18 = metin18.Trim();
            Console.WriteLine($"Temizlenmiş: '{metin18}'");
            Console.WriteLine();

            Console.WriteLine("Tüm sorular tamamlandı!");
            Console.ReadKey();
        }

        // Soru 8 - Değer döndürmeyen metot
        static void BenDegerDondurmem()
        {
            Console.WriteLine("Ben değer döndürmem , benim bir karşılığım yok , beni değişkene atamaya çalışma");
        }

        // Soru 9 - İki sayının toplamını döndüren metot
        static int IkiSayininToplami(int sayi1, int sayi2)
        {
            return sayi1 + sayi2;
        }

        // Soru 10 - Boolean değeri string'e çeviren metot
        static string BooleanToString(bool deger)
        {
            return deger.ToString();
        }

        // Soru 11 - En yaşlı kişinin yaşını döndüren metot
        static int EnYasliKisi(int yas1, int yas2, int yas3)
        {
            int enYasli = yas1;
            if (yas2 > enYasli)
                enYasli = yas2;
            if (yas3 > enYasli)
                enYasli = yas3;
            return enYasli;
        }

        // Soru 12 - Sınırsız sayıdan en büyüğünü bulan metot
        static int EnBuyukSayiyiBul()
        {
            Console.WriteLine("Sayıları girin (çıkmak için 'q' yazın):");
            int enBuyuk = int.MinValue;
            string input;
            
            while (true)
            {
                input = Console.ReadLine();
                if (input.ToLower() == "q")
                    break;
                
                if (int.TryParse(input, out int sayi))
                {
                    if (sayi > enBuyuk)
                        enBuyuk = sayi;
                }
                else
                {
                    Console.WriteLine("Geçerli bir sayı girin!");
                }
            }
            
            return enBuyuk;
        }

        // Soru 13 - İki ismin yerini değiştiren metot
        static void IsimlerinYeriniDegistir(ref string isim1, ref string isim2)
        {
            string temp = isim1;
            isim1 = isim2;
            isim2 = temp;
        }

        // Soru 14 - Sayının tek mi çift mi olduğunu kontrol eden metot
        static bool TekMi(int sayi)
        {
            return sayi % 2 == 1;
        }

        // Soru 15 - Hız ve zamanla yol hesaplayan metot
        static double YolHesapla(double hiz, double zaman)
        {
            return hiz * zaman;
        }

        // Soru 16 - Dairenin alanını hesaplayan metot
        static double DaireninAlani(double yaricap)
        {
            return Math.PI * yaricap * yaricap;
        }
    }
}
