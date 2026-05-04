using System;

namespace TestWF.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public int PickupPointId { get; set; }
        public string PickupPointAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string PickupCode { get; set; }
    }
}