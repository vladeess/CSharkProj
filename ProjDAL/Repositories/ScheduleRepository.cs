using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class ScheduleRepository() : Repository(Constants.SCHEDULE_XML_FILENAME, "Schedules", "Schedule"), IRepository<Schedule>
    {
        public void Create(Schedule item)
        {
            Add(XMLFactory.GetSchedule(xmlDocument, item));
        }
        public void Delete(Schedule item)
        {
            Delete("Group", item.Group);
        }
        public void Update(Schedule item)
        {
            Delete("Group", item.Group);
            Add(XMLFactory.GetSchedule(xmlDocument, item));
        }
        public List<Schedule> GetAll()
        {
            var subjectList = new List<Schedule>();
            var items = All();
            if (items != null) {
                foreach (XmlElement item in items)
                {
                    subjectList.Add(XMLFactory.GetSchedule(item));
                }
            }
            return subjectList;
        }
    }
}