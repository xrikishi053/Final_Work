using System.Collections.Generic;
using System.Linq;
using BookStoreClient.Models;

namespace BookStoreClient
{
    public class OrderItem
    {
        public Books? Product { get; set; }
        public int Quantity { get; set; }
        public decimal? TotalPrice => Product.Price * Quantity;
    }

    public static class OrderManager
    {
        public static List<OrderItem> CurrentOrder { get; set; } = new();
        public static int? CurrentClientID { get; set; } = null;
        public static string CurrentClientFIO { get; set; } = "Гость";

        public static void AddProduct(Books book)
        {
            var existingItem = CurrentOrder.FirstOrDefault(item => item.Product.SKU == book.SKU);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                CurrentOrder.Add(new OrderItem { Product = book, Quantity = 1 });
            }
        }

        public static void RemoveProduct(string bookSKU)
        {
            var existingItem = CurrentOrder.FirstOrDefault(item => item.Product.SKU == bookSKU);
            if (existingItem != null)
            {
                CurrentOrder.Remove(existingItem);
            }
        }

        public static decimal? GetOrderTotal() => CurrentOrder.Sum(item => item.TotalPrice);
        public static int GetTotalItemsCount() => CurrentOrder.Sum(item => item.Quantity);
    }
}
