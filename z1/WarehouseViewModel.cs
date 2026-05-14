using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace z1
{
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly WarehouseService _service;
        private UserModel _currentUser;
        private ObservableCollection<ProductModel> _allProducts;
        private ObservableCollection<ProductModel> _filteredProducts;
        private ProductModel _selectedProduct;
        private string _selectedCategory;
        private bool _isLoading;

        public ObservableCollection<string> Categories { get; set; }

        public ObservableCollection<ProductModel> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        public ProductModel SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                // Включаем/выключаем команды при выборе товара
                (DeleteProductCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (SaveChangesCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                (LoadProductsCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string CurrentUserInfo => $"{_currentUser?.FullName} ({_currentUser?.Role})";

        public ICommand LoadProductsCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand SaveChangesCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand RefreshStockCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public WarehouseViewModel(UserModel currentUser)
        {
            _currentUser = currentUser;
            _service = new WarehouseService();

            Categories = new ObservableCollection<string>();
            _allProducts = new ObservableCollection<ProductModel>();
            FilteredProducts = new ObservableCollection<ProductModel>();

            // Инициализация команд
            LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync(), _ => !IsLoading);
            AddProductCommand = new RelayCommand(async _ => await AddProductAsync(), _ => _currentUser?.Role == "Admin");
            SaveChangesCommand = new RelayCommand(async _ => await SaveChangesAsync(), _ => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(async _ => await DeleteProductAsync(), _ => SelectedProduct != null && _currentUser?.Role == "Admin");
            ResetFilterCommand = new RelayCommand(_ => ResetFilter());
            RefreshStockCommand = new RelayCommand(_ => RefreshStock());

            // Загружаем данные
            Task.Run(async () => await LoadProductsAsync());
        }

        private async Task LoadProductsAsync()
        {
            IsLoading = true;
            try
            {
                var dbCategories = await _service.GetCategoriesAsync();
                var products = await _service.LoadProductsAsync();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Categories.Clear();
                    foreach (var cat in dbCategories)
                    {
                        Categories.Add(cat);
                    }

                    _allProducts.Clear();
                    foreach (var product in products)
                    {
                        _allProducts.Add(product);
                    }

                    ApplyFilter();
                    if (_allProducts.Count > 0)
                        SelectedProduct = _allProducts.FirstOrDefault();
                });
            }
            catch (Exception ex)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
                });
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task AddProductAsync()
        {
            try
            {
                var newProduct = new ProductModel
                {
                    Name = "Новый товар",
                    Quantity = 0,
                    Price = 0,
                    Category = Categories.FirstOrDefault() ?? "Электроника"
                };

                await _service.AddProductAsync(newProduct);

                Application.Current.Dispatcher.Invoke(() =>
                {
                    _allProducts.Add(newProduct);
                    ApplyFilter();
                    SelectedProduct = newProduct;
                });

                MessageBox.Show($"Товар добавлен! Теперь отредактируйте поля и нажмите 'Сохранить'", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка");
            }
        }

        private async Task SaveChangesAsync()
        {
            // Сохраняем ссылку на выбранный товар до проверки
            var productToSave = SelectedProduct;

            if (productToSave == null)
            {
                MessageBox.Show("Выберите товар для сохранения", "Внимание");
                return;
            }

            try
            {
                await _service.UpdateProductAsync(productToSave);

                Application.Current.Dispatcher.Invoke(() =>
                {
                    // Обновляем отображение
                    ApplyFilter();
                });

                MessageBox.Show($"Товар \"{productToSave.Name}\" сохранён!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private async Task DeleteProductAsync()
        {
            // Сохраняем ссылку на выбранный товар до проверки
            var productToDelete = SelectedProduct;

            if (productToDelete == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание");
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{productToDelete.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _service.DeleteProductAsync(productToDelete.Id);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _allProducts.Remove(productToDelete);
                        ApplyFilter();
                    });

                    MessageBox.Show("Товар удалён", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }

        private void RefreshStock()
        {
            MessageBox.Show("Остатки обновлены!", "Обновление");
        }

        private void ApplyFilter()
        {
            FilteredProducts.Clear();
            var filtered = string.IsNullOrEmpty(SelectedCategory)
                ? _allProducts
                : new ObservableCollection<ProductModel>(_allProducts.Where(p => p.Category == SelectedCategory));
            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }

        private void ResetFilter()
        {
            SelectedCategory = null;
            ApplyFilter();
        }
    }
}