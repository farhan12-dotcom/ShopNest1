using EcommerceWeb1.Data;
using EcommerceWeb1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceWeb1.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReviewController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(int productId, int rating, string? comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Ek user ek product pe sirf ek review
            var existing = _context.Reviews
                .FirstOrDefault(r => r.ProductId == productId && r.UserId == user.Id);

            if (existing != null)
            {
                existing.Rating = rating;
                existing.Comment = comment;
                existing.CreatedAt = DateTime.Now;
            }
            else
            {
                _context.Reviews.Add(new Review
                {
                    ProductId = productId,
                    UserId = user.Id,
                    UserEmail = user.Email ?? "User",
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Detail", "Products", new { id = productId });
        }
    }
}
