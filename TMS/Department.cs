namespace TMS
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Desc { get; set; }

        public int LumitedEmployees { get; set; }

        public ICollection<User> Users { get; set; }



    }
}
