using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using TaskManager.API.Map;
using TaskManager.DTO.DTOs.TaskDTO;
using TaskManager.DTO.DTOs.UserDTO;
using TaskManager.Entity.Entities;
using Xunit;

namespace TaskManager.Tests.Mapping
{
    public class UniversalMapTests
    {
        private readonly MapperConfiguration _configuration;
        private readonly IMapper _mapper;

        public UniversalMapTests()
        {
            // AutoMapper 15.0.1 requires ILoggerFactory
            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            _configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<UniversalMap>();
            }, loggerFactory);

            _mapper = _configuration.CreateMapper();
        }

        [Fact]
        public void AutoMapper_Configuration_IsValid()
        {
            _configuration.AssertConfigurationIsValid();
        }

        [Fact]
        public void Should_Map_User_To_ListUserDTO_And_Back()
        {
            var user = new User { UserId = 1, Username = "Murad", Email = "murad@example.com" };

            var dto = _mapper.Map<ListUserDTO>(user);
            dto.UserId.Should().Be(user.UserId);
            dto.Username.Should().Be(user.Username);
            dto.Email.Should().Be(user.Email);

            var userBack = _mapper.Map<User>(dto);
            userBack.UserId.Should().Be(user.UserId);
            userBack.Username.Should().Be(user.Username);
            userBack.Email.Should().Be(user.Email);
        }

        [Fact]
        public void Should_Map_User_To_CreateUserDTO_And_Back()
        {
            var user = new User { UserId = 1, Username = "Murad", Email = "murad@example.com", PasswordHash = "secret" };

            var dto = _mapper.Map<CreateUserDTO>(user);
            dto.Username.Should().Be(user.Username);
            dto.Email.Should().Be(user.Email);

            var userBack = _mapper.Map<User>(dto);
            userBack.Username.Should().Be(dto.Username);
            userBack.Email.Should().Be(dto.Email);
        }

        [Fact]
        public void Should_Map_User_To_UpdateUserDTO_And_Back()
        {
            var user = new User { UserId = 1, Username = "Murad", Email = "murad@example.com" };

            var dto = _mapper.Map<UpdateUserDTO>(user);
            dto.UserId.Should().Be(user.UserId);
            dto.Username.Should().Be(user.Username);
            dto.Email.Should().Be(user.Email);

            var userBack = _mapper.Map<User>(dto);
            userBack.UserId.Should().Be(dto.UserId);
            userBack.Username.Should().Be(dto.Username);
            userBack.Email.Should().Be(dto.Email);
        }

        [Fact]
        public void Should_Map_Tasks_To_ListTaskDTO_And_Back()
        {
            var task = new Tasks { TaskId = 1, Title = "Task1", Description = "Desc", UserId = 5 };

            var dto = _mapper.Map<ListTaskDTO>(task);
            dto.TaskId.Should().Be(task.TaskId);
            dto.Title.Should().Be(task.Title);
            dto.Description.Should().Be(task.Description);
            dto.UserId.Should().Be(task.UserId);

            var taskBack = _mapper.Map<Tasks>(dto);
            taskBack.TaskId.Should().Be(task.TaskId);
            taskBack.Title.Should().Be(task.Title);
            taskBack.Description.Should().Be(task.Description);
            taskBack.UserId.Should().Be(task.UserId);
        }

        [Fact]
        public void Should_Map_Tasks_To_CreateTaskDTO_And_Back()
        {
            var task = new Tasks { TaskId = 1, Title = "Task1", Description = "Desc", UserId = 5 };

            var dto = _mapper.Map<CreateTaskDTO>(task);
            dto.Title.Should().Be(task.Title);
            dto.Description.Should().Be(task.Description);
            dto.UserId.Should().Be(task.UserId);

            var taskBack = _mapper.Map<Tasks>(dto);
            taskBack.Title.Should().Be(dto.Title);
            taskBack.Description.Should().Be(dto.Description);
            taskBack.UserId.Should().Be(dto.UserId);
        }

        [Fact]
        public void Should_Map_Tasks_To_UpdateTaskDTO_And_Back()
        {
            var task = new Tasks { TaskId = 1, Title = "Task1", Description = "Desc", UserId = 5 };

            var dto = _mapper.Map<UpdateTaskDTO>(task);
            dto.TaskId.Should().Be(task.TaskId);
            dto.Title.Should().Be(task.Title);
            dto.Description.Should().Be(task.Description);
            dto.UserId.Should().Be(task.UserId);

            var taskBack = _mapper.Map<Tasks>(dto);
            taskBack.TaskId.Should().Be(dto.TaskId);
            taskBack.Title.Should().Be(dto.Title);
            taskBack.Description.Should().Be(dto.Description);
            taskBack.UserId.Should().Be(dto.UserId);
        }

        [Fact]
        public void Should_Handle_Null_Mappings()
        {
            User nullUser = null;
            Tasks nullTask = null;

            var userDto = _mapper.Map<ListUserDTO>(nullUser);
            userDto.Should().BeNull();

            var taskDto = _mapper.Map<ListTaskDTO>(nullTask);
            taskDto.Should().BeNull();
        }

        [Fact]
        public void Should_Map_Collections()
        {
            var users = new List<User>
            {
                new User { UserId = 1, Username = "User1", Email = "user1@test.com" },
                new User { UserId = 2, Username = "User2", Email = "user2@test.com" }
            };

            var userDtos = _mapper.Map<List<ListUserDTO>>(users);

            userDtos.Should().NotBeNull();
            userDtos.Should().HaveCount(2);
            userDtos[0].Username.Should().Be("User1");
            userDtos[1].Username.Should().Be("User2");
        }
    }
}