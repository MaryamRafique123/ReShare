
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Reshare.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        // Constructor: Get database connection string
        public UserRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        // Get all registered users
        public List<IdentityUser> GetAllUsers()
        {
            using var connection =
                new SqlConnection(_connectionString);

            string query = "SELECT * FROM AspNetUsers";

            return connection.Query<IdentityUser>(query).ToList();
        }

        // Get a particular user using ID
        public IdentityUser? GetUserById(string id)
        {
            using var connection =
                new SqlConnection(_connectionString);

            string query =
                "SELECT * FROM AspNetUsers WHERE Id = @Id";

            return connection.QueryFirstOrDefault<IdentityUser>(
                query,
                new { Id = id }
            );
        }
    }
}
