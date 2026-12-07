
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace Reshare.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly string _connectionString;

        public Repository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        private string GetTableName()
        {
            if (typeof(T).Name == "Category")
                return "Categories";

            return typeof(T).Name + "s";
        }

        public List<T> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);

            string query = $"SELECT * FROM [{GetTableName()}]";

            return connection.Query<T>(query).ToList();
        }

        public T GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string query =
                $"SELECT * FROM [{GetTableName()}] WHERE Id = @Id";

            return connection.QueryFirstOrDefault<T>(
                query, new { Id = id })!;
        }

        public void Add(T entity)
        {
            using var connection = new SqlConnection(_connectionString);

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != "Id")
                .ToList();

            string columns = string.Join(", ",
                properties.Select(p => $"[{p.Name}]"));

            string parameters = string.Join(", ",
                properties.Select(p => "@" + p.Name));

            string query =
                $"INSERT INTO [{GetTableName()}] ({columns}) VALUES ({parameters})";

            connection.Execute(query, entity);
        }

        public void Update(T entity)
        {
            using var connection = new SqlConnection(_connectionString);

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != "Id")
                .ToList();

            string setClause = string.Join(", ",
                properties.Select(p => $"[{p.Name}] = @{p.Name}"));

            string query =
                $"UPDATE [{GetTableName()}] SET {setClause} WHERE Id = @Id";

            connection.Execute(query, entity);
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string query =
                $"DELETE FROM [{GetTableName()}] WHERE Id = @Id";

            connection.Execute(query, new { Id = id });
        }
    }
}
