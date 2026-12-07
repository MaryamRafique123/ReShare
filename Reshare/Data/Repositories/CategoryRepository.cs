
using Dapper;
using Microsoft.Data.SqlClient;

namespace Reshare.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<string> GetAllCategories()
        {
            using var connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT DISTINCT Category
                FROM Donations
                WHERE Category IS NOT NULL
                AND LTRIM(RTRIM(Category)) <> ''
                ORDER BY Category";

            return connection.Query<string>(query).ToList();
        }
    }
}
