using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class ProductsPage : Page
    {
        private DatabaseContext db;
        private List<Product> allProducts;

        public ProductsPage(DatabaseContext database)
        {
            InitializeComponent();
            db = database;
            LoadProducts();
        }

        private void LoadProducts()
        {
            allProducts = db.GetAllProducts();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string searchText = txtSearch.Text?.ToLower() ?? "";

            var filtered = allProducts.Where(p =>
                string.IsNullOrEmpty(searchText) ||
                (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                (p.Article != null && p.Article.ToLower().Contains(searchText))
            ).ToList();

            productsList.ItemsSource = filtered;
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilter();
        }
    }
}