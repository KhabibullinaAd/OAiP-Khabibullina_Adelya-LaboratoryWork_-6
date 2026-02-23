using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OAIP_lab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            string input = Number.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Пожалуйста, введите число",
                                "Ошибка ввода",
                                MessageBoxButton.OK);
                return;
            }
            if (double.TryParse(input, out double number))
            {
                if (number > 0)
                {
                    MessageBox.Show($"{number} положительное!");
                }
                else if (number < 0)
                {
                    MessageBox.Show($"{number} отрицательное!");
                }
                else
                {
                    MessageBox.Show($"{number} это нолик!");
                }
            }
            else
            {
                MessageBox.Show($"'{input}' не является числом!\nВведите целое или дробное число",
                              "Ошибка ввода",
                              MessageBoxButton.OK);
            }
        }
        private void GoToWindow2_Click(object sender, RoutedEventArgs e)
        {
            Window1 window2 = new Window1();
            window2.Show();
            this.Hide();
        }
    }
}