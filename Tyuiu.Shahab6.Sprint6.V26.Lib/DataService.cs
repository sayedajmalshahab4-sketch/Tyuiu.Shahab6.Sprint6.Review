using System;

namespace Tyuiu.Shahab6.Sprint6.V26.Lib
{
    public class DataService
    {
        // Метод для проверки корректности ввода
        public bool ValidGetMatrix(int n, int m, int n1, int n2, int r, int k, int l)
        {
            if (n <= 1 || m <= 1)
                return false;

            if (n1 >= n2)
                return false;

            if (r < 0 || r >= n)
                return false;

            if (k < 0 || l < 0 || k >= m || l >= m)
                return false;

            if (k > l)
                return false;

            return true;
        }

        // Метод генерации матрицы с чередованием отрицательных чисел в столбцах
        public int[,] GenerateMatrix(int n, int m, int n1, int n2)
        {
            Random random = new Random();
            int[,] matrix = new int[n, m];

            for (int j = 0; j < m; j++)
            {
                bool needNegative = (j % 2 == 0); // Чередуем столбцы для отрицательных чисел

                for (int i = 0; i < n; i++)
                {
                    if (needNegative)
                    {
                        // Генерируем отрицательное число
                        matrix[i, j] = -random.Next(Math.Abs(n1), Math.Abs(n2) + 1);
                    }
                    else
                    {
                        // Генерируем положительное число
                        matrix[i, j] = random.Next(n1, n2 + 1);
                    }

                    // Меняем чередование через случайное количество строк
                    if (random.Next(0, 3) == 0) // С вероятностью 1/3
                    {
                        needNegative = !needNegative;
                    }
                }
            }

            return matrix;
        }

        // Основной метод для вычисления произведения нечётных элементов
        public int GetMatrix(int[,] array, int r, int k, int l)
        {
            if (r < 0 || r >= array.GetLength(0))
                throw new ArgumentException("Некорректный номер строки R");

            if (k < 0 || l < 0 || k >= array.GetLength(1) || l >= array.GetLength(1))
                throw new ArgumentException("Некорректные индексы K или L");

            if (k > l)
                throw new ArgumentException("K должен быть меньше или равен L");

            int product = 1;
            bool foundOdd = false;

            for (int j = k; j <= l; j++)
            {
                int element = array[r, j];

                if (element % 2 != 0) // Проверка на нечётность
                {
                    product *= element;
                    foundOdd = true;
                }
            }

            if (!foundOdd)
                return 0; // Если нечётных элементов нет

            return product;
        }
    }
}