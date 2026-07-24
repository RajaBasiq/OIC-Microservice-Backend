namespace AuthService.Models
{
    public record RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
