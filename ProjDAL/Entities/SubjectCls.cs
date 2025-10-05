namespace ProjDAL.Entities
{
    public class SubjectCls
    {
        public string Subject { get; set; } = "";
        public string Hours { get; set; } = "";
        public List<Cls> Classes { get; set; } = [];
    }
}