using static AquaLifeBack.Controllers.AquaController;

namespace AquaLifeBack.Models.DTOs
{
    public class VentaDTO
    {
        public string NombreCliente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaDTO> DetallesVenta { get; set; }
    }
}
