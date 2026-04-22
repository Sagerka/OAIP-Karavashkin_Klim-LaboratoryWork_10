using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using laba10.Libr;

namespace laba10
{
    public partial class LoginWindow : Window
    {
        private readonly SolidColorBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(255, 107, 107));
        private readonly SolidColorBrush SuccessBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90));

        public LoginWindow() => InitializeComponent();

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
            string password = PasswordBox.Password; // .Trim() убран — пробелы могут быть частью пароля

            var (emailValid, emailError) = Validator.ValidateEmail(email);
            if (!emailValid) { ShowError(emailError); return; }

            var (pwdValid, pwdError) = Validator.ValidatePassword(password);
            if (!pwdValid) { ShowError(pwdError); return; }

            HideError();

            var context = ManagerContext.GetContext();
            var user = context.Managers.FirstOrDefault(u => u.Email == email);

            if (user == null) { ShowError("Пользователь с таким Email не найден"); return; }

            if (PasswordHasher.VerifyPassword(password, user.Password))
            {
                new HomeWindow(user).Show();
                this.Close();
            }
            else { ShowError("Неверный пароль"); }
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidateEmail(EmailBox.Text);
            if (!isValid) { ShowError(error); return; }
            HideError();
        }

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.ValidateEmail(EmailBox.Text);
            if (isValid) HideError();
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidatePassword(PasswordBox.Password);
            if (!isValid) { ShowError(error); return; }
            HideError();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            var (isValid, _) = Validator.ValidatePassword(PasswordBox.Password);
            if (isValid) HideError();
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
                if (pwd.Visibility == Visibility.Visible) { txt.Text = pwd.Password; pwd.Visibility = Visibility.Collapsed; txt.Visibility = Visibility.Visible; button.Content = "🍪"; }
                else { pwd.Password = txt.Text; txt.Visibility = Visibility.Collapsed; pwd.Visibility = Visibility.Visible; button.Content = "👁"; pwd.Focus(); }
            }
        }
    }
}