using Entities;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Unit
{
    public class UsersRepositoryTests : IDisposable
    {
        private const int ExistingUserId = 1;
        private const int OtherUserId = 2;
        private const int MissingUserId = 99;
        private const string Email = "test@example.com";
        private const string Password = "Str0ng!Passw0rd";

        private readonly storeDBContext context = InMemoryContextFactory.Create();
        private readonly UsersRepository repository;

        public UsersRepositoryTests()
        {
            repository = new UsersRepository(context);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_UserExists_ReturnsUser()
        {
            await SeedUserAsync();

            User result = await repository.GetById(ExistingUserId);

            Assert.Equal(Email, result.Email);
        }

        [Fact]
        public async Task GetById_UserNotFound_ReturnsNull()
        {
            User result = await repository.GetById(MissingUserId);

            Assert.Null(result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_NewUser_SavesAndAssignsId()
        {
            User result = await repository.Post(CreateUser(0));

            Assert.True(result.Id > 0);
            Assert.Single(context.Users);
        }

        // ---------- IsEmailExist ----------

        [Fact]
        public async Task IsEmailExist_EmailUsed_ReturnsTrue()
        {
            await SeedUserAsync();

            bool result = await repository.IsEmailExist(Email);

            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailNotUsed_ReturnsFalse()
        {
            await SeedUserAsync();

            bool result = await repository.IsEmailExist("other@example.com");

            Assert.False(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedBySameUser_ReturnsFalse()
        {
            await SeedUserAsync();

            bool result = await repository.IsEmailExist(Email, ExistingUserId);

            Assert.False(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedByAnotherUser_ReturnsTrue()
        {
            await SeedUserAsync();

            bool result = await repository.IsEmailExist(Email, OtherUserId);

            Assert.True(result);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_CorrectCredentials_ReturnsUser()
        {
            await SeedUserAsync();

            User result = await repository.Login(new LoginUser { Email = Email, Password = Password });

            Assert.Equal(ExistingUserId, result.Id);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            await SeedUserAsync();

            User result = await repository.Login(new LoginUser { Email = Email, Password = "wrong-password" });

            Assert.Null(result);
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            await SeedUserAsync();

            User result = await repository.Login(new LoginUser { Email = "unknown@example.com", Password = Password });

            Assert.Null(result);
        }

        // ---------- Put ----------

        [Fact]
        public async Task Put_ExistingUser_UpdatesFields()
        {
            await SeedUserAsync();
            User userToUpdate = CreateUser(0);
            userToUpdate.FirstName = "Updated";

            await repository.Put(ExistingUserId, userToUpdate);
            context.ChangeTracker.Clear();

            User savedUser = context.Users.Single();
            Assert.Equal(ExistingUserId, savedUser.Id);
            Assert.Equal("Updated", savedUser.FirstName);
        }

        // ---------- helpers ----------

        private async Task SeedUserAsync()
        {
            context.Users.Add(CreateUser(ExistingUserId));
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
        }

        private static User CreateUser(int id) => new()
        {
            Id = id,
            Email = Email,
            FirstName = "Test",
            LastName = "User",
            Password = Password
        };

        public void Dispose() => context.Dispose();
    }
}
