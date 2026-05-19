using System;
using System.Collections.Generic;
using System.Text;
using BillBuddy.BLL.Interfaces;
using BillBuddy.DAL.EF.Tables;
using BillBuddy.DAL.Repositories;

namespace BillBuddy.BLL.Services
{
    public class UserService : IUserService
    {
        IBillBuddyRepo<User> userRepo;
        IBillBuddyRepo<Bill> billRepo;

        public UserService(IBillBuddyRepo<User> userRepo, IBillBuddyRepo<Bill> billRepo)
        {
            this.userRepo = userRepo;
            this.billRepo = billRepo;
        }

        public bool DeleteOwnAccount(int userId)
        {
            var user = userRepo.GetById(userId);

            if (user == null)
            {
                return false;
            }

            var bills = billRepo.Find(b => b.UserId == userId);

            foreach (var bill in bills)
            {
                billRepo.Delete(bill);
            }

            billRepo.Save();

            userRepo.Delete(user);
            userRepo.Save();

            return true;
        }
    }
}