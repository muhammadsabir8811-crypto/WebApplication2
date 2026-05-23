using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class product
    {
        [Key]
        public int id { get; set; }
        public string Pname { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal price { get; set; } = 0.00m;

        public string color { get; set; } = string.Empty;
    }
}
