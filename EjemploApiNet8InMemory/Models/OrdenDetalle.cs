using System.Text.Json.Serialization;

namespace EjemploApiNet8InMemory.Models
{
    public class OrdenDetalle
    {
        public int Id { get; set; }
        public string? Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int OrdenId { get; set; }

        [JsonIgnore]
        public Orden? Orden { get; set; }
    }
}
