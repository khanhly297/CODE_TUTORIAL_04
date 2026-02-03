using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Module3_Lab_Part2
{
    public class Question3
    {
        private static object _fileLock = new object();
        private static string _filePath = "log_multithread.txt";

        public static void Run()
        {
            Console.WriteLine("=== QUESTION 3: THREAD-SAFE FILE ACCESS ===");

            // Xóa file cũ nếu có
            if (File.Exists(_filePath)) File.Delete(_filePath);

            Parallel.For(0, 10, i =>
            {
                WriteLogSafe($"Log entry từ Thread {Thread.CurrentThread.ManagedThreadId} - index {i}");
            });

            Console.WriteLine($"Đã ghi xong log vào file {_filePath}");
            Console.WriteLine("--------------------------------------\n");
        }

        static void WriteLogSafe(string message)
        {
            // Nếu không có lock, code sẽ crash ngay lập tức vì nhiều luồng mở file cùng lúc
            lock (_fileLock)
            {
                try
                {
                    File.AppendAllText(_filePath, $"{DateTime.Now}: {message}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi ghi file: {ex.Message}");
                }
            }
        }
    }
}