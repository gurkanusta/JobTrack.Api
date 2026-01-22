using Microsoft.AspNetCore.Identity;

namespace JobTrack.Api.Services;

public interface ITokenService
{
    Task<string> CreateTokenAsync(IdentityUser user);
}
