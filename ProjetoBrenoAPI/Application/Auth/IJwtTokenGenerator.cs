using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ProjetoBrenoAPI.Application.Auth
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(IdentityUser user, IReadOnlyCollection<Claim> claims);

        
    }
}
