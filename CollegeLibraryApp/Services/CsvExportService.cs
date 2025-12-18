using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.Services
{
    public static class CsvExportService
    {
        // separator ; (удобно для RU Excel)
        public static void SaveCsv(string defaultFileName, IEnumerable<string> headers, IEnumerable<IEnumerable<object>> rows)
        {
            var dlg = new SaveFileDialog
            {
                FileName = defaultFileName,
                Filter = "CSV (*.csv)|*.csv",
                AddExtension = true
            };

            if (dlg.ShowDialog() != true) return;

            // UTF-8 with BOM, чтобы Excel не ломал кириллицу
            using (var sw = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true)))
            {
                sw.WriteLine(string.Join(";", headers.Select(Escape)));

                foreach (var r in rows)
                    sw.WriteLine(string.Join(";", r.Select(Escape)));
            }
        }

        private static string Escape(object v)
        {
            if (v == null) return "";
            var s = Convert.ToString(v);
            if (s == null) return "";

            // заменим переносы строк
            s = s.Replace("\r", " ").Replace("\n", " ");

            // если есть ; или " — экранируем кавычками
            if (s.Contains(";") || s.Contains("\""))
            {
                s = s.Replace("\"", "\"\"");
                return "\"" + s + "\"";
            }

            return s;
        }
    }
}