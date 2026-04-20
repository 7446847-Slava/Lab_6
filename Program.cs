#nullable disable
using System;
using System.Diagnostics;

namespace Lab1_6
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[] sizes = { 100, 10000, 1000000 };

            Console.WriteLine("==========================================================");
            Console.WriteLine("   РІВЕНЬ 1 ТА 2: ПОРІВНЯННЯ АЛГОРИТМІВ СОРТУВАННЯ ШЕЛЛА  ");
            Console.WriteLine("==========================================================\n");

            foreach (int size in sizes)
            {
                Console.WriteLine($"--- Розмір масиву: {size} елементів ---");
                
                int[] baseArray = GenerateRandomArray(size);

                int[] arrayForShell = new int[size];
                int[] arrayForKnuth = new int[size];
                Array.Copy(baseArray, arrayForShell, size);
                Array.Copy(baseArray, arrayForKnuth, size);

                long timeShell = MeasureTime(ShellSort_Shell, arrayForShell);
                Console.WriteLine($"Сортування Шелла (за Шеллом): {timeShell} нс");

                long timeKnuth = MeasureTime(ShellSort_Knuth, arrayForKnuth);
                Console.WriteLine($"Сортування Шелла (за Кнутом): {timeKnuth} нс\n");
            }

            Console.WriteLine("==========================================================");
            Console.WriteLine("   РІВЕНЬ 3: ДОСЛІДЖЕННЯ НАЙКРАЩОГО ТА НАЙГІРШОГО ВИПАДКІВ");
            Console.WriteLine("==========================================================\n");

            int level3Size = 10000;
            Console.WriteLine($"--- Розмір масиву: {level3Size} елементів ---");

            int[] avgCase = GenerateRandomArray(level3Size);
            int[] bestCase = GenerateSortedArray(level3Size);
            int[] worstCase = GenerateReverseSortedArray(level3Size);

            Console.WriteLine("Алгоритм: Сортування Шелла (за Шеллом)");
            Console.WriteLine($"Найкращий випадок: {MeasureTime(ShellSort_Shell, CloneArray(bestCase))} нс");
            Console.WriteLine($"Середній випадок:  {MeasureTime(ShellSort_Shell, CloneArray(avgCase))} нс");
            Console.WriteLine($"Найгірший випадок: {MeasureTime(ShellSort_Shell, CloneArray(worstCase))} нс\n");

            Console.WriteLine("Алгоритм: Сортування Шелла (за Кнутом)");
            Console.WriteLine($"Найкращий випадок: {MeasureTime(ShellSort_Knuth, CloneArray(bestCase))} нс");
            Console.WriteLine($"Середній випадок:  {MeasureTime(ShellSort_Knuth, CloneArray(avgCase))} нс");
            Console.WriteLine($"Найгірший випадок: {MeasureTime(ShellSort_Knuth, CloneArray(worstCase))} нс\n");
        }

        static void ShellSort_Shell(int[] arr)
        {
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    {
                        arr[j] = arr[j - gap];
                    }
                    arr[j] = temp;
                }
            }
        }

        static void ShellSort_Knuth(int[] arr)
        {
            int n = arr.Length;
            int gap = 1;
            
            while (gap < n / 3)
            {
                gap = gap * 3 + 1; 
            }

            while (gap > 0)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    {
                        arr[j] = arr[j - gap];
                    }
                    arr[j] = temp;
                }
                gap /= 3;
            }
        }

        static long MeasureTime(Action<int[]> sortMethod, int[] arr)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            sortMethod(arr);
            sw.Stop();

            return (long)(sw.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency));
        }

        static int[] GenerateRandomArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++) arr[i] = rnd.Next(1, 100000);
            return arr;
        }

        static int[] GenerateSortedArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++) arr[i] = i;
            return arr;
        }

        static int[] GenerateReverseSortedArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++) arr[i] = size - i;
            return arr;
        }

        static int[] CloneArray(int[] source)
        {
            int[] copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }
    }
}