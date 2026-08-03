namespace EjemploApiNet8InMemory.Models
{
    public class Orden
    {
        public int Id { get; set; }
        public string? Cliente { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public List<OrdenDetalle> Detalles { get; set; } = new List<OrdenDetalle>();
    }
}
