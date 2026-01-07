using Ferreteria.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Data
{
    /// <summary>
    /// Contexto de la base de datos de la aplicación, utilizado para interactuar con Entity Framework Core.
    /// </summary>
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options)
        {
        }
        
        // DbSet para la tabla de Productos
        public DbSet<Product> Products { get; set; }

        // DbSet para los ítems del carrito.
        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configurar el proveedor de base de datos aquí si es necesario
            // Ejemplo para SQL Server:
            // optionsBuilder.UseSqlServer("Your_Connection_String_Here");
        }
        
        // Configuraciones adicionales para los modelos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ejemplo: Configurar el campo 'Price' del Producto para tener precisión decimal
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18, 2)"); 
                modelBuilder.Entity<CartItem>().HasKey(c => c.ProductId);

            // Ejemplo: Inicializar la base de datos con algunos datos de muestra
            // Esta data debe ser la misma que en ProductService si está usando DB
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Martillo de Carpintero", Description = "Mango de fibra de vidrio, 20oz.", Price = 15500.00m, Category = "Herramientas Manuales", Rating = 4.7, Icon = "🔨" },
                new Product { Id = 2, Name = "Taladro Percutor 800W", Description = "Velocidad variable, ideal para concreto.", Price = 45990.50m, Category = "Herramientas Eléctricas", Rating = 4.9, Icon = " drill" },
                new Product { Id = 3, Name = "Set de Destornilladores (12 pzas)", Description = "Puntas Phillips y planas, magnéticas.", Price = 9800.00m, Category = "Herramientas Manuales", Rating = 4.5, Icon = " Screwdriver" },
                new Product { Id = 4, Name = "Tornillos para Madera (Caja 100u)", Description = "Cabeza fresada, 5x50mm.", Price = 3200.00m, Category = "Fijaciones", Rating = 4.2, Icon = "🔩" },
                new Product { Id = 5, Name = "Pintura Látex Interior (4L)", Description = "Color blanco, alto poder cubritivo.", Price = 28500.75m, Category = "Materiales", Rating = 4.8, Icon = "🎨" },
                new Product { Id = 6, Name = "Escalera Plegable (3 peldaños)", Description = "Aluminio reforzado, antideslizante.", Price = 18990.00m, Category = "Seguridad", Rating = 4.6, Icon = "🪜" },
                new Product { Id = 7, Name = "Llave Ajustable Cromada", Description = "10 pulgadas, máxima apertura.", Price = 8150.00m, Category = "Herramientas Manuales", Rating = 4.4, Icon = "🔧" }
            );
        }
    }
}
