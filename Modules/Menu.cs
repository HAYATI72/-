using System;

namespace ПО_для_управления_заказами_и_учета_продукции.Modules
{
    public class Menu
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Stock { get; set; }
        public int Portion { get; set; }
    }
}
