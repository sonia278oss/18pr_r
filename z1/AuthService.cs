using System.Linq;
using System.Threading.Tasks;

namespace z1
{
    public class AuthService
    {
        private readonly DatabaseService _db = new DatabaseService();
        public UserModel CurrentUser { get; private set; }

        public async Task<bool> LoginAsync(string username, string password)
        {
            // Простая проверка (можно расширить для работы с БД)
            if (username == "admin" && password == "123")
            {
                CurrentUser = new UserModel
                {
                    Id = 1,
                    Username = "admin",
                    Role = "Admin",
                    FullName = "Администратор"
                };
                return true;
            }

            if (username == "worker" && password == "123")
            {
                CurrentUser = new UserModel
                {
                    Id = 2,
                    Username = "worker",
                    Role = "Worker",
                    FullName = "Работник склада"
                };
                return true;
            }

            return false;
        }

        public void Logout() => CurrentUser = null;
    }
}