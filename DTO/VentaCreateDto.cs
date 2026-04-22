// DTO/VentaCreateDto.cs
public class VentaCreateDto {
    public Guid ClienteId { get; set; }
    public string FormaDePago { get; set; } = "Efectivo";
    public List<DetalleItemDto> Items { get; set; } = new();
}

public class DetalleItemDto {
    public Guid LibroId { get; set; }
    public int Cantidad { get; set; }
}