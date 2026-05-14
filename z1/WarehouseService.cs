using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace z1
{
    public class WarehouseService
    {
        private readonly DatabaseService _databaseService = new DatabaseService();
        private readonly string _usersFile = "users.json";

        public async Task<ObservableCollection<ProductModel>> LoadProductsAsync()
        {
            return await _databaseService.GetProductsAsync();
        }

        public async Task AddProductAsync(ProductModel product)
        {
            await _databaseService.AddProductAsync(product);
        }

        public async Task UpdateProductAsync(ProductModel product)
        {
            await _databaseService.UpdateProductAsync(product);
        }

        public async Task DeleteProductAsync(int productId)
        {
            await _databaseService.DeleteProductAsync(productId);
        }

        public async Task<ObservableCollection<string>> GetCategoriesAsync()
        {
            return await _databaseService.GetCategoryNamesAsync();
        }

        public async Task<ObservableCollection<UserModel>> LoadUsersAsync()
        {
            if (!System.IO.File.Exists(_usersFile))
            {
                var defaultUsers = new ObservableCollection<UserModel>
                {
                    new UserModel { Id = 1, Username = "admin", PasswordHash = HashPassword("123"), Role = "Admin", FullName = "Администратор" },
                    new UserModel { Id = 2, Username = "worker", PasswordHash = HashPassword("123"), Role = "Worker", FullName = "Работник склада" }
                };
                await SaveUsersAsync(defaultUsers);
                return defaultUsers;
            }

            string json = await System.IO.File.ReadAllTextAsync(_usersFile);
            return System.Text.Json.JsonSerializer.Deserialize<ObservableCollection<UserModel>>(json)
                   ?? new ObservableCollection<UserModel>();
        }

        public async Task SaveUsersAsync(ObservableCollection<UserModel> users)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(users,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_usersFile, json);
        }

        public string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return System.Convert.ToBase64String(bytes);
        }
    }
}