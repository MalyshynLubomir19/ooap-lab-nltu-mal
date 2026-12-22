using System;
using System.IO;
using System.Text;
using System.Threading;

namespace Lab3_Singleton
{
    // Одинак (Singleton) з ЛІНИВОЮ ініціалізацією.
    // Спільний для всіх алгоритмів журнал, у який записується час сортування.
    // Екземпляр НЕ створюється на початку програми, а лише тоді, коли
    // хтось уперше звернеться до властивості Instance.
    // Оскільки звертаються одразу три потоки, використано подвійну перевірку з lock,
    // щоб два потоки не створили два різні журнали.
    sealed class SortLogger
    {
        private static SortLogger instance;                 // спочатку null
        private static readonly object sync = new object();
        private static int instancesCreated = 0;            // для перевірки: має бути 1

        private readonly object fileLock = new object();
        private int recordsCount = 0;

        public string FilePath { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public int CreatedByThread { get; private set; }

        // Конструктор закритий - створити журнал через new неможливо
        private SortLogger()
        {
            instancesCreated++;
            CreatedAt = DateTime.Now;
            CreatedByThread = Thread.CurrentThread.ManagedThreadId;
            FilePath = Path.Combine(Directory.GetCurrentDirectory(), "sort_times.txt");

            File.WriteAllText(FilePath,
                "Журнал часу сортування (створено " + CreatedAt.ToString("dd.MM.yyyy HH:mm:ss") + ")" + Environment.NewLine
                + "Час запису              | Потік | Алгоритм   | Розмір | Час, мс    | Результат" + Environment.NewLine,
                Encoding.UTF8);

            Console.WriteLine("  [SortLogger] журнал створено потоком №" + CreatedByThread
                + " о " + CreatedAt.ToString("HH:mm:ss.fff"));
        }

        public static SortLogger Instance
        {
            get
            {
                if (instance == null)              // 1-ша перевірка - без блокування (швидко)
                {
                    lock (sync)
                    {
                        if (instance == null)      // 2-га перевірка - вже під lock
                            instance = new SortLogger();
                    }
                }
                return instance;
            }
        }

        // Чи створено вже журнал (перевірка без створення)
        public static bool IsCreated
        {
            get { return instance != null; }
        }

        public static int InstancesCreated
        {
            get { return instancesCreated; }
        }

        public int RecordsCount
        {
            get { return recordsCount; }
        }

        // Запис у спільний файл. lock - бо пишуть кілька потоків одночасно
        public void Write(string algorithm, int size, double milliseconds, bool sorted)
        {
            lock (fileLock)
            {
                string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss.fff")
                    + " | " + Thread.CurrentThread.ManagedThreadId.ToString().PadLeft(5)
                    + " | " + algorithm.PadRight(10)
                    + " | " + size.ToString().PadLeft(6)
                    + " | " + milliseconds.ToString("0.000").PadLeft(10)
                    + " | " + (sorted ? "відсортовано" : "ПОМИЛКА");
                File.AppendAllText(FilePath, line + Environment.NewLine, Encoding.UTF8);
                recordsCount++;
            }
        }

        public string[] ReadAll()
        {
            lock (fileLock)
            {
                return File.ReadAllLines(FilePath, Encoding.UTF8);
            }
        }
    }
}
