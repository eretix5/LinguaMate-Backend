using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace LinguaMateWebApi.Models
{
    [Table("user")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; }
        [Required]
        [Column("passwordhash")]
        public string Passwordhash { get; set; } = null!;
        [Required]
        [Column("username")]
        public string Username { get; set; } = null!;
        [Required]
        [Column("datecreated")]
        public DateTime DateCreated { get; set; }
        [JsonIgnore]
        public List<UserProgress> Progress { get; set; } = new();
    }
}
