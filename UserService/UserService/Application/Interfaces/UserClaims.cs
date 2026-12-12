namespace UserService.Application.Interfaces;

public record UserClaims(Guid UserId, string Login, string DisplayName, string Role);