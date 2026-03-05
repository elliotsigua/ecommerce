using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Utilities;

public interface IWorkContext
{
    bool IsAuthenticated { get; }
    User? User { get; }

    void SetCurrentUser(User user);
}
