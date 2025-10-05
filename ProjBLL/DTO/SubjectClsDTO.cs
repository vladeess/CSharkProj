using ProjBLL.Interfaces;

namespace ProjBLL.DTO
{
    public class SubjectClsDTO : IDTO
    {
        public string Subject { get; set; } = "";
        public string Hours { get; set; } = "";
        public List<ClsDTO> Classes { get; set; } = [];
    }
}