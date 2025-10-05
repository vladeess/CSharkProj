using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class ClassroomRepository() : Repository(Constants.CLASSROOM_XML_FILENAME, "Classrooms", "Classroom"), IRepository<Classroom>
    {
        public void Create(Classroom item)
        {
            Add(XMLFactory.GetClassroom(xmlDocument, item));
        }
        public void Delete(Classroom item)
        {
            Delete("Name", item.Name);
        }
        public void Update(Classroom item)
        {
            Delete("Name", item.Name);
            Add(XMLFactory.GetClassroom(xmlDocument, item));
        }
        public List<Classroom> GetAll()
        {
            var classroomList = new List<Classroom>();
            var items = All();
            if (items != null) {
                foreach (XmlElement item in items)
                {
                    classroomList.Add(XMLFactory.GetClassroom(item));
                }
            }
            return classroomList;
        }
    }
}