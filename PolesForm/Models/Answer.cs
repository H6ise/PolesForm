using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolesForm.Models
{
    public class Answer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        [ForeignKey(nameof(Question))]
        public int QuestionId { get; set; }

        public virtual Question? Question { get; set; }

        [Required]
        public int DisplayOrder { get; set; }

        public virtual ICollection<Vote>? Votes { get; set; }
    }
}
