using StockControlAPI.Models;
using System.Text.Json.Serialization;

namespace StockControlAPI.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public int Stock { get; set; }
        public string Location { get; set; }

        public int CategoryId { get; set; }

        [JsonIgnore]
        public Category? Category { get; set; }

      
    }
}
