using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.AuthDTOs;
using TaskManager.Entity.Entities;

namespace TaskManager.Business.Services.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IJwtSettings _jwtService;
        private readonly JwtSettings _jwtSettings;
        private readonly AdminCredentials _adminCredentials;

        public AuthService(IJwtSettings jwtService, IOptions<JwtSettings> jwtSettings, IOptions<AdminCredentials> adminCredentials)
        {
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
            _adminCredentials = adminCredentials.Value;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return new LoginResponse
                    {
                        Token = null,
                        ExpiresAt = DateTime.MinValue,
                        Message = "You must give Username and Password data"
                    };
                }

                var isValidCredentials = await ValidateCredentialsAsync(request.UserName, request.Password);
                if (!isValidCredentials)
                {
                    return new LoginResponse
                    {
                        Token = null,
                        ExpiresAt = DateTime.MinValue,
                        Message = "Username or Password incorrect"
                    };
                }

                var token = _jwtService.GenerateToken(request.UserName);
                var expiresAt = DateTime.Now.AddMinutes(_jwtSettings.ExpirationMinutes);

                return new LoginResponse
                {
                    Token = token,
                    ExpiresAt = expiresAt,
                    Message = "Login successfully"
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Token = null,
                    ExpiresAt = DateTime.MinValue,
                    Message = $"Login failed: {ex.Message}"
                };
            }
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            return await Task.FromResult(_jwtService.ValidateToken(token));
        }

        public async Task<string> GetUsernameFromTokenAsync(string token)
        {
            return await Task.FromResult(_jwtService.GetUsernameFromToken(token));
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            return await Task.FromResult(username == _adminCredentials.UserName && password == _adminCredentials.Password);
        }
    }
}