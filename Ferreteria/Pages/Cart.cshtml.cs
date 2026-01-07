using Ferreteria.Models;
using Ferreteria.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization; // Necesario para JsonNamingPolicy
using System.Linq;
using Microsoft.VisualBasic;

namespace Ferreteria.Pages
{
    // Modelo de ítem del carrito
    
    public class CartModel : PageModel
    {
        public List<CartItem> Cart { get; set; } = new List<CartItem>();
        private const string SessionKey = "CartSession";
        
        private readonly IProductService _productService;

        public CartModel(IProductService productService)
        {
            _productService = productService;
        }

        // --- Métodos Auxiliares ---
        private List<CartItem> GetCartFromSession()
        {
            var cartData = HttpContext.Session.GetString(SessionKey);
            return cartData != null 
                   ? JsonSerializer.Deserialize<List<CartItem>>(cartData) ?? new List<CartItem>()
                   : new List<CartItem>();
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            var cartData = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(SessionKey, cartData);
        }

        // --- Handler Methods ---

        // 1. Handler para agregar un producto
        public IActionResult OnGetAddToCart(int id)
        {
            var cart = GetCartFromSession();
            var product = _productService.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            var existingItem = cart.FirstOrDefault(i => i.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCartToSession(cart);

            var newCount = cart.Sum(i => i.Quantity);

            // Aquí, devolvemos el conteo. El serializador por defecto usará camelCase.
            return new JsonResult(new { Success = true, ItemCount = newCount });
        }
        public IActionResult OnGetRemoveFromCart(int id)
        {
            var cart = GetCartFromSession();
            var itemToRemove = cart.FirstOrDefault(i => i.ProductId == id);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                SaveCartToSession(cart);
            }

            var newCount = cart.Sum(i => i.Quantity);

            return new JsonResult(new { Success = true, ItemCount = newCount });
        }
        public IActionResult OnGetUpdateQuantity(int id, int quantity)
        {
            var cart = GetCartFromSession();
            var itemToUpdate = cart.FirstOrDefault(i => i.ProductId == id);

            if (itemToUpdate != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(itemToUpdate);
                }
                else
                {
                    itemToUpdate.Quantity = quantity;
                }
                SaveCartToSession(cart);
            }

            var newCount = cart.Sum(i => i.Quantity);

            return new JsonResult(new { Success = true, ItemCount = newCount });
        }
        public IActionResult OnGetClearCart()
        {
            SaveCartToSession(new List<CartItem>());
            return new JsonResult(new { Success = true, ItemCount = 0 });
        }

        public IActionResult decreaseQuantity(int id)
        {
            var cart = GetCartFromSession();
            var itemToUpdate = cart.FirstOrDefault(i => i.ProductId == id);

            if (itemToUpdate != null)
            {
                if (itemToUpdate.Quantity > 1)
                {
                    itemToUpdate.Quantity--;
                }
                else
                {
                    cart.Remove(itemToUpdate);
                }
                SaveCartToSession(cart);
            }

            var newCount = cart.Sum(i => i.Quantity);

            return new JsonResult(new { Success = true, ItemCount = newCount });
        }

        public IActionResult increaseQuantity(int id)
        {
            var cart = GetCartFromSession();
            var itemToUpdate = cart.FirstOrDefault(i => i.ProductId == id);

            if (itemToUpdate != null)
            {
                itemToUpdate.Quantity++;
                SaveCartToSession(cart);
            }

            var newCount = cart.Sum(i => i.Quantity);

            return new JsonResult(new { Success = true, ItemCount = newCount });
        }
        // 2. Handler para obtener el estado completo del carrito (CRÍTICO: Forzando camelCase)
        public IActionResult OnGetGetCartState()
        {
            var cart = GetCartFromSession();
            var itemCount = cart.Sum(i => i.Quantity);
            var totalAmount = cart.Sum(i => i.Price * i.Quantity);

            // Opciones de serialización para asegurar que todas las propiedades sean camelCase
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            var result = new 
            { 
                Success = true, 
                Cart = cart, // Se serializará como 'cart' con ítems que tienen 'price', 'quantity', etc.
                ItemCount = itemCount, 
                TotalAmount = totalAmount 
            };

            // Devolvemos el resultado con las opciones aplicadas.
            return new JsonResult(result, options);
        }
        
        // 3. Método OnGet principal
        public void OnGet()
        {
            Cart = GetCartFromSession();
        }
    }
}