using System;

namespace PartnerApp.Models
{
    public class Material
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int? SupplierID { get; set; }
        public string Unit { get; set; }
        public decimal? Cost { get; set; }
    }
}