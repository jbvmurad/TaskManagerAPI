using Xunit;
using Moq;
using Microsoft.Extensions.Options;
using TaskManager.Business.Services.Concrete;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.AuthDTOs;
using TaskManager.Entity.Entities;
using FluentAssertions;

namespace TaskManagerTest.Business.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IJwtSettings> _jwtServiceMock;
        private readonly IOptions<JwtSettings> _jwtSettingsOptions;
        private readonly IOptions<AdminCredentials> _adminCredentialsOptions;

        public AuthServiceTests()
        {
            _jwtServiceMock = new Mock<IJwtSettings>();

            _jwtSettingsOptions = Options.Create(new JwtSettings
            {
                SecretKey = "MyVerySecretKeyThatIsAtLeast32CharactersLong123456", 
                Issuer = "TaskManagerAPI",
                Audience = "TaskManagerAPI",
                ExpirationMinutes = 60
            });

            _adminCredentialsOptions = Options.Create(new AdminCredentials
            {
                UserName = "Murad02",
                Password = "Murad2002"
            });
        }

        [Fact]
        public async Task LoginAsync_WithCorrectCredentials_ShouldReturnToken()
        {
            var request = new LoginRequest { UserName = "Murad02", Password = "Murad2002" };

            _jwtServiceMock
                .Setup(j => j.GenerateToken(It.IsAny<string>()))
                .Returns("fake-jwt-token");

            var authService = new AuthService(_jwtServiceMock.Object, _jwtSettingsOptions, _adminCredentialsOptions);

            var result = await authService.LoginAsync(request);

            result.Token.Should().NotBeNullOrEmpty();
            result.Token.Should().Be("fake-jwt-token");
        }

        [Fact]
        public async Task LoginAsync_WithWrongCredentials_ShouldReturnEmptyToken()
        {
            var request = new LoginRequest { UserName = "wrong", Password = "wrong" };

            var authService = new AuthService(_jwtServiceMock.Object, _jwtSettingsOptions, _adminCredentialsOptions);

            var result = await authService.LoginAsync(request);

            result.Token.Should().BeNullOrEmpty();
        }
    }
}
