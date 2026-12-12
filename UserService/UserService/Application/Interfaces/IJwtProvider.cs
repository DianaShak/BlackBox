using System.Security.Claims;
using UserService.Domain.Entities;
using UserService.Application.Use_Cases.Authentication;

namespace UserService.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
    Task<UserClaims?> ValidateToken(string token);
}