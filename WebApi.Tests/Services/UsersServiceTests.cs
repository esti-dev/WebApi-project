using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class UsersServiceTests
    {
        private const int ExistingUserId = 1;
        private const int NonExistingUserId = 99;
        private const string ValidEmail = "test@example.com";
        private const string ValidPassword = "Password";
        private const string WrongPassword = "wrongPassword";

        private static User CreateUser(int id) =>
            new() { Id = id, FirstName = "Esti", LastName = "Cohen", Email = ValidEmail, Password = ValidPassword };

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = CreateUser(ExistingUserId);

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.GetById(ExistingUserId)).ReturnsAsync(user);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            var result = await usersService.GetById(ExistingUserId);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.GetById(NonExistingUserId)).ReturnsAsync((User)null!);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            var result = await usersService.GetById(NonExistingUserId);

            // Assert
            Assert.Null(result);
        }

        // Login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var user = CreateUser(ExistingUserId);
            var loginUser = new LoginUser { Email = ValidEmail, Password = ValidPassword };

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.Login(loginUser)).ReturnsAsync(user);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            var result = await usersService.Login(loginUser);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = ValidEmail, Password = WrongPassword };

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.Login(loginUser)).ReturnsAsync((User)null!);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            var result = await usersService.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Post: the email must be unique

        [Fact]
        public async Task Post_NewEmail_SavesAndReturnsUser()
        {
            // Arrange
            var user = CreateUser(0);
            var savedUser = CreateUser(ExistingUserId);

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.IsEmailExist(ValidEmail, 0)).ReturnsAsync(false);
            mockUsersRepository.Setup(x => x.Post(user)).ReturnsAsync(savedUser);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            var result = await usersService.Post(user);

            // Assert
            Assert.Equal(savedUser, result);
            mockUsersRepository.Verify(x => x.Post(user), Times.Once);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ThrowsEmailAlreadyExistsException()
        {
            // Arrange
            var user = CreateUser(0);

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.IsEmailExist(ValidEmail, 0)).ReturnsAsync(true);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => usersService.Post(user));
            mockUsersRepository.Verify(x => x.Post(It.IsAny<User>()), Times.Never);
        }

        // Put: the email must be unique, but a user may keep their own email

        [Fact]
        public async Task Put_EmailNotTakenByAnotherUser_UpdatesUser()
        {
            // Arrange
            var userToUpdate = CreateUser(ExistingUserId);

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.IsEmailExist(ValidEmail, ExistingUserId)).ReturnsAsync(false);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act
            await usersService.Put(ExistingUserId, userToUpdate);

            // Assert
            mockUsersRepository.Verify(x => x.Put(ExistingUserId, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_EmailTakenByAnotherUser_ThrowsEmailAlreadyExistsException()
        {
            // Arrange
            var userToUpdate = CreateUser(ExistingUserId);

            var mockUsersRepository = new Mock<IUsersRepository>();
            mockUsersRepository.Setup(x => x.IsEmailExist(ValidEmail, ExistingUserId)).ReturnsAsync(true);

            var usersService = new UsersService(mockUsersRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<EmailAlreadyExistsException>(() => usersService.Put(ExistingUserId, userToUpdate));
            mockUsersRepository.Verify(x => x.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
