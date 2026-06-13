using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodWebsite.Models
{
    
        [Table("RequestStatusHistory")]
        public class RequestStatusHistory
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public int RequestId { get; set; }

            [Required]
            [StringLength(50)]
            public string Status { get; set; } = string.Empty;

            [Required]
            public int UpdatedByUserId { get; set; }

            [StringLength(300)]
            public string? Remarks { get; set; }

            public DateTime CreatedAt { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(RequestId))]
        public BloodRequest? BloodRequest { get; set; }

        [ForeignKey(nameof(UpdatedByUserId))]
        public Register? UpdatedByUser { get; set; }
        }
    
}
