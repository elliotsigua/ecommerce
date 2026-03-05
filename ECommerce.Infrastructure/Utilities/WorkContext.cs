using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ECommerce.Infrastructure.Utilities;

public class WorkContext : IWorkContext
{
    private readonly IHttpContextAccessor _accessor;

    public User? _user;

    public bool IsAuthenticated => _accessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    public User? User => _user;

    public WorkContext(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public long? UserId => long.TryParse(
        _accessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        out var id) ? id : null;


    public void SetCurrentUser(User user)
    {
        _user = user;
    }
}
