
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Reshare.Models;
using ReShare.Models;

namespace Reshare.Data.Repositories
{
    public class DonationRepository : IDonationRepository
    {
        private readonly string _connectionString;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "AllDonations";

        public DonationRepository(
            IConfiguration configuration,
            IMemoryCache cache)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;

            _cache = cache;
        }

        public List<Donation> GetAll()
        {
            if (_cache.TryGetValue(CacheKey, out List<Donation>? donations))
            {
                return donations!;
            }

            using var connection = new SqlConnection(_connectionString);

            string query = "SELECT * FROM Donations";

            donations = connection.Query<Donation>(query).ToList();

            var options = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30));

            _cache.Set(CacheKey, donations, options);

            return donations;
        }

        public Donation GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string query = "SELECT * FROM Donations WHERE Id = @Id";

            return connection.QueryFirstOrDefault<Donation>(
                query, new { Id = id })!;
        }

        public void Add(Donation donation)
        {
            using var connection = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Donations
                (Title, Category, Description, Condition, Location)
                VALUES
                (@Title, @Category, @Description, @Condition, @Location)";

            connection.Execute(query, donation);

            _cache.Remove(CacheKey);
        }

        public void Update(Donation donation)
        {
            using var connection = new SqlConnection(_connectionString);

            string query = @"UPDATE Donations SET
                Title = @Title,
                Category = @Category,
                Description = @Description,
                Condition = @Condition,
                Location = @Location
                WHERE Id = @Id";

            connection.Execute(query, donation);

            _cache.Remove(CacheKey);
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string query = "DELETE FROM Donations WHERE Id = @Id";

            connection.Execute(query, new { Id = id });

            _cache.Remove(CacheKey);
        }
    }
}
