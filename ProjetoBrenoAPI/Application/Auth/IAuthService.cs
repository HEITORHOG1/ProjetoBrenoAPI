using ProjetoBrenoAPI.Models.Auth;

namespace ProjetoBrenoAPI.Application.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    
        

    }
}
