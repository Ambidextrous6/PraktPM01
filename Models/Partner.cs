using System;

namespace PartnerApp.Models
{
    public class Partner
    {
        public int ID { get; set; }
        public int TypeID { get; set; }
        public string Name { get; set; }
        public string INN { get; set; }
        public string DirectorName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal? Rating { get; set; }
        public string PartnerType { get; set; }
        public string Password { get; set; }
    }
}