using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using PartnerApp.Data;
using PartnerApp.Models;

namespace PartnerApp
{
    public partial class PartnersPage : Page
    {
        private DatabaseContext db;
        private Partner currentPartner;
        private List<Partner> allPartners;

        public PartnersPage(DatabaseContext database, Partner partner = null)
        {
            try
            {
                InitializeComponent(); // ВАЖНО: должен быть первым!

                db = database;
                currentPartner = partner;

                if (partner != null && btnAddPartner != null)
                    btnAddPartner.Visibility = Visibility.Collapsed;

                LoadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPartners()
        {
            try
            {
                allPartners = db.GetAllPartners();

                if (allPartners == null)
                {
                    allPartners = new List<Partner>();
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                if (partnersList != null)
                    partnersList.ItemsSource = new List<Partner>();
            }
        }

        private void ApplyFilter()
        {
            try
            {
                // Проверка наличия элементов управления
                if (partnersList == null) return;
                if (txtSearch == null) return;
                if (cmbTypeFilter == null) return;

                string searchText = txtSearch.Text?.ToLower() ?? "";

                string selectedType = "Все типы";
                if (cmbTypeFilter.SelectedItem != null)
                {
                    selectedType = (cmbTypeFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все типы";
                }

                if (allPartners == null)
                {
                    partnersList.ItemsSource = new List<Partner>();
                    return;
                }

                var filtered = new List<Partner>();

                foreach (var p in allPartners)
                {
                    if (p == null) continue;

                    // Получаем отображаемое имя типа
                    string typeName;
                    if (!string.IsNullOrEmpty(p.PartnerType))
                        typeName = p.PartnerType.Trim();
                    else if (p.TypeID == 1)
                        typeName = "ЗАО";
                    else if (p.TypeID == 2)
                        typeName = "ООО";
                    else
                        typeName = "ИП";

                    // Проверка типа
                    bool typeMatches = (selectedType == "Все типы" || typeName == selectedType);

                    // Проверка поиска
                    bool searchMatches = string.IsNullOrEmpty(searchText) ||
                        (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                        (p.INN != null && p.INN.Contains(searchText)) ||
                        (p.DirectorName != null && p.DirectorName.ToLower().Contains(searchText));

                    if (typeMatches && searchMatches)
                    {
                        filtered.Add(p);
                    }
                }

                partnersList.ItemsSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                if (partnersList != null)
                    partnersList.ItemsSource = new List<Partner>();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void CmbTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void BtnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var editWindow = new PartnerEditWindow(null);
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                    LoadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                if (button == null) return;

                var partner = button.Tag as Partner;
                if (partner == null) return;

                var editWindow = new PartnerEditWindow(partner);
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                    LoadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnHistoryPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                if (button == null) return;

                var partner = button.Tag as Partner;
                if (partner == null) return;

                var historyWindow = new PartnerHistoryWindow(partner);
                historyWindow.Owner = Window.GetWindow(this);
                historyWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class RatingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
                return "Нет оценки";
            try
            {
                return ((decimal)value).ToString("F2");
            }
            catch
            {
                return "Нет оценки";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}