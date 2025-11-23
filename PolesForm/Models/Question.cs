using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolesForm.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        [ForeignKey(nameof(Poll))]
        public int PollId { get; set; }

        public virtual Poll? Poll { get; set; }

        [Required]
        public int DisplayOrder { get; set; }

        [Required]
        public QuestionType QuestionType { get; set; } = QuestionType.SingleChoice;

        public virtual ICollection<Answer>? Answers { get; set; }
    }

    public enum QuestionType
    {
        SingleChoice = 1,
        MultipleChoice = 2,
        Text = 3,
        Rating = 4
    }
}
