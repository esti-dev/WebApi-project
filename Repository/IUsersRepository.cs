using Entities;

namespace Repository
{
    public interface IUsersRepository
    {
        Task<User> GetById(int id);
        Task<User> Login(LoginUser loginUser);
        Task<User> Post(User user);
        Task<bool> IsEmailExist(string email, int id=0);
        Task Put(int id, User userToUpdate);
    }
}