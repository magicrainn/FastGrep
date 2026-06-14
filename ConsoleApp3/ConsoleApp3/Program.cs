using System;
using System.IO;
using System.Diagnostics;

namespace FastGrep
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Aranacak dosya adını yazın: ");
            string aranacakKelime = Console.ReadLine();

            Console.Write("Hangi klasörde aranacak? (Örn: İndirilenler, Masaüstü veya C:\\Dosyalar): ");
            string klasorYolu = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(aranacakKelime) || string.IsNullOrWhiteSpace(klasorYolu))
                return;

            // Klasör yolunu ayarlamaa
            klasorYolu = klasorYolu.ToLower().Trim();
            string kullaniciProfili = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            if (klasorYolu == "indirilenler") klasorYolu = Path.Combine(kullaniciProfili, "Downloads");
            else if (klasorYolu == "masaüstü" || klasorYolu == "masaustu") klasorYolu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            if (!Directory.Exists(klasorYolu))
            {
                Console.WriteLine("Klasör bulunamadı.");
                return;
            }

            Console.Clear();
            Console.WriteLine("Hızlı arama başlatıldı...\n");

            Stopwatch kronometre = Stopwatch.StartNew();
            int tamEslesen = 0;
            int yakinEslesen = 0;

            try
            {
                // GetFiles yerine EnumerateFiles kullanarak hızı makslıyoruz
                var dosyalar = Directory.EnumerateFiles(klasorYolu, "*.*", SearchOption.AllDirectories);
                string arananKucuk = aranacakKelime.ToLower();

                foreach (string dosya in dosyalar)
                {
                    string dosyaAdi = Path.GetFileName(dosya);
                    string dosyaAdiKucuk = dosyaAdi.ToLower();

                    // eşleme yapıyoruz
                    if (dosyaAdiKucuk.Contains(arananKucuk))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[BULUNDU]: {dosya}");
                        Console.ResetColor();
                        tamEslesen++;
                    }
                    // yakın eşleme yapıyoruz
                    else if (Math.Abs(dosyaAdiKucuk.Length - arananKucuk.Length) <= 4)
                    {
                        if (BenzerlikOrani(arananKucuk, dosyaAdiKucuk) > 0.70)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"[YAKIN İSİM]: {dosya}");
                            Console.ResetColor();
                            yakinEslesen++;
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Windows'un gizli sistem klasörlerinde hata verip durmaması için 
            }
            catch (Exception hata)
            {
                Console.WriteLine($"Bir hata oluştu: {hata.Message}");
            }

            kronometre.Stop();

            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"⏱️ İşlem {kronometre.Elapsed.TotalSeconds:F2} saniyede bitti.");
            Console.WriteLine($"Tam Eşleşen: {tamEslesen} | Yakın İsimli: {yakinEslesen}");
            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }

        // daha az bellek harcamayı sağlayan formulümüz
        static double BenzerlikOrani(string kaynak, string hedef)
        {
            if (string.IsNullOrEmpty(kaynak) || string.IsNullOrEmpty(hedef)) return 0;
            if (kaynak == hedef) return 1;

            int n = kaynak.Length, m = hedef.Length;
            int[] v0 = new int[m + 1];
            int[] v1 = new int[m + 1];

            for (int i = 0; i <= m; i++) v0[i] = i;

            for (int i = 0; i < n; i++)
            {
                v1[0] = i + 1;
                for (int j = 0; j < m; j++)
                {
                    int maliyet = (kaynak[i] == hedef[j]) ? 0 : 1;
                    v1[j + 1] = Math.Min(v1[j] + 1, Math.Min(v0[j + 1] + 1, v0[j] + maliyet));
                }
                for (int j = 0; j <= m; j++) v0[j] = v1[j];
            }

            return 1.0 - ((double)v1[m] / Math.Max(n, m));
        }
    }
}