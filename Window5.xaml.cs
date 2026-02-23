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
    public partial class Window5 : Window
    {
        public Window5()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(A.Text) || string.IsNullOrWhiteSpace(B.Text) || string.IsNullOrWhiteSpace(x.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка",
                MessageBoxButton.OK);
                    return;
                }
                if (!double.TryParse(A.Text, out double coefficientA))
                {
                    MessageBox.Show("Коэффициент A должен быть числом!\n" +
                                   "Используйте запятую для дробных чисел.",
                                   "Ошибка ввода",
                                   MessageBoxButton.OK);
                    return;
                }
                if (!double.TryParse(B.Text, out double coefficientB))
                {
                    MessageBox.Show("Коэффициент B должен быть числом!\n" +
                                   "Используйте запятую для дробных чисел.",
                                   "Ошибка ввода",
                                   MessageBoxButton.OK);
                    return;
                }
                if (!double.TryParse(x.Text, out double xValue))
                {
                    MessageBox.Show("Множитель x должен быть числом!\n" +
                                   "Используйте запятую для дробных чисел.",
                                   "Ошибка ввода",
                                   MessageBoxButton.OK);
                    return;
                }
                Equation equation=new Equation(coefficientA, coefficientB);
                double y = equation.Function(xValue);
                MessageBox.Show($"Результат: {y}", "Результат",
                       MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                       "Ошибка",
                       MessageBoxButton.OK);
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Window4 window4 = new Window4();
            window4.Show();
            this.Close();
        }
        public class Equation
        {
            private double first;
            private double second;
            public double First
            {
                get { return first; }
                set { first = value; }
            }

            public double Second
            {
                get { return second; }
                set { second = value; }
            }
            public Equation(double coefficientA, double coefficientB)
            {
                first = coefficientA;
                second = coefficientB;
            }
            public double Function(double x)
            {
                return first * x+second;
            }
        }
    }
}
