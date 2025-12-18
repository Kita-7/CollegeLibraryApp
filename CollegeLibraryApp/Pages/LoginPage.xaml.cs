using CollegeLibraryApp.Data;
using CollegeLibraryApp.Services;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CollegeLibraryApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var login = (TbLogin.Text ?? "").Trim();
            var pass = PbPassword.Password ?? "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (var db = Db.Create())
            {
                var u = (from user in db.Users
                         join role in db.Roles on user.RoleId equals role.RoleId
                         where user.Login == login
                               && user.Password == pass
                               && user.IsActive
                         select new
                         {
                             user.UserId,
                             user.FullName,
                             role.RoleName
                         }).FirstOrDefault();

                if (u == null)
                {
                    MessageBox.Show("Неверный логин/пароль или пользователь отключён.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                AppSession.SignIn(u.UserId, u.FullName, u.RoleName);
            }

            ((MainWindow)Application.Current.MainWindow).Navigate(new BooksPage(), "Каталог книг");
        }
    }
}