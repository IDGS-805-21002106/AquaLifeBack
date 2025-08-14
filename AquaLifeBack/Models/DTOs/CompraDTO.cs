using static AquaLifeBack.Controllers.AquaController;

namespace AquaLifeBack.Models.DTOs
{
    public class CompraDTO
    {
        public int ProveedorId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public List<DetalleCompraDTO> DetallesCompra { get; set; }
    }
}
