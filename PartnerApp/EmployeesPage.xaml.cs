using System.Windows.Controls;
using PartnerApp.Data;

namespace PartnerApp
{
    public partial class EmployeesPage : Page
    {
        private DatabaseContext db;

        public EmployeesPage(DatabaseContext database)
        {
            InitializeComponent();
            db = database;
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            var employees = db.GetAllEmployees();
            employeesList.ItemsSource = employees;
        }
    }
}