using System.ComponentModel.DataAnnotations;

namespace UserService.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "JwtSettings";
    
    [Required(ErrorMessage = "SecretKey обязателен для подписи JWT.")]
    [MinLength(32, ErrorMessage = "SecretKey должен быть не короче 32 символов (256 бит для HMAC-SHA256).")]
    public string SecretKey { get; init; } =  string.Empty;
    
    [Required]
    public string Issuer { get; init; } = string.Empty;
    
    [Required]
    public string Audience { get; init; } = string.Empty;
    
    [Range(1, 1440)]
    public int ExpirationTimeInMinutes { get; init; } = 60;
}