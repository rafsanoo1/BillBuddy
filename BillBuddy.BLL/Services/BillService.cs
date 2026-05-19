using System;
using System.Collections.Generic;
using System.Text;
using BillBuddy.BLL.Interfaces;
using BillBuddy.Common.DTOs.BillDTOs;
using BillBuddy.DAL.EF.Tables;
using BillBuddy.DAL.Repositories;
using AutoMapper;


namespace BillBuddy.BLL.Services
{
    public class BillService : IBillService
    {
        IBillBuddyRepo<Bill> repo;
        Mapper mapper;

        public BillService(IBillBuddyRepo<Bill> repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<BillReadDTO> GetUserBills(int userId)
        {
            var data = repo.Find(b => b.UserId == userId)
                           .OrderBy(b => b.DueDate)
                           .ToList();

            var res = mapper.Map<List<BillReadDTO>>(data);
            return res;
        }

        public BillUpdateDTO? GetBillById(int billId, int userId)
        {
            var data = repo.Find(b => b.BillId == billId && b.UserId == userId)
                           .FirstOrDefault();

            if (data == null)
            {
                return null;
            }

            var res = mapper.Map<BillUpdateDTO>(data);
            return res;
        }

        public bool AddBill(BillCreateDTO dto, int userId)
        {
            var converted = mapper.Map<Bill>(dto);

            var allBills = repo.GetAll();

            int newBillId;

            if (allBills.Count == 0)
            {
                newBillId = 1;
            }
            else
            {
                newBillId = allBills.Max(b => b.BillId) + 1;
            }

            converted.BillId = newBillId;
            converted.UserId = userId;
            converted.Status = "Pending";
            converted.CreatedAt = DateOnly.FromDateTime(DateTime.Now);

            repo.Add(converted);
            repo.Save();

            return true;
        }

        public bool UpdateBill(BillUpdateDTO dto, int userId)
        {
            var data = repo.Find(b => b.BillId == dto.BillId && b.UserId == userId)
                           .FirstOrDefault();

            if (data == null)
            {
                return false;
            }

            mapper.Map(dto, data);

            repo.Update(data);
            repo.Save();

            return true;
        }

        public bool DeleteBill(int billId, int userId)
        {
            var data = repo.Find(b => b.BillId == billId && b.UserId == userId)
                           .FirstOrDefault();

            if (data == null)
            {
                return false;
            }

            repo.Delete(data);
            repo.Save();

            return true;
        }

        public bool MarkAsPaid(int billId, int userId)
        {
            var data = repo.Find(b => b.BillId == billId && b.UserId == userId)
                           .FirstOrDefault();

            if (data == null)
            {
                return false;
            }

            data.Status = "Paid";

            repo.Update(data);
            repo.Save();

            return true;
        }

        public DashboardDTO GetDashboardData(int userId)
        {
            var bills = repo.Find(b => b.UserId == userId);

            var pendingBills = bills.Where(b => b.Status == "Pending").ToList();

            var nearestBill = pendingBills
                .OrderBy(b => b.DueDate)
                .FirstOrDefault();

            return new DashboardDTO
            {
                TotalBills = bills.Count,
                PendingBills = pendingBills.Count,
                PaidBills = bills.Count(b => b.Status == "Paid"),
                TotalDueAmount = pendingBills.Sum(b => b.Amount),
                NearestDueBillTitle = nearestBill?.Title,
                NearestDueDate = nearestBill?.DueDate
            };
        
        }
        public List<BillReadDTO> FilterBills(int userId, string? category, string? status, DateOnly? fromDate, DateOnly? toDate)
        {
            var data = repo.Find(b => b.UserId == userId);

            if (!string.IsNullOrEmpty(category))
            {
                data = data.Where(b => b.Category == category).ToList();
            }

            if (!string.IsNullOrEmpty(status))
            {
                data = data.Where(b => b.Status == status).ToList();
            }

            if (fromDate != null)
            {
                data = data.Where(b => b.DueDate >= fromDate.Value).ToList();
            }

            if (toDate != null)
            {
                data = data.Where(b => b.DueDate <= toDate.Value).ToList();
            }

            data = data.OrderBy(b => b.DueDate).ToList();

            var res = mapper.Map<List<BillReadDTO>>(data);
            return res;
        }


    }

}