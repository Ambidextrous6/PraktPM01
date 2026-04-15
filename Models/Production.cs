using System;

namespace PartnerApp.Models
{
    public class Production
    {
        public int ID { get; set; }
        public int OrderItemID { get; set; }
        public int ProductID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
    }
}