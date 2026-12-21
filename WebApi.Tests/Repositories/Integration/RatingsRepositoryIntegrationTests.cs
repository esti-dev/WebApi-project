using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class RatingsRepositoryIntegrationTests : DatabaseTestBase
    {
        // The path column holds 50 characters
        private const int PathColumnLength = 50;
        private const string Method = "GET";
        private const string Path = "/api/Products";

        private readonly storeDBContext _dbContext;
        private readonly RatingsRepository _ratingsRepository;

        public RatingsRepositoryIntegrationTests(DatabaseFixture databaseFixture) : base(databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            _ratingsRepository = new RatingsRepository(_dbContext);
        }

        private static Rating CreateRating(string path) => new()
        {
            Host = "localhost:5000",
            Method = Method,
            Path = path,
            Referer = "http://localhost:5000/Home.html",
            UserAgent = "Mozilla/5.0",
            RecordDate = new DateTime(2026, 1, 1, 12, 0, 0)
        };

        // Insert

        [Fact]
        public async Task Insert_ValidRating_SavesRatingToDatabase()
        {
            // Arrange
            var rating = CreateRating(Path);

            // Act
            await _ratingsRepository.Insert(rating);
            _dbContext.ChangeTracker.Clear();

            // Assert
            var savedRating = await _dbContext.Set<Rating>().FindAsync(rating.Id);
            Assert.NotNull(savedRating);
            Assert.Equal(Path, savedRating.Path);
            // The method column is fixed-length, so SQL pads "GET" with spaces
            Assert.Equal(Method, savedRating.Method.Trim());
        }

        [Fact]
        public async Task Insert_PathLongerThanColumn_ThrowsDbUpdateException()
        {
            // Arrange
            var longPath = "/api/" + new string('a', PathColumnLength);
            var rating = CreateRating(longPath);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ratingsRepository.Insert(rating));
        }
    }
}
