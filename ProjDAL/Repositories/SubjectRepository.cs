using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class SubjectRepository() : Repository(Constants.SUBJECT_XML_FILENAME, "Subjects", "Subject"), IRepository<Subject>
    {
        public void Create(Subject item)
        {
            Add(XMLFactory.GetSubject(xmlDocument, item));
        }
        public void Delete(Subject item)
        {
            Delete("Name", item.Name);
        }
        public void Update(Subject item)
        {
            Delete("Name", item.Name);
            Add(XMLFactory.GetSubject(xmlDocument, item));
        }
        public List<Subject> GetAll()
        {
            var subjectList = new List<Subject>();
            var items = All();
            if (items != null) {
                foreach (XmlElement item in items)
                {
                    subjectList.Add(XMLFactory.GetSubject(item));
                }
            }
            return subjectList;
        }
    }
}