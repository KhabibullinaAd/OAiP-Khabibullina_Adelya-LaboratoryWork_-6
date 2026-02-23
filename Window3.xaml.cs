using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OAIP_lab2
{
    public partial class Window3 : Window
    {
        private int[,] matrix;
        private Random random = new Random();
        public Window3()
        {
            InitializeComponent();
            CreateMatrix();
        }
        private void CreateMatrix()
        {
            matrix = new int[18, 24];
            for (int i = 0; i < 18; i++)
            {
                for (int j = 0; j < 24; j++)
                {
                    matrix[i, j] = random.Next(0, 100);
                }
            }
            ShowMatrix();
        }
        private void ShowMatrix()
        {
            string text = "";
            for (int i = 0; i < 18; i++)
            {
                for (int j = 0; j < 24; j++)
                {
                    text += matrix[i, j] + " ";
                }
                text += "\n";
            }
            OriginalMatrix.Text = text;
        }
        private void SwapButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(I.Text, out int col1) ||
                !int.TryParse(J.Text, out int col2))
            {
                MessageBox.Show("Введите числа!");
                return;
            }
            int i = int.Parse(I.Text);
            int j = int.Parse(J.Text);
            if (i < 1 || i > 24 || j < 1 || j > 24)
            {
                MessageBox.Show("Столбцы должны быть от 1 до 24!");
                return;
            }
            if (i >= j)
            {
                MessageBox.Show("Должно быть i < j!");
                return;
            }
            for (int row = 0; row < 18; row++)
            {
                int value = matrix[row, i - 1];
                matrix[row, i - 1] = matrix[row, j - 1];
                matrix[row, j - 1] = value;
            }
            string text = "Результат: \n";
            for (int row = 0; row < 18; row++)
            {
                for (int col = 0; col < 24; col++)
                {
                    text += matrix[row, col] + " ";
                }
                text += "\n";
            }

            ResultMatrix.Text = text;
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Window2 window2 = new Window2();
            window2.Show();
            this.Close();
        }
        private void GoToWindow4_Click(object sender, RoutedEventArgs e)
        {
            Window4 window4 = new Window4();
            window4.Show();
            this.Hide();
        }
    }
}