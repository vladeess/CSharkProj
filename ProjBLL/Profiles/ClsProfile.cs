using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class ClsProfile : Profile
    {
        public ClsProfile() 
        {
            CreateMap<Cls, ClsDTO>().ReverseMap();
        }
    }
}