using System;

namespace Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28.Lib;

public class DataService 
{
    public double GetMatrix(int[,] array, int n1, int n2, int c, int k, int l)
    {
        // Проверка на корректность
        if (n1 >= n2) throw new ArgumentException("n1 должно быть меньше n2");
        if (k > l) throw new ArgumentException("k должно быть меньше или равно l");

        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        // c - это индекс строки (R), k и l - индексы столбцов
        if (c < 0 || c >= rows) throw new ArgumentException("Строка C вне диапазона");
        if (k < 0 || l >= cols) throw new ArgumentException("Столбцы K или L вне диапазона");

        double totalSum = 0;
        int totalCount = 0;

        double excludedSum = 0;
        int excludedCount = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                totalSum += array[i, j];
                totalCount++;

                // Исключаем элементы в заданной строке C от столбца K до L
                if (i == c && j >= k && j <= l)
                {
                    excludedSum += array[i, j];
                    excludedCount++;
                }
            }
        }

        int remainingCount = totalCount - excludedCount;
        if (remainingCount == 0) return 0;

        // Среднее арифметическое
        double result = (totalSum - excludedSum) / remainingCount;

        return Math.Round(result, 3);
    }
}


