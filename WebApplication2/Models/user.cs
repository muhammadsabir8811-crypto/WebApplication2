using System.ComponentModel.DataAnnotations;
namespace WebApplication2.Models
{
    public class user
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string pass { get; set; } = string.Empty;

    }
}
