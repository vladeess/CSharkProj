using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;
using AutoMapper;

namespace ProjBLL.Services
{
    public class SubjectService(IMapper mapper) : ISubjectService
    {
        private readonly SubjectRepository subjectRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(SubjectDTO item)
        {
            Subject subject = mapper.Map<Subject>(item); 
            subjectRepository.Create(subject); 
        }

        public void DeleteByKey(string key)
        {
            var list = new List<Subject>(subjectRepository.GetAll());
            var subject = list.FindAll(e => e.Name.Equals(key)).First();
            subjectRepository.Delete(subject);
        }

        public SubjectDTO? FindByKey(string key)
        {
            var list = subjectRepository.GetAll().Select(mapper.Map<Subject, SubjectDTO>).ToList()
                .FindAll(e => e.Name.Equals(key));
            return list.Count > 0 ? list.First() : null;
        }

        public List<SubjectDTO> GetAll()
            => [.. subjectRepository.GetAll().Select(mapper.Map<Subject, SubjectDTO>)];
            
        public void Update(SubjectDTO item)
        {
            Subject subject = mapper.Map<Subject>(item);
            subjectRepository.Update(subject);
        }
    }
}