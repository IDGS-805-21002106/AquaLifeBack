namespace AquaLifeBack.Models.DTOs
{
    public class CompraConDetallesDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int ProveedorId { get; set; }
        public List<DetalleCompraDTO> Detalles { get; set; }
    }
}
