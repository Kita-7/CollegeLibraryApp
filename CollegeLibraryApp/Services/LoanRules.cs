using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.Services
{
    public static class LoanRules
    {
        public const int DefaultLoanDays = 14;

        public static DateTime ComputeDueAt(DateTime issuedAt)
            => issuedAt.AddDays(DefaultLoanDays);

        public static bool IsOverdue(DateTime dueAt, DateTime? returnedAt)
            => returnedAt == null && dueAt < DateTime.Now;
    }
}
