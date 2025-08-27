using StockControlWPF.Models;
using StockControlWPF.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace StockControlWPF.Views
{
    public partial class ItemDetailWindow : Window
    {
        private readonly ApiService _apiService = new ApiService("https://localhost:7219");
        public ObservableCollection<Category> Categories { get; set; } = new();
        private Item CurrentItem;

        public ItemDetailWindow(Item item)
        {
            InitializeComponent();
            CurrentItem = item;
            Loaded += async (s, e) => await LoadCategoriesAndSetData(item);
        }

        private async Task LoadCategoriesAndSetData(Item item)
        {
            var categories = await _apiService.GetCategoriesAsync();
            Categories.Clear();
            foreach (var c in categories)
                Categories.Add(c);

            CategoryEditBox.ItemsSource = Categories;
            CategoryEditBox.DisplayMemberPath = "Name";
            CategoryEditBox.SelectedValuePath = "Id";

            CategoryTextBlock.Text = Categories.FirstOrDefault(c => c.Id == item.CategoryId)?.Name ?? "Unknown";
            CategoryEditBox.SelectedValue = item.CategoryId;

            ItemNameTextBlock.Text = item.Name;
            ItemCodeTextBlock.Text = item.Code;
            ManufacturerTextBlock.Text = item.Manufacturer;
            SupplierTextBlock.Text = item.Supplier;
            StockTextBlock.Text = item.Stock.ToString();
            LocationTextBlock.Text = item.Location;
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            CategoryTextBlock.Visibility = Visibility.Collapsed;
            CategoryEditBox.Visibility = Visibility.Visible;
        }

        private void EditItemName_Click(object sender, RoutedEventArgs e)
        {
            ItemNameTextBlock.Visibility = Visibility.Collapsed;
            ItemNameEditBox.Text = ItemNameTextBlock.Text;
            ItemNameEditBox.Visibility = Visibility.Visible;
        }

        private void EditItemCode_Click(object sender, RoutedEventArgs e)
        {
            ItemCodeTextBlock.Visibility = Visibility.Collapsed;
            ItemCodeEditBox.Text = ItemCodeTextBlock.Text;
            ItemCodeEditBox.Visibility = Visibility.Visible;
        }

        private void EditManufacturer_Click(object sender, RoutedEventArgs e)
        {
            ManufacturerTextBlock.Visibility = Visibility.Collapsed;
            ManufacturerEditBox.Text = ManufacturerTextBlock.Text;
            ManufacturerEditBox.Visibility = Visibility.Visible;
        }

        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            SupplierTextBlock.Visibility = Visibility.Collapsed;
            SupplierEditBox.Text = SupplierTextBlock.Text;
            SupplierEditBox.Visibility = Visibility.Visible;
        }

        private void EditStock_Click(object sender, RoutedEventArgs e)
        {
            StockTextBlock.Visibility = Visibility.Collapsed;
            StockEditBox.Text = StockTextBlock.Text;
            StockEditBox.Visibility = Visibility.Visible;
        }

        private void EditLocation_Click(object sender, RoutedEventArgs e)
        {
            LocationTextBlock.Visibility = Visibility.Collapsed;
            LocationEditBox.Text = LocationTextBlock.Text;
            LocationEditBox.Visibility = Visibility.Visible;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedCategoryId = (int?)CategoryEditBox.SelectedValue ?? CurrentItem.CategoryId;

            if (StockEditBox.Visibility == Visibility.Visible)
            {
                if (!int.TryParse(StockEditBox.Text, out int stock))
                {
                    MessageBox.Show("Stock must be a valid number.");
                    return;
                }
                CurrentItem.Stock = stock;
            }

            CurrentItem.CategoryId = selectedCategoryId;
            CurrentItem.Name = ItemNameEditBox.Visibility == Visibility.Visible ? ItemNameEditBox.Text.Trim() : CurrentItem.Name;
            CurrentItem.Code = ItemCodeEditBox.Visibility == Visibility.Visible ? ItemCodeEditBox.Text.Trim() : CurrentItem.Code;
            CurrentItem.Manufacturer = ManufacturerEditBox.Visibility == Visibility.Visible ? ManufacturerEditBox.Text.Trim() : CurrentItem.Manufacturer;
            CurrentItem.Supplier = SupplierEditBox.Visibility == Visibility.Visible ? SupplierEditBox.Text.Trim() : CurrentItem.Supplier;
            CurrentItem.Location = LocationEditBox.Visibility == Visibility.Visible ? LocationEditBox.Text.Trim() : CurrentItem.Location;

            bool success = await _apiService.UpdateItemAsync(CurrentItem);
            if (success)
            {
                MessageBox.Show("Item updated successfully.");

                CategoryTextBlock.Text = Categories.FirstOrDefault(c => c.Id == CurrentItem.CategoryId)?.Name ?? "Unknown";
                ItemNameTextBlock.Text = CurrentItem.Name;
                ItemCodeTextBlock.Text = CurrentItem.Code;
                ManufacturerTextBlock.Text = CurrentItem.Manufacturer;
                SupplierTextBlock.Text = CurrentItem.Supplier;
                StockTextBlock.Text = CurrentItem.Stock.ToString();
                LocationTextBlock.Text = CurrentItem.Location;

                // Collapse all edit boxes
                CategoryTextBlock.Visibility = Visibility.Visible;
                CategoryEditBox.Visibility = Visibility.Collapsed;

                ItemNameTextBlock.Visibility = Visibility.Visible;
                ItemNameEditBox.Visibility = Visibility.Collapsed;

                ItemCodeTextBlock.Visibility = Visibility.Visible;
                ItemCodeEditBox.Visibility = Visibility.Collapsed;

                ManufacturerTextBlock.Visibility = Visibility.Visible;
                ManufacturerEditBox.Visibility = Visibility.Collapsed;

                SupplierTextBlock.Visibility = Visibility.Visible;
                SupplierEditBox.Visibility = Visibility.Collapsed;

                StockTextBlock.Visibility = Visibility.Visible;
                StockEditBox.Visibility = Visibility.Collapsed;

                LocationTextBlock.Visibility = Visibility.Visible;
                LocationEditBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                MessageBox.Show("Failed to update item.");
            }
        }

        private void AddStock_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(StockChangeBox.Text, out int addAmount))
            {
                CurrentItem.Stock += addAmount;
                StockTextBlock.Text = CurrentItem.Stock.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid number to add.");
            }
        }

        private void RemoveStock_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(StockChangeBox.Text, out int removeAmount))
            {
                if (removeAmount > CurrentItem.Stock)
                {
                    MessageBox.Show("Cannot remove more than current stock.");
                    return;
                }

                CurrentItem.Stock -= removeAmount;
                StockTextBlock.Text = CurrentItem.Stock.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid number to remove.");
            }
        }
    }
}
