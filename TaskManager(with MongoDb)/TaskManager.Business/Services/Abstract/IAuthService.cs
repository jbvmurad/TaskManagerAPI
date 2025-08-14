using System.Threading.Tasks;
using TaskManager.DTO.DTOs.AuthDTOs;

namespace TaskManager.Business.Services.Abstract
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<bool> ValidateTokenAsync(string token);
        Task<string> GetUsernameFromTokenAsync(string token);
        Task<bool> ValidateCredentialsAsync(string username, string password);
    }
}