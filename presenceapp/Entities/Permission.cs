using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceService.Entities
{
    [Table("permissions")]
    public class Permission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [MaxLength(20)]
        public string? Category { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string? Reason { get; set; }
        public string? AttachmentUrl { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        public string? AdminNote { get; set; }

        public Guid? VerifiedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
