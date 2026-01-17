using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceService.Entities
{
    [Table("attendances")]
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public DateTime ScanTime { get; set; } = DateTime.UtcNow;

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }
    }
}
