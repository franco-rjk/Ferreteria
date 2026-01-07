using Ferreteria.Services;
using Ferreteria.Data; // Asegúrate de que apunte a tu carpeta Data
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar servicios al contenedor.
builder.Services.AddRazorPages();

// 1. Obtener la cadena de conexión
// Reemplaza temporalmente la línea de connectionString por esta:
// Program.cs - Reemplaza tu bloque de DbContext por este:
var connectionString = "Server=localhost;Port=3306;Database=Ferreteria;Uid=root;Pwd=;";

builder.Services.AddDbContext<MyDbContext>(options =>
{
    // Usamos MySqlConnectionStringBuilder para asegurar que el formato sea correcto
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 30)));
});

// 2. Verificar si es nula ANTES de usarla (para evitar el crash)
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json");
}

// 3. Configurar DbContext
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// CRÍTICO: Añadir la Sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 2. Registro del Servicio
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// ... el resto de tu código (app.UseSession, app.MapRazorPages, etc.) se mantiene igual

// 3. Configurar el pipeline de solicitudes HTTP.

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    // En desarrollo, queremos páginas detalladas de error.
}
else
{
    // En producción, usamos una página de error genérica.
    app.UseExceptionHandler("/Error");
    // El valor predeterminado de HSTS para entornos de producción.
    app.UseHsts();
}

app.UseHttpsRedirection();

// 🛑 4. CONFIGURACIÓN CRÍTICA: Permite servir archivos de la carpeta wwwroot (CSS, JS, imágenes).
app.UseStaticFiles();

app.UseRouting();

// CRÍTICO: Añadir el middleware de Sesión
app.UseSession(); 

// 5. Mapea Razor Pages como los endpoints finales.
app.MapRazorPages();

app.Run();