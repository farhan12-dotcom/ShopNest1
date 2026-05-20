using EcommerceWeb1.Data;
using EcommerceWeb1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EcommerceWeb1.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ADD TO CART
        public IActionResult Add(int productId)
        {
            var product = _context.Products.Find(productId);

            if (product == null)
                return RedirectToAction("Index", "Home");

            var cart = HttpContext.Session.GetString("Cart");

            List<CartItem> cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<CartItem>>(cart)
                : new List<CartItem>();

            var existingItem = cartItems.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            HttpContext.Session.SetString("Cart",
                JsonConvert.SerializeObject(cartItems));

            return RedirectToAction("Index", "Home");
        }

        // VIEW CART
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetString("Cart");

            List<CartItem> cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<CartItem>>(cart)
                : new List<CartItem>();

            return View(cartItems);
        }

        // REMOVE FROM CART
        public IActionResult Remove(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");

            List<CartItem> cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<CartItem>>(cart)
                : new List<CartItem>();

            var item = cartItems.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
                cartItems.Remove(item);

            HttpContext.Session.SetString("Cart",
                JsonConvert.SerializeObject(cartItems));

            return RedirectToAction("Index");
        }

        public IActionResult Increase(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");

            var cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<CartItem>>(cart)
                : new List<CartItem>();

            var item = cartItems.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
                item.Quantity++;

            HttpContext.Session.SetString("Cart",
                JsonConvert.SerializeObject(cartItems));

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int productId)
        {
            var cart = HttpContext.Session.GetString("Cart");

            var cartItems = cart != null
                ? JsonConvert.DeserializeObject<List<CartItem>>(cart)
                : new List<CartItem>();

            var item = cartItems.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                    cartItems.Remove(item);
            }

            HttpContext.Session.SetString("Cart",
                JsonConvert.SerializeObject(cartItems));

            return RedirectToAction("Index");
        }

        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index");
        }

        // ✅ SIRF LOGIN USER CHECKOUT KAR SAKTA HAI
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (cart == null)
                return RedirectToAction("Index");

            var cartItems = JsonConvert.DeserializeObject<List<CartItem>>(cart);

            var order = new Order
            {
                TotalAmount = cartItems.Sum(x => x.Price * x.Quantity)
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity
                });
            }

            _context.SaveChanges();
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}