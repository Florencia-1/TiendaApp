using System.Text.Json.Serialization;

namespace TiendaApp.Dtos;

// ============================================================================
//  ProductoDto.cs  -  DTO (Data Transfer Object)
// ============================================================================
//  ¿Por qué un DTO y no serializar el modelo Producto directo?
//    - El modelo Producto tiene la navegación "Categoria", que a su vez tiene
//      una lista "Productos"... que vuelve a Categoria => ¡referencia circular!
//      Serializar eso a JSON puede explotar o generar JSON gigante.
//    - El DTO es una clase liviana, "aplanada", pensada SOLO para transportar
//      datos (por ejemplo, en una API o en un archivo .json).
//
//  Acá mostramos atributos de System.Text.Json (el serializador nativo de .NET).
// ============================================================================
public class ProductoDto
{
    // [JsonPropertyName] cambia el nombre de la propiedad EN el JSON.
    // En C# usamos PascalCase (Id), pero en JSON es común camelCase (id).
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("precio")]
    public decimal Precio { get; set; }

    [JsonPropertyName("stock")]
    public int Stock { get; set; }

    // Aplanamos la relación: en vez del objeto Categoria entero,
    // guardamos sólo el nombre como texto.
    [JsonPropertyName("categoria")]
    public string CategoriaNombre { get; set; } = string.Empty;

    // [JsonIgnore] => esta propiedad NUNCA aparece en el JSON.
    [JsonIgnore]
    public string NotaInterna { get; set; } = "uso interno, no se serializa";

    public class ProductoImportDTO
    {
        public string Categoria { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

    }
    
}
