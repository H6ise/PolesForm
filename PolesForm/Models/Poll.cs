using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PolesForm.Models
{
    public class Poll
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [ForeignKey(nameof(Creator))]
        public string CreatorId { get; set; } = string.Empty;

        public virtual IdentityUser? Creator { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public bool AllowAnonymous { get; set; } = false;

        [Required]
        public bool AllowMultipleAnswers { get; set; } = false;

        public virtual ICollection<Question>? Questions { get; set; }

        public virtual ICollection<Vote>? Votes { get; set; }
    }
}
