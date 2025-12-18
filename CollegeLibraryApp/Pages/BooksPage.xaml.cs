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
    /// Логика взаимодействия для BooksPage.xaml
    /// </summary>
    public partial class BooksPage : Page
    {
        private bool _ready;
        private List<BookCardRow> _all = new List<BookCardRow>();

        public BooksPage()
        {
            InitializeComponent();

            // видимость кнопок по ролям
            BtnMyOrders.Visibility = AppSession.IsStudent ? Visibility.Visible : Visibility.Collapsed;
            BtnMyLoans.Visibility = AppSession.IsStudent ? Visibility.Visible : Visibility.Collapsed;

            BtnLibOrders.Visibility = AppSession.IsLibrarian ? Visibility.Visible : Visibility.Collapsed;
            BtnLibLoans.Visibility = AppSession.IsLibrarian ? Visibility.Visible : Visibility.Collapsed;
            BtnReports.Visibility = AppSession.IsLibrarian ? Visibility.Visible : Visibility.Collapsed;

            _ready = false;
            LoadBooks();
            _ready = true;
            Apply();
        }

        private void LoadBooks()
        {
            using (var db = Db.Create())
            {
                var avail = db.BookCopies
                    .Where(c => c.IsAvailable)
                    .GroupBy(c => c.BookId)
                    .Select(g => new { BookId = g.Key, Cnt = g.Count() });

                _all = (from b in db.Books
                        where b.IsActive
                        join cat in db.BookCategories on b.CategoryId equals cat.CategoryId into cc
                        from cat in cc.DefaultIfEmpty()
                        join a in avail on b.BookId equals a.BookId into aa
                        from a in aa.DefaultIfEmpty()
                        orderby b.Title
                        select new BookCardRow
                        {
                            BookId = b.BookId,
                            Title = b.Title,
                            Author = b.Author,
                            PublishYear = b.PublishYear,
                            CategoryName = cat != null ? cat.CategoryName : "—",
                            CoverPath = b.CoverPath,
                            AvailableCount = a != null ? a.Cnt : 0
                        }).ToList();
            }
        }

        private void Apply()
        {
            if (!_ready) return;

            IEnumerable<BookCardRow> q = _all;

            var s = (TbSearch.Text ?? "").Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(s))
            {
                q = q.Where(b =>
                    (b.Title ?? "").ToLowerInvariant().Contains(s) ||
                    (b.Author ?? "").ToLowerInvariant().Contains(s) ||
                    (b.CategoryName ?? "").ToLowerInvariant().Contains(s));
            }

            LvBooks.ItemsSource = q.ToList();
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!_ready) return;
            Apply();
        }

        private void MyOrders_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsStudent) return;
            ((MainWindow)Application.Current.MainWindow).Navigate(new MyOrdersPage(), "Мои заказы");
        }

        private void MyLoans_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsStudent) return;
            ((MainWindow)Application.Current.MainWindow).Navigate(new MyLoansPage(), "Мои выдачи");
        }

        private void LibOrders_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsLibrarian) return;
            ((MainWindow)Application.Current.MainWindow).Navigate(new LibrarianOrdersPage(), "Заказы");
        }

        private void LibLoans_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsLibrarian) return;
            ((MainWindow)Application.Current.MainWindow).Navigate(new LibrarianLoansPage(), "Выдачи");
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsLibrarian) return;
            ((MainWindow)Application.Current.MainWindow).Navigate(new ReportsPage(), "Отчёты");
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as BookCardRow;
            if (row == null) return;

            if (!AppSession.IsStudent)
            {
                MessageBox.Show("Заказывать книги может только студент.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = Db.Create())
                {
                    var uid = AppSession.CurrentUser.UserId;

                    // запрет при просрочке
                    var hasOverdue = db.Loans.Any(l =>
                        l.StudentUserId == uid &&
                        l.ReturnedAt == null &&
                        l.DueAt < DateTime.Now);

                    if (hasOverdue)
                    {
                        MessageBox.Show("У вас есть просроченные книги. Заказ новых книг запрещён.", "Запрет",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // есть ли свободные экземпляры
                    var hasAvailable = db.BookCopies.Any(c => c.BookId == row.BookId && c.IsAvailable);
                    if (!hasAvailable)
                    {
                        MessageBox.Show("Нет свободных экземпляров этой книги.", "Нет в наличии",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    // нет ли уже активной брони
                    var hasActiveReservation = db.Reservations.Any(r =>
                        r.BookId == row.BookId &&
                        r.StudentUserId == uid &&
                        (r.Status == "New" || r.Status == "Approved"));

                    if (hasActiveReservation)
                    {
                        MessageBox.Show("У вас уже есть активный заказ на эту книгу.", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    db.Reservations.Add(new Models.Reservations
                    {
                        BookId = row.BookId,
                        StudentUserId = uid,
                        CreatedAt = DateTime.Now,
                        Status = "New"
                    });

                    db.SaveChanges();
                }

                MessageBox.Show("Заказ создан", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadBooks();
                Apply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при заказе:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}