namespace BookStore.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; } // Primary key for the CartItem

        public int CartId { get; set; } // Foreign key for the Cart
        public int ProductId { get; set; } // Foreign key for the Product
        public int Quantity { get; set; } // Quantity of the product in the cart

        public virtual Cart Cart { get; set; } // Navigation property
        public virtual Products Product { get; set; } // Navigation property
    
}
}
