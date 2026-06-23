using Microsoft.EntityFrameworkCore;

namespace TiendaApp.Data;

// ============================================================================
//  VentasDbContext.cs  (EJEMPLO DE CÓDIGO GENERADO POR SCAFFOLDING - DB FIRST)
// ============================================================================
//  Así se ve el DbContext que genera EF a partir de la base VentasDb.
//  Notá las diferencias con el TiendaDbContext (Code First):
//    - Trae un DbSet por cada tabla detectada.
//    - El método OnConfiguring incluye la cadena de conexión "quemada"
//      (EF avisa que conviene moverla a appsettings.json -> ver nota abajo).
//    - OnModelCreating describe la estructura EXACTA leída de la base.
//
//  ⚠️ Archivo de muestra. En un proyecto real lo genera el comando y NO se
//     edita a mano.
// ============================================================================
public partial class VentasDbContext : DbContext
{
    public VentasDbContext() { }

    public VentasDbContext(DbContextOptions<VentasDbContext> options)
        : base(options) { }

    public virtual DbSet<TiendaApp.Models.Ventas.Cliente> Clientes { get; set; }
    public virtual DbSet<TiendaApp.Models.Ventas.Pedido> Pedidos { get; set; }

    // EF genera este método con la cadena adentro. BUENA PRÁCTICA: borrarlo y
    // registrar el contexto en Program.cs con AddDbContext + appsettings.json,
    // igual que hicimos con TiendaDbContext.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=NOMBRE-O-IP-DEL-SERVIDOR;Database=VentasDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // (EF genera acá la configuración exacta de tablas, claves y relaciones.)
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
