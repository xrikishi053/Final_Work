using System.Windows;
using BookStoreClient.Models;

namespace BookStoreClient
{
    public partial class OrderWindow : Window
    {
        public OrderWindow(Books selectedBook)
        {
            InitializeComponent();

            TitleTextBlock.Text = selectedBook.Title;
            AuthorTextBlock.Text = !string.IsNullOrEmpty(selectedBook.Author) ? selectedBook.Author : "Не указан";
            PriceTextBlock.Text = selectedBook.Price?.ToString("N2") ?? "0.00";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
