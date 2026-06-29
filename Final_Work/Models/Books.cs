using System.ComponentModel.DataAnnotations.Schema;

namespace Final_Work.Models
{
    [Table("Books")]

    public class Books
    {
        public string SKU { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public decimal? Price { get; set; }
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public string? Category { get; set; }
        public int? Discount { get; set; }
        public int? StockQuantity { get; set; }
        public string? Description { get; set; }
        public string? ImageName { get; set; }
    }
}
