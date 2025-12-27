using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiShop.Web.Data;
using MultiShop.Web.Models;
using System.Security.Claims;

namespace MultiShop.Web.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Checkout
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Récupérer le panier
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Variant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index", "Cart");
            }

            // Vérifier le stock de tous les articles
            foreach (var item in cart.CartItems)
            {
                int availableStock = item.Variant?.StockQuantity ?? item.Product.StockQuantity;
                if (item.Quantity > availableStock)
                {
                    TempData["Error"] = $"Stock insuffisant pour {item.Product.Name}. Veuillez mettre à jour votre panier.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Récupérer les adresses de l'utilisateur
            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ToListAsync();

            ViewBag.Addresses = addresses;

            // Récupérer les modes de livraison actifs
            var deliveryModes = await _context.DeliveryModes
                .Where(d => d.IsActive)
                .OrderBy(d => d.Price)
                .ToListAsync();

            ViewBag.DeliveryModes = deliveryModes;

            return View(cart);
        }

        // POST: Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int addressId, int deliveryModeId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Validation des paramètres
            if (addressId <= 0 || deliveryModeId <= 0)
            {
                TempData["Error"] = "Veuillez sélectionner une adresse et un mode de livraison.";
                return RedirectToAction("Index");
            }

            // Vérifier que l'adresse appartient à l'utilisateur
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
            {
                TempData["Error"] = "Adresse invalide.";
                return RedirectToAction("Index");
            }

            // Vérifier que le mode de livraison existe et est actif
            var deliveryMode = await _context.DeliveryModes
                .FirstOrDefaultAsync(d => d.Id == deliveryModeId && d.IsActive);

            if (deliveryMode == null)
            {
                TempData["Error"] = "Mode de livraison invalide.";
                return RedirectToAction("Index");
            }

            // Récupérer le panier avec tous les détails
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Variant)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index", "Cart");
            }

            // Vérifier le stock et calculer le total
            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cart.CartItems)
            {
                // Vérifier le stock disponible
                int availableStock = cartItem.Variant?.StockQuantity ?? cartItem.Product.StockQuantity;
                if (cartItem.Quantity > availableStock)
                {
                    TempData["Error"] = $"Stock insuffisant pour {cartItem.Product.Name}. Stock disponible: {availableStock}.";
                    return RedirectToAction("Index");
                }

                // Calculer le prix unitaire
                decimal unitPrice = cartItem.Product.Price + (cartItem.Variant?.AdditionalPrice ?? 0);
                decimal subtotal = unitPrice * cartItem.Quantity;
                totalAmount += subtotal;

                // Créer l'OrderItem
                var orderItem = new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    VariantId = cartItem.VariantId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = unitPrice,
                    Subtotal = subtotal
                };

                orderItems.Add(orderItem);
            }

            // Ajouter les frais de livraison
            totalAmount += deliveryMode.Price;

            // Créer la commande
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending", // En attente de validation
                TotalAmount = totalAmount,
                ShippingCost = deliveryMode.Price,
                ShippingAddressId = addressId,
                DeliveryModeId = deliveryModeId,
                OrderItems = orderItems
            };

            _context.Orders.Add(order);

            // Déduire le stock
            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Variant != null)
                {
                    cartItem.Variant.StockQuantity -= cartItem.Quantity;
                }
                else
                {
                    cartItem.Product.StockQuantity -= cartItem.Quantity;
                }
            }

            // Vider le panier
            _context.CartItems.RemoveRange(cart.CartItems);
            _context.Carts.Remove(cart);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Votre commande a été passée avec succès !";
            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        // GET: Checkout/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.DeliveryMode)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Variant)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Checkout/AddAddress (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(Address address)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Sécurité : forcer le userId
            address.UserId = userId;

            // Validation côté serveur
            if (string.IsNullOrWhiteSpace(address.FullName) ||
                string.IsNullOrWhiteSpace(address.Phone) ||
                string.IsNullOrWhiteSpace(address.Street) ||
                string.IsNullOrWhiteSpace(address.City) ||
                string.IsNullOrWhiteSpace(address.PostalCode) ||
                string.IsNullOrWhiteSpace(address.Country))
            {
                TempData["Error"] = "Tous les champs sont obligatoires.";
                return RedirectToAction("Index");
            }

            // Si c'est la première adresse, la marquer comme défaut
            var hasAddresses = await _context.Addresses.AnyAsync(a => a.UserId == userId);
            if (!hasAddresses)
            {
                address.IsDefault = true;
            }
            else if (address.IsDefault)
            {
                // Si nouvelle adresse est marquée par défaut, retirer le défaut des autres
                var existingDefault = await _context.Addresses
                    .Where(a => a.UserId == userId && a.IsDefault)
                    .ToListAsync();

                foreach (var addr in existingDefault)
                {
                    addr.IsDefault = false;
                }
            }

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Adresse ajoutée avec succès.";
            return RedirectToAction("Index");
        }
    }
}