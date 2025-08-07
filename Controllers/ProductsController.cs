using ClothingECommerce.Data;
using ClothingECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ClothingECommerce.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? categoryId)
        {
            var categories = _context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;

            var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }
            var products = productsQuery.ToList();

            return View(products);
        }
    }
}
