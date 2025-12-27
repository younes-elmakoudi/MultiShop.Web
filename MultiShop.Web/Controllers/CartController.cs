using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiShop.Web.Data;
using MultiShop.Web.Models;
using System.Security.Claims;

namespace MultiShop.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int? variantId, int quantity = 1)
        {
            // Validation
            if (quantity < 1)
            {
                TempData["Error"] = "La quantité doit être d'au moins 1.";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            // Vérifier que le produit existe et est actif
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);

            if (product == null)
            {
                TempData["Error"] = "Ce produit n'existe pas ou n'est plus disponible.";
                return RedirectToAction("Index", "Products");
            }

            // Vérifier le stock
            int availableStock;
            if (variantId.HasValue)
            {
                var variant = product.Variants.FirstOrDefault(v => v.Id == variantId.Value);
                if (variant == null)
                {
                    TempData["Error"] = "Cette variante n'existe pas.";
                    return RedirectToAction("Details", "Products", new { id = productId });
                }
                availableStock = variant.StockQuantity;
            }
            else
            {
                availableStock = product.StockQuantity;
            }

            if (quantity > availableStock)
            {
                TempData["Error"] = $"Stock insuffisant. Seulement {availableStock} article(s) disponible(s).";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            // Récupérer ou créer le panier
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // Vérifier si le produit/variante est déjà dans le panier
            var existingItem = cart.CartItems.FirstOrDefault(ci =>
                ci.ProductId == productId && ci.VariantId == variantId);

            if (existingItem != null)
            {
                // Mettre à jour la quantité
                var newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > availableStock)
                {
                    TempData["Error"] = $"Vous ne pouvez pas ajouter plus de {availableStock} article(s).";
                    return RedirectToAction("Details", "Products", new { id = productId });
                }
                existingItem.Quantity = newQuantity;
            }
            else
            {
                // Ajouter un nouvel item
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    VariantId = variantId,
                    Quantity = quantity,
                    AddedAt = DateTime.UtcNow
                };  
                _context.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{product.Name} a été ajouté à votre panier !";
            return RedirectToAction("Index");
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Variant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return View(cart);
        }
        // POST: Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, string action)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Product)
                .Include(ci => ci.Variant)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (cartItem == null)
            {
                TempData["Error"] = "Article non trouvé dans votre panier.";
                return RedirectToAction("Index");
            }

            // Vérifier le stock disponible
            int availableStock = cartItem.Variant?.StockQuantity ?? cartItem.Product.StockQuantity;

            if (action == "increase")
            {
                if (cartItem.Quantity >= availableStock)
                {
                    TempData["Error"] = $"Stock insuffisant. Maximum {availableStock} article(s) disponible(s).";
                    return RedirectToAction("Index");
                }
                cartItem.Quantity++;
            }
            else if (action == "decrease")
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                }
                else
                {
                    // Si quantité = 1 et on décrémente, supprimer l'article
                    _context.CartItems.Remove(cartItem);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Article retiré du panier.";
                    return RedirectToAction("Index");
                }
            }

            cartItem.Cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (cartItem == null)
            {
                TempData["Error"] = "Article non trouvé dans votre panier.";
                return RedirectToAction("Index");
            }

            _context.CartItems.Remove(cartItem);

            // Mettre à jour la date du panier
            cartItem.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"{cartItem.Product.Name} a été retiré de votre panier.";
            return RedirectToAction("Index");
        }
    }
}
