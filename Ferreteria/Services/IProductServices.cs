using Ferreteria.Models;

namespace Ferreteria.Services
{
    // Define el contrato para interactuar con los datos del producto.
    public interface IProductService
    {
        // Método para obtener todos los productos.
        List<Product> GetAllProducts();
        
        // Más tarde, agregarías:
        Product GetProductById(int id);
        void AddProduct(Product product);
        List<Category> GetAllCategories();
        string GetCategoryName(int id);
    }
}