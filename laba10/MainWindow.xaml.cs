#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using laba10.Libr;

namespace laba10
{
    public partial class MainWindow : Window
    {
        private readonly SolidColorBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(255, 107, 107));
        private readonly SolidColorBrush SuccessBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90));

        public MainWindow() => InitializeComponent();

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

        private void FirstNameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidateName(FirstNameBox.Text);
            if (!isValid) ShowError(ErrorFirstName, FirstNameBox, error);
            else HideError(ErrorFirstName, FirstNameBox);
        }
        private void FirstNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.ValidateName(FirstNameBox.Text);
            if (isValid) HideError(ErrorFirstName, FirstNameBox);
        }

        private void LastNameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidateName(LastNameBox.Text);
            if (!isValid) ShowError(ErrorLastName, LastNameBox, error);
            else HideError(ErrorLastName, LastNameBox);
        }
        private void LastNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.ValidateName(LastNameBox.Text);
            if (isValid) HideError(ErrorLastName, LastNameBox);
        }

        private void BirthdayBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error, bDate) = Validator.ValidateDate(BirthdayBox.Text);
            if (!isValid) { ShowError(ErrorBirthday, BirthdayBox, error); return; }

            var (_, _, hDate) = Validator.ValidateDate(HireDateBox.Text);
            if (bDate.HasValue && hDate.HasValue && bDate > hDate) 
            { ShowError(ErrorBirthday, BirthdayBox, "Не может быть позже даты приема"); return; }

            if (bDate > DateTime.Today) ShowError(ErrorBirthday, BirthdayBox, "Не может быть в будущем");
            else if (bDate.Value.Year < 1950) ShowError(ErrorBirthday, BirthdayBox, "Некорректный год");
            else HideError(ErrorBirthday, BirthdayBox);
        }
        private void BirthdayBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _, d) = Validator.ValidateDate(BirthdayBox.Text);
            if (isValid && d <= DateTime.Today && d.Value.Year >= 1950) HideError(ErrorBirthday, BirthdayBox);
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidateEmail(EmailBox.Text);
            if (!isValid) ShowError(ErrorEmail, EmailBox, error);
            else HideError(ErrorEmail, EmailBox);
        }
        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.ValidateEmail(EmailBox.Text);
            if (isValid) HideError(ErrorEmail, EmailBox);
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e) { ValidatePassword(); ValidateConfirmPassword(); }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) { ValidatePassword(); ValidateConfirmPassword(); }
        private void ValidatePassword()
        {
            var (isValid, error) = Validator.ValidatePassword(PasswordBox.Password);
            if (!isValid) ShowError(ErrorPassword, PasswordBox, error);
            else HideError(ErrorPassword, PasswordBox);
        }

        private void ConfirmPasswordBox_LostFocus(object sender, RoutedEventArgs e) => ValidateConfirmPassword();
        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e) => ValidateConfirmPassword();
        private void ValidateConfirmPassword()
        {
            if (ConfirmPasswordBox.Password.Length == 0) return;
            if (ConfirmPasswordBox.Password != PasswordBox.Password) 
                ShowError(ErrorConfirmPassword, ConfirmPasswordBox, "Пароли не совпадают");
            else HideError(ErrorConfirmPassword, ConfirmPasswordBox);
        }

        private void PhoneBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.ValidatePhone(PhoneBox.Text);
            if (!isValid) ShowError(ErrorPhone, PhoneBox, error);
            else HideError(ErrorPhone, PhoneBox);
        }
        private void PhoneBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.ValidatePhone(PhoneBox.Text);
            if (isValid) HideError(ErrorPhone, PhoneBox);
        }

        private void SalaryBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var baseCheck = Validator.CheckBaseText(SalaryBox.Text);
            if (!baseCheck.IsValid) { ShowError(ErrorSalary, SalaryBox, baseCheck.Error); return; }
            if (!decimal.TryParse(SalaryBox.Text, out _)) ShowError(ErrorSalary, SalaryBox, "Введите число");
            else HideError(ErrorSalary, SalaryBox);
        }
        private void SalaryBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var baseCheck = Validator.CheckBaseText(SalaryBox.Text);
            if (baseCheck.IsValid && decimal.TryParse(SalaryBox.Text, out _)) HideError(ErrorSalary, SalaryBox);
        }

        private void HireDateBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error, hDate) = Validator.ValidateDate(HireDateBox.Text);
            if (!isValid) { ShowError(ErrorHireDate, HireDateBox, error); return; }

            var (_, _, bDate) = Validator.ValidateDate(BirthdayBox.Text);
            if (bDate.HasValue && hDate.HasValue && bDate > hDate) 
            { ShowError(ErrorHireDate, HireDateBox, "Не может быть раньше рождения"); return; }

            if (hDate > DateTime.Today) ShowError(ErrorHireDate, HireDateBox, "Не может быть в будущем");
            else HideError(ErrorHireDate, HireDateBox);
        }
        private void HireDateBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _, d) = Validator.ValidateDate(HireDateBox.Text);
            if (isValid && d <= DateTime.Today) HideError(ErrorHireDate, HireDateBox);
        }

        private void DepartmentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.CheckBaseText(DepartmentBox.Text);
            if (!isValid) ShowError(ErrorDepartment, DepartmentBox, error);
            else HideError(ErrorDepartment, DepartmentBox);
        }
        private void DepartmentBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.CheckBaseText(DepartmentBox.Text);
            if (isValid) HideError(ErrorDepartment, DepartmentBox);
        }

        private void PositionBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var (isValid, error) = Validator.CheckBaseText(PositionBox.Text);
            if (!isValid) ShowError(ErrorPosition, PositionBox, error);
            else HideError(ErrorPosition, PositionBox);
        }
        private void PositionBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var (isValid, _) = Validator.CheckBaseText(PositionBox.Text);
            if (isValid) HideError(ErrorPosition, PositionBox);
        }

        
        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            bool hasErrors = false;

            if (!Validator.ValidateName(FirstNameBox.Text).IsValid) { FirstNameBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidateName(LastNameBox.Text).IsValid) { LastNameBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.CheckBaseText(DepartmentBox.Text).IsValid) { DepartmentBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.CheckBaseText(PositionBox.Text).IsValid) { PositionBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidateDate(BirthdayBox.Text).IsValid) { BirthdayBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidateEmail(EmailBox.Text).IsValid) { EmailBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidatePassword(PasswordBox.Password).IsValid) { PasswordBox_LostFocus(null, null); hasErrors = true; }
            if (PasswordBox.Password != ConfirmPasswordBox.Password) { ConfirmPasswordBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidatePhone(PhoneBox.Text).IsValid) { PhoneBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.CheckBaseText(SalaryBox.Text).IsValid || !decimal.TryParse(SalaryBox.Text, out _)) { SalaryBox_LostFocus(null, null); hasErrors = true; }
            if (!Validator.ValidateDate(HireDateBox.Text).IsValid) { HireDateBox_LostFocus(null, null); hasErrors = true; }

           
            var (_, _, bDate) = Validator.ValidateDate(BirthdayBox.Text);
            var (_, _, hDate) = Validator.ValidateDate(HireDateBox.Text);
            if (bDate.HasValue && hDate.HasValue && bDate > hDate) 
            { ShowError(ErrorHireDate, HireDateBox, "Дата приема не может быть раньше рождения"); hasErrors = true; }

            
            var ctx = ManagerContext.GetContext();
            if (ctx.Managers.Any(u => u.Email == EmailBox.Text.Trim()))
            { ShowError(ErrorEmail, EmailBox, "Этот Email уже зарегистрирован"); hasErrors = true; }
            if (ctx.Managers.Any(u => u.PhoneNumber == PhoneBox.Text.Trim()))
            { ShowError(ErrorPhone, PhoneBox, "Этот номер телефона уже используется"); hasErrors = true; }

            if (hasErrors)
            {
                MessageBox.Show("Исправьте ошибки в форме", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var manager = new Manager
                {
                    FirstName = FirstNameBox.Text.Trim(),
                    LastName = LastNameBox.Text.Trim(),
                    Birthday = bDate!.Value,
                    Email = EmailBox.Text.Trim(),
                    PhoneNumber = PhoneBox.Text.Trim(),
                    Department = DepartmentBox.Text.Trim(),
                    Position = PositionBox.Text.Trim(),
                    Salary = decimal.Parse(SalaryBox.Text),
                    HireDate = hDate!.Value,
                    Password = PasswordHasher.HashingPassword(PasswordBox.Password),
                    Role = IsAdminBox.IsChecked == true ? "Admin" : "User"
                };

                ctx.Managers.Add(manager);
                ctx.SaveChanges();

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти в систему.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                new LoginWindow().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка системы: {ex.Message}", "Сбой", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SignInLink_Click(object sender, MouseButtonEventArgs e) { new LoginWindow().Show(); this.Close(); }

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