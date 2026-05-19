using System;
using System.Collections.Generic;
using System.Text;

namespace BillBuddy.Common.DTOs.BillDTOs
{
    public class DashboardDTO
    {
        public int TotalBills { get; set; }
        public int PendingBills { get; set; }
        public int PaidBills { get; set; }
        public decimal TotalDueAmount { get; set; }
        public string? NearestDueBillTitle { get; set; }
        public DateOnly? NearestDueDate { get; set; }
    }
}
