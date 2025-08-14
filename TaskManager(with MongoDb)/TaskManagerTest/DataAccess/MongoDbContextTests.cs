using FluentAssertions;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using TaskManager.DataAccess.MongoContext;
using TaskManager.Entity.Entities;
using Xunit;

namespace TaskManager.Tests.DataAccess
{
    public class MongoDbContextTests
    {
        private readonly MongoDbSettings _mongoSettings;
        private readonly IOptions<MongoDbSettings> _mongoOptions;

        public MongoDbContextTests()
        {
            _mongoSettings = new MongoDbSettings
            {
                ConnectionString = "mongodb://localhost:27017",
                DatabaseName = "TaskManagerDB"
            };
            _mongoOptions = Options.Create(_mongoSettings);
        }

        [Fact]
        public void MongoDbContext_ShouldInitializeCorrectly()
        {
            Action act = () => new MongoDbContext(_mongoOptions);
            act.Should().NotThrow();
        }

        [Fact]
        public void MongoDbContext_Properties_ShouldNotBeNull()
        {
            var context = new MongoDbContext(_mongoOptions);
            context.Users.Should().NotBeNull();
            context.Tasks.Should().NotBeNull();
        }

        [Fact]
        public void MongoDbSettings_ShouldHaveCorrectProperties()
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
        public void MongoDbSettings_DefaultValues_ShouldBeEmpty()
        {
            var settings = new MongoDbSettings();
            settings.ConnectionString.Should().Be(string.Empty);
            settings.DatabaseName.Should().Be(string.Empty);
        }

        [Fact]
        public void MongoDbContext_CollectionNames_ShouldBeCorrect()
        {
            var context = new MongoDbContext(_mongoOptions);
            context.Users.CollectionNamespace.CollectionName.Should().Be("Users");
            context.Tasks.CollectionNamespace.CollectionName.Should().Be("Tasks");
        }

        [Fact]
        public void MongoDbContext_CanPerformBasicOperations()
        {
            var context = new MongoDbContext(_mongoOptions);

            var testUser = new User
            {
                UserId = 999,
                Username = "IntegrationTestUser",
                Email = "test@integration.com",
                PasswordHash = "hashedpassword"
            };

            try
            {
                context.Users.InsertOne(testUser);
                var foundUser = context.Users.Find(u => u.UserId == 999).FirstOrDefault();
                foundUser.Should().NotBeNull();
                foundUser.Username.Should().Be("IntegrationTestUser");
            }
            finally
            {
                context.Users.DeleteOne(u => u.UserId == 999);
            }
        }

        [Fact]
        public void MongoDbContext_Validation_ShouldWork()
        {
            var validSettings = new[]
            {
                new MongoDbSettings { ConnectionString = "mongodb://localhost:27017", DatabaseName = "TaskManagerDB" },
                new MongoDbSettings { ConnectionString = "mongodb://user:pass@localhost:27017", DatabaseName = "TaskManagerDB" },
                new MongoDbSettings { ConnectionString = "mongodb://localhost:27017,localhost:27018", DatabaseName = "TaskManagerDB" }
            };

            foreach (var setting in validSettings)
            {
                Action act = () => new MongoDbContext(Options.Create(setting));
                act.Should().NotThrow($"Connection string '{setting.ConnectionString}' should be valid");
            }
        }

        [Fact]
        public void MongoDbContext_WithNullSettings_ShouldThrowNullReferenceException()
        {
            Action act = () => new MongoDbContext(null);
            act.Should().Throw<NullReferenceException>();
        }

        [Fact]
        public void MongoDbContext_WithEmptyConnectionString_ShouldThrowException()
        {
            var emptySettings = Options.Create(new MongoDbSettings
            {
                ConnectionString = string.Empty,
                DatabaseName = "TaskManagerDB"
            });

            Action act = () => new MongoDbContext(emptySettings);
            act.Should().Throw<Exception>();
        }

        [Fact]
        public void MongoDbContext_DatabaseName_ShouldMatchSettings()
        {
            var context = new MongoDbContext(_mongoOptions);
            context.Users.Database.DatabaseNamespace.DatabaseName.Should().Be(_mongoSettings.DatabaseName);
            context.Tasks.Database.DatabaseNamespace.DatabaseName.Should().Be(_mongoSettings.DatabaseName);
        }
    }
}
