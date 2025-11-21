using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ClearControls();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"^[0-9]$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void Register(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name_.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }

            if (!int.TryParse(age_.Text, out int age) || age < 1 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (1-120)");
                return;
            }

            if (pass_.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов");
                return;
            }

            MessageBox.Show("Регистрация успешна!");
            ClearControls();
        }

        private void ClearControls()
        {
            name_.Text = "";
            age_.Text = "";
            pass_.Password = "";
        }
    }
}