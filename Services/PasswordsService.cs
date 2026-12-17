using Zxcvbn;

namespace Services
{
    public class PasswordsService : IPasswordsService
    {
        private const int MinimumScore = 0;

        public int Post(string password)
        {
            // zxcvbn throws on an empty string, so an empty password gets the lowest score without calling it.
            if (string.IsNullOrEmpty(password))
            {
                return MinimumScore;
            }
            return Core.EvaluatePassword(password).Score;
        }
    }
}
