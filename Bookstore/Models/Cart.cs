namespace BookStore.Models
{
    public class Cart
    
    {
        public int CartId { get; set; } // Primary key for the Cart

        public string CustomerId { get; set; } // Foreign key for the ApplicationUser

        public virtual ApplicationUser Customer { get; set; } // Navigation property
        public virtual ICollection<CartItem> CartItem { get; set; } // Collection of CartItems
    }

}
