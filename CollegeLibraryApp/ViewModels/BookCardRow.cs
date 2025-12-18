using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.ViewModels
{
    public class BookCardRow
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int? PublishYear { get; set; }
        public string CategoryName { get; set; }
        public string CoverPath { get; set; }   // например "1.jpg"
        public int AvailableCount { get; set; } // сколько свободных экземпляров
    }
}
