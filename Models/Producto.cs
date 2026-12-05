using System.ComponentModel.DataAnnotations;

namespace TiendaApp.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Precio inválido")]
    public decimal Precio { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }
}
