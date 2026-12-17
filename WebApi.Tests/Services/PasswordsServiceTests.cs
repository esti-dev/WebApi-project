using Services;

namespace WebApi.Tests.Services
{
    public class PasswordsServiceTests
    {
        // UsersController rejects passwords below this score
        private const int MinimumPasswordStrength = 3;
        private const int MaximumScore = 4;
        private const int MinimumScore = 0;

        private readonly PasswordsService passwordsService = new();

        // Strength

        [Theory]
        [InlineData("Xk9#mQ2$vL7@pR4!")]
        [InlineData("correct-Horse-battery-Staple-42")]
        [InlineData("T7#qLz!9wPm$2vRx")]
        public void Post_StrongPassword_ReturnsAtLeastMinimumScore(string strongPassword)
        {
            // Act
            var result = passwordsService.Post(strongPassword);

            // Assert
            Assert.True(result >= MinimumPasswordStrength, $"Expected at least {MinimumPasswordStrength}, got {result}");
        }

        [Theory]
        [InlineData("123456")]
        [InlineData("password")]
        [InlineData("qwerty")]
        public void Post_WeakPassword_ReturnsScoreBelowMinimum(string weakPassword)
        {
            // Act
            var result = passwordsService.Post(weakPassword);

            // Assert
            Assert.True(result < MinimumPasswordStrength, $"Expected below {MinimumPasswordStrength}, got {result}");
        }

        // Edges of the scale

        [Fact]
        public void Post_VeryStrongPassword_ReturnsMaximumScore()
        {
            // Arrange
            var veryStrongPassword = "uJ7#kq9$Lm2!xV8@zR4&tW6^";

            // Act
            var result = passwordsService.Post(veryStrongPassword);

            // Assert
            Assert.Equal(MaximumScore, result);
        }

        [Fact]
        public void Post_EmptyPassword_ReturnsZero()
        {
            // Arrange
            var emptyPassword = "";

            // Act
            var result = passwordsService.Post(emptyPassword);

            // Assert
            Assert.Equal(MinimumScore, result);
        }
    }
}
