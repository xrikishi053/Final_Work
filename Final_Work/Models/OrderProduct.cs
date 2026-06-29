using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_Work.Models
{
    public class OrderProduct
    {
        [Key]
        public int? OrderID { get; set; }

        [Column("SKU")]
        public string ProductSKU { get; set; }
        public int Quantity { get; set; }
    }
}