using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.IO;

namespace CollegeLibraryApp.Converters
{
    public class CoverPathToImageConverter : IValueConverter
    {
        private static BitmapImage Load(string fullPath)
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var cover = (value as string ?? "").Trim();

            // Заглушка
            var stub = new BitmapImage(new Uri("pack://application:,,,/Resources/no-cover.png"));

            if (string.IsNullOrWhiteSpace(cover))
                return stub;

            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "books", cover);
            if (File.Exists(path))
                return Load(path);

            return stub;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}