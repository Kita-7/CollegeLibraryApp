using CollegeLibraryApp.Data;
using CollegeLibraryApp.Services;
using CollegeLibraryApp.ViewModels;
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
    /// Логика взаимодействия для MyLoansPage.xaml
    /// </summary>
    public partial class MyLoansPage : Page
    {
        public MyLoansPage()
        {
            InitializeComponent();

            if (!AppSession.IsStudent)
            {
                MessageBox.Show("Доступно только студенту.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ((MainWindow)Application.Current.MainWindow).Navigate(new BooksPage(), "Каталог книг");
                return;
            }

            Reload();
        }

        private void Reload()
        {
            using (var db = Db.Create())
            {
                var uid = AppSession.CurrentUser.UserId;

                LvLoans.ItemsSource = (from l in db.Loans
                                       where l.StudentUserId == uid
                                       join c in db.BookCopies on l.CopyId equals c.CopyId
                                       join b in db.Books on c.BookId equals b.BookId
                                       orderby l.IssuedAt descending
                                       select new LoanRow
                                       {
                                           LoanId = l.LoanId,
                                           InventoryNo = c.InventoryNo,
                                           BookTitle = b.Title,
                                           BookAuthor = b.Author,
                                           IssuedAt = l.IssuedAt,
                                           DueAt = l.DueAt,
                                           ReturnedAt = l.ReturnedAt,
                                           IsOverdue = (l.ReturnedAt == null && l.DueAt < DateTime.Now)
                                       }).ToList();
            }
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => Reload();
    }
}