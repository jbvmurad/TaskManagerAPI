using Xunit;
using Moq;
using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Controllers;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.TaskDTO;
using TaskManager.Entity.Entities;
using System.Collections.Generic;

namespace TaskManager.Tests.API.Controllers
{
    public class TaskControllerTests
    {
        private readonly Mock<IGeneric<Tasks>> _taskServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly TaskController _controller;

        public TaskControllerTests()
        {
            _taskServiceMock = new Mock<IGeneric<Tasks>>();
            _mapperMock = new Mock<IMapper>();
            _controller = new TaskController(_taskServiceMock.Object, _mapperMock.Object);
        }

        [Fact]
        public void GetList_ShouldReturnOk_WhenTasksExist()
        {
            var tasks = new List<Tasks> { new Tasks { TaskId = 1, Title = "Test Task" } };
            _taskServiceMock.Setup(x => x.GetList()).Returns(tasks);

            var result = _controller.GetList();

            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            okResult.Value.Should().BeEquivalentTo(tasks);
        }

        [Fact]
        public void GetList_ShouldReturnNotFound_WhenNoTasksExist()
        {
            _taskServiceMock.Setup(x => x.GetList()).Returns((List<Tasks>)null);

            var result = _controller.GetList();

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void GetById_ShouldReturnOk_WhenTaskExists()
        {
            var task = new Tasks { TaskId = 1, Title = "Test" };
            _taskServiceMock.Setup(x => x.GetById(1)).Returns(task);

            var result = _controller.GetById(1);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetById_ShouldReturnNotFound_WhenTaskDoesNotExist()
        {
            _taskServiceMock.Setup(x => x.GetById(99)).Returns((Tasks)null);

            var result = _controller.GetById(99);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void Create_ShouldReturnOk_WhenTaskIsCreated()
        {
            var dto = new CreateTaskDTO { Title = "Task", UserId = 1 };
            var task = new Tasks { TaskId = 1, Title = "Task", UserId = 1 };

            _mapperMock.Setup(x => x.Map<Tasks>(dto)).Returns(task);

            var result = _controller.Create(dto);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Update_ShouldReturnOk_WhenTaskIsUpdated()
        {
            var dto = new UpdateTaskDTO { TaskId = 1, Title = "Updated", UserId = 1 };
            var task = new Tasks { TaskId = 1, Title = "Updated", UserId = 1 };

            _mapperMock.Setup(x => x.Map<Tasks>(dto)).Returns(task);

            var result = _controller.Update(dto);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Delete_ShouldReturnOk_WhenTaskExists()
        {
            var task = new Tasks { TaskId = 1 };
            _taskServiceMock.Setup(x => x.GetById(1)).Returns(task);

            var result = _controller.Delete(1);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void Delete_ShouldReturnNotFound_WhenTaskDoesNotExist()
        {
            _taskServiceMock.Setup(x => x.GetById(999)).Returns((Tasks)null);

            var result = _controller.Delete(999);

            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}
