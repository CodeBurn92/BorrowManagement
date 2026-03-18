using AutoMapper;
using BorrowManagement.Migrations;
using BorrowManagement.Models;

namespace BorrowManagement.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<LoginUpModel, LoginUpDto>();
            CreateMap<LoginUpDto, LoginUpModel>();
        }
    }
}
