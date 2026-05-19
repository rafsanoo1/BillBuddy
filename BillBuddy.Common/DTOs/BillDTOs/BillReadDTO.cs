using System;
using System.Collections.Generic;
using System.Text;
namespace BillBuddy.Common.DTOs.BillDTOs
{
    public class BillReadDTO
    {
        public int BillId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string? Note { get; set; }
        public int UserId { get; set; }
    }
}
