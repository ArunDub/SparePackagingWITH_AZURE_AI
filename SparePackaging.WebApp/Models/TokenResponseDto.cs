namespace SparePackaging.WebApp.Models
{
    public class TokenResponseDto
    {
        public string JwtToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
