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
using laba10.Libr;
using System.Text.RegularExpressions;

namespace laba10
{

    public partial class LoginWindow : Window
    {
        private readonly SolidColorBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(255, 107, 107));
        private readonly SolidColorBrush SuccessBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90));

        
        private bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) &&
            Regex.IsMatch(email.Trim(), @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        public LoginWindow()
        {
            InitializeComponent();
        }
        private void ShowError(string msg)
        {
            ErrorBlock.Text = msg;
            ErrorBlock.Visibility = Visibility.Visible;
            EmailBox.BorderBrush = ErrorBrush;
            PasswordBox.BorderBrush = ErrorBrush;
        }
        private void HideError()
        {
            ErrorBlock.Visibility = Visibility.Collapsed;
            EmailBox.BorderBrush = SuccessBrush;
            PasswordBox.BorderBrush = SuccessBrush;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
           
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Поле обязательно"); return;
            }
          
            if (!IsValidEmail(email))
            {
                ShowError("Некорректный формат email"); return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль"); return;
            }
            HideError();

            var context = ManagerContext.GetContext();
            var user = context.Managers.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                ShowError("Пользователь с таким Email не найден");
                return;
            }

            if (PasswordHasher.VerifyPassword(password, user.Password))
            {
                new HomeWindow(user).Show();
                this.Close();
            }
            else
            {
                ShowError("Неверный пароль");
            }
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailBox.Text)) { ShowError("Поле обязательно"); return; }
            if (!IsValidEmail(EmailBox.Text)) { ShowError("Некорректный формат email"); return; }
            HideError();
        }

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(EmailBox.Text) && IsValidEmail(EmailBox.Text)) HideError();
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PasswordBox.Password)) { ShowError("Введите пароль"); return; }
            HideError();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(PasswordBox.Password)) HideError();
        }

        private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
        private void ForgotPassword_Click(object sender, MouseButtonEventArgs e)
        {
            new ResetWindow().Show();
            this.Close();
        }
        // ===== НОВОЕ: переключение видимости пароля =====
        private void TogglePasswordVisibility(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string name)
            {
                var pwd = FindName(name) as PasswordBox;
                if (pwd == null) return;

                var grid = pwd.Parent as Grid;
                if (grid == null) return;

                // Ищем или создаём TextBox для отображения пароля
                var txt = grid.Children.OfType<TextBox>().FirstOrDefault();
                if (txt == null)
                {
                    txt = new TextBox
                    {
                        Background = new SolidColorBrush(Color.FromRgb(58, 58, 74)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(1, 1, 1, 1),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90)),
                        Padding = new Thickness(12, 10, 12, 10),
                        FontSize = 14,
                        Margin = new Thickness(0, 5, 0, 5),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetColumn(txt, 0);
                    grid.Children.Insert(0, txt);
                }

                // Переключаем видимость
                if (pwd.Visibility == Visibility.Visible)
                {
                    txt.Text = pwd.Password;
                    pwd.Visibility = Visibility.Collapsed;
                    txt.Visibility = Visibility.Visible;
                    button.Content = "🍪"; // иконка "скрыть"
                }
                else
                {
                    pwd.Password = txt.Text;
                    txt.Visibility = Visibility.Collapsed;
                    pwd.Visibility = Visibility.Visible;
                    button.Content = "👁"; // иконка "показать"
                    pwd.Focus();
                }
            }
        }
    }
}