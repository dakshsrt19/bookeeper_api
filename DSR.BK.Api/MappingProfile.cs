using AutoMapper;
using DSR.BK.App.DTOs;
using DSR.BK.Domain.Entities;
using System.Data;

namespace DSR.BK.Api
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
        }
    }
}
