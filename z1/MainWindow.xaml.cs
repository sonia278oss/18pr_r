using System.Windows;
using System.Windows.Media.Animation;

namespace z1
{
    public partial class MainWindow : Window
    {
        private WarehouseViewModel _viewModel;

        public MainWindow(WarehouseViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Проверяем что DataContext установлен
            if (DataContext == null)
            {
                MessageBox.Show("Ошибка: DataContext не установлен!", "Ошибка");
            }

            var fadeAnimation = Resources["FadeInAnimation"] as Storyboard;
            if (fadeAnimation != null)
            {
                fadeAnimation.Begin(this);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("АРМ склада v5.0\n\n" +
                "Анимации:\n" +
                "- Плавное появление окна\n\n" +
                $"Пользователь: {_viewModel?.CurrentUserInfo}", "О программе");
        }
    }
}