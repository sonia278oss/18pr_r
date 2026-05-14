using MySql.Data.MySqlClient;
using System.Collections.ObjectModel;
using System.Data;
using System.Threading.Tasks;

namespace z1
{
    public class DatabaseService
    {
        private readonly string _connectionString = "Server=localhost;Database=warehouse_db;Uid=root;Pwd=;";

        // Получить все товары
        public async Task<ObservableCollection<ProductModel>> GetProductsAsync()
        {
            var products = new ObservableCollection<ProductModel>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"SELECT p.Id, p.Name, p.Quantity, p.Price, p.CategoryId, c.Name as CategoryName 
                            FROM Products p 
                            JOIN Categories c ON p.CategoryId = c.Id
                            ORDER BY p.Id";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var product = new ProductModel
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Quantity = reader.GetInt32("Quantity"),
                    Price = reader.GetDecimal("Price"),
                    CategoryId = reader.GetInt32("CategoryId"),
                    Category = reader.GetString("CategoryName")
                };
                products.Add(product);
            }

            return products;
        }

        // Добавить товар
        public async Task AddProductAsync(ProductModel product)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            int categoryId = await GetCategoryIdByName(product.Category);

            string query = @"INSERT INTO Products (Name, Quantity, Price, CategoryId) 
                            VALUES (@Name, @Quantity, @Price, @CategoryId);
                            SELECT LAST_INSERT_ID();";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@CategoryId", categoryId);

            var newId = await command.ExecuteScalarAsync();
            product.Id = Convert.ToInt32(newId);
            product.CategoryId = categoryId;
        }

        // Обновить товар
        public async Task UpdateProductAsync(ProductModel product)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            int categoryId = await GetCategoryIdByName(product.Category);

            string query = @"UPDATE Products 
                            SET Name = @Name, Quantity = @Quantity, 
                                Price = @Price, CategoryId = @CategoryId 
                            WHERE Id = @Id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", product.Id);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@CategoryId", categoryId);

            await command.ExecuteNonQueryAsync();
        }

        // Удалить товар
        public async Task DeleteProductAsync(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "DELETE FROM Products WHERE Id = @Id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await command.ExecuteNonQueryAsync();
        }

        // Получить список категорий
        public async Task<ObservableCollection<string>> GetCategoryNamesAsync()
        {
            var categories = new ObservableCollection<string>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT Name FROM Categories ORDER BY Id";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                categories.Add(reader.GetString("Name"));
            }

            return categories;
        }

        // Сбросить AUTO_INCREMENT (опционально)
        public async Task ResetAutoIncrementAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "ALTER TABLE Products AUTO_INCREMENT = 1";
            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }

        private async Task<int> GetCategoryIdByName(string categoryName)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT Id FROM Categories WHERE Name = @name";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", categoryName);

            var result = await command.ExecuteScalarAsync();
            if (result != null)
                return Convert.ToInt32(result);

            throw new System.Exception($"Категория '{categoryName}' не найдена");
        }
    }
}