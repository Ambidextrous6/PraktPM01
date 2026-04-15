using System;

namespace PartnerApp.Models
{
    public class Product
    {
        public int ID { get; set; }
        public int TypeID { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public decimal MinPrice { get; set; }
        public int? ProductionHours { get; set; }
        public decimal? CostPrice { get; set; }
        public string ProductType { get; set; }
        public int? Material { get; set; }
    }
}