using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace HardwareKeyGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Donanım anahtarı oluşturuluyor...");
            string hardwareKey = GenerateHardwareKey();

            if (!string.IsNullOrEmpty(hardwareKey))
            {
                Console.WriteLine("Oluşturulan Donanım Anahtarı:");
                Console.WriteLine(hardwareKey);
            }
            else
            {
                Console.WriteLine("Donanım anahtarı oluşturulamadı. Lütfen yönetici olarak çalıştırmayı deneyin.");
            }

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }

        public static string GenerateHardwareKey()
        {
            try
            {
                // Ana kart, BIOS ve disk seri numaralarını birleştirerek benzersiz bir kimlik oluşturma
                string motherboardId = GetHardwareInfo("Win32_BaseBoard", "SerialNumber");
                string biosId = GetHardwareInfo("Win32_BIOS", "SerialNumber");
                string diskId = GetHardwareInfo("Win32_DiskDrive", "SerialNumber");

                string combinedString = $"{motherboardId}|{biosId}|{diskId}".Trim();

                if (string.IsNullOrEmpty(combinedString))
                {
                    return null;
                }

                // Birleştirilmiş string'i SHA256 ile hash'leyerek donanım key'ini oluşturma
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combinedString));
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        builder.Append(bytes[i].ToString("x2"));
                    }
                    return builder.ToString().ToUpper();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
                return null;
            }
        }

        private static string GetHardwareInfo(string wmiClass, string wmiProperty)
        {
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT * FROM {wmiClass}");
                foreach (ManagementObject obj in searcher.Get())
                {
                    if (obj[wmiProperty] != null)
                    {
                        return obj[wmiProperty].ToString().Trim();
                    }
                }
            }
            catch (Exception)
            {
                // WMI erişim hatalarını yakala ve null döndür
            }
            return "";
        }
    }
}