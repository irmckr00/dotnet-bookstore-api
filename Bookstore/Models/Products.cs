using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Products
    {
        [Key]
        
        public int Product_Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int Stock { get; set; }
        public byte[]? Image { get; set; }
    }
}
