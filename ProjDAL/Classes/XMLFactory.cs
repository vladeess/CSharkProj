using ProjDAL.Entities;
using System.Xml;
using System.Xml.Linq;

namespace ProjDAL.Classes
{
    // Фабрика.
    public class XMLFactory
    {
        public static User GetUser(XmlElement element)
        {
            return new User()
            {
                Login = element.GetAttribute("Login"),
                Password = element.GetAttribute("Password"),
                Salt = element.GetAttribute("Salt"),
                Role = element.GetAttribute("Role"),
                Group = element.GetAttribute("Group"),
                Name = element.GetAttribute("Name"),
            };
        }
        public static XmlElement GetUser(XmlDocument xmlDocument, User user)
        {
            var xmlElement = xmlDocument.CreateElement("User");
            xmlElement.SetAttribute("Login", user.Login.ToString());
            xmlElement.SetAttribute("Password", user.Password);
            xmlElement.SetAttribute("Salt", user.Salt);
            xmlElement.SetAttribute("Role", user.Role);
            xmlElement.SetAttribute("Group", user.Group);
            xmlElement.SetAttribute("Name", user.Name);
            return xmlElement;
        }
        public static Group GetGroup(XmlElement element)
        {
            return new Group()
            {
                Name = element.GetAttribute("Name"),
            };
        }
        public static XmlElement GetGroup(XmlDocument xmlDocument, Group group)
        {
            var xmlElement = xmlDocument.CreateElement("Group");
            xmlElement.SetAttribute("Name", group.Name);
            return xmlElement;
        }

        public static Subject GetSubject(XmlElement element)
        {
            return new Subject()
            {
                Name = element.GetAttribute("Name"),
            };
        }
        public static XmlElement GetSubject(XmlDocument xmlDocument, Subject subject)
        {
            var xmlElement = xmlDocument.CreateElement("Subject");
            xmlElement.SetAttribute("Name", subject.Name);
            return xmlElement;
        }
        public static Classroom GetClassroom(XmlElement element)
        {
            return new Classroom()
            {
                Name = element.GetAttribute("Name"),
            };
        }
        public static XmlElement GetClassroom(XmlDocument xmlDocument, Classroom classroom)
        {
            var xmlElement = xmlDocument.CreateElement("Classroom");
            xmlElement.SetAttribute("Name", classroom.Name);
            return xmlElement;
        }

        public static List<Cls> GetCls(XmlElement element)
        {
            List<Cls> classes = [];
            var xmlClasses = element.GetElementsByTagName("Class");
            foreach (XmlElement xmlClass in xmlClasses)
            {
                classes.Add(new Cls
                {
                    Type = xmlClass.GetAttribute("Type"),
                    Day = xmlClass.GetAttribute("Day"),
                    Time = xmlClass.GetAttribute("Time"),
                    Classroom = xmlClass.GetAttribute("Classroom")
                });
            }
            return classes;
        }
        public static List<SubjectCls> GetSubjectCls(XmlElement element)
        {
            List<SubjectCls> subjectClasses = [];
            var xmlClasses = element.GetElementsByTagName("SubjectClass");
            foreach (XmlElement xmlClass in xmlClasses)
            {
                subjectClasses.Add(new SubjectCls
                {
                    Subject = xmlClass.GetAttribute("Subject"),
                    Hours = xmlClass.GetAttribute("Hours"),
                    Classes = GetCls(xmlClass)
                });
            }
            return subjectClasses;
        }
        public static Schedule GetSchedule(XmlElement element)
        {
            List<Cls> classes = [];
            var xmlClasses = element.GetElementsByTagName("Class");
            foreach (XmlElement xmlClass in xmlClasses) 
            {
                classes.Add(new Cls {
                    Type = xmlClass.GetAttribute("Type"),
                    Day = xmlClass.GetAttribute("Day"),
                    Time = xmlClass.GetAttribute("Time"),
                    Classroom = xmlClass.GetAttribute("Classroom")
                    });
            }
            return new Schedule()
            {
                Group = element.GetAttribute("Group"),
                SubjectClasses = GetSubjectCls(element)
            };
        }
        public static XmlElement GetCls(XmlDocument xmlDocument, Cls cls)
        {
            var xmlClass = xmlDocument.CreateElement("Class");
            xmlClass.SetAttribute("Type", cls.Type);
            xmlClass.SetAttribute("Day", cls.Day);
            xmlClass.SetAttribute("Time", cls.Time);
            xmlClass.SetAttribute("Classroom", cls.Classroom);
            return xmlClass;
        }
        public static XmlElement GetSubjectCls(XmlDocument xmlDocument, SubjectCls subjectCls)
        {
            var xmlElement = xmlDocument.CreateElement("SubjectClass");
            xmlElement.SetAttribute("Subject", subjectCls.Subject);
            xmlElement.SetAttribute("Hours", subjectCls.Hours);
            subjectCls.Classes.ForEach(x => xmlElement.AppendChild(GetCls(xmlDocument, x)));
            return xmlElement;
        }
        public static XmlElement GetSchedule(XmlDocument xmlDocument, Schedule schedule)
        {
            var xmlElement = xmlDocument.CreateElement("Schedule");
            xmlElement.SetAttribute("Group", schedule.Group);
            schedule.SubjectClasses.ForEach(x => xmlElement.AppendChild(GetSubjectCls(xmlDocument, x)));
              return xmlElement;
        }
    }
}