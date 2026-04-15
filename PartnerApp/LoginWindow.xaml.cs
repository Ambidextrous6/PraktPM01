using System;
using System.Windows;
using PartnerApp.Data;

namespace PartnerApp
{
    public partial class LoginWindow : Window
    {
        private DatabaseContext db;

        public LoginWindow()
        {
            InitializeComponent();
            db = new DatabaseContext();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            try
            {
                var partner = db.AuthenticatePartner(login, password);
                if (partner != null)
                {
                    MainWindow mainWindow = new MainWindow(partner);
                    mainWindow.Show();
                    Close();
                    return;
                }

                ShowError("Неверный логин или пароль");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visibility = Visibility.Visible;
        }
    }
}