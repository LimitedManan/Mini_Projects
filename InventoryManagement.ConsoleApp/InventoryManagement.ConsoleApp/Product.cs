using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Text.Json;

namespace InventoryManagement.ConsoleApp
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
