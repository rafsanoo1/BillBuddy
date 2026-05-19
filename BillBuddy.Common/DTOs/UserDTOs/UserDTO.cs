using System;
using System.Collections.Generic;
using System.Text;
namespace BillBuddy.Common.DTOs.UserDTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
