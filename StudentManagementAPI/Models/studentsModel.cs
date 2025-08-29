namespace StudentManagementAPI.Models
{
    public class studentsModel
    {
        public int id { get; set; }
        public int departmentId { get; set; }
        public string Name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string department { get; set; }
    }
    public class departments
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}
