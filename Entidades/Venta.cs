public class Venta {
    public Guid Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public string FormaDePago { get; set; } = "Efectivo";
    public Guid ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public List<DetalleVenta> Detalles { get; set; } = new();
}