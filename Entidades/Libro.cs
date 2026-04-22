public class Libro {
    public Guid Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string Autor { get; set; } = null!;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}