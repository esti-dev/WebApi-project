using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class UsersServiceTests
    {
        private const int UserId = 1;
        private const int RouteUserId = 7;
        private const string Email = "test@example.com";
        private const string Password = "Str0ng!Passw0rd";
        private const string DuplicateEmailMessage = "Email already exists";

        private readonly Mock<IUsersRepository> usersRepositoryMock = new();
        private readonly UsersService service;

        public UsersServiceTests()
        {
            service = new UsersService(usersRepositoryMock.Object);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_UserExists_ReturnsUserFromRepository()
        {
            User user = CreateUser(UserId);
            usersRepositoryMock.Setup(repository => repository.GetById(UserId)).ReturnsAsync(user);

            User result = await service.GetById(UserId);

            Assert.Same(user, result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_NewEmail_SavesAndReturnsUser()
        {
            User newUser = CreateUser(0);
            User savedUser = CreateUser(UserId);
            SetEmailExists(false);
            usersRepositoryMock.Setup(repository => repository.Post(newUser)).ReturnsAsync(savedUser);

            User result = await service.Post(newUser);

            Assert.Same(savedUser, result);
            usersRepositoryMock.Verify(repository => repository.Post(newUser), Times.Once);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ThrowsException()
        {
            SetEmailExists(true);

            EmailAlreadyExistsException exception = await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => service.Post(CreateUser(0)));

            Assert.Equal(DuplicateEmailMessage, exception.Message);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_DoesNotSaveUser()
        {
            SetEmailExists(true);

            await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => service.Post(CreateUser(0)));

            usersRepositoryMock.Verify(repository => repository.Post(It.IsAny<User>()), Times.Never);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            LoginUser credentials = CreateCredentials();
            User user = CreateUser(UserId);
            usersRepositoryMock.Setup(repository => repository.Login(credentials)).ReturnsAsync(user);

            User result = await service.Login(credentials);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNull()
        {
            usersRepositoryMock.Setup(repository => repository.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            User result = await service.Login(CreateCredentials());

            Assert.Null(result);
        }

        // ---------- Put ----------

        [Fact]
        public async Task Put_NewEmail_UpdatesUser()
        {
            User userToUpdate = CreateUser(0);
            SetEmailExists(false);

            await service.Put(RouteUserId, userToUpdate);

            usersRepositoryMock.Verify(repository => repository.Put(RouteUserId, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_EmailUsedByAnotherUser_ThrowsAndDoesNotUpdate()
        {
            SetEmailExists(true);

            EmailAlreadyExistsException exception = await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => service.Put(RouteUserId, CreateUser(0)));

            Assert.Equal(DuplicateEmailMessage, exception.Message);
            usersRepositoryMock.Verify(repository => repository.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_UserKeepsOwnEmail_PassesOwnIdToEmailCheck()
        {
            SetEmailExists(false);

            await service.Put(RouteUserId, CreateUser(0));

            usersRepositoryMock.Verify(repository => repository.IsEmailExist(Email, RouteUserId), Times.Once);
        }

        // ---------- helpers ----------

        private void SetEmailExists(bool exists) =>
            usersRepositoryMock
                .Setup(repository => repository.IsEmailExist(It.IsAny<string>(), It.IsAny<int>()))
                .ReturnsAsync(exists);

        private static LoginUser CreateCredentials() => new() { Email = Email, Password = Password };

        private static User CreateUser(int id) => new()
        {
            Id = id,
            Email = Email,
            FirstName = "Test",
            LastName = "User",
            Password = Password
        };
    }
}
