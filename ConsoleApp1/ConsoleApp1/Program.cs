using System;

class Program
{
    static void Main()
    {
        var rand = new Random();

        // 1. Одномерный массив заданного размера в диапазоне [minVal, maxVal]
        Console.Write("Введите размер массива N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Введите минимум диапазона: ");
        int min1 = int.Parse(Console.ReadLine()!);
        Console.Write("Введите максимум диапазона: ");
        int max1 = int.Parse(Console.ReadLine()!);

        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = rand.Next(min1, max1 + 1);
        }

        Console.WriteLine("Одномерный массив:");
        Console.WriteLine(string.Join(" ", arr));

        // 2. Двумерный массив (матрица) NxM в диапазоне [minVal, maxVal]
        Console.Write("\nВведите количество строк N: ");
        int rows = int.Parse(Console.ReadLine()!);
        Console.Write("Введите количество столбцов M: ");
        int cols = int.Parse(Console.ReadLine()!);
        Console.Write("Введите минимум диапазона матрицы: ");
        int min2 = int.Parse(Console.ReadLine()!);
        Console.Write("Введите максимум диапазона матрицы: ");
        int max2 = int.Parse(Console.ReadLine()!);

        int[,] matrix = new int[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rand.Next(min2, max2 + 1);
            }
        }

        Console.WriteLine("Матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4} ");
            }
            Console.WriteLine();
        }
    }
}