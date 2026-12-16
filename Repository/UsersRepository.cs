//This using isn't used in this file: you can remove it
using System.Reflection.Metadata;
//This using isn't used in this file: you can remove it
using System.Reflection.PortableExecutable;
//This using isn't used in this file: you can remove it
using System.Text.Json;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class UsersRepository : IUsersRepository
    {
        storeDBContext storeDBContext;

        public UsersRepository(storeDBContext storeDBContext)
        {
            this.storeDBContext = storeDBContext;
        }
  
        public async Task<User> GetById(int id)
        {
            return await storeDBContext.Users.FindAsync(id);
        }

        public async Task<User> Post(User user)
        {
            await storeDBContext.Users.AddAsync(user);
            await storeDBContext.SaveChangesAsync();
            return user;
        }

        public async Task<bool> IsEmailExist(string email, int id=0)
        {
            return await storeDBContext.Users.AnyAsync(user => user.Email == email && user.Id!=id);
        }

        public async Task<User> Login(LoginUser loginUser)
        {
            // SQL Server compares text without case, so the password is compared here, in C#, where case matters.
            User? user = await storeDBContext.Users.FirstOrDefaultAsync(user => user.Email == loginUser.Email);
            return user != null && string.Equals(user.Password, loginUser.Password, StringComparison.Ordinal)
                ? user
                : null;
        }

        public async Task Put(int id, User userToUpdate)
        { 
            userToUpdate.Id = id;
            storeDBContext.Users.Update(userToUpdate);
            await storeDBContext.SaveChangesAsync();
        }
    }
}
