using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using BookStoreClient.Models;

namespace BookStoreClient
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient = new();
        private List<Books> _allBooks = new();

        public string UserRole { get; set; } = "Гость";

        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
        }

        private async void LoadBooks()
        {
            try
            {
                string apiUrl = "http://localhost:5103/api/books";
                HttpResponseMessage response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    _allBooks = JsonSerializer.Deserialize<List<Books>>(jsonResponse, options) ?? new List<Books>();

                    FillManufacturerFilter();

                    ApplyFilters();
                }
                else
                {
                    MessageBox.Show("Не удалось загрузить данные.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FillManufacturerFilter()
        {
            if (ManufacturerComboBox == null || _allBooks == null) return;

            var manufacturers = _allBooks
                .Select(b => b.Publisher)
                .Where(p => !string.IsNullOrEmpty(p))
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            manufacturers.Insert(0, "Все производители");

            ManufacturerComboBox.ItemsSource = manufacturers;
            ManufacturerComboBox.SelectedIndex = 0; 
        }

        private void ApplyFilters()
        {
            if (BooksListBox == null  || SortCriterionComboBox == null  || SortDirectionComboBox == null ||
                SearchTextBox == null  || ManufacturerComboBox == null  || CountTextBlock == null || _allBooks == null) return;

            var filtered = _allBooks.AsEnumerable();

            string searchText = SearchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(b => b.Title != null && b.Title.ToLower().Contains(searchText));
            }

            if (ManufacturerComboBox.SelectedIndex > 0)
            {
                string selectedManufacturer = ManufacturerComboBox.SelectedItem.ToString();
                filtered = filtered.Where(b => b.Publisher == selectedManufacturer);
            }

            bool isAscending = SortDirectionComboBox.SelectedIndex == 0;
            if (SortCriterionComboBox.SelectedIndex == 1)
            {
                filtered = isAscending ? filtered.OrderBy(b => b.Price) : filtered.OrderByDescending(b => b.Price);
            }
            else if (SortCriterionComboBox.SelectedIndex == 2)
            {
                filtered = isAscending ? filtered.OrderBy(b => b.Title) : filtered.OrderByDescending(b => b.Title);
            }

            var resultList = filtered.ToList();

            CountTextBlock.Text = $" Выведено: {resultList.Count} из {_allBooks.Count}";

            BooksListBox.ItemsSource = resultList;
        }

        private void FilterChanged(object sender, EventArgs e) => ApplyFilters();

        private void LoginMenuButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow(this);
            loginWindow.Owner = this;
            loginWindow.ShowDialog();
        }

        private void AdminOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Переход к окну работы с заказами для роли: {UserRole}", "Раздел управления", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void EnableAdminFeatures(string role)
        {
            UserRole = role;
            LoginMenuButton.Content = "Выйти";

            if (role == "Администратор" || role == "Менеджер")
            {
                AdminOrdersButton.Visibility = Visibility.Visible;
            }
        }

        private void UpdateOrderButtonState()
        {
            int totalItems = OrderManager.GetTotalItemsCount();

            if (totalItems > 0)
            {
                ViewOrderButton.Content = $"🛒 Просмотр заказа ({totalItems})";
                ViewOrderButton.Visibility = Visibility.Visible;
            }
            else
            {
                ViewOrderButton.Visibility = Visibility.Collapsed;
            }
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.DataContext is Books selectedBook)
            {
                OrderManager.AddProduct(selectedBook);
                UpdateOrderButtonState();
                MessageBox.Show($"Товар '{selectedBook.Title}' добавлен в заказ!", "Добавление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ViewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            CartWindow cartWindow = new CartWindow();
            cartWindow.Owner = this;
            cartWindow.ShowDialog();

            UpdateOrderButtonState();
        }
    }
}