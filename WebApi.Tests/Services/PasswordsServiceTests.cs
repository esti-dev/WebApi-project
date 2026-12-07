using Services;

namespace WebApi.Tests.Services
{
    public class PasswordsServiceTests
    {
        // Same value as "passwordStrength" in WebApi/appsettings.json.
        private const int MinimumPasswordStrength = 3;

        private readonly PasswordsService service = new();

        // ---------- Post ----------

        [Theory]
        [InlineData("123456")]
        [InlineData("password")]
        [InlineData("qwerty")]
        public void Post_WeakPassword_ReturnsScoreBelowMinimum(string password)
        {
            int score = service.Post(password);

            Assert.True(score < MinimumPasswordStrength, $"Expected a score below {MinimumPasswordStrength}, got {score}.");
        }

        [Theory]
        [InlineData("Xk9#mQ2$vL7!pR4&zW")]
        [InlineData("purple-Tiger-climbs-42-Mountains!")]
        public void Post_StrongPassword_ReturnsScoreAtLeastMinimum(string password)
        {
            int score = service.Post(password);

            Assert.True(score >= MinimumPasswordStrength, $"Expected a score of at least {MinimumPasswordStrength}, got {score}.");
        }
    }
}
