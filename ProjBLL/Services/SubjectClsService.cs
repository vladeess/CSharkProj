using ProjBLL.DTO;
using AutoMapper;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;

namespace ProjBLL.Services
{
    public class SubjectClsService(IMapper mapper) : ISubjectClsService
    {
        private readonly SubjectClsRepository subjectClsRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(SubjectClsDTO item)
        {
            //
        }

        public void DeleteByKey(string key)
        {
            //
        }

        public SubjectClsDTO? FindByKey(string key)
        {
            return null;
        }

        public List<SubjectClsDTO> GetAll()
            => [];
            
        public void Update(SubjectClsDTO item)
        {
            //
        }
    }
}