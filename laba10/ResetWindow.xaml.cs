using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using laba10.Libr;

namespace laba10
{
    public partial class ResetWindow : Window
    {
        private string _generatedCode = null!;
        private string _userEmail = null!;
        private readonly SolidColorBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(255, 107, 107));
        private readonly SolidColorBrush SuccessBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90));
        private DateTime _codeGeneratedTime;
        private const int CODE_VALIDITY_MINUTES = 10;

        public ResetWindow() => InitializeComponent();

        private bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) &&
            Regex.IsMatch(email.Trim(), @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        private bool IsValidPassword(string pwd) =>
            !string.IsNullOrEmpty(pwd) && pwd.Length >= 6 &&
            Regex.IsMatch(pwd, @"^[A-Za-z0-9\p{P}\p{S}]+$", RegexOptions.ECMAScript);

        private void ShowError(TextBlock errorBlock, Control control, string message)
        {
            errorBlock.Text = message;
            errorBlock.Visibility = Visibility.Visible;
            control.SetValue(Control.BorderBrushProperty, ErrorBrush);
        }

        private void HideError(TextBlock errorBlock, Control control)
        {
            errorBlock.Visibility = Visibility.Collapsed;
            control.SetValue(Control.BorderBrushProperty, SuccessBrush);
        }

       
        private void SendCodeBtn_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            if (!IsValidEmail(email))
            {
                ShowError(ErrorEmail, EmailBox, "Введите корректный Email");
                return;
            }

            var ctx = ManagerContext.GetContext();
            var user = ctx.Managers.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                ShowError(ErrorEmail, EmailBox, "Пользователь с таким Email не найден");
                return;
            }

            try
            {
                _generatedCode = EmailService.SendCode(email);
                _userEmail = email;
                _codeGeneratedTime = DateTime.Now;

                MessageBox.Show($"Код отправлен на {email}", "Успешно",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                
                CodeBox.IsEnabled = true;
                NewPasswordBox.IsEnabled = true;
                ConfirmPasswordBox.IsEnabled = true;
                CodeBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
        private void ResetPasswordBtn_Click(object sender, RoutedEventArgs e)
        {
           
  
            if (string.IsNullOrWhiteSpace(CodeBox.Text))
            {
                ShowError(ErrorCode, CodeBox, "Введите код подтверждения");
                return;
            }

            if (CodeBox.Text.Trim() != _generatedCode)
            {
                ShowError(ErrorCode, CodeBox, "Неверный код подтверждения");
                return;
            }

            if (DateTime.Now > _codeGeneratedTime.AddMinutes(CODE_VALIDITY_MINUTES))
            {
                ShowError(ErrorCode, CodeBox, $"Код устарел. Запросите новый (срок действия {CODE_VALIDITY_MINUTES} мин)");
                return;
            }


            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowError(ErrorNewPassword, NewPasswordBox, "Введите новый пароль");
                return;
            }

            if (newPassword.Length < 6)
            {
                ShowError(ErrorNewPassword, NewPasswordBox, "Минимум 6 символов");
                return;
            }

            if (!IsValidPassword(newPassword))
            {
                ShowError(ErrorNewPassword, NewPasswordBox, "Только латиница, цифры и знаки");
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowError(ErrorConfirmPassword, ConfirmPasswordBox, "Пароли не совпадают");
                return;
            }

            // Обновление пароля в бд
            try
            {
                var ctx = ManagerContext.GetContext();
                var user = ctx.Managers.FirstOrDefault(u => u.Email == _userEmail);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                user.Password = PasswordHasher.HashingPassword(newPassword);
                ctx.SaveChanges();

                MessageBox.Show("Пароль успешно изменён! Теперь вы можете войти", "Успешно",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                new LoginWindow().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

      
        private void TogglePasswordVisibility(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string name)
            {
                var pwd = FindName(name) as PasswordBox;
                if (pwd == null) return;

                var grid = pwd.Parent as Grid;
                if (grid == null) return;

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

                if (pwd.Visibility == Visibility.Visible)
                {
                    txt.Text = pwd.Password;
                    pwd.Visibility = Visibility.Collapsed;
                    txt.Visibility = Visibility.Visible;
                    button.Content = "🍪";
                }
                else
                {
                    pwd.Password = txt.Text;
                    txt.Visibility = Visibility.Collapsed;
                    pwd.Visibility = Visibility.Visible;
                    button.Content = "👁";
                    pwd.Focus();
                }
            }
        }
        private void CodeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(CodeBox.Text)) HideError(ErrorCode, CodeBox);
        }

        private void NewPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NewPasswordBox.Password)) HideError(ErrorNewPassword, NewPasswordBox);
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password)) HideError(ErrorConfirmPassword, ConfirmPasswordBox);
        }

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(EmailBox.Text)) HideError(ErrorEmail, EmailBox);
        }

        private void BackToLogin_Click(object sender, MouseButtonEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}