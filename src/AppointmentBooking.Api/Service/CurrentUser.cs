using System.Security.Claims;
using AppointmentBooking.Application.Common;

namespace AppointmentBooking.Api.Services;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public Guid UserId
    {
        get
        {
            var value = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (value == null)
                throw new AppException("Not logged in.", 401);
            return Guid.Parse(value);
        }
    }
}