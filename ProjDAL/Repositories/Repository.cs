using ProjDAL.Classes;
using System.Xml;

namespace ProjDAL.Repositories
{
    public class Repository
    {
        private readonly string xmlFileName;
        protected XmlDocument xmlDocument = new ();
        private readonly string rootName;
        private readonly string itemName;
        public Repository(string xmlFileName, string rootName, string itemName)
        {
            this.xmlFileName = xmlFileName;
            this.rootName = rootName;
            this.itemName = itemName;
            if (!Path.Exists(xmlFileName))
            {
                Log.Write(string.Format("Путь {0} не существует!", xmlFileName));
                return;
            }     
            xmlDocument.Load(xmlFileName);
        }
        protected void Add(XmlElement element)
        {
            var xmlRoots = xmlDocument.GetElementsByTagName(rootName);
            if (xmlRoots.Count != 1)
            {
                Log.Write(string.Format("Ошибка структуры файла. Отсутствует узел {0} или не единственный.", rootName));
            }
            else
            {
                var xmlRoot = xmlRoots?[0];
                xmlRoot?.AppendChild(element);
                xmlDocument.Save(xmlFileName);
            }
        }
        protected void Delete(string attribute, string value)
        {
            var xmlRoots = xmlDocument.GetElementsByTagName(rootName);
            if (xmlRoots.Count != 1)
            {
                Log.Write(string.Format("Ошибка структуры файла. Отсутствует узел {0} или не единственный.", rootName));
            }
            else
            {
                var xmlRoot = xmlRoots?[0];
                XmlElement? founded = null;
                // Поиск узла.
                if (xmlRoot != null)
                {
                    var xmlItems = xmlDocument.GetElementsByTagName(itemName);
                    foreach (XmlElement item in xmlItems)
                    {
                        if (item.GetAttribute(attribute).Equals(value))
                        {
                            founded = item;
                            break;
                        }
                    }
                }
                // Удаление узла.
                if (xmlRoot != null && founded != null)
                {
                    xmlRoot.RemoveChild(founded);
                    xmlDocument.Save(xmlFileName);
                }                
            }
        }
        protected XmlNodeList? All()
        {
            return xmlDocument.GetElementsByTagName(itemName);
        }
    }
}
