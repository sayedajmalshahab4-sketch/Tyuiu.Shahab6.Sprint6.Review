using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.Shahab6.Sprint6.V26.Lib;

namespace Tyuiu.Shahab6.Sprint6.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix_ValidData_ReturnsTrue()
        {
            DataService ds = new DataService();

            bool result = ds.ValidGetMatrix(
                n: 5,
                m: 5,
                n1: -10,
                n2: 10,
                r: 2,
                k: 1,
                l: 3
            );

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidGetMatrix_InvalidN1N2_ReturnsFalse()
        {
            DataService ds = new DataService();

            bool result = ds.ValidGetMatrix(
                n: 5,
                m: 5,
                n1: 10,
                n2: -10, // n1 > n2
                r: 2,
                k: 1,
                l: 3
            );

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidGetMatrix_InvalidKGreaterL_ReturnsFalse()
        {
            DataService ds = new DataService();

            bool result = ds.ValidGetMatrix(
                n: 5,
                m: 5,
                n1: -10,
                n2: 10,
                r: 2,
                k: 3,
                l: 1 // K > L
            );

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetMatrix_ValidData_ReturnsCorrectProduct()
        {
            DataService ds = new DataService();

            // Создаём тестовую матрицу
            int[,] array = new int[,]
            {
                { 1, 2, 3, 4, 5 },
                { 6, 7, 8, 9, 10 },
                { 11, 12, 13, 14, 15 }
            };

            // В строке 1 (вторая строка): 7, 8, 9
            // Нечётные: 7, 9
            // Произведение: 7 * 9 = 63
            int result = ds.GetMatrix(array, 1, 0, 3);

            Assert.AreEqual(63, result);
        }

        [TestMethod]
        public void GetMatrix_NoOddElements_ReturnsZero()
        {
            DataService ds = new DataService();

            int[,] array = new int[,]
            {
                { 2, 4, 6, 8 },
                { 10, 12, 14, 16 }
            };

            int result = ds.GetMatrix(array, 0, 0, 3);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetMatrix_InvalidR_ThrowsException()
        {
            DataService ds = new DataService();

            int[,] array = new int[,]
            {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            int result = ds.GetMatrix(array, 5, 0, 2); // R вне диапазона
        }

        [TestMethod]
        public void GenerateMatrix_ValidParameters_ReturnsCorrectSize()
        {
            DataService ds = new DataService();

            int n = 3;
            int m = 4;
            int n1 = -5;
            int n2 = 5;

            int[,] matrix = ds.GenerateMatrix(n, m, n1, n2);

            Assert.AreEqual(n, matrix.GetLength(0));
            Assert.AreEqual(m, matrix.GetLength(1));
        }
    }
}