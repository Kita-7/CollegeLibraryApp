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
    /// Логика взаимодействия для MyOrdersPage.xaml
    /// </summary>
    public partial class MyOrdersPage : Page
    {
        public MyOrdersPage()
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

                // 1) Берём из БД как есть (английские статусы)
                var list = (from r in db.Reservations
                            join b in db.Books on r.BookId equals b.BookId
                            where r.StudentUserId == uid
                            orderby r.CreatedAt descending
                            select new
                            {
                                r.ReservationId,
                                r.CreatedAt,
                                r.Status,
                                b.Title,
                                b.Author
                            }).ToList();

                // 2) Переводим в память
                LvMy.ItemsSource = list.Select(x => new MyReservationRow
                {
                    ReservationId = x.ReservationId,
                    CreatedAt = x.CreatedAt,
                    Status = ReservationStatusText.ToRu(x.Status),
                    BookTitle = x.Title,
                    BookAuthor = x.Author
                }).ToList();
            }
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => Reload();

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var row = (sender as FrameworkElement)?.DataContext as MyReservationRow;
            if (row == null) return;

            try
            {
                using (var db = Db.Create())
                {
                    var r = db.Reservations.First(x => x.ReservationId == row.ReservationId);

                    // проверки остаются по англ. (как в БД)
                    if (r.Status != "New" && r.Status != "Approved")
                    {
                        MessageBox.Show("Отменить можно только заказ со статусом 'Новая' или 'Подтверждена'.", "Нельзя",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (r.StudentUserId != AppSession.CurrentUser.UserId)
                        return;

                    r.Status = "Cancelled";
                    r.DecisionAt = DateTime.Now;
                    r.Comment = "Отменено студентом";

                    db.SaveChanges();
                }

                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отмены:\n" + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}