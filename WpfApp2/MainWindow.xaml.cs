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
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int count = 0;

            if (radiobatton_1_3.IsChecked == true) count += 1;
            if (radiobatton_2_3.IsChecked == true) count += 1;
            if (radiobatton_3_2.IsChecked == true) count += 1;
            if (radiobatton_4_2.IsChecked == true) count += 1;
            if (radiobatton_5_4.IsChecked == true) count += 1;
            if (radiobatton_6_4.IsChecked == true) count += 1;
            if (radiobatton_7_2.IsChecked == true) count += 1;
            if (radiobatton_8_2.IsChecked == true) count += 1;
            if (radiobatton_9_2.IsChecked == true) count += 1;
            if (radiobatton_10_2.IsChecked == true) count += 1;
            if (radiobatton_11_3.IsChecked == true) count += 1;
            if (radiobatton_12_3.IsChecked == true) count += 1;
            if (radiobatton_13_4.IsChecked == true) count += 1;
            if (radiobatton_14_4.IsChecked == true) count += 1;
            if (radiobatton_15_1.IsChecked == true) count += 1;

            if (count == 15)
            {
                MessageBox.Show($"Количество правильных ответов: {count}/15\nОценка 5");
            }
            else if (count == 0)
            {
                MessageBox.Show("Ответьте хотябы на один вопрос");
            }
            else if (count >= 11)
            {
                MessageBox.Show($"Количество правильных ответов: {count}/15\nОценка 4");
            }
            else if (count >= 8)
            {
                MessageBox.Show($"Количество правильных ответов: {count}/15\nОценка 3");
            }
            else if (count <= 7)
            {
                MessageBox.Show($"Количество правильных ответов: {count}/15\nОценка 2");
            }
        }
    }
}