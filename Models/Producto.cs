using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // Para [ValidateNever]

namespace TiendaApp.Models;

// ============================================================================
//  Producto.cs  -  MODELO (entidad)
// ============================================================================
//  Representa la tabla "Productos". Tiene una CLAVE FORÁNEA (Foreign Key)
//  hacia Categoria: cada Producto pertenece a UNA Categoría.
// ============================================================================
public class Producto
{
    // Clave primaria autoincremental.
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    // [Column(TypeName=...)] fuerza el tipo SQL exacto (importante para dinero).
    [Range(0, 9999999, ErrorMessage = "El precio debe ser positivo.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Precio")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock disponible")]
    public int Stock { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de alta")]
    public DateTime FechaAlta { get; set; } = DateTime.Now;

    // ----------------------------------------------------------------------
    //  RELACIÓN N a 1 hacia Categoria
    // ----------------------------------------------------------------------
    //  1) La CLAVE FORÁNEA: la columna real en la tabla Productos.
    [Required(ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    //  2) La PROPIEDAD DE NAVEGACIÓN: nos deja acceder al objeto Categoria
    //     completo desde un Producto (producto.Categoria.Nombre).
    //     EF Core la conecta automáticamente con CategoriaId por convención.
    [ValidateNever] // No validar este objeto al postear el formulario (lo carga EF).
    public Categoria? Categoria { get; set; }

    public string? Marca { get; set; }
    int? ProveedorId  { get; set; }
    public Proveedor? Proveedor { get; set; }
}
