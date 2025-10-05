using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class UserRepository() : Repository(Constants.USER_XML_FILENAME, "Users", "User"), IRepository<User>
    {
        public void Create(User item)
        {
            Add(XMLFactory.GetUser(xmlDocument, item));
        }
        public void Delete(User item)
        {
            Delete("Login", item.Login);
        }
        public void Update(User item)
        {
            Delete("Login", item.Login);
            Add(XMLFactory.GetUser(xmlDocument, item));
        }
        public List<User> GetAll()
        {
            var userList = new List<User>();
            var items = All();
            if (items != null) {
                foreach (XmlElement item in items)
                {
                    userList.Add(XMLFactory.GetUser(item));
                }
            }
            return userList;
        }
    }
}