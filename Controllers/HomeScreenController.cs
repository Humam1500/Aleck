using Aleck.Data;
using Microsoft.AspNetCore.Mvc;
using Aleck.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Aleck.Controllers
{
    public class HomeScreenController : Controller
    {
        private AppDbContext _context;
        private ProductsController _products_operation;
        public HomeScreenController(AppDbContext context, ProductsController products_operation)
        {
            _context = context;
            _products_operation = products_operation;
        }
        /// <summary>
        /// Displays the home screen with products and supports category filtering and pagination
        /// </summary>
        /// <param name="categoryId">Optional: Filter products by category ID</param>
        /// <param name="page">Current page number for pagination (default: 1)</param>
        /// <param name="pageSize">Number of products per page (default: 9)</param>
        public IActionResult homescreen(int? categoryId = null, int page = 1, int pageSize = 9)
        {
            var productsQuery = _context.Products.AsQueryable();

            // Filter by category if a category ID is provided
            if (categoryId.HasValue && categoryId > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }

            // Retrieve all categories from database for the category filter buttons
            var categories = _context.Categories.ToList();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;

            // Calculate pagination: skip products from previous pages and take only the requested page size
            var totalCount = productsQuery.Count();
            var products_list = productsQuery
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Get current user's favorite product IDs (currently hardcoded to user 1, should be replaced with authenticated user)
            var userId = 1; // TODO: replace with actual authenticated user id
            var favIds = _context.Favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();
            ViewBag.FavProductIds = favIds;

            // Set pagination information for the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)System.Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.HasNextPage = page < ViewBag.TotalPages;

            return View(products_list);

        }

        /// <summary>
        /// Adds a product to the current user's favorites list
        /// Prevents duplicate favorites by checking if the product is already favorited
        /// </summary>
        /// <param name="productId">The ID of the product to add to favorites</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToFavorites(int productId)
        {
            var userId = 1; // TODO: replace with actual authenticated user id

            // Check if product is already in favorites to avoid duplicates
            var exists = _context.Favorites.Any(f => f.UserId == userId && f.ProductId == productId);
            if (!exists)
            {
                // Add new favorite entry to the database
                _context.Favorites.Add(new Favorites { UserId = userId, ProductId = productId });
                _context.SaveChanges();
            }
            return RedirectToAction("homescreen");
        }

        /// <summary>
        /// Removes a product from the current user's favorites list
        /// </summary>
        /// <param name="productId">The ID of the product to remove from favorites</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFavorite(int productId)
        {
            var userId = 1; // TODO: replace with actual authenticated user id

            // Find and delete the favorite entry
            var fav = _context.Favorites.FirstOrDefault(f => f.UserId == userId && f.ProductId == productId);
            if (fav != null)
            {
                _context.Favorites.Remove(fav);
                _context.SaveChanges();
            }
            return RedirectToAction("fav_page");
        }

        /// <summary>
        /// Displays the marketplace page with all products available for shopping
        /// Supports category filtering and pagination like the homescreen
        /// </summary>
        /// <param name="categoryId">Optional: Filter products by category ID</param>
        /// <param name="page">Current page number for pagination (default: 1)</param>
        /// <param name="pageSize">Number of products per page (default: 12)</param>
        public IActionResult to_market(int? categoryId = null, int page = 1, int pageSize = 12)
        {
            var productsQuery = _context.Products.AsQueryable();

            // Filter by category if a category ID is provided
            if (categoryId.HasValue && categoryId > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }

            // Retrieve all categories from database for the category filter buttons
            var categories = _context.Categories.ToList();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;

            // Calculate pagination: skip products from previous pages and take only the requested page size
            var totalCount = productsQuery.Count();
            var products_list = productsQuery
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Get current user's favorite product IDs (currently hardcoded to user 1, should be replaced with authenticated user)
            var userId = 1; // TODO: replace with actual authenticated user id
            var favIds = _context.Favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();
            ViewBag.FavProductIds = favIds;

            // Set pagination information for the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)System.Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.HasNextPage = page < ViewBag.TotalPages;

            return View(products_list);
        }

        /// <summary>
        /// Adds a product to the current user's shopping cart
        /// If product already exists in cart, increases the quantity
        /// Returns JSON response with success notification instead of redirecting
        /// </summary>
        /// <param name="productId">The ID of the product to add to cart</param>
        /// <param name="quantity">Quantity to add (default: 1)</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var userId = 1; // TODO: replace with actual authenticated user id

            try
            {
                // Get or create user's cart
                var cart = _context.Carts.Include(c => c.Items).FirstOrDefault(c => c.UserId == userId);

                if (cart == null)
                {
                    // Create new cart if user doesn't have one
                    cart = new Cart { UserId = userId, Items = new List<CartItem>() };
                    _context.Carts.Add(cart);
                    _context.SaveChanges();
                }

                // Check if product is already in cart
                var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == productId);
                var product = _context.Products.FirstOrDefault(p => p.Id == productId);

                if (cartItem != null)
                {
                    // Product already exists in cart, increase quantity
                    cartItem.Quantity += quantity;
                }
                else
                {
                    // Add new product to cart
                    cartItem = new CartItem { CartId = cart.Id, ProductId = productId, Quantity = quantity };
                    cart.Items.Add(cartItem);
                }

                _context.SaveChanges();

                // Return JSON response with success notification message
                return Json(new
                {
                    success = true,
                    message = $"✓ تم إضافة {product?.Name ?? "المنتج"} إلى السلة بنجاح!",
                    cartItemCount = cart.Items.Count,
                    totalQuantity = cart.Items.Sum(ci => ci.Quantity)
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "✗ حدث خطأ عند إضافة المنتج إلى السلة"
                });
            }
        }

        /// <summary>
        /// Displays the shopping cart page with all items in the current user's cart
        /// Includes product details for each cart item
        /// </summary>
        public IActionResult cart_page()
        {
            var userId = 1; // TODO: replace with actual authenticated user id

            // Get user's cart with all items
            var cart = _context.Carts
                .Include(c => c.Items)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                // Return empty list if user has no cart
                return View(new List<CartItem>());
            }

            // Create a dictionary of products for easy access in the view
            var productDict = new Dictionary<int, Product>();
            foreach (var item in cart.Items)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    productDict[item.ProductId] = product;
                }
            }

            // Store product dictionary in ViewBag for access in view
            ViewBag.Products = productDict;

            return View(cart.Items.ToList());
        }

        /// <summary>
        /// Removes a product from the current user's shopping cart
        /// </summary>
        /// <param name="cartItemId">The ID of the cart item to remove</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            // Find and delete the cart item
            var cartItem = _context.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }

            // Redirect back to cart page
            return RedirectToAction("cart_page");
        }

        /// <summary>
        /// Updates the quantity of a product in the shopping cart
        /// </summary>
        /// <param name="cartItemId">The ID of the cart item to update</param>
        /// <param name="quantity">The new quantity (minimum 1)</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCartQuantity(int cartItemId, int quantity)
        {
            if (quantity < 1)
                quantity = 1;

            // Find and update the cart item quantity
            var cartItem = _context.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                _context.SaveChanges();
            }

            // Redirect back to cart page
            return RedirectToAction("cart_page");
        }
        /// <summary>
        /// Displays the favorites page with all products favorited by the current user
        /// </summary>
        public IActionResult fav_page()
        {
            var userId = 1; // TODO: replace with actual authenticated user id

            // Get list of favorite product IDs for the current user
            var favIds = _context.Favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();

            // Retrieve the full product objects for all favorited products
            var products = _context.Products.Where(p => favIds.Contains(p.Id)).ToList();

            return View(products);
        }

        /// <summary>
        /// Displays detailed information about a specific product
        /// </summary>
        /// <param name="id">The ID of the product to display details for</param>
        public IActionResult product_detials(int id)
        {
            // Retrieve the product from the database by ID
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            // Return 404 if product not found
            if (product == null)
            {
                return NotFound();
            }

            // Get current user's favorite product IDs to show if this product is favorited
            var userId = 1; // TODO: replace with actual authenticated user id
            var favIds = _context.Favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();
            ViewBag.IsFavorited = favIds.Contains(id);

            return View(product);
        }

        public IActionResult buy_page()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }


    }
}
