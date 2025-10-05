using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class SubjectProfile : Profile
    {
        public SubjectProfile() 
        {
            CreateMap<Subject, SubjectDTO>().ReverseMap();
        }
    }
}