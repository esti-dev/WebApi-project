using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsersRepositoryIntegrationTests : DatabaseTestBase
    {
        private const int NonExistingUserId = 999999;
        private const string UnknownEmail = "invalid@example.com";
        private const string WrongPassword = "wrongPassword";
        private const string UpdatedFirstName = "Updated";

        private readonly storeDBContext _dbContext;
        private readonly UsersRepository _usersRepository;
        private readonly User _seededUser;

        public UsersRepositoryIntegrationTests(DatabaseFixture databaseFixture) : base(databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            _usersRepository = new UsersRepository(_dbContext);
            _seededUser = databaseFixture.SeededUser;
        }

        // Email is unique, so every user a test adds gets its own email.
        private static User CreateUser(string email) => new()
        {
            Email = email,
            Password = DatabaseFixture.SeededPassword,
            FirstName = DatabaseFixture.SeededFirstName,
            LastName = DatabaseFixture.SeededLastName
        };

        // GetById

        [Fact]
        public async Task GetById_ExistingUser_ReturnsUser()
        {
            // Arrange
            var userId = _seededUser.Id;

            // Act
            var result = await _usersRepository.GetById(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(DatabaseFixture.SeededEmail, result.Email);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var userId = NonExistingUserId;

            // Act
            var result = await _usersRepository.GetById(userId);

            // Assert
            Assert.Null(result);
        }

        // Login: email

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var loginUser = new LoginUser { Email = DatabaseFixture.SeededEmail, Password = DatabaseFixture.SeededPassword };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(DatabaseFixture.SeededEmail, result.Email);
            Assert.Equal(DatabaseFixture.SeededPassword, result.Password);
        }

        [Fact]
        public async Task Login_InvalidEmail_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = UnknownEmail, Password = DatabaseFixture.SeededPassword };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Login: password

        [Fact]
        public async Task Login_CorrectPassword_ReturnsSeededUser()
        {
            // Arrange
            var loginUser = new LoginUser { Email = DatabaseFixture.SeededEmail, Password = DatabaseFixture.SeededPassword };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_seededUser.Id, result.Id);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = DatabaseFixture.SeededEmail, Password = WrongPassword };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Login: password case (SQL Server compares text case-insensitively, the repository must not)

        [Fact]
        public async Task Login_PasswordExactCase_ReturnsUser()
        {
            // Arrange
            var loginUser = new LoginUser { Email = DatabaseFixture.SeededEmail, Password = DatabaseFixture.SeededPassword };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task Login_PasswordUpperCase_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = DatabaseFixture.SeededEmail, Password = DatabaseFixture.SeededPassword.ToUpper() };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // IsEmailExist: the unique-email check

        [Fact]
        public async Task IsEmailExist_ExistingEmail_ReturnsTrue()
        {
            // Arrange
            var email = DatabaseFixture.SeededEmail;

            // Act
            var result = await _usersRepository.IsEmailExist(email);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_NewEmail_ReturnsFalse()
        {
            // Arrange
            var email = UnknownEmail;

            // Act
            var result = await _usersRepository.IsEmailExist(email);

            // Assert
            Assert.False(result);
        }

        // IsEmailExist: on update a user may keep their own email

        [Fact]
        public async Task IsEmailExist_EmailOfAnotherUser_ReturnsTrue()
        {
            // Arrange
            var email = DatabaseFixture.SeededEmail;
            var otherUserId = NonExistingUserId;

            // Act
            var result = await _usersRepository.IsEmailExist(email, otherUserId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailOfSameUser_ReturnsFalse()
        {
            // Arrange
            var email = DatabaseFixture.SeededEmail;
            var sameUserId = _seededUser.Id;

            // Act
            var result = await _usersRepository.IsEmailExist(email, sameUserId);

            // Assert
            Assert.False(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidUser_SavesUserToDatabase()
        {
            // Arrange
            var email = "post.valid@example.com";
            var user = CreateUser(email);

            // Act
            var result = await _usersRepository.Post(user);
            _dbContext.ChangeTracker.Clear();

            // Assert
            Assert.NotEqual(0, result.Id);
            var savedUser = await _dbContext.Users.FindAsync(result.Id);
            Assert.NotNull(savedUser);
            Assert.Equal(email, savedUser.Email);
        }

        [Fact]
        public async Task Post_MissingFirstName_ThrowsDbUpdateException()
        {
            // Arrange
            var user = CreateUser("post.missing.name@example.com");
            user.FirstName = null;

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _usersRepository.Post(user));
        }

        // Put

        [Fact]
        public async Task Put_ExistingUser_UpdatesUserInDatabase()
        {
            // Arrange
            var email = "put.valid@example.com";
            var user = CreateUser(email);
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();

            var userToUpdate = CreateUser(email);
            userToUpdate.FirstName = UpdatedFirstName;

            // Act
            await _usersRepository.Put(user.Id, userToUpdate);
            _dbContext.ChangeTracker.Clear();

            // Assert
            var updatedUser = await _dbContext.Users.FindAsync(user.Id);
            Assert.NotNull(updatedUser);
            Assert.Equal(UpdatedFirstName, updatedUser.FirstName);
        }

        [Fact]
        public async Task Put_NonExistingId_ThrowsDbUpdateConcurrencyException()
        {
            // Arrange
            var userToUpdate = CreateUser("put.missing@example.com");

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _usersRepository.Put(NonExistingUserId, userToUpdate));
        }
    }
}
