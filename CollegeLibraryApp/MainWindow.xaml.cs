using CollegeLibraryApp.Pages;
using CollegeLibraryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace CollegeLibraryApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string _pageTitle;
        public string PageTitle { get => _pageTitle; set { _pageTitle = value; OnPropertyChanged(); } }

        public string UserDisplay => AppSession.IsSignedIn
            ? $"{AppSession.RoleName}: {AppSession.DisplayName}"
            : "Не выполнен вход";

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Navigate(new LoginPage(), "Вход");
        }

        public void Navigate(object page, string title)
        {
            PageTitle = title;
            MainFrame.Navigate(page);
            OnPropertyChanged(nameof(UserDisplay));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack) MainFrame.GoBack();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            AppSession.SignOut();
            Navigate(new LoginPage(), "Вход");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
