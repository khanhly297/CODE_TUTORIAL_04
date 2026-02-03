using System;
using System.Threading;
using System.Threading.Tasks;

namespace Module3_Lab_Part2
{
    public class Question1
    {
        private static int _unsafeCounter = 0;
        private static int _lockCounter = 0;
        private static int _interlockedCounter = 0;
        private static object _syncRoot = new object();

        public static void Run()
        {
            Console.WriteLine("=== QUESTION 1: RACE CONDITIONS ===");
            int tasksCount = 1000;
            Task[] tasks = new Task[tasksCount];

            // 1. Chạy không an toàn (Race Condition)
            for (int i = 0; i < tasksCount; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    Thread.Sleep(1); // Giả lập công việc
                    _unsafeCounter++;
                });
            }
            Task.WaitAll(tasks);
            Console.WriteLine($"Unsafe Result (Expected {tasksCount}): {_unsafeCounter} -> SAI (Do Race Condition)");

            // 2. Fix bằng Lock
            tasks = new Task[tasksCount];
            for (int i = 0; i < tasksCount; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    Thread.Sleep(1);
                    lock (_syncRoot)
                    {
                        _lockCounter++;
                    }
                });
            }
            Task.WaitAll(tasks);
            Console.WriteLine($"Lock Result: {_lockCounter} -> ĐÚNG");

            // 3. Fix bằng Interlocked (Hiệu năng cao nhất)
            tasks = new Task[tasksCount];
            for (int i = 0; i < tasksCount; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    Thread.Sleep(1);
                    Interlocked.Increment(ref _interlockedCounter);
                });
            }
            Task.WaitAll(tasks);
            Console.WriteLine($"Interlocked Result: {_interlockedCounter} -> ĐÚNG (Nhanh hơn lock)");
            Console.WriteLine("--------------------------------------\n");
        }
    }
}
