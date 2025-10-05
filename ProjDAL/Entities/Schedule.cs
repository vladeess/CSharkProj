namespace ProjDAL.Entities
{
    public class Schedule
    {
        public string Group { get; set; } = "";
        public List<SubjectCls> SubjectClasses { get; set; } = [];
    }
}