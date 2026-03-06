using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;


namespace BookStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly Bookstoredb _context;

        public ProductController(Bookstoredb context)
        {
            _context = context;
        }
       public async Task<IActionResult> Category(string category)
{
    if (string.IsNullOrEmpty(category))
    {
        return NotFound(); // Handle empty category
    }

    var books = await _context.Products
        .Where(p => p.Category == category) // Adjust this line based on your actual category property
        .ToListAsync();

    if (books == null || !books.Any())
    {
        return NotFound(); // Handle no books found
    }

    ViewBag.Category = category; // Pass category name to view
    return View(books); // Return the filtered books to the view
}

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
        
       
            public IActionResult Admin()
            {
                return View();
            }
        


        [HttpPost]
        public async Task<IActionResult> AddBook(Products product, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);
                    product.Image = memoryStream.ToArray();
                }
            }
            else
            {
                product.Image = null; // or handle default image if needed
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Admin", "Product");
        }
        [HttpPost]
        public IActionResult RemoveBook(Products user)
        {


            _context.Products.Remove(user);
            _context.SaveChanges();
            return RedirectToAction("Admin", "Product");

        }[HttpPost]
        public IActionResult UpdateBook(Products user)
        {
            var existingProduct = _context.Products.FirstOrDefault(p => p.Product_Id == user.Product_Id);

            if (existingProduct != null)
            {
                // Update only the fields that are not null or default
                if (!string.IsNullOrEmpty(user.Title))
                    existingProduct.Title = user.Title;

                if (!string.IsNullOrEmpty(user.Author))
                    existingProduct.Author = user.Author;

                // Continue for other fields as needed
                // if (user.OtherProperty != default)
                //     existingProduct.OtherProperty = user.OtherProperty;

                _context.SaveChanges();
            }

            return RedirectToAction("Admin", "Product");
        }

        public async Task<IActionResult> Details(int id) {
            TempData["Message"] = id;
           var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Product_Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateImage(string name, string author, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);

                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.Title == name && p.Author == author);

                    if (product != null)
                    {
                        product.Image = memoryStream.ToArray();
                        _context.Update(product);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        // Handle case where the product is not found
                        ModelState.AddModelError("", "Product not found");
                        return RedirectToAction("Admin", "Product");
                    }
                }
            }

            return RedirectToAction("Index");
        }


    }

}

