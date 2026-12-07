using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Controllers
{
    public class UsersControllerTests
    {
        private const int MinimumPasswordStrength = 3;
        private const int StrongPasswordScore = 4;
        private const int ExistingUserId = 1;
        private const int MissingUserId = 99;
        private const int RouteUserId = 7;
        private const string Email = "test@example.com";
        private const string FirstName = "Test";
        private const string LastName = "User";
        private const string Password = "Str0ng!Passw0rd";
        private const string DuplicateEmailMessage = "Email already exists";

        private readonly Mock<IUsersService> usersServiceMock = new();
        private readonly Mock<IPasswordsService> passwordsServiceMock = new();
        private readonly UsersController controller;

        public UsersControllerTests()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["passwordStrength"] = MinimumPasswordStrength.ToString()
                })
                .Build();

            controller = new UsersController(
                usersServiceMock.Object,
                configuration,
                NullLogger<UsersController>.Instance,
                MapperFactory.Create(),
                passwordsServiceMock.Object);
        }

        // ---------- GET api/Users/{id} ----------

        [Fact]
        public async Task Get_UserExists_ReturnsUserDto()
        {
            usersServiceMock.Setup(service => service.GetById(ExistingUserId)).ReturnsAsync(CreateUser(ExistingUserId));

            ActionResult<ToUserDTO> result = await controller.Get(ExistingUserId);

            ToUserDTO userDto = Assert.IsType<ToUserDTO>(result.Value);
            Assert.Equal(ExistingUserId, userDto.Id);
            Assert.Equal(Email, userDto.Email);
        }

        [Fact]
        public async Task Get_UserNotFound_ReturnsNoContent()
        {
            usersServiceMock.Setup(service => service.GetById(MissingUserId)).ReturnsAsync((User)null!);

            ActionResult<ToUserDTO> result = await controller.Get(MissingUserId);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- POST api/Users ----------

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task Post_PasswordBelowMinimum_ReturnsBadRequest(int passwordScore)
        {
            SetPasswordScore(passwordScore);

            ActionResult<ToUserDTO> result = await controller.Post(CreateUserDto());

            Assert.IsType<BadRequestObjectResult>(result.Result);
            usersServiceMock.Verify(service => service.Post(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Post_PasswordScoreEqualsMinimum_CreatesUser()
        {
            SetPasswordScore(MinimumPasswordStrength);
            usersServiceMock.Setup(service => service.Post(It.IsAny<User>())).ReturnsAsync(CreateUser(ExistingUserId));

            ActionResult<ToUserDTO> result = await controller.Post(CreateUserDto());

            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task Post_StrongPassword_ReturnsCreatedAtActionWithUser()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Post(It.IsAny<User>())).ReturnsAsync(CreateUser(ExistingUserId));

            ActionResult<ToUserDTO> result = await controller.Post(CreateUserDto());

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(ExistingUserId, created.RouteValues!["Id"]);
            Assert.Equal(ExistingUserId, Assert.IsType<ToUserDTO>(created.Value).Id);
        }

        [Fact]
        public async Task Post_ValidUser_PassesMappedUserToService()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Post(It.IsAny<User>())).ReturnsAsync(CreateUser(ExistingUserId));

            await controller.Post(CreateUserDto());

            usersServiceMock.Verify(service => service.Post(It.Is<User>(user =>
                user.Email == Email &&
                user.FirstName == FirstName &&
                user.LastName == LastName &&
                user.Password == Password)), Times.Once);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ReturnsBadRequestWithMessage()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Post(It.IsAny<User>())).ThrowsAsync(new EmailAlreadyExistsException());

            ActionResult<ToUserDTO> result = await controller.Post(CreateUserDto());

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(DuplicateEmailMessage, badRequest.Value);
        }

        [Fact]
        public async Task Post_UnexpectedError_IsNotTurnedIntoBadRequest()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Post(It.IsAny<User>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Post(CreateUserDto()));
        }

        // ---------- POST api/Users/login ----------

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            usersServiceMock.Setup(service => service.Login(It.IsAny<LoginUser>())).ReturnsAsync(CreateUser(ExistingUserId));

            ActionResult<ToUserDTO> result = await controller.Login(new LoginUserDTO(Email, Password));

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(ExistingUserId, Assert.IsType<ToUserDTO>(ok.Value).Id);
            usersServiceMock.Verify(service => service.Login(It.Is<LoginUser>(credentials =>
                credentials.Email == Email && credentials.Password == Password)), Times.Once);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNoContent()
        {
            usersServiceMock.Setup(service => service.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            ActionResult<ToUserDTO> result = await controller.Login(new LoginUserDTO(Email, "wrong-password"));

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- PUT api/Users/{id} ----------

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task Put_PasswordBelowMinimum_ReturnsBadRequest(int passwordScore)
        {
            SetPasswordScore(passwordScore);

            IActionResult result = await controller.Put(RouteUserId, CreateUserDto());

            Assert.IsType<BadRequestObjectResult>(result);
            usersServiceMock.Verify(service => service.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_StrongPassword_ReturnsOkAndUpdatesUserWithRouteId()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Put(RouteUserId, It.IsAny<User>())).Returns(Task.CompletedTask);

            IActionResult result = await controller.Put(RouteUserId, CreateUserDto());

            Assert.IsType<OkResult>(result);
            usersServiceMock.Verify(service => service.Put(RouteUserId, It.Is<User>(user => user.Email == Email)), Times.Once);
        }

        [Fact]
        public async Task Put_EmailAlreadyExists_ReturnsBadRequestWithMessage()
        {
            SetPasswordScore(StrongPasswordScore);
            usersServiceMock.Setup(service => service.Put(RouteUserId, It.IsAny<User>())).ThrowsAsync(new EmailAlreadyExistsException());

            IActionResult result = await controller.Put(RouteUserId, CreateUserDto());

            BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(DuplicateEmailMessage, badRequest.Value);
        }

        // ---------- helpers ----------

        private void SetPasswordScore(int score) =>
            passwordsServiceMock.Setup(service => service.Post(It.IsAny<string>())).Returns(score);

        private static FromUserDTO CreateUserDto() => new(Email, FirstName, LastName, Password);

        private static User CreateUser(int id) => new()
        {
            Id = id,
            Email = Email,
            FirstName = FirstName,
            LastName = LastName,
            Password = Password
        };
    }
}
