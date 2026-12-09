
using CustomADODataService.Data;
using CustomADODataService.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace CustomADODataService.Services
{
    public class ProductService : IProductService
    {
        private readonly DatabaseConnection _database;
        private readonly IMemoryCache _cache;

        private const string AllProductsCacheKey = "AllProducts";

        public ProductService(
            DatabaseConnection database,
            IMemoryCache cache)
        {
            _database = database;
            _cache = cache;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            if (_cache.TryGetValue(
                AllProductsCacheKey,
                out List<Product>? cachedProducts))
            {
                return cachedProducts!;
            }

            var products = new List<Product>();

            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            const string query = @"
                SELECT ProductId, ProductName, Category, Price, Stock
                FROM Products";

            await using var command = new SqlCommand(query, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(ReadProduct(reader));
            }

            _cache.Set(
                AllProductsCacheKey,
                products,
                TimeSpan.FromMinutes(5));

            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            const string query = @"
                SELECT ProductId, ProductName, Category, Price, Stock
                FROM Products
                WHERE ProductId = @Id";

            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return ReadProduct(reader);
            }

            return null;
        }

        public async Task<int> AddProductAsync(Product product)
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            const string query = @"
                INSERT INTO Products
                (ProductName, Category, Price, Stock)
                OUTPUT INSERTED.ProductId
                VALUES
                (@Name, @Category, @Price, @Stock)";

            await using var command = new SqlCommand(query, connection);

            AddProductParameters(command, product);

            int newId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            _cache.Remove(AllProductsCacheKey);

            return newId;
        }

        public async Task<bool> UpdateProductAsync(
            int id, Product product)
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            const string query = @"
                UPDATE Products
                SET ProductName = @Name,
                    Category = @Category,
                    Price = @Price,
                    Stock = @Stock
                WHERE ProductId = @Id";

            await using var command = new SqlCommand(query, connection);

            AddProductParameters(command, product);
            command.Parameters.AddWithValue("@Id", id);

            int rows = await command.ExecuteNonQueryAsync();

            _cache.Remove(AllProductsCacheKey);

            return rows > 0;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            const string query =
                "DELETE FROM Products WHERE ProductId = @Id";

            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            int rows = await command.ExecuteNonQueryAsync();

            _cache.Remove(AllProductsCacheKey);

            return rows > 0;
        }

        private static Product ReadProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32(0),
                ProductName = reader.GetString(1),
                Category = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4)
            };
        }

        private static void AddProductParameters(
            SqlCommand command, Product product)
        {
            command.Parameters.AddWithValue(
                "@Name", product.ProductName);

            command.Parameters.AddWithValue(
                "@Category", product.Category);

            command.Parameters.AddWithValue(
                "@Price", product.Price);

            command.Parameters.AddWithValue(
                "@Stock", product.Stock);
        }
    }
}
