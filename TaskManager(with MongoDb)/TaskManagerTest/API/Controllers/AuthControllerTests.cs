using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManager.API.Controllers;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.AuthDTOs;

namespace TaskManager.Tests.API.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Fact]
        public async Task Login_With_ValidCredentials_ReturnsOkResult()
        {
            var request = new LoginRequest
            {
                UserName = "admin",
                Password = "admin123"
            };

            var expectedResponse = new LoginResponse
            {
                Token = "valid-token",
                ExpiresAt = System.DateTime.Now.AddMinutes(30),
                Message = "Login successfully"
            };

            _authServiceMock.Setup(s => s.LoginAsync(request))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.Login(request);

            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult.StatusCode.Should().Be(200);

            var actualResponse = okResult.Value as LoginResponse;
            actualResponse.Should().NotBeNull();
            actualResponse.Token.Should().Be(expectedResponse.Token);
            actualResponse.Message.Should().Be("Login successfully");
        }

        [Fact]
        public async Task Login_With_InvalidCredentials_ReturnsUnauthorized()
        {
            var request = new LoginRequest
            {
                UserName = "invalid",
                Password = "wrong"
            };

            var failedResponse = new LoginResponse
            {
                Token = null,
                ExpiresAt = System.DateTime.MinValue,
                Message = "Username or Password incorrect"
            };

            _authServiceMock.Setup(s => s.LoginAsync(request))
                .ReturnsAsync(failedResponse);

            var result = await _controller.Login(request);

            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult.Should().NotBeNull();
            unauthorizedResult.StatusCode.Should().Be(401);

            var actualResponse = unauthorizedResult.Value as LoginResponse;
            actualResponse.Message.Should().Be("Username or Password incorrect");
        }

        [Fact]
        public async Task Login_With_InvalidModelState_ReturnsBadRequest()
        {
            var request = new LoginRequest
            {
                UserName = "", 
                Password = ""
            };

            _controller.ModelState.AddModelError("UserName", "Required");
            _controller.ModelState.AddModelError("Password", "Required");

            var result = await _controller.Login(request);

            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult.StatusCode.Should().Be(400);
            badRequestResult.Value.Should().Be("Invalid data format");
        }
    }
}
