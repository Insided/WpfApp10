using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfExample
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            
            ResultText.Text = "—";

            try
            {
              
                if (RadioV0.IsChecked == true)
                {
                    CalcVariant0();
                }
                else if (RadioV11.IsChecked == true)
                {
                    CalcVariant11();
                }
                else
                {
                    ShowError();
                    MessageBox.Show("Пожалуйста, выберите вариант (0 или 11) перед расчетом.");
                }
            }
            catch (Exception ex)
            {
                ShowError();
                MessageBox.Show("Ошибка при расчете: " + ex.Message);
            }
        }

            private void CalcVariant0()
        {
            double S = 0;

            if (Radio1.IsChecked == true)
            {
                if (!TryParseDouble(R1TextA.Text, out double a)) return;
                double f = Convert.ToDouble(R1ComboF.Text);
                S = Math.Sin(f * a);
            }
            else if (Radio2.IsChecked == true)
            {
                if (!TryParseDouble(R2TextA.Text, out double a)) return;
                if (!TryParseDouble(R2TextB.Text, out double b)) return;
                double f = Convert.ToDouble(R2ComboF.Text);
                S = Math.Cos(f * a) + Math.Sin(f * b);
            }
            else if (Radio3.IsChecked == true)
            {
                if (!TryParseDouble(R3TextA.Text, out double a)) return;
                if (!TryParseDouble(R3TextB.Text, out double b)) return;
                double c = Convert.ToDouble(R3ComboC.Text);
                double d = Convert.ToDouble(R3ComboD.Text);
                S = c * a * a + d * b * b;
            }
            else if (Radio4.IsChecked == true)
            {
                if (!TryParseDouble(R4TextA.Text, out double a)) return;
                double c = Convert.ToDouble(R4ComboC.Text);

                if (!int.TryParse(R4TextD.Text, out int d) || d < 0)
                {
                    ShowError();
                    MessageBox.Show("Для формулы 4 значение 'd' должно быть целым неотрицательным числом!");
                    return;
                }

                S = 0;
                for (int i = 0; i <= d; i++)
                    S += Math.Pow(c + a, i);
            }
            else
            {
                ShowError();
                MessageBox.Show("Выберите одну из формул (1-4) для варианта 0.");
                return;
            }

            ShowResult(S);
        }

        private void CalcVariant11()
        {
            int N = Convert.ToInt32(((ComboBoxItem)V11_N.SelectedItem).Content);
            int K = Convert.ToInt32(((ComboBoxItem)V11_K.SelectedItem).Content);

            if (!TryParseDouble(V11_X.Text, out double x)) return;
            if (!TryParseDouble(V11_Y.Text, out double y)) return;

            double Z = 0;
            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    Z += (Math.Sin(Math.Pow(y, i)) + i * x) / ((i + 1) * j);
                }
            }
            ShowResult(Z);
        }

            private bool TryParseDouble(string text, out double value)
        {
            string input = text.Trim().Replace('.', ',');
            if (double.TryParse(input, out value))
            {
                return true;
            }
            ShowError();
            MessageBox.Show("Неверный формат числа.");
            return false;
        }

        private void ShowResult(double value)
        {
            ResultText.Foreground = Brushes.Black;
            ResultText.Text = value.ToString("F4");
        }

        private void ShowError()
        {
            ResultText.Foreground = Brushes.Black;
            ResultText.Text = "Неверно";
        }
    }
}