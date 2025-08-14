namespace AquaLifeBack.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Total { get; set; }

        public List<DetalleVenta>? DetallesVenta { get; set; }
    }

}
