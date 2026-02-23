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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            string input = NumberConverting.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Пожалуйста, введите число",
                                "Ошибка ввода",
                                MessageBoxButton.OK);
                return;
            }
            if (int.TryParse(input, out int number))
            {
                string dvoichnaya = "";
                int num = number;
                if (num == 0)
                {
                    dvoichnaya = "0";
                }
                else
                {
                    while (num > 0)
                    {
                        dvoichnaya = (num % 2) + dvoichnaya;
                        num = num / 2;
                    }
                }
                while (dvoichnaya.Length%4 !=0)
                {
                    dvoichnaya = "0" + dvoichnaya;
                }
                string shesnadcatirichnaya = "";
                for (int i=0; i<dvoichnaya.Length; i +=4)
                {
                    string Chasti = dvoichnaya.Substring(i, 4);
                    switch (Chasti)
                    {
                        case "0000": shesnadcatirichnaya += "0"; break;
                        case "0001": shesnadcatirichnaya += "1"; break;
                        case "0010": shesnadcatirichnaya += "2"; break;
                        case "0011": shesnadcatirichnaya += "3"; break;
                        case "0100": shesnadcatirichnaya += "4"; break;
                        case "0101": shesnadcatirichnaya += "5"; break;
                        case "0110": shesnadcatirichnaya += "6"; break;
                        case "0111": shesnadcatirichnaya += "7"; break;
                        case "1000": shesnadcatirichnaya += "8"; break;
                        case "1001": shesnadcatirichnaya += "9"; break;
                        case "1010": shesnadcatirichnaya += "A"; break;
                        case "1011": shesnadcatirichnaya += "B"; break;
                        case "1100": shesnadcatirichnaya += "C"; break;
                        case "1101": shesnadcatirichnaya += "D"; break;
                        case "1110": shesnadcatirichnaya += "E"; break;
                        case "1111": shesnadcatirichnaya += "F"; break;
                    }
                }
                MessageBox.Show($"Результат: {shesnadcatirichnaya}");
            }
            else
            {
                MessageBox.Show($"{input} не целое число!");
            }
        }
        private void BackToMain_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Hide();
        }
        private void GoToWindow2_Click(object sender, RoutedEventArgs e)
        {
            Window2 window2 = new Window2();
            window2.Show();
            this.Hide();
        }
    }
}
