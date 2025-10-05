using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;
using AutoMapper;

namespace ProjBLL.Services
{
    public class UserService(IMapper mapper) : IUserService
    {
        private readonly UserRepository userRepository = new();

        private readonly IMapper mapper = mapper;

        public void Add(UserDTO item)
        {
            User user = mapper.Map<User>(item);
            userRepository.Create(user);
        }

        public void DeleteByKey(string key)
        {
            var list = new List<User>(userRepository.GetAll());
            var user = list.FindAll(e => e.Login.Equals(key)).First();
            userRepository.Delete(user);
        }

        public UserDTO? FindByKey(string key)
        {
            UserDTO? userDTO = null;
            var list = userRepository.GetAll().FindAll(e => e.Login.Equals(key));
            if (list.Count > 0)
            {
                userDTO = list.Select(mapper.Map<User, UserDTO>).First();
            }
            return userDTO;
        }

        public List<UserDTO> GetAll()
            => [.. userRepository.GetAll().Select(mapper.Map<User, UserDTO>)];

        public void Update(UserDTO item)
        {
            User user = mapper.Map<User>(item);
            userRepository.Update(user);
        }
    }
}