using System.Xml;
using ProjDAL.Classes;
using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class ClsRepository() : Repository("", "", ""), IRepository<Cls>
    {
        public void Create(Cls item)
        {
            //
        }
        public void Delete(Cls item)
        {
            //
        }
        public void Update(Cls item)
        {
            //
        }
        public List<Cls> GetAll()
            => [];
    }
}