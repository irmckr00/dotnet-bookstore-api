using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models
{
    public class Bookstoredb : IdentityDbContext<ApplicationUser>
    {
        public Bookstoredb(DbContextOptions<Bookstoredb> options) : base(options) { }

        public DbSet<Products> Products { get; set; }
      
        public DbSet<Cart> Cart { get; set; }
        public DbSet<CartItem> CartItem { get; set; }

    }


    public class ApplicationUser : IdentityUser
    {
        // Additional properties can be added here
    }
}