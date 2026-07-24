namespace AuthService.Models
{
    public record User
    {
        public int Id { get; set; }
        public string Username { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string Role { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }= new List<RefreshToken>();
    }
}
