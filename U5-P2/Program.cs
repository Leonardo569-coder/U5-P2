using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U5_P2
{
    class SortingProgram
    {
        // ---------- BUBBLE SORT ----------
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j] > arr[j + 1])
                        Swap(arr, j, j + 1);
        }

        // ---------- SELECTION SORT ----------
        static void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j] < arr[min])
                        min = j;
                Swap(arr, min, i);
            }
        }

        // ---------- INSERTION SORT ----------
        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        // ---------- QUICK SORT ----------
        static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }

        static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
                if (arr[j] < pivot)
                    Swap(arr, ++i, j);

            Swap(arr, i + 1, high);
            return i + 1;
        }

        // ---------- MERGE SORT ----------
        static void MergeSort(int[] arr)
        {
            if (arr.Length <= 1) return;

            int mid = arr.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];

            Array.Copy(arr, left, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            MergeSort(left);
            MergeSort(right);
            Merge(arr, left, right);
        }

        static void Merge(int[] arr, int[] left, int[] right)
        {
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
                arr[k++] = (left[i] < right[j]) ? left[i++] : right[j++];

            while (i < left.Length) arr[k++] = left[i++];
            while (j < right.Length) arr[k++] = right[j++];
        }

        // ---------- UTILITIES ----------
        static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        static void PrintArray(int[] arr)
        {
            foreach (int n in arr)
                Console.Write(n + " ");
            Console.WriteLine();
        }

        static int[] GetSampleArray()
        {
            return new int[] { 38, 27, 43, 3, 9, 82, 10 };
        }

        // ---------- MAIN ----------
        static void Main()
        {
            int option;
            do
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("   SORTING METHODS - C# CONSOLE");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Bubble Sort");
                Console.WriteLine("2. Selection Sort");
                Console.WriteLine("3. Insertion Sort");
                Console.WriteLine("4. Quick Sort");
                Console.WriteLine("5. Merge Sort");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                int.TryParse(Console.ReadLine(), out option);

                if (option >= 1 && option <= 5)
                {
                    int[] array = GetSampleArray();

                    Console.WriteLine("\nOriginal array:");
                    PrintArray(array);

                    switch (option)
                    {
                        case 1: BubbleSort(array); break;
                        case 2: SelectionSort(array); break;
                        case 3: InsertionSort(array); break;
                        case 4: QuickSort(array, 0, array.Length - 1); break;
                        case 5: MergeSort(array); break;
                    }

                    Console.WriteLine("Sorted array:");
                    PrintArray(array);
                    Console.ReadKey();
                }

            } while (option != 6);
        }
    }
}