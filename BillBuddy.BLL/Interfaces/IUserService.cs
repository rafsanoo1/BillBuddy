using System;
using System.Collections.Generic;
using System.Text;

namespace BillBuddy.BLL.Interfaces
{
    public interface IUserService
    {
        bool DeleteOwnAccount(int userId);
    }
}
