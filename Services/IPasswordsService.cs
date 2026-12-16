//This using isn't used in this file: you can remove it
using Zxcvbn;

namespace Services
{
    public interface IPasswordsService
    {
        int Post(string password);
    }
}