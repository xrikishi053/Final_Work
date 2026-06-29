using System;
using System.ComponentModel.DataAnnotations;

namespace Final_Work.Models
{
    public class Order
    {
        [Key]
        public int? OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? ClientID { get; set; }
        public int PickupCode { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
