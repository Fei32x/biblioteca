public class DetalleVenta {
    public Guid Id { get; set; }
    public Guid VentaId { get; set; }
    public Guid LibroId { get; set; }
    public Libro? Libro { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}