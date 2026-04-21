using System.Windows;
using laba10.Libr;

namespace laba10
{
    public partial class HomeWindow : Window
    {
        private readonly Manager _user;

        public HomeWindow(Manager user)
        {
            InitializeComponent();
            _user = user;
            FillUserData();
        }

        private void FillUserData()
        {
            FullNameText.Text = $"{_user.LastName} {_user.FirstName}";
            EmailText.Text = _user.Email;
            PhoneText.Text = _user.PhoneNumber;
            DepartmentText.Text = _user.Department;
            PositionText.Text = _user.Position;
            SalaryText.Text = $"{_user.Salary:C}";
            RoleText.Text = _user.Role;
            HireDateText.Text = _user.HireDate.ToString("dd.MM.yyyy");
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}