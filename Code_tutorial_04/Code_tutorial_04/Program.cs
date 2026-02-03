using System;
using System.Threading.Tasks;

namespace Module3_Lab_Part2
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Chạy Question 1
            Question1.Run();

            // Chạy Question 2 (Cần await vì là async)
            await Question2.Run();

            // Chạy Question 3
            Question3.Run();

            // Chạy Question 5 (Chạy trước Q4 vì Q4 cần đợi user input)
            Question5.Run();

            // Chạy Question 4 (Cuối cùng vì nó pause màn hình)
            Question4.Run();
        }
    }
}