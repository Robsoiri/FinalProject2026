using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Models;

namespace ChudoObuv
{
    public partial class MainWindow : Window
    {
        private bool _isInitialized;

        public MainWindow()
        {
            InitializeComponent();

            UserFullNameTextBlock.Text = AppSession.CurrentUser != null
                ? $"{AppSession.CurrentUser.FullName} ({AppSession.CurrentUser.RoleName})"
                : "Гость";

            FilterPanel.Visibility = AppSession.IsAuthorized
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadCategories();
            _isInitialized = true;
            UpdateCatalog();
        }

        private void LoadCategories()
        {
            List<string> categories = new() { "Все категории" };
            categories.AddRange(MockCatalog.Shoes
                .Select(s => s.CategoryName)
                .Distinct()
                .OrderBy(c => c));

            CategoryComboBox.ItemsSource = categories;
            CategoryComboBox.SelectedIndex = 0;
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (_isInitialized)
            {
                UpdateCatalog();
            }
        }

        private void UpdateCatalog()
        {
            IEnumerable<Shoe> filtered = MockCatalog.Shoes;

            if (AppSession.IsAuthorized)
            {
                string searchText = SearchTextBox.Text.Trim();
                if (!string.IsNullOrEmpty(searchText))
                {
                    filtered = filtered.Where(s =>
                        s.ShoeName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        s.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase));
                }

                if (CategoryComboBox.SelectedItem is string selectedCategory &&
                    selectedCategory != "Все категории")
                {
                    filtered = filtered.Where(s => s.CategoryName == selectedCategory);
                }

                switch (SortComboBox.SelectedIndex)
                {
                    case 1:
                        filtered = filtered.OrderBy(s => s.FinalPrice);
                        break;
                    case 2:
                        filtered = filtered.OrderByDescending(s => s.FinalPrice);
                        break;
                }
            }

            ShoesListBox.ItemsSource = filtered.ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}
