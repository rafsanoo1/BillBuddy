using System;
using System.Collections.Generic;

namespace BillBuddy.DAL.EF.Tables;

public partial class Bill
{
    public int BillId { get; set; }

    public string Title { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly DueDate { get; set; }

    public string Category { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? Note { get; set; }

    public int UserId { get; set; }

    public DateOnly CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
