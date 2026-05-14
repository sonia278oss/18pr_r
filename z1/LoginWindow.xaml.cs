using System.Threading.Tasks;
using System.Windows;

namespace z1
{
    public partial class LoginWindow : Window
    {
        private AuthService _auth = new AuthService();

        public LoginWindow()
        {
            InitializeComponent();
            btnLogin.Click += async (s, e) => await LoginAsync();
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrEmpty(tbUsername.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            btnLogin.IsEnabled = false;
            btnLogin.Content = "Вход...";

            bool success = await _auth.LoginAsync(tbUsername.Text, pbPassword.Password);

            btnLogin.IsEnabled = true;
            btnLogin.Content = "Войти";

            if (success)
            {
                var warehouseVm = new WarehouseViewModel(_auth.CurrentUser);
                var mainWindow = new MainWindow(warehouseVm);
                mainWindow.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}