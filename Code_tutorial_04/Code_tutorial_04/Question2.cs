using System;
using System.Threading.Tasks;

namespace Module3_Lab_Part2
{
    public class Question2
    {
        public static async Task Run()
        {
            Console.WriteLine("=== QUESTION 2: TASK COORDINATION ===");

            Console.WriteLine("Bắt đầu 3 task độc lập...");

            // Task 1: Ngủ 1 giây
            Task t1 = Task.Run(async () =>
            {
                await Task.Delay(1000);
                Console.WriteLine("-> Task 1 xong (1s)");
            });

            // Task 2: Ngủ 2 giây
            Task t2 = Task.Run(async () =>
            {
                await Task.Delay(2000);
                Console.WriteLine("-> Task 2 xong (2s)");
            });

            // Task 3: Ngủ 1.5 giây
            Task t3 = Task.Run(async () =>
            {
                await Task.Delay(1500);
                Console.WriteLine("-> Task 3 xong (1.5s)");
            });

            // Dùng Task.WhenAll để đợi cả 3 (Non-blocking wait)
            await Task.WhenAll(t1, t2, t3);

            Console.WriteLine("Tất cả task đã hoàn thành. Chương trình tiếp tục.");
            Console.WriteLine("--------------------------------------\n");
        }
    }
}