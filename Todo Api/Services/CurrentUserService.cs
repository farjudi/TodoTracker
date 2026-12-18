
using System.Security.Claims;

namespace Todo_Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

        }

        /// بررسی وضعیت احراز هویت از طریق Identity
        public bool IsAuthenticated =>
     _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public Guid GetUserId()
        {
            // The id must come from the validated JWT only. Never fall back to a client-supplied
            // header: that would let any caller act as any user.
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(userIdClaim, out var userId))
                return userId;

            throw new UnauthorizedAccessException("The access token does not contain a valid user id.");
        }
    }
}
