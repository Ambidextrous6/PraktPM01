using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class PartnerEditWindow : Window
    {
        private DatabaseContext db;
        private Partner editingPartner;

        public PartnerEditWindow(Partner partner)
        {
            InitializeComponent();
            db = new DatabaseContext();

            if (partner != null && partner.ID > 0)
            {
                editingPartner = partner;
                lblTitle.Text = "Редактирование партнера";
                LoadPartnerData();
            }
            else
            {
                editingPartner = new Partner();
                lblTitle.Text = "Добавление партнера";
            }
        }

        private void LoadPartnerData()
        {
            txtName.Text = editingPartner.Name;
            txtINN.Text = editingPartner.INN;
            txtDirector.Text = editingPartner.DirectorName;
            txtPhone.Text = editingPartner.Phone;
            txtEmail.Text = editingPartner.Email;
            txtRating.Text = editingPartner.Rating?.ToString() ?? "";

            foreach (ComboBoxItem item in cmbPartnerType.Items)
            {
                if (item.Tag.ToString() == editingPartner.TypeID.ToString())
                {
                    cmbPartnerType.SelectedItem = item;
                    break;
                }
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название партнера", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string inn = txtINN.Text.Trim();
            if (string.IsNullOrWhiteSpace(inn))
            {
                MessageBox.Show("Введите ИНН", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!Regex.IsMatch(inn, @"^\d{10,12}$"))
            {
                MessageBox.Show("ИНН должен содержать 10-12 цифр", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string phone = txtPhone.Text.Trim();
            if (!string.IsNullOrEmpty(phone))
            {
                string phoneDigits = Regex.Replace(phone, @"[^\d]", "");
                if (phoneDigits.Length < 10)
                {
                    MessageBox.Show("Введите корректный номер телефона (не менее 10 цифр)", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Введите корректный email адрес", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            string ratingText = txtRating.Text.Trim();
            if (!string.IsNullOrEmpty(ratingText))
            {
                if (!decimal.TryParse(ratingText, out decimal rating) || rating < 0 || rating > 10)
                {
                    MessageBox.Show("Рейтинг должен быть числом от 0 до 10", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData()) return;

            ComboBoxItem selectedType = cmbPartnerType.SelectedItem as ComboBoxItem;
            editingPartner.TypeID = int.Parse(selectedType.Tag.ToString());
            editingPartner.PartnerType = selectedType.Content.ToString();
            editingPartner.Name = txtName.Text.Trim();
            editingPartner.INN = txtINN.Text.Trim();
            editingPartner.DirectorName = txtDirector.Text.Trim();
            editingPartner.Phone = txtPhone.Text.Trim();
            editingPartner.Email = txtEmail.Text.Trim();

            if (!string.IsNullOrWhiteSpace(txtRating.Text))
            {
                if (decimal.TryParse(txtRating.Text, out decimal rating))
                {
                    editingPartner.Rating = Math.Min(10, Math.Max(0, rating));
                }
            }

            if (db.SavePartner(editingPartner))
            {
                MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении данных. Возможно, ИНН уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}