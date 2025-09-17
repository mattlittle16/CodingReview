using System.ComponentModel.DataAnnotations;

namespace CodingTest.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int QuantityRemaining { get; set; }
    }
}
