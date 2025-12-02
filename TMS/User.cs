using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMS
{
    public class User
    {
        public int Id { get; set; }
        [MaxLength(200)]
        [Required]
        [MinLength(3)]
        public string Name { get; set; }
        [MaxLength(200)]

        public string Username { get; set; }
        [MaxLength(200)]
        public string? Email { get; set; }

        public string Password { get; set; }

        public bool IsActev { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }

        public ICollection<Project> Projects { get; set; }

        public ICollection<TaskApp> Tasks { get; set; }


    }
}
