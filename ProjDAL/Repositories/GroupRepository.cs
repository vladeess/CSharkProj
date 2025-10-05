using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class GroupRepository() : Repository(Constants.GROUP_XML_FILENAME, "Groups", "Group"), IRepository<Group>
    {
        public void Create(Group item)
        {
            Add(XMLFactory.GetGroup(xmlDocument, item));
        }
        public void Delete(Group item)
        {
            Delete("Name", item.Name);
        }
        public void Update(Group item)
        {
            Delete("Name", item.Name);
            Add(XMLFactory.GetGroup(xmlDocument, item));
        }
        public List<Group> GetAll()
        {
            var groupList = new List<Group>();
            var items = All();
            if (items != null) {
                foreach (XmlElement item in items)
                {
                    groupList.Add(XMLFactory.GetGroup(item));
                }
            }
            return groupList;
        }
    }
}