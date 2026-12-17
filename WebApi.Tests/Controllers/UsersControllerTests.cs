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
        private const int ExistingUserId = 1;
        private const int NonExistingUserId = 99;
        private const int MinimumPasswordStrength = 3;
        private const int WeakPasswordStrength = 2;
        private const string ValidEmail = "test@example.com";
        private const string ValidPassword = "Password";
        private const string WrongPassword = "wrongPassword";
        private const string FirstName = "Esti";
        private const string LastName = "Cohen";
        private const string WeakPasswordMessage = "not a strong password";
        private const string EmailExistsMessage = "Email already exists";

        private readonly Mock<IUsersService> mockUsersService = new();
        private readonly Mock<IPasswordsService> mockPasswordsService = new();
        private readonly UsersController usersController;

        public UsersControllerTests()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["passwordStrength"] = MinimumPasswordStrength.ToString() })
                .Build();

            usersController = new UsersController(
                mockUsersService.Object,
                configuration,
                NullLogger<UsersController>.Instance,
                MapperFactory.Create(),
                mockPasswordsService.Object);
        }

        private static User CreateUser(int id) =>
            new() { Id = id, FirstName = FirstName, LastName = LastName, Email = ValidEmail, Password = ValidPassword };

        private static FromUserDTO CreateFromUserDto() => new(ValidEmail, FirstName, LastName, ValidPassword);

        // Get

        [Fact]
        public async Task Get_ExistingId_ReturnsUserDto()
        {
            // Arrange
            mockUsersService.Setup(x => x.GetById(ExistingUserId)).ReturnsAsync(CreateUser(ExistingUserId));

            // Act
            var result = await usersController.Get(ExistingUserId);

            // Assert
            Assert.Equal(new ToUserDTO(ValidEmail, FirstName, LastName, ExistingUserId), result.Value);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNoContent()
        {
            // Arrange
            mockUsersService.Setup(x => x.GetById(NonExistingUserId)).ReturnsAsync((User)null!);

            // Act
            var result = await usersController.Get(NonExistingUserId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUserDto()
        {
            // Arrange
            var loginUserDto = new LoginUserDTO(ValidEmail, ValidPassword);
            mockUsersService
                .Setup(x => x.Login(It.Is<LoginUser>(loginUser => loginUser.Email == ValidEmail && loginUser.Password == ValidPassword)))
                .ReturnsAsync(CreateUser(ExistingUserId));

            // Act
            var result = await usersController.Login(loginUserDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new ToUserDTO(ValidEmail, FirstName, LastName, ExistingUserId), okResult.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNoContent()
        {
            // Arrange
            var loginUserDto = new LoginUserDTO(ValidEmail, WrongPassword);
            mockUsersService.Setup(x => x.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            // Act
            var result = await usersController.Login(loginUserDto);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Post: password strength

        [Fact]
        public async Task Post_PasswordAtMinimumStrength_ReturnsCreated()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);
            mockUsersService.Setup(x => x.Post(It.IsAny<User>())).ReturnsAsync(CreateUser(ExistingUserId));

            // Act
            var result = await usersController.Post(CreateFromUserDto());

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequest()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(WeakPasswordStrength);

            // Act
            var result = await usersController.Post(CreateFromUserDto());

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(WeakPasswordMessage, badRequestResult.Value);
            mockUsersService.Verify(x => x.Post(It.IsAny<User>()), Times.Never);
        }

        // Post: unique email

        [Fact]
        public async Task Post_NewEmail_ReturnsCreatedAtActionWithUserDto()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);
            mockUsersService
                .Setup(x => x.Post(It.Is<User>(user => user.Email == ValidEmail && user.FirstName == FirstName)))
                .ReturnsAsync(CreateUser(ExistingUserId));

            // Act
            var result = await usersController.Post(CreateFromUserDto());

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            Assert.Equal(ExistingUserId, createdResult.RouteValues!["Id"]);
            Assert.Equal(new ToUserDTO(ValidEmail, FirstName, LastName, ExistingUserId), createdResult.Value);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ReturnsBadRequest()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);
            mockUsersService.Setup(x => x.Post(It.IsAny<User>())).ThrowsAsync(new EmailAlreadyExistsException());

            // Act
            var result = await usersController.Post(CreateFromUserDto());

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(EmailExistsMessage, badRequestResult.Value);
        }

        // Put: password strength

        [Fact]
        public async Task Put_PasswordAtMinimumStrength_ReturnsOk()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);

            // Act
            var result = await usersController.Put(ExistingUserId, CreateFromUserDto());

            // Assert
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequest()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(WeakPasswordStrength);

            // Act
            var result = await usersController.Put(ExistingUserId, CreateFromUserDto());

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(WeakPasswordMessage, badRequestResult.Value);
            mockUsersService.Verify(x => x.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        // Put: unique email

        [Fact]
        public async Task Put_EmailNotTaken_CallsServiceWithRouteId()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);

            // Act
            await usersController.Put(ExistingUserId, CreateFromUserDto());

            // Assert
            mockUsersService.Verify(
                x => x.Put(ExistingUserId, It.Is<User>(user => user.Email == ValidEmail && user.FirstName == FirstName)),
                Times.Once);
        }

        [Fact]
        public async Task Put_EmailTakenByAnotherUser_ReturnsBadRequest()
        {
            // Arrange
            mockPasswordsService.Setup(x => x.Post(ValidPassword)).Returns(MinimumPasswordStrength);
            mockUsersService.Setup(x => x.Put(ExistingUserId, It.IsAny<User>())).ThrowsAsync(new EmailAlreadyExistsException());

            // Act
            var result = await usersController.Put(ExistingUserId, CreateFromUserDto());

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(EmailExistsMessage, badRequestResult.Value);
        }
    }
}
