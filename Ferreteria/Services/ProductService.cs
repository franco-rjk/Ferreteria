using Ferreteria.Models;
using Ferreteria.Data; // Carpeta donde está MyDbContext
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Services
{
    public class ProductService : IProductService
    {
        private readonly MyDbContext _context;

        // Inyectamos MyDbContext que ya tienes configurado
        public ProductService(MyDbContext context)
        {
            _context = context;
        }

        public List<Product> GetAllProducts()
        {
            // Trae los productos directamente de la tabla en MySQL
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            // Busca el producto por su ID en la base de datos
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new InvalidOperationException($"Product with id {id} not found.");
            return product;
        }

        public void AddProduct(Product product)
        {
            // Ejecutamos el Procedimiento Almacenado de MySQL
            // Los parámetros {0}, {1}, etc., evitan ataques de SQL Injection
            _context.Database.ExecuteSqlRaw(
                "CALL sp_InsertarProducto({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7})",
                product.Id, 
                product.Name, 
                product.Description, 
                product.Price, 
                product.Stock, 
                product.Category, 
                product.Rating, 
                product.Icon
            );
        }

        public List<Category> GetAllCategories(){return _context.Categories.ToList();}

       public string GetCategoryName(int id)
        {
            var category = _context.Products.FirstOrDefault(c => c.Id == id);
            if (category == null)
                throw new InvalidOperationException($"Category with id {id} not found.");
            return category.Name;   
        }
    }
}