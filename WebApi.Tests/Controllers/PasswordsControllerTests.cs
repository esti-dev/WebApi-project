using Microsoft.Extensions.Configuration;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class PasswordsControllerTests
    {
        private const string StrongPassword = "Xk9#mQ2$vL7@pR4!";
        private const string WeakPassword = "123456";
        private const int StrongScore = 4;
        private const int WeakScore = 0;

        private readonly Mock<IPasswordsService> mockPasswordsService = new();
        private readonly PasswordsController passwordsController;

        public PasswordsControllerTests()
        {
            // The controller takes IConfiguration but doesn't use it, so an empty one is enough.
            passwordsController = new PasswordsController(mockPasswordsService.Object, new ConfigurationBuilder().Build());
        }

        // Post

        [Fact]
        public void Post_StrongPassword_ReturnsScoreFromService()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(StrongPassword)).Returns(StrongScore);

            // Act
            var result = passwordsController.Post(StrongPassword);

            // Assert
            Assert.Equal(StrongScore, result.Value);
            mockPasswordsService.Verify(x => x.Post(StrongPassword), Times.Once);
        }

        [Fact]
        public void Post_WeakPassword_ReturnsLowScoreFromService()
        {
            // Arrange: a weak password is not an error here, the controller just returns its low score
            mockPasswordsService.Setup(x => x.Post(WeakPassword)).Returns(WeakScore);

            // Act
            var result = passwordsController.Post(WeakPassword);

            // Assert
            Assert.Equal(WeakScore, result.Value);
        }
    }
}
