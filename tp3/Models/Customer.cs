using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp2526.Models
{
    public class Customer
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Range(0, 100, ErrorMessage = "Le taux de remise doit être entre 0 et 100")]
        public int DiscountRate { get; set; }
    }
}