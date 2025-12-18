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
    /// Логика взаимодействия для LibrarianLoansPage.xaml
    /// </summary>
    public partial class LibrarianLoansPage : Page
    {
        private bool _onlyActive = true;
        private bool _ready;
        private List<LoanRow> _all = new List<LoanRow>();

        public LibrarianLoansPage()
        {
            InitializeComponent();

            if (!AppSession.IsLibrarian)
            {
                MessageBox.Show("Доступно только библиотекарю.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ((MainWindow)Application.Current.MainWindow).Navigate(new BooksPage(), "Каталог книг");
                return;
            }

            _ready = false;
            Reload();
            _ready = true;
            Apply();
        }

        private void Reload()
        {
            using (var db = Db.Create())
            {
                var q = db.Loans.AsQueryable();

                if (_onlyActive)
                    q = q.Where(l => l.ReturnedAt == null);

                _all = (from l in q
                        join c in db.BookCopies on l.CopyId equals c.CopyId
                        join b in db.Books on c.BookId equals b.BookId
                        join s in db.Users on l.StudentUserId equals s.UserId
                        orderby l.IssuedAt descending
                        select new LoanRow
                        {
                            LoanId = l.LoanId,
                            InventoryNo = c.InventoryNo,
                            BookTitle = b.Title,
                            BookAuthor = b.Author,

                            StudentName = s.FullName,
                            StudentGroup = s.StudentGroup,
                            StudentCardNo = s.StudentCardNo,

                            IssuedAt = l.IssuedAt,
                            DueAt = l.DueAt,
                            ReturnedAt = l.ReturnedAt,
                            IsOverdue = (l.ReturnedAt == null && l.DueAt < DateTime.Now)
                        }).ToList();
            }
        }

        private void Apply()
        {
            if (!_ready) return;

            IEnumerable<LoanRow> q = _all;
            var s = (TbSearch.Text ?? "").Trim().ToLowerInvariant();

            if (!string.IsNullOrWhiteSpace(s))
            {
                q = q.Where(x =>
                    (x.InventoryNo ?? "").ToLowerInvariant().Contains(s) ||
                    (x.BookTitle ?? "").ToLowerInvariant().Contains(s) ||
                    (x.BookAuthor ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentName ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentGroup ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentCardNo ?? "").ToLowerInvariant().Contains(s));
            }

            LvLoans.ItemsSource = q.ToList();
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!_ready) return;
            Apply();
        }

        private void Reload_Click(object sender, RoutedEventArgs e)
        {
            Reload();
            Apply();
        }

        private void Active_Click(object sender, RoutedEventArgs e)
        {
            _onlyActive = true;
            Reload();
            Apply();
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            _onlyActive = false;
            Reload();
            Apply();
        }

        private void Return_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as LoanRow;
            if (row == null) return;

            if (row.ReturnedAt != null)
            {
                MessageBox.Show("Эта книга уже возвращена.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show("Оформить возврат?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                using (var db = Db.Create())
                {
                    var loan = db.Loans.First(x => x.LoanId == row.LoanId);
                    if (loan.ReturnedAt != null) return;

                    loan.ReturnedAt = DateTime.Now;

                    // делаем экземпляр доступным
                    var copy = db.BookCopies.First(x => x.CopyId == loan.CopyId);
                    copy.IsAvailable = true;

                    db.SaveChanges();
                }

                Reload();
                Apply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка возврата:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
