using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinguaMateWebApi.Models
{
    [Table("userprogress")]
    public class UserProgress
    {
        [Key]
        [Column("up_id", TypeName = "serial")]
        public int UpId { get; set; }
        [ForeignKey("User")]
        [Column("userid")]
        public int UserId { get; set; }
        [ForeignKey("Word")]
        [Column("wordid")]
        public int WordId { get; set; }
        [Column("correctanswers", TypeName = "numeric")]
        public double CorrectAnswers { get; set; }
        [Column("incorrectanswers", TypeName = "numeric")]
        public double IncorrectAnswers { get; set; }
        [Column("lastattempt")]
        public DateTime? LastAttempt { get; set; }
        public User? User { get; set; }
        public Word? Word { get; set; }
    }
}
