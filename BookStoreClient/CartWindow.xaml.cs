using System;
using System.Windows.Controls;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using BookStoreClient.Models;
namespace BookStoreClient
{
    public partial class CartWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5103/api/")
        };

        public CartWindow()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            OrderItemsListBox.ItemsSource = null;
            OrderItemsListBox.ItemsSource = OrderManager.CurrentOrder;
            TotalPriceTextBlock.Text = OrderManager.GetOrderTotal()?.ToString("N2") ?? "0.00";
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is string bookSKU)
            {
                OrderManager.RemoveProduct(bookSKU);
                RefreshCart();

                if (OrderManager.CurrentOrder.Count == 0)
                {
                    MessageBox.Show("Заказ пуст!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
        }

        private int _savedOrderId;
        private DateTime _savedOrderDate;
        private int _savedPickupCode;
        private List<OrderItem> _savedOrderItems = new List<OrderItem>();

        // МЕТОД 1: Кнопка формирования заказа
        private async void SubmitOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrderManager.CurrentOrder.Count == 0)
            {
                MessageBox.Show("Нельзя сформировать пустой заказ!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int newOrderId = 1;
                var responseMax = await _httpClient.GetAsync("Orders/max-id");
                if (responseMax.IsSuccessStatusCode)
                {
                    newOrderId = await responseMax.Content.ReadFromJsonAsync<int>() + 1;
                }

                var newOrderDto = new OrderPost
                {
                    OrderID = newOrderId,
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddDays(3),
                    ClientID = OrderManager.CurrentClientID,
                    PickupCode = new Random().Next(100, 1000),
                    Status = "Новый"
                };

                foreach (var item in OrderManager.CurrentOrder)
                {
                    newOrderDto.OrderProducts.Add(new OrderProduct
                    {
                        ProductSKU = item.Product.SKU,
                        Quantity = item.Quantity
                    });
                }

                var responsePost = await _httpClient.PostAsJsonAsync("Orders", newOrderDto);

                if (responsePost.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Заказ №{newOrderId} успешно сформирован и сохранен в БД!\nТеперь вы можете сохранить талон заказа.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    _savedOrderId = newOrderId;
                    _savedOrderDate = newOrderDto.OrderDate;
                    _savedPickupCode = newOrderDto.PickupCode;

                    _savedOrderItems = OrderManager.CurrentOrder.ToList();

                    SaveTicketButton.IsEnabled = true;

                    SubmitOrderButton.IsEnabled = false;
                }
                else
                {
                    string error = await responsePost.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка сервера: {error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveTicketButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var ticketBuilder = new System.Text.StringBuilder();
                ticketBuilder.AppendLine("========================================");
                ticketBuilder.AppendLine($"       ТАЛОН ЗАКАЗА №{_savedOrderId}");
                ticketBuilder.AppendLine("========================================");
                ticketBuilder.AppendLine($"Дата заказа: {_savedOrderDate:dd.MM.yyyy HH:mm}");
                ticketBuilder.AppendLine($"Код получения: {_savedPickupCode}");
                ticketBuilder.AppendLine("----------------------------------------");
                ticketBuilder.AppendLine("Состав заказа:");

                decimal? totalSum = 0;
                foreach (var item in _savedOrderItems)
                {
                    ticketBuilder.AppendLine($"- {item.Product.Title} | Кол-во: {item.Quantity} шт. | Цена: {item.Product.Price} руб.");
                    totalSum += item.Quantity * item.Product.Price;
                }
                ticketBuilder.AppendLine("----------------------------------------");
                ticketBuilder.AppendLine($"ИТОГО К ОПЛАТЕ: {totalSum} руб.");
                ticketBuilder.AppendLine("========================================");
                ticketBuilder.AppendLine("Спасибо за покупку!");

                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"Талон_Заказа_{_savedOrderId}",
                    DefaultExt = ".txt",
                    Filter = "Текстовые файлы (*.txt)|*.txt"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    System.IO.File.WriteAllText(saveFileDialog.FileName, ticketBuilder.ToString());
                    MessageBox.Show("Талон успешно сохранен на вашем компьютере!", "Файл сохранен", MessageBoxButton.OK, MessageBoxImage.Information);

                    OrderManager.CurrentOrder.Clear();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить файл: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
