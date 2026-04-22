using Microsoft.AspNetCore.Mvc;
using Biblioteca.Data;
namespace Biblioteca.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VentasController : ControllerBase {
    private readonly AppDbContext _context;

    public VentasController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> CrearVenta(VentaCreateDto model) {
        var cliente = await _context.Clientes.FindAsync(model.ClienteId);
        if (cliente == null) return BadRequest("El cliente no existe.");

        var nuevaVenta = new Venta {
            Id = Guid.NewGuid(),
            ClienteId = model.ClienteId,
            FormaDePago = model.FormaDePago,
            Fecha = DateTime.UtcNow
        };

        decimal totalVenta = 0;

        foreach (var item in model.Items) {
            var libro = await _context.Libros.FindAsync(item.LibroId);
            if (libro == null || libro.Stock < item.Cantidad)
                return BadRequest($"Libro no disponible o stock insuficiente: {item.LibroId}");

            var detalle = new DetalleVenta {
                Id = Guid.NewGuid(),
                LibroId = libro.Id,
                Cantidad = item.Cantidad,
                PrecioUnitario = libro.Precio
            };

            totalVenta += (detalle.PrecioUnitario * detalle.Cantidad);
            libro.Stock -= item.Cantidad; // Descontar stock
            nuevaVenta.Detalles.Add(detalle);
        }

        nuevaVenta.Total = totalVenta;
        _context.Ventas.Add(nuevaVenta);
        await _context.SaveChangesAsync();

        return Ok(nuevaVenta);
    }
}

