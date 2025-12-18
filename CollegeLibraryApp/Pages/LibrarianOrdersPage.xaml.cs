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
    /// Логика взаимодействия для LibrarianOrdersPage.xaml
    /// </summary>
    public partial class LibrarianOrdersPage : Page
    {
        private bool _showOnlyActive = true;
        private bool _ready;
        private List<ReservationRow> _all = new List<ReservationRow>();

        public LibrarianOrdersPage()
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
                var q = db.Reservations.AsQueryable();

                if (_showOnlyActive)
                    q = q.Where(r => r.Status == "New" || r.Status == "Approved");

                // 1) Получаем из БД (англ статус)
                var list = (from r in q
                            join b in db.Books on r.BookId equals b.BookId
                            join s in db.Users on r.StudentUserId equals s.UserId
                            orderby r.CreatedAt descending
                            select new
                            {
                                r.ReservationId,
                                r.CreatedAt,
                                r.Status,
                                r.Comment,
                                StudentName = s.FullName,
                                s.StudentGroup,
                                s.StudentCardNo,
                                BookId = b.BookId,
                                BookTitle = b.Title,
                                BookAuthor = b.Author
                            }).ToList();

                // 2) Переводим в память
                _all = list.Select(x => new ReservationRow
                {
                    ReservationId = x.ReservationId,
                    CreatedAt = x.CreatedAt,
                    Status = ReservationStatusText.ToRu(x.Status),
                    Comment = x.Comment,

                    StudentName = x.StudentName,
                    StudentGroup = x.StudentGroup,
                    StudentCardNo = x.StudentCardNo,

                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    BookAuthor = x.BookAuthor
                }).ToList();
            }
        }

        private void Apply()
        {
            if (!_ready) return;

            IEnumerable<ReservationRow> q = _all;

            var s = (TbSearch.Text ?? "").Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(s))
            {
                q = q.Where(x =>
                    (x.BookTitle ?? "").ToLowerInvariant().Contains(s) ||
                    (x.BookAuthor ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentName ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentGroup ?? "").ToLowerInvariant().Contains(s) ||
                    (x.StudentCardNo ?? "").ToLowerInvariant().Contains(s) ||
                    (x.Status ?? "").ToLowerInvariant().Contains(s));
            }

            LvOrders.ItemsSource = q.ToList();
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

        private void ShowActive_Click(object sender, RoutedEventArgs e)
        {
            _showOnlyActive = true;
            Reload();
            Apply();
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _showOnlyActive = false;
            Reload();
            Apply();
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as ReservationRow;
            if (row == null) return;

            try
            {
                using (var db = Db.Create())
                {
                    var r = db.Reservations.First(x => x.ReservationId == row.ReservationId);

                    if (r.Status != "New")
                    {
                        MessageBox.Show("Подтвердить можно только заказ со статусом 'Новая'.", "Нельзя",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    r.Status = "Approved";
                    r.LibrarianUserId = AppSession.CurrentUser.UserId;
                    r.DecisionAt = DateTime.Now;
                    r.Comment = "Подтверждено библиотекарем";

                    db.SaveChanges();
                }

                Reload();
                Apply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подтверждения:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as ReservationRow;
            if (row == null) return;

            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                "Причина отклонения (необязательно):", "Отклонить заказ", "");

            try
            {
                using (var db = Db.Create())
                {
                    var r = db.Reservations.First(x => x.ReservationId == row.ReservationId);

                    if (r.Status != "New" && r.Status != "Approved")
                    {
                        MessageBox.Show("Отклонить можно только заказ со статусом 'Новая' или 'Подтверждена'.", "Нельзя",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    r.Status = "Rejected";
                    r.LibrarianUserId = AppSession.CurrentUser.UserId;
                    r.DecisionAt = DateTime.Now;
                    r.Comment = string.IsNullOrWhiteSpace(reason) ? "Отклонено" : ("Отклонено: " + reason);

                    db.SaveChanges();
                }

                Reload();
                Apply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отклонения:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as ReservationRow;
            if (row == null) return;

            try
            {
                using (var db = Db.Create())
                {
                    var r = db.Reservations.First(x => x.ReservationId == row.ReservationId);

                    if (r.Status != "Approved")
                    {
                        MessageBox.Show("Выдача возможна только для заказа со статусом 'Подтверждена'.", "Нельзя",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    var hasOverdue = db.Loans.Any(l =>
                        l.StudentUserId == r.StudentUserId &&
                        l.ReturnedAt == null &&
                        l.DueAt < DateTime.Now);

                    if (hasOverdue)
                    {
                        MessageBox.Show("У студента есть просрочка. Выдача запрещена.", "Запрет",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var copy = db.BookCopies
                        .Where(c => c.BookId == r.BookId && c.IsAvailable)
                        .OrderBy(c => c.CopyId)
                        .FirstOrDefault();

                    if (copy == null)
                    {
                        MessageBox.Show("Нет свободных экземпляров для выдачи.", "Нет в наличии",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    var issuedAt = DateTime.Now;
                    var dueAt = LoanRules.ComputeDueAt(issuedAt);

                    db.Loans.Add(new Models.Loans
                    {
                        CopyId = copy.CopyId,
                        StudentUserId = r.StudentUserId,
                        LibrarianUserId = AppSession.CurrentUser.UserId,
                        IssuedAt = issuedAt,
                        DueAt = dueAt,
                        ReservationId = r.ReservationId
                    });

                    copy.IsAvailable = false;

                    r.Status = "Issued";
                    r.DecisionAt = DateTime.Now;
                    r.Comment = "Выдано. Срок до: " + dueAt.ToString("dd.MM.yyyy");

                    db.SaveChanges();
                }

                MessageBox.Show("Книга выдана.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Reload();
                Apply();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выдачи:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}