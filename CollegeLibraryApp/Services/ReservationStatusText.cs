using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.Services
{
    public static class ReservationStatusText
    {
        public static string ToRu(string status)
        {
            switch (status)
            {
                case "New": return "Новая";
                case "Approved": return "Подтверждена";
                case "Rejected": return "Отклонена";
                case "Issued": return "Выдана";
                case "Cancelled": return "Отменена";
                default: return status ?? "";
            }
        }
    }
}
