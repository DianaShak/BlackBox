namespace UserService.Application.Use_Cases.Authentication;

public record AuthResult(string AccessToken, Guid UserId, string Login, string displayName);
