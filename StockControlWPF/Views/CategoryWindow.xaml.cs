using StockControlWPF.Models;
using StockControlWPF.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace StockControlWPF.Views
{
    public partial class CategoryWindow : Window
    {
        public ObservableCollection<Category> Categories { get; set; } = new();
        private readonly ApiService _apiService = new ApiService();

        public CategoryWindow()
        {
            InitializeComponent();
            Loaded += CategoryWindow_Loaded;
        }

        private async void CategoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var categoryList = await _apiService.GetCategoriesAsync();

            Categories.Clear();
            foreach (var cat in categoryList)
                Categories.Add(cat);

            CategoryDataGrid.ItemsSource = Categories;
        }

        private async void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            string name = CategoryNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            var newCategory = await _apiService.AddCategoryAsync(new Category { Name = name });
            if (newCategory != null)
            {
                Categories.Add(newCategory);
                CategoryNameBox.Clear();
            }
            else
            {
                MessageBox.Show("Failed to add category.");
            }
        }

        private void CategoryNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CategoryPlaceholder.Visibility = string.IsNullOrWhiteSpace(CategoryNameBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }



        private async void DeleteSelection_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryDataGrid.SelectedItem is Category selected)
            {
                var success = await _apiService.DeleteCategoryAsync(selected.Id);
                if (success)
                {
                    Categories.Remove(selected);
                }
                else
                {
                    MessageBox.Show("Failed to delete category.");
                }
            }
            else
            {
                MessageBox.Show("Please select a category to delete.");
            }
        }
    }
}
