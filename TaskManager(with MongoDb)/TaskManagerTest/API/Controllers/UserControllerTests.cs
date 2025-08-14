using Xunit;
using Moq;
using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Controllers;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.UserDTO;
using TaskManager.Entity.Entities;
using System.Collections.Generic;

namespace TaskManager.Tests.API.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IGeneric<User>> _userServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _userServiceMock = new Mock<IGeneric<User>>();
            _mapperMock = new Mock<IMapper>();
            _controller = new UserController(_userServiceMock.Object, _mapperMock.Object);
        }

        [Fact]
        public void GetList_ShouldReturnOk_WhenUsersExist()
        {
            var users = new List<User> { new User { UserId = 1, Username = "Murad" } };
            _userServiceMock.Setup(x => x.GetList()).Returns(users);

            var result = _controller.GetList();

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetList_ShouldReturnNotFound_WhenNoUsersExist()
        {
            _userServiceMock.Setup(x => x.GetList()).Returns((List<User>)null);

            var result = _controller.GetList();

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void GetById_ShouldReturnOk_WhenUserExists()
        {
            var user = new User { UserId = 1, Username = "Murad" };
            _userServiceMock.Setup(x => x.GetById(1)).Returns(user);

            var result = _controller.GetById(1);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            _userServiceMock.Setup(x => x.GetById(99)).Returns((User)null);

            var result = _controller.GetById(99);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void Create_ShouldReturnOk_WhenUserIsCreated()
        {
            var dto = new CreateUserDTO { Username = "Murad", Email = "murad@test.com", PasswordHash = "1234" };
            var user = new User { UserId = 1, Username = "Murad" };

            _mapperMock.Setup(x => x.Map<User>(dto)).Returns(user);

            var result = _controller.Create(dto);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Update_ShouldReturnOk_WhenUserIsUpdated()
        {
            var dto = new UpdateUserDTO { UserId = 1, Username = "Murad", Email = "murad@test.com", PasswordHash = "updated" };
            var user = new User { UserId = 1, Username = "Murad" };

            _mapperMock.Setup(x => x.Map<User>(dto)).Returns(user);

            var result = _controller.Update(dto);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Delete_ShouldReturnOk_WhenUserExists()
        {
            var user = new User { UserId = 1 };
            _userServiceMock.Setup(x => x.GetById(1)).Returns(user);

            var result = _controller.Delete(1);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Delete_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            _userServiceMock.Setup(x => x.GetById(999)).Returns((User)null);

            var result = _controller.Delete(999);

            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}
