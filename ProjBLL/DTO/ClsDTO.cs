using ProjBLL.Interfaces;

namespace ProjBLL.DTO
{
    public class ClsDTO : IDTO
    {
        public string Type { get; set; } = "";
        public string Day { get; set; } = "";
        public string Time { get; set; } = "";
        public string Classroom { get; set; } = "";
    }
}