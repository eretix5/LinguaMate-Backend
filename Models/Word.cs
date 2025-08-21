using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace LinguaMateWebApi.Models
{
    [Table("word")]
    public class Word
    {
        [Key]
        [Column("word_id")]
        public int WordId { get; set; }
        [ForeignKey("Lesson")]
        [Column("lessonid")]
        public int LessonId { get; set; }
        [Required]
        [Column("originalword")]
        public string OriginalWord { get; set; } = null!;
        [Required]
        [Column("honyaku")]
        public string Honyaku { get; set; } = null;
        [Required]
        [Column("romaji")]
        public string Romaji { get; set; } = null!;
        [Required]
        [Column("partofspeech")]
        public string PartOfSpeech { get; set; } = null!;
        [Column("exampleusage")]
        public string? ExampleUsage { get; set; }
        public Lesson? Lesson { get; set; }
        [JsonIgnore]
        public List<UserProgress> Progress { get; set; } = new();
    }
}
