using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class RatingsServiceTests
    {
        private static Rating CreateRating() => new()
        {
            Host = "localhost:5000",
            Method = "GET",
            Path = "/api/Products",
            Referer = "http://localhost:5000/Home.html",
            UserAgent = "Mozilla/5.0",
            RecordDate = new DateTime(2026, 1, 1, 12, 0, 0)
        };

        // Insert

        [Fact]
        public async Task Insert_ValidRating_PassesRatingToRepository()
        {
            // Arrange
            var rating = CreateRating();

            var mockRatingsRepository = new Mock<IRatingsRepository>();
            var ratingsService = new RatingsService(mockRatingsRepository.Object);

            // Act
            await ratingsService.Insert(rating);

            // Assert
            mockRatingsRepository.Verify(x => x.Insert(rating), Times.Once);
        }

        [Fact]
        public async Task Insert_RepositoryFails_ThrowsException()
        {
            // Arrange
            var rating = CreateRating();

            var mockRatingsRepository = new Mock<IRatingsRepository>();
            mockRatingsRepository.Setup(x => x.Insert(rating)).ThrowsAsync(new DbUpdateException());
            var ratingsService = new RatingsService(mockRatingsRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ratingsService.Insert(rating));
        }
    }
}
