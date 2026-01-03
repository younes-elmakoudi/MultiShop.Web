using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiShop.Web.Data;
using MultiShop.Web.Models;

namespace MultiShop.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ========================
        // DASHBOARD PRINCIPAL
        // ========================
        public async Task<IActionResult> Index()
        {
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.CategoryCount = await _context.Categories.CountAsync();
            ViewBag.OrderCount = await _context.Orders.CountAsync();
            ViewBag.UserCount = _userManager.Users.Count();

            // Commandes récentes
            ViewBag.RecentOrders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // ========================
        // GESTION DES PRODUITS
        // ========================
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            try
            {
                // ✅ Supprimer les validations de navigation
                ModelState.Remove("Category");
                ModelState.Remove("Variants");
                ModelState.Remove("Reviews");
                ModelState.Remove("OrderItems");
                ModelState.Remove("CartItems");

                if (ModelState.IsValid)
                {
                    // ✅ Remplir les champs automatiquement
                    product.CreatedAt = DateTime.UtcNow;
                    product.IsActive = true;
                    product.IsFeatured = false;

                    // Image par défaut si vide
                    if (string.IsNullOrEmpty(product.ImageUrls))
                    {
                        product.ImageUrls = "https://via.placeholder.com/400";
                    }

                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Produit créé avec succès !";
                    return RedirectToAction("Products");
                }

                // Debug : Afficher les erreurs détaillées
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();

                TempData["Error"] = "Erreurs : " + string.Join(" | ", errors);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception : {ex.Message}";
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(product);
        }

        // ✅ LIGNE 103 SUPPRIMÉE - [HttpPost] orphelin retiré

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Produit introuvable";
                return RedirectToAction("Products");
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product)
        {
            try
            {
                var existingProduct = await _context.Products.FindAsync(product.Id);
                if (existingProduct == null)
                {
                    TempData["Error"] = "Produit introuvable";
                    return RedirectToAction("Products");
                }

                // Mettre à jour les propriétés
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.ImageUrls = product.ImageUrls;
                existingProduct.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Produit modifié avec succès !";
                return RedirectToAction("Products");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur : {ex.Message}";
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(product);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produit supprimé avec succès !";
            }
            else
            {
                TempData["Error"] = "Produit introuvable";
            }
            return RedirectToAction("Products");
        }

        // ========================
        // GESTION DES CATÉGORIES
        // ========================
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Catégorie créée avec succès !";
            }
            else
            {
                TempData["Error"] = "Erreur lors de la création";
            }
            return RedirectToAction("Categories");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category category)
        {
            if (id != category.Id)
            {
                TempData["Error"] = "ID invalide";
                return RedirectToAction("Categories");
            }

            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Catégorie modifiée avec succès !";
            }
            else
            {
                TempData["Error"] = "Erreur lors de la modification";
            }
            return RedirectToAction("Categories");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                if (category.Products != null && category.Products.Count > 0)
                {
                    TempData["Error"] = "Impossible de supprimer une catégorie contenant des produits";
                }
                else
                {
                    _context.Categories.Remove(category);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Catégorie supprimée avec succès !";
                }
            }
            else
            {
                TempData["Error"] = "Catégorie introuvable";
            }
            return RedirectToAction("Categories");
        }

        // ========================
        // GESTION DES COMMANDES
        // ========================
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Statut de la commande #{id} mis à jour : {status}";
            }
            else
            {
                TempData["Error"] = "Commande introuvable";
            }
            return RedirectToAction("Orders");
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(order.UserId);

            return Json(new
            {
                orderId = order.Id,
                orderDate = order.OrderDate,
                totalAmount = order.TotalAmount,
                status = order.Status ?? "Pending",
                user = new
                {
                    email = user?.Email ?? "N/A",
                    name = user?.UserName ?? "N/A"
                },
                orderItems = order.OrderItems.Select(oi => new
                {
                    quantity = oi.Quantity,
                    price = oi.Product?.Price ?? 0,
                    product = new
                    {
                        name = oi.Product?.Name ?? "Produit inconnu",
                        imageUrl = !string.IsNullOrEmpty(oi.Product?.ImageUrls)
                            ? oi.Product.ImageUrls.Split(';')[0]
                            : "https://via.placeholder.com/150"
                    }
                })
            });
        }

        // ========================
        // GESTION DES UTILISATEURS
        // ========================
        public async Task<IActionResult> Users()
        {
            var users = _userManager.Users.ToList();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "",
                    IsAdmin = roles.Contains("Admin"),
                    OrderCount = await _context.Orders.CountAsync(o => o.UserId == user.Id)
                });
            }

            return View(userViewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAdminRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Admin"))
                {
                    await _userManager.RemoveFromRoleAsync(user, "Admin");
                    TempData["Success"] = $"Admin retiré pour {user.Email}";
                }
                else
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                    TempData["Success"] = $"{user.Email} est maintenant Admin !";
                }
            }
            else
            {
                TempData["Error"] = "Utilisateur introuvable";
            }
            return RedirectToAction("Users");
        }
    }

    // ViewModel pour les utilisateurs
    public class UserViewModel
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsAdmin { get; set; }
        public int OrderCount { get; set; }
    }
}