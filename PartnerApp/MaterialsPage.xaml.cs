using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class MaterialsPage : Page
    {
        private DatabaseContext db;
        private List<object> allItems;

        public MaterialsPage(DatabaseContext database)
        {
            InitializeComponent();
            db = database;
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            var stocks = db.GetMaterialStocks();
            var materials = db.GetAllMaterials();

            var combined = new List<object>();

            foreach (var stock in stocks)
            {
                var material = materials.Find(m => m.ID == stock.MaterialID);
                if (material != null)
                {
                    decimal? quantity = stock.Quantity ?? 0;
                    decimal? minQuantity = stock.MinQuantity ?? 0;
                    bool isLowStock = quantity < minQuantity;

                    combined.Add(new
                    {
                        MaterialID = stock.MaterialID,
                        Quantity = quantity,
                        MinQuantity = minQuantity,
                        MaterialName = material.Name ?? "Неизвестный материал",
                        Unit = material.Unit ?? "шт",
                        IsLowStock = isLowStock,
                        StockStatus = isLowStock ? "⚠️ Низкий остаток" : "✅ В наличии",
                        StockColor = isLowStock ? "#E74C3C" : "#67BA80"
                    });
                }
            }

            allItems = combined;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string searchText = txtSearch.Text?.ToLower() ?? "";

            var filtered = allItems.Where(i =>
            {
                var name = i.GetType().GetProperty("MaterialName")?.GetValue(i)?.ToString() ?? "";
                return string.IsNullOrEmpty(searchText) || name.ToLower().Contains(searchText);
            }).ToList();

            materialsList.ItemsSource = filtered;
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilter();
        }
    }
}