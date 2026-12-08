using Microsoft.AspNetCore.Mvc;

namespace ChatService.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected const string UserIdHeaderName = "X-User-Id";

    protected Guid CurrentUserId
    {
        get
        {
            if (!Request.Headers.TryGetValue(UserIdHeaderName, out var headerValue) ||
                !Guid.TryParse(headerValue.FirstOrDefault(), out var userId) ||
                userId == Guid.Empty)
            {
                throw new UnauthorizedAccessException($"Отсутствует или некорректен заголовок {UserIdHeaderName}.");
            }

            return userId;
        }
    }
}
