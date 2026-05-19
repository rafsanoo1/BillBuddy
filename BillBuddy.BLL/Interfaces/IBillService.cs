using System;
using System.Collections.Generic;
using System.Text;

using BillBuddy.Common.DTOs.BillDTOs;

namespace BillBuddy.BLL.Interfaces
{
    public interface IBillService
    {
        bool AddBill(BillCreateDTO dto, int userId);

        List<BillReadDTO> GetUserBills(int userId);
        List<BillReadDTO> FilterBills(int userId, string? category, string? status, DateOnly? fromDate, DateOnly? toDate);
        BillUpdateDTO? GetBillById(int billId, int userId);

        bool UpdateBill(BillUpdateDTO dto, int userId);

        bool DeleteBill(int billId, int userId);

        bool MarkAsPaid(int billId, int userId);

        DashboardDTO GetDashboardData(int userId);
    }
}
