using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UserService.Application.Interfaces;
using UserService.Application.Use_Cases.Authentication;
using UserService.Domain.Entities;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

namespace UserService.Infrastructure.Authentication;

public class JwtProvider(IOptions<JwtOptions> options) : IJwtProvider
{
    private readonly JwtOptions _jwtOptions = options.Value;
    
    public string GenerateToken(User user)
    {
        //  Переводим string SecretKey в байты и создаем ключ шифрования
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        
        //  Выбираем алгоритм подписи
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        //  Описываем Payload
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), //  ID токена
                new Claim(ClaimTypes.Role, user.UserRole.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Login),
                new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
            ]),
            Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationTimeInMinutes),
            Issuer = _jwtOptions.Issuer,
            Audience = _jwtOptions.Audience,
            SigningCredentials =  credentials
        };

        var tokenHandler = new JsonWebTokenHandler();
        return tokenHandler.CreateToken(tokenDescriptor);
    }

    public async Task<UserClaims?> ValidateToken(string token)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,

            ValidateIssuer = true,
            ValidIssuer = _jwtOptions.Issuer,

            ValidateAudience = true,
            ValidAudience = _jwtOptions.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        var tokenHandler = new JsonWebTokenHandler();
        
        //  Криптошграфическая проверка подписи и сроков действия
        var result = await tokenHandler.ValidateTokenAsync(token, validationParameters);

        if (!result.IsValid)
        {
            return null;
        }
        
        var userIdClaim = result.ClaimsIdentity.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var loginClaim = result.ClaimsIdentity.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;
        var displayNameClaim = result.ClaimsIdentity.FindFirst(JwtRegisteredClaimNames.Name)?.Value;
        var roleClaim = result.ClaimsIdentity.FindFirst(ClaimTypes.Role)?.Value;

        if (!Guid.TryParse(userIdClaim, out Guid userId)
            || loginClaim is null
            || displayNameClaim is null
            || roleClaim is null)
        {
            return null;
        }

        return new UserClaims(userId, loginClaim, displayNameClaim, roleClaim);
    }
}