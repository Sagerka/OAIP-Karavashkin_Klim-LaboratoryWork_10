#nullable disable
using System;
using System.Globalization;
using System.Text.RegularExpressions;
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

    
        private bool CheckBaseText(TextBox box, TextBlock err)
        {
            if (string.IsNullOrWhiteSpace(box.Text)) { ShowError(err, box, "Поле обязательно"); return false; }
            if (box.Text != box.Text.Trim()) { ShowError(err, box, "Без пробелов в начале и конце"); return false; }
            if (box.Text.Contains("  ")) { ShowError(err, box, "Не используйте несколько пробелов подряд"); return false; }
            return true;
        }

        private void ClearBaseError(TextBox box, TextBlock err)
        {
            if (!string.IsNullOrWhiteSpace(box.Text) && box.Text == box.Text.Trim() && !box.Text.Contains("  "))
                HideError(err, box);
        }

    
        private bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email.Trim(), @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        private bool IsValidPhone(string phone) =>
            !string.IsNullOrWhiteSpace(phone) && Regex.IsMatch(phone.Trim(), @"^(\+7|8)\d{10}$");

        private bool IsValidPassword(string pwd) =>
            !string.IsNullOrEmpty(pwd) && pwd.Length >= 6 && Regex.IsMatch(pwd, @"^[A-Za-z0-9\p{P}\p{S}]+$", RegexOptions.ECMAScript);
        private bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            string t = name.Trim();
            if (t.Contains("  ")) return false;
            return Regex.IsMatch(t, @"^[А-Яа-яЁё]+$");
        }

        private bool TryParseDate(string input, out DateTime result, out string errorMessage)
        {
            result = DateTime.MinValue; errorMessage = "";
            if (string.IsNullOrWhiteSpace(input)) { errorMessage = "Поле обязательно"; return false; }
            if (!Regex.IsMatch(input.Trim(), @"^\d{2}\.\d{2}\.\d{2,4}$")) { errorMessage = "Формат: дд.мм.гг"; return false; }
            if (!DateTime.TryParseExact(input.Trim(), new[] { "dd.MM.yy", "dd.MM.yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            { errorMessage = "Некорректная дата"; return false; }
            return true;
        }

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
        { if (!CheckBaseText(FirstNameBox, ErrorFirstName)) return; if (!IsValidName(FirstNameBox.Text)) ShowError(ErrorFirstName, FirstNameBox, "Только буквы и дефисы"); else HideError(ErrorFirstName, FirstNameBox);
            if (!IsValidName(FirstNameBox.Text))
                ShowError(ErrorFirstName, FirstNameBox, "Введите русские буквы");
        }
        private void FirstNameBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(FirstNameBox, ErrorFirstName);

        private void LastNameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!CheckBaseText(LastNameBox, ErrorLastName)) return; 
            if (!IsValidName(LastNameBox.Text)) ShowError(ErrorLastName, LastNameBox, "Только буквы и дефисы"); 
            else HideError(ErrorLastName, LastNameBox);
            if (!IsValidName(LastNameBox.Text))
                ShowError(ErrorLastName, LastNameBox, "Введите русские буквы");
        }
        private void LastNameBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(LastNameBox, ErrorLastName);

        private void BirthdayBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!CheckBaseText(BirthdayBox, ErrorBirthday)) return;
            if (!TryParseDate(BirthdayBox.Text, out var bDate, out var bErr)) { ShowError(ErrorBirthday, BirthdayBox, bErr); return; }
            if (TryParseDate(HireDateBox.Text, out var hDate, out _) && bDate > hDate) { ShowError(ErrorBirthday, BirthdayBox, "Не может быть позже даты приема"); return; }
            if (bDate > DateTime.Today) ShowError(ErrorBirthday, BirthdayBox, "Не может быть в будущем");
            else if (bDate.Year < 1950) ShowError(ErrorBirthday, BirthdayBox, "Некорректный год");
            else HideError(ErrorBirthday, BirthdayBox);
        }
        private void BirthdayBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(BirthdayBox, ErrorBirthday);

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        { if (!CheckBaseText(EmailBox, ErrorEmail)) return; if (!IsValidEmail(EmailBox.Text)) ShowError(ErrorEmail, EmailBox, "Некорректный email"); else HideError(ErrorEmail, EmailBox); }
        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(EmailBox, ErrorEmail);

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e) { ValidatePassword(); ValidateConfirmPassword(); }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) { ValidatePassword(); ValidateConfirmPassword(); }
        private void ValidatePassword()
        {
            string pwd = PasswordBox.Password;
            if (string.IsNullOrWhiteSpace(pwd)) { ShowError(ErrorPassword, PasswordBox, "Поле обязательно"); return; }
            if (pwd != pwd.Trim() || pwd.Contains(" ")) { ShowError(ErrorPassword, PasswordBox, "Без пробелов"); return; }
            if (pwd.Length < 6) { ShowError(ErrorPassword, PasswordBox, "Минимум 6 символов"); return; }
            if (!IsValidPassword(pwd)) ShowError(ErrorPassword, PasswordBox, "Только латиница, цифры и знаки");
            else HideError(ErrorPassword, PasswordBox);
        }

        private void ConfirmPasswordBox_LostFocus(object sender, RoutedEventArgs e) => ValidateConfirmPassword();
        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e) => ValidateConfirmPassword();
        private void ValidateConfirmPassword()
        {
            if (ConfirmPasswordBox.Password.Length == 0) return;
            if (ConfirmPasswordBox.Password != PasswordBox.Password) ShowError(ErrorConfirmPassword, ConfirmPasswordBox, "Пароли не совпадают");
            else HideError(ErrorConfirmPassword, ConfirmPasswordBox);
        }

        private void PhoneBox_LostFocus(object sender, RoutedEventArgs e)
        { if (!CheckBaseText(PhoneBox, ErrorPhone)) return; if (!IsValidPhone(PhoneBox.Text)) ShowError(ErrorPhone, PhoneBox, "Формат: +79991234567"); else HideError(ErrorPhone, PhoneBox); }
        private void PhoneBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(PhoneBox, ErrorPhone);

        private void SalaryBox_LostFocus(object sender, RoutedEventArgs e)
        { if (!CheckBaseText(SalaryBox, ErrorSalary)) return; if (!decimal.TryParse(SalaryBox.Text, out _)) ShowError(ErrorSalary, SalaryBox, "Введите число"); else HideError(ErrorSalary, SalaryBox); }
        private void SalaryBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(SalaryBox, ErrorSalary);

        private void HireDateBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!CheckBaseText(HireDateBox, ErrorHireDate)) return;
            if (!TryParseDate(HireDateBox.Text, out var hDate, out var hErr)) { ShowError(ErrorHireDate, HireDateBox, hErr); return; }
            if (TryParseDate(BirthdayBox.Text, out var bDate, out _) && bDate > hDate) { ShowError(ErrorHireDate, HireDateBox, "Не может быть раньше рождения"); return; }
            if (hDate > DateTime.Today) ShowError(ErrorHireDate, HireDateBox, "Не может быть в будущем");
            else HideError(ErrorHireDate, HireDateBox);
        }
        private void HireDateBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(HireDateBox, ErrorHireDate);

        private void DepartmentBox_LostFocus(object sender, RoutedEventArgs e) => CheckBaseText(DepartmentBox, ErrorDepartment);
        private void DepartmentBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(DepartmentBox, ErrorDepartment);
        private void PositionBox_LostFocus(object sender, RoutedEventArgs e) => CheckBaseText(PositionBox, ErrorPosition);
        private void PositionBox_TextChanged(object sender, TextChangedEventArgs e) => ClearBaseError(PositionBox, ErrorPosition);

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            bool hasErrors = false;

            if (!CheckBaseText(FirstNameBox, ErrorFirstName) || !IsValidName(FirstNameBox.Text)) { FirstNameBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(LastNameBox, ErrorLastName) || !IsValidName(LastNameBox.Text)) { LastNameBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(DepartmentBox, ErrorDepartment)) { DepartmentBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(PositionBox, ErrorPosition)) { PositionBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(BirthdayBox, ErrorBirthday) || !TryParseDate(BirthdayBox.Text, out _, out _)) { BirthdayBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(EmailBox, ErrorEmail) || !IsValidEmail(EmailBox.Text)) { EmailBox_LostFocus(null, null); hasErrors = true; }
            if (string.IsNullOrWhiteSpace(PasswordBox.Password) || PasswordBox.Password.Contains(" ") || PasswordBox.Password.Length < 6 || !IsValidPassword(PasswordBox.Password)) { PasswordBox_LostFocus(null, null); hasErrors = true; }
            if (PasswordBox.Password != ConfirmPasswordBox.Password) { ConfirmPasswordBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(PhoneBox, ErrorPhone) || !IsValidPhone(PhoneBox.Text)) { PhoneBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(SalaryBox, ErrorSalary) || !decimal.TryParse(SalaryBox.Text, out _)) { SalaryBox_LostFocus(null, null); hasErrors = true; }
            if (!CheckBaseText(HireDateBox, ErrorHireDate) || !TryParseDate(HireDateBox.Text, out _, out _)) { HireDateBox_LostFocus(null, null); hasErrors = true; }

            TryParseDate(BirthdayBox.Text, out DateTime bDate, out _);
            TryParseDate(HireDateBox.Text, out DateTime hDate, out _);
            if (bDate > hDate) { ShowError(ErrorHireDate, HireDateBox, "Дата приема не может быть раньше рождения"); hasErrors = true; }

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
                    Birthday = bDate,
                    Email = EmailBox.Text.Trim(),
                    PhoneNumber = PhoneBox.Text.Trim(),
                    Department = DepartmentBox.Text.Trim(),
                    Position = PositionBox.Text.Trim(),
                    Salary = decimal.Parse(SalaryBox.Text),
                    HireDate = hDate,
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
                var txt = grid.Children.Count > 0 ? grid.Children[0] as TextBox : null;
                if (txt == null)
                {
                    txt = new TextBox
                    {
                        Background = new SolidColorBrush(Color.FromRgb(58, 58, 74)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(1, 1, 1, 1), // Явно 4 стороны
                        BorderBrush = new SolidColorBrush(Color.FromRgb(74, 74, 90)),
                        Padding = new Thickness(12, 10, 12, 10),    // Явно 4 стороны (слева, сверху, справа, снизу)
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