using System;

namespace ПО_для_управления_заказами_и_учета_продукции.Modules
{
    public class Client
    {
        public int ClientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime Registration_Date { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
