using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.ViewModels
{
    public class ReservationRow
    {
        public int ReservationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }

        public string StudentName { get; set; }
        public string StudentGroup { get; set; }
        public string StudentCardNo { get; set; }

        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }

        public string Comment { get; set; }
    }
}
