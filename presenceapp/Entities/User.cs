using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceService.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid KeycloakId { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Role { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }
        public ICollection<Permission>? Permissions { get; set; }
    }
}
