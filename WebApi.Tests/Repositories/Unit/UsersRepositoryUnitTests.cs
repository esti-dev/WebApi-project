using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class UsersRepositoryUnitTests
    {
        private const int ExistingUserId = 1;
        private const int OtherUserId = 2;
        private const int NonExistingUserId = 99;
        private const string ValidEmail = "test@example.com";
        private const string OtherEmail = "other@example.com";
        private const string UnknownEmail = "invalid@example.com";
        private const string ValidPassword = "Password";
        private const string WrongPassword = "wrongPassword";

        private static User CreateUser(int id, string email, string password) =>
            new() { Id = id, FirstName = "Esti", LastName = "Cohen", Email = email, Password = password };

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockUsers = new Mock<DbSet<User>>();
            mockUsers.Setup(users => users.FindAsync(ExistingUserId)).ReturnsAsync(user);
            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).Returns(mockUsers.Object);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.GetById(ExistingUserId);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockUsers = new Mock<DbSet<User>>();
            mockUsers.Setup(users => users.FindAsync(ExistingUserId)).ReturnsAsync(user);
            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).Returns(mockUsers.Object);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.GetById(NonExistingUserId);

            // Assert
            Assert.Null(result);
        }

        // Login: credentials

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Login(new LoginUser { Email = ValidEmail, Password = ValidPassword });

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task Login_InvalidEmail_ReturnsNull()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Login(new LoginUser { Email = UnknownEmail, Password = ValidPassword });

            // Assert
            Assert.Null(result);
        }

        // Login: password

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Login(new LoginUser { Email = ValidEmail, Password = WrongPassword });

            // Assert
            Assert.Null(result);
        }

        // Login: password case

        [Fact]
        public async Task Login_PasswordExactCase_ReturnsUser()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Login(new LoginUser { Email = ValidEmail, Password = ValidPassword });

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task Login_PasswordDifferentCase_ReturnsNull()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Login(new LoginUser { Email = ValidEmail, Password = ValidPassword.ToLower() });

            // Assert
            Assert.Null(result);
        }

        // IsEmailExist: email

        [Fact]
        public async Task IsEmailExist_EmailExists_ReturnsTrue()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.IsEmailExist(ValidEmail);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailNotExists_ReturnsFalse()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.IsEmailExist(UnknownEmail);

            // Assert
            Assert.False(result);
        }

        // IsEmailExist: the user's own id is excluded (update scenario)

        [Fact]
        public async Task IsEmailExist_EmailOfAnotherUser_ReturnsTrue()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.IsEmailExist(ValidEmail, OtherUserId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailOfSameUser_ReturnsFalse()
        {
            // Arrange
            var user = CreateUser(ExistingUserId, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            var users = new List<User>() { user };
            mockContext.Setup(x => x.Users).ReturnsDbSet(users);

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.IsEmailExist(ValidEmail, ExistingUserId);

            // Assert
            Assert.False(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidUser_AddsUserAndSavesChanges()
        {
            // Arrange
            var user = CreateUser(0, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User>());

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            var result = await usersRepository.Post(user);

            // Assert
            Assert.Equal(user, result);
            Mock.Get(mockContext.Object.Users).Verify(users => users.AddAsync(user, It.IsAny<CancellationToken>()), Times.Once);
            mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Post_SaveChangesFails_ThrowsDbUpdateException()
        {
            // Arrange
            var user = CreateUser(0, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User>());
            mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => usersRepository.Post(user));
        }

        // Put

        [Fact]
        public async Task Put_ValidUser_SetsIdFromRouteAndSaves()
        {
            // Arrange
            var userToUpdate = CreateUser(0, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User>());

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act
            await usersRepository.Put(ExistingUserId, userToUpdate);

            // Assert
            Mock.Get(mockContext.Object.Users).Verify(users => users.Update(It.Is<User>(user => user.Id == ExistingUserId)), Times.Once);
            mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Put_SaveChangesFails_ThrowsDbUpdateException()
        {
            // Arrange
            var userToUpdate = CreateUser(0, ValidEmail, ValidPassword);

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Users).ReturnsDbSet(new List<User>());
            mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            var usersRepository = new UsersRepository(mockContext.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => usersRepository.Put(ExistingUserId, userToUpdate));
        }
    }
}
