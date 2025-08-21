using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinguaMateWebApi.Models
{
    [Table("lesson")]
    public class Lesson
    {
        [Key]
        [Column("lesson_id", TypeName = "serial")]
        public int LessonId { get; set; }
        [Required]
        [Column("title")]
        public string Title { get; set; } = null!;
        [Column("description", TypeName = "text")]
        public string? Description { get; set; }
        [Required]
        [Column("lingua")]
        public string Lingua { get; set; } = null!;
        [Column("grammar_notes", TypeName = "text")]
        public string? GrammarNotes { get; set; }
        [Column("dialog_text", TypeName = "text")]
        public string? DialogText { get; set; }
        [Column("cultural_notes", TypeName = "text")]
        public string? CulturalNotes { get; set; }
        [Column("video_url")]
        public string? VideoUrl { get; set; } // опционально

        public List<Word> Words { get; set; } = new();
    }
}
