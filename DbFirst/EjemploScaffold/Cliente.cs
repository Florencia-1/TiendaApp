using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaApp.Models.Ventas;

// ============================================================================
//  Cliente.cs  (EJEMPLO DE CÓDIGO GENERADO POR SCAFFOLDING - DB FIRST)
// ============================================================================
//  ⚠️ Este archivo es una MUESTRA de lo que EF genera al ejecutar
//     Scaffold-DbContext sobre la tabla dbo.Clientes.
//     Fijate cómo cada columna SQL se transformó en una propiedad C#.
//
//  En un proyecto real, NO lo editás a mano: lo regenera el comando.
// ============================================================================
public partial class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(150)]
    public string? Email { get; set; }

    public DateOnly FechaAlta { get; set; }

    // Propiedad de navegación inversa: un Cliente tiene muchos Pedidos.
    [InverseProperty("Cliente")]
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
