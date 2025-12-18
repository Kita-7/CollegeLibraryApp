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
    /// Логика взаимодействия для ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();

            if (!AppSession.IsLibrarian)
            {
                MessageBox.Show("Отчёты доступны только библиотекарю.", "Доступ запрещён",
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
                // 1) берём англ. статусы, потом переводим после ToList()
                var rawStatus = db.Reservations
                    .GroupBy(r => r.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                var byStatus = rawStatus
                    .Select(x => new { Status = ReservationStatusText.ToRu(x.Status), x.Count })
                    .ToList();

                var topBooks = (from r in db.Reservations
                                join b in db.Books on r.BookId equals b.BookId
                                group r by new { b.Title, b.Author } into g
                                select new
                                {
                                    Title = g.Key.Title,
                                    Author = g.Key.Author,
                                    Orders = g.Count()
                                })
                               .OrderByDescending(x => x.Orders)
                               .ToList();

                var overdue = (from l in db.Loans
                               where l.ReturnedAt == null && l.DueAt < DateTime.Now
                               join c in db.BookCopies on l.CopyId equals c.CopyId
                               join b in db.Books on c.BookId equals b.BookId
                               join u in db.Users on l.StudentUserId equals u.UserId
                               orderby l.DueAt
                               select new
                               {
                                   Student = u.FullName,
                                   Group = u.StudentGroup,
                                   Card = u.StudentCardNo,
                                   Book = b.Title,
                                   DueAt = l.DueAt,
                                   DaysOverdue = System.Data.Entity.DbFunctions.DiffDays(l.DueAt, DateTime.Now)
                               }).ToList();

                DgStatus.ItemsSource = byStatus;
                DgTopBooks.ItemsSource = topBooks;
                DgOverdue.ItemsSource = overdue;
            }
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => Reload();

        private void ExportStatus_Click(object sender, RoutedEventArgs e)
        {
            var items = DgStatus.ItemsSource as System.Collections.IEnumerable;
            if (items == null) return;

            CsvExportService.SaveCsv(
                "orders_by_status.csv",
                new[] { "Статус", "Количество" },
                items.Cast<object>().Select(x =>
                {
                    dynamic d = x;
                    return new object[] { d.Status, d.Count };
                })
            );
        }

        private void ExportTop_Click(object sender, RoutedEventArgs e)
        {
            var items = DgTopBooks.ItemsSource as System.Collections.IEnumerable;
            if (items == null) return;

            CsvExportService.SaveCsv(
                "top_books.csv",
                new[] { "Название", "Автор", "Количество заказов" },
                items.Cast<object>().Select(x =>
                {
                    dynamic d = x;
                    return new object[] { d.Title, d.Author, d.Orders };
                })
            );
        }

        private void ExportOverdue_Click(object sender, RoutedEventArgs e)
        {
            var items = DgOverdue.ItemsSource as System.Collections.IEnumerable;
            if (items == null) return;

            CsvExportService.SaveCsv(
                "overdue_loans.csv",
                new[] { "Студент", "Группа", "Билет", "Книга", "Срок", "Дней просрочки" },
                items.Cast<object>().Select(x =>
                {
                    dynamic d = x;
                    return new object[] { d.Student, d.Group, d.Card, d.Book, d.DueAt, d.DaysOverdue };
                })
            );
        }
    }
}
