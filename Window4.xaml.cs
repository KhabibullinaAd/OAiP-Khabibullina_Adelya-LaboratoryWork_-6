using System;
using System.Text;
using System.Windows;

namespace OAIP_lab2
{
    public partial class Window4 : Window
    {
        private int[,] originalMatrix;
        private Random random = new Random();

        public Window4()
        {
            InitializeComponent();
        }
        private void CreateMatrix_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RowsBox.Text, out int rows) ||
                !int.TryParse(ColsBox.Text, out int cols))
            {
                MessageBox.Show("Введите целые числа!");
                return;
            }

            if (rows <= 0 || cols <= 0)
            {
                MessageBox.Show("Размеры матрицы должны быть положительными!");
                return;
            }
            originalMatrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    originalMatrix[i, j] = random.Next(0, 51);
                }
            }
            ShowMatrix(originalMatrix, OriginalMatrixText);
            RotatedMatrixText.Text = "Нажмите 'Повернуть матрицу'";
        }
        private void ShowMatrix(int[,] matrix, System.Windows.Controls.TextBlock output)
        {
            string result = "";

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            result = result + $"Размер: {rows}×{cols}\n";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result = result + matrix[i, j] + " ";
                }
                result = result + "\n";
            }

            output.Text = result;
        }

        private void RotateButton_Click(object sender, RoutedEventArgs e)
        {
            if (originalMatrix == null)
            {
                MessageBox.Show("Сначала создайте матрицу!");
                return;
            }

            int oldRows = originalMatrix.GetLength(0);
            int oldCols = originalMatrix.GetLength(1);


            int[,] rotatedMatrix = new int[oldCols, oldRows];

            for (int i = 0; i < oldRows; i++)
            {
                for (int j = 0; j < oldCols; j++)
                {
                    int newRow = oldCols - 1 - j;
                    int newCol = i;
                    rotatedMatrix[newRow, newCol] = originalMatrix[i, j];
                }
            }

            ShowMatrix(rotatedMatrix, RotatedMatrixText);

            string info = $"Было: {oldRows}×{oldCols}\n";
            info = info + $"Стало: {oldCols}×{oldRows}\n";
            info = info + "Поворот на 90° против часовой стрелки!";

            MessageBox.Show(info, "Поворот произведен");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Window3 window3 = new Window3();
            window3.Show();
            this.Close();
        }
        private void GoToWindow5_Click(object sender, RoutedEventArgs e)
        {
            Window5 window5 = new Window5();
            window5.Show();
            this.Hide();
        }
    }
}