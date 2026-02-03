using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Module3_Lab_Part2
{
    public class Question5
    {
        // Key và IV cứng (cho mục đích demo, thực tế nên sinh ngẫu nhiên)
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("0123456789ABCDEF0123456789ABCDEF"); // 32 bytes
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("0123456789ABCDEF"); // 16 bytes

        public static void Run()
        {
            Console.WriteLine("=== QUESTION 5: ENCRYPTION & COMPRESSION ===");

            string originalText = "Đây là dữ liệu mật. " + new string('A', 1000); // Data dài để test nén
            string filePath = "secure_data.bin";

            // 1. Ghi: Encrypt -> Compress -> Save
            SaveSecureData(filePath, originalText);
            Console.WriteLine("Đã lưu dữ liệu (Mã hóa + Nén) vào đĩa.");

            // 2. Đọc: Load -> Decompress -> Decrypt
            string loadedText = LoadSecureData(filePath);

            Console.WriteLine($"Đọc lại dữ liệu: {loadedText.Substring(0, 20)}...");
            Console.WriteLine("--------------------------------------\n");
        }

        static void SaveSecureData(string path, string data)
        {
            using (FileStream fs = File.Create(path))
            using (GZipStream gzip = new GZipStream(fs, CompressionMode.Compress)) // Lớp ngoài: Nén
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                // Lớp trong: Mã hóa
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                using (CryptoStream cs = new CryptoStream(gzip, encryptor, CryptoStreamMode.Write))
                using (StreamWriter sw = new StreamWriter(cs))
                {
                    sw.Write(data);
                }
            }
            // Lưu ý: Thông thường Nén trước rồi mới Mã hóa sẽ hiệu quả hơn về kích thước.
            // Nhưng đề bài yêu cầu Encrypt -> Compress (kết quả nén sẽ kém vì data mã hóa rất ngẫu nhiên).
        }

        static string LoadSecureData(string path)
        {
            using (FileStream fs = File.OpenRead(path))
            using (GZipStream gzip = new GZipStream(fs, CompressionMode.Decompress))
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                using (CryptoStream cs = new CryptoStream(gzip, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}