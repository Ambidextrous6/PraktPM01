using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class ProductionPage : Page
    {
        private DatabaseContext db;

        public ProductionPage(DatabaseContext database)
        {
            InitializeComponent();
            db = database;
            LoadProductions();
        }

        private void LoadProductions()
        {
            var productions = db.GetAllProductions();
            var products = db.GetAllProducts();

            var displayList = new List<object>();
            foreach (var prod in productions)
            {
                var product = products.Find(p => p.ID == prod.ProductID);
                string status = prod.Status ?? "запланировано";

                string statusDisplay = "";
                string statusColor = "";

                if (status == "запланировано") { statusDisplay = "⏳ Запланировано"; statusColor = "#FF9800"; }
                else if (status == "в процессе") { statusDisplay = "🔨 В процессе"; statusColor = "#2196F3"; }
                else if (status == "завершено") { statusDisplay = "✅ Завершено"; statusColor = "#67BA80"; }
                else if (status == "задержано") { statusDisplay = "⚠️ Задержано"; statusColor = "#E74C3C"; }
                else { statusDisplay = status; statusColor = "#999"; }

                displayList.Add(new
                {
                    prod.ID,
                    prod.OrderItemID,
                    prod.ProductID,
                    prod.StartDate,
                    prod.EndDate,
                    prod.Status,
                    ProductName = product != null ? product.Name : "Неизвестный продукт",
                    StatusDisplay = statusDisplay,
                    StatusColor = statusColor,
                    StartDateDisplay = prod.StartDate.HasValue ? prod.StartDate.Value.ToString("dd.MM.yyyy") : "Не указана",
                    EndDateDisplay = prod.EndDate.HasValue ? prod.EndDate.Value.ToString("dd.MM.yyyy") : "Не указана"
                });
            }

            productionList.ItemsSource = displayList;
        }
    }
}