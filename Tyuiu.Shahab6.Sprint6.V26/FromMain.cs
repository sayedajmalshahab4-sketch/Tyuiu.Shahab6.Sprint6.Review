using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.Shahab6.Sprint6.V26.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.Shahab6.Sprint6.V26
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();
        private int[,] matrix;
        // private int r; matchX; // ЭТО ЛИШНЕЕ - УДАЛИТЕ ЭТУ СТРОКУ

        public FormMain()
        {
            InitializeComponent();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.ReadOnly = true;
            dataGridViewMatrix.RowHeadersVisible = false;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем параметры
                int n = int.Parse(textBoxN.Text);
                int m = int.Parse(textBoxM.Text);
                int n1 = int.Parse(textBoxN1.Text);
                int n2 = int.Parse(textBoxN2.Text);

                // Проверяем корректность
                if (n <= 1 || m <= 1)
                    throw new Exception("N и M должны быть больше 1");

                if (n1 >= n2)
                    throw new Exception("n1 должно быть меньше n2");

                // Генерируем матрицу
                matrix = ds.GenerateMatrix(n, m, n1, n2);

                // Отображаем матрицу
                DisplayMatrix(matrix);

                // Активируем кнопку вычисления
                buttonCalculate.Enabled = true;

                labelStatus.Text = "Матрица сгенерирована успешно";
                labelStatus.ForeColor = Color.Green;
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // Настраиваем DataGridView
            dataGridViewMatrix.ColumnCount = cols;
            dataGridViewMatrix.RowCount = rows;

            // Заполняем заголовки столбцов
            for (int j = 0; j < cols; j++)
            {
                dataGridViewMatrix.Columns[j].HeaderText = $"Столбец {j}";
            }

            // Заполняем ячейки
            for (int i = 0; i < rows; i++)
            {
                dataGridViewMatrix.Rows[i].HeaderCell.Value = $"Строка {i}";

                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = matrix[i, j];

                    // Подсвечиваем отрицательные числа красным
                    if (matrix[i, j] < 0)
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Style.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (matrix == null)
                {
                    throw new Exception("Сначала сгенерируйте матрицу");
                }

                // Получаем параметры
                int r = int.Parse(textBoxR.Text);
                int k = int.Parse(textBoxK.Text);
                int l = int.Parse(textBoxL.Text);

                // Проверяем корректность
                if (r < 0 || r >= matrix.GetLength(0))
                    throw new Exception($"Номер строки R должен быть от 0 до {matrix.GetLength(0) - 1}");

                if (k < 0 || l < 0 || k >= matrix.GetLength(1) || l >= matrix.GetLength(1))
                    throw new Exception($"Индексы K и L должны быть от 0 до {matrix.GetLength(1) - 1}");

                if (k > l)
                    throw new Exception("K должен быть меньше или равен L");

                // Вычисляем результат
                int result = ds.GetMatrix(matrix, r, k, l);

                // Отображаем результат
                textBoxResult.Text = result.ToString();

                labelStatus.Text = $"Вычисление выполнено успешно: произведение = {result}";
                labelStatus.ForeColor = Color.Green;
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelStatus.Text = "Ошибка: " + ex.Message;
                labelStatus.ForeColor = Color.Red;
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Инструкция по использованию:\n\n" +
                "1. Введите размеры матрицы N и M (больше 1)\n" +
                "2. Введите диапазон чисел n1 и n2 (n1 < n2)\n" +
                "3. Нажмите 'Сгенерировать матрицу'\n" +
                "4. Введите номер строки R (начинается с 0)\n" +
                "5. Введите K и L (границы индексов в строке, K ≤ L)\n" +
                "6. Нажмите 'Вычислить произведение'\n\n" +
                "Результат: произведение нечётных элементов в строке R\n" +
                "между индексами K и L включительно.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}