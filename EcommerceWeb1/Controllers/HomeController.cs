using Microsoft.AspNetCore.Mvc;
using EcommerceWeb1.Data;
using Microsoft.EntityFrameworkCore;
using EcommerceWeb1.Models;

namespace EcommerceWeb1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(new List<Product>());
        }
    }
}