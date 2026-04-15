using System;

namespace PartnerApp.Models
{
    public class MaterialStock
    {
        public int MaterialID { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? MinQuantity { get; set; }
    }
}