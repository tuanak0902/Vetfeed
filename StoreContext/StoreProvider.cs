using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Vetfeed.StoreContext
{
    public class StoreProvider : IStoreProvider
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public StoreProvider(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        private ClaimsPrincipal User =>
            _contextAccessor.HttpContext?.User
            ?? throw new UnauthorizedAccessException("User context not found.");

        public Guid? StoreId
        {
            get
            {
                if (IsSystemAdmin)
                    return null;

                var storeIdClaim = User.FindFirst("storeId")?.Value;

                if (string.IsNullOrWhiteSpace(storeIdClaim))
                    throw new UnauthorizedAccessException("StoreId claim not found.");

                return Guid.Parse(storeIdClaim);
            }
        }

        public bool IsSystemAdmin =>
            User.IsInRole("ADMIN");
    }
}