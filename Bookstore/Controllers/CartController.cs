using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using BookStore.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class CartController : Controller
{
    private readonly Bookstoredb _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(Bookstoredb context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private async Task<Cart> GetCartAsync(string userId)
    {
        return await _context.Cart
                         .Include(c => c.CartItem) // Optional: Include related CartItems
                         .FirstOrDefaultAsync(c => c.CustomerId == userId);

    }

   
    public async Task<IActionResult> AddToCart(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cart = await GetCartAsync(userId);
        if (cart == null)
        {
            cart = new Cart { CustomerId = userId };
            _context.Cart.Add(cart);
            await _context.SaveChangesAsync();
        }

        var existingCartItem = cart.CartItem.FirstOrDefault(ci => ci.ProductId == id);
        if (existingCartItem != null)
        {
            existingCartItem.Quantity += 1;
        }
        else
        {
            var newCartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = id,
                Quantity = 1
            };
            cart.CartItem.Add(newCartItem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Cart");
    }

    [HttpGet]
    public async Task<IActionResult> ViewCart()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cart = await GetCartAsync(userId);
        if (cart == null)
        {
            return View("EmptyCart");
        }

        return View(cart);
    }
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);// Log or display this value
                                                  // Fetch the cart including cart items and related products
        var cart = await _context.Cart
            .Include(c => c.CartItem)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == userId);

        if (cart == null)
        {
            // Handle the case where the cart is not found
            return NotFound(); // or Redirect to a page with an error message
        }

        // Pass the cart object to the view
        return View(cart);
    }

    public async Task<IActionResult> Purchase()
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Retrieve the cart for the current user
        var cart = await _context.Cart
            .Include(c => c.CartItem)
            .FirstOrDefaultAsync(c => c.CustomerId == userId);

        if (cart == null)
        {
            return RedirectToAction("Index"); // or show a message that cart is empty
        }

        // Remove the cart items from the database
        _context.CartItem.RemoveRange(cart.CartItem);

        // Remove the cart itself from the database
        _context.Cart.Remove(cart);

        // Save changes to the database
        await _context.SaveChangesAsync();

        // Redirect to a confirmation page or back to the cart index
        return RedirectToAction("Index");
    }

}
