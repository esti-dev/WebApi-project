using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class RatingsRepositoryUnitTests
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
        public async Task Insert_ValidRating_AddsAndSavesChanges()
        {
            // Arrange
            var rating = CreateRating();

            var mockContext = new Mock<storeDBContext>();
            var ratingsRepository = new RatingsRepository(mockContext.Object);

            // Act
            await ratingsRepository.Insert(rating);

            // Assert
            mockContext.Verify(x => x.AddAsync(rating, It.IsAny<CancellationToken>()), Times.Once);
            mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Insert_SaveChangesFails_ThrowsDbUpdateException()
        {
            // Arrange
            var rating = CreateRating();

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());
            var ratingsRepository = new RatingsRepository(mockContext.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ratingsRepository.Insert(rating));
        }
    }
}
