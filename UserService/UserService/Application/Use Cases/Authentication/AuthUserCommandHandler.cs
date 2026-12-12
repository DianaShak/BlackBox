using UserService.Application.Interfaces;
using UserService.Application.Use_Cases.Authentification;
using UserService.Domain.Interfaces;

namespace UserService.Application.Use_Cases.Authentication;

public class AuthUserCommandHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private  readonly IJwtProvider _jwtProvider;
    
    public AuthUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }
    
    public async Task<AuthResult> Handle(AuthUserCommand command, CancellationToken cancellationToken)
    {
        var isExist = await _userRepository.ExistsByLoginAsync(command.Login, cancellationToken);
        if (!isExist)
        {
            throw new Exception($"Неверный логин или пароль");
        }
        
        var user = await _userRepository.GetUserByLoginAsync(command.Login, cancellationToken);
        if (user == null)
        {
            throw new Exception($"Неверный логин или пароль");
        }
        string hashedPassword = user.PasswordHash;
        var isPasswordvalid = _passwordHasher.VerifyPassword(command.Password, hashedPassword);

        if (!isPasswordvalid)
        {
            throw new Exception($"Неверный логин или пароль");
        }
        
        var accessToken = _jwtProvider.GenerateToken(user);
        return new AuthResult(accessToken, user.Id,  user.Login, user.DisplayName);
    }
}