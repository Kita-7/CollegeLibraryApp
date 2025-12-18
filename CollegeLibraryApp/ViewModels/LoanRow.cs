using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.ViewModels
{
    public class LoanRow
    {
        public int LoanId { get; set; }
        public string InventoryNo { get; set; }

        public string StudentName { get; set; }
        public string StudentGroup { get; set; }
        public string StudentCardNo { get; set; }

        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }

        public DateTime IssuedAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }

        public bool IsOverdue { get; set; }
    }
}
