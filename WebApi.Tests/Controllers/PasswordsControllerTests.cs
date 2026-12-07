using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class PasswordsControllerTests
    {
        private const string Password = "any-password";

        private readonly Mock<IPasswordsService> passwordsServiceMock = new();
        private readonly PasswordsController controller;

        public PasswordsControllerTests()
        {
            IConfiguration configuration = new ConfigurationBuilder().Build();
            controller = new PasswordsController(passwordsServiceMock.Object, configuration);
        }

        // ---------- POST api/Passwords ----------

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void Post_AnyPassword_ReturnsScoreFromService(int expectedScore)
        {
            passwordsServiceMock.Setup(service => service.Post(Password)).Returns(expectedScore);

            ActionResult<int> result = controller.Post(Password);

            Assert.Equal(expectedScore, result.Value);
            passwordsServiceMock.Verify(service => service.Post(Password), Times.Once);
        }
    }
}
