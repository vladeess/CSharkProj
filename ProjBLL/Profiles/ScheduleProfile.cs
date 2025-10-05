using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class ScheduleProfile : Profile
    {
        public ScheduleProfile() 
        {
            CreateMap<Schedule, ScheduleDTO>().ReverseMap();
        }
    }
}