using System;

namespace PartnerApp.Models
{
    public class SalesHistory
    {
        public int ID { get; set; }
        public int PartnerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public DateTime? SaleDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}