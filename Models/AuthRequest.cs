namespace LinguaMateWebApi.Models
{
    public class AuthRequest
    {
        public string? Username { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
