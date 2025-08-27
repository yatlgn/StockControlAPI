using Microsoft.Win32;
using StockControlWPF.Models;
using StockControlWPF.Services;
using StockControlWPF.Views;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace StockControlWPF
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;
        public ObservableCollection<Item> Items { get; set; } = new();

        private ObservableCollection<Item> AllItems = new();

        public MainWindow()
        {
            InitializeComponent();
            _apiService = new ApiService("https://localhost:7219");
            ItemDataGrid.ItemsSource = Items;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadItemsFromApi();
        }

        private async Task LoadItemsFromApi()
        {
            try
            {
                var items = await _apiService.GetItemsAsync();
                var categories = await _apiService.GetCategoriesAsync();

                Items.Clear();
                AllItems.Clear();

                foreach (var item in items)
                {
                    item.Category ??= new Category();
                    item.Category.Name = categories.FirstOrDefault(c => c.Id == item.CategoryId)?.Name ?? "Unknown";

                    Items.Add(item);
                    AllItems.Add(item);
                }
            }
            catch
            {
                MessageBox.Show("Error while fetching items from API.");
            }
        }

        private async void DetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Item item)
            {
                var detailWindow = new ItemDetailWindow(item);
                detailWindow.ShowDialog();
                await _apiService.UpdateItemAsync(item.Id, item);

                await LoadItemsFromApi();
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text.ToLower();
            var filtered = string.IsNullOrWhiteSpace(query)
                ? Items
                : new ObservableCollection<Item>(Items.Where(i =>
                    (i.Name?.ToLower()?.Contains(query) ?? false) ||
                    (i.Code?.ToLower()?.Contains(query) ?? false)));

            ItemDataGrid.ItemsSource = filtered;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ItemDataGrid.ItemsSource = AllItems;
            }
            else
            {
                var filtered = AllItems.Where(item =>
                    (item.Name?.ToLower().Contains(searchText) ?? false) ||
                    (item.Code?.ToLower().Contains(searchText) ?? false) ||
                    (item.Category?.Name?.ToLower().Contains(searchText) ?? false)).ToList();

                ItemDataGrid.ItemsSource = filtered;
            }
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            if (ItemDataGrid.Items.Count == 0)
            {
                MessageBox.Show("There is no data to export.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = "StockExport.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                StringBuilder csvContent = new StringBuilder();
                csvContent.AppendLine("Category;Item Name;Item Code;Location;Stock");

                foreach (var item in ItemDataGrid.Items)
                {
                    if (item is Item i)
                    {
                        var line = string.Format("{0};{1};{2};{3};{4}",
                            i.Category?.Name ?? "",
                            i.Name,
                            i.Code,
                            i.Location,
                            i.Stock);
                        csvContent.AppendLine(line);
                    }
                }

                try
                {
                    File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                    MessageBox.Show("Export successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show("File write error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private async void ImportFromExcel_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                Title = "Select CSV file to preview"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var lines = File.ReadAllLines(openFileDialog.FileName, Encoding.UTF8);

                    if (lines.Length <= 1)
                    {
                        MessageBox.Show("File is empty or only contains headers.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                
                    System.Data.DataTable table = new System.Data.DataTable();

                    var headers = lines[0].Split(';');
                    foreach (var header in headers)
                        table.Columns.Add(header);

                    foreach (var line in lines.Skip(1))
                    {
                        var row = table.NewRow();
                        var values = line.Split(';');
                        for (int i = 0; i < headers.Length && i < values.Length; i++)
                            row[i] = values[i];
                        table.Rows.Add(row);
                    }

                    var preview = new PreviewWindow(table);
                    preview.ShowDialog();

                    if (preview.ImportConfirmed)
                    {
                        var importedItems = new ObservableCollection<Item>();
                        foreach (System.Data.DataRow dr in table.Rows)
                        {
                            string categoryName = dr["Category"].ToString();

                            var existingCategory = await _apiService.GetCategoryByNameAsync(categoryName);
                            if (existingCategory == null)
                            {
                                existingCategory = await _apiService.AddCategoryAsync(new Category { Name = categoryName });
                            }

                            string code = dr["Item Code"].ToString();

                            // Önceden var mı kontrol et
                            bool exists = await _apiService.ItemExistsAsync(code, existingCategory.Id);
                            if (exists)
                                continue; // atla

                            importedItems.Add(new Item
                            {
                                CategoryId = existingCategory.Id,
                                Name = dr["Item Name"].ToString(),
                                Code = code,
                                Location = dr["Location"].ToString(),
                                Stock = int.TryParse(dr["Stock"].ToString(), out int stock) ? stock : 0,
                                Supplier = dr.Table.Columns.Contains("Supplier") ? dr["Supplier"].ToString() : "-",
                                Manufacturer = dr.Table.Columns.Contains("Manufacturer") ? dr["Manufacturer"].ToString() : "-"
                            });
                        }




                        foreach (var item in importedItems)
                        {
                            await _apiService.AddItemAsync(item);
                        }

                        
                        await LoadItemsFromApi();

                        MessageBox.Show("Import successful and saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (IOException ex)
                {
                    MessageBox.Show("File read error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }





        private async void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var catWindow = new CategoryWindow();
            catWindow.ShowDialog();
            await LoadItemsFromApi(); // Refresh after adding
        }

        private async void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var itemWindow = new ItemWindow();
            itemWindow.ShowDialog();
            await LoadItemsFromApi(); // Refresh after adding
        }
    }
}
