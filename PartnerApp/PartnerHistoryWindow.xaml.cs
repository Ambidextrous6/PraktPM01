using System.Collections.Generic;
using System.Windows;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class PartnerHistoryWindow : Window
    {
        private DatabaseContext db;
        private Partner partner;

        public PartnerHistoryWindow(Partner partner)
        {
            InitializeComponent();
            db = new DatabaseContext();
            this.partner = partner;

            LoadPartnerInfo();
            LoadSalesHistory();
        }

        private void LoadPartnerInfo()
        {
            string typeName = db.GetPartnerTypeName(partner.TypeID, partner.PartnerType);
            string ratingDisplay = db.GetRatingDisplay(partner.Rating);

            lblPartnerName.Text = $"История продаж: {partner.Name}";
            lblPartnerInfo.Text = $"{typeName} | {partner.INN} | Директор: {partner.DirectorName ?? "не указан"}";

            decimal totalSales = db.GetPartnerTotalSales(partner.ID);
            lblTotalSales.Text = $"💰 Общая сумма продаж: {totalSales:N2} ₽";

            int discount = db.GetPartnerDiscount(partner.Rating);
            lblDiscount.Text = $"🎁 Текущая скидка: {discount}% (на основе рейтинга {ratingDisplay})";
        }

        private void LoadSalesHistory()
        {
            List<SalesHistory> history = db.GetPartnerSalesHistory(partner.ID);

            var displayList = new List<object>();
            foreach (var sale in history)
            {
                string productName = db.GetProductName(sale.ProductID);
                displayList.Add(new
                {
                    sale.ID,
                    sale.Quantity,
                    sale.SaleDate,
                    sale.TotalAmount,
                    ProductName = productName,
                    SaleDateDisplay = sale.SaleDate.HasValue ? sale.SaleDate.Value.ToString("dd.MM.yyyy") : "Дата не указана",
                    TotalAmountDisplay = sale.TotalAmount.HasValue ? $"{sale.TotalAmount.Value:N2} ₽" : "0 ₽"
                });
            }
            historyList.ItemsSource = displayList;
        }
    }
}