using Ferreteria.Models;
using Ferreteria.Services;
using Microsoft.AspNetCore.Mvc; // Añadido para [BindProperty] e IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ferreteria.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public List<Product> Products { get; set; }

        // Esta propiedad vincula los datos del formulario automáticamente
        [BindProperty]
        public Product NewProduct { get; set; }

        public IndexModel(IProductService productService)
        {
            _productService = productService;
            Products = new List<Product>();
            NewProduct = new Product();
        }

        public void OnGet()
        {
            Products = _productService.GetAllProducts();
        }

        // Método que se activa al enviar el formulario (POST)
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Si hay error en los datos, recargamos la lista y mostramos la página
                Products = _productService.GetAllProducts();
                return Page();
            }

            // Llamamos al servicio que ejecuta el SP de MySQL
            _productService.AddProduct(NewProduct);

            // Redirige a la misma página para limpiar el formulario y ver el nuevo producto
            return RedirectToPage();
        }
    }
}
