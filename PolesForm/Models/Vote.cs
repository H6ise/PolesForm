using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PolesForm.Models
{
    public class Vote
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Poll))]
        public int PollId { get; set; }

        public virtual Poll? Poll { get; set; }

        [ForeignKey(nameof(Answer))]
        public int AnswerId { get; set; }

        public virtual Answer? Answer { get; set; }

        public string? VoterId { get; set; }

        [ForeignKey(nameof(VoterId))]
        public virtual IdentityUser? Voter { get; set; }

        [Required]
        public DateTime VotedAt { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        public string? TextResponse { get; set; }
    }
}
