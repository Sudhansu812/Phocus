using Phocus.Models.DTOs;
using Phocus.Models.HTTP;

namespace Phocus.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<CustomHttpResponse<AuthenticationResponse>> Authenticate(LogInDto user);
        public Task<CustomHttpResponse<AuthenticationResponse>> Register(RegisterDto user);
    }
}
