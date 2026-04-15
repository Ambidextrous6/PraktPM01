using System.Windows;
using System.Windows.Controls;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class MainWindow : Window
    {
        private DatabaseContext db;
        private Partner currentPartner;

        public MainWindow(Partner partner)
        {
            InitializeComponent();
            db = new DatabaseContext();
            currentPartner = partner;

            string partnerType = db.GetPartnerTypeName(partner.TypeID, partner.PartnerType);
            txtUserInfo.Text = $"{partner.Name} ({partnerType})";

            LoadPartnersPage();
        }

        private void LoadPartnersPage()
        {
            PartnersPage partnersPage = new PartnersPage(db, currentPartner);
            MainFrame.Navigate(partnersPage);
        }

        private void BtnPartners_Click(object sender, RoutedEventArgs e)
        {
            LoadPartnersPage();
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            ProductsPage productsPage = new ProductsPage(db);
            MainFrame.Navigate(productsPage);
        }

        private void BtnMaterials_Click(object sender, RoutedEventArgs e)
        {
            MaterialsPage materialsPage = new MaterialsPage(db);
            MainFrame.Navigate(materialsPage);
        }

        private void BtnProduction_Click(object sender, RoutedEventArgs e)
        {
            ProductionPage productionPage = new ProductionPage(db);
            MainFrame.Navigate(productionPage);
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            EmployeesPage employeesPage = new EmployeesPage(db);
            MainFrame.Navigate(employeesPage);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}