using System;
using System.Collections.Generic;

namespace Final_Work.Models 
{
    public class OrderPost
    {
        public int? OrderID { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime DeliveryDate { get; set; } = DateTime.Now.AddDays(3);

        public int? ClientID { get; set; }

        public int PickupCode { get; set; }

        public string Status { get; set; } = "Новый";

        public List<OrderProduct> OrderProducts { get; set; } = new();
    }
}
