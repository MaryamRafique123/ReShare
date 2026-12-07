
using Microsoft.AspNetCore.Identity;

namespace Reshare.Data.Repositories
{
    public interface IUserRepository
    {
        // Get all registered users
        List<IdentityUser> GetAllUsers();

        // Get one user using their ID
        IdentityUser? GetUserById(string id);
    }
}

