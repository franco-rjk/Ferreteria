namespace Ferreteria.Models
{
    public class Product
    {
        // Clave Primaria (PK): Identificador único del producto
        public int Id { get; set; }

        // Nombre del producto (ej: "Martillo de Garra 16oz")
        public string Name { get; set; } = string.Empty;

        // Descripción detallada
        public string Description { get; set; } = string.Empty;

        // Precio de venta. Se usa 'decimal' para precisión monetaria.
        public decimal Price { get; set; }

        // Cantidad disponible en inventario
        public int Stock { get; set; }

        // Categoría (ej: "electricas", "herramientas"). Se usa para filtros.
        public string Category { get; set; } = string.Empty;

        // Puntuación o calificación (ej: 4.8)
        public double Rating { get; set; }

        // Icono o URL de la imagen (usamos un string para el emoji en este caso)
        public string Icon { get; set; } = string.Empty;
        
        // ----------------------------------------------------
        // Propiedades de navegación (para relaciones futuras)
        // ----------------------------------------------------
        
        // Relación con las reseñas (un producto puede tener muchas reseñas)
        // public List<Review> Reviews { get; set; } = new List<Review>();
        
        // Relación con los ítems de carrito (un producto puede estar en varios carritos)
        // public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}