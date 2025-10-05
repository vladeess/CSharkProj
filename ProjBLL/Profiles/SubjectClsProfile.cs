using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class SubjectClsProfile : Profile
    {
        public SubjectClsProfile() 
        {
            CreateMap<SubjectCls, SubjectClsDTO>().ReverseMap();
        }
    }
}