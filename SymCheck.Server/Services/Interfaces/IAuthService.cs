using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
        Task<AuthResponseDTO> LoginWithGoogleAsync(GoogleLoginDTO dto);
    }
}
