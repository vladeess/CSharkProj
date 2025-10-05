using ProjBLL.Interfaces;

namespace ProjBLL.DTO
{
    public class ScheduleDTO : IDTO
    {
        public string Group { get; set; } = "";
        public List<SubjectClsDTO> SubjectClasses { get; set; } = [];
    }
}