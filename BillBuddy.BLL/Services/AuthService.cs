using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using BillBuddy.BLL.Interfaces;
using BillBuddy.Common.DTOs.UserDTOs;
using BillBuddy.DAL.EF.Tables;
using BillBuddy.DAL.Repositories;

namespace BillBuddy.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IBillBuddyRepo<User> _userRepo;

        public AuthService(IBillBuddyRepo<User> userRepo)
        {
            _userRepo = userRepo;
        }

        public bool EmailExists(string email)
        {
            return _userRepo.Find(u => u.Email == email).Any();
        }

        public bool Register(RegisterDTO dto)
        {
            if (EmailExists(dto.Email))
            {
                return false;
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = GetMd5(dto.Password),
                Role = "User",
                CreatedAt = DateTime.Now
            };

            _userRepo.Add(user);
            _userRepo.Save();

            return true;
        }

        public UserDTO? Login(LoginDTO dto)
        {
            var user = _userRepo
                .Find(u => u.Email == dto.Email && u.Password == GetMd5(dto.Password))
                .FirstOrDefault();

            if (user == null)
            {
                return null;
            }

            return new UserDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }


        public bool ChangePassword(int userId, ChangePasswordDTO dto)
        {
            var user = _userRepo.GetById(userId);

            if (user == null)
            {
                return false;
            }

            if (user.Password != GetMd5(dto.OldPassword))
            {
                return false;
            }

            user.Password = GetMd5(dto.NewPassword);

            _userRepo.Update(user);
            _userRepo.Save();

            return true;
        }

        static string GetMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();

                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}