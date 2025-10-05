using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class GroupProfile : Profile
    {
        public GroupProfile() 
        {
            CreateMap<Group, GroupDTO>().ReverseMap();
        }
    }
}