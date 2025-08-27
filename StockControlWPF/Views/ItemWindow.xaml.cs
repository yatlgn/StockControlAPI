using StockControlWPF.Models;
using StockControlWPF.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace StockControlWPF.Views
{
    public partial class ItemWindow : Window
    {
        private readonly ApiService _apiService = new ApiService("https://localhost:7219"); // Backend adresi

        public ObservableCollection<Item> Items { get; set; } = new();
        public ObservableCollection<Category> Categories { get; set; } = new();

        public ItemWindow()
        {
            InitializeComponent();
            Loaded += ItemWindow_Loaded;
            ItemDataGrid.ItemsSource = Items;
            CategoryComboBox.ItemsSource = Categories;
        }

        private async void ItemWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCategories();
            await LoadItems();
        }

        private async Task LoadCategories()
        {
            var cats = await _apiService.GetCategoriesAsync();
            Categories.Clear();
            foreach (var c in cats)
                Categories.Add(c);
        }

        private async Task LoadItems()
        {
            var items = await _apiService.GetItemsAsync();
            var categories = Categories.Any()
            ? Categories.ToList()
    :       await _apiService.GetCategoriesAsync();


            Items.Clear();

            foreach (var i in items)
            {
                i.Category ??= new Category();
                i.Category.Name = categories.FirstOrDefault(c => c.Id == i.CategoryId)?.Name ?? "Unknown";
                Items.Add(i);
            }
        }


        private async void AddItem_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ItemNameBox.Text) || string.IsNullOrWhiteSpace(ItemCodeBox.Text))
            {
                MessageBox.Show("Item Name and Code are required.");
                return;
            }

            if (!int.TryParse(StockBox.Text, out int stock))
            {
                MessageBox.Show("Stock must be a valid number.");
                return;
            }

            int selectedCategoryId = (int)CategoryComboBox.SelectedValue;

            var newItem = new Item
            {
                Name = ItemNameBox.Text.Trim(),
                Code = ItemCodeBox.Text.Trim(),
                Manufacturer = ManufacturerBox.Text.Trim(),
                Supplier = SupplierBox.Text.Trim(),
                Stock = stock,
                Location = LocationBox.Text.Trim(),
                CategoryId = selectedCategoryId
            };

            var addedItem = await _apiService.AddItemAsync(newItem);

            if (addedItem != null)
            {
                addedItem.Category = new Category
                {
                    Id = selectedCategoryId,
                    Name = Categories.FirstOrDefault(c => c.Id == selectedCategoryId)?.Name ?? "Unknown"
                };

                Items.Add(addedItem);
                MessageBox.Show("Item added succesfully");
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to add item.");
            }
        }

        private void ClearForm()
        {
            CategoryComboBox.SelectedIndex = -1;
            ItemNameBox.Clear();
            ItemCodeBox.Clear();
            LocationBox.Clear();
            StockBox.Clear();
            SupplierBox.Clear();
            ManufacturerBox.Clear();
        }

        private async void DeleteSelection_Click(object sender, RoutedEventArgs e)
        {
            if (ItemDataGrid.SelectedItem is Item selected)
            {
                var success = await _apiService.DeleteItemAsync(selected.Id);
                if (success)
                {
                    Items.Remove(selected);
                    MessageBox.Show("Item deleted succesfully");
                }
                else
                {
                    MessageBox.Show("Failed to delete item.");
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete.");
            }
        }
    }
}
