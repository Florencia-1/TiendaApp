using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

// ============================================================================
//  Categoria.cs  -  MODELO (entidad)
// ============================================================================
//  Una clase de modelo representa UNA TABLA de la base de datos.
//  Cada propiedad pública (get; set;) se convierte en UNA COLUMNA.
//
//  En el enfoque CODE FIRST escribimos esta clase a mano, y luego EF Core
//  crea la tabla "Categorias" por nosotros mediante MIGRACIONES.
//
//  Las [Anotaciones] entre corchetes son "Data Annotations": metadatos que
//  configuran tanto la base de datos (tipos, obligatoriedad) como la
//  validación de los formularios en la web.
// ============================================================================
public class Categoria
{
    // CLAVE PRIMARIA (Primary Key).
    // Por CONVENCIÓN, EF Core toma como PK la propiedad llamada "Id" o "<Clase>Id".
    // Al ser int, la base la genera autoincremental (1, 2, 3, ...).
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    [Display(Name = "Nombre de la categoría")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; } // El "?" indica que puede ser NULL.

    // ----------------------------------------------------------------------
    //  PROPIEDAD DE NAVEGACIÓN (relación 1 a N)
    // ----------------------------------------------------------------------
    //  "Una Categoría tiene MUCHOS Productos".
    //  Esta lista NO crea una columna; es la forma en que EF Core nos deja
    //  navegar la relación desde C#:  categoria.Productos
    //  (En la base, la relación vive en la columna CategoriaId de Producto.)
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
