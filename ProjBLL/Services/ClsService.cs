using ProjBLL.DTO;
using ProjDAL.Entities;
using AutoMapper;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;

namespace ProjBLL.Services
{
    public class ClsService(IMapper mapper) : IClsService
    {
        private readonly ClsRepository clsRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(ClsDTO item)
        {
            //
        }

        public void DeleteByKey(string key)
        {
            //
        }

        public ClsDTO? FindByKey(string key)
        {
            return null;
        }

        public List<ClsDTO> GetAll()
            => [];
            
        public void Update(ClsDTO item)
        {
            //
        }
    }
}