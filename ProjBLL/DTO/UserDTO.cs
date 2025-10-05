using ProjBLL.Interfaces;

namespace ProjBLL.DTO
{
    public class UserDTO : IDTO
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Salt { get; set; } = "";
        public string Role { get; set; } = "";
        public string Group { get; set; } = "";
        public string Name { get; set; } = "";
    }
}