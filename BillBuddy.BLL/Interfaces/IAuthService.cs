using System;
using System.Collections.Generic;
using System.Text;
using BillBuddy.Common.DTOs.UserDTOs;

namespace BillBuddy.BLL.Interfaces
{
    public interface IAuthService
    {
        bool Register(RegisterDTO dto);
        UserDTO? Login(LoginDTO dto);
        bool EmailExists(string email);
        bool ChangePassword(int userId, ChangePasswordDTO dto);
    }
}