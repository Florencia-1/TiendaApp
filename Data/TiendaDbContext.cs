using Microsoft.EntityFrameworkCore;
using TiendaApp.Models;

namespace TiendaApp.Data;

// ============================================================================
//  TiendaDbContext.cs  -  EL CONTEXTO DE DATOS (la pieza CLAVE)
// ============================================================================
//  El DbContext es el "puente" entre tus clases C# y la base de datos.
//  A través de él:
//    - consultás datos    (LINQ -> SQL automático)
//    - insertás / editás / borrás
//    - EF Core hace el "tracking" de los cambios y los guarda con SaveChanges()
//
//  CADA DbSet<T> representa una TABLA. Es la traducción:
//      class  Producto   <-->  tabla Productos
//      DbSet<Producto>   <-->  acceso a esa tabla desde código
// ============================================================================
public class TiendaDbContext : DbContext
{
    // El constructor recibe las "opciones" (entre ellas, la cadena de conexión)
    // que armamos en Program.cs con AddDbContext(...). NO se configuran acá.
    public TiendaDbContext(DbContextOptions<TiendaDbContext> options)
        : base(options)
    {
    }

    // --- TABLAS ---
    // El nombre de la propiedad ("Productos") será el nombre de la tabla.
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    DbSet<Proveedor> Proveedor { get; set; }

    // ------------------------------------------------------------------------
    //  OnModelCreating: configuración avanzada con "Fluent API".
    //  Es una alternativa (más potente) a las [Anotaciones] de los modelos.
    //  Acá la usamos para precargar datos iniciales (SEED DATA): cuando se
    //  aplica la migración, estas filas ya quedan insertadas en la base.
    // ------------------------------------------------------------------------
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Categorías iniciales.
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Bebidas", Descripcion = "Líquidos y refrescos" },
            new Categoria { Id = 2, Nombre = "Almacén", Descripcion = "Productos secos" },
            new Categoria { Id = 3, Nombre = "Limpieza", Descripcion = "Artículos de higiene" }
        );

        // Productos iniciales (cada uno apunta a una CategoriaId existente).
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Agua Mineral 1.5L", Precio = 750m, Stock = 120, CategoriaId = 1, FechaAlta = new DateTime(2024, 1, 10) },
            new Producto { Id = 2, Nombre = "Gaseosa Cola 2L",   Precio = 1800m, Stock = 80,  CategoriaId = 1, FechaAlta = new DateTime(2024, 1, 10) },
            new Producto { Id = 3, Nombre = "Arroz 1kg",         Precio = 1200m, Stock = 200, CategoriaId = 2, FechaAlta = new DateTime(2024, 1, 11) },
            new Producto { Id = 4, Nombre = "Detergente 750ml",  Precio = 2100m, Stock = 60,  CategoriaId = 3, FechaAlta = new DateTime(2024, 1, 12) }
        );

        // Ejemplo de Fluent API explícita para la relación 1-N
        // (EF la detectaría solo, pero acá queda DOCUMENTADA como referencia):
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Categoria)        // un Producto tiene UNA Categoria
            .WithMany(c => c.Productos)      // una Categoria tiene MUCHOS Productos
            .HasForeignKey(p => p.CategoriaId) // la FK es CategoriaId
            .OnDelete(DeleteBehavior.Restrict); // no borrar categoría si tiene productos
    }
}
