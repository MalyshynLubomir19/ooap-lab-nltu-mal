using System;
using System.Diagnostics;
using System.Threading;

namespace Lab3_Singleton
{
    // Базовий клас алгоритму сортування.
    // Run() сортує власну копію масиву, вимірює час і пише його в спільний журнал.
    abstract class SortAlgorithm
    {
        public abstract string Name { get; }

        // Результати останнього запуску
        public int[] Result { get; private set; }
        public double ElapsedMs { get; private set; }
        public int ThreadId { get; private set; }

        protected abstract void Sort(int[] array);

        public void Run(int[] source)
        {
            int[] array = (int[])source.Clone();   // кожен потік має свою копію
            ThreadId = Thread.CurrentThread.ManagedThreadId;

            Stopwatch watch = Stopwatch.StartNew();
            Sort(array);
            watch.Stop();

            Result = array;
            ElapsedMs = watch.Elapsed.TotalMilliseconds;

            // Перше звернення до Instance в програмі - саме тут, з одного з потоків
            SortLogger.Instance.Write(Name, array.Length, ElapsedMs, IsSorted(array));
        }

        public static bool IsSorted(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i])
                    return false;
            }
            return true;
        }

        protected static void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}
