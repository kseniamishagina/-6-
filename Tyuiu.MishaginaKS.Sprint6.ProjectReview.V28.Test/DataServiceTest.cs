using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void ValidGetMatrix()
    {
        DataService ds = new DataService();

        // Матрица 3x3
        int[,] matrix = new int[,]
        {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
        };

        // c=1 (вторая строка), k=0, l=1 (первый и второй столбцы)
        // Исключаем matrix[1,0]=4 и matrix[1,1]=5.
        // Сумма всех = 45. Исключенных = 9.
        // (45 - 9) / (9 - 2) = 36 / 7 = 5.142857...
        double res = ds.GetMatrix(matrix, 0, 10, 1, 0, 1);

        Assert.AreEqual(5.143, res);
    }
}

