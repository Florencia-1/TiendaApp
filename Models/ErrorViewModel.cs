namespace TiendaApp.Models;

// Modelo simple usado por la vista de error estándar de MVC (Home/Error).
public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
