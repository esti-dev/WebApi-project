using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(StoreTestDatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsersRepositoryIntegrationTests : DatabaseTestBase
    {
        private const int MissingUserId = 999999;
        private const string Email = "test@example.com";
        private const string Password = "Str0ng!Passw0rd";

        private readonly UsersRepository repository;

        public UsersRepositoryIntegrationTests(StoreTestDatabase database) : base(database)
        {
            repository = new UsersRepository(Context);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_NewUser_SavesToUsersTableWithNewId()
        {
            User result = await repository.Post(CreateUser(Email));
            ClearTracking();

            User savedUser = await Context.Users.SingleAsync(user => user.Id == result.Id);
            Assert.True(result.Id > 0);
            Assert.Equal(Email, savedUser.Email);
        }

        // ---------- IsEmailExist ----------

        [Fact]
        public async Task IsEmailExist_EmailUsedByAnotherUser_ReturnsTrue()
        {
            User existingUser = CreateUser(Email);
            User otherUser = CreateUser("other@example.com");
            await SaveAsync(existingUser, otherUser);

            bool result = await repository.IsEmailExist(Email, otherUser.Id);

            Assert.True(result);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_CorrectCredentials_ReturnsUser()
        {
            User user = CreateUser(Email);
            await SaveAsync(user);
            ClearTracking();

            User result = await repository.Login(new LoginUser { Email = Email, Password = Password });

            Assert.Equal(user.Id, result.Id);
        }

        [Fact]
        public async Task Login_PasswordInDifferentCase_ReturnsNull()
        {
            await SaveAsync(CreateUser(Email));
            ClearTracking();

            User result = await repository.Login(new LoginUser { Email = Email, Password = Password.ToUpperInvariant() });

            Assert.Null(result);
        }

        // ---------- Put ----------

        [Fact]
        public async Task Put_UserDoesNotExist_ThrowsDbUpdateConcurrencyException()
        {
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => repository.Put(MissingUserId, CreateUser(Email)));
        }

        // ---------- helpers ----------

        private static User CreateUser(string email) => new()
        {
            Email = email,
            FirstName = "Test",
            LastName = "User",
            Password = Password
        };
    }
}
