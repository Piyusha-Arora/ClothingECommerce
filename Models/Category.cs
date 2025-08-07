using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClothingECommerce.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!; // Non-nullable, as it's required

        public string? Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
