using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using BillBuddy.Common.DTOs.BillDTOs;
using BillBuddy.Common.DTOs.UserDTOs;
using BillBuddy.DAL.EF.Tables;

namespace BillBuddy.BLL.Services
{
    public class MapperConfig
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<User, UserDTO>().ReverseMap();

                cfg.CreateMap<Bill, BillReadDTO>().ReverseMap();

                cfg.CreateMap<Bill, BillUpdateDTO>().ReverseMap();

                cfg.CreateMap<BillCreateDTO, Bill>();
            });

            return new Mapper(config);
        }
    }
}