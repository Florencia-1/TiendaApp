using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaApp.Models.Ventas;

// ============================================================================
//  Pedido.cs  (EJEMPLO DE CÓDIGO GENERADO POR SCAFFOLDING - DB FIRST)
// ============================================================================
public partial class Pedido
{
    [Key]
    public int PedidoId { get; set; }

    public int ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Total { get; set; }

    // Navegación al Cliente dueño del pedido (FK ClienteId).
    [ForeignKey("ClienteId")]
    [InverseProperty("Pedidos")]
    public virtual Cliente Cliente { get; set; } = null!;
}
