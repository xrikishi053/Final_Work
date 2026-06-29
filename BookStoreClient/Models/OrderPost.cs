using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreClient.Models
{
    public class OrderPost
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime DeliveryDate { get; set; } = DateTime.Now.AddDays(3);

        public int? ClientID { get; set; }

        public int PickupCode { get; set; }

        public string Status { get; set; } = "новый";

        public List<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }

    public class OrderProduct
    {
        public string ProductSKU { get; set; }
        public int Quantity { get; set; }
    }
}
