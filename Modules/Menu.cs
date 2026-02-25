using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПО_для_управления_заказами_и_учета_продукции.Modules
{
    public class Menu
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CategoryId { get; set; }    
        public Decimal Price { get; set; }
        public int Cost { get; set; }
        public int Stock {  get; set; }
        public int Portion { get; set; }
    }
}
