using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Module3_Lab_Part2
{
    public class Question4
    {
        private static string _watchFolder = "WatchFolder";
        private static string _outputFolder = "ProcessedFolder";

        public static void Run()
        {
            Console.WriteLine("=== QUESTION 4: FILE MONITORING ===");

            // Tạo thư mục nếu chưa có
            Directory.CreateDirectory(_watchFolder);
            Directory.CreateDirectory(_outputFolder);

            // Cấu hình Watcher
            FileSystemWatcher watcher = new FileSystemWatcher(_watchFolder);

            // SỬA Ở ĐÂY: Đổi từ "*.txt" thành "*.*" để bắt tất cả các đuôi file
            watcher.Filter = "*.*";

            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
            watcher.Created += OnFileCreated;
            watcher.EnableRaisingEvents = true;

            Console.WriteLine($"Đang theo dõi thư mục: {Path.GetFullPath(_watchFolder)}");
            Console.WriteLine("Hãy thử copy bất kỳ file nào (ảnh, nhạc, pdf...) vào thư mục đó.");
            Console.WriteLine("Nhấn Enter để kết thúc phần này sau khi test xong.");
            Console.ReadLine();
        }

        private static async void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            // Bỏ qua nếu file mới tạo ra chính là file nén .gz (để tránh vòng lặp vô tận)
            if (e.Name.EndsWith(".gz")) return;

            Console.WriteLine($"-> Phát hiện file mới: {e.Name}");
            await ProcessFileAsync(e.FullPath);
        }

        private static async Task ProcessFileAsync(string filePath)
        {
            int retries = 3;
            while (retries > 0)
            {
                try
                {
                    await Task.Delay(500); // Đợi file nhả handle

                    string fileName = Path.GetFileName(filePath);
                    string zipPath = Path.Combine(_outputFolder, fileName + ".gz");

                    using (FileStream sourceStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    using (FileStream targetStream = File.Create(zipPath))
                    using (GZipStream compressionStream = new GZipStream(targetStream, CompressionMode.Compress))
                    {
                        await sourceStream.CopyToAsync(compressionStream);
                    }

                    Console.WriteLine($"   Đã nén xong: {zipPath}");
                    break;
                }
                catch (IOException)
                {
                    retries--;
                    Console.WriteLine($"   File đang bận, thử lại... ({retries})");
                    await Task.Delay(1000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   Lỗi xử lý: {ex.Message}");
                    break;
                }
            }
        }
    }
}