using System;
using FluentAssertions;
using Microsoft.Extensions.Options;
using TaskManager.Business.Services.Concrete;
using TaskManager.Entity.Entities;
using Xunit;

namespace TaskManager.Tests.Business.Services
{
    public class JwtServiceTests
    {
        private readonly JwtService _jwtService;
        private readonly JwtSettings _jwtSettings;
        private readonly AdminCredentials _adminCredentials;

        public JwtServiceTests()
        {
            _jwtSettings = new JwtSettings
            {
                SecretKey = "MyVerySecretKeyThatIsAtLeast32CharactersLong123456",
                Issuer = "TaskManagerAPI",
                Audience = "TaskManagerAPI",
                ExpirationMinutes = 60
            };

            _adminCredentials = new AdminCredentials
            {
                UserName = "Murad02",
                Password = "Murad2002"
            };

            var jwtOptions = Options.Create(_jwtSettings);
            var adminOptions = Options.Create(_adminCredentials);

            _jwtService = new JwtService(jwtOptions, adminOptions);
        }

        [Fact]
        public void GenerateToken_ShouldReturnValidToken()
        {
            var token = _jwtService.GenerateToken("Murad02");
            token.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void GetUsernameFromToken_ShouldExtractCorrectUsername()
        {
            var token = _jwtService.GenerateToken("Murad02");
            var username = _jwtService.GetUsernameFromToken(token);
            username.Should().Be("Murad02");
        }

        [Fact]
        public void ValidateToken_ShouldReturnTrue_ForValidToken()
        {
            var token = _jwtService.GenerateToken("Murad02");
            var isValid = _jwtService.ValidateToken(token);
            isValid.Should().BeTrue();
        }

        [Fact]
        public void ValidateToken_ShouldReturnFalse_ForInvalidToken()
        {
            var isValid = _jwtService.ValidateToken("invalid.token.here");
            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData("Murad02", "Murad2002", true)]
        [InlineData("Murad02", "wrongpassword", false)]
        [InlineData("wronguser", "Murad2002", false)]
        public void ValidateCredentials_ShouldWorkCorrectly(string username, string password, bool expected)
        {
            var result = _jwtService.ValidateCredentials(username, password);
            result.Should().Be(expected);
        }
    }
}
