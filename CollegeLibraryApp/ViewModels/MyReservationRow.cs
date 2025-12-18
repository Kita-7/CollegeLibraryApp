using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.ViewModels
{
    public class MyReservationRow
    {
        public int ReservationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }

        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
    }
}