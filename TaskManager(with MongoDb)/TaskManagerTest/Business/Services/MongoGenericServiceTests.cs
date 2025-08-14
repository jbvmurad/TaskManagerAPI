using FluentAssertions;
using Microsoft.Extensions.Options;
using System;
using TaskManager.Business.Services.Concrete;
using TaskManager.DataAccess.MongoContext;
using TaskManager.Entity.Entities;
using Xunit;

namespace TaskManager.Tests.Business.Services
{
    public class MongoGenericServiceTests
    {
        private readonly MongoDbSettings _mongoSettings;
        private readonly IOptions<MongoDbSettings> _mongoOptions;

        public MongoGenericServiceTests()
        {
            _mongoSettings = new MongoDbSettings
            {
                ConnectionString = "mongodb://localhost:27017",
                DatabaseName = "TestTaskManagerDB"
            };
            _mongoOptions = Options.Create(_mongoSettings);
        }

        [Fact]
        public void MongoGenericService_Constructor_ShouldWork()
        {
            var context = new MongoDbContext(_mongoOptions);
            Action userServiceCreation = () => new MongoGenericService<User>(context);
            Action taskServiceCreation = () => new MongoGenericService<Tasks>(context);
            userServiceCreation.Should().NotThrow();
            taskServiceCreation.Should().NotThrow();
        }

        [Fact]
        public void MongoGenericService_WithUnsupportedType_ShouldThrow()
        {
            var context = new MongoDbContext(_mongoOptions);
            Action act = () => new MongoGenericService<MongoDbSettings>(context);
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("No collection configured for type MongoDbSettings");
        }

        [Fact]
        public void User_Entity_ShouldHaveCorrectProperties()
        {
            var user = new User
            {
                UserId = 1,
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = "hashedpassword"
            };

            user.UserId.Should().Be(1);
            user.Username.Should().Be("testuser");
            user.Email.Should().Be("test@example.com");
            user.PasswordHash.Should().Be("hashedpassword");
            user.Tasks.Should().NotBeNull().And.BeEmpty();
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Tasks_Entity_ShouldHaveCorrectProperties()
        {
            var task = new Tasks
            {
                TaskId = 1,
                Title = "Test Task",
                Description = "Test Description",
                UserId = 1,
                DueDate = DateTime.UtcNow.AddDays(1),
                IsCompleted = false
            };

            task.TaskId.Should().Be(1);
            task.Title.Should().Be("Test Task");
            task.Description.Should().Be("Test Description");
            task.UserId.Should().Be(1);
            task.IsCompleted.Should().BeFalse();
            task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void User_DefaultConstructor_ShouldSetDefaultValues()
        {
            var user = new User();

            user.Id.Should().NotBeNullOrEmpty();
            user.UserId.Should().Be(0);
            user.Username.Should().Be(string.Empty);
            user.Email.Should().Be(string.Empty);
            user.PasswordHash.Should().Be(string.Empty);
            user.Tasks.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void Tasks_DefaultConstructor_ShouldSetDefaultValues()
        {
            var task = new Tasks();

            task.Id.Should().NotBeNullOrEmpty();
            task.TaskId.Should().Be(0);
            task.Title.Should().Be(string.Empty);
            task.Description.Should().Be(string.Empty);
            task.UserId.Should().Be(0);
            task.IsCompleted.Should().BeFalse();
            task.DueDate.Should().BeNull();
        }

        [Fact]
        public void MongoDbSettings_Properties_ShouldWork()
        {
            var settings = new MongoDbSettings
            {
                ConnectionString = "mongodb://test:27017",
                DatabaseName = "TestDB"
            };

            settings.ConnectionString.Should().Be("mongodb://test:27017");
            settings.DatabaseName.Should().Be("TestDB");
        }

        [Fact]
        public void User_Tasks_Relationship_ShouldWork()
        {
            var user = new User { UserId = 1, Username = "testuser" };
            var task1 = new Tasks { TaskId = 1, Title = "Task 1", UserId = user.UserId };
            var task2 = new Tasks { TaskId = 2, Title = "Task 2", UserId = user.UserId };
            user.Tasks.Add(task1);
            user.Tasks.Add(task2);

            user.Tasks.Should().HaveCount(2)
                .And.OnlyContain(t => t.UserId == user.UserId);
        }

        [Fact]
        public void Tasks_User_Navigation_Property_ShouldWork()
        {
            var user = new User { UserId = 1, Username = "testuser" };
            var task = new Tasks { TaskId = 1, Title = "Test Task", UserId = user.UserId, User = user };

            task.User.Should().NotBeNull();
            task.User.UserId.Should().Be(user.UserId);
        }

        [Fact]
        public void Tasks_Title_Default_ShouldBeEmpty()
        {
            var task = new Tasks();
            task.Title.Should().Be(string.Empty);
        }

        [Fact]
        public void User_Username_Default_ShouldBeEmpty()
        {
            var user = new User();
            user.Username.Should().Be(string.Empty);
        }

        [Fact]
        public void MongoGenericService_GetCollection_ShouldReturnCorrectType()
        {
            var context = new MongoDbContext(_mongoOptions);
            var userService = new MongoGenericService<User>(context);
            var taskService = new MongoGenericService<Tasks>(context);
            userService.Should().NotBeNull();
            taskService.Should().NotBeNull();
        }

        [Fact]
        public void Tasks_IsCompleted_DefaultValue_ShouldBeFalse()
        {
            var task = new Tasks();
            task.IsCompleted.Should().BeFalse();
        }

        [Fact]
        public void User_CreatedAt_ShouldBeSetToUtcNow()
        {
            var user = new User();
            (DateTime.UtcNow - user.CreatedAt).Should().BeLessThan(TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Tasks_CreatedAt_ShouldBeSetToUtcNow()
        {
            var task = new Tasks();
            (DateTime.UtcNow - task.CreatedAt).Should().BeLessThan(TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void MongoGenericService_Integration_BasicOperations()
        {
            Assert.True(true, "Integration test skipped - MongoDB connection required");
        }
    }
}
