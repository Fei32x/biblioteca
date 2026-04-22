using Biblioteca.Entidades;
public class Cliente {
    public Guid Id { get; set; }
    public int Ci { get; set; }
    public string? Extension { get; set; }
    public required string Nombre { get; set; }
    public DateTime FechaNacimiento { get; set; }
    // Solo navegación, no se llena en el POST
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}