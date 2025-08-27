using System.Data;
using System.Windows;

namespace StockControlWPF.Views
{
    public partial class PreviewWindow : Window
    {
        public DataTable PreviewTable { get; private set; }

        public bool ImportConfirmed { get; private set; } = false;

        public PreviewWindow(DataTable table)
        {
            InitializeComponent();
            PreviewTable = table;
            PreviewGrid.ItemsSource = PreviewTable.DefaultView;
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            // Eksik alanları kontrol et ve boşsa "-" olarak ayarla
            foreach (DataRow row in PreviewTable.Rows)
            {
                if (!PreviewTable.Columns.Contains("Supplier"))
                    PreviewTable.Columns.Add("Supplier", typeof(string));
                if (!PreviewTable.Columns.Contains("Manufacturer"))
                    PreviewTable.Columns.Add("Manufacturer", typeof(string));

                if (string.IsNullOrWhiteSpace(row["Supplier"]?.ToString()))
                    row["Supplier"] = "-";
                if (string.IsNullOrWhiteSpace(row["Manufacturer"]?.ToString()))
                    row["Manufacturer"] = "-";
            }

            ImportConfirmed = true;
            this.Close();
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ImportConfirmed = false;
            Close();
        }
    }
}
