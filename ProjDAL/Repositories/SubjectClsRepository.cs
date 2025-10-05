using ProjDAL.Entities;
using ProjDAL.Interfaces;

namespace ProjDAL.Repositories
{
    public class SubjectClsRepository() : Repository("", "", ""), IRepository<SubjectCls>
    {
        public void Create(SubjectCls item)
        {
            //
        }
        public void Delete(SubjectCls item)
        {
            //
        }
        public void Update(SubjectCls item)
        {
            //
        }
        public List<SubjectCls> GetAll()
            => [];
    }
}