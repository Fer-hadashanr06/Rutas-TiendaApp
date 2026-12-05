using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context) => _context = context;

    // GET: /Productos  (AsNoTracking: solo lectura, más rápido)
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos.AsNoTracking().ToListAsync();
        return View(productos);
    }

    // GET: /Productos/Create
    public IActionResult Create() => View();

    // POST: /Productos/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (!ModelState.IsValid) return View(producto);
        _context.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // RUTA SEO-FRIENDLY (Attribute Routing)
    // Ignora el patrón convencional {controller}/{action} y crea una
    // URL amigable, legible y fácil de recordar para los vecinos.
    // SEO: una URL descriptiva con palabras clave ("promociones",
    // "barrio-norte") posiciona mejor que /Productos/OfertasEspeciales.
    // Escalabilidad: la URL pública no cambia aunque se renombre la
    // acción o el controlador (desacopla URL de la implementación).
    // ============================================================
    [Route("promociones-del-mes/barrio-norte")]
    public IActionResult OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";
        // Aquí filtraríamos con LINQ los productos con descuento
        return View();
    }
}
