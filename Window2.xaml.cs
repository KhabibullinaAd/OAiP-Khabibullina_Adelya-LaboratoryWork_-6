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
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            string input = NumberConverting.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Пожалуйста, введите числа",
                                "Ошибка ввода",
                                MessageBoxButton.OK);
                return;
            }
            char[] chars = { ',', ' ', ';' };
            string[] num = input.Split(chars, StringSplitOptions.RemoveEmptyEntries);
            if (num.Length == 0)
            {
                MessageBox.Show("Не найдено чисел для обработки! Попробуйте снова");
                return;
            }
            List<int> numbers = new List<int>();
            for (int i = 0; i < num.Length; i++)
            {
                if (int.TryParse(num[i], out int number))
                {
                    numbers.Add(number);
                }
                else
                {
                    MessageBox.Show($"Вводите только целые числа.",
                                    "Ошибка ввода",
                                    MessageBoxButton.OK);
                    return;
                }
            }
            bool neighbors = false;
            for (int i = 0; i < numbers.Count - 1; i++)
            {
                if (numbers[i] == numbers[i + 1])
                {
                    neighbors = true;
                }
            }
            if (neighbors == false)
            {
                MessageBox.Show("Повторяющихся соседей нет!");
            }
            else
            {
                MessageBox.Show("Обнаружены повторяющиеся соседи!");
            }
        }
        private void BackToMain_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1();
            window1.Show();
            this.Hide();
        }
        private void GoToWindow3_Click(object sender, RoutedEventArgs e)
        {
            Window3 window3 = new Window3();
            window3.Show();
            this.Hide();
        }
    }
}
