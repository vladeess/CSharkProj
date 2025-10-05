using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;
using AutoMapper;

namespace ProjBLL.Services
{
    public class ClassroomService(IMapper mapper) : IClassroomService
    {
        private readonly ClassroomRepository classroomRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(ClassroomDTO item)
        {
            Classroom classroom = mapper.Map<Classroom>(item); 
            classroomRepository.Create(classroom); 
        }

        public void DeleteByKey(string key)
        {
            var list = new List<Classroom>(classroomRepository.GetAll());
            var classroom = list.FindAll(e => e.Name.Equals(key)).First();
            classroomRepository.Delete(classroom);
        }

        public ClassroomDTO? FindByKey(string key)
        {
            var list = classroomRepository.GetAll().FindAll(e => e.Name.Equals(key)).Select(mapper.Map<Classroom, ClassroomDTO>);
            ClassroomDTO? classroomDTO = null;
            if (list.Any())
            {
                classroomDTO = list.First();
            }
            return classroomDTO;
        }

        public List<ClassroomDTO> GetAll()
            => [.. classroomRepository.GetAll().Select(mapper.Map<Classroom, ClassroomDTO>)];
            
        public void Update(ClassroomDTO item)
        {
            Classroom classroom = mapper.Map<Classroom>(item);
            classroomRepository.Update(classroom);
        }
    }
}