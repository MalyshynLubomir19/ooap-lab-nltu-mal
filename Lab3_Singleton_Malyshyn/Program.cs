using System;
using System.Text;
using System.Threading;

namespace Lab3_Singleton
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Запуск програми ===");
            Console.WriteLine("  Журнал уже створено? " + YesNo(SortLogger.IsCreated) + " (лінива ініціалізація)");
            Console.WriteLine();

            Random random = new Random();
            int[] sizes = { 5000, 20000 };

            foreach (int size in sizes)
            {
                int[] data = new int[size];
                for (int i = 0; i < size; i++)
                    data[i] = random.Next(-100000, 100000);

                Console.WriteLine("=== Масив із " + size + " елементів ===");
                Console.WriteLine("  Початок масиву:  " + Head(data, 12));

                SortAlgorithm[] algorithms = { new BubbleSort(), new ShellSort(), new QuickSort() };
                Thread[] threads = new Thread[algorithms.Length];

                // Кожен алгоритм - в окремому потоці
                for (int i = 0; i < algorithms.Length; i++)
                {
                    SortAlgorithm algorithm = algorithms[i];
                    threads[i] = new Thread(() => algorithm.Run(data));
                    threads[i].Name = algorithm.Name;
                }
                foreach (Thread t in threads)
                    t.Start();
                foreach (Thread t in threads)
                    t.Join();

                Console.WriteLine("  Після сортування: " + Head(algorithms[2].Result, 12));
                Console.WriteLine();
                Console.WriteLine("  " + "Алгоритм".PadRight(14) + "Потік".PadLeft(6) + "Час, мс".PadLeft(13) + "   Результат");
                foreach (SortAlgorithm a in algorithms)
                {
                    Console.WriteLine("  " + a.Name.PadRight(14) + a.ThreadId.ToString().PadLeft(6)
                        + a.ElapsedMs.ToString("0.000").PadLeft(13)
                        + "   " + (SortAlgorithm.IsSorted(a.Result) ? "відсортовано" : "ПОМИЛКА"));
                }
                Console.WriteLine();
            }

            Console.WriteLine("=== Перевірка Одинака ===");
            SortLogger logger1 = SortLogger.Instance;
            SortLogger logger2 = SortLogger.Instance;
            Console.WriteLine("  logger1 і logger2 - один об'єкт: " + ReferenceEquals(logger1, logger2));
            Console.WriteLine("  Скільки разів викликався конструктор: " + SortLogger.InstancesCreated);
            Console.WriteLine("  Журнал створив потік №" + logger1.CreatedByThread
                + " (головний потік програми №" + Thread.CurrentThread.ManagedThreadId + ")");
            Console.WriteLine("  Записів у журналі: " + logger1.RecordsCount);
            // SortLogger logger3 = new SortLogger();  // помилка компіляції: конструктор private
            Console.WriteLine();

            Console.WriteLine("=== Вміст файлу " + logger1.FilePath + " ===");
            foreach (string line in logger1.ReadAll())
                Console.WriteLine("  " + line);

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }

        static string Head(int[] array, int count)
        {
            StringBuilder s = new StringBuilder();
            for (int i = 0; i < Math.Min(count, array.Length); i++)
                s.Append(array[i]).Append(' ');
            return s.Append("...").ToString();
        }

        static string YesNo(bool value)
        {
            return value ? "так" : "ні";
        }
    }
}
