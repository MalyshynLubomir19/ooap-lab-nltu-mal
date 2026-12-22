using System;

namespace Lab3_Singleton
{
    // Сортування бульбашкою, O(n²).
    // Якщо за прохід не було жодного обміну - масив уже відсортований.
    class BubbleSort : SortAlgorithm
    {
        public override string Name { get { return "Бульбашкою"; } }

        protected override void Sort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        Swap(array, j, j + 1);
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }
    }

    // Сортування Шелла: сортування вставками з кроком, який зменшується вдвічі
    class ShellSort : SortAlgorithm
    {
        public override string Name { get { return "Шелла"; } }

        protected override void Sort(int[] array)
        {
            for (int gap = array.Length / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < array.Length; i++)
                {
                    int temp = array[i];
                    int j = i;
                    while (j >= gap && array[j - gap] > temp)
                    {
                        array[j] = array[j - gap];
                        j -= gap;
                    }
                    array[j] = temp;
                }
            }
        }
    }

    // Швидке сортування (Хоара), опорний елемент - середній
    class QuickSort : SortAlgorithm
    {
        public override string Name { get { return "Швидке"; } }

        protected override void Sort(int[] array)
        {
            if (array.Length > 1)
                QuickSortRange(array, 0, array.Length - 1);
        }

        private void QuickSortRange(int[] array, int left, int right)
        {
            int i = left;
            int j = right;
            int pivot = array[left + (right - left) / 2];

            while (i <= j)
            {
                while (array[i] < pivot) i++;
                while (array[j] > pivot) j--;
                if (i <= j)
                {
                    Swap(array, i, j);
                    i++;
                    j--;
                }
            }

            if (left < j) QuickSortRange(array, left, j);
            if (i < right) QuickSortRange(array, i, right);
        }
    }
}
