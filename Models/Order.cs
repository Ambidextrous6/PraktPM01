using System;

namespace PartnerApp.Models
{
    public class Order
    {
        public int ID { get; set; }
        public int PartnerID { get; set; }
        public int ManagerID { get; set; }
        public string Status { get; set; }
        public DateTime? PrepaymentDate { get; set; }
        public DateTime? FullPaymentDate { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}