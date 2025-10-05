using AutoMapper;
using ProjBLL.DTO;
using ProjDAL.Entities;

namespace ProjBLL.Profiles
{
    public class ClassroomProfile : Profile
    {
        public ClassroomProfile() 
        {
            CreateMap<Classroom, ClassroomDTO>().ReverseMap();
        }
    }
}