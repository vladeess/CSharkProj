using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;
using AutoMapper;

namespace ProjBLL.Services
{
    public class GroupService(IMapper mapper) : IGroupService
    {
        private readonly GroupRepository groupRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(GroupDTO item)
        {
            Group group = mapper.Map<Group>(item); 
            groupRepository.Create(group); 
        }

        public void DeleteByKey(string key)
        {
            var list = new List<Group>(groupRepository.GetAll());
            var group = list.FindAll(e => e.Name.Equals(key)).First();
            groupRepository.Delete(group);
        }

        public GroupDTO? FindByKey(string key)
        {
            var list = groupRepository.GetAll().Select(mapper.Map<Group, GroupDTO>).ToList()
                .FindAll(e => e.Name.Equals(key));
            return list.Count > 0 ? list.First() : null;
        }

        public List<GroupDTO> GetAll()
            => [.. groupRepository.GetAll().Select(mapper.Map<Group, GroupDTO>)];
            
        public void Update(GroupDTO item)
        {
            Group group = mapper.Map<Group>(item);
            groupRepository.Update(group);
        }
    }
}